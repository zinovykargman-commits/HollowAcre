using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
public sealed partial class Mission {
    // Stamping the switch edges on the authority lets both operators see the
    // same choice after a handoff. The normal vent remains a separate control.
    public int balanced,kicked,rattle,sharedStart;
    public float[] surgeAt={-80,-80},relax=new float[2],followAt={-80,-80};
    public bool Cushioned(int k)=>(balanced&(1<<k))!=0;
    public bool Knocked(int k)=>(kicked&(1<<k))!=0;
    public bool Surging(int k)=>!Cold(k)&&!Cushioned(k)&&!Knocked(k)&&surgeAt[k]>=0;
}
public partial class Simulation {
    void PrimePump(int k,float dt){
        var w=state;
        if(claims[k]>1&&!w.Knocked(k)&&!w.Cushioned(k))w.sharedStart|=1<<k;
        float floor=w.Cushioned(k)?.742f:w.Knocked(k)?.51f:0;
        if(claims[k]<=0){
            if(w.Surging(k)){
                w.relax[k]+=dt;
                if(w.relax[k]>=.207f){
                    w.balanced|=1<<k;w.chill[k]=.742f;w.surgeAt[k]=w.time;
                }
            }else w.chill[k]=MoveTowards(w.chill[k],floor,dt*.163f);
            return;
        }
        w.relax[k]=0;
        w.chill[k]=Min(1,w.chill[k]+dt*(1+.34f*(claims[k]-1))/(w.blackout?4.94f:3.3f));
        if(w.surgeAt[k]<0&&w.chill[k]>.239f)w.surgeAt[k]=w.time;
        if(w.Surging(k)&&w.chill[k]>.701f){
            w.kicked|=1<<k;w.rattle|=1<<k;w.surgeAt[k]=w.time;
        }
        if(w.Knocked(k)&&w.time-w.lastGunfire>.92f){
            w.noise=LowWater.Pumps[k];w.noiseUntil=w.time+3.5f;
        }
        if(w.chill[k]>=1){
            w.ice|=1<<k;
            if(!w.Cushioned(k)){w.alert=Max(8,w.alert);w.noiseUntil=Max(w.noiseUntil,w.time+6);}
            w.lineReady[k]=w.time+3.06f;
            for(int s=0;s<4;s++)if(action[s]==k)action[s]=-1;
        }
    }
}
public sealed partial class SurgeonPack {
    void WakeGrille(Mission w,PlayerPose[] team,int k){
        int port=k+2;
        var grille=ports[port];
        // Use the actual gallery outlet. Never add a body in front of another
        // one and never materialise a new crab on a player at the grille.
        for(int j=0;j<4;j++){
            var f=w.beings[j];
            if(f.state==BehaviourState.Inactive)continue;
            if(Rising(f)&&PortIndex(f)==port){
                if(f.state==BehaviourState.Lured)f.Enter(BehaviourState.Emerging);
                return;
            }
            if(GroundDistance(f.pos,grille.land)<(f.Alive?3.01f:1.49f))return;
        }
        int next=FirstFree(w);
        int cap=w.Count==1&&!w.blackout?3:4;
        if(next<0||Active(w)>=cap||Closest(w,team,grille.land)<4.95f)return;
        Place(w,next,port,false);mind[next].Reset();
        w.searchAt=Max(w.searchAt,w.time+(w.blackout?8.82f:14.49f));
    }
    internal static Vector3 GalleryMouth(int k)=>ports[k+2].start;
}
public partial class Operation {
    readonly int[] surgeSeen={0,0};
    void PressureCues(){
        for(int k=0;k<2;k++){
            int stage=world.Cushioned(k)?2:world.Knocked(k)?3:world.Surging(k)?1:0;
            if(surgeSeen[k]==stage)continue;
            surgeSeen[k]=stage;
            if(stage==0||world.time-world.surgeAt[k]>.79f)continue;
            Vector3 p=LowWater.Pumps[k];
            float pitch=k==0?.94f:1.115f;
            if(stage==1){
                sound.Play("bleedValve",p,.352f,pitch*1.147f,7);
                sound.Play("turnKey",p,.841f,pitch,8);
                sound.Play("surgeonKnock",SurgeonPack.GalleryMouth(k),.788f,pitch*.94f,16);
            }else if(stage==2){
                sound.Play("snap",p,.325f,1.237f,5);
                sound.Play("bleedValve",p,.284f,pitch*1.49f,6);
            }else{
                var at=SurgeonPack.GalleryMouth(k);
                sound.Play("breaker",p,.757f,pitch*.946f,13);
                sound.Play("wireGate",at,.799f,pitch,22);
                sound.Play("surgeonReply",at,.778f,pitch,26);
                drain.Wake(LowWater.ReliefDrain(k),1.1f);
            }
            if(GroundDistance(pilot.p.head,p)<1.72f)(touchingHand==1?pilot.r:pilot.l).Pulse(stage==1?.551f:stage==2?.25f:.698f,stage==2?.07f:.141f);
        }
    }
}
public sealed partial class LowWater {
    readonly int[] priming=new int[2];
    readonly float[] eased=new float[2];
    static readonly Color overload=Hex("ff4b20"),running=Hex("6de8a1");
}
}
