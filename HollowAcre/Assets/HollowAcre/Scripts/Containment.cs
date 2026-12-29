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
                colors[ix]=Ink(j<3?"885f51":j<6?"af8b70":j>=11?"d7cfaa":"d7b797",.28f);
                if(i==n||j==k)continue;
                indices[x++]=ix;indices[x++]=ix+n+2;indices[x++]=ix+1;
                indices[x++]=ix;indices[x++]=ix+n+1;indices[x++]=ix+n+2;
            }
        }
        var mesh=new Mesh{name="3199 / ovum"};mesh.vertices=v;mesh.normals=norm;mesh.uv=uv;mesh.colors32=colors;mesh.triangles=indices;mesh.RecalculateBounds();return mesh;
    }
    public void Reset(){close=0;previous=-1;gate.gameObject.SetActive(false);}
    public void Tick(Mission w,Vector3 eye,float dt,Specimen adult){
        var a=w.beings[0];
        bool spitting=a.state==BehaviourState.Retch&&a.age>.806f&&a.age<1.386f;
        traveler.gameObject.SetActive(spitting);
        if(spitting){
            float f=InverseLerp(.806f,1.386f,a.age);
            traveler.position=adult.head.TransformPoint(new Vector3(0,.053f,.098f+.186f*f));
            traveler.rotation=adult.head.rotation*Quaternion.Euler(-37,0,0);traveler.localScale=new Vector3(.07f,.11f,.071f)*(.39f+.619f*f);
        }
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
                Paint(switchTop[i],Color.Lerp(hotColor,coldColor,amount));
                lever[i].localPosition=Plan.Stations[i]+Y*(.308f-.022f*amount);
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
            var c=w.eggs[i];var t=loose[i];
            if(t.gameObject.activeSelf!=c.live){t.gameObject.SetActive(c.live);looseShade[i].gameObject.SetActive(c.live);}
            if(!c.live)continue;
            float air=c.source<0?SmoothStep(0,1,InverseLerp(9.994f,10.6f,c.left)):0;
            t.position=c.spot+Y*.262f+air*(adult.head.position-c.spot-Y*.257f)+Y*(4*air*(1-air)*.366f);
            t.localScale=new Vector3(.186f,.289f,.18f)*(1-.642f*air);
            t.rotation=Quaternion.Euler(air*81+5,13.62f*i,24*Sin(w.time*11.2f)*InverseLerp(5,0,c.left)+13);
            looseShade[i].position=c.spot+Y*.012f;
        }
        previous=w.ice;
        if(w.trapped){
            if(!gate.gameObject.activeSelf)gate.gameObject.SetActive(true);
            close=Min(1,close+dt*1.746f);gate.position=Y*(3.285f*(1-close*close));
        }
        string prompt=w.trapped?"SEALED":w.ice!=7?"OFFLINE":w.lure==0?"ACTIVATE LURE":w.Inside?"CLOSE GATE":"CALLING";
        Change(trapName,prompt);trapName.color=Hex(w.trapped?Mint:Amber);
        for(int i=0;i<2;i++){
            var f=warnings[i];bool glowOn=!w.trapped&&w.lure>0&&Sin(w.time*8+i*3.14f)>.06f;
            if(f.gameObject.activeSelf!=glowOn)f.gameObject.SetActive(glowOn);if(glowOn)Face(f,eye);
        }
        beam.gameObject.SetActive(w.trapped);if(w.trapped)Face(beam,eye);
    }
}
}
