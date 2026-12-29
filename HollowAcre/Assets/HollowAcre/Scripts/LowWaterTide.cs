using System;
using System.IO;
using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
public sealed partial class LowWater {
    // Each capture cell is a real, enclosed room or covered gallery.
    // Local cameras are an authoring tool only; at runtime a single slab
    // per room projects its baked radiance into both eyes independently.
    struct Catchment {
        internal readonly Vector3 a,b,origin;
        internal readonly float weight;
        internal Catchment(float x0,float z0,float x1,float z1,float h,float x,float z,float multiplier=1){
            a=P(x0,-.017f,z0); b=P(x1,h,z1);origin=P(x,.51f,z);weight=multiplier;
        }
    }
    static readonly Catchment[] drains={
        new Catchment(-7,-23,7,-16,4.3f,.52f,-20.1f),
        new Catchment(-20,-16,-8,-10,3.73f,-14.5f,-12.9f),
        new Catchment(-8,-16,8,-10,3.73f,-.54f,-13.4f),
        new Catchment(8,-16,20,-10,3.73f,14.7f,-13.27f),
        new Catchment(-9,-10,9,12,9.58f,.15f,.67f,1.24f),
        new Catchment(-22,-10,-9,12,4.45f,-14.5f,2.1f,1.06f),
        new Catchment(9,-10,22,12,4.66f,14.1f,-.25f,1.08f),
        new Catchment(-22,12,-8,25,4.04f,-15.5f,19.9f),
        new Catchment(-8,12,8,25,5.8f,.56f,17.3f),
        new Catchment(8,12,22,25,5.12f,14.38f,19.8f,1.09f)
    };
    static readonly int clockId=Shader.PropertyToID("_WaterClock"),rA=Shader.PropertyToID("_WaterRingA"),
        rB=Shader.PropertyToID("_WaterRingB"),rC=Shader.PropertyToID("_WaterRingC");
    const int probeWidth=128;
    const int sourceMark=0x57524c42;
    Transform water,spindle;
    static readonly int phaseId=Shader.PropertyToID("_SpindlePhase");
    void ReflectVanes(){
        // Derive the seven-lobe profile from this frame's actual spindle.
        // The physical blades sweep an arc centred roughly .24 rad per vane.
        var spoke=spindle.right;
        float phase=7*(Mathf.Atan2(spoke.y,spoke.x)+.238f);
        Shader.SetGlobalVector(phaseId,new Vector4(Mathf.Cos(phase),Mathf.Sin(phase),0,0));
    }
    float level,stepLength,flowTime;
    Texture2D stationBed;
    Vector3 previousFoot;
    int next;
    readonly Vector3[] origins=new Vector3[3];
    readonly float[] ages=new float[3],levels=new float[3];
    public float WaterHeight=>level;
    // Sample the same world-space waves as LowWater.shader. Footstep queries
    // take XZ from the contact point and use the physical deck, not foot Y.
    public float SurfaceAt(Vector3 point){
        float a=point.x*.72f+point.z*.532f-flowTime*(.0238f*19);
        float b=point.x*.25f-point.z*1.13f+flowTime*(.0161f*31);
        return level+(.00245f*Mathf.Sin(a)+.00192f*Mathf.Sin(b))*Mathf.InverseLerp(.003f,.122f,level);
    }
    public float DepthAt(Vector3 point){
        if(level<.006f||Overlap(point,point,.001f)==0)return 0f;
        float depth=SurfaceAt(point)-Grade(point.x,point.z);
        return depth>.006f?depth:0f;
    }
    partial void WakeAt(Vector3 pos,float force){
        if(force<.01f||level<.014f)return;
        origins[next]=pos;ages[next]=0;levels[next]=Mathf.Min(1.55f,force);
        next=(next+1)%3;
    }
    Vector4 Ring(int k,float dt){
        float age=ages[k]+=dt;
        float gain=levels[k]*Mathf.Clamp01(1-age*1.02f);
        return new Vector4(origins[k].x,origins[k].z,.035f+age*1.28f,gain);
    }
    partial void Tide(Vector3 eye,float clock,float dt,int pumpMask,bool blackout,bool restart){
        var baseHeight=pumpMask==0?.122f:(pumpMask&3)==3?.003f:.057f;
        if(restart){
            level=baseHeight;previousFoot=Flat(eye);
            for(int k=0;k<3;k++){ages[k]=9;levels[k]=0;}
            stepLength=.08f;
        }
        if(water==null)return;
        level=Mathf.MoveTowards(level,baseHeight,dt*.021f);
        float pace=GroundDistance(eye,previousFoot);
        if(pace>.002f){
            if(pace<.73f)stepLength+=pace;
            var now=Flat(eye);
            if(stepLength>.616f){
                stepLength=0;
                var lateral=Vector3.Cross(Y,(now-previousFoot).normalized);
                Wake(now+lateral*((next&1)==0?.142f:-.142f),.78f);
            }
            previousFoot=now;
        }
        flowTime+=dt;
        water.localPosition=Y*level;
        float high=Mathf.InverseLerp(.003f,.122f,level);
        Shader.SetGlobalVector(clockId,new Vector4(flowTime*.0161f,flowTime*-.0238f,high,Mathf.InverseLerp(.003f,.034f,level)));
        Shader.SetGlobalVector(rA,Ring(0,dt));Shader.SetGlobalVector(rB,Ring(1,dt));Shader.SetGlobalVector(rC,Ring(2,dt));
    }
    static Texture2D Current(){
        // Deterministic periodic height samples. Sobel-like derivatives of a
        // continuous Fourier field keep both normals and mip edges tileable.
        const int width=128;
        var current=new Texture2D(width,width,TextureFormat.RGBA32,true,true){
            name="Return eddies",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=2};
        float[] wave=new float[width*width],sheet=new float[width*width];
        float[] s=new float[width];for(int i=0;i<width;i++)s[i]=Mathf.Sin(i*(2*Mathf.PI/width));
        var seed=new System.Random(6803);
        for(int k=0;k<38;k++){
            int a=seed.Next(-12,14),b=seed.Next(-18,19),offset=seed.Next(0,width);
            if(a==0&&b==0)continue;
            if(k<10){a=seed.Next(-5,5);b=seed.Next(-5,5);}
            float p=1/Mathf.Sqrt(1+a*a+b*b);
            for(int y=0;y<width;y++)for(int x=0;x<width;x++){
                int at=x+y*width;float u=s[(a*x+b*y+offset)&127];wave[at]+=u*p;
                if(k<10)sheet[at]+=u*.107f;
            }
        }
        var pixels=new Color32[width*width];
        for(int y=0;y<width;y++)for(int x=0;x<width;x++){
            int k=x+y*width;
            float a=wave[((x+1)&127)+y*width]-wave[((x+127)&127)+y*width];
            float b=wave[x+((y+1)&127)*width]-wave[x+((y+127)&127)*width];
            pixels[k]=new Color(.5f+.523f*a,.5f+.421f*b,.5f+.226f*wave[k],.47f+sheet[k]);
        }
        current.SetPixels32(pixels);current.Apply(true,true);return current;
    }
    static byte[] CaptureFile(string name){
        #if ACRE_QA
        string folder=Environment.GetEnvironmentVariable("ACRE_ART");
        if(!string.IsNullOrEmpty(folder)&&File.Exists(Path.Combine(folder,name+".bytes")))
            return File.ReadAllBytes(Path.Combine(folder,name+".bytes"));
        #endif
        var asset=Resources.Load<TextAsset>("Art/"+name);
        if(!asset)return null;
        var data=asset.bytes;Resources.UnloadAsset(asset);return data;
    }
    static Cubemap Fetch(byte[] file,int k){
        if(file==null)return null;
        int n=probeWidth*probeWidth*4;
        if(file.Length!=12+drains.Length*6*n||BitConverter.ToInt32(file,0)!=sourceMark
           ||BitConverter.ToInt32(file,4)!=probeWidth||BitConverter.ToInt32(file,8)!=drains.Length)return null;
        var radiance=new Cubemap(probeWidth,TextureFormat.RGBA32,true){
            name="Station six / "+k,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp};
        for(int side=0;side<6;side++)radiance.SetPixelData(file,0,(CubemapFace)side,12+(6*k+side)*n);
        radiance.Apply(true,true);return radiance;
    }
    void BindSilt(){
        var bytes=CaptureFile("LowWaterSilt");
        const int width=1024;
        bool valid=bytes!=null&&bytes.Length==width*width*2;
        int n=valid?width:1;
        var map=stationBed=new Texture2D(n,n,TextureFormat.RG16,true,true){
            name="Intake silt and contact",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
        map.SetPixelData(valid?bytes:new byte[]{255,0},0);map.Apply(true,true);
        Material uncharted=null;
        foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>(true)){
            var mat=renderer.sharedMaterial;
            if(!mat||!mat.IsKeywordEnabled("ACRE_TERRAIN"))continue;
            if(mat==Art.world){
                if(!uncharted)uncharted=new Material(Art.world){name="Cinder Vale / construction"};
                renderer.sharedMaterial=mat=uncharted;
            }
            mat.SetTexture("_Footprint",map);
        }
        #if ACRE_QA
        Debug.Log("LOW_SILT "+n);
        #endif
    }
    static Mesh FloodGrid(Vector3 cell){
        // All edges are sampled in whole metres. Adjacent grates share every
        // animated edge vertex, including the two return galleries.
        int w=Mathf.RoundToInt(cell.x),d=Mathf.RoundToInt(cell.z);
        var vertices=new Vector3[(w+1)*(d+1)];
        var triangles=new int[w*d*6];
        int k=0;
        for(int j=0;j<=d;j++)for(int i=0;i<=w;i++){
            int a=j*(w+1)+i;
            vertices[a]=P(i/(float)w-.5f,0,j/(float)d-.5f);
            if(i==w||j==d)continue;
            int b=a+w+1;
            triangles[k++]=a;triangles[k++]=b;triangles[k++]=b+1;
            triangles[k++]=a;triangles[k++]=b+1;triangles[k++]=a+1;
        }
        var mesh=new Mesh{name="Horizontal flood cell"};
        mesh.vertices=vertices;mesh.triangles=triangles;
        mesh.bounds=new Bounds(Vector3.zero,P(1,.04f,1));mesh.UploadMeshData(true);
        return mesh;
    }
    partial void FinishSurface(){
        BindSilt();
        water=Node("Return water",root);
        var field=Current();var probes=CaptureFile("LowWaterSky");
        int found=0;
        for(int i=0;i<drains.Length;i++){
            var m=Art.Material("LowWater");
            var cell=drains[i];var box=cell.b-cell.a;
            var center=Flat((cell.a+cell.b)*.5f);
            var panel=Node("Remnant / "+i,water,center);
            panel.localScale=P(box.x,1,box.z);
            m.SetTexture("_FlowMap",field);m.SetTexture("_StationBed",stationBed);m.SetFloat("_StationMix",1);
            m.SetVector("_BoxMin",cell.a);m.SetVector("_BoxMax",cell.b);
            if(i==4)m.SetVector("_Scupper",new Vector4(-2.173f,-1.553f,2.173f,1.058f));
            if(i==5||i==6){
                Vector3 point=Strainer(i-5);
                m.SetVector("_Scupper",new Vector4(point.x,point.z,point.x,point.z));
            }
            var o=cell.origin;
            m.SetVector("_Source",new Vector4(o.x,o.y,o.z,1.153f*cell.weight));
            m.SetColor("_Under",new Color(.065f,.103f,.092f,1));
            m.SetVector("_Response",new Vector4(.068f,.894f,.499f,1));
            // These three catchments have sight of the glazed fan through
            // the south doors. Project the ray back into its rotor plane.
            Vector3 axis=spindle.position-o;
            if(Mathf.Abs(o.x)<6&&axis.z>0){
                float depth=cell.b.z-o.z;
                m.SetVector("_FanPlane",new Vector4(-axis.x,-axis.y,axis.z/depth,depth-.006f));
            }
            var prism=Fetch(probes,i);
            if(prism){m.SetTexture("_Basin",prism);found++;}
            Draw(panel,FloodGrid(box),m);
        }
        level=.122f;water.localPosition=Y*level;
        #if ACRE_QA
        Debug.Log($"HA_LOW_WATER {found}/{drains.Length} cells");
        #endif
    }
}
}
