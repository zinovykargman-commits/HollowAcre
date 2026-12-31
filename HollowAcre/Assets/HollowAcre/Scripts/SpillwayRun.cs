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
    // One take in the west gallery. Only the starting marks and controller
    // trajectories are staged. Movement, contact, ballistics, damage, the
    // station machinery and both animals use the field simulation.
    IEnumerator SpillwayRun(bool rushes){
        const int width=1280,height=720,rate=30,frames=24*rate;
        const float dt=1f/(rate*2);
        bool quiet=Array.IndexOf(Environment.GetCommandLineArgs(),"-feather")>=0;
        var oldPhysics=Physics.simulationMode;
        Physics.simulationMode=SimulationMode.Script;
        QualitySettings.vSyncCount=0; Application.targetFrameRate=-1;
        Time.captureFramerate=rate;
        yield return null;yield return null;
        Sim(64);Click("solo");Click("water");Click("deploy");
        Sim(33);sound.StopBrief();
        world.BeginField();ApplyState();world.time=3.1f;
        var start=At(-18.41f,0,-13.56f);
        var pump=LowWater.Pumps[0];
        var floor=start;
        float heading=62,pitch=9,pan=0,tilt=0;
        var view=Quaternion.Euler(pitch,heading,0);
        var wrist=view*Quaternion.Euler(14,-5,4);
        var gaze=start+Y*1.64f+view*Z*4;
        var at=start+Y*1.64f;
        Position(floor,gaze);
        pilot.r.squeeze=1;pilot.l.squeeze=0;pilot.r.trigger=0;
        pilot.r.pose=new Pose(at+view*At(.192f,-.284f,.383f),wrist);
        gun.Equip(1);gun.DrawForReel();lamp=true;
        sound.StopBrief();sound.QuietVoice();weather.fade=0;
        // Give tracking and the physical grip time to settle before the take.
        for(int n=0;n<28;n++){Sim(1,dt);Physics.SyncTransforms();Physics.Simulate(dt);}
        Check(world.deep&&world.phase==Phase.Field&&gun.inHand,"station and live sidearm");
        void Mark(int j,Vector3 pos,BehaviourState state){
            var a=world.beings[j];
            a.pos=pos;a.yaw=Atan2(floor.x-pos.x,floor.z-pos.z)*Rad2Deg;
            a.gaze=floor;a.victim=state==BehaviourState.Chase?0:-1;
            a.speed=a.flinch=0;a.Enter(state);
        }
        Mark(0,At(-14.47f,0,-4.88f),BehaviourState.Chase);
        Mark(1,At(-3.64f,0,-6.38f),BehaviourState.Listen);
        world.beings[2].Enter(BehaviourState.Inactive);
        world.beings[3].Enter(BehaviourState.Inactive);
        world.searchAt=1000;
        var tongue=gun.view.root.InverseTransformPoint(gun.view.muzzle.position);
        tongue.z=0;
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
        int samples=0,stills=0,track=-1,lastFired=world.fired[0],lastKilled=world.kills[0];
        int previousShots=lastFired,firstKills=lastKilled;
        float acquisition=0,fireAfter=0,fallUntil=-1,raise=0,levelError=0;
        float swing=0,maximumSpeed=0,routeLength=0;
        float lastStop=-1;
        bool firstPump=false,braced=true;int occupied=0;
        var lastPoint=floor+Z*4;
        var pumpTime=-1f;
        var recentShot=-100;
        float peak=0;
        double energy=0;
        var previousRot=view;
        var previousHead=at;
        UnityEngine.Random.InitState(86071);
        using(var rgb=rushes?null:new FrameTake(destination,"spillrun",width,height,rate))
        using(var pcm=!soundPass?null:File.Create(Path.Combine(destination,"spillrun.pcm"))){
            for(int step=0;step<2*frames;step++){
                float t=step*dt;
                int frame=step/2;
                // Walk through the arch under normal movement collision.
                float stride=EaseAt(t,0,3.81f);
                var route=At(Lerp(start.x,-14.21f,stride),0,start.z);
                route.z+=3.67f*EaseAt(t,1.37f,5.24f);
                route.z+=7.294f*EaseAt(t,5.01f,12.54f);
                route.x+=.346f*EaseAt(t,7.16f,11.85f);
                float pullback=EaseAt(t,16.57f,19.02f);
                route.x-=.208f*pullback;
                route.z-=1.802f*pullback;
                // Both takes retreat to the same mark. The pressure surge
                // can empty the west grille if it isn't bled off in time.
                route.x+=1.427f*EaseAt(t,18.36f,21.51f);
                route.z-=.716f*EaseAt(t,20.12f,22.71f);
                var next=Pilot.Move(floor,Vector3.ClampMagnitude(route-floor,dt*2.01f),1.75f,out bool obstacle);
                routeLength+=GroundDistance(next,floor);floor=next;
                if((floor-route).sqrMagnitude>.035f)occupied++;
                float lean=Band(t,11.88f,13.24f,16.78f,18.42f);
                float inspect=Band(t,13.21f,14.788f,15.127f,16.058f);
                at=floor+Y*(1.636f-.127f*lean)+Z*(.034f*lean)-X*(.079f*inspect);
                // Follow one crab until it drops. Keep the eyes on the impact
                // for a moment, letting the next threat enter from the side.
                if(track>=0&&!world.beings[track].Alive){
                    track=-1;fallUntil=t+.814f;lastStop=t;
                }
                if(track<0&&t>fallUntil&&(t<12.25f||!quiet&&t>17.932f)){
                    float near=t<12.25f?10.81f:8.74f;
                    for(int j=0;j<2;j++){
                        var a=world.beings[j];if(!a.Alive)continue;
                        var center=SurgeonPose.Get(a,j).center;
                        float d=GroundDistance(at,center);
                        if(d>=near||Physics.Linecast(at,center,Walls,QueryTriggerInteraction.Ignore))continue;
                        near=d;track=j;acquisition=t;
                    }
                }
                Vector3 advance=Vector3.Lerp(At(-12.29f,1.26f,-11.091f),At(-14.24f,.91f,-6.877f),EaseAt(t,.16f,2.91f));
                advance=Vector3.Lerp(advance,At(-14.17f,.87f,-1.58f),EaseAt(t,4.33f,7.67f));
                var nozzle=pump+At(-.501f,-.616f,-.117f);
                var after=pump+At(-.611f,-.971f,-.317f);
                var forward=Vector3.Lerp(advance,pump+At(-.084f,.137f,.017f),EaseAt(t,8.62f,12.52f));
                forward+=At(-.184f,.039f,0)*inspect;
                if(pumpTime>=0){
                    forward=Vector3.Lerp(forward,nozzle,EaseAt(t,pumpTime,pumpTime+.91f));
                    forward=Vector3.Lerp(forward,after,EaseAt(t,pumpTime+.61f,pumpTime+1.69f));
                }
                var duct=SurgeonPack.GalleryMouth(0);
                var panLeft=Vector3.Lerp(duct,Flat(duct)+At(2.037f,.37f,-1.16f),EaseAt(t,17.04f,19.3f));
                forward=Vector3.Lerp(forward,panLeft,EaseAt(t,16.492f,18.31f));
                if(track>=0){
                    var f=world.beings[track];
                    var pose=SurgeonPose.Get(f,track);
                    lastPoint=pose.center+pose.carapace*At(track==0?.134f:-.139f,.033f,-.026f)*pose.scale;
                    forward=pose.center+Y*.065f;
                }else if(t<fallUntil)forward=lastPoint;
                float velocity=track>=0?81:64;
                Vector3 demand=forward-at;
                float yawGoal=Atan2(demand.x,demand.z)*Rad2Deg;
                float pitchGoal=-Atan2(demand.y,Max(.173f,Flat(demand).magnitude))*Rad2Deg;
                heading=SmoothDampAngle(heading,yawGoal,ref pan,track>=0?.178f:.271f,velocity,dt);
                pitch=SmoothDampAngle(pitch,Clamp(pitchGoal,-24,64),ref tilt,.21f,63,dt);
                view=Quaternion.Euler(pitch,heading,0);
                Position(floor,at+view*Z*5);
                pilot.p.head=at;pilot.p.headRot=view;pilot.p.yaw=heading;
                eye.fieldOfView=66.5f;
                swing=Max(swing,Quaternion.Angle(previousRot,view)/dt);
                maximumSpeed=Max(maximumSpeed,GroundDistance(at,previousHead)/dt);
                levelError=Max(levelError,Abs((view*X).y));
                previousHead=at;previousRot=view;
                float engage=track>=0?1:t<fallUntil?.695f:0;
                raise=MoveTowards(raise,engage,dt*(engage>raise?2.4f:1.417f));
                float high=SmoothStep(0,1,raise);
                float free=Band(t,11.633f,12.638f,16.688f,18.185f);
                var hold=at+view*At(.186f-.107f*high+.025f*free,-.291f+.155f*high-.034f*free,.381f+.103f*high-.104f*free);
                var low=view*Quaternion.Euler(12.9f+6*free,-7.41f,3.7f+11.2f*free);
                var set=low;
                if(track>=0){
                    Vector3 ray=lastPoint-hold;
                    var aim=Quaternion.LookRotation(ray);
                    aim=Quaternion.LookRotation(ray-aim*tongue);
                    set=Quaternion.Slerp(low,aim,high);
                }
                wrist=Quaternion.RotateTowards(wrist,Quaternion.Slerp(wrist,set,Damp(track>=0?26f:9f,dt)),dt*235f);
                pilot.r.pose=new Pose(hold,wrist);
                pilot.r.aim=wrist;pilot.r.squeeze=1;pilot.r.trigger=0;
                float reach=Band(t,12.238f,12.992f,16.408f,16.879f);
                if(quiet)reach*=1-Band(t,13.93f,14.274f,14.81f,15.27f);
                var support=hold+wrist*(gun.view.rest.localPosition+At(-.031f,-.011f,.004f));
                var down=at+Quaternion.Euler(0,heading,0)*At(-.236f,-.499f,.282f);
                float steady=1-Band(t,11.24f,11.883f,17.188f,18.133f);
                var hand=Vector3.Lerp(down,support,steady);
                pilot.l.pose.position=Vector3.Lerp(hand,pump+At(.009f,.009f,-.089f),reach);
                pilot.l.pose.rotation=Quaternion.Slerp(wrist*Quaternion.Euler(9,14,22),Quaternion.Euler(-6,9,35),Max(reach,1-steady));
                pilot.l.aim=pilot.l.pose.rotation;pilot.l.first=false;
                // Let the pistol clear the chest pouches on the way up before
                // closing the support hand. Squeezing at low ready takes a spare.
                pilot.l.squeeze=step>=5&&(t<11.27f||t>18.473f)?1:0;
                if(track>=0&&(t<12||gun.supporting)&&t>fireAfter&&t>acquisition+.465f&&high>.96f&&gun.inHand&&!gun.blocked){
                    var muzzle=gun.view.muzzle.position;
                    var axis=gun.view.root.forward;
                    float length=Physics.Raycast(muzzle,axis,out var stop,8.3f,Walls,QueryTriggerInteraction.Ignore)?stop.distance:8.3f;
                    int hit=SurgeonPack.Trace(world,muzzle,axis,length,out bool critical,out float distance);
                    bool framed=Vector3.Dot(view*Z,(lastPoint-at).normalized)>.954f;
                    if(hit==track&&framed&&distance<(t<12?5.18f:2.477f)&&!critical){
                        pilot.r.trigger=1;fireAfter=t+.306f;
                    }
                }
                Sim(1,dt);if(t<12||t>16.26f)ui.Hide();Physics.SyncTransforms();Physics.Simulate(dt);
                if(world.fired[0]!=lastFired){
                    recentShot=frame;lastFired=world.fired[0];
                    braced&=gun.supporting&&!gun.heldMag;
                    Debug.Log($"HA_SPILL_SHOT {t:F3} frame={frame} target={track} shots={lastFired-previousShots} hp={world.beings[0].hp:F2}/{world.beings[1].hp:F2} kills={world.kills[0]} supported={gun.supporting}");
                }
                if(world.kills[0]!=lastKilled){
                    lastKilled=world.kills[0];
                    Debug.Log($"HA_SPILL_KILL {t:F3} frame={frame} kills={lastKilled-firstKills}");
                }
                if(!firstPump&&world.Cold(0)){firstPump=true;pumpTime=t;Debug.Log($"HA_SPILL_PUMP {t:F3} frame={frame}");}
                if((step&1)==0)continue;
                if(frame%60==0){
                    Debug.Log($"HA_SPILL_MARK {t:F2} eye={at} yaw={heading:F1} trigger={track} p0={world.beings[0].pos} p1={world.beings[1].pos} hold={world.chill[0]:F2} health={world.health[0]}");
                }
                if(rushes){
                    bool still=frame%21==4||frame==recentShot||frame==recentShot+3||frame==recentShot+10||frame==frames-1;
                    if(!still&&!mixing)continue;
                    yield return null;
                    if(still){Review.Shoot(eye,"spill-"+frame.ToString("D3"),864,486);stills++;}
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
                            if(frame>=recentShot&&frame<=recentShot+3)Debug.Log($"HA_SPILL_LEVEL frame={frame} peak={blockPeak:F5}");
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
        Check(world.phase==Phase.Field&&world.health[0]>0,"survive the approach");
        Check(lastKilled-firstKills==(quiet?2:3)&&lastFired-previousShots==(quiet?4:6),"two hits per crab on the chosen start");
        Check(quiet?world.Cushioned(0)&&!world.Knocked(0):world.Knocked(0)&&!world.Cushioned(0),"starter responds to grip release");
        Debug.Log($"HA_PUMP quiet={world.balanced} knocked={world.kicked} health={world.health[0]}");
        Check(braced,"support grip on every shot");
        Check(firstPump,"hand activates the west intake");
        Check(levelError<.0001f&&swing<150&&maximumSpeed<2.1f,"level travel");
        Check(!soundPass||samples>23*config.sampleRate*channels&&peak>.008f,"field audio rendered");
        if(mixing)Debug.Log($"HA_SPILL_AUDIO peak={peak:F5} rms={Math.Sqrt(energy/Max(1,samples)):F6}");
        Debug.Log($"HA_SPILL_END stills={stills} samples={samples} shots={lastFired-previousShots} kills={lastKilled-firstKills} defeated={lastStop:F2} pump={pumpTime:F2} blocked={occupied} route={routeLength:F2} maxSpeed={maximumSpeed:F2} pan={swing:F2} roll={levelError:F6} checks={checks} failed={failed}");
        Application.Quit();
    }
}
}
#endif
