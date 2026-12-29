#if ACRE_QA
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
namespace HollowAcre {
internal sealed partial class SurgeonRig {
    internal float FallFloor=>GroundCorrection(rig.skin.enabled,0);
    internal float FallGap=>corpse==null?0:corpse.Detachment();
    internal float BendMeasure=>corpse==null?0:corpse.Bend();
}
public partial class Operation {
    IEnumerator CrabFallCheck(){
        int passes=0,total=0;
        for(int crew=1;crew<=4;crew++)for(int hard=0;hard<2;hard++)
        for(int weapon=1;weapon<=2;weapon++)for(int spot=0;spot<4;spot++)for(int critical=0;critical<2;critical++){
            var s=new Mission{deep=true,run=2,present=(1<<crew)-1,blackout=hard==1};s.BeginField();
            var b=s.beings[spot];var point=SurgeonPose.Get(b,spot,false).center;
            total++;
            if(SurgeonPack.Hit(s,0,spot,weapon,critical==1,point)!=spot)continue;
            if(critical==0&&(!b.Alive||b.hp!=1||SurgeonPack.Hit(s,0,spot,weapon,false,point)!=spot))continue;
            if(!b.Alive&&b.hp==0&&s.kills[0]==1&&SurgeonPack.Hit(s,0,spot,weapon,false,point)==-1)passes++;
        }
        Check(passes==total,"two ordinary shots or one vital for every crab");
        Debug.Log($"HA_CRAB_HITS {passes}/{total}");
        Sim(65);Click("solo");Click("water");Click("deploy");world.time=41.441f;Sim(25);
        world.ice=3;world.protect[Slot]=250;Sim(100);
        colony.Hide();ui.Hide();body.root.gameObject.SetActive(false);gun.view.root.gameObject.SetActive(false);
        const float h=1f/72;
        for(int test=0;test<6;test++){
            int id=test&3;
            var state=new Mission{deep=true,present=1,run=2};state.BeginField();
            var f=state.beings[id];
            if(test>=3){
                f.pos=new Vector3(0,0,-7.4f);f.victim=0;f.yaw=176;f.gaze=f.pos-Z*1.77f+Y*1.57f;
                f.Enter(test==5?BehaviourState.Strike:BehaviourState.Listen);
                f.age=test==5?.204f:.34f;
            }
            var rig=new SurgeonRig(drain.root,id);
            Vector3 at=f.pos;var facing=Quaternion.Euler(0,f.yaw,0)*Z;
            var view=Flat(at)+(test==0?-Z:facing)*(test>=3?2.25f:3.17f)+Y*(test>=3?.877f:1.47f);
            for(int k=0;k<12;k++)drain.Tick(view,47+k*.02f,h,3,false);
            for(int t=0;t<3;t++)rig.Tick(f,view,h,t*h,.003f);
            var shell=rig.Root.Find("Shell");var start=shell.position;
            var point=start+shell.rotation*new Vector3(test%2==0?-.221f:.222f,.073f,.143f);
            f.hp=1;SurgeonPack.Hit(state,0,id,2,false,point);
            int first=-1;float jump=0,settled=0,separation=0,clip=0,bend=0,late=0;
            var last=start;
            for(int k=0;k<226;k++){
                f.age+=h;f.pos.y=Max(0,f.pos.y-h*(f.age*10.84f+.04f));
                rig.Tick(f,view,h,2+k*h,.003f);
                if(rig.Supported&&first<0)first=k;
                float d=(last-shell.position).magnitude;jump=Max(jump,d);
                if(k>196)settled+=d;
                if(k>90)late=Max(late,d);
                last=shell.position;separation=Max(separation,rig.FallGap);bend=Max(bend,rig.BendMeasure);
                if(k%8==0)clip=Max(clip,rig.FallFloor);
                if((test==0||test==1||test==3)&&(k==3||k==(test==3?17:39)||k==(test==3?43:61)||k==177)||test==2&&(k==65||k==177)){
                    var aim=shell.position;
                    Lens(view,aim,k==177?32:44,1);yield return null;Cap("crabdrop"+test+"-"+k,true);
                }
            }
            Debug.Log($"HA_CRAB_FALL {test} start={start} end={last} contact={first} jump={jump:F4} gap={separation:F5} penetration={clip:F5} bend={bend:F2} settled={settled:F5} late={late:F5}");
            Check(first>=0&&first<105&&jump<.228f&&settled<.02f&&clip<.008f&&separation<.002f&&bend>6,"physical shell and legs "+test);
            rig.Hide();
        }
        Debug.Log($"HA_CRAB_END checks={checks} failed={failed}");Application.Quit();
    }
}
}
#endif
