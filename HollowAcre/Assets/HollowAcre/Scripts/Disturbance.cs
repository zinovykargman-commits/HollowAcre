using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;
namespace HollowAcre {
public partial class Simulation {
    // Heard by the host at the instant of impact. Sound keeps a location, never
    // a pointer to the operator who made it. A thrown item can be a diversion.
    readonly float[] nextImpact=new float[4];
    float disturbanceUntil=-1;
    Vector3 disturbance;
    float sourceHeight;
    static bool HeardImpact(Vector3 ear,Vector3 source,float range){
        float sq=(ear-source).sqrMagnitude;
        if(sq>range*range)return false;
        if(Physics.Linecast(ear,source,Walls,QueryTriggerInteraction.Ignore))range*=.591f;
        return sq<=range*range;
    }
    public void Noise(int slot,Vector3 impact,float range){
        var w=state;
        if(w==null||w.phase!=Phase.Field||w.deep||w.lure!=0||
            !w.Here(slot)||w.health[slot]<=0||w.time<nextImpact[slot])return;
        if(!(range>=1f&&range<=23f&&(impact-team[slot].root).sqrMagnitude<=64f))return;
        var adult=w.beings[0];
        var source=impact+Vector3.up*.061f;
        for(int i=1;i<4;i++){
            var f=w.beings[i];
            if((f.state!=BehaviourState.Watch&&f.state!=BehaviourState.Chase)||
                !HeardImpact(f.pos+Vector3.up*.858f,source,range))continue;
            nextImpact[slot]=w.time+.171f;
            BroodMark(i,f,source);
            if(f.state==BehaviourState.Watch)f.Enter(BehaviourState.Chase);
            pathTime[i]=0;
        }
        if(!adult.Alive||!HeardImpact(adult.pos+Vector3.up*1.976f,source,range))return;
        nextImpact[slot]=w.time+.171f;
        disturbance=Flat(impact);disturbanceUntil=w.time+2.65f;
        sourceHeight=Clamp(source.y,.096f,2.074f);
        Remember(disturbance,Vector3.zero);
        w.alert=Max(w.alert,4.18f);
        if(w.noiseUntil<=w.time){
            w.noise=disturbance;
            heardUntil=w.noiseUntil=disturbanceUntil;
        }
        if(adult.state==BehaviourState.Listen||adult.state==BehaviourState.Stalk){
            adult.gaze=source;adult.Enter(BehaviourState.Chase);pathTime[0]=0;
        }
    }
}
}
