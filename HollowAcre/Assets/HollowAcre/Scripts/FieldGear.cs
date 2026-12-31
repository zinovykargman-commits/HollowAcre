using System;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
// The throw and the behaviour it provokes have one owner, the current room
// leader. Integrate only while airborne. Store enough to resume mid-flight.
[Serializable]
public sealed class SignalStick {
    public const float Life=10.86f;
    public int mode; // 0 retained, 1 left, 2 right, 3 airborne, 4 resting, 5 spent
    public float lit=-60,landed=-60;
    public Vector3 at,v,source;
    public Quaternion turn=Quaternion.identity;
    public bool Held=>mode==1||mode==2;
    public bool Live(float clock)=>lit>=0&&mode>0&&mode<5&&clock-lit<Life;
    public float Fuel(float clock)=>Live(clock)?Clamp01((lit+Life-clock)*.71f):0;
    public static Vector3 Pocket(Suit s)=>s.pelvis+Quaternion.Euler(0,s.chestYaw,0)*new Vector3(-.245f*s.core.localScale.x,.072f*s.core.localScale.y,.208f*s.core.localScale.x);
    public static Quaternion Grip(Quaternion rot,int hand)=>rot*Quaternion.Euler(11,0,hand==0?2:-2);
    public static Vector3 Grip(Vector3 point,Quaternion rot,int hand)=>point+rot*new Vector3(hand==0?.0018f:-.0018f,.016f,.0066f);
    public static void PalmPose(in PlayerPose p,int hand,out Vector3 at,out Quaternion turn){
        Quaternion a=hand==0?p.leftRot:p.rightRot;
        if(Quaternion.Dot(a,a)<.8f)a=Quaternion.identity;
        at=Grip(hand==0?p.left:p.right,a,hand);turn=Grip(a,hand);
    }
    public void LetGo(Vector3 velocity){
        if(lit<0){mode=0;return;}
        mode=3;v=Vector3.ClampMagnitude(velocity,10.6f);
    }
    public void Step(Mission w,float dt,int i,in PlayerPose p){
        if(mode==0||mode==5)return;
        if(lit>=0&&!Live(w.time)){mode=5;return;}
        if(Held){
            if(!w.Here(i)||w.health[i]<=0)LetGo(Vector3.zero);
            else {
                PalmPose(p,mode-1,out Vector3 hand,out Quaternion a);
                if((hand-p.head).sqrMagnitude<2.55f){
                    if(Physics.Linecast(p.head,hand,out var block,Walls,QueryTriggerInteraction.Ignore))
                        hand=block.point+block.normal*.054f;
                    at=hand;turn=a;
                }
                return;
            }
        }
        if(mode!=3)return;
        int n=Clamp(CeilToInt(dt*120),1,12);
        float h=dt/n;
        for(int j=0;j<n&&mode==3;j++){
            v.y-=9.81f*h;
            Vector3 dir=v.normalized;
            float len=v.magnitude*h;
            turn=Quaternion.AngleAxis(568*h,Vector3.Cross(dir,Vector3.up).normalized)*turn;
            if(len>.00001f&&Physics.SphereCast(at,.034f,dir,out var hit,len+.002f,Walls|(1<<10),QueryTriggerInteraction.Ignore)){
                at+=dir*Max(0,hit.distance-.003f);
                if(hit.normal.y>.624f){Settle(hit.point,hit.normal,w.time);break;}
                at+=hit.normal*.005f;v=Vector3.Reflect(v,hit.normal)*.43f;
            }else at+=v*h;
            float floor=Yard.Grade(at.x,at.z);
            if(at.y<=floor+.034f)Settle(new Vector3(at.x,floor,at.z),Vector3.up,w.time);
        }
    }
    void Settle(Vector3 point,Vector3 normal,float t){
        var slide=Vector3.ProjectOnPlane(v,normal);
        if(slide.sqrMagnitude<.01f)slide=Vector3.ProjectOnPlane(turn*Vector3.up,normal);
        if(slide.sqrMagnitude<.01f)slide=Vector3.Cross(Vector3.right,normal);
        turn=Quaternion.LookRotation(normal,slide.normalized);
        at=point+normal*.024f;mode=4;landed=t;v=Vector3.zero;
    }
}
[Serializable] public struct FieldOrder {
    public int run,kind,hand;
    public Vector3 pos,velocity;
}
[Serializable] public sealed class SquadMark {
    public Vector3 point;
    public float start=-100;
    public int type,seen;
    public bool Visible(float now)=>now-start<7.5f&&now>=start;
}
public sealed partial class Mission {
    public SignalStick[] signals={new SignalStick(),new SignalStick(),new SignalStick(),new SignalStick()};
    public SquadMark[] marks={new SquadMark(),new SquadMark(),new SquadMark(),new SquadMark()};
    public int distracted=-1,repelled,tape,decoded=-1;
    public float nextPulse=9.4f,copiedAt=-1,transfer;
    public int reader=-1,spareSignal=-1;
    public float pulseAt=-80;
    // Bounded mission masks, no string keys or allocations each step.
    public long CommitPoint(){
        return (long)(uint)(ice|(aided<<3)|(boarded<<5)|(balanced<<7)|(kicked<<9)|
            ((decoded+1)<<11)|(proneMask<<14)|(lure<<18)|(trapped?1<<21:0)|
            ((int)phase<<22)|(timerAt>=0?1<<26:0));
    }
    public bool GearValid(){
        if(!float.IsFinite(timerAt)||run<0||run>2000000000)return false;
        if(listener< -1||listener>3||borrowed< -1||borrowed>1||listener>=0&&borrowed<0||exposed< -1||exposed>3)return false;
        if(surgeAt==null||surgeAt.Length!=2||relax==null||relax.Length!=2||followAt==null||followAt.Length!=2)return false;
        if(reader< -1||reader>3||spareSignal< -1||spareSignal>3||decoded< -1||decoded>=0&&decoded!=tape||distracted< -1||distracted>3||!(transfer>=0&&transfer<=1))return false;
        if(signals==null||signals.Length!=4||marks==null||marks.Length!=4||tape<0||tape>=6)return false;
        for(int i=0;i<4;i++)if(signals[i]==null||marks[i]==null||signals[i].mode<0||signals[i].mode>5)return false;
        return true;
    }
    public int ClosestFire(Vector3 at,float radius,bool resting){
        int found=-1;
        for(int j=0;j<4;j++){
            var s=signals[j];
            if(!s.Live(time)||(resting&&s.mode!=4))continue;
            float d=GroundDistance(s.at,at);
            if(d>=radius||Abs(at.y-s.at.y)>2.55f||
                Physics.Linecast(at,s.at+Vector3.up*.123f,Walls,QueryTriggerInteraction.Ignore))continue;
            radius=d;found=j;
        }
        return found;
    }
}
public partial class Simulation {
    static bool Finite(Vector3 p)=>float.IsFinite(p.sqrMagnitude);
    public bool Signal(int slot,FieldOrder o){
        var w=state;
        if(w.phase!=Phase.Field||!w.Here(slot)||w.health[slot]<=0||o.run!=w.run||o.hand<0||o.hand>1||
           !Finite(o.velocity)||!Finite(o.pos))return false;
        ref var p=ref team[slot];var s=w.signals[slot];
        if(o.kind==4)return Mark(slot,o.pos);
        if(o.kind==5)return ArmClock(slot,o);
        if(o.kind==1){
            if(s.mode!=0||GroundDistance(o.pos,p.root)>.88f||Abs(o.pos.y-p.head.y)>1.45f)return false;
            var palm=o.hand==0?p.left:p.right;
            if((palm-o.pos).sqrMagnitude>.85f)return false;
            s.mode=o.hand+1;s.at=o.pos;s.lit=-60;return true;
        }
        if(s.mode!=o.hand+1)return false;
        if(o.kind==2&&s.lit<0){
            s.lit=w.time;s.source=p.root;
            return true;
        }
        if(o.kind==3){
            if((p.head-o.pos).sqrMagnitude<2.1f&&!Physics.Linecast(p.head,o.pos,Walls,QueryTriggerInteraction.Ignore))
                s.at=o.pos;
            s.source=p.root;s.LetGo(o.velocity);return true;
        }
        return false;
    }
    bool Mark(int id,Vector3 toward){
        var w=state;var p=team[id];var m=w.marks[id];
        if(w.time-m.start<.69f||toward.sqrMagnitude<.8f||toward.sqrMagnitude>1.22f)return false;
        toward.Normalize();
        if(Vector3.Dot(p.headRot*Vector3.forward,toward)<.47f)return false;
        // A return click on another team's bearing acknowledges it. Mark a
        // fixed last-sighted point, never track a moving creature through walls.
        for(int j=0;j<4;j++)if(j!=id&&w.Here(j)&&w.marks[j].Visible(w.time)){
            var peer=w.marks[j];
            if(Vector3.Dot((peer.point-p.head).normalized,toward)<.993f||(peer.seen&(1<<id))!=0)continue;
            peer.seen|=1<<id;return true;
        }
        bool surface=Physics.Raycast(p.head,toward,out var hit,36,Walls|(1<<10),QueryTriggerInteraction.Ignore);
        float distance=surface?hit.distance:18f;
        int target=Trace(w,p.head,toward,distance,out _,out float reach);
        m.type=target>=0?1:0;
        if(target>=0)distance=reach;
        else if(!surface){
            distance=Clamp(toward.y<-.052f?-p.head.y/toward.y:11f,2.2f,18f);
        }
        if(distance<.59f)return false;
        m.point=p.head+toward*(distance-.086f);
        m.start=w.time;m.seen=1<<id;return true;
    }
    bool FireTrail(Creature a,float distance,bool visible,float dt){
        var w=state;
        if(a.state!=BehaviourState.Chase&&a.state!=BehaviourState.Listen&&a.state!=BehaviourState.Stalk&&a.state!=BehaviourState.Watch&&a.state!=BehaviourState.Investigate)return false;
        int n=w.ClosestFire(a.pos+Vector3.up*1.5f,17.5f,true);
        if(n<0&&w.distracted<0)return false;
        // Reacquire the thrower's *old* position when the trick wears off.
        if(w.distracted>=0){
            var prior=w.signals[w.distracted];
            if(w.time-prior.landed>(w.blackout?3.86f:5.54f)||!prior.Live(w.time)||w.lastGunfire>prior.landed||visible&&distance<2.82f){
                w.distracted=-1;Remember(prior.source,Vector3.zero);pathTime[0]=0;
                w.alert=Max(w.alert,4);return false;
            }
            n=w.distracted;
        }
        if(n<0)return false;
        var s=w.signals[n];
        if(w.time-s.landed>(w.blackout?3.86f:5.54f)||w.lastGunfire>s.landed||visible&&distance<2.82f){w.distracted=-1;return false;}
        if(w.distracted!=n){w.distracted=n;pathTime[0]=0;}
        if(a.state!=BehaviourState.Investigate)a.Enter(BehaviourState.Investigate);
        if(GroundDistance(a.pos,s.at)>1.48f)Run(0,Flat(s.at),3.28f,dt);
        else {a.speed=0;Steer(a,s.at,224,dt);}
        a.gaze=s.at;return true;
    }
}
public sealed partial class SurgeonPack {
    bool AvoidFire(Mission w,Creature a,int n,float dt){
        // An already committed snap is real. A dropped light cannot cancel
        // its damage window. The next approach can be turned.
        if(a.state==BehaviourState.Strike||a.state==BehaviourState.Recover||a.state==BehaviourState.Stun)return false;
        int k=w.ClosestFire(a.pos+Y*.33f,3.27f,false);
        if(k<0)return false;
        var s=w.signals[k];
        float r=GroundDistance(s.at,a.pos),limit=(s.Held?1.89f:2.93f)*(.47f+.53f*s.Fuel(w.time));
        if(r>=limit)return false;
        var outward=Flat(a.pos-s.at);
        if(outward.sqrMagnitude<.0003f)outward=n%2==0?Vector3.right:-Vector3.right;
        outward.Normalize();
        Vector3 skirt=Vector3.Cross(Y,outward)*((n&1)==0?.54f:-.54f);
        var move=(outward*Clamp((limit-r)*2.87f,.31f,1.97f)+skirt)*dt;
        if(a.state!=BehaviourState.Listen){a.Enter(BehaviourState.Listen);mind[n].nextLook=0;}
        var old=a.pos;
        a.pos=Slide(old,move,.49f);
        a.speed=Min(2.25f,(a.pos-old).magnitude/Max(.001f,dt));
        a.gaze=s.at;Face(a,s.at,dt*342);w.repelled|=1<<n;
        return true;
    }
}
}
