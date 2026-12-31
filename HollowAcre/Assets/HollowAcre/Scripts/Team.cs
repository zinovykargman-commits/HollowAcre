using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static HollowAcre.Letter;

namespace HollowAcre {
public partial class Officer {
    readonly Suit actor;
    public readonly Transform root;
    readonly Transform transmitter,pageContact;
    readonly Renderer contactSkin;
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
        // Two low-detail magazines and the radio that lights up during the dispatch.
        var shell=MeshFile.Read("Arms/WorldCarbine")["Magazine"].mesh;
        for(int j=0;j<3;j+=2){
            var box=Node("Reserve",actor.slots[j],new Vector3(0,-.016f,0));
            box.localRotation=Quaternion.Euler(188,90,0);Draw(box,shell,Art.iron);
        }
        var radio=actor.slots[1];
        Solid(radio,"Handheld",new Vector3(0,.003f,0),new Vector3(.062f,.103f,.036f),"232929",.53f);
        Solid(radio,"Channel",new Vector3(0,.036f,.019f),new Vector3(.036f,.013f,.002f),"649682",.3f);
        Solid(radio,"Aerial",new Vector3(-.022f,.108f,0),new Vector3(.006f,.063f,.006f),"262e25",.43f,PrimitiveType.Cylinder);
        Solid(radio,"Selector",new Vector3(.014f,.062f,0),new Vector3(.013f,.01f,.012f),"be763c",.43f,PrimitiveType.Cylinder);
        pageContact=SoftShadow(actor.root,.191f,.23f);contactSkin=pageContact.GetComponent<Renderer>();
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
        var p=BriefPose(eye,t,speech,dt);
        var h=p.head;
        actor.Detail(GroundDistance(eye,h),true);actor.Fit(p,dt,level);
        var print=Vector3.Lerp(actor.hands[0].position,actor.gloves[0].Tip(1),.53f);
        float alpha=Mathf.InverseLerp(1.169f,.968f,print.y)*Mathf.InverseLerp(-75.974f,-76.141f,print.z);
        if((alpha>.02f)!=pageContact.gameObject.activeSelf)pageContact.gameObject.SetActive(alpha>.02f);
        if(alpha>.02f){
            pageContact.position=new Vector3(print.x,.9781f,print.z);
            Paint(contactSkin,new Color(.011f,.008f,.005f,alpha*.688f),true);
        }
        transmitter.localScale=Vector3.one*(.028f+.158f*level);Face(transmitter,eye);
    }
}
public partial class Teammate {
    public readonly Suit body;
    public readonly Transform root;
    readonly TextMesh title,tape;
    readonly Transform backing;
    string sewn;
    readonly GunView[] guns=new GunView[2];
    readonly Transform[,] supplies=new Transform[2,3];
    readonly Transform[] mag=new Transform[2];
    readonly Transform badge,ground;
    float kick;
    int seen=-1,old;
    bool crowded,inside;
    public bool Concealed=>crowded;
    // The other rig can pass through an eye when two users lean against
    // the same switch. Release only after both eyes clear the mask rim.
    void EyeClearance(Vector3 eye,bool down){
        float gap=(body.head.position-eye).sqrMagnitude;
        bool mask=gap<(crowded?.452f*.452f:.359f*.359f);
        if(mask!=crowded){
            crowded=mask;badge.gameObject.SetActive(!mask);
            body.kit.Show("Helmet",!mask);body.kit.Show("Seal",!mask);
        }
        float chest=(body.center-eye).sqrMagnitude;
        bool overlap=!down&&(gap<(inside?.377f*.377f:.268f*.268f)||chest<(inside?.394f*.394f:.308f*.308f));
        if(inside!=overlap){inside=overlap;body.kit.Show(!overlap);}
    }
    public Teammate(Transform parent,int index){
        ground=Node("Unit "+(index+1),parent);
        body=new Suit(ground);root=ground;
        title=Label(ground,"",Vector3.zero,.069f,Mint,true);
        // Between the two webbing cinches on the hydration pack.
        backing=Node("Callsign tape",body.core,new Vector3(0,.337f,-.286f));
        Solid(backing,"Loop fabric",Vector3.zero,new Vector3(.124f,.041f,.009f),"242924",.89f);
        tape=Label(backing,"",new Vector3(0,.0007f,-.0058f),.0256f,"b9b596",true);
        badge=Node("Helmet tag",body.head);
        Solid(badge,"Unit",new Vector3(0,.066f,-.171f),new Vector3(.105f,.052f,.019f),"1b2d2b");
        Label(badge,"0"+(index+1),new Vector3(0,.066f,-.184f),.029f,Mint,true);
        root.gameObject.SetActive(false);
    }
#if ACRE_QA
    public void ViewLabel(Vector3 eye){
        if(title.gameObject.activeInHierarchy)Face(title.transform,eye);
    }
#endif
    void Arm(int i){
        if(guns[i]!=null)return;
        var v=guns[i]=new GunView(i+1,root);
        for(int j=0;j<3;j++){
            supplies[i,j]=v.Pocket(body.slots[j],false);
        }
        mag[i]=v.Spare(root);mag[i].gameObject.SetActive(false);
    }
    public void Hide(){ClearDrops();if(root.gameObject.activeSelf)root.gameObject.SetActive(false);seen=-1;}
    public void Tick(PlayerPose p,string name,Vector3 eye,float dt,Soundscape sound,Atmosphere fx,float hp){
        if(!root.gameObject.activeSelf)root.gameObject.SetActive(true);
        float d=GroundDistance(p.root,eye);bool down=hp<=0;
        body.Detail(d);body.Fit(p,dt);EyeClearance(eye,down);Replicas(eye,dt);
        if(body.footstep&&d<12)sound.Step(p.root,Plan.Building(p.root)!=0,false,.31f);
        float behind=Vector3.Dot(body.core.forward,(body.core.position-eye).normalized);
        bool near=!inside&&behind>.097f&&d<4.88f;
        if(near!=backing.gameObject.activeSelf)backing.gameObject.SetActive(near);
        if(near&&sewn!=name){
            sewn=name;Change(tape,(name??"").ToUpperInvariant());
            var width=tape.GetComponent<MeshRenderer>().localBounds.size.x;
            tape.transform.localScale=Vector3.one*Mathf.Min(1,.11f/Mathf.Max(.01f,width));
        }
        title.transform.position=body.head.position+Vector3.up*.294f;
        title.transform.localScale=Vector3.one*Mathf.Clamp(d*.218f,.67f,1.48f);
        // Keep the call for help. Standing teammates should disappear
        // into the dark at distance or when they pass behind a bulkhead.
        bool label=d>.81f&&(down?d<18:d<9.25f&&!(behind>.49f&&d<2.41f)&&
            !Physics.Linecast(eye,body.head.position,Walls,QueryTriggerInteraction.Ignore));
        if(title.gameObject.activeSelf!=label)title.gameObject.SetActive(label);
        if(label){Face(title.transform,eye);Change(title,down?"AID   /   "+name:name);title.color=Hex(down?Red:"b7c6b4");}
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
        var v=guns[i];v.m.Show(!inside||(p.flags&Suit.Loose)!=0);v.Detail(Vector3.Distance(eye,p.gunPos));bool fired=seen>=0&&seen!=p.shots;seen=p.shots;
        if(fired)kick=1;else kick=Mathf.Max(0,kick-dt*11.54f);
        bool lh=(p.flags&Suit.LeftMain)!=0,withdraw=(p.flags&Suit.Withdraw)!=0;
        bool held=(p.flags&Suit.Stowed)==0;
        float press=((p.flags>>(lh?24:28))&15)/15f;
        v.mag.localPosition=v.well.localPosition+(withdraw?v.withdraw*(Mathf.Clamp01(p.pitch)*v.removeLength):Vector3.zero);
        if((p.flags&Suit.SeatedMag)!=0)v.DisplayLoad(p.ammo-((p.flags&Suit.Charged)!=0?1:0));
        v.Render(p.gunPos,p.gunRot,held?press:0,(p.flags&Suit.Lock)!=0?1:kick,withdraw?0:p.pitch,(p.flags&Suit.SeatedMag)!=0,p.ammo!=0,eye);
        for(int j=0;j<3;j++){
            var t=supplies[i,j];bool on=!inside&&(p.mags&(1<<j))!=0&&d<9;
            if(t.gameObject.activeSelf!=on)t.gameObject.SetActive(on);
            if(on){
                var follower=t.GetChild(0).gameObject;
                if(follower.activeSelf!=(d<1.76f))follower.SetActive(d<1.76f);
            }
        }
        bool carrying=!inside&&(p.flags&Suit.Held)!=0;
        if(mag[i].gameObject.activeSelf!=carrying)mag[i].gameObject.SetActive(carrying);
        if(carrying){
            Quaternion hand=lh?p.rightRot:p.leftRot;
            mag[i].SetPositionAndRotation((lh?p.right:p.left)+hand*Sidearm.MagOffset(lh),hand);
        }
        if(fired){
            sound.Play(i==0?"pistol":"carbine",v.muzzle.position,.734f,.992f,50);
            fx.Shot(v.muzzle.position,v.root.forward,i==1);
            fx.remoteSurface?.Invoke(v.muzzle.position,v.root.forward);
            fx.Casing(v.ejection.position,v.root.right,false,i==1);
        }
    }
}
}
