using System;
using System.Collections.Generic;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static HollowAcre.Letter;

namespace HollowAcre {
public enum Page { Hidden, Hub, Squad, Join, Gear, Manual, Fit, About, Field, End, Abort, Archive }
public partial class Panel {
    const string Paper="e9e8d6",Teal="bdc9ae",Pale="ceceba",Fade="a7aa9a",Orange="dbba80",Charcoal="151711",Smog="32362e";
    sealed class Target {
        public string key;public Vector2 pos,size;public Transform t;
        public Renderer surface;public TextMesh label;
        public bool accent;
    }
    readonly List<Target> buttons=new List<Target>(64);
    public Page page {get;private set;}
    public bool Visible=>page!=Page.Hidden;
    public string invite="",pin="",callsign="";
    public bool code,writingName;
    public readonly ServiceRecord record=new ServiceRecord();
    public Transform holder,face,ray,cursor;
    readonly Terminal terminal;
    readonly Pilot pilot;
    readonly CoopClient net;
    readonly Sidearm kit;
    readonly ReleaseCheck updates;
    readonly Soundscape audio;
    public Action<string> pressed;
    TextMesh status,help;
    Target lit;
    int signature;
    float nextText;
    float delay;
    public string error="";
    float z;
    public Panel(Transform t,Pilot p,Sidearm arms,CoopClient client,ReleaseCheck service,Soundscape s){
        holder=Node("Field terminal",t);pilot=p;kit=arms;net=client;updates=service;audio=s;
        terminal=new Terminal(holder);
        ray=Solid(holder,"Beam",Vector3.zero,Vector3.one,"d3caa1",1.1f);
        cursor=Solid(holder,"Cursor",Vector3.zero,Vector3.one*.014f,Paper,1.1f,PrimitiveType.Sphere);
        Glass(ray,84);Glass(cursor,85);holder.gameObject.SetActive(false);
        callsign=PlayerPrefs.GetString("ha-id","");
        if(callsign.Length<2)callsign="Echo"+UnityEngine.Random.Range(10,99);
    }
    public void Center(){
        float yaw=Kinetics.Angle(pilot.p.headRot,pilot.p.yaw);
        var f=Quaternion.Euler(0,yaw,0);
        float x=1.44f;
        var forward=f*Vector3.forward;
        if(Physics.SphereCast(pilot.p.head,.211f,forward,out var hit,x,Walls))x=Mathf.Clamp(hit.distance-.085f,1.114f,x);
        holder.SetPositionAndRotation(pilot.p.head+forward*x-Vector3.up*(x*.079f),f*Quaternion.Euler(4.1f,0,0));
        holder.localScale=Vector3.one*(x/1.44f);
    }
    public void Open(Page to,Mission w,bool center=true) {
        page=to;holder.gameObject.SetActive(Visible);
        if(!Visible)return;
        if(center)Center();
        delay=.18f;error="";Refresh(w);
    }
    static string Short(string s,int n)=>s==null?"":s.Length<=n?s:s.Substring(0,n-3)+"...";
    static string Last(string s,int n)=>s.Length<=n?s:"..."+s.Substring(s.Length-n+3);
    Transform Rect(float x,float y,float width,float height,string c,float layer=0,float depth=.004f){
        var t=Solid(face,"Inset",new Vector3(x,y,layer),new Vector3(width,height,depth),c,1.1f);
        Glass(t,26-Mathf.RoundToInt(layer*1000));return t;
    }
    TextMesh T(float x,float y,string text,float height,string color=Paper,bool heavy=true,TextAnchor anchor=TextAnchor.MiddleLeft,float layer=-.018f){
        var l=Label(face,text,new Vector3(x,y,layer),height,color,heavy,anchor);OverlayText(l);return l;
    }
    Target Add(string key,string label,float x,float y,float w,float h,bool major=false,float size=.035f){
        var b=new Target{key=key,pos=new Vector2(x,y),size=new Vector2(w,h),accent=major};
        b.t=Rect(x,y,w,h,major?Orange:Smog,-.009f);
        b.surface=b.t.GetComponent<Renderer>();
        b.label=T(x,y+.002f,label,Mathf.Min(size,w*1.345f/Mathf.Max(1,label.Length)),major?Charcoal:Paper,true,TextAnchor.MiddleCenter);
        buttons.Add(b);return b;
    }
    void Rule(float y)=>Rect(0,y,1.51f,.0023f,"565747",-.006f);
    string operationNo="SCP-3199";
    void Header(string marker,string title) {
        T(-.76f,.418f,"HOLLOW ACRE   /   "+marker,.022f,Teal,false);
        T(.758f,.418f,operationNo+"    |    "+(net.Connected?"UNIT 0"+(net.LocalId+1):"LOCAL"),.021f,Fade,false,TextAnchor.MiddleRight);
        Rule(.376f);
        T(-.758f,.299f,title,.073f,Paper);
    }
    void Back(string label="BACK",string key="back"){
        Add(key,label,.623f,-.385f,.256f,.089f,false,.033f);
    }
    void Footer(){
        T(-.751f,-.457f,"RIGHT TRIGGER   /   SELECT           Y   /   CLOSE OR RECENTER",.0178f,Fade,false);
    }
    void Crest(float x,float y,float scale){
        void Stroke(float ax,float ay,float bx,float by,float w,string color){
            var d=new Vector2(bx-ax,by-ay);
            var n=Rect(x+(ax+bx)*scale*.5f,y+(ay+by)*scale*.5f,d.magnitude*scale,w*scale,color,-.011f);
            n.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
        }
        Stroke(-.46f,-.35f,0,.45f,.093f,Teal);Stroke(0,.45f,.46f,-.35f,.093f,Teal);
        Stroke(-.46f,-.35f,-.13f,-.35f,.093f,Teal);Stroke(.13f,-.35f,.46f,-.35f,.093f,Teal);
        Stroke(-.21f,-.087f,.21f,-.087f,.065f,Teal);
        Stroke(0,-.27f,0,.09f,.059f,Orange);Stroke(-.184f,-.24f,0,.089f,.043f,Orange);Stroke(.184f,-.24f,0,.089f,.043f,Orange);
    }
    int Key(Mission w){
        unchecked{
            int h=(int)page+19*(int)w.phase;
            void Mix(int value)=>h=h*31+value;
            Mix(net.Connected?1:0);Mix(net.Connecting?1:0);Mix(net.LocalId);Mix(net.HostId);
            Mix(w.decoded);Mix(kit.weapon);Mix(kit.onGround?1:0);Mix(w.blackout?1:0);Mix(w.ice);Mix(w.deep?1:0);Mix(w.aided);Mix(w.boarded);
            if(net.Connected&&page!=Page.Join){
                for(int i=0;i<4;i++){
                    var p=net.Peers[i];
                    Mix(p==null?0:p.Name.GetHashCode());Mix(p!=null&&p.Ready?1:0);
                }
            }
            return h;
        }
    }
    public void Refresh(Mission w){
        signature=Key(w);nextText=0;operationNo=w.Case;
        if(face){face.gameObject.SetActive(false);UnityEngine.Object.Destroy(face.gameObject);}
        buttons.Clear();lit=null;
        status=help=null;
        face=Node("Page "+page,holder);
        terminal.Signal(net.Connected);
        switch(page){
        case Page.Archive:ArchivePage();break;
        case Page.Hub:
            T(-.751f,.399f,"MOBILE TASK FORCE     RECOVERY 09",.0218f,Teal,false);
            T(.749f,.399f,"FIELD TERMINAL    /    V"+Application.version,.02f,Fade,false,TextAnchor.MiddleRight);
            Rule(.352f);
            Crest(-.589f,.135f,.311f);
            T(-.342f,.209f,"HOLLOW ACRE",.114f);
            T(-.33f,.092f,"SCP-3199     /     SCP-098",.026f,Orange,false);
            T(-.735f,-.069f,"Choose a site before the briefing.",.0237f,Pale,false);
            Add("archive","FIELD TAPES    "+FieldArchive.Count+" / 6",.508f,-.066f,.482f,.081f,false,.028f);
            Add("solo","PLAY SOLO",-.496f,-.194f,.493f,.123f,true,.046f);
            Add("join","JOIN A SQUAD",.037f,-.194f,.528f,.123f,false,.043f);
            Add("fit",pilot.calibrated?"BODY FIT":"FIT FIRST",.539f,-.194f,.42f,.123f,!pilot.calibrated,.042f);
            Add("gear","ARMORY",-.562f,-.345f,.358f,.096f);
            Add("guide","CONTROLS",-.183f,-.345f,.356f,.096f);
            Add("info","UPDATES",.195f,-.345f,.356f,.096f);
            Add("hide","EXPLORE",.572f,-.345f,.355f,.096f);
            Footer();break;
        case Page.Squad:
            bool chooser=!net.Connected||net.IsHost;
            Header(net.Connected?net.IsHost?"SQUAD LEAD":"SQUAD":"SOLO","");
            if(chooser){
                Add("farm","3199   /   HOLLOW ACRE",-.496f,.296f,.516f,.096f,!w.deep,.032f);
                Add("water","098   /   LOW WATER",.014f,.296f,.465f,.096f,w.deep,.032f);
                Add("conditions",w.blackout?"BLACKOUT   /   HARD":"STANDARD   /   CHANGE",.513f,.296f,.481f,.096f,false,.0292f);
            }else{
                T(-.738f,.296f,w.Title,.057f,Paper);
                T(.736f,.296f,w.blackout?"BLACKOUT   /   HARD":"STANDARD",.032f,w.blackout?Orange:Teal,true,TextAnchor.MiddleRight);
            }
            string sub=w.deep?w.blackout?"Low power. Slow pumps. More aggressive packs.":"Start both pumps and escort two workers back to the lift.":
                w.blackout?"Limited light. One cryo unit at a time. More hatchlings.":"Freeze the nests. Pen the adult or tag its remains.";
            T(-.746f,.191f,sub,.0227f,w.blackout?Orange:Pale,false);
            int best=record.Best(w,net.Connected?net.PlayerCount:1);
            if(best>0)T(.744f,.191f,"BEST   "+Mission.Format(best),.0227f,Teal,false,TextAnchor.MiddleRight);
            for(int i=0;i<4;i++){
                float y0=.089f-.096f*i;
                Rect(-.317f,y0,.863f,.083f,i%2==0?"17282b":"132125",-.004f);
                var peer=net.Peers[i];
                bool present=peer!=null||!net.Connected&&i==0;
                string title=present?(peer!=null?peer.Name:callsign)+(i==net.LocalId?"  (YOU)":""):"--";
                T(-.721f,y0,"0"+(i+1),.024f,Fade,false);
                T(-.629f,y0,Short(title,19),.036f,present?Paper:Fade);
                bool ready=!net.Connected||peer!=null&&peer.Ready;
                if(present)T(.081f,y0,ready?"READY":"GEAR",.022f,ready?Teal:Orange,false,TextAnchor.MiddleRight);
            }
            Add("gear",kit.weapon>0?GunView.Names[kit.weapon]:"CHOOSE WEAPON",.467f,.078f,.557f,.113f,false,.039f);
            Add("fit","BODY FIT",.328f,-.057f,.276f,.096f);
            Add("guide","CONTROLS",.618f,-.057f,.263f,.096f);
            Add(kit.onGround?"recover":"hide",kit.onGround?"RETURN GUN":"EXPLORE",.328f,-.18f,.276f,.099f,false,.0302f);
            Add("archive","TAPES   "+FieldArchive.Count+"/6",.618f,-.18f,.263f,.099f,false,.0302f);
            bool lead=!net.Connected||net.IsHost&&net.AllReady;
            bool isReady=net.Connected&&net.Peers[net.LocalId].Ready;
            Add(lead?"deploy":"ready",lead?"BEGIN BRIEFING":isReady?"CANCEL READY":"READY UP",-.31f,-.352f,.872f,.12f,true,.045f);
            Add(net.Connected?"leave":"home",net.Connected?"LEAVE ROOM":"MAIN MENU",.47f,-.352f,.557f,.12f);
            Footer();break;
        case Page.Join:
            JoinPage();break;

        case Page.Gear:
            Header("EQUIPMENT","CHOOSE YOUR WEAPON");
            T(-.745f,.173f,"Selection clips a gun to your right hip. Hold grip there to draw.",.024f,Pale,false);
            Rect(-.383f,-.046f,.72f,.321f,"22251f",-.004f);
            Rect(.383f,-.046f,.72f,.321f,"22251f",-.004f);
            for(int i=0;i<2;i++){
                float left=i==0?-.693f:.071f;
                var eq=kit.weapon==i+1;
                T(left,.049f,i==0?"KESTREL  A9":"HARRIER  C4",.045f,eq?Teal:Paper);
                terminal.Print(face,i,left+.505f,.019f);
                T(left,-.022f,i==0?"15 rounds  /  semi-auto":"30 rounds  /  full-auto",.0204f,Fade,false);
                Add(i==0?"pistol":"carbine",eq?"SELECTED":i==0?"ISSUE PISTOL":"ISSUE CARBINE",left+.31f,-.137f,.625f,.086f,!eq,.032f);
            }
            T(-.739f,-.28f,"Three vest magazines. You can also pick up a gun directly at the bench.",.021f,Teal,false);
            Add("guide","RELOAD GUIDE",-.456f,-.383f,.581f,.083f);
            Back();Footer();break;
        case Page.Manual:
            Header("CONTROLS","TOUCH CONTROLLERS");
            string[] controls={"Move / run","Turn","Headlamp","Use / aid","Pick up","Stow","Fire","Support","Release mag","Draw mag","Load","Chamber","Flare","Mark / copy"};
            string[] input={"Left stick / click","Right stick","B","Press switch / hold X","Hold either grip","Let go at right hip","Trigger on gun hand","Grip fore-end","A or pull it free","Grip one on vest","Push into mag well","Pull slide or handle","Grip hip / trigger","Click right stick"};
            for(int i=0;i<14;i++){
                float x=i==12||i<6?-.743f:.033f;float y=.164f-.0648f*(i>=12?6:i%6);
                T(x,y,controls[i],.031f,Teal);
                T(x+.228f,y,input[i],.0227f,Paper,false);
            }
            T(-.742f,-.294f,"Release lit flare to throw. Left hip for flares. Gun-hand stick releases a locked bolt.",.0179f,Orange,false);
            Add("instructions",pilot.tips?"TIPS  ON":"TIPS  OFF",-.588f,-.385f,.31f,.083f,false,.03f);
            Add("subtitles",pilot.captions?"CAPTIONS  ON":"CAPTIONS  OFF",-.24f,-.385f,.355f,.083f,false,.03f);
            Add("turning",pilot.turnStyle==2?"SMOOTH TURN":pilot.turnStyle==1?"SNAP  45°":"SNAP  30°",.169f,-.385f,.413f,.083f,false,.03f);
            Back();Footer();break;
        case Page.Fit:
            Header("CALIBRATION","FIT YOUR BODY");
            T(-.741f,.152f,"Stand upright and look ahead.",.045f,Teal);
            T(-.741f,.066f,"Reach forward at shoulder height, hands shoulder-width apart.",.024f,Paper,false);
            T(-.741f,.008f,"Thumbs up. Keep both wrists straight for a second.",.024f,Pale,false);
            status=T(-.741f,-.118f,"",.048f,Orange);
            help=T(-.741f,-.218f,"",.024f,Fade,false);
            Add("refit","MEASURE AGAIN",-.464f,-.372f,.56f,.092f);
            Back("DONE");Footer();break;
        case Page.About:
            Header("RELEASES","UPDATES & CREDITS");
            T(-.746f,.181f,"GitHub    /    zinovykargman-commits / HollowAcre",.022f,Pale,false);
            status=T(-.746f,.095f,"",.032f,Teal);
            Add("update","CHECK / DOWNLOAD",-.424f,-.004f,.632f,.098f,true,.035f);
            T(-.743f,-.113f,"Quest may ask you to approve the download and installation.",.021f,Fade,false);
            Rule(-.18f);
            T(-.743f,-.22f,"SCP-3199 by bittermixin    /    scp-wiki.wikidot.com/scp-3199",.019f,Pale,false);
            T(-.743f,-.269f,"SCP-098 by DrEverettMann    /    scp-wiki.wikidot.com/scp-098",.019f,Pale,false);
            T(-.743f,-.316f,"Adapted under CC BY-SA 3.0    /    creativecommons.org/licenses/by-sa/3.0",.0176f,Teal,false);
            T(-.743f,-.387f,"Surfaces by Poly Haven   /   Barlow & IBM Plex Mono",.0182f,Fade,false);
            Back();Footer();break;
        case Page.Field:
            Header(w.blackout?"BLACKOUT":"IN THE FIELD",w.Objective);
            if(w.deep){
                for(int i=0;i<4;i++){
                    float row=.152f-.077f*i;
                    bool ok=i<2?w.Cold(i):(w.boarded&(1<<(i-2)))!=0;
                    bool moving=i>1&&(w.aided&(1<<(i-2)))!=0;
                    T(-.738f,row,i==0?"WEST PUMP":i==1?"EAST PUMP":i==2?"VOSS":"HALE",.031f,Paper);
                    T(-.267f,row,i<2?ok?w.Venting(i)?"VENTING":w.CanVent(i)?"VENT READY":"RUNNING":"OFF":ok?"IN LIFT":moving?w.Waiting(i-2)?"WAITING":"FOLLOWING":"MISSING",.0234f,ok?Teal:Orange,false);
                }
            }else for(int i=0;i<3;i++){
                float yy=.149f-.098f*i;
                T(-.737f,yy,"0"+(i+1)+"    "+Plan.Names[i],.035f,Paper);
                T(-.193f,yy,w.Cold(i)?"FROZEN":"LIVE",.025f,w.Cold(i)?Teal:Orange,false);
            }
            T(.152f,.15f,"HOLD X   /   USE OR AID",.029f,Teal);
            T(.152f,.064f,"A    Drop magazine",.024f,Pale,false);
            T(.152f,.006f,"B    Headlamp",.024f,Pale,false);
            T(.152f,-.052f,"Y    Resume",.024f,Pale,false);
            if(kit.onGround&&w.health[net.Connected?net.LocalId:0]>0)
                Add("recover","RETURN GUN TO HIP",.423f,-.163f,.577f,.085f,false,.031f);
            T(-.731f,-.183f,w.decoded<0?"TAPE   /   "+FieldArchive.Places[w.tape]:"TAPE IN HAND   /   EXTRACT",.023f,Orange,false);
            Add("hide","RESUME",-.487f,-.342f,.517f,.119f,true,.041f);
            Add("guide","CONTROLS",.015f,-.342f,.418f,.119f);
            Add("abort","LEAVE MISSION",.501f,-.342f,.489f,.119f);Footer();break;
        case Page.Abort:
            Header("CONFIRM","LEAVE THE OPERATION?");
            T(-.739f,.104f,net.Connected?"You will disconnect. The rest of the squad can continue.":"Your current mission progress will be lost.",.024f,Pale,false);
            Add("hide","STAY IN MISSION",-.38f,-.19f,.717f,.146f,true,.045f);
            Add("leave","RETURN TO ARMORY",.387f,-.19f,.717f,.146f);break;
        case Page.End:
            Header(w.blackout?"AFTER ACTION   /   BLACKOUT":"AFTER ACTION",w.Objective);
            int id=net.Connected?net.LocalId:0;
            T(-.744f,.166f,"TIME    "+Mission.Format(w.time)+(w.deep?"       RESCUED    "+Mission.Bits(w.boarded)+" / 2":"       NESTS    "+w.Frozen+" / 3")+"       CREW    "+w.Count,.028f,Teal,false);
            if(w.phase==Phase.Success&&record.seconds>0)
                T(.744f,.296f,(record.improved?"NEW BEST   ":"BEST   ")+Mission.Format(record.seconds),.0255f,record.improved?Orange:Teal,false,TextAnchor.MiddleRight);
            Rule(.107f);
            T(-.744f,.024f,"ROUNDS      "+w.fired[id]+(w.deep?"        CRABS      ":"        KILLS      ")+w.kills[id]+"        REVIVES      "+w.saved[id],.024f,Pale,false);
            if(w.phase==Phase.Success){
                string status=ServiceRecord.Route(w);
                if(w.deep)status+="    /    VENTS   "+w.vents+"    QUIET   "+Mission.Bits(w.balanced)+"/2";
                else status+="    /    FROZEN   "+w.securedEggs+"    HATCHED   "+w.escapedEggs;
                T(-.744f,-.059f,status,.024f,Paper,false);
                if(record.routeSeconds>0)
                    T(.744f,-.059f,(record.routeImproved?"NEW ROUTE BEST    ":"ROUTE BEST    ")+Mission.Format(record.routeSeconds),.0214f,Teal,false,TextAnchor.MiddleRight);
            }
            T(-.744f,-.131f,ServiceRecord.Advice(w),.0217f,Orange,false);
            T(-.744f,-.19f,w.decoded<0?"TAPE LEFT AT "+FieldArchive.Places[w.tape]:w.phase==Phase.Success?"ARCHIVED    /    "+FieldArchive.Titles[w.tape]+"       "+FieldArchive.Count+" / 6":"RECORDER LOST WITH TEAM",.0205f,Teal,false);
            if(!net.Connected||net.IsHost)Add("return","REGROUP AT ARMORY",-.369f,-.304f,.758f,.142f,true,.047f);
            else T(-.744f,-.304f,"Waiting for the squad lead",.033f,Teal);
            if(net.Connected)Add("leave","LEAVE ROOM",.466f,-.304f,.552f,.142f);
            break;
        }
        Live(w);
    }
    void JoinPage(){
        T(-.745f,.423f,"SQUAD LINK    /    PC HOST",.021f,Teal,false);
        T(.74f,.423f,"Paste the invite or type the words and PIN",.0187f,Fade,false,TextAnchor.MiddleRight);
        Add("address",invite.Length>0?Last(invite,38):"ROOM WORDS OR HOST",-.284f,.337f,.939f,.089f,!code&&!writingName,.03f);
        Add("pin",pin.Length>0?pin:"PIN",.356f,.337f,.294f,.089f,code,.033f);
        Add("paste","PASTE",.637f,.337f,.227f,.089f,false,.03f);
        string[] rows={"1234567890","qwertyuiop","asdfghjkl","zxcvbnm-.:"};
        for(int j=0;j<rows.Length;j++){
            string row=rows[j];
            for(int i=0;i<row.Length;i++){
                char ch=row[i];float x=(i-(row.Length-1)*.5f)*.122f-.122f;
                Add("!"+ch,ch.ToString().ToUpperInvariant(),x,.219f-j*.102f,.111f,.09f,false,.041f);
            }
        }
        Add("erase","DEL",.621f,.218f,.249f,.088f);
        Add("clear","CLEAR",.621f,.117f,.249f,.088f);
        Add("!#","#",.621f,.013f,.249f,.088f);
        Add("!/", "/",.621f,-.087f,.249f,.088f);
        Add("name",callsign.Length>0?callsign:"NAME",-.565f,-.192f,.387f,.077f,writingName,.03f);
        T(-.152f,-.192f,"Blank host finds a server on this Wi-Fi.",.0196f,Fade,false);
        status=T(-.743f,-.273f,"",.0206f,Orange,false);
        Add("link",net.Connecting?"CANCEL":"CONNECT",-.386f,-.377f,.732f,.102f,true,.04f);
        Add("home","BACK",.471f,-.377f,.555f,.102f);Footer();
    }


    public bool Keyboard(string key,Mission w){
        if(page!=Page.Join)return false;
        string s=writingName?callsign:code?pin:invite;
        if(key.StartsWith("!",StringComparison.Ordinal)){
            char c=key[1];
            if(writingName){if(s.Length<12&&(char.IsLetterOrDigit(c)||c=='-'))s+=c;}
            else if(code){if(s.Length<12&&char.IsDigit(c))s+=c;}
            else if(c=='#'){code=true;Refresh(w);return true;}
            else if(s.Length<97)s+=c;
        } else if(key=="clear")s="";
        else if(key=="erase"){if(s.Length>0)s=s.Substring(0,s.Length-1);}
        else if(key=="name"||key=="address"||key=="pin"){
            code=key=="pin";writingName=key=="name";Refresh(w);return true;
        } else if(key=="paste"){
            string value=(GUIUtility.systemCopyBuffer??"").Trim();
            if(value.Length>0&&value.Length<124&&value.IndexOfAny(new[]{'\r','\n',' '})<0){
                int split=value.LastIndexOf('#');
                if(split>0){invite=value.Substring(0,split).ToLowerInvariant();pin=value.Substring(split+1);writingName=code=false;}
                else if(code)pin=value;
                else invite=value.ToLowerInvariant();
            }else error="Clipboard needs a single room invite.";
            Refresh(w);return true;
        }else return false;
        if(writingName)callsign=s;else if(code)pin=s;else invite=s;
        string field=writingName?"name":code?"pin":"address";
        foreach(var b in buttons)if(b.key==field){
            Change(b.label,s.Length==0?(writingName?"NAME":code?"PIN":"ROOM WORDS OR HOST"):Last(s,38));
            b.label.characterSize=(code?.033f:.03f)*14.25f/102;
            break;
        }
        error="";return true;
    }
    public void Live(Mission w){
        if(!status)return;
        if(page==Page.Join)Change(status,Short(error.Length>0?error:net.Connecting?net.Status:net.Status=="Offline"?"Enter the room from your friend's host app.":net.Status,78));
        if(page==Page.Fit){
            Change(status,pilot.measuring?pilot.fitStatus+"   "+Mathf.Min(100,(int)(pilot.fitSeconds*95))+"%":pilot.accepted?"FIT SAVED":"READY TO MEASURE");
            Change(help,"Standing eye height    "+pilot.height.ToString("F2")+" m      Arm reach    "+(pilot.reach*100).ToString("0")+"%");
        }
        if(page==Page.About)Change(status,Short(updates.Status,60));
    }
    #if ACRE_QA
    public Vector3 PointAt(string key){
        foreach(var b in buttons)if(b.key==key)return holder.TransformPoint(new Vector3(b.pos.x,b.pos.y,-.026f));
        throw new InvalidOperationException("No control "+key+" on "+page);
    }
    #endif
    void Light(Target b,bool on){
        if(b==null)return;
        var col=on?Hex(b.accent?"ffe9b1":"4a9786"):Hex(b.accent?Orange:Smog);
        var baseCol=Hex(b.accent?Orange:Smog).linear;
        Color c=col.linear;
        Paint(b.surface,new Color(c.r/baseCol.r,c.g/baseCol.g,c.b/baseCol.b).gamma);
    }
    public void Tick(Mission w,float dt){
        if(!Visible)return;
        delay-=dt;
        if(Key(w)!=signature)Refresh(w);
        if((nextText-=dt)<=0){nextText=page==Page.Fit?.063f:.111f;Live(w);}
        var hand=pilot.r.tracked?pilot.r:pilot.l;
        Vector3 origin=hand.pose.position;
        var direction=hand.aim*Vector3.forward;
        var plane=holder.forward;
        float denom=Vector3.Dot(plane,direction);
        float t=denom>.04f?Vector3.Dot(holder.position-plane*.026f-origin,plane)/denom:-1;
        bool live=hand.tracked&&t>.01f&&t<4.55f;
        Vector3 point=origin+direction*(live?t:.32f);
        Vector3 hit=holder.InverseTransformPoint(point);
        var active=live&&Mathf.Abs(hit.x)<.837f&&Mathf.Abs(hit.y)<.519f;
        Target hover=null;
        if(active)foreach(var b in buttons){
            if(Mathf.Abs(hit.x-b.pos.x)<b.size.x*.502f&&Mathf.Abs(hit.y-b.pos.y)<b.size.y*.502f){hover=b;break;}
        }
        cursor.gameObject.SetActive(active);ray.gameObject.SetActive(hand.tracked);
        if(active){cursor.position=point;cursor.localScale=Vector3.one*(hover!=null?.021f:.014f);}
        ray.position=origin+direction*Vector3.Distance(origin,point)*.5f;
        ray.rotation=Quaternion.LookRotation(direction);
        ray.localScale=new Vector3(.0022f,.0022f,Vector3.Distance(origin,point)/holder.lossyScale.x);
        if(lit!=hover){Light(lit,false);lit=hover;Light(lit,true);if(lit!=null)hand.Pulse(.09f,.024f);}
        if(lit!=null&&hand.tap&&delay<=0) {
            var selected=lit.key;hand.Pulse(.29f,.047f);audio?.UI("confirm",.35f,1.131f);
            delay=.106f;if(!Keyboard(selected,w))pressed?.Invoke(selected);
        }
    }
}
}

