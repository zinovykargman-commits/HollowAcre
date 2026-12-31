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
        bool pause=Array.IndexOf(Environment.GetCommandLineArgs(),"-discipline")>=0;
        const int width=1280,height=720,rate=30;
        bool single=Array.IndexOf(Environment.GetCommandLineArgs(),"-single")>=0;
        int frames=single?81:(pause?17:13)*rate;
        float droppedAt=100,atStagger=0;
        bool peeking=false,carried=false,loadedAgain=false;
        int shifts=0,touchFrames=0;
        float tracked=99;
        Vector3 landing=Vector3.zero;
        const float dt=1f/60;
        var oldPhysics=Physics.simulationMode;
        Physics.simulationMode=SimulationMode.Script;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;Time.captureFramerate=rate;
        yield return null;yield return null;
        Sim(63);Click("solo");Click("deploy");Sim(30);sound.StopBrief();
        world.BeginField();world.ice=7;ApplyState();world.time=5.1f;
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
                float life=t-fallTime;
                float approach=EaseAt(life,.71f,4.236f);
                var mark=start-Z*(.664f*EaseAt(t,1.12f,2.65f));
                var f=foes[0];
                float press=Band(life,4.055f,4.624f,6.536f,7.019f);
                float kneel=Band(life,3.592f,4.551f,6.811f,7.93f);
                bool settled=world.AdultDown&&seal!=null&&seal.ready;
                if(settled){
                    var side=Flat(f.head.position-seal.contact).normalized;
                    var cross=Vector3.Cross(Y,side);
                    if(cross.x<0)cross=-cross;
                    landing=Flat(seal.contact)+side*.288f+cross*.402f;
                    Vector3 arc=Flat(seal.contact)+cross*1.972f-Z*.345f;
                    mark=Vector3.Lerp(mark,arc,approach);
                    mark=Vector3.Lerp(mark,landing,EaseAt(life,2.614f,4.306f));
                    mark+=side*.617f*EaseAt(life,6.061f,7.882f);
                    mark+=cross*.728f*EaseAt(life,6.598f,7.882f);
                }
                floor=Pilot.Move(floor,Vector3.ClampMagnitude(mark-floor,dt*1.78f),1.78f,out bool blocked);
                if(blocked)unblocked++;
                at=floor+Y*(1.668f-.126f*EaseAt(t,fallTime+2.79f,fallTime+4.18f)-.174f*kneel);
                Vector3 center=adult.pos+Y*1.471f;
                if(world.AdultDown)center=Vector3.Lerp(center,(foes[0].hips.position+foes[0].chest.position)*.5f,EaseAt(t,fallTime+.11f,fallTime+1.02f));
                if(settled){
                    center=Vector3.Lerp(center,seal.contact,EaseAt(life,2.284f,3.733f));
                    center=Vector3.Lerp(center,foes[0].head.position+Y*.108f,.68f*EaseAt(life,6.717f,7.921f));
                }
                float swap=t-droppedAt;
                float down=Band(swap,.12f,.676f,1.766f,2.604f);
                float slotLook=Band(swap,.56f,.874f,1.076f,1.522f);
                if(pause&&adult.Alive){
                    float checkHead=Band(swap,.0f,.247f,.411f,.661f)*.27f+Band(swap,1.64f,2.483f,3.12f,3.714f)*.48f;
                    center=Vector3.Lerp(center,foes[0].head.position,checkHead);
                }
                var unit=center-at;
                float targetPitch=-Atan2(unit.y,Max(.17f,Flat(unit).magnitude))*Rad2Deg;
                pitch=SmoothDampAngle(pitch,targetPitch+down*42+9*slotLook,ref bend,.18f,91,dt);
                yaw=SmoothDampAngle(yaw,Atan2(unit.x,unit.z)*Rad2Deg-slotLook*19,ref pan,.198f,70,dt);
                view=Quaternion.Euler(pitch,yaw,0);
                Position(floor,at+view*Z*5);pilot.p.head=at;pilot.p.headRot=view;pilot.p.yaw=yaw;
                eye.fieldOfView=65;
                float high=EaseAt(t,.561f,1.51f)*(1-EaseAt(t,fallTime+.86f,fallTime+2.022f));
                var hold=at+view*At(.157f-.079f*high,-.287f+.129f*high,.301f+.039f*high);
                // Start at the abdomen and lift onto the jaw as the target recovers.
                var point=adult.pos+Y*1.246f;
                if(shots>=20&&adult.Alive)point=foes[0].head.position;
                Quaternion straight=Quaternion.Euler(0,1,0);
                var readyAt=at+straight*At(.157f,-.296f,.427f);
                float busy=Band(swap,.097f,.583f,1.942f,2.642f);
                hold=Vector3.Lerp(hold,readyAt,busy);
                if(pause&&busy<.999f){
                    var offset=gun.view.root.InverseTransformPoint(gun.view.sight.position);
                    var forward=Quaternion.LookRotation(point-at+Y*.044f);
                    hold=Vector3.Lerp(hold,at+forward*(Z*.373f-offset),high*(1-busy));
                }
                var aim=Quaternion.LookRotation(point-hold);
                aim=Quaternion.LookRotation(point-hold-aim*tongue);
                if(single&&shots>0)high*=1-EaseAt(t,1.811f,2.133f);
                var ready=view*Quaternion.Euler(14,-6,4);
                var goal=Quaternion.Slerp(Quaternion.Slerp(ready,aim,high),straight*Quaternion.Euler(-11,-32,-34),busy);
                wrist=Quaternion.RotateTowards(wrist,Quaternion.Slerp(wrist,goal,Damp(26,dt)),dt*196);
                pilot.r.pose=new Pose(hold,wrist);pilot.r.aim=wrist;pilot.r.squeeze=1;pilot.r.trigger=0;
                var other=hold+wrist*gun.view.rest.localPosition;
                pilot.l.pose=new Pose(other,wrist*Quaternion.Euler(-1,6,-27));
                pilot.l.aim=pilot.l.pose.rotation;pilot.l.first=false;pilot.l.squeeze=step>=6?1:0;
                if(pause){
                    pilot.r.first=swap>.482f&&swap<.55f;
                    if(swap>.011f&&swap<2.635f){
                        var safe=at+straight*At(-.259f,-.526f,.217f);
                        var target=Vector3.Lerp(other,safe,EaseAt(swap,.051f,.498f));
                        target=Vector3.Lerp(target,body.slots[0].position,EaseAt(swap,.489f,.863f));
                        var mag=gun.view;
                        var inlet=mag.well.position+mag.root.rotation*mag.withdraw*(mag.removeLength+.075f);
                        target=Vector3.Lerp(target,inlet,EaseAt(swap,.971f,1.456f));
                        target+=straight*At(-.117f,.068f,-.038f)*Band(swap,1.061f,1.212f,1.303f,1.502f);
                        target=Vector3.Lerp(target,mag.well.position-wrist*Y*.051f,EaseAt(swap,1.484f,1.756f));
                        target=Vector3.Lerp(target,other,EaseAt(swap,1.826f,2.332f));
                        var tilt=wrist*Quaternion.Euler(7,6,-23);
                        var rot=Quaternion.Slerp(tilt,wrist,Band(swap,.12f,.93f,1.83f,2.29f));
                        pilot.l.pose=new Pose(target,rot);pilot.l.aim=rot;pilot.l.squeeze=swap>.903f&&swap<1.791f||swap>2.356f?1:0;
                    }
                }
                if(t>1.755f&&(swap<0||swap>3.571f&&gun.supporting)&&adult.Alive&&!gun.blocked&&gun.inHand&&gun.loaded>0){
                    var muzzle=gun.view.muzzle.position;var axis=gun.view.root.forward;
                    float len=Physics.Raycast(muzzle,axis,out var stop,18,Walls,QueryTriggerInteraction.Ignore)?stop.distance:18;
                    int onTarget=Simulation.Trace(world,muzzle,axis,len,out bool critical,out float d);
                    if(onTarget==0&&(!single||shots==0))pilot.r.trigger=1;
                }
                if(world.AdultDown&&life>.79f){
                    float off=EaseAt(life,.79f,1.433f);
                    var facing=Quaternion.Euler(0,yaw,0);
                    var outside=at+facing*At(.375f,-.466f,.103f);
                    pilot.r.pose.position=Vector3.Lerp(hold,outside,off);
                    pilot.r.pose.rotation=Quaternion.Slerp(wrist,facing*Quaternion.Euler(51,28,26),off);
                    var lowHand=at+facing*At(-.328f,-.511f,.291f);
                    Vector3 hand=Vector3.Lerp(other,lowHand,off);
                    pilot.l.squeeze=0;
                    if(settled){
                        var to=seal.contact;
                        var approachDirection=(at-to).normalized;
                        var final=to+approachDirection*.155f;
                        hand=Vector3.Lerp(hand,final,press)+Y*.085f*Sin(PI*press);
                        pilot.l.pose.rotation=Quaternion.Slerp(facing*Quaternion.Euler(45,0,-8),Quaternion.LookRotation(-approachDirection)*Quaternion.Euler(9,0,-19),press);
                        if(press>.944f&&!world.trapped)pilot.l.squeeze=1;
                        if(press>.944f)tracked=Min(tracked,(hand-at).magnitude);
                    }
                    pilot.l.pose.position=hand;
                }
                Sim(1,dt);
                if(life<3.619f)ui.Hide();
                if(touchingHand==0&&lastTask==3)touchFrames++;
                if(settled&&frame%24==0&&(step&1)!=0)Debug.Log($"HA_SEAL t={life:F2} floor={floor} contact={seal.contact} head={f.head.position} hold={world.gate:F2} attached={world.trapped}");
                Physics.SyncTransforms();Physics.Simulate(dt);
                if(shots!=world.fired[0]){
                    recentShot=frame;shots=world.fired[0];if(gun.supporting)supported++;
                    Debug.Log($"HA_PADDOCK_SHOT frame={frame} hit={shots} hp={adult.hp:F2} support={gun.supporting} range={GroundDistance(at,adult.pos):F2}");
                }
                if(pause&&shots==8&&droppedAt==100){droppedAt=t;atStagger=GroundDistance(start,adult.pos);}
                if(pause&&swap>.244f&&swap<2.694f){
                    if(!gun.seated&&gun.chamber)peeking=true;
                    if(gun.heldMag)carried=true;
                    if(peeking&&gun.seated&&gun.spares==2&&gun.loaded>=gun.capacity&&adult.state==BehaviourState.Stun)loadedAgain=true;
                }
                if(adult.state==BehaviourState.Breakout)shifts++;
                if(world.AdultDown&&fallTime==99)fallTime=t;
                if((step&1)==0)continue;
                if(rushes){
                    if(single){
                        if(frame>=47&&frame<=76&&frame%2==0){yield return null;Review.Shoot(eye,"carbine-"+frame,1280,720);}
                        continue;
                    }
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
        if(single){
            Check(shots==1&&supported==1&&adult.hp>0&&adult.hp<Mission.AdultLife,"one supported shot without re-aiming");
            Check(foes[0].traced>0,"direct posed skin intersection");
            Debug.Log($"HA_SINGLE_END hp={adult.hp:F2} shots={shots} cuts={foes[0].traced} checks={checks} failed={failed}");Application.Quit();yield break;
        }
        Check(world.trapped&&world.AdultDown&&world.lure==0&&touchFrames>74,"actual hand seal locks remains");
        Debug.Log($"HA_REVIEW tag={world.trapped} held={touchFrames} reach={tracked:F3}");
        if(pause){
            Check(peeking&&carried&&loadedAgain,"released, drew and seated a vest magazine in the stagger");
            Debug.Log($"HA_REVIEW chamber={peeking} carried={carried} seated={loadedAgain} stop={droppedAt:F2} stoppedAt={atStagger:F2} remaining={gun.loaded} charges={shifts}");
        }else Check(shifts>15,"a committed rush on uninterrupted fire");
        Check(world.AdultDown&&world.kills[0]==1&&shots>=(pause?19:21)&&supported==shots,"sustained supported fire drops the adult once");
        Check(world.health[0]>0&&world.phase==Phase.Field,"farm remains playable after the kill");
        Debug.Log($"HA_PADDOCK_END shots={shots} supported={supported} down={world.AdultDown} time={fallTime:F2} hp={adult.hp:F2} range={GroundDistance(at,adult.pos):F2} blocked={unblocked} peak={peak:F3} checks={checks} failed={failed}");
        Application.Quit();
    }
}
}
#endif
