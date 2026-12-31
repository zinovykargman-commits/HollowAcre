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
    // Dock the renderer only while collecting a QA replay. Stream one RGB
    // frame at a time and save Unity's own stereo mix beside it.
    sealed class FieldTake:IDisposable {
        const int W=1280,H=720;
        readonly Camera camera;
        readonly bool rushes;
        readonly RenderTexture graphics;
        readonly Texture2D image;
        readonly byte[] bytes;
        readonly int channels,sampleRate;
        readonly FrameTake video;
        readonly FileStream mix;
        int samples,frames;
        float peak,volume;
        public FieldTake(Camera source,bool proofs){
            camera=source;rushes=proofs;
            if(proofs)return;
            string path=Review.Dir;Directory.CreateDirectory(path);
            graphics=new RenderTexture(W,H,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){antiAliasing=4};
            image=new Texture2D(W,H,TextureFormat.RGB24,false);bytes=new byte[W*H*3];
            var opts=AudioSettings.GetConfiguration();
            channels=opts.speakerMode==AudioSpeakerMode.Stereo?2:1;sampleRate=opts.sampleRate;
            video=new FrameTake(path,"spillrun",W,H,30);
            mix=File.Create(Path.Combine(path,"spillrun.pcm"));volume=AudioListener.volume;
            if(!AudioRenderer.Start())throw new IOException("No stereo mix");
            AudioListener.volume=1;
        }
        public void Add(){
            if(rushes){Review.Shoot(camera,"sample-"+frames.ToString("D3"),864,486);frames++;return;}
            var active=RenderTexture.active;var saved=camera.targetTexture;
            camera.targetTexture=graphics;camera.Render();RenderTexture.active=graphics;
            image.ReadPixels(new Rect(0,0,W,H),0,0,false);
            image.GetRawTextureData<byte>().CopyTo(bytes);video.Write(bytes,0,bytes.Length);
            camera.targetTexture=saved;RenderTexture.active=active;
            int n=AudioRenderer.GetSampleCountForCaptureFrame()*channels;
            if(n>0){
                using(var data=new NativeArray<float>(n,Allocator.Temp,NativeArrayOptions.ClearMemory)){
                    if(AudioRenderer.Render(data)){
                        var mixed=data.ToArray();for(int j=0;j<mixed.Length;j++)peak=Max(Abs(mixed[j]),peak);
                        var dst=new byte[n*4];Buffer.BlockCopy(mixed,0,dst,0,dst.Length);
                        mix.Write(dst,0,dst.Length);samples+=n;
                    }
                }
            }
            ++frames;
        }
        public void Dispose(){
            if(rushes)return;
            AudioRenderer.Stop();AudioListener.volume=volume;
            mix.Dispose();video.Dispose();graphics.Release();UnityEngine.Object.Destroy(graphics);UnityEngine.Object.Destroy(image);
            File.WriteAllText(Path.Combine(Review.Dir,"spillrun.info"),$"{W} {H} 30 {frames} {sampleRate} {channels} {samples}");
            Debug.Log($"HA_MOVIE stereo={channels} fps=30 frames={frames} peak={peak:F3}");
        }
    }

    IEnumerator HotTake(bool rushes,bool wet){
        const float dt=1f/60;
        var oldPhysics=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;Time.captureFramerate=30;
        yield return null;yield return null;
        Sim(63);Click("solo");Click(wet?"water":"farm");Click("deploy");Sim(29);sound.StopBrief();
        world.BeginField();ApplyState();world.time=5.81f;
        foreach(var c in world.beings)c.Enter(BehaviourState.Inactive);
        world.searchAt=world.spawnTime=95;
        var baseAt=wet?At(-14f,0,-10.9f):At(-2.37f,0,-12.01f);
        var floor=baseAt;
        Position(baseAt,floor+Y*1.12f+Z*4.53f);
        pilot.l.squeeze=pilot.r.squeeze=pilot.l.trigger=pilot.r.trigger=0;lamp=wet;
        gun.Equip(wet?1:2);sound.QuietVoice();weather.fade=0;eye.fieldOfView=69;
        for(int i=0;i<27;i++)Sim(1,dt);
        var actor=world.beings[0];
        // Initial actor mark. All sensory response, pathing and damage below
        // use the live simulation. Never freeze an actor to frame a shot.
        actor.hp=wet?2:Mission.AdultLife;actor.pos=baseAt+(wet?At(-3.524f,0,9.84f):At(.81f,0,11.441f));
        actor.yaw=175;actor.victim=-1;actor.speed=0;
        actor.gaze=baseAt+Y*1.43f;actor.Enter(BehaviourState.Listen);
        var stick=world.signals[0];
        float pitch=6,yaw=0,tilt=0,pan=0;
        float fHit=-1,firstTurn=-1,nearest=100,litAt=-1;
        int spills=0,braced=0;
        bool diverted=false,repelled=false,safe=true;
        float initialHeight=pilot.p.head.y;
        UnityEngine.Random.InitState(7713);
        using(var record=new FieldTake(eye,rushes)){
            int steps=wet?626:798;
            for(int i=0;i<steps;i++){
                float t=i*dt;
                var shoulder=Quaternion.Euler(0,Clamp(yaw,-26,35),0);
                float handUp=EaseAt(t,1.481f,2.31f);
                float glance=Band(t,.483f,1.283f,1.483f,2.494f);
                float look=Band(t,1.619f,2.51f,3.31f,4.18f);
                // Crouch and sidestep out of the launcher's last sightline.
                var goal=wet?baseAt+Z*(.872f*EaseAt(t,3.41f,4.89f)-1.368f*EaseAt(t,6.31f,8.71f)):
                    baseAt+X*(4.395f*EaseAt(t,4.773f,9.4f))+Z*1.638f*EaseAt(t,6.03f,9.98f);
                floor=Pilot.Move(floor,Vector3.ClampMagnitude(goal-floor,1.684f*dt),1.64f,out bool block);
                var at=floor+Y*(1.673f-(wet?.101f:.412f)*EaseAt(t,4.41f,5.621f));
                var target=actor.pos+Y*(wet?.31f:1.41f);
                if(stick.mode==4)target=Vector3.Lerp(target,stick.at+Y*(wet?.146f:.401f),.272f*Band(t,4.32f,5.38f,7.91f,9.68f));
                var forward=target-at;
                if(wet&&t<3.11f)forward=Vector3.Lerp(Z*5-Y*.372f,forward,EaseAt(t,1.86f,3.11f));
                float toward=Atan2(forward.x,forward.z)*Rad2Deg;
                float lean=-Atan2(forward.y,Max(.17f,Flat(forward).magnitude))*Rad2Deg;
                float h=LerpAngle(LerpAngle(toward,-13f,look),-33.7f,glance);
                float p=Lerp(Lerp(lean,19f,look),70.1f,glance);
                yaw=SmoothDampAngle(yaw,h,ref pan,.163f,95,dt);
                pitch=SmoothDampAngle(pitch,p,ref tilt,.15f,108,dt);
                var view=Quaternion.Euler(pitch,yaw,0);
                Position(floor,at+view*Z*4);pilot.p.head=at;pilot.p.headRot=view;pilot.p.yaw=yaw;
                float draw=EaseAt(t,.528f,1.146f);
                float aim=EaseAt(t,4.612f,5.56f);
                var ready=at+shoulder*At(.289f,-.441f,.362f);
                var raised=at+view*At(.157f,-.251f,.364f);
                var gunHand=Vector3.Lerp(gun.hip,Vector3.Lerp(ready,raised,aim),draw);
                var q=Quaternion.Slerp(Quaternion.Euler(58,0,0),Quaternion.Slerp(shoulder*Quaternion.Euler(25,13,6),view*Quaternion.Euler(9,-6,2),aim),draw);
                pilot.r.pose=new Pose(gunHand,q);pilot.r.aim=q;pilot.r.squeeze=t>.339f?1:0;
                var pocket=SignalStick.Pocket(body);
                var outboard=at+At(-.223f,-.344f,.401f);
                var left=Vector3.Lerp(at+At(-.34f,-.595f,.226f),pocket,EaseAt(t,.44f,1.167f));
                left=Vector3.Lerp(left,outboard,handUp);
                float load=EaseAt(t,3.157f,3.671f);
                var low=at+At(-.392f,-.619f,-.074f);
                left=Vector3.Lerp(left,low,load);
                float arc=Clamp01((t-3.684f)/.207f);
                left+=(wet?At(-.338f,.237f,.39f):At(.032f,.453f,.684f))*arc;
                float join=EaseAt(t,4.084f,5.279f);
                var port=gunHand+q*(gun.view.rest.localPosition+(wet?At(-.031f,-.011f,.004f):Vector3.zero));
                left=Vector3.Lerp(left,port,join);
                var leftRot=Quaternion.Slerp(Quaternion.Euler(47,0,0),Quaternion.Euler(6,21,17),handUp);
                leftRot=Quaternion.Slerp(leftRot,Quaternion.Euler(9,-6,23),load);
                leftRot=Quaternion.Slerp(leftRot,q*Quaternion.Euler(0,6,wet?21:-27),join);
                pilot.l.pose=new Pose(left,leftRot);pilot.l.aim=leftRot;
                pilot.l.squeeze=t>1.257f&&t<3.887f||t>5.34f?1:0;
                pilot.l.trigger=t>2.512f&&t<2.707f?1:0;
                Sim(1,dt);Physics.SyncTransforms();Physics.Simulate(dt);
                if(!wet&&t>5.6f)ui.Hide();
                if(stick.Live(world.time)&&litAt<0)litAt=t;
                if(stick.mode==4&&fHit<0)fHit=t;
                if(stick.mode==3)spills++;
                if(gun.supporting)braced++;
                if(t>.683f&&!gun.inHand)safe=false;
                if(world.distracted==0){diverted=true;if(firstTurn<0)firstTurn=t;}
                if(world.repelled!=0)repelled=true;
                nearest=Min(nearest,GroundDistance(floor,actor.pos));
                if(i%60==0)Debug.Log($"HA_SIGNALFRAME t={t:F1} signal={stick.mode} at={stick.at} animal={actor.pos} act={actor.state} diverted={world.distracted} left={world.repelled} hp={world.health[0]:F0}");
                if((i&1)==0||rushes&&i%24!=1)continue;
                yield return null;record.Add();
            }
        }
        Check(litAt>2&&fHit>3.89f&&spills>=7,"lit in hand then released on real controller history");
        Check(safe&&braced>42&&world.fired[0]==0,"opposite gun holds and support grip returns");
        Check(wet?repelled:diverted&&world.distracted==-1,"physical reaction and recovery");
        Check(world.phase==Phase.Field&&Abs(initialHeight-1.68f)<.2f,"field remains playable");
        Debug.Log($"HA_HOT_END wet={wet} lit={litAt:F3} land={fHit:F3} air={spills} turn={firstTurn:F3} closest={nearest:F3} support={braced} deflected={repelled} checks={checks} failed={failed}");
        Physics.simulationMode=oldPhysics;Application.Quit();
    }
}
}
#endif
