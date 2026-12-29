using System;
using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;
using static UnityEngine.Mathf;
namespace HollowAcre {
public sealed class Containment {
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    readonly Transform[] loose=new Transform[3],looseShade=new Transform[3],glow=new Transform[3],lever=new Transform[3],clusters=new Transform[3];
    readonly Renderer[][] shells=new Renderer[3][];
    readonly Renderer[] switchTop=new Renderer[3];
    readonly TextMesh[] labels=new TextMesh[3];
    readonly Transform gate;
    readonly TextMesh trapName;
    readonly Transform traveler,beam;
    readonly EggHandoff handoff=new EggHandoff();
    readonly Transform[] tags=new Transform[4];
    readonly Transform[] vapor=new Transform[18];
    readonly Renderer[] vaporSurface=new Renderer[18];
    readonly Transform[] warnings=new Transform[2];
    readonly Transform farm;
    readonly Transform gateShadow;
    readonly Mesh surface;
    readonly Color hotColor=Hex("ee813c"),coldColor=Hex("7fcbe3");
    int previous=-1;
    float close;
    readonly Transform gateCap;
    readonly Transform[] level=new Transform[4];
    void Gauge(int index,TextMesh line,float width){
        Transform plate=line.transform;
        float dy=index==3?-.055f:-.039f;
        Solid(plate,"Meter trough",new Vector3(0,dy,-.0024f),new Vector3(width,.008f,.0011f),"28332e",1.1f);
        level[index]=Solid(plate,"Coolant meter",new Vector3(0,dy,-.0036f),new Vector3(.001f,.008f,.001f),index==3?Amber:"83d5fd",1.1f);
    }
    void Indicate(int i,float f){
        var t=level[i];var s=t.localScale;
        float width=i==3?.478f:.293f;
        float v=Max(.0001f,f)*width;
        if(Abs(s.x-v)<.00025f)return;
        var p=t.localPosition;p.x=(v-width)*.5f;t.localPosition=p;s.x=v;t.localScale=s;
    }
    readonly Renderer gateFace;
    readonly float[] travel = new float[4];
    public int button = -1;
    // Local feedback is immediate even when waiting for progress from the leader.
    public float Deflection(int k)=>k<0||k>3?0:travel[k]*(k==3?.0115f:.021f);
    public static Vector3 Pad(int k)=>k==3?Plan.Switch-Y*.02f-Z*.396f:Plan.Stations[k]+Y*.325f;
    public static bool Contact(int k,Vector3 point,bool retain){
        if(k<0||k>3)return false;
        var n=k==3?-Z:Y;
        var delta=point-Pad(k);
        float depth=Vector3.Dot(n,delta);
        float r=(k==3?.094f:.079f)+(retain?.022f:0);
        return depth>(retain?-.13f:-.085f)&&depth<(retain?.059f:.022f)&&(delta-n*depth).sqrMagnitude<r*r;
    }
    public Containment(Yard y){
        farm=y.root;surface=Ovoid();
        for(int i=0;i<3;i++){
            Vector3 c=Plan.Nests[i];
            var p=clusters[i]=Node("Unhatched",farm,c);
            shells[i]=new Renderer[7];
            for(int j=0;j<7;j++){
                var q=Quaternion.Euler(0,j*60,0);
                float h=.371f+.038f*Cos(3.69f*j+4*i);
                var pos=q*Z*(j==6?0:.461f)+Y*(j==6?.666f:.533f);
                var egg=Node("Shell",p,pos);egg.localScale=new Vector3(.224f,h,.233f);
                egg.localRotation=q*Quaternion.Euler(11+15*Sin(j+i),0,8.83f*Sin(j));
                shells[i][j]=Draw(egg,surface,Art.flesh);
            }
            var t=Plan.Stations[i]+Y*.308f;
            lever[i]=Solid(farm,"Cryo",t,new Vector3(.137f,.017f,.137f),"ffffff",1.12f,PrimitiveType.Cylinder);
            switchTop[i]=lever[i].GetComponent<Renderer>();
            glow[i]=Glow(farm,t+Y*.044f,Vector2.one*.296f,"ffffff",.42f);
            int s=i==1?-1:1;
            labels[i]=Label(farm,"",Plan.Stations[i]+Y*.095f+X*s*.344f,.046f,Amber,true,yaw:-90*s);
            Gauge(i,labels[i],.293f);
            var looseEgg=loose[i]=Node("Laid",farm);
            looseEgg.localScale=new Vector3(.186f,.289f,.18f);
            Draw(looseEgg,surface,Art.flesh);
            looseShade[i]=SoftShadow(farm,.68f,.51f);
        }
        // The shutter is retracted into the gantry until the operator closes the gate.
        var fence=new Yard("Containment shutter");
        Vector3 origin=Plan.Trap-Z*3.818f;
        for(int i=-12;i<=12;i++)fence.Box(origin+Y*1.612f+X*(i*.282f),new Vector3(.074f,3.14f,.088f),"7c8982",10);
        for(int i=0;i<7;i++)fence.Box(origin+Y*(.126f+i*.49f),new Vector3(6.924f,.097f,.124f),i==1||i==5?"d98f41":"5c7167",10);
        fence.Rod(origin+new Vector3(-3.37f,.083f,-.11f),origin+new Vector3(3.37f,3.01f,-.11f),.106f,"8b7141",10);
        fence.Barrier(origin+Y*1.61f,new Vector3(6.98f,3.29f,.183f));
        fence.Dump();gate=fence.root;gate.SetParent(farm,false);gate.gameObject.SetActive(false);
        gateShadow=SoftShadow(farm,7.35f,1.26f);gateShadow.position=origin+Y*.012f;
        trapName=Label(farm,"",Plan.Switch+Y*.366f-Z*.21f,.053f,Amber,true);
        Gauge(3,trapName,.478f);
        Label(farm,"PRESS  /  HOLD X",Plan.Switch-Y*.192f-Z*.338f,.024f,"e3bf86",true);
        gateCap=Solid(farm,"Contact",Pad(3)+Z*.012f,new Vector3(.152f,.012f,.152f),"ffffff",.79f,PrimitiveType.Cylinder);
        gateCap.localRotation=Quaternion.Euler(-90,0,0);
        gateFace=gateCap.GetComponent<Renderer>();
        for(int i=0;i<2;i++)warnings[i]=Glow(farm,origin+X*((i*2-1)*3.48f)+Y*3.33f-Z*.29f,Vector2.one*1.382f,Red,.73f);
        traveler=Node("Egg passage",farm);Draw(traveler,surface,Art.flesh);
        beam=Glow(farm,Plan.Truck+Y*1.66f,Vector2.one*1.671f,Mint,.372f);
        var fog=Art.Material("Decal");fog.SetFloat("_Radial",1);fog.color=new Color(.548f,.861f,.943f,.182f);
        for(int i=0;i<vapor.Length;i++){
            vapor[i]=Solid(farm,"Coolant",Vector3.zero,Vector3.one,"ffffff",.6f,PrimitiveType.Quad,fog);
            vaporSurface[i]=vapor[i].GetComponent<Renderer>();vapor[i].gameObject.SetActive(false);
        }
        for(int i=0;i<tags.Length;i++)tags[i]=Node("Mark",farm);
    }
    static Mesh Ovoid(){
        int n=17,k=13;int count=(n+1)*(k+1);
        Vector3[] v=new Vector3[count],norm=new Vector3[count];
        Vector2[] uv=new Vector2[count];Color32[] colors=new Color32[count];int[] indices=new int[n*k*6];
        int x=0;
        for(int j=0;j<=k;j++){
            float t=j/(float)k,a=PI*t,h=-Cos(a);
            float r=Max(.001f,Sin(a))*(1-h*.156f);
            for(int i=0;i<=n;i++){
                float q=i/(float)n*PI*2;int ix=j*(n+1)+i;
                Vector3 d=new Vector3(Cos(q),0,Sin(q));v[ix]=Y*h+d*r;
                norm[ix]=(Y*(h+.052f)+d*r).normalized;uv[ix]=new Vector2(i/(float)n*.686f,t*.994f);
                colors[ix]=Ink(j<3?"744739":j<6?"896151":j>=11?"968971":"927b61",.458f);
                if(i==n||j==k)continue;
                indices[x++]=ix;indices[x++]=ix+n+2;indices[x++]=ix+1;
                indices[x++]=ix;indices[x++]=ix+n+1;indices[x++]=ix+n+2;
            }
        }
        var mesh=new Mesh{name="3199 / ovum"};mesh.vertices=v;mesh.normals=norm;mesh.uv=uv;mesh.colors32=colors;mesh.triangles=indices;mesh.RecalculateBounds();return mesh;
    }
    public void Reset(){button=-1;Array.Clear(travel,0,4);close=0;previous=-1;gate.gameObject.SetActive(false);}
    public void Tick(Mission w,Vector3 eye,float dt,Specimen adult){
        for(int i=0;i<4;i++)travel[i]=MoveTowards(travel[i],button==i?1:0,dt*17.6f);
        gateCap.localPosition=Pad(3)+Z*(.012f+.0115f*travel[3]);
        Paint(gateFace,w.trapped?coldColor:w.ice!=7?new Color(.38f,.137f,.081f):w.lure==0||w.Inside?hotColor:Hex("e3402a"));
        handoff.Present(w,adult,traveler);
        for(int i=0;i<3;i++){
            bool cold=w.Cold(i);float amount=w.chill[i];
            if(w.ice!=previous){
                foreach(var r in shells[i])Paint(r,cold?new Color(.423f,.881f,1.35f):Color.white);
                Paint(glow[i].GetComponent<Renderer>(),cold?coldColor:hotColor,true);
                labels[i].color=cold?coldColor:hotColor;
                Change(labels[i],cold?"FROZEN":"CRYO  0"+(i+1));
            }
            Vector3 delta=eye-Plan.Nests[i];
            if(delta.sqrMagnitude<227){
                Indicate(i,amount);
                Paint(switchTop[i],Color.Lerp(hotColor,coldColor,amount));
                lever[i].localPosition=Plan.Stations[i]+Y*(.308f-.021f*Max(travel[i],cold?1:0));
                float life=cold?0:Pow(Max(0,Sin(w.time*(2.04f+i*.184f)+i*4.3f)),8);
                clusters[i].localScale=Vector3.one+Y*life*.031f;
                clusters[i].localRotation=Quaternion.Euler(0,0,life*1.77f);
                Face(glow[i],eye);
            }
            bool label=delta.sqrMagnitude<106;
            if(labels[i].gameObject.activeSelf!=label)labels[i].gameObject.SetActive(label);
            for(int j=0;j<6;j++){
                var u=vapor[6*i+j];
                bool vaporOn=amount>.025f&&delta.sqrMagnitude<113;
                if(vaporOn!=u.gameObject.activeSelf)u.gameObject.SetActive(vaporOn);
                if(!vaporOn)continue;
                float step=Repeat(w.time*(cold?.555f:.994f)+j*.162f+i*.218f,1);
                Vector3 dir=Quaternion.Euler(0,j*137+i*29,0)*Z;
                u.position=Plan.Nests[i]+dir*(.381f+step*.835f)+Y*(.347f+.25f*step+Sin(step*PI)*.26f);
                u.localScale=Vector3.one*Sin(PI*step)*1.177f;Face(u,eye);
            }
            handoff.Move(i,w,adult,loose[i],looseShade[i],dt);
        }
        previous=w.ice;
        if(w.trapped){
            if(!gate.gameObject.activeSelf)gate.gameObject.SetActive(true);
            close=Min(1,close+dt*1.746f);gate.position=Y*(3.285f*(1-close*close));
        }
        string prompt=w.trapped?"SEALED":w.ice!=7?"OFFLINE":w.lure==0?"ACTIVATE LURE":w.Inside?"CLOSE GATE":"CALLING";
        Indicate(3,w.trapped?1:w.gate);
        Change(trapName,prompt);trapName.color=Hex(w.trapped?Mint:Amber);
        for(int i=0;i<2;i++){
            var f=warnings[i];bool glowOn=!w.trapped&&w.lure>0&&Sin(w.time*8+i*3.14f)>.06f;
            if(f.gameObject.activeSelf!=glowOn)f.gameObject.SetActive(glowOn);if(glowOn)Face(f,eye);
        }
        beam.gameObject.SetActive(w.trapped);if(w.trapped)Face(beam,eye);
    }
}
}
