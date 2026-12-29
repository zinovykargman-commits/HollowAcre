using UnityEngine;
using System.Collections.Generic;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class Yard {
    struct GlowCircuit {
        public int bit;
        public Renderer light;
    }
    struct Weight {
        public Transform pivot;
        public Vector3 axis;
        public float rate,arc,phase;
    }
    List<GlowCircuit> wired;
    List<Weight> pendulums;
    // Index 3 is the workshop. It is separate from the three nest locations.
    public int DeadCircuits {get;private set;}
    static readonly int Mains=Shader.PropertyToID("_AcreMains");
    static int CircuitFor(Vector3 p){
        int room=Plan.Building(p);
        return room>=1&&room<=3?1<<(room-1):room==6?8:0;
    }
    internal void Suspended(string label,Vector3 center,Vector3 axis,float arc,float length,System.Action<Yard> draw) {
        if(pendulums==null)pendulums=new List<Weight>(3);
        var item=MovingPiece(label,center,draw);
        MovingBounds(item,Vector3.zero,1.13f*Mathf.Abs(arc));
        pendulums.Add(new Weight{pivot=item,axis=axis.normalized,
            arc=arc,rate=Mathf.Sqrt(9.81f/length),phase=pendulums.Count*1.584f+.311f});
    }
    internal void SetWeather(){
        wired=new List<GlowCircuit>(16);
        foreach(Transform t in root){
            if(t.name!="Halo"&&t.name!="Suspended dust")continue;
            int circuit=CircuitFor(t.position);
            if(circuit!=0)wired.Add(new GlowCircuit{light=t.GetComponent<Renderer>(),bit=circuit});
        }
        // One world-space batch. Shafts and shed roofs are masked in the vertex
        // stage and individual raindrops repeat only outside the visible disc.
        var shader=Resources.Load<Shader>("Shaders/Rainfield");
        if(!shader||!shader.isSupported){
            Debug.LogWarning("HA Rainfield shader unavailable");
            return;
        }
        var seed=new System.Random(274139);
        float Unit()=>(float)seed.NextDouble();
        int n=Quest2?565:912;
        var pos=new Vector3[4*n];
        var tcs=new List<Vector4>(4*n);
        var tri=new int[6*n];
        for(int j=0;j<n;j++){
            int k=j*4;
            Vector3 p=new Vector3(18*Unit()-9,Unit(),18*Unit()-9);
            float speed=Unit(),length=Unit();
            for(int i=0;i<4;i++){
                pos[k+i]=p;
                tcs.Add(new Vector4((i==0||i==3)?-1:1,i>>1,speed,length));
            }
            int a=j*6;
            tri[a]=k;tri[a+1]=k+1;tri[a+2]=k+2;tri[a+3]=k+2;tri[a+4]=k+3;tri[a+5]=k;
        }
        var mesh=new Mesh{name="Squall"};
        mesh.vertices=pos;mesh.SetUVs(0,tcs);mesh.triangles=tri;mesh.bounds=new Bounds(new Vector3(0,4,1.5f),new Vector3(76,11,77));
        mesh.UploadMeshData(true);
        Draw(Node("Rain across the lane",root),mesh,new Material(shader){enableInstancing=true});
        batches++;triangles+=2*n;
    }
    internal static float Feed(int i,int seed,float time,out bool trip){
        trip=false;
        // Different intervals make failures local. Clock and seed both come
        // from the mission, so players including late joiners see one outage.
        float period=65.93f+i*7.031f;
        uint scramble=unchecked(((uint)seed+71141u*(uint)(i+1))*747796405u+2891336453u);
        float first=13.66f+(.0003662f*(scramble&0xffffu))+i*4.08f;
        if(time<first)return 0;
        int cycle=(int)((time-first)/period);
        float tick=time-first-period*cycle;
        float length=4.83f+((scramble>>20)+51u*(uint)cycle)%37*.105f;
        if(tick>=length)return 0;
        trip=true;
        if(tick<.55f){
            if(tick<.105f)return .926f;
            if(tick<.223f)return .26f;
            if(tick<.461f)return 1;
            return .52f;
        }
        float left=length-tick;
        if(left<.44f)return left<.187f?Mathf.SmoothStep(.09f,.91f,left/.187f):left<.31f?.27f:.811f;
        return 1;
    }
    int trips;
    partial void StepEnvironment(Vector3 eye,int bits,float dt,int seed,float elapsed,bool reset){
        if(!farmPlot||Underground)return;
        FlowRain(eye,dt,elapsed,reset);
        int failed=0,unlit=0;
        var state=Vector4.zero;
        for(int i=0;i<4;i++){
            int bit=1<<i;
            float level=Feed(i,seed,elapsed,out bool trip);
            if(trip){
                failed|=bit;
                if(!reset&&((trips|bits)&bit)==0)FixtureCue?.Invoke("brownout",FixturePoint(i),.55f);
            }
            if((bits&bit)!=0)level=1;
            state[i]=level;
            if(level>.63f)unlit|=bit;
        }
        trips=failed;
        Shader.SetGlobalVector(Mains,state);
        if(wired!=null&&(reset||unlit!=DeadCircuits)){
            for(int j=0;j<wired.Count;j++){
                var c=wired[j];
                c.light.enabled=(c.bit&unlit)==0;
            }
        }
        DeadCircuits=unlit;
        if(pendulums==null)return;
        for(int i=0;i<pendulums.Count;i++){
            var p=pendulums[i];
            if(!reset&&(eye-p.pivot.position).sqrMagnitude>23*23)continue;
            float a=elapsed*p.rate+p.phase;
            float envelope=.38f+.62f*Mathf.Abs(Mathf.Sin(.291f*elapsed+p.phase));
            p.pivot.localRotation=Quaternion.AngleAxis((Mathf.Sin(a)+.127f*Mathf.Sin(2.279f*a))*envelope*p.arc,p.axis);
        }
    }
}
}
