using System;
using UnityEngine;
using HollowAcre.Net;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public partial class Operation {
    #if ACRE_QA
    internal System.Collections.IEnumerator FluidProof(){
        Sim(56);
        for(int mode=0;mode<2;mode++){
            bool deep=mode==1;
            Click(deep?"water":"solo");Click("deploy");world.time=41.61f;Sim(26);
            world.protect[Slot]=180;
            var at=deep?new Vector3(.131f,0,-7.42f):new Vector3(11.137f,0,-5.971f);
            var dir=deep?Z:X;
            var view=at-dir*(deep?2.036f:3.315f)+Y*(deep?.921f:1.592f)+(deep?X*.19f:Z*.446f);
            var aim=at+Y*(deep?.343f:1.613f);
            Position(view,aim);Sim(42);
            Physics.SyncTransforms();ui.Hide();body.root.gameObject.SetActive(false);gun.view.root.gameObject.SetActive(false);
            if(deep)colony.Hide();else for(int j=0;j<4;j++)foes[j].Hide();
            var m=new Mission{deep=deep,run=world.run+41,phase=Phase.Field,present=1,time=46};
            var b=m.beings[0];b.pos=at;b.yaw=deep?180:-90;b.hp=deep?2:Mission.AdultLife;
            b.hitSide=.194f;b.hitHeight=deep?.071f:1.626f;b.gaze=view;b.Enter(BehaviourState.Listen);
            string key=deep?"green":"red";
            var shot=new PlayerPose[4];
            shot[0].head=view;shot[0].gun=2;shot[0].gunPos=view;shot[0].gunRot=Quaternion.LookRotation(dir);
            var fluid=enemyFluid;fluid.Reset(m);
            Check(fluid.QASupported,"fluid shader loaded "+key);
            Lens(view,aim,deep?36:52,1);
            void Frame(){
                b.age+=simFrame;m.time+=simFrame;
                if(deep){drain.Tick(view,m.time,simFrame,0,false);colony.Tick(m,view,simFrame);}
                else foes[0].Tick(b,simFrame,m.time);
                fluid.Tick(m,shot,foes,colony,drain,farm,view,simFrame);
            }
            for(int i=0;i<28;i++)Frame();
            yield return null;Cap("fluid-"+key+"-before",true);
            var hit=deep?SurgeonPose.Get(b,0,false).center-dir*.209f:foes[0].chest.position-dir*.242f;
            fluid.Observe(0,hit,dir);Frame();
            Check(fluid.Bursts==0&&fluid.ActiveQuads==0,"prediction alone never sprays "+key);
            b.hp-=deep?1:45;m.fired[0]++;
            for(int i=0;i<6;i++)Frame();
            Check(fluid.Bursts==1&&fluid.Deaths==0&&fluid.ActiveQuads>5&&fluid.QAColor(deep),"one correct living impact "+key);
            yield return null;Cap("fluid-"+key+"-impact",true);
            for(int i=0;i<31;i++)Frame();
            // A new deserialized snapshot, including a new fired counter but no
            // local Observe, must give exactly one fatal response.
            m=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(m));b=m.beings[0];
            b.gaze=hit;b.hp=0;b.Enter(BehaviourState.Falling);m.fired[0]++;
            for(int i=1;i<=218;i++){
                Frame();
                if(i==7||i==22||i==194){
                    if(i==194){
                        var centered=at;
                        if(deep&&colony.Remains(0,out var rested))centered=rested;
                        if(!deep)centered=foes[0].chest.position;
                        if(deep)Lens(centered+Y*1.39f-dir*1.53f,centered,49,.93f);
                        else Lens(centered+Y*1.64f-X*.99f+Z*2.748f,centered-Y*.187f,52,.93f);
                    }
                    yield return null;Cap("fluid-"+key+"-down"+i,true);
                }
            }
            Check(fluid.Bursts==2&&fluid.Deaths==1&&fluid.Pools==1,"one fatal impact and settled pool "+key);
            Check(deep?fluid.WaterMarks>0:fluid.WallMarks>0&&fluid.QAPinned,"water dispersal or wall and pinned soil "+key);
            int walls=fluid.WallMarks,wet=fluid.WaterMarks;
            // Force wraparound from a second creature while the first pool is pinned.
            var other=m.beings[1];other.pos=at;other.hp=200;other.hitHeight=deep?.06f:1.34f;
            other.yaw=b.yaw;other.gaze=view;other.Enter(BehaviourState.Listen);
            for(int i=0;i<12;i++){other.hp--;Frame();}
            long start=System.Diagnostics.Stopwatch.GetTimestamp(),mem=GC.GetAllocatedBytesForCurrentThread();
            for(int i=0;i<91;i++){
                if(i%5==0)other.hp--;
                fluid.Tick(m,shot,foes,colony,drain,farm,view,simFrame);
            }
            long allocated=GC.GetAllocatedBytesForCurrentThread()-mem;
            double ms=(System.Diagnostics.Stopwatch.GetTimestamp()-start)*1000d/System.Diagnostics.Stopwatch.Frequency/91;
            Check(fluid.Bursts==32&&fluid.Deaths==1&&fluid.Pools==1&&fluid.QABounded&&(deep||fluid.QAPinned),"saturated pool and no phantom repeats "+key);
            Debug.Log($"HA_FLUID {key} bursts={fluid.Bursts} walls={walls} water={wet} active={fluid.ActiveQuads} allocated={allocated} ms={ms:F4}");
            m.run++;Frame();Check(fluid.Bursts==0&&fluid.Deaths==0,"new run suppresses stale hit "+key);
            fluid.Clear();Check(fluid.ActiveQuads==0&&!fluid.QADraw,"no stale mesh after clearing "+key);
            body.root.gameObject.SetActive(true);gun.view.root.gameObject.SetActive(true);
            world.phase=Phase.Success;Sim(48);Click("return");Sim(46);
        }
        Debug.Log($"HA_FLUID_END checks={checks} failed={failed}");Application.Quit();
    }
    #endif
    HitFluid enemyFluid;
    void EnterFluids(){
        if(enemyFluid==null)enemyFluid=new HitFluid(transform);
        enemyFluid.Reset(world);
    }
    void ShowFluids(Vector3 eyePos,float dt){
        if(enemyFluid==null)EnterFluids();
        enemyFluid.Tick(world,team,foes,colony,drain,farm,eyePos,dt);
    }
}

// One pre-sized, world-space mesh for the entire encounter. Confirmations
// come from the same four creature records on the host and all observers.
// Muzzle samples refine the entry point and never cause damage themselves.
internal sealed class HitFluid {
    static readonly Vector3 Y=Vector3.up,X=Vector3.right,Z=Vector3.forward;
    const int solid=Walls|(1<<10);
    const int pinned=8;
    struct Seen {
        public float life,fallen,leakUntil,travel;
        public int tracks;
        public BehaviourState state;
        public bool pooled;
        public Vector3 at;
    }
    struct RaySample {
        public Vector3 p,d;
        public float until;
        public int target;
    }
    struct Drop {
        public Vector3 p,v,from;
        public float remaining,test,radius,seed;
        public bool stick;
        public Color32 tint;
    }
    struct Cloud {
        public Vector3 p,v;
        public float age,radius,seed;
    }
    struct Print {
        public Vector3 p,u,v,n;
        public float age,life,spread,seed;
        public Color32 ink;
        public bool ground,liquid,wall;
        public Transform mount;
    }
    readonly Seen[] old=new Seen[4];
    readonly int[] fired=new int[4];
    readonly RaySample[] muzzle=new RaySample[12];
    readonly Drop[] drops;
    readonly Print[] spatters;
    readonly Cloud[] mist=new Cloud[10];
    readonly Mesh geometry;
    readonly MeshRenderer draw;
    readonly Vector3[] vertices,normals;
    readonly Vector4[] shape;
    readonly Color32[] tint;
    int next,nextPrint,nextMist,nextRay,write,lastDraw,run;
    uint rng=1;
    float now,lastClock;
    bool ready,green;
    Vector3 eye;
    LowWater basin;
    Yard farm;
    readonly bool reduced;
    readonly bool supported;
    #if ACRE_QA
    internal int Bursts,Deaths,Pools,WallMarks,WaterMarks;
    internal int ActiveQuads=>write/4;
    internal bool QASupported=>supported;
    internal bool QADraw=>draw&&draw.enabled;
    internal bool QAPinned=>spatters[0].life>99999;
    internal bool QABounded=>write<=vertices.Length&&next<drops.Length&&nextPrint<spatters.Length-pinned;
    internal bool QAColor(bool lime)=>write>0&&(lime?tint[0].g>tint[0].r:tint[0].r>tint[0].g);
    #endif

    public HitFluid(Transform root){
        reduced=Quest2;
        drops=new Drop[reduced?79:123];
        spatters=new Print[(reduced?74:112)+pinned];
        int quads=drops.Length+spatters.Length+mist.Length+32;
        int size=4*quads;
        vertices=new Vector3[size];normals=new Vector3[size];
        shape=new Vector4[size];tint=new Color32[size];
        var faces=new int[quads*6];
        for(int i=0;i<quads;i++){
            int a=i*4,b=i*6;
            faces[b]=a;faces[b+1]=a+1;faces[b+2]=a+2;
            faces[b+3]=a;faces[b+4]=a+2;faces[b+5]=a+3;
        }
        geometry=new Mesh{name="Impact fluid / pooled"};
        geometry.MarkDynamic();
        geometry.vertices=vertices;geometry.normals=normals;geometry.colors32=tint;geometry.SetUVs(0,shape);
        geometry.triangles=faces;geometry.bounds=new Bounds(new Vector3(0,4,0),new Vector3(80,25,80));
        var shader=Resources.Load<Shader>("Shaders/HitFluid");
        supported=shader&&shader.isSupported;
        if(supported){
            draw=Draw(Node("Creature fluid",root),geometry,new Material(shader){enableInstancing=true});
            draw.enabled=false;
        }else Debug.LogWarning("Impact fluid shader unavailable");
    }
    public void Clear(){
        if(draw)draw.enabled=false;
        ready=false;
        Array.Clear(spatters,0,spatters.Length);Array.Clear(drops,0,drops.Length);
        Array.Clear(mist,0,mist.Length);Array.Clear(muzzle,0,muzzle.Length);
        if(lastDraw>0)Array.Clear(vertices,0,lastDraw);
        next=nextPrint=nextMist=nextRay=write=lastDraw=0;now=0;
        #if ACRE_QA
        Bursts=Deaths=Pools=WallMarks=WaterMarks=0;
        #endif
    }
    public void Reset(Mission state){
        Clear();
        run=state.run;green=state.deep;ready=true;lastClock=state.time;
        rng=unchecked(((uint)run+73939u)*1597334677u)|1u;
        for(int i=0;i<4;i++){
            var f=state.beings[i];
            old[i]=new Seen{state=f.state,life=f.hp,at=f.pos,fallen=f.state==BehaviourState.Falling?f.age:0};
            fired[i]=state.fired[i];
        }
    }
    public void Observe(int target,Vector3 origin,Vector3 forward){
        if(!ready||forward.sqrMagnitude<.01f)return;
        muzzle[nextRay]=new RaySample{p=origin,d=forward.normalized,target=target,until=now+.39f};
        nextRay=(nextRay+1)%muzzle.Length;
    }
    float R(){
        rng^=rng<<13;rng^=rng>>17;rng^=rng<<5;
        return (rng&0xffffffu)*(1f/16777216f);
    }
    float S()=>R()*2-1;
    static Vector3 Side(Vector3 unit)=>Vector3.Cross(unit,Abs(unit.y)>.942f?Z:Y).normalized;
    Color32 Pigment(bool bright){
        float t=R();
        if(green)return bright?new Color32((byte)(43+146*t*t),(byte)(137+113*t),(byte)(19+33*R()),255):
            new Color32((byte)(65+58*t),(byte)(136+79*t),(byte)(18+16*t),255);
        return bright?new Color32((byte)(104+104*t),(byte)(4+12*t),(byte)(8+17*R()),255):
            new Color32((byte)(85+63*t),(byte)(4+8*t),(byte)(8+11*t),255);
    }
    Vector3 Entry(Creature f,int i,bool fatal,Specimen actor){
        if(green){
            var pose=SurgeonPose.Get(f,i,false);
            if(fatal&&(f.gaze-pose.center).sqrMagnitude<3.24f)return f.gaze;
            return pose.center+pose.carapace*new Vector3(.353f*f.hitSide,Clamp(f.hitHeight,-.15f,.15f),.016f);
        }
        float scale=i==0?1:.429f+.019f*i;
        if(f.hitHeight>2.45f&&actor!=null&&actor.head)
            return actor.head.TransformPoint(.118f*f.hitSide,.141f,.044f);
        var face=Quaternion.Euler(0,f.yaw,0);
        var p=f.pos+face*new Vector3(.548f*f.hitSide,Clamp(f.hitHeight,.16f,2.22f),.075f)*scale;
        p.y+=Yard.WalkHeight(f.pos.x,f.pos.z);
        return p;
    }
    Vector3 Locate(ref Vector3 p,int id,Mission state,PlayerPose[] team){
        var dir=p-eye;
        float best=100;
        int ray=-1;
        for(int i=0;i<muzzle.Length;i++){
            var v=muzzle[i];
            if(v.until<=now||v.target>=0&&v.target!=id)continue;
            var d=p-v.p;float along=Vector3.Dot(v.d,d);
            if(along<-.471f||along>58)continue;
            float q=(d-v.d*along).sqrMagnitude;
            if(q>(v.target==id?5.75f:green?.644f:1.964f))continue;
            float score=q+(now+.39f-v.until)*1.61f+(v.target==id?-3:0);
            if(score>=best)continue;
            best=score;dir=v.d;ray=i;
        }
        if(ray>=0){
            ref var v=ref muzzle[ray];
            if(v.target==id&&(p-v.p).sqrMagnitude<4.211f)p=v.p;
            else p=Vector3.Lerp(p,v.p+v.d*Max(0,Vector3.Dot(p-v.p,v.d)),.477f);
            v.until=0;
        }else if(team!=null){
            for(int i=0;i<4;i++){
                if(!state.Here(i))continue;
                var gun=team[i];
                var src=gun.gun>0?gun.gunPos:gun.head;
                var d=p-src;
                float score=(state.fired[i]>fired[i]?0:4)+1-Vector3.Dot(d.normalized,gun.gunRot*Z);
                if(score>=best)continue;
                best=score;dir=d;
            }
        }
        if(dir.sqrMagnitude<.001f)dir=Z;
        dir.Normalize();
        if(ray<0||muzzle[ray].target!=id)p-=dir*(green?.165f:id==0?.308f:.15f);
        return dir;
    }
    public void Tick(Mission state,PlayerPose[] team,Specimen[] rigs,SurgeonScene colony,
                     LowWater water,Yard yard,Vector3 eyePos,float dt){
        if(!supported)return;
        if(!state.Field){if(ready)Clear();return;}
        if(!ready||run!=state.run||state.deep!=green||state.time<lastClock-.413f)Reset(state);
        lastClock=state.time;dt=Clamp(dt,0,.089f);now+=dt;
        basin=water;farm=yard;eye=eyePos;
        for(int i=0;i<4;i++){
            ref var prior=ref old[i];
            var f=state.beings[i];
            bool down=f.state==BehaviourState.Falling;
            bool alive=prior.state!=BehaviourState.Inactive&&prior.state!=BehaviourState.Falling;
            bool fatal=down&&prior.state!=BehaviourState.Falling;
            bool hurt=alive&&f.state!=BehaviourState.Inactive&&f.hp<prior.life-.001f;
            if(fatal||hurt){
                var entry=Entry(f,i,fatal,rigs==null?null:rigs[i]);
                var direction=Locate(ref entry,i,state,team);
                if(!green&&rigs!=null&&hurt)rigs[i]?.Stain(entry,direction,f.hitHeight>2.45f);
                Burst(entry,direction,fatal,!green&&i==0);
                if(green&&!down){prior.leakUntil=now+4.42f;prior.travel=0;prior.tracks=0;}
            }
            if(down||!alive||f.state==BehaviourState.Inactive)prior.leakUntil=0;
            if(green&&prior.leakUntil>now&&prior.tracks<6){
                Vector3 step=Flat(f.pos-prior.at);
                float gap=step.magnitude;
                // Remote corrections and descents from the ceiling cannot
                // stamp an unbroken path across the room.
                if(gap>.93f)prior.leakUntil=0;
                else if(f.pos.y<Yard.Grade(f.pos.x,f.pos.z)+.38f&&gap>.0001f){
                    prior.travel+=gap;
                    if(prior.travel>.605f+.118f*(prior.tracks%3)){
                        prior.travel=0;prior.tracks++;
                        var movement=step.normalized;
                        var point=f.pos-movement*.154f+Vector3.Cross(Y,movement)*((prior.tracks&1)==0?-.238f:.238f);
                        Land(point,movement*4.1f,.093f-prior.tracks*.006f,false,-1);
                    }
                }
            }
            if(!down){prior.fallen=0;prior.pooled=false;}
            else if(!prior.pooled){
                prior.fallen+=dt;
                bool adult=!green&&i==0;
                if(prior.fallen>=(adult?1.06f:green?.399f:.712f)){
                    Vector3 center=f.pos;
                    bool rested=true;
                    if(green&&colony!=null){
                        rested=colony.Remains(i,out var support);
                        if(rested)center=support;
                    }else if(!green&&rigs!=null&&rigs[i]!=null){
                        var rig=rigs[i];
                        var body=Vector3.Lerp(rig.hips.position,rig.chest.position,.64f);
                        if((body-f.pos).sqrMagnitude<4.89f)center=body;
                    }
                    if(rested||prior.fallen>1.39f){
                        Pool(center,adult);prior.pooled=true;
                    }
                }
            }
            prior.state=f.state;prior.life=f.hp;prior.at=f.pos;
        }
        for(int i=0;i<4;i++)fired[i]=state.fired[i];
        write=0;
        DrawPrints(dt);
        DrawMist(dt);
        DrawDrops(dt);
        if(write<lastDraw)Array.Clear(vertices,write,lastDraw-write);
        lastDraw=write;
        if(draw.enabled!=(write>0))draw.enabled=write>0;
        if(write==0)return;
        const UnityEngine.Rendering.MeshUpdateFlags update=UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds;
        geometry.SetVertices(vertices,0,vertices.Length,update);
        geometry.SetNormals(normals,0,normals.Length,update);
        geometry.SetColors(tint,0,tint.Length,update);
        geometry.SetUVs(0,shape,0,shape.Length,update);
    }
    void Burst(Vector3 p,Vector3 dir,bool fatal,bool big){
        #if ACRE_QA
        Bursts++;if(fatal)Deaths++;
        #endif
        float size=(big?1.046f:green?.892f:.772f)*(fatal?green?1.409f:1.258f:1);
        var x=Side(dir);var y=Vector3.Cross(dir,x);
        int count=fatal?(reduced?29:43):(reduced?14:21);
        for(int i=0;i<count;i++){
            float a=i*2.39996f+S()*.25f;
            var across=x*Cos(a)+y*Sin(a);
            bool exit=i%4==0;
            float speed=(exit?4.463f:2.713f)+R()*(fatal?3.784f:2.366f);
            var axis=exit?dir:-dir;
            var path=(axis*(.39f+R()*.546f)+across*(.298f+R()*(fatal?1.312f:.861f))).normalized;
            var start=p+across*((.019f+.059f*R())*size)+axis*.034f;
            var velocity=path*speed*(green?.771f:1)+Y*(.382f+R()*(fatal?2.398f:1.362f));
            float mass=R();
            // A few thick fragments and long strings separate into a broad
            // distribution of smaller droplets. Mist carries the initial volume.
            float diameter=i%9==1?.0221f+mass*.0097f:.0049f+.0159f*mass*mass;
            drops[next]=new Drop{p=start,from=start,v=velocity,remaining=1.71f,test=R()*.047f,
                radius=size*diameter*(green?1:i%7==2?.916f:.6f),seed=R()*9,stick=i%3==0||fatal&&i%5==1,tint=Pigment(true)};
            next=(next+1)%drops.Length;
        }
        int plumes=fatal?4:2;
        for(int i=0;i<plumes;i++){
            var velocity=-dir*(.753f+.37f*R())+x*(i%2==0?1:-1)*(.531f+.249f*R())+Y*S()*.538f;
            mist[nextMist]=new Cloud{p=p-dir*.046f,v=velocity,age=.001f,radius=size*(.236f+R()*.135f),seed=R()*12};
            nextMist=(nextMist+1)%mist.Length;
        }
        // Catch the exit jet on the first surface behind the target. A streak
        // on a sliding panel follows the panel for the rest of its life.
        if(Physics.Raycast(p+dir*.021f,dir,out var h,fatal?3.71f:2.631f,solid,QueryTriggerInteraction.Ignore)){
            if(h.normal.y<.63f)Wall(h,(fatal?.291f:.151f)*size,fatal?6:3);
            else if(h.point.y>=Yard.Grade(h.point.x,h.point.z)-.028f)
                Land(h.point,dir,(.076f+.051f*R())*size,false,-1,h.normal,h.transform);
        }
    }
    void Add(Vector3 p,Vector3 n,Vector3 along,float w,float h,float seconds,bool ground,bool wet,bool wall,
             float grow,int slot=-1,Transform carrier=null){
        Vector3 v=Vector3.ProjectOnPlane(along,n).normalized;
        if(v.sqrMagnitude<.2f)v=Side(n);
        Vector3 u=Vector3.Cross(v,n).normalized;
        if(slot<0){
            slot=pinned+nextPrint;
            nextPrint=(nextPrint+1)%(spatters.Length-pinned);
        }
        if(carrier){
            p=carrier.InverseTransformPoint(p);
            n=carrier.InverseTransformDirection(n);
            u=carrier.InverseTransformDirection(u);v=carrier.InverseTransformDirection(v);
        }
        spatters[slot]=new Print{p=p,n=n,u=u*w,v=v*h,age=.001f,life=seconds,spread=grow,
            seed=R()*17,ground=ground,liquid=wet,wall=wall,ink=Pigment(false),mount=carrier};
    }
    void Wall(RaycastHit hit,float radius,int satellites){
        var n=hit.normal;
        var v=Vector3.ProjectOnPlane(-Y,n).normalized;if(v.sqrMagnitude<.03f)v=Side(n);
        var u=Vector3.Cross(v,n);
        var p=hit.point+n*.011f;
        var surface=hit.transform;
        Add(p,n,v,radius,radius*(.857f+.26f*R()),29,false,false,false,.077f,-1,surface);
        #if ACRE_QA
        WallMarks++;
        #endif
        for(int j=0;j<satellites;j++){
            float a=R()*6.2831853f;
            var offset=(v*Sin(a)+u*Cos(a))*radius*(.554f+R()*.675f);
            var dot=p+offset;
            if(Physics.Raycast(dot+n*.046f,-n,out var other,.089f,solid,QueryTriggerInteraction.Ignore)&&
               Vector3.Dot(other.normal,n)>.853f){
                float d=radius*(.063f+.173f*R());
                Add(other.point+n*.0116f,n,offset,d,d*(1.12f+.742f*R()),18+R()*9,false,false,false,.042f,-1,other.transform);
            }
        }
        if(radius<.074f||Abs(n.y)>.728f)return;
        for(int j=0;j<2;j++){
            float h=radius*(.321f+.618f*R());
            var a=p+u*((j>0?.286f:-.246f)*radius);
            if(Physics.Raycast(a+v*(h*1.67f)+n*.043f,-n,out var far,.099f,solid,QueryTriggerInteraction.Ignore)&&far.transform==surface)
                Add(a+n*.0014f,n,v,radius*(.043f+.041f*R()),h,24,false,false,true,1.392f+R()*1.36f,-1,surface);
        }
    }
    bool Wet(Vector3 p,out float height){
        if(green){
            if(basin!=null&&basin.DepthAt(p)>.013f){height=basin.SurfaceAt(p);return true;}
        }else if(Yard.InChannel(p)){height=Yard.Grade(p.x,p.z)+.005f;return true;}
        height=Yard.Grade(p.x,p.z);return false;
    }
    void Land(Vector3 p,Vector3 v,float size,bool major,int pin,Vector3 normal=default,Transform mesh=null){
        bool wet=Wet(p,out float h);
        bool deck=mesh&&p.y>h+.047f&&normal.y>.341f;
        if(deck)wet=false;
        else{normal=Y;mesh=null;p.y=h;}
        float offset=deck?.006f:wet?.006f:size>.194f?.0091f:.0063f;
        p+=normal*offset;
        var dir=Flat(v);
        if(dir.sqrMagnitude<.0001f)dir=new Vector3(S(),0,S());
        float stretch=major?1.131f:1.127f+Min(.82f,dir.magnitude*.119f);
        float keep=pin>=0?1000000:wet?5.47f:major?54:18+R()*13;
        Add(p,normal,dir,size,size*stretch,keep,!deck,wet,false,major?1.46f+R()*.73f:.103f,pin,mesh);
        if(wet){
            #if ACRE_QA
            WaterMarks++;
            #endif
            if(size>.084f){
                if(green)basin.Wake(p,major?.74f:.291f);else farm?.MudRing(p);
            }
        }
    }
    void Pool(Vector3 body,bool adult){
        #if ACRE_QA
        Pools++;
        #endif
        float floor=Yard.Grade(body.x,body.z);
        var start=body;start.y=Max(floor+.164f,body.y+.268f);
        Vector3 support=body,n=Y;Transform deck=null;
        if(Physics.Raycast(start,-Y,out var hit,3.5f,solid,QueryTriggerInteraction.Ignore)&&hit.normal.y>.49f){
            support=hit.point;n=hit.normal;deck=hit.transform;
        }
        float angle=R()*6.2831853f;
        // The adult is over 1.5 m across on its back. The bleeding must
        // spread past the shoulders, unlike the smaller brood and shells.
        float scale=adult?1.104f:green?.412f:.379f;
        Land(support,X*Cos(angle)+Z*Sin(angle),scale,true,adult?0:-1,n,deck);
        int lobes=adult?7:5;
        for(int j=1;j<=lobes;j++){
            float a=angle+j*2.398f;
            var direction=X*Cos(a)+Z*Sin(a);
            var p=support+direction*scale*(.459f+(adult?.485f:.303f)*R());
            if(Physics.Linecast(support+Y*.086f,p+Y*.086f,Walls,QueryTriggerInteraction.Ignore))continue;
            if(deck&&support.y>floor+.07f&&(!Physics.Raycast(p+Y*.101f,-Y,out var h,.191f,solid,QueryTriggerInteraction.Ignore)||h.transform!=deck))continue;
            Land(p,direction,scale*(.249f+(adult?.274f:.365f)*R()),true,adult?j:-1,n,deck);
        }
    }
    void DrawDrops(float dt){
        for(int j=0;j<drops.Length;j++){
            ref var d=ref drops[j];if(d.remaining<=0)continue;
            d.remaining-=dt;
            var p=d.p+d.v*dt-Y*(4.905f*dt*dt);
            d.v-=Y*(9.81f*dt);
            d.v*=1-Min(.15f,dt*(green?.957f:.672f));
            d.test-=dt;
            if(d.test<=0||p.y<.183f){
                var span=p-d.from;
                float length=span.magnitude;
                if(length>.002f&&Physics.Raycast(d.from,span/length,out var h,length,solid,QueryTriggerInteraction.Ignore)){
                    float grade=Yard.Grade(h.point.x,h.point.z);
                    if(h.normal.y<.61f||h.point.y>grade+.061f){
                        if(d.stick){
                            if(h.normal.y<.61f)Wall(h,d.radius*1.59f,0);
                            else Land(h.point,d.v,d.radius*1.61f,false,-1,h.normal,h.transform);
                        }
                        d.remaining=0;continue;
                    }
                }
                d.test=.068f;d.from=p;
            }
            if(p.y<.187f&&d.v.y<0){
                Wet(p,out float height);
                if(p.y<=height){
                    if(d.stick){
                        float t=InverseLerp(d.p.y,p.y,height);
                        var drop=Vector3.Lerp(d.p,p,t);
                        Land(drop,d.v,d.radius*(.957f+R()*1.39f),false,-1);
                    }
                    d.remaining=0;continue;
                }
            }
            d.p=p;
            var face=(eye-p).normalized;
            var right=Vector3.Cross(d.v,face).normalized;
            if(right.sqrMagnitude<.2f)right=Side(face);
            var up=Vector3.Cross(face,right);
            float r=d.radius*Clamp01(d.remaining*5.1f);
            float stretch=d.seed-Floor(d.seed);
            float len=r*(1.07f+Min(5.41f,d.v.magnitude*(.071f+.787f*stretch*stretch)));
            Tile(p,right*r,up*len,face,d.tint,0,d.seed);
        }
    }
    void DrawMist(float dt){
        for(int i=0;i<mist.Length;i++){
            ref var a=ref mist[i];if(a.age<=0)continue;
            a.age+=dt;
            float t=a.age/(green?.298f:.237f);
            if(t>=1){a.age=0;continue;}
            var p=a.p+a.v*(a.age*.911f)-Y*(1.772f*a.age*a.age);
            var face=(eye-p).normalized;
            var u=Vector3.Cross(a.v,face).normalized;
            if(u.sqrMagnitude<.1f)u=Side(face);
            float r=a.radius*(.453f+.94f*t);
            var col=green?new Color32(166,238,52,255):new Color32(221,19,16,255);
            col.a=(byte)(214*(1-t)*(1-t));
            Tile(p,u*r,Vector3.Cross(face,u)*(r*1.262f),face,col,2,a.seed);
        }
    }
    void DrawPrints(float dt){
        for(int i=0;i<spatters.Length;i++){
            ref var a=ref spatters[i];
            if(a.life<=0)continue;
            a.age+=dt;
            if(a.age>=a.life){a.life=0;continue;}
            var p=a.p;var u=a.u;var v=a.v;var n=a.n;
            if(a.mount){p=a.mount.TransformPoint(p);u=a.mount.TransformDirection(u);v=a.mount.TransformDirection(v);n=a.mount.TransformDirection(n);}
            if((p-eye).sqrMagnitude>1492)continue;
            float t=Clamp01(a.age/a.spread);
            float grow=.28f+.72f*(1-(1-t)*(1-t));
            float fade=Clamp01((a.life-a.age)*.64f);
            if(a.wall){
                v*=grow;
                p+=v*.824f;
            }else{u*=grow;v*=grow;}
            if(a.liquid){
                if(!Wet(p,out float surface)){a.life=0;continue;}
                p.y=surface+.0057f;
                float f=Clamp01(a.age/5.11f);
                p+=new Vector3(-.084f,0,.152f)*f;
                u*=1+f*.628f;v*=1+f*.891f;
                fade*=.836f-.69f*f;
            }
            var color=a.ink;color.a=(byte)(253*fade);
            if(a.ground&&!a.liquid&&u.sqrMagnitude>.116f){
                // Divide the large torso stain so the surface follows the ruts.
                for(int x=0;x<2;x++)for(int z=0;z<2;z++){
                    float s=x-.5f,b=z-.5f;
                    var center=p+u*s+v*b;
                    Tile(center,u*.5f,v*.5f,n,color,1,a.seed,true,s,b,.5f);
                }
            }else Tile(p,u,v,n,color,a.liquid?3:1,a.seed,a.ground&&!a.liquid&&u.sqrMagnitude>.0225f);
        }
    }
    void Tile(Vector3 p,Vector3 u,Vector3 v,Vector3 n,Color32 c,float kind,float seed,
              bool conform=false,float x=0,float y=0,float range=1){
        if(write+4>vertices.Length)return;
        for(int j=0;j<4;j++){
            float s=j==0||j==3?-1:1;
            float t=j<2?-1:1;
            var corner=p+u*s+v*t;
            if(conform)corner.y=Yard.Grade(corner.x,corner.z)+.0097f;
            vertices[write]=corner;normals[write]=n;
            shape[write]=new Vector4(x+s*range,y+t*range,kind,seed);
            tint[write]=c;write++;
        }
    }
}
}
