#if ACRE_QA
using System.Collections;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static UnityEngine.Mathf;
namespace HollowAcre {
public partial class Operation {
    IEnumerator SignalProof(){
        Sim(63);Click("solo");Click("farm");Click("deploy");world.time=41.53f;Sim(27);
        void Snap(string name){
            Review.Shoot(eye,name,1280,800);
        }
        void Settle(){
            world.protect[0]=520;world.patience=world.spawnTime=world.searchAt=999;
            foreach(var c in world.beings)c.Enter(BehaviourState.Inactive);
            sound.QuietVoice();lamp=false;weather.fade=0;
            pilot.l.squeeze=pilot.r.squeeze=pilot.l.trigger=pilot.r.trigger=0;
            eye.fieldOfView=73;Sim(15);
        }
        void Reach(Palm h,Vector3 at,Quaternion rot,int ticks){
            var start=h.pose;
            for(int t=1;t<=ticks;t++){
                float k=Kinetics.Ease(t/(float)ticks);
                h.pose=new Pose(Vector3.Lerp(start.position,at,k),Quaternion.Slerp(start.rotation,rot,k));Sim();
            }
        }
        for(int run=0;run<2;run++){
            if(run==1){
                world.phase=Phase.Success;Sim(44);Click("return");Sim(43);
                Click("water");Click("deploy");world.time=41.52f;Sim(31);
            }
            Settle();
            string tag=world.deep?"wet":"yard";
            var baseAt=world.deep?new Vector3(-14,0,-8.62f):new Vector3(-2.38f,0,-11.2f);
            Position(baseAt,baseAt+Y*.81f+Z*3f);
            var hand=run==0?pilot.l:pilot.r;
            var other=run==0?pilot.r:pilot.l;
            int side=run==0?-1:1;
            Sim(46);DrawFromHip(run==1);Sim(13);
            Check(gun.inHand&&gun.primary==other,tag+" weapon drawn in opposite hand");
            var s=world.signals[0];
            other.pose=new Pose(baseAt+new Vector3(-side*.25f,1.314f,.418f),Quaternion.Euler(16,-13*side,0));
            pilot.p.headRot=Quaternion.Euler(77,-36,0);hand.pose.position=baseAt+new Vector3(side*.56f,1.095f,.014f);Sim(35);yield return null;Snap(tag+"-belt");
            Lens(baseAt+new Vector3(-.733f,1.26f,.759f),SignalStick.Pocket(body),46,.36f);Snap(tag+"-carry");eye.fieldOfView=73;
            pilot.r.stick=true;Sim(1);pilot.r.stick=false;Sim(2);
            Check(world.marks[0].Visible(world.time),tag+" mark gaze");
            for(int i=0;i<2;i++){
                hand.squeeze=0;Sim(17);
                Reach(hand,SignalStick.Pocket(body),Quaternion.Euler(49,0,0),19);
                hand.squeeze=.94f;Sim(4);
                Check(flareHand==run&&s.mode==run+1&&hand.reserved&&gun.inHand,tag+" physical draw");
                var goal=baseAt+new Vector3(.221f*side,1.319f,.405f);
                pilot.p.headRot=Quaternion.Euler(20,side*6,0);
                Reach(hand,goal,Quaternion.Euler(4,-side*19,-side*13),31);
                Sim(17);
                if(i==0){
                    yield return null;Snap(tag+"-ready");
                    hand.squeeze=0;Sim(2);Check(s.mode==0&&flareHand==-1&&!gun.handling,tag+" cancel dry draw");
                }
            }
            int ammo=gun.loaded;
            hand.trigger=1;Sim(4);hand.trigger=0;Sim(12);
            Check(s.Live(world.time)&&gun.loaded==ammo,tag+" lit in free hand");
            yield return null;Snap(tag+"-strike");
            Sim(31);yield return null;Snap(tag+"-hold");
            var head=pilot.p.head;
            Lens(s.at+new Vector3(.403f*side,.108f,.338f),s.at,42,0);Snap(tag+"-outside");
            Lens(s.at+new Vector3(-.37f*side,.154f,-.08f),s.at,43,0);Snap(tag+"-inside");
            for(int j=0;j<5;j++){
                var rel=sticks[0].root.InverseTransformPoint(body.gloves[run].Tip(j));
                Debug.Log("HA_SIGNAL_FINGER "+tag+" "+j+" "+rel.ToString("F3")+" radius="+new Vector2(rel.x,rel.z).magnitude);
            }
            eye.fieldOfView=73;Sim(2);
            var invalid=new FieldOrder{run=world.run-1,kind=3,hand=run,pos=s.at,velocity=Z*3};
            Check(!host.Signal(0,invalid),tag+" old message refused");invalid.run++;invalid.velocity.x=float.NaN;
            Check(!host.Signal(0,invalid),tag+" nonfinite throw refused");
            int uses=gun.shotId;
            pilot.p.headRot=Quaternion.Euler(15,0,0);
            Reach(hand,baseAt+new Vector3(.38f*side,1.014f,-.131f),Quaternion.Euler(16,side*7,-32),21);
            var start=hand.pose.position;
            for(int k=1;k<=11;k++){
                hand.pose.position=start+new Vector3(-side*.013f,.046f,.059f)*k;
                if(k==11)hand.squeeze=0;
                Sim();
            }
            Check(s.mode==3&&s.v.z>2&&s.v.y>1&&!hand.reserved&&uses==gun.shotId,tag+" follows tracked release velocity");
            var incoming=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(world));
            Check(incoming.GearValid()&&incoming.signals[0].Live(incoming.time)&&incoming.signals[0].mode==3,tag+" hot flight handoff");
            hand.pose.position=baseAt+new Vector3(.258f*side,1.15f,.279f);
            Sim(23);yield return null;Snap(tag+"-flight");Sim(103);yield return null;Snap(tag+"-down");
            Debug.Log("HA_FLARE "+tag+" launch="+baseAt+" rest="+s.at+" flight="+(s.landed-s.lit)+" eye="+head);
            Check(s.mode==4&&s.at.y>-.43f&&s.at.y<1.35f&&GroundDistance(s.at,baseAt)>1.69f,tag+" settle");
            var f=world.beings[0];

            f.pos=Flat(s.at)+Z*(world.deep?1.66f:4.68f);
            f.yaw=180;f.hp=world.deep?2:480;f.victim=0;f.Enter(BehaviourState.Chase);f.speed=0;
            pilot.p.headRot=Quaternion.LookRotation(s.at+Y*.754f-pilot.p.head);eye.fieldOfView=59;
            float before=GroundDistance(f.pos,s.at);
            Sim(42);
            Debug.Log("HA_FLARE_AI "+tag+" start="+before+" d="+GroundDistance(f.pos,s.at)+" state="+f.state+" diverted="+world.distracted+" repelled="+world.repelled);
            if(world.deep)Check(world.repelled>0&&GroundDistance(f.pos,s.at)>before,"pack shies away");
            else Check(world.distracted==0&&f.state==BehaviourState.Investigate&&GroundDistance(f.pos,s.at)<before,"adult follows stick");
            Sim(52);yield return null;Snap(tag+"-effect");
            for(int j=0;j<6;j++){Sim(71);if(j==1)Snap(tag+"-effect2");yield return null;}
            if(!world.deep)Check(world.distracted<0,"decoy has an end");
            while(s.mode!=5&&world.time-s.lit<13)Sim(22);
            Check(s.mode==5&&!s.Live(world.time)&&Shader.GetGlobalVector("_FuseA").w==0,"spent signal and light off");
            Snap(tag+"-burnout");
            hand.squeeze=0;other.squeeze=0;Sim(17);
        }
        Debug.Log("HA_SIGNAL_END checks="+checks+" failed="+failed);Application.Quit();
    }
}
}
#endif
