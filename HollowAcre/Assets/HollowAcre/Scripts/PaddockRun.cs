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
    // Reproducible first-person test. Set the starting marks once, then drive
    // the trigger, hands and HMD. No health overrides, scripted fall or hit calls.
    IEnumerator PaddockRun(bool rushes){
        const int width=1280,height=720,rate=30,frames=11*rate;
        const float dt=1f/60;
        var oldPhysics=Physics.simulationMode;
        Physics.simulationMode=SimulationMode.Script;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;Time.captureFramerate=rate;
        yield return null;yield return null;
        Sim(63);Click("solo");Click("deploy");Sim(30);sound.StopBrief();
        world.BeginField();ApplyState();world.time=5.1f;
        var start=Plan.Arrival+Z*4.33f+X*.37f;
        var floor=start;var at=floor+Y*1.674f;
        float pitch=5,yaw=1,bend=0,pan=0;
        var view=Quaternion.Euler(pitch,yaw,0);var wrist=view*Quaternion.Euler(13,-6,0);
        Position(floor,at+view*Z*4);
        pilot.r.squeeze=1;pilot.l.squeeze=0;pilot.r.trigger=0;
        pilot.r.pose=new Pose(at+view*At(.152f,-.286f,.323f),wrist);
        gun.Equip(2);gun.DrawForReel();lamp=true;
        sound.StopBrief();sound.QuietVoice();weather.fade=0;
        for(int j=0;j<30;j++){Sim(1,dt);Physics.SyncTransforms();Physics.Simulate(dt);}
        var adult=world.beings[0];
        adult.pos=start+At(-.662f,0,8.05f);adult.yaw=176;adult.gaze=at;adult.victim=0;
        adult.Enter(BehaviourState.Chase);
        var tongue=gun.view.root.InverseTransformPoint(gun.view.muzzle.position);tongue.z=0;
        string destination=Review.Dir;Directory.CreateDirectory(destination);
        var graphics=rushes?null:new RenderTexture(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){antiAliasing=4};
        var image=rushes?null:new Texture2D(width,height,TextureFormat.RGB24,false);
        var bytes=rushes?null:new byte[width*height*3];
        int channels=AudioSettings.GetConfiguration().speakerMode==AudioSpeakerMode.Stereo?2:1;
        var config=AudioSettings.GetConfiguration();
        bool soundPass=!rushes,mixing=soundPass&&AudioRenderer.Start();
        float oldVolume=AudioListener.volume;if(mixing)AudioListener.volume=1;
        int samples=0,recentShot=-30,shots=0,supported=0,unblocked=0;
        float fallTime=99,peak=0;double energy=0;
        UnityEngine.Random.InitState(1379619);
        using(var rgb=rushes?null:new FrameTake(destination,"spillrun",width,height,rate))
        using(var pcm=!soundPass?null:File.Create(Path.Combine(destination,"spillrun.pcm"))){
            for(int step=0;step<frames*2;step++){
                float t=step*dt;int frame=step/2;
                float approach=EaseAt(t,fallTime+.71f,fallTime+3.92f);
                var mark=start-Z*(.664f*EaseAt(t,1.12f,2.65f))+At(1.849f,0,2.835f)*approach;
                floor=Pilot.Move(floor,Vector3.ClampMagnitude(mark-floor,dt*1.78f),1.78f,out bool blocked);
                if(blocked)unblocked++;
                at=floor+Y*(1.668f-.181f*EaseAt(t,fallTime+2.39f,fallTime+3.89f));
                Vector3 center=adult.pos+Y*1.471f;
                if(world.AdultDown)center=Vector3.Lerp(center,(foes[0].hips.position+foes[0].chest.position)*.5f,EaseAt(t,fallTime+.11f,fallTime+1.02f));
                var unit=center-at;
                float targetPitch=-Atan2(unit.y,Max(.17f,Flat(unit).magnitude))*Rad2Deg;
                pitch=SmoothDampAngle(pitch,targetPitch,ref bend,.195f,59,dt);
                yaw=SmoothDampAngle(yaw,Atan2(unit.x,unit.z)*Rad2Deg,ref pan,.226f,70,dt);
                view=Quaternion.Euler(pitch,yaw,0);
                Position(floor,at+view*Z*5);pilot.p.head=at;pilot.p.headRot=view;pilot.p.yaw=yaw;
                eye.fieldOfView=65;
                float high=EaseAt(t,.561f,1.51f)*(1-EaseAt(t,fallTime+.86f,fallTime+2.022f));
                var hold=at+view*At(.157f-.079f*high,-.287f+.129f*high,.301f+.039f*high);
                // Start at the abdomen and lift onto the jaw as the target recovers.
                var point=adult.pos+Y*1.246f;
                if(shots>=20&&adult.Alive)point=foes[0].head.position;
                var aim=Quaternion.LookRotation(point-hold);
                aim=Quaternion.LookRotation(point-hold-aim*tongue);
                var ready=view*Quaternion.Euler(14,-6,4);
                var goal=Quaternion.Slerp(ready,aim,high);
                wrist=Quaternion.RotateTowards(wrist,Quaternion.Slerp(wrist,goal,Damp(26,dt)),dt*196);
                pilot.r.pose=new Pose(hold,wrist);pilot.r.aim=wrist;pilot.r.squeeze=1;pilot.r.trigger=0;
                var other=hold+wrist*gun.view.rest.localPosition;
                pilot.l.pose=new Pose(other,wrist*Quaternion.Euler(-1,6,-27));
                pilot.l.aim=pilot.l.pose.rotation;pilot.l.first=false;pilot.l.squeeze=step>=6?1:0;
                if(t>1.755f&&adult.Alive&&!gun.blocked&&gun.inHand&&gun.loaded>0){
                    var muzzle=gun.view.muzzle.position;var axis=gun.view.root.forward;
                    float len=Physics.Raycast(muzzle,axis,out var stop,18,Walls,QueryTriggerInteraction.Ignore)?stop.distance:18;
                    int onTarget=Simulation.Trace(world,muzzle,axis,len,out bool critical,out float d);
                    if(onTarget==0)pilot.r.trigger=1;
                }
                Sim(1,dt);ui.Hide();Physics.SyncTransforms();Physics.Simulate(dt);
                if(shots!=world.fired[0]){
                    recentShot=frame;shots=world.fired[0];if(gun.supporting)supported++;
                    Debug.Log($"HA_PADDOCK_SHOT frame={frame} hit={shots} hp={adult.hp:F2} support={gun.supporting} range={GroundDistance(at,adult.pos):F2}");
                }
                if(world.AdultDown&&fallTime==99)fallTime=t;
                if((step&1)==0)continue;
                if(rushes){
                    if(frame%13!=2&&(frame<fallTime*rate||frame>fallTime*rate+42||frame%3!=0))continue;
                    yield return null;Review.Shoot(eye,"yard-"+frame.ToString("D3"),864,486);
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
                            if(frame>=recentShot&&frame<=recentShot+3)Debug.Log($"HA_PADDOCK_LEVEL frame={frame} peak={blockPeak:F5}");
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
        Check(world.AdultDown&&world.kills[0]==1&&shots>20&&supported==shots,"sustained supported fire drops the adult once");
        Check(world.health[0]>0&&world.phase==Phase.Field,"farm remains playable after the kill");
        Debug.Log($"HA_PADDOCK_END shots={shots} supported={supported} down={world.AdultDown} time={fallTime:F2} hp={adult.hp:F2} range={GroundDistance(at,adult.pos):F2} blocked={unblocked} peak={peak:F3} checks={checks} failed={failed}");
        Application.Quit();
    }
}
}
#endif
