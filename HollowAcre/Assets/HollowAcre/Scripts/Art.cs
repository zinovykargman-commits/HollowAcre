using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace HollowAcre {
public static class Art {
    public static Material world,polish,flesh,fabric,iron,sky,shadow;
    public static Font bold,mono;
    static readonly Dictionary<string,Material> paints=new Dictionary<string,Material>();
    static readonly Dictionary<string,Mesh> primitives=new Dictionary<string,Mesh>();
    public static readonly int TintID=Shader.PropertyToID("_Tint");
    public static readonly int ColorID=Shader.PropertyToID("_Color");
    public static bool Quest2;
    public const int Walls=1<<8;
    public static Transform Node(string name,Transform parent=null, Vector3 pos=default) {
        var t=new GameObject(name).transform;
        if(parent)t.SetParent(parent,false);
        t.localPosition=pos;return t;
    }
    static readonly Dictionary<string,Color> palette=new Dictionary<string,Color>(512);
    static MaterialPropertyBlock paintBlock;
    public static Color Hex(string html){
        if(palette.TryGetValue(html,out var c))return c;
        if(ColorUtility.TryParseHtmlString(html.Length>0&&html[0]=='#'?html:"#"+html,out c))
            return palette[html]=c;
        return Color.magenta;
    }
    public static Color32 Ink(string hex, float rough=.6f) {
        Color32 x=Hex(hex); x.a=(byte)(rough>1 ? 255:Mathf.Clamp((int)(rough*250),0,250));return x;
    }
    public static Material Material(string name) {
        var sh=Resources.Load<Shader>("Shaders/"+name);
        if(!sh)throw new InvalidOperationException("Missing shader "+name);
        return new Material(sh){name=name,enableInstancing=true};
    }
    static Texture2DArray Maps(string ext,bool linear) {
        Texture2DArray array=null;
        for(int k=0;k<16;k++){
            string asset="Surfaces/"+k.ToString("00")+ext;
            var t=Resources.Load<Texture2D>(asset);
            if(t==null)throw new InvalidDataException(asset);
            if(!array){
                array=new Texture2DArray(t.width,t.height,16,t.format,t.mipmapCount>1,linear){name=ext+" Atlas",filterMode=FilterMode.Trilinear,anisoLevel=2,wrapMode=TextureWrapMode.Repeat};
                array.Apply(false,true);
            }
            Graphics.CopyTexture(t,0,array,k);
            Resources.UnloadAsset(t);
        }
        return array;
    }
    public static void Init(){
        bold=Resources.Load<Font>("Type/BarlowCondensed-Bold");
        mono=Resources.Load<Font>("Type/IBMPlexMono-Medium");
        Quest2=SystemInfo.deviceModel.ToLowerInvariant().Contains("quest 2") || (Application.isMobilePlatform && SystemInfo.systemMemorySize<6400);
        #if ACRE_QA
        Quest2|=System.Environment.GetEnvironmentVariable("ACRE_REDUCED")=="1";
        #endif
        QualitySettings.vSyncCount=0;
        QualitySettings.skinWeights=SkinWeights.FourBones;
        QualitySettings.antiAliasing=Quest2?2:4;
        QualitySettings.anisotropicFiltering=AnisotropicFiltering.Enable;
        Application.targetFrameRate=Application.isMobilePlatform?72:90;
        Shader.SetGlobalTexture("_GroundAlbedo",Maps("D",false));
        Shader.SetGlobalTexture("_GroundNormal",Maps("N",true));
        var tex=Resources.Load<Texture2D>("Art/Noise");
        #if ACRE_QA
        if(!tex){
            tex=new Texture2D(2,2,TextureFormat.RGBA32,true,true);
            tex.LoadImage(File.ReadAllBytes(Path.Combine(Application.dataPath,"../../HollowAcre/Assets/HollowAcre/Resources/Art/Noise.png")));
        }
        #endif
        if(!tex)tex=Texture2D.grayTexture;Debug.Log("HA_TEXTURE "+tex+" "+tex.format);
        Shader.SetGlobalTexture("_Tissue",tex);
        Shader.SetGlobalTexture("_Print",Resources.Load<Texture2D>("Art/Survey"));
        var map=Resources.Load<TextAsset>("Art/Footprint");
        if(map){
            var floor=new Texture2D(1536,1536,TextureFormat.RG16,true,true){
                name="Farm light & spoor atlas",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            floor.SetPixelData(map.bytes,0);
            floor.Apply(true,true);
            Shader.SetGlobalTexture("_Footprint",floor);
            Resources.UnloadAsset(map);
        }else Shader.SetGlobalTexture("_Footprint",Texture2D.whiteTexture);
        Shader.SetGlobalTexture("_Occluders",Texture2D.whiteTexture);
        Shader.SetGlobalVector("_Haze",new Vector4(.025f,.035f,.043f,.0144f));
        Shader.SetGlobalVector("_SunDir",new Vector3(-.39f,.304f,.774f).normalized);
        RenderSettings.skybox=sky=Material("Night");
        RenderSettings.ambientLight=new Color(.18f,.2f,.24f);
        RenderSettings.fog=false;
        world=Material("Field");world.EnableKeyword("ACRE_TERRAIN");
        polish=Material("Field");flesh=Material("Field");flesh.SetFloat("_Style",1f);
        fabric=Material("Field");fabric.SetFloat("_Style",2f);
        var textile=Resources.Load<Texture2D>("Art/Ripstop");
        if(textile){fabric.SetTexture("_Ripstop",textile);fabric.EnableKeyword("ACRE_WEAVE");}
        iron=Material("Field");iron.SetFloat("_Style",3f);
        foreach(var mat in new[]{world,polish,flesh,fabric,iron,sky})mat.SetTexture("_Tissue",tex);
        shadow=Material("Decal");shadow.SetFloat("_Radial",1);shadow.color=new Color(.006f,.01f,.014f,.73f);
    }
    public static void Quiet(Renderer r) {
        r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
        r.reflectionProbeUsage=ReflectionProbeUsage.Off;r.lightProbeUsage=LightProbeUsage.Off;
        
        r.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
    }
    // Never change a skinned renderer's vertex layout after submission.
    // The two distances share their bones and only one skin is drawn.
    public static SkinnedMeshRenderer OtherDetail(SkinnedMeshRenderer close,Mesh mesh){
        Transform t=Node("Distance skin",close.transform.parent,close.transform.localPosition);
        t.localRotation=close.transform.localRotation;t.localScale=close.transform.localScale;
        var result=t.gameObject.AddComponent<SkinnedMeshRenderer>();
        result.enabled=false;result.sharedMesh=mesh;result.sharedMaterial=close.sharedMaterial;
        result.rootBone=close.rootBone;result.bones=close.bones;
        result.localBounds=close.localBounds;result.quality=close.quality;
        Quiet(result);return result;
    }
    public static MeshRenderer Draw(Transform part,Mesh mesh,Material material){
        var mf=part.gameObject.AddComponent<MeshFilter>();mf.sharedMesh=mesh;
        var mr=part.gameObject.AddComponent<MeshRenderer>();mr.sharedMaterial=material;Quiet(mr);return mr;
    }
    public static Mesh Primitive(PrimitiveType shape, string color="a0a0a0",float rough=.56f){
        string k=shape+color+rough.ToString("0.00");
        if(primitives.TryGetValue(k,out Mesh mesh))return mesh;
        var temp=GameObject.CreatePrimitive(shape);temp.SetActive(false);
        mesh=Object.Instantiate(temp.GetComponent<MeshFilter>().sharedMesh);
        Object.Destroy(temp);mesh.name=k;
        var arr=new Color32[mesh.vertexCount];var ink=Ink(color,rough);
        for(int j=0;j<arr.Length;j++)arr[j]=ink;
        mesh.colors32=arr;primitives[k]=mesh;return mesh;
    }
    public static Transform Solid(Transform parent,string name,Vector3 local,Vector3 size,string color,float rough=.6f,PrimitiveType type=PrimitiveType.Cube,Material overrideMat=null) {
        Transform t=Node(name,parent,local);t.localScale=size;
        Draw(t,Primitive(type,color,rough),overrideMat?overrideMat:polish);return t;
    }
    public static Transform Bar(Transform parent,string name, Vector3 a,Vector3 b,float width,string color,float rough=.6f) {
        Transform t=Solid(parent,name,(a+b)*.5f,new Vector3(width,width,(b-a).magnitude),color,rough);t.localRotation=Quaternion.LookRotation((b-a).normalized);return t;
    }
    public static Transform SoftShadow(Transform parent,float w,float l){
        var t=Solid(parent,"Contact",new Vector3(0,.016f,0),new Vector3(w,l,1),"000000",.6f,PrimitiveType.Quad,shadow);
        t.localEulerAngles=new Vector3(90,0,0);return t;
    }
    public static Transform Glow(Transform parent,Vector3 point,Vector2 size,string html,float amount=1){
        string key="G"+html+amount.ToString("0.00");
        if(!paints.TryGetValue(key,out var mat)){
            mat=Material("Flare");mat.SetColor("_Color",Hex(html));mat.SetFloat("_Power",amount);
            paints.Add(key,mat);
        }
        var q=Solid(parent,"Halo",point,new Vector3(size.x,size.y,1),"ffffff",.5f,PrimitiveType.Quad,mat);
        return q;
    }
    public static void Face(Transform t,Vector3 eye){
        if((t.position-eye).sqrMagnitude>.0001f)t.rotation=Quaternion.LookRotation(t.position-eye);
    }
    public static void Paint(Renderer r,Color c,bool emit=false){
        // Renderer.SetPropertyBlock copies its data, so one reusable scratch
        // block serves the main-thread status lights and silhouette tints.
        var p=paintBlock??(paintBlock=new MaterialPropertyBlock());r.GetPropertyBlock(p);
        p.SetColor(emit?ColorID:TintID,c);r.SetPropertyBlock(p);
    }
    public static float Damp(float k,float dt)=>1-Mathf.Exp(-k*dt);
    public static Vector3 Flat(Vector3 v)=>new Vector3(v.x,0,v.z);
    public static float GroundDistance(Vector3 a, Vector3 b) => Flat(a-b).magnitude;
}

public sealed class Model {
    public readonly Dictionary<string,Transform> parts=new Dictionary<string,Transform>();
    public Transform root;
    public SkinnedMeshRenderer skin;
    public Transform this[string key]=>parts[key];
    public bool Has(string key)=>parts.ContainsKey(key);
    public void Parent(string child,string parent){
        parts[child].SetParent(parts[parent],true);
    }
    public void Show(string key,bool visible){
        if (parts.TryGetValue(key,out var t) && t.gameObject.activeSelf!=visible)t.gameObject.SetActive(visible);
    }
    public void Show(bool visible){if(root.gameObject.activeSelf!=visible)root.gameObject.SetActive(visible);}
    public void HideRenderers(bool hide){
        foreach(var r in root.GetComponentsInChildren<Renderer>(true))r.enabled=!hide;
    }
}
public sealed class MeshFile {
    public sealed class Piece {
        public string key;
        public Vector3 center;
        public Mesh mesh;
        public BoneWeight[] weights;
    }
    public readonly List<Piece> pieces=new List<Piece>();
    readonly Dictionary<string,Piece> index=new Dictionary<string,Piece>();
    readonly string[] bones;
    readonly string name;
    static readonly Dictionary<string,MeshFile> cache=new Dictionary<string,MeshFile>();
    public Piece this[string key]=>index[key];
    static Vector3 V(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
    static string S(BinaryReader r)=>Encoding.UTF8.GetString(r.ReadBytes(r.ReadUInt16()));
    public static MeshFile Read(string path){
        if(!cache.TryGetValue(path,out MeshFile bin)){
            #if ACRE_QA
            string raw=Path.GetFullPath(Path.Combine(Application.dataPath,"../../HollowAcre/Assets/HollowAcre/Resources",path+".bytes"));
            if(File.Exists(raw))return cache[path]=new MeshFile(path,File.ReadAllBytes(raw));
            #endif
            var bytes=Resources.Load<TextAsset>(path);
            if(!bytes)throw new FileNotFoundException("Missing asset "+path);
            cache[path]=bin=new MeshFile(path,bytes.bytes); Resources.UnloadAsset(bytes);
        }
        return bin;
    }
    MeshFile(string path,byte[] data){
        name=path;
        using(var r=new BinaryReader(new MemoryStream(data))){
            if(Encoding.ASCII.GetString(r.ReadBytes(4))!="HAC2")throw new InvalidDataException(path);
            int parts=r.ReadInt32(),nb=r.ReadInt32();
            bones=new string[nb];
            for(int n=0;n<nb;n++)bones[n]=S(r);
            for(int x=0;x<parts;x++){
                Piece part=new Piece{key=S(r),center=V(r)};
                int n=r.ReadInt32(),idx=r.ReadInt32();pieces.Add(part);index[part.key]=part;
                if(n==0)continue;
                var vs=new Vector3[n];var ns=new Vector3[n];var uv=new Vector2[n];var colors=new Color32[n];var tris=new int[idx];
                if(nb>0)part.weights=new BoneWeight[n];
                for(int j=0;j<n;j++){
                    vs[j]=V(r);ns[j]=V(r);uv[j]=new Vector2(r.ReadSingle(),r.ReadSingle());
                    colors[j]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
                    if(nb>0){
                        part.weights[j]=new BoneWeight{
                            boneIndex0=r.ReadByte(),boneIndex1=r.ReadByte(),boneIndex2=r.ReadByte(),boneIndex3=r.ReadByte(),
                            weight0=r.ReadSingle(),weight1=r.ReadSingle(),weight2=r.ReadSingle(),weight3=r.ReadSingle()};
                    }
                }
                for(int j=0;j<idx;j++)tris[j]=r.ReadInt32();
                var m=part.mesh=new Mesh{name=path+" "+part.key};
                if(n>65534)m.indexFormat=IndexFormat.UInt32;
                m.SetVertices(vs);m.SetNormals(ns);m.SetUVs(0,uv);m.SetColors(colors);m.SetTriangles(tris,0);
                if(nb>0)m.boneWeights=part.weights;
                // Keep rest-space coordinates on both 3199 skin LODs. The
                // same point stays registered through deformation and falls.
                if(path=="Art/Specimen"||path=="Art/WorldSpecimen"){
                    for(int j=0;j<n;j++)vs[j]+=part.center;
                    m.SetUVs(1,vs);
                }
                m.RecalculateBounds();
            }
            if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException(path+" trailing data");
        }
        foreach(var part in pieces){
            if(part.mesh==null||bones.Length==0)continue;
            var bind=new Matrix4x4[bones.Length];
            for(int j=0;j<bones.Length;j++)bind[j]=Matrix4x4.Translate(part.center-index[bones[j]].center);
            part.mesh.bindposes=bind;
        }
    }
    public Model Spawn(Transform parent,Material mat,bool noSkin=false) {
        Model model=new Model{root=Art.Node(name,parent)};
        foreach(Piece p in pieces)model.parts[p.key]=Art.Node(p.key,model.root,p.center);
        foreach(Piece p in pieces){
            if(p.mesh==null)continue;
            var t=model[p.key];
            if(bones.Length>0&&!noSkin) {
                var sk=t.gameObject.AddComponent<SkinnedMeshRenderer>();sk.sharedMesh=p.mesh;sk.sharedMaterial=mat;
                sk.rootBone=model.root;sk.bones=bones.Select(b=>model[b]).ToArray();
                sk.localBounds=new Bounds(new Vector3(0,1.35f,0),new Vector3(4.6f,4.2f,5f));
                sk.quality=SkinQuality.Bone4;sk.updateWhenOffscreen=false;Art.Quiet(sk);model.skin=sk;
            } else Art.Draw(t,p.mesh,mat);
        }
        return model;
    }
}
}


