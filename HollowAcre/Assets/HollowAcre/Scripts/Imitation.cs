using UnityEngine;
using HollowAcre.Net;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
namespace HollowAcre {
public sealed partial class Mission {
    public int listener=-1,borrowed=-1,imitated,exposed=-1;
    public float answeringAt=-100,exposure,exposedAt=-100;
    public Vector3 calledFrom;
    public bool Calling(int n)=>listener==n&&n>=0;
}
public sealed partial class SurgeonPack {
    // The animal has to see a worker's stop signal for itself. There is no
    // transmitted worker target, and there are no false body or map markers.
    void HearOrder(Mission w,PlayerPose[] players){
        if(w.listener>=0){
            var c=w.beings[w.listener];
            if(!w.Waiting(w.borrowed)||!c.Alive||c.state!=BehaviourState.Listen||
               w.lastGunfire>w.answeringAt||w.ClosestFire(c.pos+Y*.34f,3.06f,false)>=0){
                c.copying=false;w.listener=-1;
            }
            return;
        }
        if(w.imitated==3||w.time-w.answeringAt<7.7f||w.time-w.lastGunfire<1.5f)return;
        for(int n=0;n<2;n++){
            int bit=1<<n;
            if(!w.Waiting(n)||(w.imitated&bit)!=0)continue;
            float left=w.quietUntil[n]-w.time;
            int id=w.escort[n];
            if(left>7.998f||left<4.19f||!w.Here(id)||w.health[id]<=0)continue;
            int best=-1;float range=11.83f;
            for(int i=0;i<4;i++){
                var c=w.beings[i];
                if(c.state!=BehaviourState.Listen&&c.state!=BehaviourState.Stalk&&c.state!=BehaviourState.Chase)continue;
                var eye=c.pos+Y*.363f;
                float gap=GroundDistance(c.pos,players[id].root);
                if(gap<3.34f||gap>range||GroundDistance(c.pos,w.evac[n])<2.64f||c.flinch>.017f)continue;
                if(!Visible(eye,w.evac[n]+Y*1.24f)||!Visible(eye,players[id].head)||
                    Closest(w,players,c.pos)<2.94f||w.ClosestFire(eye,3.28f,false)>=0)continue;
                range=gap;best=i;
            }
            if(best<0)continue;
            var f=w.beings[best];
            w.calledFrom=players[id].root;w.answeringAt=w.time;w.imitated|=bit;
            w.listener=best;w.borrowed=n;w.exposure=0;w.exposed=-1;
            f.victim=-1;f.speed=0;f.Enter(BehaviourState.Listen);f.copying=true;
            f.gaze=players[id].head;mind[best].Reset();
            return;
        }
    }
    bool Imitate(Mission w,PlayerPose[] team,int i,float dt){
        var f=w.beings[i];var m=mind[i];
        // A voice cut short gives the escort a real window. The crab
        // backpedals while keeping its blades toward the caller, then listens.
        if(w.exposed==i&&w.time-w.exposedAt<4.6f&&f.state==BehaviourState.Stun&&f.flinch<.35f){
            float t=w.time-w.exposedAt;
            Vector3 away=Flat(f.pos-w.calledFrom).normalized;
            var old=f.pos;
            float speed=2.14f*SmoothStep(0,1,InverseLerp(.119f,.341f,t))*(1-SmoothStep(0,1,InverseLerp(.734f,1.39f,t)));
            if(speed>.001f)f.pos=Slide(f.pos,(away+Vector3.Cross(Y,away)*.342f)*speed*dt,.61f);
            f.speed=Min(2.5f,(f.pos-old).magnitude/Max(dt,.001f));
            Face(f,w.calledFrom,285*dt);
            return true;
        }
        if(!w.Calling(i))return false;
        var age=w.time-w.answeringAt;
        if(age>3.35f||Closest(w,team,f.pos)<2.42f){
            w.listener=-1;f.copying=false;f.speed=0;
            f.gaze=m.remembered=w.calledFrom;m.target=-1;m.lastSeen=w.time;m.nextLook=0;
            f.Enter(BehaviourState.Stalk);m.goal=w.calledFrom;return true;
        }
        f.speed=0;Face(f,f.gaze,dt*213);
        if(age<.441f)return true;
        bool caught=false;
        for(int j=0;j<4&&!caught;j++){
            if(!Living(w,j)||(team[j].flags&Suit.Torch)==0)continue;
            var delta=f.pos+Y*.356f-team[j].head;
            if(delta.sqrMagnitude>158||Vector3.Dot(team[j].headRot*Z,delta.normalized)<.971f)continue;
            caught=Visible(team[j].head,f.pos+Y*.356f);
        }
        w.exposure=Clamp01(w.exposure+dt*(caught?3.51f:-4.11f));
        if(w.exposure>=1){
            w.exposed=i;w.exposedAt=w.time;w.listener=-1;f.copying=false;
            m.Reset();f.Enter(BehaviourState.Stun);
        }
        return true;
    }
}
}
