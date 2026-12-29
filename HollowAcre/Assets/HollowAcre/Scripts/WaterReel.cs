#if ACRE_QA
using System;
using System.Collections;
using System.IO;
using Unity.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
namespace HollowAcre {
// Preview. All frames come from the same scene, hand solver, AI, field mix
// and mission interactions as the player. Cut between repeatable test setups.
public partial class Operation {
    void CrewLens(Vector3 at,Vector3 target,float degrees,bool gunUp=false){
        Position(at,target);
        var q=Quaternion.LookRotation(target-at);
        pilot.p.head=at;pilot.p.headRot=q;
        pilot.p.yaw=Kinetics.Angle(q,pilot.p.yaw);
        var yaw=Quaternion.Euler(0,pilot.p.yaw,0);
        pilot.l.pose=new Pose(at+yaw*At(-.231f,-.506f,.263f),yaw*Quaternion.Euler(46,0,0));
        pilot.r.pose=new Pose(at+q*At(.196f,-.202f,.318f),q*Quaternion.Euler(gunUp?8:32,-6,5));
        pilot.r.aim=pilot.r.pose.rotation;pilot.l.aim=pilot.l.pose.rotation;
        eye.fieldOfView=degrees;
    }
    void Alone(int keep=-1){
        for(int k=0;k<4;k++)if(k!=keep){
            world.beings[k].hp=0;world.beings[k].Enter(BehaviourState.Inactive);
        }
        world.searchAt=1000;
    }
    IEnumerator WaterReel(bool rushes){
        Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;
        var prev=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
        bool mixing=Array.IndexOf(Environment.GetCommandLineArgs(),"-mix")>=0;
        Time.captureFramerate=fps/2;
        yield return null;yield return null;
        Sim(64);Click("solo");Click("water");Click("deploy");
        Sim(33);world.time=8.03f;sound.StopBrief();sound.QuietVoice();
        var partner=new Teammate(drain.root,1);
        var wing=new Teammate(drain.root,2);
        var format=AudioSettings.GetConfiguration();
        int channelCount=format.speakerMode==AudioSpeakerMode.Stereo?2:1;
        string path=Review.Dir;Directory.CreateDirectory(path);
        var target=rushes||mixing?null:new RenderTexture(W,H,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){antiAliasing=4};
        var pixels=rushes||mixing?null:new Texture2D(W,H,TextureFormat.RGB24,false);
        var output=rushes||mixing?null:new byte[W*H*3];
        bool capture=!rushes&&AudioRenderer.Start();Check(rushes||capture,"acquire sound buffer");
        if(capture)AudioListener.volume=1;
        int written=0,cursor=0,stage=-1;
        var timing=new[]{0,240,489,781,1077,1278,1551};
        var head=At(-2.34f,3.38f,-5);
        using(var file=rushes||mixing?null:new FrameTake(path,"station"))
        using(var audio=rushes?null:File.Create(Path.Combine(path,"station.pcm"))){
            for(int i=0;i<timing[timing.Length-1];i++){
                if(i==timing[stage+1]){
                    stage++;partner.Hide();wing.Hide();
                    if(stage==1){
                        world.BeginField();ApplyState();world.time=5;Alone();lamp=true;
                        world.protect[0]=60;
                        for(int a=0;a<54;a++)Sim(1,fdt);
                        sound.StopBrief();
                    }
                    if(stage==2){
                        world.ice=1;world.chill[0]=1;
                        Check(world.phase==Phase.Field,"station active");
                    }
                    if(stage==3){
                        Check(world.pumps==3,"pump contact in shot");
                        pilot.l.squeeze=0;
                    }
                    if(stage==4){
                        Check(world.aided==1,"treatment in shot");
                        world.aided=3;world.evac[0]=At(-.71f,0,-9.82f);world.evac[1]=At(.87f,0,-9.02f);
                        world.escort[0]=world.escort[1]=0;
                        shiftRadio.PreviouslyTreated(1,world.time);
                    }
                    if(stage==5){
                        Session(Phase.Field,2);ApplyState();world.time=4;world.protect[0]=0;Alone(0);
                        gun.Equip(1);
                        var at=At(-.17f,1.682f,-8.381f);
                        CrewLens(at,head,65,true);
                        var h=pilot.r;h.squeeze=1;gun.DrawForReel();
                        sound.QuietVoice();
                    }
                    weather.fade=0;
                    Debug.Log($"HA_REEL_STEP {stage} pumps={world.pumps} aided={world.aided} t={world.time:F2}");
                }
                int frame=i-timing[stage];
                float t=frame*fdt,u=(float)frame/(timing[stage+1]-timing[stage]);
                pilot.l.first=false;pilot.r.trigger=0;pilot.l.squeeze=0;
                if(stage==0){
                    stepTimer=1;
                    var at=At(.818f-.58f*u,1.562f-.038f*u,-78.641f+u*1.196f);
                    CrewLens(at,At(.477f-.74f*u,1.735f-.292f*u,-75.46f),35+1.45f*u);
                }else if(stage==1){
                    var at=At(-.124f+.34f*u,1.598f+.033f*EaseAt(t,.3f,3.28f),-20.853f+t*1.77f);
                    CrewLens(at,At(-.68f+1.16f*Band(t,.1f,1.37f,1.84f,4.3f),1.72f+.44f*Band(t,.37f,1.84f,2.211f,4.51f),-6),58.24f);
                    var p=At(-.889f-.14f*Max(t-1,0),0,-18.481f+t*1.885f);
                    var b=At(1.279f-.239f*Sin(.85f*t),0,-17.631f+t*1.987f);
                    WalkIntoYard(partner,p,-6,at,1,t);WalkIntoYard(wing,b,5,at,2,t);
                    if((frame%28)==4)drain.Wake(p,.883f);
                    if((frame%29)==18)drain.Wake(b,.83f);
                }else if(stage==2){
                    float close=Band(t,.05f,.937f,4.04f,4.845f);
                    var p=LowWater.Pumps[1];
                    var at=p+At(.275f-.113f*close,.476f-.124f*close,-.984f+.395f*close);
                    var look=p+At(.079f,.46f-.343f*EaseAt(t,.044f,1)+.56f*EaseAt(t,4.011f,4.86f),-.016f);
                    CrewLens(at,look,54.3f);
                    pilot.l.pose.position=Vector3.Lerp(pilot.l.pose.position,p+At(.012f,.013f,-.113f),Band(t,.15f,.948f,4.336f,4.77f));
                    pilot.l.pose.rotation=Quaternion.Euler(-6,11,31);
                }else if(stage==3){
                    var p=LowWater.Workers[0];
                    float kneel=Band(t,.01f,.923f,3.54f,4.9f);
                    float rise=EaseAt(t,3.51f,4.791f);
                    var at=p+At(.582f-.274f*kneel,1.641f-.525f*kneel,-1.487f+.737f*kneel-.465f*rise);
                    var look=p+At(.044f,1.008f-.225f*kneel+.444f*rise,.038f);
                    CrewLens(at,look,50.1f+7* kneel);
                    var dressing=shift[0].Wound;
                    var rest=pilot.l.pose.position;
                    float act=Band(t,.177f,.967f,3.601f,4.054f);
                    pilot.l.pose.position=Vector3.Lerp(rest,dressing+At(-.056f,.09f,-.106f),act);
                    pilot.l.aim=pilot.l.pose.rotation=Quaternion.Euler(24,12,46);
                    pilot.l.squeeze=t>.817f&&t<3.77f?1:0;
                }else if(stage==4){
                    var at=At(-.131f+.142f*u,1.424f+.029f*EaseAt(t,.33f,2.46f),-14.38f-1.75f*t);
                    CrewLens(at,At(.037f,1.056f,at.z+3.226f),49.1f);
                    var p=At(1.986f,0,-10.884f-1.768f*t);
                    WalkIntoYard(partner,p,181,at,1,t);
                }else{
                    var at=At(-.17f,1.682f,-8.381f);
                    var f=world.beings[0];
                    var q=SurgeonPose.Get(f,0).center;
                    if(f.Alive)head=Vector3.Lerp(head,q+Y*(f.state==BehaviourState.Strike?.081f:.036f),Damp(8.87f,fdt));
                    CrewLens(at,head,61+4*u,true);pilot.r.squeeze=1;
                    var aim=Quaternion.LookRotation(head-at);
                    float raise=EaseAt(t,1.61f,3.37f);
                    pilot.r.pose.position=at+aim*At(.162f-.06f*raise,-.412f+.265f*raise,.423f);
                    pilot.r.pose.rotation=Quaternion.Slerp(aim*Quaternion.Euler(26,-7,0),Quaternion.LookRotation(head-pilot.r.pose.position-Y*.051f),raise);
                    pilot.r.trigger=(t>3.542f&&t<3.69f||t>3.852f&&t<3.985f||t>4.181f&&t<4.299f)?1:0;
                    if(frame%37==0)Debug.Log($"HA_REEL_CLAW {t:F2} {f.state} d={GroundDistance(at,q):F2} gun={gun.inHand} shots={world.fired[0]}");
                }
                Sim(1,fdt);ui.Hide();Physics.SyncTransforms();Physics.Simulate(fdt);
                if(frame==0)body.root.gameObject.SetActive(stage==2||stage==3||stage==5);
                if(stage==1&&frame==0)gun.view?.root.gameObject.SetActive(false);
                if(stage==5&&frame==0)gun.view.root.gameObject.SetActive(true);
                if(stage==2||stage==3)gun.view?.root.gameObject.SetActive(false);
                if(rushes&&frame%34!=4&&frame!=timing[stage+1]-timing[stage]-1)continue;
                bool composite=(i&1)==1||i==timing[timing.Length-1]-1;
                if(rushes||composite)yield return null;
                if(rushes){
                    Review.Shoot(eye,"shot"+stage+"-"+frame.ToString("D3"),944,531);cursor++;
                }else{
                    if(!mixing){
                    var previous=RenderTexture.active;
                    eye.targetTexture=target;eye.Render();RenderTexture.active=target;
                    pixels.ReadPixels(new Rect(0,0,W,H),0,0,false);
                    pixels.GetRawTextureData<byte>().CopyTo(output);file.Write(output,0,output.Length);
                    eye.targetTexture=null;RenderTexture.active=previous;
                    }
                    if(capture&&composite){
                        int count=AudioRenderer.GetSampleCountForCaptureFrame()*channelCount;
                        if(i==1||i==31||i==101)Debug.Log($"HA_AUDIO_TAKE capture={capture} rate={Time.captureFramerate} size={count} channels={channelCount} written={written} paused={AudioListener.pause} vol={AudioListener.volume}");
                        if(count>0){
                            var block=new NativeArray<float>(count,Allocator.Temp,NativeArrayOptions.ClearMemory);
                            if(AudioRenderer.Render(block)){
                                byte[] raw=new byte[count*4];Buffer.BlockCopy(block.ToArray(),0,raw,0,raw.Length);audio.Write(raw,0,raw.Length);written+=count;
                            }
                            block.Dispose();
                        }
                    }
                    if(i%120==0)Debug.Log("HA_ROLL "+i);
                }
            }
        }
        if(capture){AudioListener.volume=0;AudioRenderer.Stop();}
        Check(rushes||written>format.sampleRate*channelCount*25,"recorded continuous stereo");
        if(target){target.Release();Destroy(target);Destroy(pixels);}
        Physics.simulationMode=prev;
        Check(world.fired[0]>=1,"weapon fired while closing");
        if(!rushes)File.WriteAllText(Path.Combine(path,"station.info"),$"{W} {H} {fps} {timing[timing.Length-1]} {format.sampleRate} {channelCount} {written}");
        Debug.Log($"HA_WATER_REEL_END stills={cursor} samples={written} checks={checks} failed={failed}");
        Application.Quit();
    }
}
}
#endif
