using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
namespace HollowAcre {
public sealed partial class Atmosphere {
    readonly Transform parent,screen;
    readonly MuzzlePulse[] gas=new MuzzlePulse[5];
    readonly MeshFilter[] shellParts=new MeshFilter[18];
    readonly bool[] landed=new bool[18];
    int nozzle;
    float lastClink;
    readonly Transform[] shells=new Transform[18],chips=new Transform[18],marks=new Transform[21];
    readonly Vector3[] shellV=new Vector3[18],chipV=new Vector3[18];
    readonly float[] shellTime=new float[18],chipTime=new float[18];
    readonly Material shroud;
    readonly Texture2D depth;
    readonly Color32[] samples;
    readonly int width,height;
    Vector3 sampleForward;
    readonly int[] posIDs=new int[3],dirIDs=new int[3],reachIDs=new int[3];
    float burst,flare,blockedTime,snapshot,tint;
    public float hurt,fade,comfort;
    public bool blackout;
    Vector3 shot,forward;
    int next,chip,mark;
    readonly Transform[] lights=new Transform[4];
    readonly Soundscape audio;
    int storm=-1;
    static readonly Vector3 Y=Vector3.up,X=Vector3.right;
    public Atmosphere(Transform holder,Camera eye,Soundscape sound) {
        parent=Node("Atmosphere",holder);audio=sound;spray=new Splashes(parent);
        for(int i=0;i<3;i++){
            posIDs[i]=Shader.PropertyToID("_RemoteLamp"+i);dirIDs[i]=Shader.PropertyToID("_RemoteDir"+i);
            reachIDs[i]=Shader.PropertyToID("_RemoteReach"+i);
        }
        width=Quest2?25:35;height=Quest2?9:13;
        depth=new Texture2D(width,height,TextureFormat.RGBA32,false,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
        samples=new Color32[width*height];
        for(int i=0;i<samples.Length;i++)samples[i]=new Color32(255,255,255,255);
        depth.SetPixels32(samples);depth.Apply(false,false);Shader.SetGlobalTexture("_Occluders",depth);
        for(int j=0;j<gas.Length;j++)gas[j]=new MuzzlePulse(parent);
        shroud=Art.Material("Shroud");shroud.color=Color.clear;
        screen=Solid(eye.transform,"Safety fade",new Vector3(0,0,.095f),new Vector3(.893f,.893f,1),"ffffff",.51f,PrimitiveType.Quad,shroud);
        for(int j=0;j<shells.Length;j++){
            shells[j]=Node("Case",parent);
            Draw(shells[j],Brass.Get(false,false),Art.iron);
            shellParts[j]=shells[j].GetComponent<MeshFilter>();
            chips[j]=Solid(parent,"Particle",Vector3.zero,Vector3.one*.011f,"e4b779",1.1f);
            shells[j].gameObject.SetActive(false);chips[j].gameObject.SetActive(false);
        }
        for(int j=0;j<marks.Length;j++){
            marks[j]=Solid(parent,"Impact",Vector3.zero,Vector3.one*.056f,"0e0907",.78f,PrimitiveType.Quad,Art.shadow);marks[j].gameObject.SetActive(false);
        }
        fade=1;
    }
    #if ACRE_QA
    public System.Action onBrass;
    public int LiveDebris {
        get{int n=0;foreach(var c in shells)if(c.gameObject.activeSelf)n++;foreach(var c in chips)if(c.gameObject.activeSelf)n++;return n;}
    }
    public int LiveGas {get{int n=0;foreach(var p in gas)if(p.Live)n++;return n;}}
    #endif
    public void Clear(){
        foreach(var a in marks)a.gameObject.SetActive(false);
        foreach(var a in shells)a.gameObject.SetActive(false);
        foreach(var a in chips)a.gameObject.SetActive(false);
        foreach(var e in gas)e.Clear();spray.Clear();
        storm=-1;burst=0;hurt=0;
        for(int i=0;i<3;i++)Shader.SetGlobalVector(posIDs[i],Vector4.zero);
        Shader.SetGlobalVector("_ShotPosition",Vector4.zero);
    }
    public void Shot(Vector3 at,Vector3 dir,bool large){
        Vector3 p=at+dir*.029f;
        shot=p;burst=1;forward=dir;flare=large?1:.81f;
        gas[nozzle].Start(at,dir,large);
        nozzle=(nozzle+1)%gas.Length;
    }
    public void Casing(Vector3 point,Vector3 right,bool full,bool large){
        int i=next++%shells.Length;
        immersed[i]=landed[i]=false;shellParts[i].sharedMesh=Brass.Get(large,full);
        var t=shells[i];t.position=point;t.rotation=Random.rotation;t.gameObject.SetActive(true);
        shellTime[i]=3.25f;
        shellV[i]=(right*Random.Range(1.23f,2.346f)+Y*Random.Range(.78f,1.44f)+Random.insideUnitSphere*.19f)*(full?.695f:1);
    }
    void Clink(int j,Vector3 point){
        if(landed[j])return;
        landed[j]=true;
        if(lastClink>0)return;
        bool hard=Yard.Underground||Plan.Building(point)>0;
        if(hard)audio.Play("brass",point,.249f,Random.Range(.82f,1.28f),7);
        #if ACRE_QA
        if(hard)onBrass?.Invoke();
        #endif
        lastClink=.083f;
    }
    public void Impact(Vector3 point,Vector3 normal,bool living,Transform moving=null) {
        if(!living){
            var a=marks[mark++%marks.Length];
            a.gameObject.SetActive(true);
            a.SetParent(moving?moving:parent,false);
            a.SetPositionAndRotation(point+normal*(moving?.008f:.006f),Quaternion.LookRotation(normal));
        }
        for(int j=0;j<(living?3:6);j++){
            int i=chip++%chips.Length;var f=chips[i];
            f.gameObject.SetActive(true);f.position=point;
            f.localScale=new Vector3(.003f,.0036f,Random.Range(.009f,.032f));
            Vector3 v=normal*Random.Range(.731f,1.118f)+Random.insideUnitSphere*(living?.86f:1.58f);
            if(Vector3.Dot(normal,v)<.03f)v=Vector3.Reflect(v,normal);
            f.rotation=Quaternion.LookRotation(v);
            chipTime[i]=Random.Range(.057f,.23f);chipV[i]=v;
            Paint(f.GetComponent<Renderer>(),living?Hex("94382c"):Color.white);
        }
    }
    // Five sectors per remote helmet. Reciprocal depths interpolate as
    // planes, so a beam can reach through a doorway along just one edge.
    // These rays are only needed for other players with active lamps.
    static float BeamStop(ref LampSilhouette shape,Vector3 point,Vector3 ray){
        if(!Physics.Raycast(point,ray,out var hit,27,Walls,QueryTriggerInteraction.Ignore))return 1f/28;
        float field=shape.Depth(hit)/ray.magnitude;
        return 1f/(field+.19f+.012f*field);
    }
    public void Others(PlayerPose[] team,int mine,int active){
        int j=0;
        for(int i=0;i<4&&j<3;i++){
            if(i==mine||(active&(1<<i))==0||(team[i].flags&Suit.Torch)==0)continue;
            var other=team[i];var h=other.head;
            if((team[mine].head-h).sqrMagnitude>784f)continue;
            Vector3 z=other.headRot*Vector3.forward;
            var sideways=new Vector3(z.z,0,-z.x);
            sideways=sideways.sqrMagnitude<.00001f?X:sideways.normalized;
            var up=Vector3.Cross(z,sideways);
            var obstacle=new LampSilhouette(h);
            float center=BeamStop(ref obstacle,h,z);
            const float offset=.307f;
            Vector4 limits=new Vector4(BeamStop(ref obstacle,h,z+offset*sideways),BeamStop(ref obstacle,h,z-offset*sideways),
                BeamStop(ref obstacle,h,z+offset*up),BeamStop(ref obstacle,h,z-offset*up));
            Shader.SetGlobalVector(posIDs[j],new Vector4(h.x,h.y,h.z,.713f));
            Shader.SetGlobalVector(dirIDs[j],new Vector4(z.x,z.y,z.z,center));
            Shader.SetGlobalVector(reachIDs[j++],limits);
        }
        for(;j<3;j++)Shader.SetGlobalVector(posIDs[j],Vector4.zero);
    }
    public void Tick(float dt,Camera cam,bool field,bool lamp,float time,float damage,float edge) {
        var a=cam.transform;
        Vector3 eye=a.position,f=a.forward,right=a.right;
        Vector3 o=eye+right*.081f-a.up*.045f;
        float jolt=0;
        if(field&&!Yard.Underground) {
            float tick=time+9.12f;
            int seq=(int)(tick/43.7f);
            float frame=tick-seq*43.7f;
            if(seq>0&&frame<.89f){
                float a0=Mathf.Max(0,1-Mathf.Abs(frame-.153f)*8.12f);
                float b0=Mathf.Max(0,1-Mathf.Abs(frame-.478f)*4.26f);
                jolt=a0*.7f+b0*.5f;
                if(seq!=storm){audio.UI("storm",.622f);storm=seq;}
            }
        }
        Shader.SetGlobalVector("_Emergency",new Vector4(jolt,blackout&&field?1:0,0,0));
        Shader.SetGlobalVector("_EyeLamp",new Vector4(o.x,o.y,o.z,lamp?.923f:0));
        Shader.SetGlobalVector("_LampAxis",f);Shader.SetGlobalVector("_LampRight",right);
        if(!lamp)snapshot=0;
        if(lamp&&((snapshot-=dt)<=0||Vector3.Dot(sampleForward,f)<.987f)){
            snapshot=Quest2?.067f:.051f;
            sampleForward=f;
            // Resolve low machinery and overhead beams independently. The
            // cone ends before the corners of the grid, so omit those casts.
            var vertical=a.up;
            var optics=new LampSilhouette(o);
            for(int j=0;j<height;j++){
                float y=((j+.5f)/height-.5f)/.61f;
                Vector3 row=f+vertical*y;
                for(int i=0;i<width;i++){
                    float x=((i+.5f)/width-.5f)/.56f;
                    if(y*y+x*x>.634f)continue;
                    int k=i+j*width;
                    if(Physics.Raycast(o,row+x*right,out var h,39,Walls,QueryTriggerInteraction.Ignore))
                        samples[k].r=(byte)Mathf.Min(255,Mathf.RoundToInt((optics.Depth(h)*1.018f+.233f)*6.375f));
                    else samples[k].r=255;
                }
            }
            depth.SetPixels32(samples);depth.Apply(false,false);
        }
        for(int j=0;j<gas.Length;j++)gas[j].Tick(dt,eye);
        lastClink-=dt;
        burst=Mathf.Max(0,burst-dt*19.711f);
        Shader.SetGlobalVector("_ShotPosition",new Vector4(shot.x,shot.y,shot.z,burst*flare*.923f));
        for(int j=0;j<shells.Length;j++){
            if(shells[j].gameObject.activeSelf){
                var t=shells[j];
                if((shellTime[j]-=dt)<=0){t.gameObject.SetActive(false);continue;}
                if(shellV[j].sqrMagnitude>.00025f){
                    shellV[j]+=dt*Physics.gravity;
                    var delta=shellV[j]*dt;
                    if(Physics.Raycast(t.position,delta.normalized,out var hit,delta.magnitude+.007f,Walls)){
                        Clink(j,hit.point);
                        t.position=hit.point+hit.normal*.009f;shellV[j]=Vector3.Reflect(shellV[j],hit.normal)*.38f;
                        if(shellV[j].sqrMagnitude<.273f){shellV[j]=Vector3.zero;t.rotation=Quaternion.Euler(0,j*37,90);}
                    }else t.position+=delta;
                    bool soaked=field&&WetCase(j,t.position);
                    float grade=field&&t.position.y<.185f?Yard.Grade(t.position.x,t.position.z):0;
                    if(t.position.y<grade+.007f){
                        Clink(j,t.position);
                        t.position=Flat(t.position)+Y*(grade+.006f);
                        if(!soaked&&Mathf.Abs(shellV[j].y)>1.089f)shellV[j]=Vector3.Reflect(shellV[j],Y)*.278f;
                        else {shellV[j]=Vector3.zero;t.rotation=Quaternion.Euler(0,j*38,90);}
                    }
                    else if(shellV[j].sqrMagnitude>.02f)t.Rotate(dt*new Vector3(713,562,834),Space.Self);
                }
            }
            if(chips[j].gameObject.activeSelf){
                if((chipTime[j]-=dt)<=0){chips[j].gameObject.SetActive(false);continue;}
                chipV[j]+=Physics.gravity*dt;chips[j].position+=chipV[j]*dt;
            }
        }
        spray.Tick(dt,right);
        hurt=Mathf.MoveTowards(hurt,0,dt*1.38f);
        comfort=Mathf.Lerp(comfort,edge,Damp(9,dt));
        shroud.color=new Color(.001f,.005f,.007f,fade);shroud.SetFloat("_Impact",Mathf.Max(damage,hurt));shroud.SetFloat("_Edge",comfort);
        screen.gameObject.SetActive(fade>.003f||damage+hurt+comfort>.015f);
    }
}
}
