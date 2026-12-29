using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using System.IO;
namespace HollowAcre.EditorTools {
internal static class Insignia {
    const int N=512;
    static readonly Vector2[] vertices={
        new Vector2(-.46f,-.35f),new Vector2(0,.45f),new Vector2(.46f,-.35f),
        new Vector2(-.13f,-.35f),new Vector2(.13f,-.35f),new Vector2(-.21f,-.087f),new Vector2(.21f,-.087f),
        new Vector2(0,-.27f),new Vector2(0,.089f),new Vector2(-.184f,-.24f),new Vector2(.184f,-.24f)
    };
    static float Bar(Vector2 p,int a,int b,float w){
        Vector2 s=vertices[a],d=vertices[b]-s;
        float k=Vector2.Dot(p-s,d)/d.sqrMagnitude;
        float v=Vector2.Distance(p,s+d*Mathf.Clamp01(k));
        return Mathf.Clamp01(.5f+(w*.5f-v)*N*.43f);
    }
    static Texture2D Logo(int part){
        const string folder="Assets/HollowAcre/Editor";
        string path=folder+"/Hollow"+part+".png";
        if(!File.Exists(path)){
            var image=new Texture2D(N,N,TextureFormat.RGBA32,false);
            var data=new Color32[N*N];
            for(int y=0;y<N;y++)for(int x=0;x<N;x++){
                Vector2 uv=new Vector2((x+.5f)/N-.5f,(y+.5f)/N-.5f);
                Vector2 p=uv/(part==0?.72f:.488f)+Vector2.up*.028f;
                var baseColor=Color.Lerp(new Color32(8,18,22,255),new Color32(26,56,57,255),Mathf.Clamp01(1-uv.sqrMagnitude*3.67f+uv.y*.482f));
                float outer=Mathf.Max(Mathf.Max(Bar(p,0,1,.093f),Bar(p,1,2,.093f)),Mathf.Max(Bar(p,0,3,.093f),Bar(p,2,4,.093f)));
                float a=Mathf.Max(outer,Bar(p,5,6,.063f));
                float b=Mathf.Max(Bar(p,7,8,.059f),Mathf.Max(Bar(p,9,8,.043f),Bar(p,8,10,.043f)));
                Color line=Color.Lerp(new Color32(120,209,193,255),new Color32(186,251,223,255),p.y+.43f);
                Color accent=Color.Lerp(new Color32(243,118,50,255),new Color32(255,206,117,255),1+p.y*3.7f);
                var c=part==1?baseColor:part==2?Color.Lerp(line,accent,b):Color.Lerp(Color.Lerp(baseColor,line,a),accent,b);
                if(part==2)c.a=Mathf.Max(a,b);
                data[y*N+x]=c;
            }
            image.SetPixels32(data);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(image);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var import=(TextureImporter)AssetImporter.GetAtPath(path);
            import.mipmapEnabled=false;import.alphaIsTransparency=part==2;import.textureCompression=TextureImporterCompression.Uncompressed;
            import.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    public static void Configure(){
        var full=Logo(0);var background=Logo(1);var mark=Logo(2);
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{full},IconKind.Application);
        var android=NamedBuildTarget.Android;
        foreach(var kind in PlayerSettings.GetSupportedIconKinds(android)){
            var slots=PlayerSettings.GetPlatformIcons(android,kind);
            foreach(var v in slots){
                var tex=new Texture2D[v.maxLayerCount];
                if(tex.Length>1){tex[0]=background;tex[1]=mark;}else tex[0]=full;
                v.SetTextures(tex);
            }
            PlayerSettings.SetPlatformIcons(android,kind,slots);
        }
    }
}
}
