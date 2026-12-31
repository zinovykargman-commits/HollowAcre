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
    readonly SurveyMeter survey;
    readonly TextMesh region,legend;
    int visibleTask=-1;
    bool inContact;
    static string RescueLine(Mission w,PlayerPose[] team,int id,bool compact=false){
        int partner=-1;float least=1000;
        for(int i=0;i<4;i++)if(i!=id&&w.Here(i)&&w.health[i]<=0&&w.bleed[i]<least){
            least=w.bleed[i];partner=i;
        }
        if(partner<0)return "";
        var to=w.DownAt(partner,team)-team[id].root;
        int metres=Mathf.RoundToInt(Flat(to).magnitude);
        if(compact){
            var side=Compass[(Mathf.RoundToInt(Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg/45)+8)%8];
            string location=metres<2?"CLOSE":side+" "+metres+"m";
            return "AID 0"+(partner+1)+"  "+location+"  "+Mathf.CeilToInt(least)+"s";
        }
        if(metres<2)return "0"+(partner+1)+"   BESIDE YOU   /   "+Mathf.CeilToInt(least)+" s";
        float angle=Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg;
        return "0"+(partner+1)+"   "+Compass[(Mathf.RoundToInt(angle/45)+8)%8]+"  "+metres+" m   /   "+Mathf.CeilToInt(least)+" s";
    }
    static readonly string[] Compass={"N","NE","E","SE","S","SW","W","NW"};
    readonly Transform[] contrast=new Transform[4];
    readonly TextMesh[] alerts;
    readonly MeshRenderer[] alertRenderers=new MeshRenderer[4];
    readonly float[] bandHeight={.073f,.074f,.051f,.054f};
    string text;
    float hold,direction=0,next,armoryHint,raise,gripHint,clearUntil;
    bool armoryStation;
    bool started;
    public bool subtitles=true;
    public string call;
    static readonly float[] lowTimes={.2f,4.03f,8.18f,12.57f,16.17f,20.12f,25.68f,31.09f,36.15f};
    static readonly string[] lowLines={
        "New assignment. North spillway,\njust below the rail bridge.",
        "Two maintenance men went down to clear a screen.\nThey never came back.",
        "Their last call was a man\nasking us to open the lift.",
        "Then we heard the same call\nfrom inside a pipe.",
        "Surgeon crabs. They hunt in packs\nand copy what they hear.",
        "Start both pumps. West intake, east gallery.\nThat'll bring the water down.",
        "Check the two north rooms. Get close,\ntreat the men, then walk them back here.",
        "Keep somebody watching the vents.\nIf one lets you see it, look behind you.",
        "Get both men to the lift. Count your people\nbefore you hit that switch."
    };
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
        Solid(wrist,"Backing",new Vector3(0,0,.006f),new Vector3(.376f,.18f,.005f),"0d1c20",1.1f);
        Solid(wrist,"Band",new Vector3(-.011f,0,0),new Vector3(.0015f,.155f,.004f),"5b7974",1.1f);
        region=Label(wrist,"",new Vector3(.004f,.061f,-.003f),.0188f,White,true,TextAnchor.MiddleLeft);
        wristHealth=Label(wrist,"",new Vector3(.004f,.023f,-.003f),.015f,Mint,true,TextAnchor.MiddleLeft);
        counter=Label(wrist,"",new Vector3(.172f,.023f,-.003f),.014f,White,true,TextAnchor.MiddleRight);
        wristObjective=Label(wrist,"",new Vector3(.004f,-.018f,-.003f),.0114f,Amber,true,TextAnchor.MiddleLeft);
        legend=Label(wrist,"",new Vector3(.004f,-.061f,-.003f),.0089f,Grey,false,TextAnchor.MiddleLeft);
        foreach(var v in frame.GetComponentsInChildren<TextMesh>(true))OverlayText(v);
        foreach(var v in wrist.GetComponentsInChildren<TextMesh>(true))OverlayText(v);
        foreach(var v in frame.GetComponentsInChildren<MeshFilter>(true))Glass(v.transform,v.name=="Fill"||v.name=="Tag"?32:20);
        foreach(var v in wrist.GetComponentsInChildren<MeshFilter>(true))Glass(v.transform,v.name=="Band"?32:20);
        survey=new SurveyMeter(wrist);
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
    float promptScale=1;
    void Alert(int i,string s){
        var tx=alerts[i];var back=contrast[i];
        float emphasis=i==1?promptScale:1;
        bool changed=i==1&&Mathf.Abs(tx.transform.localScale.x-emphasis)>.001f;
        if(tx.text==s&&!changed)return;
        if(changed)tx.transform.localScale=Vector3.one*emphasis;
        tx.text=s;
        bool visible=!string.IsNullOrEmpty(s);
        if(back.gameObject.activeSelf!=visible)back.gameObject.SetActive(visible);
        if(!visible)return;
        float width=alertRenderers[i].localBounds.size.x;
        if(width<.01f)width=s.Length*(i<2?.018f:.0158f);
        back.localScale=new Vector3(width*1.143f*emphasis+.063f,bandHeight[i]*emphasis,1);
    }
    public void Show(string line,float sec=2.27f){text=line;hold=sec;}
    public void DemonstrateGrip(){gripHint=2.7f;next=0;}
    public void Hide(){started=false;raise=armoryHint=next=gripHint=clearUntil=0;frame.gameObject.SetActive(false);wrist.gameObject.SetActive(false);hold=0;}
    public void Tick(float dt,Mission w,Pilot pilot,Sidearm gun,PlayerPose[] team,int id,int use,string help,bool menu,bool host,bool online,string operatorName,bool physical){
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
            var marks=w.deep?lowTimes:cues;
            int i=0;while(i<marks.Length-1&&w.time>marks[i+1])i++;
            Change(caption,w.deep?lowLines[i]:lines[i]);
        }
        bool down=w.health[id]<=0;
        float fraction=field?Tasks.Fraction(use,w):0;
        if(field&&use>=5&&use<9)fraction=w.packing[id];
        bool working=field&&!down&&use>=0&&physical;
        bool showBar=field&&(use>3||w.deep&&use>=0||use==3&&w.AdultDown)&&fraction>.003f&&fraction<1&&!(working&&w.deep&&use<4);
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
        bool raised=field&&!down&&!pilot.l.reserved&&!pilot.r.reserved&&use<0&&Vector3.Distance(p.head,watchHand)<.66f&&watchHand.y>p.head.y-.269f
            &&Vector3.Dot(p.headRot*Z,(watchHand-p.head).normalized)>.791f&&!gun.handling;
        raise=raised?Mathf.Min(.19f,raise+dt):0;
        bool inspect=raise>=.132f;
        if(wrist.gameObject.activeSelf!=inspect){wrist.gameObject.SetActive(inspect);next=0;}
        if(inspect){
            var pos=watchHand+Y*.122f-watchRotation*Z*.037f;
            var to=pos-p.head;
            float len=Mathf.Clamp(to.magnitude,.374f,.721f);
            wrist.position=p.head+to.normalized*len;
            Face(wrist,p.head);
            wrist.localScale=Vector3.one*len*1.529f;
        }
        if(use!=visibleTask||physical!=inContact){next=0;visibleTask=use;inContact=physical;}
        next-=dt;if(next>0&&hold<.021f&&(field||brief||message.text==help))return;next=.071f;
        promptScale=1;
        string l="",m="",b="",footer="";
        if(field){
            if(inspect){
                Change(wristHealth,"HP  "+Mathf.CeilToInt(w.health[id]));
                Change(counter,gun.loaded+"   /   "+gun.spares+" MAG");
                Change(region,SurveyMeter.Area(w,p.root));
                var purpose=w.Objective;
                Change(wristObjective,purpose.Replace("     ","  "));
                wristObjective.characterSize=Mathf.Min(.0114f,.265f/Mathf.Max(1,wristObjective.text.Length))*14.25f/102;
                var aid=RescueLine(w,team,id,true);
                Change(legend,aid.Length!=0?aid:"N UP  /  "+Mission.Format(w.time)+"  /  "+w.Count+" OP");
                legend.characterSize=.0089f*14f/68*Mathf.Min(1,18f/Mathf.Max(1,aid.Length));
                legend.color=Hex(aid.Length!=0?Amber:Grey);
                survey.Update(w,team,id);
            }
            if(hold>0)l=text;
            else if(!inspect&&(w.time<6.6f||w.trapped||w.lure==1||w.health[id]<40))l=w.Objective;
            if(use>=4)m=Tasks.Prompt(use,w,Tasks.Together(w,team));
            bool console=use>=0&&use<=3;
            bool busy=!w.deep&&use>=0&&use<3&&w.blackout&&w.powered>=0&&w.powered<3&&w.powered!=use;
            if(console&&!busy)l="";
            if(!w.deep&&use==3&&!w.AdultDown&&w.Inside&&!w.trapped)for(int i=0;i<4;i++)if(w.Here(i)&&Mission.InsidePen(team[i].root,-.247f))m="CLEAR THE PEN FIRST";
            if(console){
                if(w.deep){
                    m=Tasks.Prompt(use,w,id);
                    if(use>=2&&w.Following(use-2)){
                        bool waiting=w.Waiting(use-2);
                        string name=use==2?"VOSS":"HALE";
                        l=m="";
                        string order=waiting||w.escort[use-2]!=id?"FOLLOW ME":"WAIT HERE";
                        b=name+"    /    "+order+"     "+(pilot.tips?"GRIP SHOULDER OR HOLD X":"HOLD X");
                    }else if(use<2&&w.Cold(use)){
                        if(fraction>.01f)m="OPENING VENT    "+Mathf.RoundToInt(fraction*100)+"%";
                        else if(pilot.tips){l="";m="";b="HOLD X TO LURE THE PACK   /   LAMP OFF, THEN MOVE";}
                    }else if(fraction>.01f)b=(use<2?"Priming pump   ":"Applying dressing   ")+Mathf.RoundToInt(100*fraction)+"%";
                    else if(pilot.tips)m=use<2?"PRESS AND HOLD STARTER   /   OR HOLD X":"GRIP THE DRESSING   /   OR HOLD X";
                }
                else if(busy)b=Tasks.Prompt(use,w,0);
                else if(use==3){
                    if(w.AdultDown)b=fraction<.015f?"Hold X near the body, or grip the torso":"Tagging remains   "+Mathf.RoundToInt(fraction*100)+"%";
                    else if(w.lure==1&&!w.Inside)b="Wait for the adult to enter the pen";
                    else if(GroundDistance(p.head,Plan.Switch)>1.38f&&fraction<.015f)b="Press the switch or hold X";
                }
                else if(fraction<.015f)b="Press and hold the switch, or hold X";
                else if(fraction<.998f)b=use==3?w.lure==0?"Starting the lure":"Closing the gate":"Freezing   "+Mathf.RoundToInt(fraction*100)+"%";
            }
            else if(use>=4&&pilot.tips&&fraction<.015f)
                b=use==4?(w.deep?"Or press the lift switch":"Or press the truck panel"):use<9?"Or press the case switch":use<13?"Grip vest to drag. Hold still to revive.":"Or grip the egg";
            else if(use<4&&pilot.tips&&!(gun.atBelt&&w.time>7&&!gun.inReach)&&!inspect)b=gun.stepHint;
            if(use>=5&&use<9&&!inspect){
                // Leave the painted lid readable. Critical squad calls below
                // still take precedence over this local interaction.
                if(working&&w.deep)l="";
                if(fraction>0){
                    m="QUIET REFILL    /    "+Mathf.RoundToInt(100*fraction)+"%";
                    b="Keep the magazine against the case";
                }else if(gun.partialMag){
                    int add=gun.capacity-gun.heldCount;
                    m="HOLD MAG AT CASE    /    +"+add+(add==1?" ROUND":" ROUNDS");
                    b=w.deep&&ServiceRecord.Clean(w)?"Refilling ends a clean run":"Quiet refill    /    X opens the full case";
                }else if(pilot.tips)b="Loud case   /   Hold a partial mag here for quiet refill";
            }
            if(use<0&&!inspect&&!string.IsNullOrEmpty(help)){m=help;b="";}
            if(w.deep&&!down&&use<0&&!inspect&&w.pumps!=3&&(GroundDistance(w.evac[0],p.root)<1.95f||GroundDistance(w.evac[1],p.root)<1.95f))
                m="LOWER THE WATER FIRST";
            if(use>=9&&use<13&&w.Towed(use-9)&&w.towing[use-9]==id){
                m="CARRYING   /   0"+(use-8);b="Stay still to revive";
            }
            if(down){
                m="DOWN    /    "+Mathf.CeilToInt(w.bleed[id])+" s";
                b=w.Towed(id)?"A teammate is pulling you to cover":"A teammate can hold X or grip your vest";
            }else{
                if(!inspect){
                    var injury=RescueLine(w,team,id);
                    if(injury.Length>0)l="DOWN    /    "+injury;
                }
                if(w.health[id]<40)footer="LOW HEALTH     /     USE A RESUPPLY CRATE";
            }
            if(pilot.tips&&use<0&&!inspect&&l.Length==0&&hold<=0&&w.time>7.57f&&w.time<11.27f&&m.Length==0&&b.Length==0)b="Raise your free hand for the map";
            if(subtitles&&!string.IsNullOrEmpty(call))footer=call;
            if(!down){
                string rescueHeader=l.StartsWith("DOWN    /")?l:null;
                for(int n=0;n<w.beings.Length;n++){
                    var threat=w.beings[n];
                    if(!threat.Alive||(!threat.Hostile&&threat.state!=BehaviourState.Watch&&threat.state!=BehaviourState.Investigate&&threat.state!=BehaviourState.Recover))continue;
                    var relative=threat.pos+Y*(w.deep?.37f:n==0?1.64f:.717f)-p.head;
                    bool adult=!w.deep&&n==0;
                    if(relative.sqrMagnitude>(adult?116:22))continue;
                    if(Vector3.Dot(p.headRot*Z,relative.normalized)<.515f||Physics.Linecast(p.head,p.head+relative,Walls))continue;
                    clearUntil=w.time+(adult?.914f:.57f);
                    break;
                }
                // Keep the hint clear if a post briefly crosses the sight
                // line. Retain subtitles, door interlocks and partner rescue.
                if(w.time<clearUntil){
                    if((use<9||use>=13)&&use!=4){l=m="";if(fraction<.02f)b="";}
                    if(string.IsNullOrEmpty(call)||!subtitles)footer="";
                }
                // A hand already on the mechanism needs no button prompt.
                // Both pumps and both cuffs show their own progress in the world.
                if(working){
                    if(w.deep&&use<4){
                        if(use>=2&&w.Following(use-2)){l=m="";b=fraction>.05f?"SIGNAL    "+Mathf.RoundToInt(100*fraction)+"%":"";}
                        else m=b="";
                    }
                    else if(use==4&&Tasks.Together(w,team)==w.Count)m=b="";
                    else if(use>=5&&use<9){
                        m="";
                        b=fraction>.01f?"QUIET    +"+(gun.capacity-gun.heldCount)+"    /    "+Mathf.RoundToInt(fraction*100)+"%"+(w.deep&&ServiceRecord.Clean(w)?"    /    ENDS CLEAN RUN":""):"";
                    }
                    else if(use>=13)m=b="";
                    else if(use>=9&&use<13&&!w.Towed(use-9)){m="REVIVING    0"+(use-8);b="";}
                }
                if(!w.deep&&use==w.TimedNest&&!w.Cold(use)&&!inspect&&rescueHeader==null){
                    if(w.Timing&&!(w.blackout&&w.powered>=0&&w.powered!=use&&w.powered<3)){
                        b=w.Latched?"AUTO FREEZE   /   "+Mathf.RoundToInt(100*fraction)+"%":"AUTO START IN   "+Mathf.CeilToInt(w.timerAt-w.time)+" S   /   MOVE CLEAR";
                    }else if(!w.Timing&&w.time>=clearUntil&&fraction<.015f&&pilot.tips){
                        b="Press the top or hold X    /    Pull yellow bar for delay";
                    }
                }
                if(w.deep&&use>=0&&use<2&&!w.Cold(use)){
                    if(w.Surging(use)){
                        m=(w.sharedStart&(1<<use))!=0?"ALL RELEASE FOR QUIET START":"RELEASE FOR A QUIET START";b="";promptScale=1.49f;
                    }else if(w.Cushioned(use)){
                        m=working?"":"PRESS AGAIN    /    QUIET START";b="";promptScale=1.38f;
                    }else if(w.Knocked(use)){
                        m=use==0?"WEST GRILLE    /    HOLD TO FINISH":"EAST GRILLE    /    HOLD TO FINISH";b="";promptScale=1.27f;
                    }else if(pilot.tips&&fraction>.019f){
                        m="WATCH THE NEEDLE";b="";promptScale=1.36f;
                    }
                }
                if(rescueHeader!=null)l=rescueHeader;
                if(w.deep&&w.boarded==3){
                    if(!Tasks.InsideLift(p)&&GroundDistance(LowWater.Exit,p.root)<5.28f){
                        m=p.root.z> -19.26f?"STEP CLEAR OF THE DOOR":"MOVE INSIDE THE LIFT";
                        if(p.root.z<= -19.26f&&p.root.z> -22.51f&&Mathf.Abs(p.root.x)<2.413f)m="KEEP HANDS CLEAR OF GATE";
                        b="";
                    }else if(use==4&&Tasks.Together(w,team)<w.Count)b="Wait for the whole squad";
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
            if(host&&PlayerPrefs.GetInt(w.BriefKey,0)>0)footer="HOLD X   /   SKIP BRIEFING";
            if(!host&&online)footer="SQUAD CHANNEL   /   "+operatorName;
        }
        // Keep instructions above the hardware. The lower line crosses
        // cabinet legends when looking down at a control at arm's length.
        if(field&&use>=0&&use<=3&&!w.deep&&!down){
            if(use==w.TimedNest&&b.Length>0&&!l.StartsWith("DOWN")&&(w.Timing||!working&&fraction<.015f)){l=b;b="";}
            else if(working&&!(use==3&&w.AdultDown)){b="";}
            else if(b.Length>0&&m.Length==0){m=b;b="";}
        }
        if(field&&use>=13&&m.Length>0&&pilot.tips&&!working){m="GRIP EGG    /    HOLD X TO FREEZE";b="";}
        Alert(0,l);Alert(1,m);Alert(2,b);Alert(3,footer);
    }
}
}
