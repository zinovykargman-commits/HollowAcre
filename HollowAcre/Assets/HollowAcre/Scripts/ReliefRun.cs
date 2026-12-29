#if ACRE_QA
using System;
using System.Collections;
using System.IO;
using Unity.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public partial class Operation {
    // Single simulated take in the north bay with both pumps running and
    // the route cleared. No writes to the worker state or treatment timer.
    IEnumerator ReliefRun(bool rushes){
        const int width=1280,height=720,rate=30,frames=22*rate;
        const float dt=1f/(rate*2);
        var oldPhysics=Physics.simulationMode;
        Physics.simulationMode=SimulationMode.Script;
        QualitySettings.vSyncCount=0; Application.targetFrameRate=-1;
        Time.captureFramerate=rate;
        yield return null;yield return null;
        Sim(64);Click("solo");Click("water");Click("deploy");
        Sim(33);sound.StopBrief();
        world.BeginField();ApplyState();world.time=46;world.ice=3;
        foreach(var c in world.beings)c.Enter(BehaviourState.Inactive);
        world.spawnTime=world.searchAt=999;
        var patient=world.evac[0];
        var floor=patient+At(.64f,0,-5.42f);
        float heading=-6,pitch=9,pan=0,tilt=0;
        var view=Quaternion.Euler(pitch,heading,0);
        var wrist=view*Quaternion.Euler(16,-3,6);
        var at=floor+Y*1.642f;
        Position(floor,patient+Y*.86f);
        pilot.r.squeeze=1;pilot.l.squeeze=0;pilot.r.trigger=0;
        pilot.r.pose=new Pose(at+view*At(.192f,-.284f,.383f),wrist);
        gun.Equip(1);gun.DrawForReel();lamp=true;
        sound.StopBrief();sound.QuietVoice();weather.fade=0;
        for(int n=0;n<20;n++){Sim(1,dt);Physics.SyncTransforms();Physics.Simulate(dt);}
        Check(world.deep&&world.phase==Phase.Field&&gun.inHand&&!world.Following(0),"operator enters the cleared bay");
        string destination=Review.Dir;Directory.CreateDirectory(destination);
        var graphics=rushes?null:new RenderTexture(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){antiAliasing=4};
        var image=rushes?null:new Texture2D(width,height,TextureFormat.RGB24,false);
        var bytes=rushes?null:new byte[width*height*3];
        var config=AudioSettings.GetConfiguration();
        int channels=config.speakerMode==AudioSpeakerMode.Stereo?2:1;
        bool soundPass=!rushes||Array.IndexOf(Environment.GetCommandLineArgs(),"-mix")>=0;
        bool mixing=soundPass&&AudioRenderer.Start();
        float oldVolume=AudioListener.volume;
        if(mixing)AudioListener.volume=1;
        Check(!soundPass||mixing,"station audio opened");
        int samples=0,stills=0,contacts=0,blocked=0;
        bool approached=false,resumed=false,quiet=true;
        float peak=0,swing=0,speed=0,dressed=-1,waiting=-1,back=-1,armReach=0;
        double energy=0;
        var previousRot=view;
        var previousHead=at;
        var man=shift[0];
        var holdAt=patient;
        UnityEngine.Random.InitState(86071);
        using(var rgb=rushes?null:new FrameTake(destination,"spillrun",width,height,rate))
        using(var pcm=!soundPass?null:File.Create(Path.Combine(destination,"spillrun.pcm"))){
            for(int step=0;step<2*frames;step++){
                float t=step*dt;
                int frame=step/2;
                // Approach, crouch and reach across the forearm. Hold the
                // pressure wrap closed until the third fastening is heard.
                float approach=EaseAt(t,.38f,4.14f);
                float kneel=Band(t,3.43f,4.71f,8.021f,9.44f);
                float open=Band(t,4.531f,5.071f,7.753f,8.074f);
                float pause=Band(t,9.717f,10.213f,10.977f,11.47f);
                float clear=Band(t,11.319f,14.14f,14.778f,17.432f);
                float call=Band(t,17.237f,17.716f,18.485f,19.036f);
                float retreat=EaseAt(t,18.76f,22.45f);
                var route=patient+At(.64f-.535f*approach+.136f*kneel+.63f*clear-.163f*retreat,0,
                    -5.42f+4.655f*approach-3.21f*clear-5.104f*retreat);
                floor=Pilot.Move(floor,Vector3.ClampMagnitude(route-floor,dt*2.076f),1.74f-.53f*kneel,out bool obstacle);
                if((floor-route).sqrMagnitude>.035f)blocked++;
                at=floor+Y*(1.642f-.601f*kneel)+Z*(.105f*kneel)-X*(.063f*kneel);
                float examine=Band(t,3.32f,4.9f,7.88f,9.13f);
                var face=man.position+Y*(.922f+.471f*EaseAt(t,7.741f,9.265f));
                var forward=Vector3.Lerp(face,man.Wound+Y*.074f,examine);
                forward+=X*(.355f*clear-.183f*retreat)+Y*(-.26f*clear-.235f*retreat);
                Vector3 demand=forward-at;
                float yawGoal=Atan2(demand.x,demand.z)*Rad2Deg;
                float pitchGoal=-Atan2(demand.y,Max(.173f,Flat(demand).magnitude))*Rad2Deg;
                heading=SmoothDampAngle(heading,yawGoal,ref pan,.196f,48,dt);
                pitch=SmoothDampAngle(pitch,Clamp(pitchGoal,-24,64),ref tilt,.215f,47,dt);
                view=Quaternion.Euler(pitch,heading,0);
                Position(floor,at+view*Z*5);
                pilot.p.head=at;pilot.p.headRot=view;pilot.p.yaw=heading;
                eye.fieldOfView=70;
                swing=Max(swing,Quaternion.Angle(previousRot,view)/dt);
                speed=Max(speed,GroundDistance(at,previousHead)/dt);
                previousHead=at;previousRot=view;
                float reaching=Max(open,Max(pause,call));
                float free=Band(t,2.12f,3.533f,19.12f,20.403f);
                var hold=at+view*At(.196f+.048f*free,-.308f-.048f*free,.384f-.122f*free);
                wrist=Quaternion.Slerp(wrist,view*Quaternion.Euler(12+11*free,-5+18*free,4+13*free),Damp(9,dt));
                pilot.r.pose=new Pose(hold,wrist);
                pilot.r.aim=wrist;pilot.r.squeeze=1;pilot.r.trigger=0;
                var rest=at+Quaternion.Euler(0,heading,0)*At(-.231f,-.478f+.17f*kneel,.213f);
                var support=hold+wrist*(gun.view.rest.localPosition+At(-.031f,-.011f,.004f));
                var touch=t<9?man.Wound+X*.034f:man.position+At(-.148f,1.305f,-.082f);
                var normal=(at-touch).normalized;
                var wristAt=touch+normal*(t<9?.125f:.127f);
                var hand=Vector3.Lerp(support,rest,free);
                pilot.l.pose.position=Vector3.Lerp(hand,wristAt,reaching)+Y*(.063f*Sin(PI*reaching));
                pilot.l.pose.rotation=Quaternion.Slerp(wrist*Quaternion.Euler(9,14,22),Quaternion.LookRotation(-normal)*Quaternion.Euler(0,0,t<9?2:17),reaching);
                pilot.l.aim=pilot.l.pose.rotation;pilot.l.first=false;
                pilot.l.squeeze=(step>5&&free<.004f)||(reaching>.969f)?1:0;
                if(reaching>.969f)armReach=Max(armReach,Vector3.Distance(at,wristAt));
                Sim(1,dt);ui.Hide();Physics.SyncTransforms();Physics.Simulate(dt);
                if(touchingHand==0)contacts++;
                if(dressed<0&&world.Following(0)){dressed=t;approached=man.Buckled;}
                if(waiting<0&&world.Waiting(0)){waiting=t;holdAt=man.position;}
                if(waiting>0&&t>waiting+.21f&&world.Waiting(0)&&shiftRadio.SpeakingAt(0))quiet=false;
                if(waiting>=0&&!world.Waiting(0)&&back<0){back=t;resumed=world.escort[0]==0;}
                if((step&1)==0)continue;
                if(frame%30==0)Debug.Log($"HA_RELIEF_MARK frame={frame} t={t:F1} at={at} man={man.position} pose={man.WaitPose:F2} touch={touchingHand} treated={world.firstAid[0]:F3} guide={world.guideHold[0]:F3} wait={world.Waiting(0)} supported={gun.supporting}");
                if(rushes){
                    bool still=frame%18==5||frame==frames-1;
                    if(!still&&!mixing)continue;
                    yield return null;
                    if(still){Review.Shoot(eye,"aid-"+frame.ToString("D3"),864,486);stills++;}
                }else{
                    yield return null;
                    var active=RenderTexture.active;
                    var saved=eye.targetTexture;eye.targetTexture=graphics;
                    eye.Render();RenderTexture.active=graphics;
                    image.ReadPixels(new Rect(0,0,width,height),0,0,false);
                    image.GetRawTextureData<byte>().CopyTo(bytes);rgb.Write(bytes,0,bytes.Length);
                    eye.targetTexture=saved;RenderTexture.active=active;
                }
                if(mixing){
                    int n=AudioRenderer.GetSampleCountForCaptureFrame()*channels;
                    if(n>0){
                        var data=new NativeArray<float>(n,Allocator.Temp,NativeArrayOptions.ClearMemory);
                        if(AudioRenderer.Render(data)){
                            var mixed=data.ToArray();
                            float blockPeak=0;
                            for(int j=0;j<mixed.Length;j++){
                                float value=mixed[j];blockPeak=Max(blockPeak,Abs(value));energy+=value*value;
                            }
                            peak=Max(peak,blockPeak);
                            var part=new byte[n*4];Buffer.BlockCopy(mixed,0,part,0,part.Length);
                            pcm.Write(part,0,part.Length);samples+=n;
                        }
                        data.Dispose();
                    }
                }
            }
        }
        if(mixing){AudioRenderer.Stop();AudioListener.volume=oldVolume;}
        if(graphics){graphics.Release();Destroy(graphics);Destroy(image);}
        Physics.simulationMode=oldPhysics;
        if(soundPass)File.WriteAllText(Path.Combine(destination,"spillrun.info"),$"{width} {height} {rate} {frames} {config.sampleRate} {channels} {samples}");
        Check(approached&&dressed>7&&dressed<8,"pressure wrap closes while crouched");
        Check(waiting>10&&waiting<11&&back-waiting>6,"separate shoulder contact, worker holds position");
        Check(resumed&&back<18.7f&&GroundDistance(holdAt,man.position)>2.48f,"second shoulder contact resumes escort");
        Check(quiet,"the waiting worker leaves the channel clear until recalled");
        Check(contacts>183&&gun.inHand&&!gun.heldMag,"left contacts keep the right grip independent");
        Check(swing<65&&speed<2.11f&&blocked==0,"smooth head and legal route");
        Check(!soundPass||(samples>21*config.sampleRate*channels&&peak>.005f),"field stereo");
        Debug.Log($"HA_RELIEF_END treated={dressed:F2} wait={waiting:F2} resume={back:F2} grip={contacts} reach={armReach:F2} maxSpeed={speed:F3} turn={swing:F2} blocked={blocked} peak={peak:F3} rms={Math.Sqrt(energy/Max(1,samples)):F6} checks={checks} failed={failed}");
        Application.Quit();
    }
}
}
#endif
