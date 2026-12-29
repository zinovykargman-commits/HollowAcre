using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static HollowAcre.Letter;

namespace HollowAcre {
public class Officer {
    readonly Suit actor;
    public readonly Transform root;
    readonly Transform transmitter;
    readonly Soundscape sound;
    readonly float[] wave=new float[128];
    readonly Vector3 stand;
    float level,heading;
    public Officer(Transform parent,Soundscape audio){
        sound=audio;
        actor=new Suit(parent);
        root=actor.root;root.name="Officer / Mercer";
        stand=new Vector3(-.266f,0,-75.544f);
        audio.command.transform.position=stand+Vector3.up*1.61f;
        transmitter=Glow(actor.head,new Vector3(.063f,-.084f,.169f),Vector2.one*.109f,Amber,.57f);
        var t=actor.core;
        Solid(t,"Officer tape",new Vector3(.054f,.375f,.199f),new Vector3(.128f,.049f,.012f),"d7934a",.64f);
        Label(t,"MERCER",new Vector3(.053f,.38f,.208f),.018f,"251c16",true,yaw:180);
        for(int s=-1;s<=1;s+=2)Solid(t,"Signal tab",new Vector3(s*.137f,.381f,.183f),new Vector3(.047f,.037f,.023f),"c98341");
        Paint(actor.head.GetComponent<Renderer>(),new Color(1.16f,.974f,.749f));
    }
    public void Tick(Vector3 eye,float dt,float clock,bool speech){
        float t=clock;
        float amp=0;
        if(speech&&sound.command.isPlaying){
            sound.command.GetOutputData(wave,0);
            for(int i=0;i<wave.Length;i++)amp=Mathf.Max(amp,Mathf.Abs(wave[i]));
        }
        level=Mathf.Lerp(level,Mathf.Clamp01(amp*4.5f),Damp(18,dt));
        var d=eye-stand;float yaw=180+Mathf.Clamp(Mathf.DeltaAngle(180,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg),-52,52);
        if(speech&&t>17.1f&&t<21.92f)yaw+=24.61f;
        if(heading==0)heading=yaw;
        heading=Mathf.LerpAngle(heading,yaw,Damp(4,dt));
        float a=speech?.605f+.395f*Mathf.Sin(t*2.19f):0;
        float point=speech?Mathf.Max(0,1-Mathf.Abs(19.27f-t)*.46f):0;
        float warning=speech?Mathf.Max(0,1-Mathf.Abs(37.5f-t)*.61f):0;
        Vector3 h=stand+Vector3.up*(1.723f+.005f*Mathf.Sin(t*2))+.029f*Vector3.right*Mathf.Sin(t*.68f)-Vector3.forward*(.044f+.016f*Mathf.Sin(t*1.04f));
        var p=new PlayerPose{root=stand,head=h,headRot=Quaternion.Euler(6+3.9f*Mathf.Sin(t*.86f)+level*4,heading,1.4f*Mathf.Sin(t*1.4f)),yaw=168,height=1.729f,
            left=stand+new Vector3(.288f+.143f*point,1.038f+.208f*a+.17f*warning+.003f*Mathf.Sin(t*2.63f),-.482f+.133f*point),
            right=stand+new Vector3(-.187f+.086f*warning-.128f*point,1.19f+.079f*a+.231f*warning+.231f*point,-.217f+.097f*warning-.187f*point),
            leftRot=Quaternion.Euler(36-33*a,197+13*point,-49),rightRot=Quaternion.Euler(28-a*43,133-27*a,68),gunRot=Quaternion.identity};
        actor.Fit(p,dt,level);
        transmitter.localScale=Vector3.one*(.028f+.158f*level);Face(transmitter,eye);
    }
}
public class Teammate {
    public readonly Suit body;
    public readonly Transform root;
    readonly TextMesh title;
    readonly GunView[] guns=new GunView[2];
    readonly Transform[,] supplies=new Transform[2,3];
    readonly Transform[] mag=new Transform[2];
    readonly Transform badge,ground;
    float kick;
    int seen=-1,old;
    public Teammate(Transform parent,int index){
        ground=Node("Unit "+(index+1),parent);
        body=new Suit(ground);root=ground;
        title=Label(ground,"",Vector3.zero,.069f,Mint,true);
        badge=Node("Helmet tag",body.head);
        Solid(badge,"Unit",new Vector3(0,.066f,-.171f),new Vector3(.105f,.052f,.019f),"1b2d2b");
        Label(badge,"0"+(index+1),new Vector3(0,.066f,-.184f),.029f,Mint,true);
        root.gameObject.SetActive(false);
    }
    void Arm(int i){
        if(guns[i]!=null)return;
        var v=guns[i]=new GunView(i+1,root);
        for(int j=0;j<3;j++){
            supplies[i,j]=v.Pocket(body.slots[j],false);
        }
        mag[i]=v.Spare(root);mag[i].gameObject.SetActive(false);
    }
    public void Hide(){if(root.gameObject.activeSelf)root.gameObject.SetActive(false);seen=-1;}
    public void Tick(PlayerPose p,string name,Vector3 eye,float dt,Soundscape sound,Atmosphere fx,float hp){
        if(!root.gameObject.activeSelf)root.gameObject.SetActive(true);
        body.Fit(p,dt);
        float d=GroundDistance(p.root,eye);bool down=hp<=0;
        if(body.footstep&&d<12)sound.Step(p.root,Plan.Building(p.root)!=0,false,.31f);
        title.transform.position=body.head.position+Vector3.up*.294f;
        title.transform.localScale=Vector3.one*Mathf.Clamp(d*.218f,.67f,1.48f);
        bool label=d<18&&d>.81f;
        if(title.gameObject.activeSelf!=label)title.gameObject.SetActive(label);
        if(label){Face(title.transform,eye);Change(title,down?"AID   /   "+name:name);title.color=Hex(down?Red:Mint);}
        int which=Mathf.Clamp(p.gun,0,2);
        if(old!=which){
            if(old>0){
                int prev=old-1;guns[prev].m.Show(false);mag[prev].gameObject.SetActive(false);
                for(int k=0;k<3;k++)supplies[prev,k].gameObject.SetActive(false);
            }
            old=which;
        }
        if(which==0)return;
        int i=which-1;Arm(i);
        var v=guns[i];v.m.Show(true);v.Detail(d);bool fired=seen>=0&&seen!=p.shots;seen=p.shots;
        if(fired)kick=1;else kick=Mathf.Max(0,kick-dt*11.54f);
        v.Render(p.gunPos,p.gunRot,(p.flags&Suit.TriggerR)!=0?1:0,(p.flags&Suit.Lock)!=0?1:kick,p.pitch,(p.flags&Suit.SeatedMag)!=0,p.ammo!=0,eye);
        for(int j=0;j<3;j++){
            var t=supplies[i,j];bool on=(p.mags&(1<<j))!=0&&d<9;
            if(t.gameObject.activeSelf!=on)t.gameObject.SetActive(on);
        }
        bool carrying=(p.flags&Suit.Held)!=0;
        if(mag[i].gameObject.activeSelf!=carrying)mag[i].gameObject.SetActive(carrying);
        if(carrying)mag[i].SetPositionAndRotation(p.left+p.leftRot*new Vector3(.013f,.024f,.004f),p.leftRot);
        if(fired){
            sound.Play(i==0?"pistol":"carbine",v.muzzle.position,.734f,.992f,50);
            fx.Shot(v.muzzle.position,v.root.forward,i==1);
            fx.Casing(v.ejection.position,v.root.right,false);
        }
    }
}
}
