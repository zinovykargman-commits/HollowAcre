using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
public partial class Simulation {
    readonly SurgeonPack surgeons=new SurgeonPack();
    readonly Vector3[] leadPoint=new Vector3[2];
    readonly float[] routeDue=new float[2],walkSpeed=new float[2],settle=new float[4],rising=new float[2];

    // The pressure at the two isolators can be built concurrently. No patient
    // can be treated until the water at both north doors has receded.
    void PumpTasks(float dt){
        var w=state;
        for(int k=0;k<2;k++){
            if(w.Cold(k)){
                // The original priming hold is consumed. Re-press at working
                // pressure to dump the line, leaving 24 s to build it back up.
                if(w.CanVent(k)&&claims[k]>0){
                    w.ventHold[k]=Min(1,w.ventHold[k]+dt/.851f);
                    if(w.ventHold[k]>=1){
                        w.ventHold[k]=0;w.ventAt[k]=w.time;w.vents++;
                        w.lineReady[k]=w.time+Mission.PressureCycle;
                        w.noise=LowWater.ReliefDrain(k);w.noiseUntil=w.time+Mission.VentLife;
                        for(int s=0;s<4;s++)if(action[s]==k)action[s]=-1;
                    }
                }else w.ventHold[k]=MoveTowards(w.ventHold[k],0,dt*2.5f);
                continue;
            }
            if(claims[k]>0){
                w.chill[k]=Min(1,w.chill[k]+dt*(1+.34f*(claims[k]-1))/(w.blackout?4.94f:3.3f));
                w.noise=LowWater.Pumps[k];w.noiseUntil=w.time+3.5f;
                if(w.chill[k]>=1){
                    w.ice|=1<<k;w.alert=Max(8,w.alert);w.noiseUntil=w.time+6;
                    w.lineReady[k]=w.time+3.06f;
                    for(int s=0;s<4;s++)if(action[s]==k)action[s]=-1;
                }
            }else w.chill[k]=MoveTowards(w.chill[k],0,dt*.163f);
        }
        if(w.pumps!=3)return;
        for(int j=0;j<2;j++){
            int bit=1<<j;
            if((w.boarded&bit)!=0)continue;
            if((w.aided&bit)==0){
                int count=claims[j+2];
                w.firstAid[j]=Clamp01(w.firstAid[j]+dt*(count>0?(.375f+.12f*(count-1)):-.16f));
                if(w.firstAid[j]<1)continue;
                w.aided|=bit;w.escort[j]=worker[j+2];rising[j]=1.16f;w.guideReady[j]=w.time+1.79f;
            }
            if((rising[j]-=dt)>0)continue;
            // One operator owns each hold. A teammate takes the lead by
            // addressing the worker directly. The current guide can ask
            // them to stay quiet briefly while a passage is cleared.
            if(w.CanGuide(j)&&claims[j+2]>0){
                int caller=worker[j+2];
                if(w.givingOrder[j]!=caller){w.givingOrder[j]=caller;w.guideHold[j]=0;}
                w.guideHold[j]=Min(1,w.guideHold[j]+dt/.561f);
                if(w.guideHold[j]>=1){
                    bool wait=!w.Waiting(j)&&w.escort[j]==caller;
                    w.quietUntil[j]=wait?w.time+9.0f:0;
                    w.escort[j]=caller;w.guideReady[j]=w.time+1.37f;
                    routeDue[j]=0;w.guideHold[j]=0;w.givingOrder[j]=-1;
                    for(int c=0;c<4;c++)if(action[c]==j+2)action[c]=-1;
                }
            }else {w.guideHold[j]=0;w.givingOrder[j]=-1;}
            Escort(j,dt);
        }
    }

    bool Standing(int id)=>state.Here(id)&&state.health[id]>0;
    void Escort(int j,float dt){
        var w=state;
        var from=w.evac[j];
        int id=w.escort[j];
        if(!Standing(id)){
            float near=float.MaxValue;id=-1;
            for(int i=0;i<4;i++)if(Standing(i)){
                float d=GroundDistance(from,team[i].root);
                if(d<near){id=i;near=d;}
            }
            w.escort[j]=id;w.quietUntil[j]=0;routeDue[j]=0;
        }
        if(id<0)return;
        if(w.Waiting(j)&&GroundDistance(from,LowWater.Exit)>4.52f){
            walkSpeed[j]=0;routeDue[j]=0;return;
        }
        // In the last bay continue through the threshold independently. This
        // avoids a follower stopping just outside because the leader is inside.
        bool home=GroundDistance(team[id].root,LowWater.Exit)<4.86f||GroundDistance(from,LowWater.Exit)<3.08f;
        // Leave the mouth and the operating station clear for four people.
        var goal=home?Plan.Arrival+new Vector3(j==0?-1.504f:1.504f,0,-1.391f):Flat(team[id].root);
        float distance=GroundDistance(from,goal);
        if(home&&distance<.45f){
            w.boarded|=1<<j;w.escort[j]=-1;walkSpeed[j]=0;
            return;
        }
        float stop=home?.26f:1.22f+.24f*j;
        bool walk=distance>stop || !RouteGrid.Clear(from,goal,.262f);
        if((routeDue[j]-=dt)<=0||GroundDistance(from,leadPoint[j])<.09f){
            leadPoint[j]=walk?grid.Next(from,goal,.31f):from;
            routeDue[j]=.175f+.037f*j;
        }
        var direction=Flat(leadPoint[j]-from);
        float wanted=walk?Lerp(1.29f,2.63f,InverseLerp(stop,stop+5,distance)):0;
        walkSpeed[j]=MoveTowards(walkSpeed[j],wanted,dt*(walk?3.9f:6.2f));
        var movement=Vector3.ClampMagnitude(direction,walkSpeed[j]*dt);
        if((w.aided&(1<<(1-j)))!=0&&(w.boarded&(1<<(1-j)))==0){
            var gap=Flat(from-w.evac[1-j]);
            if(gap.sqrMagnitude<.67f*.67f){
                var normal=gap.sqrMagnitude<.001f?(j==0?Vector3.left:Vector3.right):gap.normalized;
                movement+=normal*Min(.77f,(.67f-gap.magnitude)*3.1f)*dt;
            }
        }
        // Sidestep a teammate occupying the line to the lift. Only apply a
        // lateral term so a stationary player cannot block mission progress.
        if(walk&&movement.sqrMagnitude>.0000001f){
            var normal=Vector3.Cross(Vector3.up,movement.normalized);
            for(int i=0;i<4;i++){
                if(!Standing(i)||(!home&&i==id))continue;
                var gap=Flat(from-team[i].root);
                float sq=gap.sqrMagnitude;
                if(sq>=.52f)continue;
                float side=Vector3.Dot(normal,gap);
                float sign=Abs(side)<.003f?(j==0?-1:1):Sign(side);
                movement+=normal*(sign*dt*Min(1.21f,(.72f-Sqrt(sq))*2.99f));
            }
        }
        w.evac[j]=Pilot.Move(from,movement,1.79f,out var blocked,.274f);
        if(blocked)routeDue[j]=0;
    }

    // A shoulder grip can pull an incapacitated teammate. While both remain
    // still the same hold becomes aid, preserving the original rescue gesture.
    void StopTow(int j){
        state.proneMask&=~(1<<j);state.towing[j]=-1;settle[j]=0;
    }
    bool CanTow(int id,int j,Vector3 from){
        if(id==j||!Standing(id)||expiry[id]<state.time||action[id]!=16+j)return false;
        return Tasks.Reach(from+Vector3.up*.76f,team[id],9+j,.21f);
    }
    void Carry(float dt){
        var w=state;
        for(int j=0;j<4;j++){
            if(!w.Here(j)||w.health[j]>0){if(w.Anchored(j))StopTow(j);continue;}
            int id=w.towing[j];
            Vector3 from=w.DownAt(j,team);
            if(!CanTow(id,j,from)){
                id=-1;
                for(int i=0;i<4;i++)if(CanTow(i,j,from)){id=i;break;}
            }
            if(id<0){
                // A release stops the drag. Keep the casualty where the team
                // left them across tracking loss, delayed poses or host changes.
                w.towing[j]=-1;settle[j]=0;continue;
            }
            var leader=team[id];
            var delta=Flat(leader.root-from);
            float slack=Max(0,delta.magnitude-.78f);
            var movement=delta.normalized*Min(slack,dt*2.51f);
            var dest=Pilot.Move(Flat(from),movement,1.06f,out _,.238f);
            dest.y=Yard.WalkHeight(dest.x,dest.z);
            w.towing[j]=id;w.proneMask|=1<<j;w.prone[j]=dest;
            if(GroundDistance(dest,from)<dt*.105f){
                settle[j]+=dt;
                if(settle[j]>.16f){claims[9+j]++;worker[9+j]=id;}
            }else settle[j]=0;
        }
    }
    public void Knock(int id,Vector3 contact,bool heavy){
        var w=state;
        if(w.phase!=Phase.Field||!Standing(id)||!((team[id].root-contact).sqrMagnitude<=64f))return;
        if(!w.deep){Noise(id,contact,heavy?13f:8.6f);return;}
        if(w.time<nextImpact[id]||w.noiseUntil>w.time+2.68f)return;
        nextImpact[id]=w.time+.266f;
        w.noise=contact;w.noiseUntil=w.time+(heavy?2.6f:1.51f);
    }
}
}
