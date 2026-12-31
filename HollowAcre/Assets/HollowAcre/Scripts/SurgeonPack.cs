using UnityEngine;
using HollowAcre.Net;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
// The room leader alone resolves movement, perception, attacks and shots. None of
// the pack's local pathfinding or rendering data has to cross the room socket.
public sealed partial class SurgeonPack {
    static readonly Vector3 Y=Vector3.up,Z=Vector3.forward;
    // The grating is live even with the leaves folded. The floor solver
    // reserves space for a full bent leg and the open scythe, on all three
    // accessible sides of the freight deck.
    const float Grille=-18.77f,Front=-17.49f,Side=3.59f;
    static bool OnDeck(Vector3 p)=>LowWater.Grade(p.x,p.z)>.01f;
    internal static bool AtGate(Creature f)=>f.state==BehaviourState.Listen&&f.pos.z< -16.27f&&
        Abs(f.pos.x)<3.02f&&OnDeck(f.gaze);
    public static bool GateAcross(Mission w,Vector3 a,Vector3 b){
        if(!w.deep||w.extraction<=0||Abs(a.z-b.z)<.00001f)return false;
        float t=(Grille-a.z)/(b.z-a.z);
        if(t<0||t>1)return false;
        float x=Abs(Lerp(a.x,b.x,t));
        if(x>2.44f||Lerp(a.y,b.y,t)>3.08f)return false;
        return x>=LowWater.GateHalfWidth(w.extraction);
    }
    static Vector3 Sill(Vector3 start,Vector3 end){
        if(end.z>=Front||Abs(end.x)>=Side)return end;
        if(start.z>=Front-.0001f)end.z=Front;
        else if(Abs(start.x)>=Side-.0001f)end.x=Sign(start.x)*Side;
        return end;
    }
    struct Port {
        internal readonly Vector3 start,land;
        internal readonly int yaw;
        internal Port(float x,float y,float z,int rotation,float dx=0,float dz=0) {
            start=new Vector3(x,y,z);yaw=rotation;land=new Vector3(x+dx,0,z+dz);
        }
    }
    // The first five starts are contact planes on the red pipe and the four
    // removable grilles. The remaining starts are concealed piles on the floor.
    static readonly Port[] ports={
        new Port(-3.2f,3.64f,-5,90,3),new Port(8.82f,2.72f,1.3f,-90,-1.06f),
        new Port(-21.82f,2.48f,-1,90,1.06f),new Port(21.82f,2.48f,5,-90,-1.06f),
        new Port(2.5f,2.58f,24.82f,180,0,-1.06f),new Port(9.8f,0,-13.3f,-90),
        new Port(-8,0,19.6f,90),new Port(-6.9f,0,5.5f,135)
    };
    sealed class Sense {
        internal Vector3 goal,pathGoal,leg,remembered,cover;
        internal float nextRoute,lastSeen=-100,nextLook,pinned,heard=-1;
        internal float searchCover,flankUntil,hold,displayAfter,lastClap,workerStep,screenUntil;
        internal int partner=-1;
        internal int target=-1;
        internal bool direct;
        internal Vector3 evasion,screen;
        internal void Reset(){
            nextRoute=nextLook=pinned=searchCover=flankUntil=hold=0;
            lastSeen=-100;target=partner=-1;direct=false;heard=workerStep=-1;
            evasion=Vector3.zero;displayAfter=lastClap=screenUntil=0;
        }
    }
    readonly Sense[] mind={new Sense(),new Sense(),new Sense(),new Sense()};
    readonly Vector3[] lastFoot=new Vector3[4],pace=new Vector3[4];
    readonly float[] elapsed=new float[4];
    readonly Vector3[] lastWorker=new Vector3[2],footfall=new Vector3[2],heading=new Vector3[2];
    readonly float[] stride=new float[2],stamp={-10,-10};
    float crisisUntil,nextDisplay;
    int serial=-1,lastPump,lastAid;
    static bool Living(Mission w,int i)=>i>=0&&i<4&&w.Here(i)&&w.health[i]>0;
    static bool Rising(Creature a)=>a.state==BehaviourState.Lured||a.state==BehaviourState.Emerging;
    static int Active(Mission w){
        int n=0;
        for(int i=0;i<4;i++)if(w.beings[i].Alive)n++;
        return n;
    }
    static int FirstFree(Mission w){
        for(int i=0;i<4;i++)if(w.beings[i].state==BehaviourState.Inactive)return i;
        return -1;
    }
    static int PortIndex(Creature a)=>Clamp(-2-a.victim,0,ports.Length-1);
    static void Place(Mission w,int n,int gate,bool listen){
        var a=w.beings[n];var p=ports[gate];
        a.pos=p.start;a.yaw=p.yaw;a.gaze=p.land;a.victim=-2-gate;
        // Threat comes from the hunt, not extra health in larger crews.
        a.hp=2;
        a.speed=a.flinch=a.hitSide=a.hitHeight=0;
        if(gate>=5){
            a.victim=-1;a.gaze=a.pos+Quaternion.Euler(0,a.yaw,0)*Z*(gate==7?.335f:2);
            a.Enter(gate==7?BehaviourState.Retch:BehaviourState.Listen);
        }else a.Enter(listen?BehaviourState.Lured:BehaviourState.Emerging);
    }
    public static void Begin(Mission w){
        for(int i=0;i<4;i++){
            var f=w.beings[i];f.hp=0;f.speed=0;f.victim=-1;f.pos=Vector3.zero;
            f.Enter(BehaviourState.Inactive);
        }
        w.searchAt=w.blackout?13.7f:22.1f;
        // In Low Water this existing clock records the end of a paired
        // arrival's rest interval. Zero means it has not happened this run.
        w.spawnTime=0;
        Place(w,0,0,true);
        Place(w,1,2+(w.run&1),true);
        Place(w,2,3-(w.run&1),true);
        Place(w,3,w.run%3==0&&(w.blackout||w.Count>1)?4:7,true);
    }
    void ReadSteps(Mission w,PlayerPose[] team,float dt){
        for(int i=0;i<4;i++){
            var d=Flat(team[i].root-lastFoot[i]);
            elapsed[i]+=dt;
            if(!Living(w,i)||d.sqrMagnitude>2.1f){pace[i]=Vector3.zero;elapsed[i]=0;}
            else if(d.sqrMagnitude>.0000002f){
                float t=Clamp(elapsed[i],.003f,.27f);
                pace[i]=Vector3.Lerp(pace[i],Vector3.ClampMagnitude(d/t,4.1f),Damp(7,t));
                elapsed[i]=0;
            }else if(elapsed[i]>.086f)pace[i]=Vector3.Lerp(pace[i],Vector3.zero,Damp(13,dt));
            lastFoot[i]=team[i].root;
        }
        // A limp carries through a quiet gallery. Only leave a mark when a
        // foot comes down, so stopping behind the pipe really does go silent.
        for(int i=0;i<2;i++){
            Vector3 at=w.evac[i],change=Flat(at-lastWorker[i]);
            lastWorker[i]=at;
            if(((w.aided&~w.boarded)&(1<<i))==0||change.sqrMagnitude>1f){
                stride[i]=0;stamp[i]=-10;continue;
            }
            float distance=change.magnitude;
            stride[i]+=distance;
            if(stride[i]<(i==0?.674f:.79f)||distance<.0002f)continue;
            stride[i]=0;footfall[i]=Flat(at);stamp[i]=w.time;heading[i]=change/distance;
        }
    }
    static bool Visible(Vector3 from,Vector3 target) =>
        !Physics.Linecast(from,target,Walls,QueryTriggerInteraction.Ignore);
    static float Closest(Mission w,PlayerPose[] players,Vector3 point){
        float best=100;
        for(int j=0;j<4;j++)if(Living(w,j))best=Min(best,GroundDistance(players[j].root,point));
        return best;
    }
    // An empty duct may refill only outside the immediate player circle. Ground
    // piles must also be out of direct view so nothing materializes in a headlamp.
    static int FindEntry(Mission w,PlayerPose[] team,int slot,bool outbound){
        int result=-1;
        float best=float.MaxValue;
        for(int j=0;j<ports.Length;j++){
            int k=(j+slot+w.run+(int)(w.time*.077f))%ports.Length;
            var p=ports[k];
            float range=Closest(w,team,p.land);
            if(range<(k<5?4.95f:8.2f))continue;
            bool occupied=false;
            for(int n=0;n<4&&!occupied;n++){
                var f=w.beings[n];if(n==slot||f.state==BehaviourState.Inactive)continue;
                float separation=GroundDistance(p.land,f.pos);
                if((Rising(f)&&PortIndex(f)==k)||separation<(f.Alive?3.01f:1.48f))occupied=true;
            }
            if(occupied)continue;
            for(int n=0;n<4&&!occupied;n++)if(Living(w,n)){
                var eye=team[n].head;var spot=p.start+(k>=5?Y*.36f:k==0?-Y*.297f:Vector3.zero);
                var ray=spot-eye;
                if(Vector3.Dot(team[n].headRot*Z,ray)>.323f*ray.magnitude&&Visible(eye,spot))occupied=true;
            }
            if(occupied)continue;
            float score=Abs(range-10.6f)+j*.47f+(k>=5?.427f:0);
            // The overhead return carries the sound of the opened north
            // gates. An occupied or visible grille is still excluded above.
            if(outbound&&k<5&&p.land.z<11.5f)score-=Min(8.71f,Max(0,range-8f))+(k==0||k==1?2.76f:.84f);
            if(w.spawnTime>w.time){
                // The other side of the plant is a poor answer if the
                // pack is already following the wounded along the gallery.
                if(k==0||k==1||k==7)score-=6.15f;
                if(k==2||k==3)score+=range>16?8.22f:2.45f;
            }
            if(score<best){best=score;result=k;}
        }
        return result;
    }
    static bool PairReady(Mission w,PlayerPose[] team){
        if(w.aided==0||w.boarded!=0||w.Count<2)return false;
        int ready=0;
        Vector3 anchor=Vector3.zero;
        for(int i=0;i<4;i++)if(w.Here(i)){
            if(w.health[i]<=0||GroundDistance(team[i].root,LowWater.Exit)<15.6f)return false;
            if(ready==0)anchor=team[i].root;
            else if(GroundDistance(anchor,team[i].root)>11.72f)return false;
            if(w.health[i]>45)ready++;
        }
        return ready>=2;
    }
    void Reinforce(Mission w,PlayerPose[] team,bool alarm){
        if(w.time<w.searchAt&&!alarm)return;
        bool calm=!w.blackout&&w.Count<=1;
        int slot=FirstFree(w);
        int ceiling=calm?(w.ice==0?2:3):4;
        bool answering=w.spawnTime>w.time;
        bool pair=PairReady(w,team);
        // Offer this once, when a healthy group has cleared the room.
        // If the group splits, loses a member or walks into the lift while
        // the second animal is on its way, it stays in the duct.
        if(answering&&(!pair||slot<0||Active(w)!=1)){
            w.searchAt=w.spawnTime;return;
        }
        if(slot<0||Active(w)>=ceiling){w.searchAt=w.time+(calm?8.5f:4.28f);return;}
        bool outbound=(w.aided==3||answering)&&w.boarded==0;
        int gate=FindEntry(w,team,slot,outbound);
        if(gate<0){w.searchAt=answering?w.spawnTime:w.time+3.2f;return;}
        // The return hunter takes its time. It must hear a local disturbance
        // or be approached before dropping into the water.
        bool wait=outbound&&gate<5&&Closest(w,team,ports[gate].land)>8.1f;
        Place(w,slot,gate,wait);mind[slot].Reset();
        float period=(calm?23.65f:w.blackout?10.9f:15.87f)+(w.run+slot*2)%5;
        if(answering)w.searchAt=w.spawnTime;
        else if(pair&&w.spawnTime==0&&Active(w)==1&&FirstFree(w)>=0){
            // Move the second arrival forward and spend its entire ordinary
            // interval now. A replacement host inherits both deadlines.
            w.spawnTime=w.time+2*period;w.searchAt=w.time+1.61f+(w.run%3)*.34f;
        }else w.searchAt=w.time+period;
    }
    static void Face(Creature f,Vector3 at,float amount){
        Vector3 d=Flat(at-f.pos);if(d.sqrMagnitude<.0001f)return;
        f.yaw=MoveTowardsAngle(f.yaw,Atan2(d.x,d.z)*Rad2Deg,amount);
    }
    static void Scuttle(Creature f,Vector3 point,int side,float offset,float degrees){
        var bearing=Flat(point-f.pos);
        if(bearing.sqrMagnitude<.0001f)return;
        Face(f,f.pos+Quaternion.AngleAxis(((side&1)==0?1:-1)*offset,Y)*bearing,degrees);
    }
    static void EnterWalk(Creature f,BehaviourState to){
        if(f.state!=to)f.Enter(to);
    }
    void Emerge(Mission w,PlayerPose[] players,Creature a,Sense m,float dt,bool pump){
        int i=PortIndex(a);Port p=ports[i];
        if(a.state==BehaviourState.Lured){
            a.speed=0;
            bool audible=w.noiseUntil>w.time&&GroundDistance(w.noise,p.land)<15.26f;
            for(int j=0;j<2&&!audible;j++){
                if(w.time-stamp[j]>.231f||GroundDistance(p.land,footfall[j])>9.7f)continue;
                audible=Visible(p.start+SurgeonPose.Plane(a)*Y*.33f,footfall[j]+Y*.66f);
            }
            bool close=Closest(w,players,p.land)<(i==0?5.72f:i==4?7.26f:8.75f);
            bool disturbed=a.flinch>.012f||pump&&Closest(w,players,p.land)<19f;
            bool waited=i==0?a.age>17.3f:a.age>45.3f+i*5.68f;
            if((close||audible||disturbed||waited)&&w.time>(disturbed?.08f:i==0?1.45f:3.61f))a.Enter(BehaviourState.Emerging);
            return;
        }
        float t=a.age;Vector3 old=a.pos;
        if(i==0){
            float cross=SurgeonPose.Ease(.142f,1.234f,t);
            float fall=Clamp01((t-1.196f)/.706f);
            a.pos=Vector3.Lerp(p.start,p.land,cross);a.pos.y=p.start.y*(1-fall*fall);
        }else{
            float climb=SurgeonPose.Ease(.087f,1.324f,t);
            float push=SurgeonPose.Ease(.772f,1.436f,t);
            a.pos=Vector3.Lerp(p.start,p.land,push);a.pos.y=p.start.y*(1-climb);
        }
        a.speed=(a.pos-old).magnitude/Max(dt,.001f);
        if(t>=(i==0?2.224f:1.469f)){
            a.pos=p.land;a.victim=-1;a.speed=0;
            a.gaze=a.pos+Quaternion.Euler(0,a.yaw,0)*Z*2.1f;
            m.Reset();a.Enter(BehaviourState.Listen);
        }
    }
    bool HearEscort(Mission w,Creature f,Sense m,int n){
        if((w.aided&~w.boarded)==0||w.time-m.lastSeen<.574f)return false;
        int choice=-1;float nearest=99;
        for(int j=0;j<2;j++){
            if(w.Waiting(j)||w.time-stamp[j]>.259f||stamp[j]<=m.workerStep)continue;
            float gap=GroundDistance(f.pos,footfall[j]);
            if(gap>=nearest||gap>11.25f)continue;
            if(gap>4.11f&&!Visible(f.pos+Y*.36f,footfall[j]+Y*.734f))continue;
            nearest=gap;choice=j;
        }
        if(choice<0)return false;
        m.workerStep=stamp[choice];m.target=-1;m.direct=false;
        Vector3 mark=footfall[choice];
        // Bound the guess to the floor the worker actually crossed. A
        // change of direction between footfalls can fool this intercept.
        Vector3 along=heading[choice],side=Vector3.Cross(Y,along);
        Vector3 cut=mark+along*(nearest>4.47f?2.23f:.46f)+side*((n&1)==0?1.04f:-1.04f);
        if(!RouteGrid.Clear(mark,cut,.431f))cut=mark;
        m.lastSeen=w.time-.41f;
        m.remembered=Flat(cut)+Y*.19f;
        return true;
    }
    void SenseRoom(Mission w,PlayerPose[] players,Creature f,Sense memory,int n,bool shock){
        if(w.time<memory.nextLook&&!shock)return;
        memory.nextLook=w.time+.067f+n*.008f;
        Vector3 eye=f.pos+Y*.414f;
        int choice=-1;float cost=1000;bool direct=false;
        for(int j=0;j<4;j++)if(Living(w,j)){
            var player=players[j];var d=Flat(player.root-f.pos);
            float distance=d.magnitude;
            bool crouched=Kinetics.PhysicalDrop(player.height,player.head.y,player.headRot)>.237f;
            bool seen=distance<21&&Visible(eye,player.head);
            bool lamp=seen&&(player.flags&Suit.Torch)!=0&&Vector3.Dot(player.headRot*Z,(eye-player.head).normalized)>.782f;
            float sound=pace[j].magnitude;
            bool running=sound>2.7f;
            float audible=sound<.331f?0:crouched?2.61f:running?12.9f:6.37f;
            bool heard=distance<audible*(seen?1:.43f);
            bool looking=distance<1.85f||Vector3.Dot(Quaternion.Euler(0,f.yaw,0)*Z,d)>-.273f*distance;
            bool lit=seen&&(lamp||looking&&distance<(crouched?6.11f:13.61f)||distance<7.98f&&j==memory.target&&memory.direct);
            if(!lit&&!heard&&!shock)continue;
            if(!lit&&!heard&&distance>5.28f)continue;
            int claimed=0;
            for(int b=0;b<4;b++)if(b!=n&&w.beings[b].Alive&&w.beings[b].victim==j)claimed++;
            float score=distance-(lit?3.12f:0)-(lamp?2.19f:0)+(j==memory.target?-1.15f:0)+claimed*1.619f;
            if(cost>score){choice=j;cost=score;direct=lit;}
        }
        bool fresh=w.noiseUntil>w.time&&Abs(memory.heard-w.noiseUntil)>.001f;
        if(fresh)memory.heard=w.noiseUntil;
        // A pressure dump masks distant footsteps and draws the hunters
        // toward its strainer. A gunshot, light in the eyes, an injury or
        // a close target beats it. Never cancel a claw stroke already begun.
        bool shot=w.time-w.lastGunfire<1.83f&&w.noiseUntil>w.time+4.51f;
        if(!shock&&!shot){
            float nearest=w.blackout?16.6f:20.35f;
            int line=-1;
            for(int k=0;k<2;k++)if(w.Venting(k)){
                float d=GroundDistance(f.pos,LowWater.ReliefDrain(k));
                if(d<nearest){nearest=d;line=k;}
            }
            if(line>=0){
                bool committed=false;
                if(choice>=0){
                    var close=players[choice];var beam=eye-close.head;
                    committed=GroundDistance(close.root,f.pos)<3.82f||
                        direct&&(close.flags&Suit.Torch)!=0&&Vector3.Dot(close.headRot*Z,beam.normalized)>.83f;
                }
                if(!committed){
                    memory.direct=false;memory.lastSeen=w.time;memory.target=-1;
                    f.victim=-1;f.gaze=memory.remembered=LowWater.ReliefDrain(line);
                    return;
                }
            }
        }
        if(choice>=0){
            var player=players[choice];
            memory.lastSeen=w.time;memory.direct=direct;
            memory.target=choice;memory.remembered=direct?player.head:Flat(player.root)+Y*.156f;
            if(!direct){
                memory.remembered.x=Round(memory.remembered.x*1.3f)/1.3f;
                memory.remembered.z=Round(memory.remembered.z*1.3f)/1.3f;
            }
        }else{
            memory.direct=false;
            bool hear=fresh&&GroundDistance(f.pos,w.noise)<(w.noiseUntil-w.time>4.4f?24.6f:13.26f);
            if(hear){ memory.lastSeen=w.time;memory.target=-1;memory.remembered=w.noise;}
            else if(!HearEscort(w,f,memory,n)&&w.time-memory.lastSeen>1.69f){
                // A pack-mate's warning is a last known location, never continuous tracking.
                for(int j=0;j<4;j++){
                    if(j==n||!mind[j].direct||(!w.beings[j].Hostile&&w.beings[j].state!=BehaviourState.Watch))continue;
                    if(GroundDistance(f.pos,w.beings[j].pos)>14.7f)continue;
                    memory.remembered=mind[j].remembered;
                    memory.target=mind[j].target;memory.lastSeen=w.time-.839f;break;
                }
            }
        }
        if(w.time-memory.lastSeen<5.27f){
            f.victim=memory.target;
            f.gaze=memory.remembered;
        }
    }
    static Vector3 Slide(Vector3 start,Vector3 motion,float clearance){
        // A broad stance steers around equipment. A second narrow sweep catches
        // corners when a tucked animal is already inside that clearance radius.
        var broad=Pilot.Move(start,motion,.687f,out _,clearance);
        var next=Pilot.Move(start,broad-start,.649f,out _,.313f);
        return Sill(start,next);
    }
    void Travel(Mission w,Creature f,Sense memory,int index,RouteGrid grid,Vector3 target,float rate,float dt){
        if(w.time>=memory.nextRoute||(target-memory.pathGoal).sqrMagnitude>1.41f||GroundDistance(f.pos,memory.leg)<.118f){
            memory.pathGoal=target;
            memory.nextRoute=w.time+.164f+.031f*index;
            memory.leg=grid==null?Flat(target):grid.Next(f.pos,Flat(target),.673f);
        }
        Vector3 toward=Flat(memory.leg-f.pos);
        var dir=toward.normalized;
        Vector3 spread=Vector3.zero;
        for(int j=0;j<4;j++){
            if(index==j||!w.beings[j].Alive||Rising(w.beings[j]))continue;
            var d=f.pos-w.beings[j].pos;
            float length=d.magnitude;
            if(length>1.46f)continue;
            if(length<.002f)d=index>j?Vector3.left:Vector3.right;
            spread+=d.normalized*Clamp((1.46f-length)*1.94f,0,1.41f);
        }
        if(toward.sqrMagnitude<.034f)rate*=.47f;
        f.speed=MoveTowards(f.speed,rate,dt*(rate>f.speed?8.795f:13.77f));
        Vector3 previous=f.pos;
        Vector3 motion=Vector3.ClampMagnitude(dir+spread*.86f,1)*Min(toward.magnitude,dt*f.speed);
        // Leave space for the broad walking-leg arc on both sides of
        // consoles. Narrow the stance only if an actual obstruction persists.
        float padding=memory.pinned<.402f?.719f:.653f;
        f.pos=Slide(f.pos,motion,padding);
        memory.pinned=(f.pos-previous).sqrMagnitude<dt*dt*.096f?memory.pinned+dt:0;
        if(memory.pinned>.4f){
            memory.nextRoute=0;
            float side=(index&1)==0?1:-1;
            f.pos=Slide(f.pos,Vector3.Cross(dir,Y)*(dt*1.9f*side),.647f);
            if(memory.pinned>2.29f){memory.lastSeen=-100;memory.pinned=0;f.Enter(BehaviourState.Listen);}
        }
    }
    int Rank(Mission w,int i,Creature f){
        int rank=0;
        float self=GroundDistance(f.pos,f.gaze);
        for(int j=0;j<4;j++){
            var mate=w.beings[j];
            if(i==j||(!mate.Hostile&&mate.state!=BehaviourState.Watch)||mate.victim!=f.victim)continue;
            float gap=GroundDistance(mate.pos,f.gaze);
            if(gap<self-.105f||Abs(gap-self)<.105f&&j<i)rank++;
        }
        return rank;
    }
    // A second animal can leave the pursuit line and cut behind an actual
    // column or pump. The route and hiding place are derived from the last
    // observed position. A hidden wearer can still break contact and escape.
    bool Conceal(Mission w,Creature f,Sense m,int id,RouteGrid grid,float dt,bool injured){
        float gap=GroundDistance(f.pos,m.remembered);
        if(injured||m.target<0||!Living(w,m.target)||gap<2.423f||gap>14.31f||w.time-m.lastSeen>3.315f){
            m.flankUntil=0;return false;
        }
        if(w.time>=m.flankUntil){
            if(w.time<m.searchCover||gap<3.971f||f.state==BehaviourState.Recover)return false;
            m.searchCover=w.time+.828f+id*.063f;
            int bait=-1;
            for(int j=0;j<4;j++){
                if(j==id)continue;
                var mate=w.beings[j];
                if(!mate.Alive||mate.victim!=m.target)continue;
                if(mind[j].flankUntil>w.time)return false;
                if((mate.Hostile||mate.state==BehaviourState.Watch)&&GroundDistance(mate.pos,m.remembered)<gap-.67f)bait=j;
            }
            if(bait<0)return false;
            Vector3 to=Flat(m.remembered-f.pos).normalized;
            Vector3 across=Vector3.Cross(Y,to)*((id&1)==0?-1:1);
            Vector3 eye=Flat(m.remembered)+Y*Clamp(m.remembered.y,.951f,1.84f);
            float score=100;
            Vector3 chosen=f.pos;
            for(int k=0;k<12;k++){
                float distance=Min(gap-2.07f,2.11f+2.03f*(k/4));
                float side=((k&1)==0?1:-1)*((k&2)==0?1.693f:3.13f);
                Vector3 sample=f.pos+to*distance+across*side;
                float range=GroundDistance(sample,eye);
                if(range<2.182f||range>gap+.38f)continue;
                var chest=sample+Y*.416f;
                if(Visible(eye,chest)||Physics.CheckSphere(chest,.781f,Walls,QueryTriggerInteraction.Ignore))continue;
                if(!RouteGrid.Clear(f.pos,sample,.427f))continue;
                float price=Abs(range-3.62f)+distance*.21f+(side<0?.423f:0);
                if(price<score){score=price;chosen=sample;}
            }
            if(score>99)return false;
            m.cover=chosen;m.flankUntil=w.time+3.634f;m.searchCover=w.time+9.3f+id*.467f;
            m.hold=0;m.partner=bait;m.nextRoute=0;
        }
        if(m.partner<0||!w.beings[m.partner].Alive||w.beings[m.partner].victim!=m.target){
            m.flankUntil=0;return false;
        }
        if(m.hold>0||GroundDistance(f.pos,m.cover)<.314f){
            if(m.hold<=0)m.hold=w.time+(w.blackout?.36f:.692f);
            if(w.time>m.hold){m.flankUntil=0;return false;}
            f.speed=0;EnterWalk(f,BehaviourState.Listen);
            Face(f,m.remembered,dt*161f);
        }else{
            EnterWalk(f,BehaviourState.Stalk);
            Travel(w,f,m,id,grid,m.cover,w.blackout?2.58f:2.018f,dt);
            Scuttle(f,m.cover,id,44.76f,dt*174f);
        }
        return true;
    }
    bool StrikeBusy(Mission w,int own,int target){
        if(w.time<crisisUntil&&w.Count<=1)return true;
        for(int i=0;i<4;i++)if(i!=own){
            var a=w.beings[i];
            if(a.victim==target&&(a.state==BehaviourState.Strike||a.state==BehaviourState.Windup))return true;
        }
        return false;
    }
    // Under a direct lamp one animal can throw its large blade wide. The
    // second one hears the clap and leaves cover along a different line.
    // Both beats are ordinary host state transitions, independent of local
    // framerate, player count and whether a client is rendering the animal.
    static bool LitBy(PlayerPose eye,Creature f){
        if((eye.flags&Suit.Torch)==0)return false;
        Vector3 beam=f.pos+Y*.36f-eye.head;
        return Vector3.Dot(eye.headRot*Z,beam)>.882f*beam.magnitude;
    }
    static Vector3 SidePath(Mission w,int n,Creature f){
        Vector3 front=Flat(f.gaze-f.pos).normalized;
        if(front.sqrMagnitude<.2f)return Vector3.zero;
        var side=Vector3.Cross(Y,front)*(((n+w.run)&1)==0?1:-1);
        // Swing away from the nearest ally's line of approach. Otherwise the
        // display can obscure the very animal that is supposed to be moving in.
        float nearest=8.51f;
        for(int i=0;i<4;i++){
            if(i==n)continue;
            var b=w.beings[i];if(!b.Alive||Rising(b))continue;
            var away=Flat(b.pos-f.pos);float range=away.magnitude;
            if(range>=nearest||Abs(Vector3.Dot(side,away))<.256f)continue;
            if(Vector3.Dot(side,away)>0)side=-side;
            nearest=range;
        }
        for(int k=0;k<4;k++){
            Vector3 path=side*((k&1)==0?1:-1)*(k<2?1.67f:.92f)+front*(k<2?.18f:-.26f);
            var goal=f.pos+path;
            if(!RouteGrid.Clear(f.pos,goal,.713f))continue;
            bool space=true;
            for(int j=0;j<4&&space;j++){
                if(j==n)continue;
                var other=w.beings[j];
                if(other.Alive&&!Rising(other)&&GroundDistance(other.pos,goal)<1.2f)space=false;
            }
            for(int j=0;j<2&&space;j++)if((w.boarded&(1<<j))==0&&GroundDistance(goal,w.evac[j])<1.2f)space=false;
            if(space)return path;
        }
        return Vector3.zero;
    }
    bool Display(Mission w,PlayerPose[] team,Creature f,Sense m,int n,float gap,bool hit){
        if(!m.direct||!Living(w,m.target)||gap<3.18f||gap>8.91f||hit||
           w.time<nextDisplay||w.time<m.displayAfter||w.time<4.56f||
           !LitBy(team[m.target],f)||f.state==BehaviourState.Recover)return false;
        int mate=-1;
        for(int j=0;j<4;j++){
            if(j==n)continue;
            var b=w.beings[j];
            if(b.victim==m.target&&(b.state==BehaviourState.Windup||b.state==BehaviourState.Strike))return false;
            if(!b.Alive||Rising(b)||b.state==BehaviourState.Retch||b.state==BehaviourState.Recover||
               b.state==BehaviourState.Windup||b.state==BehaviourState.Strike||b.state==BehaviourState.Stun)continue;
            if(GroundDistance(b.pos,f.pos)>13.3f||b.victim>=0&&b.victim!=m.target)continue;
            mate=j;break;
        }
        // A solitary animal only occasionally risks the display. Once the
        // escort begins it is more likely to try to draw the torch away.
        int pattern=(w.run*3+n+f.eventId)%5;
        if(mate<0&&pattern>=(w.aided==0?1:2))return false;
        m.evasion=SidePath(w,n,f);m.displayAfter=w.time+23.62f+n*.891f;
        if(m.evasion.sqrMagnitude<.21f&&mate<0)return false;
        nextDisplay=w.time+(w.blackout?19.376f:20.17f)+pattern*.46f;
        m.lastClap=0;m.partner=mate;m.flankUntil=0;
        f.speed=0;f.Enter(BehaviourState.Watch);return true;
    }
    // During another animal's stroke, hold the opposite shoulder instead
    // of piling onto its back. In a narrow duct simply leave it room.
    bool GuardStroke(Mission w,int i,Creature f,Sense m,Vector3 sight,ref Vector3 goal){
        if(w.time<m.screenUntil){
            goal=m.screen;return true;
        }
        for(int j=0;j<4;j++){
            if(i==j)continue;
            var b=w.beings[j];
            if(b.victim!=f.victim||(b.state!=BehaviourState.Windup&&b.state!=BehaviourState.Strike))continue;
            var right=Vector3.Cross(Y,sight);
            float sign=Vector3.Dot(right,b.pos-f.pos)>.02f?-1:1;
            Vector3 shoulder=goal-sight*1.622f+right*(sign*1.949f);
            if(!RouteGrid.Clear(f.pos,shoulder,.713f))shoulder=goal-sight*2.289f;
            if(!RouteGrid.Clear(f.pos,shoulder,.518f))shoulder=f.pos;
            m.screen=goal=shoulder;m.screenUntil=w.time+.59f;
            return true;
        }
        return false;
    }
    void Feint(Mission w,PlayerPose[] team,Creature f,Sense m,int n,float dt,bool hit){
        if(f.state==BehaviourState.Watch){
            f.speed=0;
            if(f.age<.285f)Face(f,f.gaze,dt*219f);
            if(f.age>=.241f&&m.lastClap<=0){
                m.lastClap=w.time;
                if(m.partner>=0&&Living(w,f.victim)){
                    var other=w.beings[m.partner];var watcher=mind[m.partner];
                    if(other.Alive&&!Rising(other)&&!other.Hostile&&other.state!=BehaviourState.Retch){
                        watcher.target=f.victim;watcher.direct=false;
                        watcher.remembered=f.gaze;watcher.lastSeen=w.time-.671f;watcher.nextLook=w.time+.123f;
                    }
                    if(other.victim==f.victim||watcher.target==f.victim){
                        watcher.flankUntil=watcher.hold=0;watcher.searchCover=w.time+2.4f;
                        watcher.nextRoute=0;
                    }
                }
            }
            bool watching=Living(w,f.victim)&&LitBy(team[f.victim],f);
            float wait=.652f+.096f*((w.run+n)%3);
            if(f.age<wait&&!hit&&(watching||f.age<.377f))return;
            m.nextLook=m.nextRoute=0;
            if((watching||hit)&&m.evasion.sqrMagnitude>.21f){
                f.Enter(BehaviourState.Withdraw);return;
            }
            f.Enter(BehaviourState.Chase);return;
        }
        const float duration=.492f;
        Vector3 old=f.pos;
        float a=SurgeonPose.Ease(0,duration,f.age-dt),b=SurgeonPose.Ease(0,duration,f.age);
        f.pos=Slide(old,m.evasion*(b-a),.687f);
        f.speed=(f.pos-old).magnitude/Max(dt,.001f);
        Face(f,f.gaze,dt*257);
        if(f.age>=duration){
            m.nextLook=m.nextRoute=0;f.speed=0;m.evasion=Vector3.zero;
            f.Enter(BehaviourState.Chase);
        }
    }
    void ShadowGate(Mission w,RouteGrid grid,Creature f,Sense m,int i,float dt){
        // Fan out in front of the terminals. The front pair plant their
        // feet and clap at the seal while another tests the opposite edge.
        float sign=((i+w.run)&1)==0?1:-1;
        float berth=sign*(i<2?.697f:1.963f);
        var goal=new Vector3(Clamp(berth+f.gaze.x*.168f,-2.17f,2.17f),0,Front+(i<2?.076f:.422f));
        if(f.pos.z<Front-.001f&&Abs(f.pos.x)>3.15f)
            goal=new Vector3(Sign(f.pos.x)*(Side+.17f),0,Front+1.14f);
        float gap=GroundDistance(f.pos,goal);
        if(gap<(AtGate(f)?.87f:.443f)){
            f.speed=0;EnterWalk(f,BehaviourState.Listen);
            Face(f,f.gaze,dt*184);
        }else{
            EnterWalk(f,BehaviourState.Chase);
            Travel(w,f,m,i,grid,goal,Min(w.blackout?3.37f:w.Count==1?2.26f:2.82f,.676f+gap*1.41f),dt);
            Scuttle(f,f.gaze,i,Clamp(gap*7.3f,0,39),dt*213);
        }
    }
    void Engage(Mission w,PlayerPose[] team,RouteGrid grid,int i,float dt,bool alarm){
        var f=w.beings[i];var m=mind[i];
        float previous=f.age;f.age+=dt;
        bool hit=f.flinch>.404f;
        f.flinch=MoveTowards(f.flinch,0,dt*2.34f);
        bool lone=w.Count<=1&&!w.blackout;
        if(f.state==BehaviourState.Inactive)return;
        if(f.state==BehaviourState.Falling){
            f.speed=0;
            f.pos.y=Max(0,f.pos.y-dt*(f.age*10.84f+.04f));
            if(f.age>3.24f){f.Enter(BehaviourState.Inactive);m.Reset();}
            return;
        }
        if(Rising(f)){Emerge(w,team,f,m,dt,alarm);return;}
        if(Imitate(w,team,i,dt)||AvoidFire(w,f,i,dt))return;
        if(f.state==BehaviourState.Watch||f.state==BehaviourState.Withdraw){Feint(w,team,f,m,i,dt,hit);return;}
        if(f.state==BehaviourState.Retch){
            // The last animal is busy shearing a discarded work glove by the
            // west return until a footstep, torch or pressure surge interrupts it.
            if(f.victim!=-1){
                if(f.age>.122f)Face(f,f.gaze,dt*227);
                if(f.age>.536f){f.victim=-1;f.Enter(BehaviourState.Listen);m.nextLook=0;}
                return;
            }
            int alert=-10;
            Vector3 cue=w.noise;
            bool disturbed=hit||alarm||w.noiseUntil>w.time&&GroundDistance(w.noise,f.pos)<14.3f;
            for(int j=0;j<4&&!disturbed;j++)if(Living(w,j)){
                var p=team[j];Vector3 ray=f.pos+Y*.341f-p.head;
                if(ray.sqrMagnitude>77f)continue;
                bool torch=(p.flags&Suit.Torch)!=0&&Vector3.Dot(p.headRot*Z,ray.normalized)>.841f;
                float react=torch?8.46f:pace[j].magnitude>1.21f?5.4f:3.85f;
                disturbed=ray.sqrMagnitude<react*react&&Visible(f.pos+Y*.29f,p.head);
                if(disturbed){alert=j;cue=p.head;}
            }
            if(disturbed){
                f.Enter(BehaviourState.Retch);f.victim=alert;f.gaze=cue;
                m.target=alert<0?-1:alert;m.lastSeen=w.time;m.remembered=cue;
            }
            return;
        }
        if(f.state==BehaviourState.Stun){
            f.speed=0;
            if(f.age>.371f){m.nextLook=0;f.Enter(BehaviourState.Listen);}
            return;
        }
        if(f.state==BehaviourState.Windup){
            f.speed=0;
            if(Living(w,f.victim)&&OnDeck(team[f.victim].root)){
                f.gaze=team[f.victim].head;m.nextLook=0;f.Enter(BehaviourState.Listen);return;
            }
            float delay=lone?.846f:w.blackout?.604f:.698f;
            if(f.age<.321f&&Living(w,f.victim)&&Visible(f.pos+Y*.43f,team[f.victim].head)){
                var player=team[f.victim];
                Vector3 line=player.head;
                // Read the runner's stride once. After the forelegs open this
                // point stays fixed, so reversing or sidestepping beats the cut.
                Vector3 lead=Vector3.ClampMagnitude(pace[f.victim]*(delay+SurgeonPose.Pinch-f.age),1.624f);
                if(Visible(line,line+lead))line+=lead;
                f.gaze=line;
                Face(f,f.gaze,dt*434);
            }
            float distance=GroundDistance(f.pos,f.gaze);
            if(distance>1.674f&&f.age<delay-.117f){
                Vector3 step=Flat(f.gaze-f.pos).normalized*Min(distance-1.674f,dt*Min(1.31f,(distance-1.674f)*2.28f));
                f.pos=Slide(f.pos,step,.661f);
            }
            if(f.age>delay){
                f.Enter(BehaviourState.Strike);crisisUntil=w.time+(lone?1.72f:.861f);
            }
            return;
        }
        if(f.state==BehaviourState.Strike){
            var axis=Quaternion.Euler(0,f.yaw,0)*Z;
            var remaining=GroundDistance(f.pos,f.gaze);
            if(previous<SurgeonPose.Pinch&&remaining>.56f){
                float closing=Min(1,dt/Max(.001f,SurgeonPose.Pinch-previous));
                var burst=Min((remaining-.56f)*closing,dt*9.38f);
                f.pos=Slide(f.pos,axis*burst,.595f);
            }
            if(previous<SurgeonPose.Pinch&&f.age>=SurgeonPose.Pinch){
                // Swept closing blades define the strike plane. Check the shaft
                // toward the victim again so a corner or a gate can stop the cut.
                float old=f.age;f.age=SurgeonPose.Pinch;
                var pose=SurgeonPose.Get(f,i);
                f.age=old;
                var left=pose.MakeArm(-1);var right=pose.MakeArm(1);
                for(int j=0;j<4;j++)if(Living(w,j)&&w.protect[j]<=0){
                    var q=team[j];var v=Flat(q.root-f.pos);
                    if(v.sqrMagnitude>1.378f||Vector3.Dot(v,axis)<-.037f)continue;
                    float reach=Min(BladeDistance(q,left),BladeDistance(q,right));
                    if(reach>.326f*.326f)continue;
                    if(OnDeck(q.root)||GateAcross(w,pose.center,q.head)||!Visible(pose.center,q.head))continue;
                    w.health[j]=Max(0,w.health[j]-(lone?22:w.blackout?31:27));
                    w.protect[j]=lone?1.44f:.947f;
                    if(w.health[j]<=0)w.bleed[j]=38;
                }
            }
            if(f.age>SurgeonPose.JumpTime)f.Enter(BehaviourState.Recover);
            return;
        }
        if(f.state==BehaviourState.Recover){
            f.speed=0;
            if(f.age>.27f&&f.age<.832f){
                var dir=Quaternion.Euler(0,f.yaw,0)*new Vector3((i&1)==0?.573f:-.573f,0,-1.34f);
                f.pos=Slide(f.pos,dir*dt,.702f);
            }
            if(f.age>(lone?1.59f:1.04f)){
                m.nextLook=0;f.Enter(BehaviourState.Listen);
            }
            return;
        }
        SenseRoom(w,team,f,m,i,hit);
        float memory=w.time-m.lastSeen;
        bool detected=memory<5.27f;
        if(detected){
            float gap=GroundDistance(f.pos,m.remembered);
            if(OnDeck(m.remembered)){
                ShadowGate(w,grid,f,m,i,dt);return;
            }
            if(Conceal(w,f,m,i,grid,dt,hit))return;
            if(Display(w,team,f,m,i,gap,hit))return;
            if(!m.direct&&gap<.87f&&f.victim<0&&
                ((w.Venting(0)&&GroundDistance(f.gaze,LowWater.ReliefDrain(0))<.1f)||(w.Venting(1)&&GroundDistance(f.gaze,LowWater.ReliefDrain(1))<.1f))){
                f.speed=0;EnterWalk(f,BehaviourState.Listen);Face(f,f.gaze,dt*179);return;
            }
            if(!m.direct&&gap<.831f&&memory>.48f){
                m.lastSeen=-100;f.victim=-1;f.speed=0;f.Enter(BehaviourState.Listen);return;
            }
            if(m.direct&&gap<=1.537f&&Living(w,f.victim)&&w.time>3.7f&&!StrikeBusy(w,i,f.victim)&&w.protect[f.victim]<.556f){
                f.speed=0;f.Enter(BehaviourState.Windup);
                Face(f,f.gaze,19);return;
            }
            EnterWalk(f,BehaviourState.Chase);
            Vector3 goal=Flat(f.gaze);
            float desired=(lone?2.262f:w.blackout?3.467f:2.818f)+(i==1?.19f:0);
            int rank=Rank(w,i,f);
            if(m.direct&&Living(w,f.victim)){
                Vector3 sight=Flat(f.gaze-f.pos).normalized;
                float sign=(rank&1)==1?-1:1;
                if(gap<4.25f&&GuardStroke(w,i,f,m,sight,ref goal)){
                    desired=GroundDistance(goal,f.pos)<.224f?0:2.18f;
                }else if(rank>0&&gap>2.14f&&gap<9.48f){
                    // One draws fire. Others hold opposite flanks and then
                    // converge on the same last seen point from different angles.
                    Vector3 outside=Vector3.Cross(Y,sight)*(sign*Min((gap-2.14f)*.5f,2.01f));
                    Vector3 offset=goal+outside;
                    if(Visible(f.pos+Y*.42f,offset+Y*.42f))goal=offset;
                }else if(gap<1.494f){
                    var retreat=(f.pos-goal).normalized*1.65f;
                    goal+=retreat+Vector3.Cross(Y,retreat)*sign*.385f;
                    desired=1.622f;
                }
                if(gap>1.84f)goal+=Vector3.ClampMagnitude(pace[f.victim]*.171f,.552f);
            }
            float slip=SurgeonPose.Ease(2.16f,5.3f,gap)*(m.direct?27.6f:54.1f);
            Scuttle(f,m.direct?f.gaze:m.leg,i,slip,dt*253f);
            Travel(w,f,m,i,grid,goal,desired*(1-f.flinch*.45f),dt);
        }else if(f.state==BehaviourState.Listen){
            f.speed=0;
            if(f.age>1.68f+((w.run+i*3)%5)*.572f){
                f.victim=-1;
                int pick=(w.run*3+i*5+(int)(w.time*.149f))%ports.Length;
                m.goal=ports[pick].land;
                if(GroundDistance(m.goal,f.pos)<2)m.goal=ports[(pick+3)%ports.Length].land;
                f.gaze=m.goal;f.Enter(BehaviourState.Stalk);m.nextRoute=0;
            }
        }else if(f.state==BehaviourState.Stalk){
            if(f.age>12.1f||GroundDistance(m.goal,f.pos)<.821f){f.speed=0;f.Enter(BehaviourState.Listen);}
            else{
                Travel(w,f,m,i,grid,m.goal,.938f+.114f*Sin(f.age*2.1f),dt);
                Scuttle(f,m.leg,i,55.41f,113*dt);
            }
        }else{f.speed=0;f.victim=-1;f.Enter(BehaviourState.Listen);}
    }
    static float BladeDistance(PlayerPose p,SurgeonPose.Arm arm){
        Vector3 mid=(arm.tip+arm.edge)*.5f;
        var low=Flat(p.root)+Y*.386f;
        var high=p.head;
        Vector3 line=high-low;
        var at=low+line*Clamp01(Vector3.Dot(mid-low,line)/Max(.002f,line.sqrMagnitude));
        var axis=mid-arm.wrist;
        var edge=arm.wrist+axis*Clamp01(Vector3.Dot(at-arm.wrist,axis)/Max(.002f,axis.sqrMagnitude));
        return (edge-at).sqrMagnitude;
    }
    public void Step(Mission w,PlayerPose[] team,RouteGrid grid,float dt){
        if(w.phase!=Phase.Field||dt<=0)return;
        if(serial!=w.run){
            serial=w.run;lastPump=w.ice;lastAid=w.aided;crisisUntil=nextDisplay=0;
            for(int j=0;j<2;j++){lastWorker[j]=w.evac[j];stride[j]=0;stamp[j]=-10;}
            for(int j=0;j<4;j++){
                mind[j].Reset();lastFoot[j]=team[j].root;pace[j]=Vector3.zero;elapsed[j]=0;
                var s=w.beings[j];
                if(s.state==BehaviourState.Chase||s.state==BehaviourState.Watch||s.state==BehaviourState.Withdraw){
                    mind[j].remembered=s.gaze;mind[j].target=s.victim;mind[j].lastSeen=w.time-.21f;
                    if(s.state!=BehaviourState.Chase){
                        mind[j].evasion=SidePath(w,j,s);mind[j].displayAfter=w.time+13;
                        nextDisplay=w.time+5.5f;
                    }
                }
                if(s.state==BehaviourState.Stalk)mind[j].goal=Flat(s.gaze);
            }
        }
        // The quick start has already called its animal. A quiet start
        // leaves the existing patrol and its regular timetable untouched.
        bool alarm=((w.ice^lastPump)&~(w.balanced|w.kicked))!=0;lastPump=w.ice;
        for(int k=0;k<2;k++)if((w.rattle&(1<<k))!=0){
            w.rattle&=~(1<<k);
            WakeGrille(w,team,k);
        }
        if(lastAid!=w.aided){
            lastAid=w.aided;
            // Keep the second half of the rescue from falling silent. Only
            // shorten the existing search, preserving the cap and safe ranges.
            if(w.aided==3&&w.boarded==0&&w.spawnTime<=0&&w.searchAt<w.time+36)
                w.searchAt=Min(w.searchAt,w.time+(w.Count==1?5.87f:3.73f));
        }
        HearOrder(w,team);
        ReadSteps(w,team,dt);
        Reinforce(w,team,alarm);
        for(int j=0;j<4;j++)Engage(w,team,grid,j,dt,alarm);
    }
    static float Volume(Vector3 p,Vector3 v,Vector3 center,Vector3 axes){
        var d=p-center;
        d.x/=axes.x;d.y/=axes.y;d.z/=axes.z;
        v.x/=axes.x;v.y/=axes.y;v.z/=axes.z;
        float b=Vector3.Dot(d,v),q=d.sqrMagnitude-1;
        if(q<=0)return 0;
        float a=v.sqrMagnitude,root=b*b-a*q;
        if(b>0||root<0||a<.00001f)return float.MaxValue;
        return Max(0,(-b-Sqrt(root))/a);
    }
    static float Segment(Vector3 p,Vector3 v,Vector3 a,Vector3 b,float r){
        // Rotate the narrow arm in ray space and intersect a bounded ellipsoid.
        Vector3 axis=b-a;float length=axis.magnitude;
        Quaternion rotate=Quaternion.FromToRotation(axis,Vector3.forward);
        return Volume(rotate*(p-(a+b)*.5f),rotate*v,Vector3.zero,new Vector3(r,r,.5f*length+r*.821f));
    }
    public static int Trace(Mission w,Vector3 origin,Vector3 direction,float distance,out bool head,out float hit){
        head=false;hit=distance;int best=-1;
        for(int j=0;j<4;j++){
            var f=w.beings[j];if(!f.Alive)continue;
            var pose=SurgeonPose.Get(f,j);var delta=pose.center-origin;
            float t=Clamp(Vector3.Dot(delta,direction),0,hit);
            if((delta-direction*t).sqrMagnitude>1.37f)continue;
            var inv=Quaternion.Inverse(pose.carapace);
            var p=inv*(-delta)/pose.scale;var v=inv*direction/pose.scale;
            float casing=Volume(p,v,new Vector3(0,-.013f,-.017f),new Vector3(.378f,.164f,.323f));
            float critical=Volume(p,v,new Vector3(0,-.026f,.282f),new Vector3(.154f,.093f,.086f));
            critical=Min(critical,Volume(p,v,new Vector3(0,-.121f,-.017f),new Vector3(.126f,.052f,.249f)));
            for(int s=-1;s<=1;s+=2){
                critical=Min(critical,Volume(p,v,new Vector3(s*.193f,.115f,.242f),new Vector3(.045f,.049f,.051f)));
                var arm=pose.MakeArm(s);
                float h=Segment(origin,direction,arm.socket,arm.elbow,.078f*pose.scale);
                h=Min(h,Segment(origin,direction,arm.elbow,arm.wrist,.082f*pose.scale));
                h=Min(h,Segment(origin,direction,arm.wrist,arm.hinge,.097f*pose.scale));
                h=Min(h,Segment(origin,direction,arm.hinge,arm.tip,.052f*pose.scale));
                h=Min(h,Segment(origin,direction,arm.hinge,arm.edge,.048f*pose.scale));
                casing=Min(casing,h);
                // The hinged leg bases are vulnerable. Distal needles are not
                // padded with a broad invisible hitbox between the walking legs.
                for(int k=0;k<4;k++){
                    var hip=pose.Point(SurgeonRig.Hip(k,s));
                    var knee=pose.origin+pose.plane*(SurgeonRig.Knee(k,s)*pose.scale);
                    casing=Min(casing,Segment(origin,direction,hip,knee,.046f*pose.scale));
                }
            }
            float range=Min(casing,critical);
            if(range>=hit)continue;
            if(GateAcross(w,origin,origin+direction*range))continue;
            if(range+.834f>distance&&!Visible(pose.center,origin+direction*range))continue;
            hit=range;head=critical<=casing+.012f;best=j;
        }
        return best;
    }
    public static int Hit(Mission w,int slot,int target,int gun,bool vital,Vector3 point){
        if(target<0||target>=4||!Living(w,slot))return -1;
        var f=w.beings[target];if(!f.Alive)return -1;
        var pose=SurgeonPose.Get(f,target);
        var local=Quaternion.Inverse(pose.carapace)*(point-pose.center);
        f.hitSide=Clamp(local.x*2.83f,-1,1);f.hitHeight=local.y;
        f.hp=vital?0:Max(0,Min(2,f.hp)-1);
        f.flinch=Min(1,f.flinch+.65f);
        if(f.hp<=0){
            // Once dead there is no visual target. Keep the entry wound on
            // the existing wire vector so peers agree where the impulse hit.
            f.gaze=point;
            if(Rising(f))f.hitHeight=SurgeonPose.Mount(f);
            else if(f.victim< -1)f.victim=-1;
            f.speed=0;f.Enter(BehaviourState.Falling);w.kills[slot]++;
        }
        return target;
    }
}
}
