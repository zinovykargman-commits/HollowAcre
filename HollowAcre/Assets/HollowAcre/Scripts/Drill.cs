#if ACRE_QA
using UnityEngine;
using System;
using System.IO;
using System.Collections;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Operation {
    // The demo manipulates the grip, trigger, and poses sampled by Pilot.
    // It never directly drives the equipped model, score, chamber or moving targets.
    IEnumerator RangeReel(bool rough){
        const int width=1440,height=810,section=660,frames=section*2;
        var q=Quaternion.identity;
        var r=pilot.r;var l=pilot.l;
        var fpsClock=new System.Diagnostics.Stopwatch();
        string dir=Review.Dir;
        Application.targetFrameRate=-1;
        Sim(57);yield return null;
        Press("hide");gun.Equip(0);pilot.tips=false;
        var oldMode=Physics.simulationMode;
        Physics.simulationMode=SimulationMode.Script;
        var rt=rough?null:new RenderTexture(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){antiAliasing=4};
        var frame=rough?null:new Texture2D(width,height,TextureFormat.RGB24,false);
        var raw=rough?null:new byte[width*height*3];
        var sample=new int[]{8,60,83,102,134,157,175,206,237,258,284,305,323,339,340,341,351,371,389,414,438,466,487,501,529,552,571,595,615,626,633,649};
        gun.onShot=(pos,axis,id)=>{
            LocalShot(pos,axis,id);Record(id==1?"pistol":"carbine");
            if(range.touched)Record("plate");
        };
        gun.onMechanism=Record;weather.onBrass=()=>Record("brass");
        int maxInFlight=0,maxGas=0;
        double[] timings=new double[frames];
        long allocations=0;
        using(recorded=new StreamWriter(Path.Combine(dir,"drill.txt")))
        using(var stream=rough?null:new FileStream(Path.Combine(dir,"frames.rgb"),FileMode.Create,FileAccess.Write,FileShare.Read,4*1024*1024)){
            for(int k=0;k<frames;k++){
                int id=k<section?1:2,step=k%section;
                bool rifle=id==2;
                screenTime=k*fdt;
                var stand=GunView.RestPosition(id-1);
                var depot=Flat(stand)+At(-.133f,0,-.616f-.117f*EaseAt(step*fdt,1.19f,1.942f));
                var bay=At(.135f,0,-78.72f);
                var feet=step<264?depot:bay;
                var face=step<264?q:Quaternion.Euler(0,180,0);
                float t=step*fdt;
                Vector3 P(float x,float y,float z)=>feet+face*At(x,y,z);
                Vector3 Blend(Vector3 a,Vector3 b,float start,float end)=>Vector3.Lerp(a,b,EaseAt(t,start,end));
                Quaternion Tilt(Quaternion a,Quaternion b,float start,float end)=>Quaternion.Slerp(a,b,EaseAt(t,start,end));
                if(step==0||step==264){
                    if(step==0){gun.Equip(0);r.squeeze=l.squeeze=0;weather.Clear();}
                    pilot.floor=feet;
                    Position(feet,step==0?stand:Range.Position(1));r.trigger=l.trigger=0;r.first=l.first=false;Sim(19);
                }
                pilot.p.root=pilot.floor=feet;
                pilot.p.yaw=step<264?0:180;
                float lean=step<264?.061f*Band(t,.06f,.749f,1.216f,1.578f)+.065f*Band(t,2.89f,3.339f,3.6f,3.929f):.014f;
                var head=P(.01f*Sin(t*2.12f),1.652f+.004f*Sin(t*3.25f)-lean,.036f+lean);
                pilot.p.head=head;
                var v=gun.guns[id-1];
                var low=P(-.274f,1.071f,.256f);
                var support=low;
                var weaponHand=P(.267f,1.232f,.21f);
                var aim=face*Quaternion.Euler(44,-9,27);
                var turn=face*Quaternion.Euler(51,16,-33);
                var eyeTarget=stand;
                bool grip=false,second=false,fire=false,eject=false;
                eye.fieldOfView=68;
                if(step<264){
                    var grab=stand+Y*.033f;
                    var hold=P(.119f,1.337f,.384f);
                    var lay=new Vector3(stand.x+.024f,1.146f,stand.z-.194f);
                    weaponHand=Blend(weaponHand,grab,.22f,.921f);
                    weaponHand=Blend(weaponHand,hold,1.045f,1.686f);
                    weaponHand=Blend(weaponHand,lay,1.893f,2.513f);
                    var onTable=step>163?v.root.position+Y*.042f:lay;
                    weaponHand=Blend(weaponHand,stand+At(.127f,.215f,-.152f),2.642f,2.98f);
                    if(t>=3.02f)weaponHand=Blend(weaponHand,t<3.58f?onTable:new Vector3(lay.x,1.023f,lay.z),3.02f,3.49f);
                    weaponHand=Blend(weaponHand,hold,3.59f,4.126f);
                    var flat=Quaternion.Euler(0,rifle?85:-79,0)*Quaternion.Euler(0,0,rifle?90:-90);
                    aim=Tilt(aim,GunView.OnBench(id-1),.14f,.926f);
                    aim=Tilt(aim,Quaternion.Euler(5,-31,17),1.04f,1.62f);
                    aim=Tilt(aim,flat,1.96f,2.527f);
                    aim=Tilt(aim,Quaternion.Euler(11,-18,4),3.6f,4.19f);
                    grip=t>=.955f&&t<2.639f||t>=3.548f;
                    eyeTarget=Blend(stand+Y*.103f,stand,.14f,.781f);
                    eyeTarget=Blend(eyeTarget,hold+Z*.152f,1.02f,1.799f);
                    eyeTarget=Blend(eyeTarget,lay-Y*.14f,1.96f,2.652f);
                    eyeTarget=Blend(eyeTarget,hold+Z*.087f,3.601f,4.28f);
                }else{
                    int which=rifle?0:2;
                    var plate=Range.Position(which);
                    // Record through the sight window. Place the controller by
                    // the authored combiner offset, with its normal recoil left live.
                    var forward=Quaternion.LookRotation(plate-head+Y*(rifle?.044f:.028f));
                    var offset=v.root.InverseTransformPoint(v.sight.position);
                    var point=head+forward*(Z*(rifle?.382f:.483f)-offset);
                    var loadPoint=P(.096f,1.323f,.372f);
                    var busy=Band(t,5.887f,6.493f,9.4f,10.121f);
                    var nested=face*Quaternion.Euler(-1,-8,rifle?17:21);
                    var reloadPose=Quaternion.Slerp(forward,nested,busy);
                    weaponHand=Blend(P(.146f,1.203f,.361f),point,4.407f,5.181f);
                    weaponHand=Vector3.Lerp(weaponHand,loadPoint,busy);
                    aim=Tilt(face*Quaternion.Euler(25,3,5),reloadPose,4.39f,5.099f);
                    var off=weaponHand+aim*(rifle?At(-.001f,.057f,.31f):At(-.045f,-.017f,.037f));
                    var rack=v.pull.position;
                    var well=v.well.position;
                    var inlet=well+v.root.rotation*v.withdraw*(v.removeLength+.083f);
                    var slot=body.slots[0].position;
                    support=Blend(low,off,4.643f,5.118f);
                    support=Blend(support,low,5.815f,6.263f);
                    support=Blend(support,slot,6.322f,6.846f);
                    support=Blend(support,inlet,6.985f,7.662f);
                    support+=face*At(-.127f,.075f,-.052f)*Band(t,7.016f,7.286f,7.328f,7.704f);
                    support=Blend(support,well-aim*Y*.054f,7.684f,8.021f);
                    support=Blend(support,weaponHand+aim*At(-.199f,.139f,-.066f),8.118f,8.557f);
                    support=Blend(support,rack,8.551f,8.924f);
                    support-=aim*Z*(v.pullLength*1.147f*EaseAt(t,9.079f,9.317f));
                    support=Blend(support,off,9.427f,9.983f);
                    grip=true;fire=step>=339&&step<(rifle?351:343)||step>=626&&step<(rifle?648:630);
                    second=t>5.141f&&t<5.778f||t>6.877f&&t<8.06f||t>8.998f&&t<9.367f||t>10.023f;
                    eject=step>=378&&step<382;
                    turn=Tilt(face*Quaternion.Euler(46,11,-13),aim,5.854f,6.698f);
                    turn=turn*Quaternion.Euler(0,0,-66*Band(t,8.12f,8.63f,9.393f,9.88f));
                    eyeTarget=Blend(point+face*Z*.6f,plate,4.411f,5.086f);
                    eyeTarget=Blend(eyeTarget,loadPoint,5.923f,6.364f);
                    eyeTarget=Blend(eyeTarget,slot+face*Z*.125f,6.369f,6.825f);
                    eyeTarget=Blend(eyeTarget,well-aim*Y*.087f+face*Z*.058f,6.947f,7.462f);
                    eyeTarget=Blend(eyeTarget,weaponHand+aim*At(-.03f,.045f,.082f),7.869f,8.551f);
                    eyeTarget=Blend(eyeTarget,plate,9.394f,10.17f);
                }
                var gaze=Quaternion.LookRotation(eyeTarget-head);
                pilot.p.headRot=step==264||step==0?gaze:Quaternion.Slerp(pilot.p.headRot,gaze,Damp(16.6f,fdt));
                l.pose=new Pose(support,turn);r.pose=new Pose(weaponHand,aim);
                r.aim=aim;l.aim=turn;
                r.squeeze=grip?1:0;l.squeeze=second?1:0;
                r.trigger=fire?1:0;r.first=eject;
                long mem=GC.GetAllocatedBytesForCurrentThread();
                fpsClock.Restart();Sim(1,fdt);Physics.SyncTransforms();Physics.Simulate(fdt);fpsClock.Stop();
                timings[k]=fpsClock.Elapsed.TotalMilliseconds;
                allocations+=GC.GetAllocatedBytesForCurrentThread()-mem;
                maxInFlight=Max(maxInFlight,weather.LiveDebris);maxGas=Max(maxGas,weather.LiveGas);
                string desc=(rifle?"C4 ":"A9 ")+step;
                if(step==70||step==236)Check(gun.weapon==id&&gun.inHand,desc+" grip in hand");
                if(step==199)Check(gun.onGround&&gun.rig.body.position.y>.946f,desc+" table release");
                if(step==332||step==624){
                    var pupil=v.sight.InverseTransformPoint(eye.transform.position);
                    Debug.Log($"HA_DRILL_OPTIC {desc} axial={pupil:F5}");
                    Check(Abs(pupil.x)<.011f&&Abs(pupil.y)<.007f&&pupil.z<-.32f,desc+" pupil within window");
                }
                if(step==336)Check(gun.supporting&&gun.chamber,desc+" lined up");
                if(step==341)Check(weather.LiveGas>0&&gun.loaded<gun.capacity,desc+" live shot");
                if(step==374)Check(weather.LiveGas==0,desc+" gas disperses");
                if(step==397)Check(!gun.seated&&gun.chamber,desc+" tactical retain");
                if(step==429)Check(gun.heldMag&&gun.spares==2,desc+" spare grasped");
                if(step==496)Check(gun.seated&&gun.loaded==gun.capacity+1,desc+" seated on live chamber");
                if(step==554)Check(gun.pulling,desc+" work action");
                if(step==581)Check(gun.loaded==gun.capacity,desc+" cycle");
                if(step==655)Check(gun.loaded<gun.capacity,desc+" shot after reload");
                if(rough&&Array.IndexOf(sample,step)<0)continue;
                yield return null;
                if(rough)Review.Shoot(eye,"drill-"+id+"-"+step,1056,594);
                else{
                    var old=RenderTexture.active;eye.targetTexture=rt;eye.Render();RenderTexture.active=rt;
                    frame.ReadPixels(new Rect(0,0,width,height),0,0,false);
                    frame.GetRawTextureData<byte>().CopyTo(raw);stream.Write(raw,0,raw.Length);
                    eye.targetTexture=null;RenderTexture.active=old;
                }
                if(k%180==0)Debug.Log("HA_DRILL_FRAME "+k);
            }
            Check(range.Hits>2,"plate impact tracking");
            r.trigger=l.squeeze=0;Sim(276);
            Check(weather.LiveDebris==0&&weather.LiveGas==0,"all effects retired");
        }
        if(rt){rt.Release();Destroy(rt);Destroy(frame);}
        Array.Sort(timings);
        Debug.Log($"HA_DRILL shots={gun.shotId} hits={range.Hits} centres={range.Centers} max_visuals={maxInFlight} gas={maxGas} simMedian={timings[frames/2]:F3}ms sim95={timings[frames*95/100]:F3}ms gc={allocations/frames}B");
        Debug.Log($"HA_DRILL_END checks={checks} failed={failed}");
        Physics.simulationMode=oldMode;
        Application.Quit();
    }
}
}
#endif
