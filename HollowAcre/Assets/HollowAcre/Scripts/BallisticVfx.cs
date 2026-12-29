using UnityEngine;
using System.Collections.Generic;
using static HollowAcre.Art;
using static UnityEngine.Mathf;
namespace HollowAcre {
// The open throat, rim and primer use the same lathe as the unfired ejecta.
// These are purely visual props. All measurements are local render units.
public static class Brass {
    static readonly Mesh[] models=new Mesh[4];
    public static Mesh Get(bool longgun,bool live){
        int index=(longgun?2:0)+(live?1:0);
        var result=models[index];if(result)return result;
        const int N=10;
        var v=new List<Vector3>();var c=new List<Color32>();var faces=new List<int>();
        float l=longgun?.021f:.0098f;
        void Ring(float y,float radius,string color){
            int offset=v.Count;
            for(int i=0;i<N;i++){
                float f=i*(2*PI/N);
                v.Add(new Vector3(radius*Cos(f)*.001f,y,radius*Sin(f)*.001f));c.Add(Ink(color,.263f));
                if(offset==0)continue;
                int a=offset+i,b=offset+(i+1)%N;
                faces.Add(a-N);faces.Add(a);faces.Add(b-N);
                faces.Add(b-N);faces.Add(a);faces.Add(b);
            }
        }
        Ring(-l,.01f,"584226");Ring(-l,2.12f,"b68747");Ring(-l,2.58f,"58411f");
        Ring(-l,4.69f,"eac284");Ring(-l+.0011f,4.9f,"b48443");
        Ring(-l+.0013f,4.16f,"56371e");Ring(-l+.0021f,4.12f,"7c5323");
        Ring(-l+.0027f,4.81f,"cc9f5e");
        if(longgun){Ring(l-.0081f,4.46f,"c49251");Ring(l-.005f,3.31f,"9a7132");}
        float end=longgun?3.28f:4.65f;
        Ring(l-.0005f,end,"cf9e58");Ring(l,end,"f3d999");Ring(l,end-.46f,"755532");
        if(live){
            Ring(l+.0003f,end-.48f,"8c4422");
            Ring(l+(longgun?.008f:.0043f),end-.95f,"c77c49");
            Ring(l+(longgun?.013f:.0067f),longgun?.67f:2.64f,"df995d");
            Ring(l+(longgun?.014f:.0074f),.02f,"9d562f");
        }else{
            Ring(l-.0011f,end-.54f,"392614");Ring(l-.005f,.02f,"0a0908");
        }
        result=models[index]=new Mesh{name=live?"Ejected round":"Spent brass"};
        result.SetVertices(v);result.SetColors(c);result.SetTriangles(faces,0);
        result.RecalculateNormals();result.UploadMeshData(true);
        return result;
    }
}
public sealed class MuzzlePulse {
    static readonly int Flight=Shader.PropertyToID("_Flight");
    readonly Transform jet,halo;
    readonly Renderer light;
    readonly MaterialPropertyBlock p=new MaterialPropertyBlock();
    static Mesh shape;
    static Material gas;
    float t,scale,depth,power;
    bool active;
    public bool Live=>active;
    public MuzzlePulse(Transform parent){
        if(!shape)shape=Plume();
        if(!gas)gas=Art.Material("Powder");
        jet=Node("Muzzle discharge",parent);
        light=Draw(jet,shape,gas);
        halo=Glow(parent,Vector3.zero,Vector2.one*.33f,"ffab58",1.992f);
        Clear();
    }
    public void Clear(){jet.gameObject.SetActive(false);halo.gameObject.SetActive(false);active=false;}
    public void Start(Vector3 at,Vector3 axis,bool large){
        t=0;active=true;
        float gap=Physics.Raycast(at,axis,out var hit,.42f,Walls,QueryTriggerInteraction.Ignore)?hit.distance:.42f;
        scale=(large?1:.71f)*Random.Range(.84f,1.116f);power=Random.Range(2.02f,3.28f);
        depth=Min(1,gap/(.225f*scale));
        jet.SetPositionAndRotation(at,Quaternion.LookRotation(axis)*Quaternion.Euler(0,0,Random.Range(0,360)));
        halo.position=at+axis*Min(.039f,gap*.5f);
        halo.gameObject.SetActive(true);jet.gameObject.SetActive(true);
    }
    public void Tick(float dt,Vector3 eye){
        if(!active)return;
        if(t>.324f){Clear();return;}
        p.SetVector(Flight,new Vector4(t,scale,power,depth));light.SetPropertyBlock(p);
        if(t<.052f){
            Face(halo,eye);
            halo.localScale=Vector3.one*(scale*.366f*Clamp01(1-t*18.55f));
        }else if(halo.gameObject.activeSelf)halo.gameObject.SetActive(false);
        t+=dt;
    }
    static Mesh Plume(){
        const int N=9;
        var verts=new List<Vector3>();var ink=new List<Color32>();var uv=new List<Vector2>();var tris=new List<int>();
        void Flute(int which,float angle,float length,float spread,float radius,bool haze){
            var side=new Vector3(Cos(angle),Sin(angle),0);
            var axis=Vector3.forward;
            for(int j=0;j<7;j++){
                float u=j/6f;
                var center=axis*(length*u)+side*(spread*u+.0029f*Sin(5.82f*u+angle)*u);
                float width=radius*(.06f+Pow(Max(0,Sin(PI*Pow(u,.707f))),.705f));
                int start=verts.Count;
                for(int i=0;i<N;i++){
                    float phi=i*(PI*2/N);
                    var radial=new Vector3(Cos(phi),Sin(phi),0);
                    float wave=Sin(3*phi+angle*which+u*5.76f);
                    verts.Add(center+radial*(width*(1+.24f*wave)) +axis*(u*.012f*wave));
                    var value=Color.Lerp(new Color(1,.963f,.721f),new Color(1,.197f,.021f),Clamp01(u*1.64f));
                    value.a=haze?Max(0,Sin(PI*u))*(.57f+.37f*wave):Pow(1-u,1.173f);
                    ink.Add(value);uv.Add(new Vector2(u,haze?1:0));
                    if(j==0)continue;
                    int a=start+i,b=start+(i+1)%N;
                    tris.Add(a-N);tris.Add(b-N);tris.Add(a);tris.Add(a);tris.Add(b-N);tris.Add(b);
                }
            }
        }
        Flute(1,1.761f,.196f,.001f,.028f,false);
        for(int j=0;j<4;j++)Flute(j+3,j*1.57f,.048f+.041f*(j%2),.064f+.008f*j,.014f,false);
        Flute(7,2.124f,.153f,.007f,.034f,true);
        var mesh=new Mesh{name="Muzzle gas"};
        mesh.SetVertices(verts);mesh.SetColors(ink);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);
        mesh.bounds=new Bounds(Vector3.forward*.086f,Vector3.one*.64f);
        mesh.UploadMeshData(true);return mesh;
    }
}
}
