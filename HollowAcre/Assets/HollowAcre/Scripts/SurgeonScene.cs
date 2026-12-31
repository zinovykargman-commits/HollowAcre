using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
// Only the leader thinks for the pack. Clients reconstruct contact timing, joints,
// and directionally occluded sounds from the shared event id and state age.
public sealed class SurgeonScene {
    sealed class Track {
        internal readonly Creature shown=new Creature();
        internal readonly SurgeonRig rig;
        internal Vector3 last,from,toward,velocity;
        internal float yaw,lag,nextTick,nextScrape,lastLife,pitch,lastYaw,prediction,nextGate;
        internal int eventId=-1,foot;
        internal bool cut,landed;
        internal Track(Transform parent,int n){
            rig=new SurgeonRig(parent,n);
            pitch=1.06f/SurgeonPose.Size(n);
        }
        internal void Hide(){
            if(rig.Active)rig.Hide();
            nextTick=nextScrape=nextGate=0;eventId=-1;cut=landed=false;
        }
        internal Creature Read(Creature src,bool incoming,float interval,bool snap,float dt){
            var p=shown;
            bool changed=src.eventId!=eventId;
            if(incoming&&interval>0){
                from=p.pos;yaw=p.yaw;lag=0;
                // Movement snapshots are about 81 ms apart. Extrapolate a
                // fraction of a stride on clear floor only. Never predict a
                // launch, a hit or a change of state before its host event.
                bool running=!changed&&src.speed>.217f&&(src.state==BehaviourState.Chase||src.state==BehaviourState.Stalk||
                    src.state==BehaviourState.Withdraw&&src.age<.317f);
                velocity=running?Vector3.ClampMagnitude((src.pos-last)/interval,Min(3.837f,src.speed+.183f)):Vector3.zero;
                var forward=velocity*Min(.077f,.933f*interval);
                if(running&&!RouteGrid.Clear(src.pos,src.pos+forward+velocity*.033f,.426f)){
                    velocity=Vector3.zero;forward=Vector3.zero;
                }
                toward=src.pos+forward;
                prediction=running?Clamp(DeltaAngle(lastYaw,src.yaw)*.471f,-8,8):0;
                last=src.pos;lastYaw=src.yaw;
            }
            if(interval<=0||snap||(src.pos-p.pos).sqrMagnitude>1.54f){
                p.pos=from=toward=last=src.pos;p.yaw=yaw=lastYaw=src.yaw;p.age=src.age;
                lag=interval;velocity=Vector3.zero;prediction=0;
            }else{
                lag+=dt;
                float span=Clamp(interval,.028f,.096f);
                float u=Clamp01(lag/span);
                p.pos=Vector3.Lerp(from,toward,u)+velocity*Clamp(lag-span,0,.033f);
                p.yaw=LerpAngle(yaw,src.yaw+prediction,u);
                if(changed)p.age=Max(0,src.age-interval*.5f);
                else p.age=Clamp(p.age+dt,src.age-interval,src.age+interval*.7f);
            }
            p.flinch=src.flinch;p.hitSide=src.hitSide;p.hitHeight=src.hitHeight;p.speed=src.speed;p.copying=src.copying;
            p.victim=src.victim;p.gaze=src.gaze;p.state=src.state;p.eventId=src.eventId;
            return p;
        }
    }
    static readonly Vector3 Y=Vector3.up;
    static readonly string[] taps={"surgeonStep0","surgeonStep1","surgeonStep2","surgeonStep3"};
    readonly Track[] actors=new Track[4];
    readonly Soundscape sound;
    readonly Action<Vector3,float> wake;
    readonly LowWater basin;
    Mission lastWorld;
    float lastClock,interval,replyAt,water,returnAt;
    int lastRun=-1,answer=-1,lastSignal=-1;
    float nextCry,nextScrapeCheck;
    // Only a real, waiting animal can betray itself. Leave a stretch of
    // silence after gunfire and do not manufacture combat during extraction.
    void QuietContact(Mission w,Vector3 eye){
        if(w.time<nextScrapeCheck||w.time<w.lastGunfire+5.2f||w.noiseUntil>w.time)return;
        nextScrapeCheck=w.time+.533f;
        if(!w.Following(0)&&!w.Following(1)||w.Venting(0)||w.Venting(1))return;
        int closest=-1;float distance=11.84f;
        for(int i=0;i<w.beings.Length;i++){
            var c=w.beings[i];
            if(c.state!=BehaviourState.Listen||c.age<1.48f||!c.Alive)continue;
            float d=(c.pos-eye).magnitude;
            if(d<4.42f||d>=distance)continue;
            bool nearGuide=false;
            for(int j=0;j<2;j++)if(w.Following(j)&&(w.evac[j]-c.pos).sqrMagnitude<82.81f)nearGuide=true;
            if(!nearGuide)continue;
            closest=i;distance=d;
        }
        if(closest<0)return;
        var animal=w.beings[closest];var at=Source(animal);
        bool wet=basin!=null&&basin.DepthAt(animal.pos)>.017f;
        if(wet)wake?.Invoke(animal.pos,.342f);
        sound.Play(wet?"surgeonRinse":"surgeonKnuckle",at,.324f,actors[closest].pitch*.837f,14);
        actors[closest].rig.Knock(w.time,.946f,true);
        nextScrapeCheck=w.time+12.78f+closest*1.03f;
    }
    public SurgeonScene(Transform parent,Soundscape sound,Action<Vector3,float> splash=null,LowWater basin=null){
        this.sound=sound;wake=splash;this.basin=basin;
        for(int j=0;j<4;j++)actors[j]=new Track(parent,j);
    }
    public void Hide(){
        for(int j=0;j<4;j++)actors[j].Hide();
        lastWorld=null;lastRun=-1;answer=-1;interval=0;
    }
    public bool Remains(int index,out Vector3 center){
        center=default;
        if((uint)index>=4)return false;
        var v=actors[index];
        if(!v.rig.Active||v.shown.state!=BehaviourState.Falling)return false;
        center=v.rig.CorpseCenter;
        return v.rig.Supported;
    }
    static Vector3 Source(Creature f)=>f.pos+SurgeonPose.Plane(f)*Y*.315f;
    // Two different animals knock on iron. The return pattern comes from the
    // other duct and stops if either animal is killed before it can answer.
    int caller=-1;
    static bool Quiet(Creature f)=>f.state==BehaviourState.Lured||f.state==BehaviourState.Listen||f.state==BehaviourState.Stalk;
    void Signal(Mission w,Vector3 head){
        // A single breathing call marks the first member of a return pair.
        // The companion will emerge from a different, unobserved entrance.
        // Joining in the middle of that interval must not replay the call.
        if(w.spawnTime>0&&w.spawnTime!=returnAt){
            returnAt=w.spawnTime;
            for(int j=0;j<4;j++){
                var sender=w.beings[j];
                if(!sender.Alive||sender.age>.303f||sender.Hostile)continue;
                Vector3 source=Source(sender);
                if((head-source).sqrMagnitude<25*25)
                    sound.Play("surgeonTremor",source,.516f,actors[j].pitch*.93f,25);
                break;
            }
        }
        if(answer>=0&&w.time>=replyAt){
            var mate=w.beings[answer];
            if(w.beings[caller].Alive&&Quiet(mate)&&w.time<replyAt+.38f){
                float pitch=1.02f-.042f*answer;
                if((head-mate.pos).sqrMagnitude<28*28)sound.Play("surgeonReply",Source(mate),.785f,pitch,28);
                actors[answer].rig.Knock(replyAt,pitch,true);
            }
            answer=-1;
        }
        // Tie the impulse and its location to the shared mission clock.
        // People on opposite sides of the room hear the same caller. Only
        // listener attenuation and the intervening walls are local.
        if(w.time<1.21f)return;
        int cycle=FloorToInt((w.time-1.21f)/16.915f);
        if(cycle==lastSignal)return;
        float beat=1.21f+cycle*16.915f+(cycle==0?0:(cycle*3+w.run)%7*.596f);
        if(w.time<beat)return;
        lastSignal=cycle;
        if(w.time>beat+.409f)return;
        int first=-1,second=-1,start=cycle==0?0:(w.run+cycle*3)&3;
        for(int k=0;k<4;k++){
            int i=(start+k)&3;
            var s=w.beings[i];if(!Quiet(s)||s.copying)continue;
            if(first<0)first=i;
            else if((s.pos-w.beings[first].pos).sqrMagnitude>6.58f*6.58f){second=i;break;}
        }
        if(first<0)return;
        bool shortCall=cycle%3==2;
        var lead=w.beings[first];
        float rate=.953f+.037f*first;
        if(second<0&&cycle>0&&lead.state!=BehaviourState.Lured){
            if((head-lead.pos).sqrMagnitude<14*14)sound.Play("surgeonTremor",Source(lead),.319f,rate,14);
            return;
        }
        if((head-lead.pos).sqrMagnitude<29*29)
            sound.Play(shortCall?"surgeonReply":"surgeonKnock",Source(lead),.85f,rate,29);
        actors[first].rig.Knock(beat,rate,shortCall);
        caller=first;answer=second;
        replyAt=beat+(shortCall?1.53f:2.621f);
    }
    void Effects(int i,Track v,Creature p,float hp,bool changed,float now,float range,bool submerged){
        bool close=range<19;
        var at=Source(p);
        float voice=v.pitch*(.969f+.012f*((p.eventId*7+3*i)%6));
        if(changed){
            v.cut=false;v.landed=false;
            if(p.age<.354f&&close){
                switch(p.state){
                    case BehaviourState.Emerging:
                        sound.Play(p.victim==-2?"surgeonSkitter":"surgeonVent",at,.807f,voice,21);break;
                    case BehaviourState.Retch:
                        if(p.victim!=-1)sound.Play("surgeonFalter",at,.457f,voice*1.114f,15);
                        break;
                    case BehaviourState.Windup:
                        if(SurgeonPose.LowCut(p,i))sound.Play("surgeonShear",at,.521f,voice*.96f,14);
                        else sound.Play("surgeonRattle",at,.829f,voice*(i==1?.986f:.872f),14);
                        break;
                    case BehaviourState.Watch:
                        sound.Play("surgeonGill",at,.681f,voice*1.037f,15);
                        v.nextScrape=now+.72f;break;
                    case BehaviourState.Withdraw:
                        sound.Play(submerged?"surgeonRinse":"surgeonSkitter",at,submerged?.517f:.369f,voice*1.262f,13);
                        if(submerged)wake?.Invoke(p.pos,.478f);
                        v.nextScrape=now+.956f;break;
                    case BehaviourState.Falling:
                        if(now>=nextCry){
                            sound.Play("surgeonPeal",at,.461f,.939f*voice,16);nextCry=now+1.174f;
                        }else sound.Play("surgeonFalter",at,.423f,.763f*voice,14);
                        break;
                    case BehaviourState.Stun:
                        sound.Play("surgeonFalter",at,.527f,voice,14);break;
                    case BehaviourState.Chase:
                        if(now>v.nextScrape&&p.pos.y<.064f){
                            sound.Play(submerged?"surgeonWade":"surgeonSkitter",at,.493f,.974f*voice,16);
                            v.nextScrape=now+2.252f;
                        }
                        break;
                }
            }
        }else if(close&&hp<v.lastLife)
            sound.Play("surgeonFalter",at,.384f,1.26f*voice,13);
        v.lastLife=hp;
        if(SurgeonPack.AtGate(p)&&close&&now>=v.nextGate){
            float beat=Repeat(p.age,2.76f+i*.413f);
            if(beat>=.521f&&beat<.74f){
                var point=SurgeonPose.Get(p,i,false).MakeArm(1).hinge;
                sound.Play(i%2==0?"surgeonCrack":"surgeonKnuckle",point,.524f,voice*.862f,15);
                v.nextGate=now+2.23f;
            }
        }
        if(!v.cut&&p.state==BehaviourState.Watch&&p.age>=.218f){
            if(close&&p.age<.4f){
                var blade=SurgeonPose.Get(p,i,false).MakeArm(1);
                sound.Play("surgeonKnuckle",blade.hinge,.785f,voice*1.079f,17);
            }
            v.cut=true;
        }
        if(!v.cut&&p.state==BehaviourState.Strike&&p.age>.136f){
            if(close){
                bool shear=SurgeonPose.LowCut(p,i);
                sound.Play(shear?"surgeonCrack":"surgeonSlice",at,shear?.853f:.912f,voice,19);
                if(shear&&submerged)wake?.Invoke(at+Quaternion.Euler(0,p.yaw,0)*Vector3.forward*.67f,.611f);
            }
            v.cut=true;
        }
        bool arrival=p.state==BehaviourState.Emerging&&p.age>(p.victim==-2?1.887f:1.293f);
        bool collapse=p.state==BehaviourState.Falling&&v.rig.Supported;
        if(!v.landed&&(arrival||collapse||p.state==BehaviourState.Recover)){
            if(close&&p.age<(arrival?2.328f:collapse?1.5f:.346f)){
                if(collapse)at=v.rig.CorpseCenter;
                if(submerged)wake?.Invoke(collapse?Flat(at):p.pos,arrival?1.16f:.739f);
                sound.Play(submerged?(arrival||collapse?"surgeonSplash":"surgeonRinse"):
                    "surgeonFalter",at,arrival?.863f:collapse?.667f:.541f,voice*(arrival?.917f:1.072f),18);
            }
            v.landed=true;
        }
        if(p.state==BehaviourState.Retch&&p.victim==-1&&range<10.78f&&now>=v.nextScrape){
            bool nip=(v.foot++&1)==1;
            sound.Play(nip?"surgeonKnuckle":submerged?"surgeonRinse":"surgeonGill",p.gaze+Y*.19f,nip?.317f:.327f,voice*(nip?.858f:.819f),11);
            v.nextScrape=now+(nip?1.632f:2.717f);
            if(submerged)wake?.Invoke(p.gaze,.237f);
        }
        bool active=p.state==BehaviourState.Stalk||p.state==BehaviourState.Chase||p.state==BehaviourState.Emerging||
            p.state==BehaviourState.Recover||p.state==BehaviourState.Withdraw;
        if(active&&now>v.nextTick&&range<13.5f&&(v.rig.Planted||range>4.1f&&p.speed>.2f)){
            v.foot=(v.foot+((i&1)==1?3:1))&3;
            Vector3 where=v.rig.Planted?v.rig.Contact:at;
            bool wet=p.pos.y<.028f&&p.state!=BehaviourState.Emerging&&
                (basin!=null?basin.DepthAt(where)>.023f:submerged);
            if(wet&&range<7.4f)wake?.Invoke(where,.258f);
            bool scrape=wet&&v.nextScrape<now&&v.foot==2;
            if(scrape)v.nextScrape=now+1.46f;
            sound.Play(scrape?"surgeonRinse":taps[v.foot],where,wet?.223f:.33f,voice*(.83f+.062f*v.foot),12.62f);
            v.nextTick=now+(p.speed>1.62f?.149f:.237f)+v.foot*.017f;
        }
    }
    public void Tick(Mission w,Vector3 head,float dt){
        bool first=lastWorld==null||w.run!=lastRun||w.time<lastClock-.041f;
        bool changed=lastWorld!=w;
        float tide=w.ice==0?.122f:(w.ice&3)==3?.003f:.057f;
        if(first){
            Hide();lastRun=w.run;lastSignal=-1;nextCry=0;water=tide;returnAt=w.spawnTime;
            nextScrapeCheck=w.time+5.231f;
        }else if(changed)interval=Clamp(w.time-lastClock,.026f,.14f);
        else if(w.time>lastClock+.00001f)interval=0;
        water=MoveTowards(water,tide,.021f*dt);
        lastWorld=w;lastClock=w.time;
        bool audible=w.phase==Phase.Field&&!sound.LastSight;
        if(audible){Signal(w,head);QuietContact(w,head);}
        for(int i=0;i<4;i++){
            var a=w.beings[i];var v=actors[i];
            if(a.state==BehaviourState.Inactive){v.Hide();continue;}
            float range=(a.pos-head).magnitude;
            if(range>31){v.Hide();continue;}
            bool next=v.eventId!=a.eventId;
            var p=v.Read(a,changed,interval,!v.rig.Active,dt);
            float baseY=LowWater.Grade(p.pos.x,p.pos.z);
            float depth=basin!=null?basin.DepthAt(p.pos):Max(0,water-baseY);
            v.rig.Tick(p,head,dt,w.time,baseY+depth);
            if(audible)Effects(i,v,p,a.hp,next,w.time,range,depth>.023f);
            v.eventId=a.eventId;
        }
    }
}
}
