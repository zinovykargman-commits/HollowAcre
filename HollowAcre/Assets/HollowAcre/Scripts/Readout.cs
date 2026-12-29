using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static HollowAcre.Letter;
namespace HollowAcre {
public sealed class Readout {
    static readonly Vector3 Y=Vector3.up,Z=Vector3.forward;
    public readonly Transform frame,wrist,bar,card,signal;
    readonly TextMesh top,bottom,message,heading,caption,counter,wristHealth,wristObjective,instructions;
    readonly Renderer barSkin;
    readonly Transform[] contrast=new Transform[4];
    readonly TextMesh[] alerts;
    readonly MeshRenderer[] alertRenderers=new MeshRenderer[4];
    readonly float[] bandHeight={.073f,.074f,.051f,.054f};
    string text;
    float hold,direction=0,next,armoryHint,raise,gripHint;
    bool armoryStation;
    bool started;
    public bool subtitles=true;
    public string call;
    static readonly float[] cues={.05f,4.73f,9.99f,13.46f,18.01f,21.88f,26.7f,30.58f,33.78f,36.13f};
    static readonly string[] lines={
        "Listen up. We lost the night shift at Hollow Acre.",
        "The last guy on the radio said he could hear\nhis partner calling from the barn.",
        "His partner was sitting right beside him.",
        "It's SCP-3199. We've got three nests.",
        "The pump house, the hatchery, and the barn.",
        "Hold the switch on each cryo unit\nuntil the light goes blue.",
        "You can't break those eggs. Keep them cold.",
        "Then hit the lure on the cattle pen.",
        "When the adult goes in, close the gate.",
        "Get back to the truck. Count your people twice."
    };
    public Readout(Transform holder){
        frame=Node("Helmet projection",holder);
        top=Label(frame,"",new Vector3(0,.529f,0),.025f,"e5e4cf",true);
        message=Label(frame,"",new Vector3(0,.345f,0),.026f,White,true);
        bottom=Label(frame,"",new Vector3(0,-.319f,0),.019f,"e4c690",false);
        instructions=Label(frame,"",new Vector3(0,-.473f,0),.019f,"e4e3d3",false);
        card=Node("Brief",frame,new Vector3(0,-.285f,0));
        Solid(card,"Shade",new Vector3(0,0,.014f),new Vector3(1.127f,.173f,.005f),"11120f",1.1f);
        Solid(card,"Tag",new Vector3(-.562f,0,.001f),new Vector3(.007f,.17f,.005f),Amber,1.1f);
        caption=Label(card,"",new Vector3(0,-.012f,-.005f),.023f,White,false);
        heading=Label(card,"OFFICER MERCER",new Vector3(-.519f,.061f,-.005f),.0148f,Amber,false,TextAnchor.MiddleLeft);
        signal=Node("Task bar",frame,new Vector3(0,.285f,0));
        Solid(signal,"Scale",Vector3.zero,new Vector3(.345f,.013f,.007f),"374443",1.1f);
        bar=Solid(signal,"Fill",new Vector3(0,0,-.006f),new Vector3(.343f,.012f,.006f),White,1.1f);
        barSkin=bar.GetComponent<Renderer>();
        wrist=Node("Wrist unit",holder);
        Solid(wrist,"Backing",new Vector3(0,0,.006f),new Vector3(.339f,.142f,.005f),"0c1b20",1.1f);
        Solid(wrist,"Band",new Vector3(-.167f,0,0),new Vector3(.002f,.14f,.004f),Mint,1.1f);
        wristHealth=Label(wrist,"",new Vector3(-.147f,.042f,-.003f),.024f,White,true,TextAnchor.MiddleLeft);
        counter=Label(wrist,"",new Vector3(.147f,.042f,-.003f),.021f,Amber,true,TextAnchor.MiddleRight);
        wristObjective=Label(wrist,"",new Vector3(-.147f,-.003f,-.003f),.0142f,Mint,true,TextAnchor.MiddleLeft);
        var extra=Label(wrist,"X   USE      B   LIGHT      Y   MENU",new Vector3(-.147f,-.044f,-.003f),.0087f,Grey,false,TextAnchor.MiddleLeft);
        foreach(var v in frame.GetComponentsInChildren<TextMesh>(true))OverlayText(v);
        foreach(var v in wrist.GetComponentsInChildren<TextMesh>(true))OverlayText(v);
        foreach(var v in frame.GetComponentsInChildren<MeshFilter>(true))Glass(v.transform,v.name=="Fill"||v.name=="Tag"?32:20);
        foreach(var v in wrist.GetComponentsInChildren<MeshFilter>(true))Glass(v.transform,v.name=="Band"?32:20);
        wrist.gameObject.SetActive(false);
        alerts=new[]{top,message,bottom,instructions};
        var ink=Art.Material("Contrast");
        for(int i=0;i<alerts.Length;i++){
            alertRenderers[i]=alerts[i].GetComponent<MeshRenderer>();
            var v=alerts[i].transform.localPosition;
            contrast[i]=Solid(frame,"Visor contrast",new Vector3(0,v.y,.0035f),Vector3.one,White,1,PrimitiveType.Quad,ink);
            contrast[i].gameObject.SetActive(false);
        }
    }
    void Alert(int i,string s){
        var tx=alerts[i];var back=contrast[i];
        if(tx.text==s)return;
        tx.text=s;
        bool visible=!string.IsNullOrEmpty(s);
        if(back.gameObject.activeSelf!=visible)back.gameObject.SetActive(visible);
        if(!visible)return;
        float width=alertRenderers[i].localBounds.size.x;
        if(width<.01f)width=s.Length*(i<2?.018f:.0158f);
        back.localScale=new Vector3(width*1.143f+.063f,bandHeight[i],1);
    }
    public void Show(string line,float sec=2.27f){text=line;hold=sec;}
    public void DemonstrateGrip(){gripHint=2.7f;next=0;}
    public void Hide(){started=false;raise=armoryHint=next=gripHint=0;frame.gameObject.SetActive(false);wrist.gameObject.SetActive(false);hold=0;}
    public void Tick(float dt,Mission w,Pilot pilot,Sidearm gun,PlayerPose[] team,int id,int use,string help,bool menu,bool host,bool online,string operatorName){
        var p=pilot.p;
        if(menu){Hide();return;}
        bool field=w.phase==Phase.Field,brief=w.phase==Phase.Briefing;
        hold-=dt;
        if(!gun.inHand||field||brief||!pilot.tips)gripHint=0;
        else gripHint=Mathf.Max(0,gripHint-dt);
        if(!frame.gameObject.activeSelf)frame.gameObject.SetActive(true);
        float yaw=Kinetics.Angle(p.headRot,p.yaw);
        direction=!started||Mathf.Abs(Mathf.DeltaAngle(direction,yaw))>25?yaw:Mathf.LerpAngle(direction,yaw,Damp(17,dt));
        float pitch=Mathf.Clamp(-Mathf.Asin(Mathf.Clamp((p.headRot*Z).y,-1,1))*Mathf.Rad2Deg,-38,61);
        var q=Quaternion.Euler(pitch,direction,0);
        frame.rotation=!started||Quaternion.Angle(frame.rotation,q)>34?q:Quaternion.Slerp(frame.rotation,q,Damp(14,dt));
        started=true;
        Vector3 ahead=frame.forward;
        float distance=1.29f;
        
        frame.position=p.head+ahead*distance;
        frame.localScale=Vector3.one*(distance/1.29f);
        card.gameObject.SetActive(brief&&subtitles);
        if(brief){
            int i=0;while(i<cues.Length-1&&w.time>cues[i+1])i++;
            Change(caption,lines[i]);
        }
        bool down=w.health[id]<=0;
        float fraction=field?Tasks.Fraction(use,w):0;
        bool showBar=field&&use>3&&fraction>.003f&&fraction<1;
        signal.gameObject.SetActive(showBar);
        if(showBar){
            float width=.343f*fraction;
            bar.localScale=new Vector3(width,.012f,.006f);bar.localPosition=new Vector3(-.1715f+width*.5f,0,-.006f);
            Paint(barSkin,Hex(use<3?"76dbfe":Mint));
        }
        if(field!=armoryStation){armoryStation=field;armoryHint=0;}
        armoryHint+=dt;
        var watchHand=gun.inHand&&gun.leftHanded?p.right:p.left;
        var watchRotation=gun.inHand&&gun.leftHanded?p.rightRot:p.leftRot;
        bool raised=field&&!down&&use<0&&Vector3.Distance(p.head,watchHand)<.66f&&watchHand.y>p.head.y-.269f
            &&Vector3.Dot(p.headRot*Z,(watchHand-p.head).normalized)>.791f&&!gun.handling;
        raise=raised?Mathf.Min(.19f,raise+dt):0;
        bool inspect=raise>=.132f;
        if(wrist.gameObject.activeSelf!=inspect)wrist.gameObject.SetActive(inspect);
        if(inspect){
            wrist.position=watchHand+Y*.126f-watchRotation*Z*.037f;
            Face(wrist,p.head);
            float len=Mathf.Clamp(Vector3.Distance(wrist.position,p.head),.221f,.673f);
            wrist.localScale=Vector3.one*len*1.568f;
        }
        next-=dt;if(next>0&&hold<.021f&&(field||brief||message.text==help))return;next=.071f;
        string l="",m="",b="",footer="";
        if(field){
            if(inspect){
                Change(wristHealth,"HP  "+Mathf.CeilToInt(w.health[id]));
                Change(counter,gun.loaded+"   /   "+gun.spares+" MAG");
                Change(wristObjective,w.Objective);
            }
            if(hold>0)l=text;
            else if(!inspect&&(w.time<6.6f||w.trapped||w.lure==1||w.health[id]<40))l=w.Objective;
            if(use>=4)m=Tasks.Prompt(use,w,Tasks.Together(w,team));
            bool console=use>=0&&use<=3;
            bool busy=use>=0&&use<3&&w.blackout&&w.powered>=0&&w.powered<3&&w.powered!=use;
            if(console&&!busy)l="";
            if(use==3&&w.Inside&&!w.trapped)for(int i=0;i<4;i++)if(w.Here(i)&&Mission.InsidePen(team[i].root,-.247f))m="CLEAR THE PEN FIRST";
            if(console){
                if(busy)b=Tasks.Prompt(use,w,0);
                else if(use==3){
                    if(w.lure==1&&!w.Inside)b="Wait for the adult to enter the pen";
                    else if(GroundDistance(p.head,Plan.Switch)>1.38f&&fraction<.015f)b="Press the switch or hold X";
                }
                else if(fraction<.015f)b="Press and hold the switch, or hold X";
                else if(fraction<.998f)b=use==3?w.lure==0?"Starting the lure":"Closing the gate":"Freezing   "+Mathf.RoundToInt(fraction*100)+"%";
            }
            else if(use>=4&&pilot.tips&&fraction<.015f)
                b=use==4?"Or press the truck panel":use<9?"Or press the case switch":use<13?"Or hold a grip against their vest":"Or grip the egg";
            else if(use<4&&pilot.tips&&!(gun.atBelt&&w.time>7&&!gun.inReach)&&!inspect)b=gun.stepHint;
            if(down){
                m="DOWN    /    "+Mathf.CeilToInt(w.bleed[id])+" s";
                b="A teammate can hold X or grip your vest";
            }else{
                for(int i=0;i<4;i++)if(w.Here(i)&&w.health[i]<=0)l="OPERATOR 0"+(i+1)+" DOWN    /    "+Mathf.RoundToInt(GroundDistance(team[i].root,p.root))+" m";
                if(w.health[id]<40)footer="LOW HEALTH     /     USE A RESUPPLY CRATE";
            }
            if(pilot.tips&&use<0&&!inspect&&w.time<4.55f&&b.Length==0)b="B    Headlamp       X    Interact       Y    Panel";
            if(subtitles&&!string.IsNullOrEmpty(call))footer=call;
            if(!down){
                var threat=w.beings[0];
                var relative=threat.pos+Y*1.33f-p.head;
                if(threat.Hostile&&relative.sqrMagnitude<14.44f&&Vector3.Dot(p.headRot*Z,relative.normalized)>.511f){
                    l=m="";
                    if(gun.inHand&&!gun.handling&&gun.loaded>0)b="";
                }
            }
        }else if(!brief){
            if(hold>0)l=text;
            m=help;
            if(pilot.tips&&m.Length==0&&(gun.inHand||gun.onGround||gun.inReach||armoryHint<7.3f))b=gun.stepHint;
            if(gripHint>0&&m.Length==0&&b.Length==0&&!gun.handling)
                b="Release at your right hip to stow, or away to drop";
            if(pilot.tips&&armoryHint<5.2f&&(p.headRot*Z).y>-.675f)footer="Y   Mission panel";
        } else {
            if(host&&PlayerPrefs.GetInt("ha-briefed",0)>0)footer="HOLD X   /   SKIP BRIEFING";
            if(!host&&online)footer="SQUAD CHANNEL   /   "+operatorName;
        }
        Alert(0,l);Alert(1,m);Alert(2,b);Alert(3,footer);
    }
}
}
