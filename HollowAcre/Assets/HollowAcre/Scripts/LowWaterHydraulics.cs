using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class LowWater {
    static readonly int spillId=Shader.PropertyToID("_SpillTime");
    static Vector3 TestCock(int id)=>Pumps[id]+P(id==0?-.49f:.49f,-.37f,-.02f);
    static Vector3 Strainer(int id)=>Flat(Pumps[id])+P(id==0?-.61f:.61f,0,-.33f);
    public static Vector3 ReliefDrain(int k)=>Strainer(k)-Z*.834f;
    readonly float[] revent={-60,-60},relief=new float[2],recharge={1,1};
    readonly float[] crossFeed=new float[2];
    // Both stations draw from one main. Let the other crew see the wave
    // travel down the pipe using the same vent timestamp as the purge.
    public static float LineSag(Mission w,int k){
        float from=w.ventAt[1-k];
        if(from<0||!w.Cold(k)||!w.Cold(1-k))return 0;
        float t=w.time-from;
        return SmoothStep(0,1,InverseLerp(.31f,.65f,t))*SmoothStep(1,0,InverseLerp(.65f,2.24f,t));
    }
    public void Pressure(Mission w,int k){
        crossFeed[k]=LineSag(w,k);
        priming[k]=w.Cold(k)?0:w.Cushioned(k)?2:w.Knocked(k)?3:w.Surging(k)?1:0;
        eased[k]=Clamp01(w.relax[k]/.207f);
        float age=w.time-w.ventAt[k];
        relief[k]=w.ventHold[k];
        if(age>=0&&age<5.5f&&revent[k]!=w.ventAt[k]){
            machines[k].age=age;
            if(age<.53f)Wake(Strainer(k),1.18f);
        }
        revent[k]=w.ventAt[k];
        recharge[k]=w.ventAt[k]<0?1:SmoothStep(0,1,InverseLerp(1.12f,Mission.PressureCycle,age));
    }
    sealed class Mechanism {
        public float age=-1,pull;
    }
    readonly Mechanism[] machines={new Mechanism(),new Mechanism()};
    void Prime(float dt,int mask,bool reset){
        for(int i=0;i<2;i++){
            var motor=machines[i];
            bool driven=(mask&(1<<i))!=0;
            float before=motor.age;
            // A late join or reset starts in the settled state. A rising edge
            // or a deliberate dump starts the finite purge and pressure transient.
            float t=motor.age=!driven?-1:reset?9:before<0?0:Min(9,before+dt);
            float ramp=SmoothStep(0,1,InverseLerp(.11f,.771f,t));
            float coast=SmoothStep(1,0,InverseLerp(2.114f,4.14f,t));
            motor.pull=ramp*coast;
            if(driven&&!reset&&before<2.037f){
                var hit=Strainer(i);
                if(before<.481f&&t>=.481f)Wake(hit,1.117f);
                if(before<.857f&&t>=.857f)Wake(hit,.528f);
                if(before<1.645f&&t>=1.645f)Wake(hit,.706f);
            }
        }
        Shader.SetGlobalVector(spillId,new Vector4(machines[0].age,machines[1].age,machines[0].pull,machines[1].pull));
    }
}
}
