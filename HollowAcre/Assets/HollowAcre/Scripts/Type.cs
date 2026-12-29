using System;
using System.Collections.Generic;
using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
public static class Letter {
    public const string Amber="ffaf59",Mint="87e7d6",White="f3f2df",Grey="a2b8bd",Red="ff6c56";
    static readonly Dictionary<Font,Material> atlas=new Dictionary<Font,Material>();
    static readonly Dictionary<Font,Material> glass=new Dictionary<Font,Material>();
    static readonly Dictionary<int,Material> panels=new Dictionary<int,Material>();
    public static void Glass(Transform t,int order){
        var r=t.GetComponent<Renderer>();if(!r)return;
        if(!panels.TryGetValue(order,out var m)){m=Art.Material("Glass");m.renderQueue=3300+order;panels[order]=m;}
        r.sharedMaterial=m;
    }
    public static void OverlayText(TextMesh label){
        var f=label.font;
        if(!glass.TryGetValue(f,out var m)){
            m=Art.Material("Type");m.renderQueue=3380;m.SetFloat("_ZTest",8);glass[f]=m;Sync(f);
        }
        label.GetComponent<Renderer>().sharedMaterial=m;
    }
    static void Sync(Font font){
        if(font&&font.material&&atlas.TryGetValue(font,out var m))m.mainTexture=font.material.mainTexture;
        if(font&&font.material&&glass.TryGetValue(font,out var g))g.mainTexture=font.material.mainTexture;
    }
    public static TextMesh Label(Transform parent,string s,Vector3 pos,float height,string html=White,bool heavy=false,TextAnchor anchor=TextAnchor.MiddleCenter,float yaw=0){
        var t=Art.Node("Type",parent,pos);t.localEulerAngles=new Vector3(0,yaw,0);
        var f=heavy?Art.bold:Art.mono;
        if(!f)f=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if(!atlas.TryGetValue(f,out var m)){
            if(atlas.Count==0)Font.textureRebuilt+=Sync;
            m=Art.Material("Type");atlas[f]=m;Sync(f);
        }
        var a=t.gameObject.AddComponent<TextMesh>();
        a.font=f;a.fontSize=heavy?102:68;a.characterSize=height*(heavy?14.25f:14f)/a.fontSize;
        a.anchor=anchor;a.alignment=(int)anchor%3==0?TextAlignment.Left:((int)anchor%3==2?TextAlignment.Right:TextAlignment.Center);
        a.richText=false;a.lineSpacing=.88f;a.color=Hex(html);a.text=s;
        var r=a.GetComponent<MeshRenderer>();r.sharedMaterial=m;Quiet(r);Sync(f);return a;
    }
    public static void Change(TextMesh tx,string value){if(tx &&tx.text!=value)tx.text=value;}
    public static Transform Sign(Transform parent,Vector3 pos,float yaw,float width,float height,string txt,string color=White,string panel="16282c",float ratio=.48f){
        var t=Node("Sign "+txt,parent,pos);t.localEulerAngles=new Vector3(0,yaw,0);
        Solid(t,"Frame",Vector3.zero,new Vector3(width,height,.045f),"343d3e");
        Solid(t,"Enamel",new Vector3(0,0,-.026f),new Vector3(width-.036f,height-.038f,.011f),panel,1.1f);
        Solid(t,"Band",new Vector3(-width*.5f+.038f,0,-.035f),new Vector3(.022f,height-.055f,.008f),color,1.1f);
        Label(t,txt,new Vector3(.012f,0,-.04f),Mathf.Min(height*ratio,width*1.3f/Mathf.Max(1,txt.Length)),color,true);
        return t;
    }
}
public static class EntryPoint {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void Init(){
        Art.Init();
        var go=new GameObject("Hollow Acre");
        #if ACRE_QA
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-gallery")>=0){go.AddComponent<Review>();return;}
        #endif
        go.AddComponent<Operation>();
    }
}
}
