using System.Collections.Generic;
using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
// Bands are wound on the tube in metres. Load each mesh once for all four
// operators. A recessed striking head is revealed as the overcap comes off.
sealed class FuseView {
    static Mesh tube,cap,strap;
    static Material sparks;
    public readonly Transform root,closure,bracket;
    readonly Transform glow,smoke;
    readonly Mesh plume;
    readonly AudioSource audio;
    readonly List<Vector3> pos=new List<Vector3>(240);
    readonly List<Vector4> uv=new List<Vector4>(240);
    readonly List<Color32> cols=new List<Color32>(240);
    readonly List<int> tris=new List<int>(360);
    readonly Vector3[] path=new Vector3[40];
    int last=-1;
    float liveSince=-100;
    public Vector3 point;
    public float power;
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    static Mesh Shape(int which){
        var verts=new List<Vector3>();var colors=new List<Color32>();var faces=new List<int>();
        const int sides=28;
        void Ring(float y1,float y2,float r,float r2,string ink,float rough=.48f,float flute=0){
            int k=verts.Count;
            for(int i=0;i<sides;i++){
                float t=i*PI*2/sides;
                float offset=i%2==0?0:flute;
                Vector3 radial=new Vector3(Cos(t),0,Sin(t));
                verts.Add(radial*(r+offset)+Y*y1);verts.Add(radial*(r2+offset)+Y*y2);
                var color=Ink(ink,rough);
                colors.Add(color);colors.Add(color);
                int a=k+i*2,b=k+(i+1)%sides*2;
                faces.Add(a);faces.Add(a+1);faces.Add(b);faces.Add(b);faces.Add(a+1);faces.Add(b+1);
            }
        }
        if(which==0){
            Ring(-.139f,-.138f,0,.0176f,"242729"); Ring(-.138f,-.134f,.0176f,.021f,"36393a");
            Ring(-.134f,-.127f,.021f,.021f,"232426");Ring(-.127f,-.124f,.021f,.019f,"555143");
            Ring(-.124f,.107f,.019f,.019f,"bb3121",.59f);
            for(int i=0;i<15;i++){
                float y=-.117f+i*.0093f;
                Ring(y,y+.002f,.0196f,.0196f,"66281f",.62f);Ring(y+.002f,y+.0034f,.0196f,.019f,"d04a35");
            }
            Ring(.034f,.081f,.0192f,.0192f,"c5bdaa",.66f);
            Ring(.04f,.043f,.0194f,.0194f,"361f17");Ring(.074f,.076f,.0194f,.0194f,"371a11");
            for(int i=0;i<5;i++)Ring(.046f+.005f*i,.048f+.005f*i,.01943f,.01943f,i==2?"a54331":"736658");
            Ring(.09f,.098f,.01964f,.01964f,"f18b41",1.1f);
            Ring(.106f,.116f,.0204f,.0204f,"403733",.29f);
            Ring(.116f,.121f,.0204f,.0155f,"92654c",.4f);
            Ring(.121f,.124f,.0155f,.0135f,"473e31");Ring(.124f,.1241f,.0135f,0,"c7b08c");
        }else if(which==1){
            Ring(.101f,.104f,.0188f,.0217f,"393934");
            Ring(.104f,.129f,.0212f,.0212f,"db5d20",.54f,.0012f);
            Ring(.129f,.133f,.0222f,.0191f,"e57533");
            Ring(.133f,.1332f,.0191f,.015f,"572f1a");Ring(.1332f,.1334f,.015f,0,"e8a45d",.91f);
        }else{
            Ring(-.087f,-.079f,.02f,.024f,"38352d");
            Ring(-.079f,-.029f,.024f,.024f,"272c25",.88f,.0011f);
            Ring(-.029f,-.022f,.024f,.021f,"393e34");
            Ring(-.074f,-.072f,.0254f,.0254f,"6b6652");Ring(-.037f,-.035f,.0254f,.0254f,"756b54");
        }
        var m=new Mesh{name="Rescue pyrotechnics"};m.SetVertices(verts);m.SetColors(colors);m.SetTriangles(faces,0);m.RecalculateNormals();m.RecalculateBounds();return m;
    }
    public FuseView(Transform parent,AudioClip hiss){
        if(!tube){tube=Shape(0);cap=Shape(1);strap=Shape(2);sparks=Art.Material("FuseSmoke");}
        root=Node("Marine flare",parent);Draw(root,tube,polish);
        closure=Node("Safety cap",root);Draw(closure,cap,polish);
        bracket=Node("Retainer",parent);Draw(bracket,strap,fabric);
        glow=Glow(root,Y*.129f,Vector2.one*.077f,"ff642d",.55f);
        smoke=Node("Drifting trail",parent);
        plume=new Mesh{name="Flare sparks and smoke"};plume.MarkDynamic();Draw(smoke,plume,sparks);
        audio=Node("Flare fizz",parent).gameObject.AddComponent<AudioSource>();
        audio.playOnAwake=false;audio.dopplerLevel=0;audio.clip=hiss;audio.volume=.76f;
        audio.spatialBlend=1;audio.rolloffMode=AudioRolloffMode.Linear;audio.minDistance=1.6f;audio.maxDistance=15;audio.priority=87;
        Hide();
    }
    public void Hide(){
        root.gameObject.SetActive(false);bracket.gameObject.SetActive(false);smoke.gameObject.SetActive(false);
        if(audio.isPlaying)audio.Stop();
        last=-1;liveSince=-100;power=0;
    }
    static float Hash(float f)=>Repeat(Sin(f*73.7f+16.31f)*7298.233f,1);
    void Plane(Vector3 p,Vector3 a,Vector3 b,Color32 c,int mode,float seed=0){
        int k=pos.Count;
        pos.Add(p-a-b);pos.Add(p-a+b);pos.Add(p+a+b);pos.Add(p+a-b);
        uv.Add(new Vector4(-1,-1,mode,seed));uv.Add(new Vector4(-1,1,mode,seed));
        uv.Add(new Vector4(1,1,mode,seed));uv.Add(new Vector4(1,-1,mode,seed));
        cols.Add(c);cols.Add(c);cols.Add(c);cols.Add(c);
        tris.Add(k);tris.Add(k+1);tris.Add(k+2);tris.Add(k);tris.Add(k+2);tris.Add(k+3);
    }
    Vector3 Trail(float age){
        float a=Min(last,age*32);
        int k=FloorToInt(a);
        return Vector3.Lerp(path[(last-k)%40],path[Max(0,last-k-1)%40],a-k);
    }
    void Particles(float t,Vector3 eye,Vector3 axis,float floor,bool indoor){
        int tick=FloorToInt(t*32);
        if(last<0||tick<last||tick-last>=40){last=tick;for(int i=0;i<40;i++)path[i]=point;}
        while(last<tick)path[(++last)%40]=point;
        if(!smoke.gameObject.activeSelf)smoke.gameObject.SetActive(true);
        Vector3 n=(eye-point).normalized;
        Vector3 right=Vector3.Cross(n,Abs(n.y)>.94f?Z:Y).normalized,up=Vector3.Cross(right,n);
        pos.Clear();uv.Clear();cols.Clear();tris.Clear();
        float swell=Min(1,t*6+.18f);
        Vector3 wind=indoor?new Vector3(.11f,.66f,-.09f):new Vector3(.39f,.58f,.13f);
        int count=Quest2?8:13;
        for(int i=count-1;i>=0;i--){
            float a=Repeat(t+i*1.142f/count,1.142f);
            if(a>t)continue;
            float k=a/1.142f;
            float r=.031f+.216f*k;
            var spot=Trail(a)+wind*a+axis*(.068f*Min(1,a*7))+new Vector3(Sin(t*3.58f-i)*a*.067f,0,Cos(t*2+i)*a*.039f);
            float cover=Clamp01(((eye-spot).magnitude-.185f)*3.22f);
            var c=Color.Lerp(new Color(1,.259f,.076f),new Color(.29f,.217f,.207f),Min(1,k*1.7f));
            c.a=.39f*power*(1-k)*cover;
            Plane(spot,right*r,up*r*1.25f,c,0,i*3.23f+t);
        }
        int motes=Quest2?13:24;
        for(int i=0;i<motes;i++){
            float d=.16f+.302f*Hash(i+88);
            float a=Repeat(t+i*.0111f,d);
            if(a>t)continue;
            float seed=i+Floor((t+i*.0111f)/d)*31;
            var v=new Vector3(Hash(seed)*2-1,.64f+Hash(seed+66)*1.5f,Hash(seed+2)*2-1)+axis*.59f;
            Vector3 p=Trail(a)+v*a-Y*(4.905f*a*a);
            if(p.y<floor)continue;
            var tail=(v-Y*(9.81f*a))*.0093f;
            var side=Vector3.Cross(tail,n).normalized*Lerp(.0013f,.0035f,Hash(seed+5));
            Plane(p,side,tail,new Color(1,.434f,.125f,(1-a/d)*power),1);
        }
        float f=swell*Clamp01((Vector3.Distance(eye,point)-.102f)*6);
        float reach=.06f+.023f*Sin(45*t)+.017f*Sin(124*t);
        var dir=(axis*.71f+Y*.63f).normalized;
        var cross=Vector3.Cross(dir,n);cross=cross.sqrMagnitude<.01f?right:cross.normalized;
        Plane(point+dir*reach*.46f,cross*.033f,dir*reach,new Color(1,.484f,.142f,power*f),3,t);
        Plane(point+dir*.019f,right*.029f,up*.037f,new Color(1,.924f,.653f,power*f),1,t);
        float g=Min(.43f,Vector3.Distance(eye,point)*.285f);
        Plane(point,right*g,up*g,new Color(1,.123f,.021f,.373f*power*f),2);
        plume.Clear(false);plume.SetVertices(pos);plume.SetUVs(0,uv);plume.SetColors(cols);plume.SetTriangles(tris,0);
    }
    public void DrawStick(Vector3 eye,Vector3 pocket,Quaternion strapRot,bool worn,Vector3 p,Quaternion q,bool lit,float t,float fuel,float floor,bool indoor){
        if(!root.gameObject.activeSelf)root.gameObject.SetActive(true);
        if(worn!=bracket.gameObject.activeSelf)bracket.gameObject.SetActive(worn);
        if(worn)bracket.SetPositionAndRotation(pocket,strapRot);
        root.SetPositionAndRotation(p,q);point=p+q*Y*.124f;
        if(closure.gameObject.activeSelf==lit)closure.gameObject.SetActive(!lit);
        if(glow.gameObject.activeSelf==lit)glow.gameObject.SetActive(!lit);
        if(!lit){
            power=0;last=-1;liveSince=-100;
            if(smoke.gameObject.activeSelf)smoke.gameObject.SetActive(false);
            if(audio.isPlaying)audio.Stop();Face(glow,eye);return;
        }
        t=Max(0,t);
        if((liveSince<0||t<liveSince-.5f)&&audio.clip){
            audio.time=Min(t,audio.clip.length-.03f);audio.Play();
        }
        liveSince=t;audio.transform.position=point;
        power=fuel*(.864f+.078f*Sin(t*36.87f)+.056f*Cos(t*117.3f))*Clamp01(.21f+6*t);
        audio.volume=.71f*fuel;
        Particles(t,eye,q*Y,floor,indoor);
    }
}
}
