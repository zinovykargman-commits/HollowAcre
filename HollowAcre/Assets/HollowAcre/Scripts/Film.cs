#if ACRE_QA
using UnityEngine;
using System;
using System.Collections;
using System.IO;
using HollowAcre.Net;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
namespace HollowAcre {
// Capture the runtime's animation, body rig and weapons, driven by repeatable controller paths.
public partial class Operation {
    const int fps=60,W=1600,H=900;
    // QA only. Stream the original RGB rows to the local preview encoder
    // instead of materialising 15 GB of transient frames across two reels.
    sealed class FrameTake : IDisposable {
        readonly System.Diagnostics.Process encoder;
        readonly Stream sink;
        internal FrameTake(string dir,string key,int width=W,int height=H,int rate=fps){
            string exe=Environment.GetEnvironmentVariable("ACRE_CAPTURE_ENCODER");
            if(string.IsNullOrEmpty(exe)){
                sink=new FileStream(Path.Combine(dir,key+".rgb"),FileMode.Create,FileAccess.Write,FileShare.Read,4194304);
                return;
            }
            if(!Path.IsPathRooted(exe)||!File.Exists(exe)||!Path.GetFileName(exe).StartsWith("ffmpeg",StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Missing local FFmpeg");
            string fade=key=="station"?"0.148,fade=t=out:st=25.59:d=0.119":"0.29,fade=t=out:st=31.03:d=0.041";
            string transitions=key=="spillrun"?"":",fade=t=in:st=0:d="+fade;
            string args=$"-v error -y -f rawvideo -video_size {width}x{height} -framerate {rate} -pixel_format rgb24 -i pipe:0 "+
                "-vf vflip"+transitions+",scale=in_range=full:out_range=tv:out_color_matrix=bt709,format=yuv420p "+
                "-c:v libx264 -preset veryfast -crf 17 -threads 6 -pix_fmt yuv420p -colorspace bt709 -color_primaries bt709 "+
                "-color_trc bt709 -an "+key+".video.mp4";
            encoder=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe,args) {
                WorkingDirectory=dir,UseShellExecute=false,RedirectStandardInput=true,CreateNoWindow=true
            });
            sink=encoder.StandardInput.BaseStream;
        }
        public void Write(byte[] bytes,int at,int length)=>sink.Write(bytes,at,length);
        public void Dispose(){
            sink.Dispose();
            if(encoder==null)return;
            if(!encoder.WaitForExit(30000)||encoder.ExitCode!=0)throw new IOException("Preview encoder did not finish");
            encoder.Dispose();
        }
    }
    const float fdt=1f/fps;
    float screenTime;
    StreamWriter recorded;
    static float EaseAt(float t,float start,float end)=>Mathf.SmoothStep(0,1,InverseLerp(start,end,t));
    static float Band(float t,float a,float b,float c,float d)=>EaseAt(t,a,b)*(1-EaseAt(t,c,d));
    static Vector3 At(float x,float y,float z)=>new Vector3(x,y,z);
    void Lens(Vector3 pos,Vector3 aim,float fov,float light){
        eye.transform.position=pos;eye.transform.LookAt(aim);eye.fieldOfView=fov;
        Shader.SetGlobalVector("_EyeLamp",new Vector4(pos.x,pos.y-.073f,pos.z,light));
        Shader.SetGlobalVector("_LampAxis",eye.transform.forward);
        Shader.SetGlobalVector("_LampRight",eye.transform.right);
    }
    void Record(string key){
        recorded.WriteLine(FormattableString.Invariant($"{screenTime:F4} {key}"));
    }
    IEnumerator Film(bool rushes){
        Application.targetFrameRate=-1;
        var beforePhysics=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
        string path=Review.Dir; Directory.CreateDirectory(path);
        var cam=eye.transform;
        var r=pilot.r;var l=pilot.l;
        weather.Clear();weather.fade=0;
        ui.Hide();body.root.gameObject.SetActive(false);
        var teamA=new Teammate(farm.root,1);var teamB=new Teammate(farm.root,2);
        var animal=foes[0];
        var m=world.beings[0];
        int section=-1;
        int frames=(int)(31.5f*fps);
        float[] cuts={0,4.60f,9.98f,13.46f,17.56f,21.66f,24.86f,27.58f};
        float[] samples={.13f,1.98f,4.53f,4.74f,6.68f,9.86f,10.1f,11.72f,13.28f,
            13.51f,13.71f,14.18f,14.55f,14.85f,15.07f,15.35f,15.67f,16.03f,16.44f,16.78f,17.12f,17.43f,
            17.62f,17.81f,18.28f,18.65f,18.95f,19.17f,19.45f,19.77f,20.13f,20.54f,20.88f,21.22f,21.53f,
            21.7f,23.1f,24.8f,24.93f,25.87f,26.23f,26.63f,27.10f,27.54f,
            27.67f,28.25f,28.84f,29.22f,29.88f,30.41f,30.90f,31.14f,31.25f,31.42f};
        int index=0;
        gun.onShot=(pos,axis,t)=>{weather.Shot(pos,axis,t==2);Record(t==1?"pistol":"carbine");};
        gun.onMechanism=Record;
        var rt=rushes?null:new RenderTexture(W,H,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){antiAliasing=4};
        var frame=rushes?null:new Texture2D(W,H,TextureFormat.RGB24,false);
        byte[] raw=rushes?null:new byte[W*H*3];
        using(recorded=new StreamWriter(Path.Combine(path,"events.txt")))
        using(var stream=rushes?null:new FrameTake(path,"frames")){
            for(int i=0;i<frames;i++){
                screenTime=i*fdt;
                int part=0;
                while(part<cuts.Length-1 && screenTime+1e-4f>=cuts[part+1])part++;
                float t=screenTime-cuts[part],u=part==cuts.Length-1?t/(31.5f-cuts[part]):t/(cuts[part+1]-cuts[part]);
                if(part!=section){
                    section=part;
                    bool sceneActive=part!=0;
                    armory.root.gameObject.SetActive(!sceneActive);farm.root.gameObject.SetActive(sceneActive);
                    teamA.Hide();teamB.Hide();body.root.gameObject.SetActive(false);
                    gun.Equip(0);
                    weather.Clear();weather.fade=0;
                    if(part==0)sound.Brief(.01f);
                    if(part==1){sound.StopBrief();world.BeginField();scene.Reset();}
                    if(part==3||part==4){
                        gun.Equip(part==3?1:2);gun.PrepareLastRound();
                        body.root.gameObject.SetActive(true);
                        pilot.r.first=false;pilot.r.trigger=0;l.squeeze=0;
                        pilot.r.squeeze=1;pilot.r.Edges();
                        var opening=Quaternion.Euler(-2.4f,4.1f,1.63f);
                        r.pose=new Pose(At(1.977f,1.465f,part==3?-10.105f:-10.29f),opening);r.aim=opening;
                        gun.DrawForReel();
                    }
                    if(part==5||part==6||part==7){
                        animal.Hide();
                        m.pos=At(.31f,0,22.272f);m.yaw=171;m.speed=0;
                        m.Enter(part==6?BehaviourState.Retch:BehaviourState.Listen);
                        for(int x=0;x<19;x++)animal.Tick(m,fdt,screenTime+x*fdt);
                    }
                    Physics.SyncTransforms();
                }
                world.time=screenTime;
                if(part==0){
                    Vector3 view=At(.825f-.53f*u,1.553f+.122f*u,-79.255f+1.925f*u);
                    Lens(view,At(-.231f,1.849f-.259f*u,-75.234f),39.71f-7.14f*u,0);
                    officer.Tick(view,fdt,t,true);armory.UpdateHalos(view);
                }else if(part==1){
                    Vector3 view=At(-.228f+u*.784f,1.55f+.025f*EaseAt(t,.32f,4.34f),-19.97f+t*1.484f);
                    Lens(view,At(.394f+.978f*Band(t,.21f,2.17f,2.76f,5.33f),2.264f+.129f*EaseAt(t,.4f,4.1f),.686f),49.7f,.47f);
                    WalkIntoYard(teamA,At(-.986f-.461f*t,0,-17.374f+t*1.963f),-17.1f,view,1,t);
                    WalkIntoYard(teamB,At(.991f+.524f*t,0,-16.36f+t*2.077f),21.88f,view,2,t);
                }else if(part==2){
                    Vector3 q=Plan.Nests[1];
                    var p=q+At(-1.473f+.788f*u,1.216f-.397f*u,2.18f-.82f*u);
                    Lens(p,q+At(-.057f,.594f,.054f),42.9f-.97f*u,.37f);
                    world.chill[1]=EaseAt(t,.35f,2.58f);
                    if(t>2.58f)world.ice=2;
                }else if(part==3||part==4){
                    ReloadFrame(part-2,t);
                }else{
                    Threat(part,t,u,animal,m);
                }
                if(part>0){
                    if(part!=3&&part!=4){
                        var displayLamp=Shader.GetGlobalVector("_EyeLamp");
                        weather.Tick(fdt,eye,true,true,screenTime,0,0);
                        Shader.SetGlobalVector("_EyeLamp",displayLamp);
                    }
                    farm.UpdateHalos(cam.position);
                    scene.Tick(world,cam.position,fdt,animal);
                }
                if(part==3||part==4){Physics.SyncTransforms();Physics.Simulate(fdt);}
                if(rushes&&(index>=samples.Length||screenTime+.0001f<samples[index]))continue;
                yield return null;
                if(rushes){
                    Review.Shoot(eye,"still"+(index++).ToString("D2"),992,558);
                }else{
                    var previous=RenderTexture.active;
                    eye.targetTexture=rt;eye.Render();RenderTexture.active=rt;
                    frame.ReadPixels(new Rect(0,0,W,H),0,0,false);
                    frame.GetRawTextureData<byte>().CopyTo(raw);stream.Write(raw,0,raw.Length);
                    eye.targetTexture=null;RenderTexture.active=previous;
                    if(i%120==0)Debug.Log("HA_ROLL "+i+" / "+frames);
                }
            }
        }
        if(rt){rt.Release();Destroy(rt);Destroy(frame);}
        Physics.simulationMode=beforePhysics;
        Debug.Log($"HA_REEL_END {frames} at {fps} rushes={rushes} checks={checks} failed={failed}");
        Application.Quit();
    }
    void WalkIntoYard(Teammate actor,Vector3 pos,float yaw,Vector3 view,int who,float t){
        var face=Quaternion.Euler(0,yaw,0);
        // Let one operator check the flank while the lead holds the lane.
        // Derive weapon weight and head settling from the same foot cycle.
        float stride=5.433f*(who==1?2.02f:2.14f)*t;
        float glance=who==1?-14*Band(t,.57f,1.71f,2.04f,3.41f):16*Band(t,1.63f,2.71f,3.22f,4.37f);
        var gunQ=face*Quaternion.Euler(8.2f+.54f*Sin(stride),1+glance*.35f,-1.1f*Sin(stride));
        var point=pos+face*At(.187f+.009f*Sin(stride),1.267f+.005f*Cos(stride*2),.307f);
        var h=pos+Y*1.665f;
        var look=face*Quaternion.Euler(.69f+.98f*EaseAt(t,.17f,1.42f),glance,0);
        var pp=new PlayerPose{root=pos,height=1.665f,head=h,headRot=look,yaw=yaw,
            gun=2,gunPos=point,gunRot=gunQ,ammo=30,mags=7,
            right=point-Y*.026f,rightRot=gunQ,left=point+gunQ*At(-.021f,.051f,.313f),leftRot=gunQ*Quaternion.Euler(-6,7,69),
            flags=Suit.GripL|Suit.GripR|Suit.Torch|Suit.Support|Suit.SeatedMag|Suit.Charged};
        actor.Tick(pp,who==1?"WREN":who==2?"MOSS":"LANE",view,fdt,sound,weather,100);
    }

    void ReloadFrame(int which,float t){
        Vector3 o=At(1.84f,0,-10.631f);
        var v=gun.view;
        bool rifle=which==2;
        var l=pilot.l;var r=pilot.r;
        float busy=Band(t,.35f,.811f,3.31f,3.82f);
        var ready=At(.137f,1.465f,rifle?.341f:.526f);
        var raised=At(.171f,1.335f,rifle?.415f:.466f);
        var pos=o+Vector3.Lerp(ready,raised,busy)+Y*.008f*Sin(t*2.38f)+X*.004f*Sin(t*4.16f);
        var aim=Quaternion.Euler(-2.4f-busy*11.51f,4.1f+busy*5.29f,1.63f-busy*(rifle?14.51f:21f));
        r.pose=new Pose(pos,aim);r.aim=aim;
        var p=new PlayerPose{root=o,yaw=0,health=100,height=1.676f,head=o+At(.048f,1.676f,.019f),headRot=Quaternion.Euler(9,0,0),right=pos,rightRot=aim,left=l.pose.position,leftRot=Quaternion.identity};
        body.Fit(p,fdt,0,false);
        body.kit.Show("Helmet",true);
        var angle=Quaternion.Euler(10+busy*18,4.4f+busy*3,-2.4f*busy);
        body.head.SetPositionAndRotation(body.core.TransformPoint(0,.637f,.008f+.018f*busy),angle);
        var pocket=body.slots[0].position;
        Vector3 well=v.well.position,entry=well+v.root.rotation*v.withdraw*(v.removeLength+.046f);
        var rest=pos+aim*(rifle?At(-.025f,.034f,.297f):At(-.064f,-.025f,.049f));
        var rack=v.pull.position;
        var palm=Vector3.Lerp(rest,pocket,EaseAt(t,.401f,1.044f));
        var outwards=Vector3.Lerp(pocket,entry,EaseAt(t,1.121f,1.805f));
        outwards+=At(-.141f,.075f,.017f)*Band(t,1.125f,1.415f,1.42f,1.802f);
        if(t>1.12f)palm=outwards;
        if(t>1.806f)palm=Vector3.Lerp(entry,well-aim*Y*.026f,EaseAt(t,1.806f,2.04f));
        if(t>2.115f){
            var around=well+aim*At(-.211f,.117f,-.092f);
            palm=Vector3.Lerp(palm,around,EaseAt(t,2.115f,2.416f));
            palm=Vector3.Lerp(palm,rack,EaseAt(t,2.419f,2.762f));
        }
        if(t>2.87f){
            palm=rack-aim*Z*(v.pullLength*1.17f*EaseAt(t,2.87f,3.065f));
            var off=pos+aim*At(-.194f,.214f,-.023f);
            palm=Vector3.Lerp(palm,off,EaseAt(t,3.12f,3.383f));
            palm=Vector3.Lerp(palm,rest,EaseAt(t,3.385f,3.768f));
        }
        l.aim=aim;l.pose=new Pose(palm,aim*Quaternion.Euler(0,0,-61*Band(t,2.16f,2.639f,3.126f,3.541f)));
        l.squeeze=(t>=1.074f&&t<2.11f)||(t>=2.788f&&t<3.101f)||(t>.024f&&t<.405f)||t>3.745f?1:0;
        r.trigger=(t>.234f&&t<.314f)||(t>3.876f&&t<3.968f)?1:0;r.first=t>.750f&&t<.805f;
        l.Edges();r.Edges();p.left=palm;p.leftRot=l.pose.rotation;
        p.flags=(l.grab?Suit.GripL:0)|(r.fire?Suit.TriggerR:0);
        gun.Tick(fdt,ref p,true);p.flags|=Suit.EncodeInputs(l,r);body.Arms(p,fdt);
        Vector3 look=pos+aim*(rifle?At(-.042f,.046f,.12f):At(-.023f,.054f,.048f));
        Vector3 cat=pos+(rifle?At(.862f,.222f,.385f):At(.512f,.08f,.364f));
        float a=Band(t,.851f,1.237f,1.253f,1.876f);
        cat+=At(.092f,.131f,.147f)*a;
        look=Vector3.Lerp(look,pocket+Y*.009f,a*.597f);
        look+=At(0,-.087f,.021f)*Band(t,1.318f,1.619f,1.936f,2.38f);
        look+=At(.017f,.051f,-.078f)*Band(t,2.41f,2.696f,3.101f,3.517f);
        cat+=At(-.048f,.059f,.01f)*EaseAt(t,2.116f,3.021f);
        if(!rifle)cat+=At(-.048f,.012f,.022f)*uprise(t);
        else cat+=At(-.122f,.117f,-.844f)*EaseAt(t,2.18f,3.01f);
        float uprise(float frameTime)=>EaseAt(frameTime,.29f,3.7f);
        Lens(cat,look,(rifle?36.9f:35.9f)+a*8,0);
        weather.Tick(fdt,eye,true,true,t,0,0);
        Shader.SetGlobalVector("_EyeLamp",new Vector4(cat.x,cat.y-.214f,cat.z,.431f));
        Shader.SetGlobalVector("_LampAxis",(look-cat).normalized);
        if(Abs(t-.333333f)<.0081f)Check(gun.locked&&!gun.chamber&&gun.supporting,"last round while supported "+which);
        if(Abs(t-3.25f)<.0081f)Check(gun.chamber&&gun.loaded==gun.capacity,"recorded reload "+which);
        if(Abs(t-4f)<.0081f)Check(!gun.locked&&gun.loaded==gun.capacity-1,"recorded shot "+which);
    }
    void Threat(int part,float t,float u,Specimen a,Creature m){
        Vector3 pos;Vector3 target;float light,lens;
        if(part==5){
            pos=At(.91f-.61f*u,1.628f-.034f*EaseAt(t,.64f,2.42f),14.48f+u*2.36f);
            target=At(Lerp(-4.71f,.33f,EaseAt(t,.62f,2.503f)),1.477f+.32f*u,22.456f);
            light=.21f+.44f*EaseAt(t,1.17f,2.84f);
            lens=56.47f-6.12f*u;m.yaw=163+15*EaseAt(t,1.64f,2.57f);
        }else if(part==6){
            pos=At(3.835f-.703f*u,1.18f+.157f*u,18.103f+.38f*u);
            target=At(.258f,1.533f-.252f*EaseAt(t,1.25f,1.994f),21.52f);
            light=.486f;lens=44.7f;m.yaw=171;
            if(t>1.386f&&t<1.411f){
                var c=world.eggs[0];c.source=-1;c.live=true;c.left=10.6f;
                c.spot=m.pos+Quaternion.Euler(0,m.yaw,0)*Z*1.52f;
            }
            if(world.eggs[0].live)world.eggs[0].left-=fdt;
        }else{
            float run=EaseAt(t,.49f,1.38f)-EaseAt(t,2.411f,2.572f);
            BehaviourState state=t<.47f?BehaviourState.Listen:t<1.08f?BehaviourState.Stalk:t<2.559f?BehaviourState.Chase:t<3.233f?BehaviourState.Windup:t<3.565f?BehaviourState.Strike:BehaviourState.Recover;
            if(state!=m.state){m.Enter(state);Record(state.ToString());}
            m.yaw=180;m.speed=state==BehaviourState.Strike?3.31f:run*2.931f;
            m.pos.z-=fdt*m.speed;
            pos=At(.437f-.081f*EaseAt(t,1.93f,3.4f),1.58f+.033f*EaseAt(t,1.73f,2.52f),15.016f-.647f*EaseAt(t,1.84f,3.762f));
            target=m.pos+Y*(1.637f+.321f*EaseAt(t,1.723f,3.377f));
            light=.68f+.1f*Sin(7.12f*t);lens=39.84f+16.91f*EaseAt(t,2.14f,3.62f);
            if(t>3.5f){target.y-=.351f*EaseAt(t,3.5f,3.92f);pos.z-=.156f*EaseAt(t,3.5f,3.92f);}
            world.eggs[0].left-=fdt;
        }
        Lens(pos,target,lens,light);
        m.age+=fdt;m.gaze=pos;a.Tick(m,fdt,screenTime);
        if(a.step)Record("foot");
    }
}
}
#endif

