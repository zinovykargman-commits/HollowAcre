using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
public static class FieldArchive {
    public static readonly string[] Titles={"UNDER THE FENCE","SIX EGGS","RAIN ON TIN","TWO HALES","A LITTLE CIRCLE","KNOCK TWICE"};
    public static readonly string[] Places={"WORKSHOP","EAST RUNOFF","GRAIN YARD","NORTH RETURN","EAST HEADER","WEST AISLE"};
    public static readonly string[][] Words={
        new[]{"I rolled the flare under the fence.","It followed the light.","Then it looked where I'd thrown it from."},
        new[]{"There are six eggs in the photograph.","I count five in the straw.","Something's ticking in my bag."},
        new[]{"We waited for the rain to stop.","We could still hear it on the roof.","One foot at a time."},
        new[]{"Hale says he's trapped in the pipe.","Hale is standing right here,","listening to himself."},
        new[]{"I lit a flare on the steps.","They kept a little circle round it.","They knew how long it would last."},
        new[]{"I asked the men to knock twice","if they could hear me.","Every drain in the building knocked twice."}
    };
    static readonly Vector2[] Breaks={new(3.92f,7.17f),new(3.06f,7.25f),new(3.56f,7.5f),new(5.15f,7.64f),new(3.58f,7.02f),new(2.41f,6.01f)};
    public static int Line(int n,float t)=>t<Breaks[n].x?0:t<Breaks[n].y?1:2;
    static readonly Vector3[] Pad={
        new(-17.97f,0,-15.66f),new(20.17f,0,9.38f),new(-10.8f,0,14.51f),
        new(-4.55f,0,19.42f),new(17.72f,0,-13.71f),new(-19.16f,0,10.34f)
    };
    static readonly float[] Yaw={-38,104,-37,5,116,-81};
    public static Quaternion Turn(int n)=>Quaternion.Euler(0,Yaw[n],0);
    public static Vector3 Base(int n){
        var p=Pad[n];p.y=Yard.Grade(p.x,p.z);return p;
    }
    public static Vector3 Key(int n)=>Base(n)+Turn(n)*new Vector3(.107f,.872f,-.176f);
    static int unlocked=-1;
    static readonly int[] cursor={-1,-1};
    public static int Mask {
        get {
#if ACRE_QA
            if(unlocked<0)unlocked=0;
#else
            if(unlocked<0)unlocked=PlayerPrefs.GetInt("ward-tapes",0)&63;
#endif
            return unlocked;
        }
    }
    public static int Count=>Mission.Bits(Mask&7)+Mission.Bits(Mask>>3);
    public static bool Saved(int n)=>(Mask&(1<<n))!=0;
    public static void Keep(int n){
        if(n<0||n>5||Saved(n))return;
        unlocked=Mask|(1<<n);
#if !ACRE_QA
        PlayerPrefs.SetInt("ward-tapes",unlocked);
        PlayerPrefs.Save();
#endif
    }
    public static int Choose(bool deep){
        int j=deep?1:0;
#if !ACRE_QA
        if(cursor[j]<0)cursor[j]=Clamp(PlayerPrefs.GetInt("ward-next-"+j,0),0,2);
#endif
        int v=Max(cursor[j],0);
        for(int i=0;i<3&&Saved(j*3+v);i++)v=(v+1)%3;
        cursor[j]=(v+1)%3;
#if !ACRE_QA
        PlayerPrefs.SetInt("ward-next-"+j,cursor[j]);PlayerPrefs.Save();
#endif
        return j*3+v;
    }
}
public partial class Simulation {
    void BeaconTick(float dt){
        var w=state;
        if(w.spareSignal>=0&&w.signals[w.spareSignal].mode==5){
            w.signals[w.spareSignal]=new SignalStick();w.spareSignal=-1;
        }
        if(w.decoded>=0)return;
        var key=FieldArchive.Key(w.tape);
        if(w.time>=w.nextPulse){w.pulseAt=w.time;w.nextPulse=w.time+7.82f+.73f*(w.tape%3);}
        // Retain the first hand on the switch. A second operator may take over
        // while the motor is running, but two hands cannot double the speed.
        int owner=-1;
        for(int l=-1;l<4;l++){
            int i=l==-1?w.reader:l;
            if(i<0||!w.Here(i)||action[i]!=24||w.health[i]<=0||expiry[i]<w.time)continue;
            if((key-team[i].head).sqrMagnitude>4.74f||GroundDistance(team[i].root,key)>1.79f||
               Physics.Linecast(team[i].head,key,Walls,QueryTriggerInteraction.Ignore))continue;
            owner=i;break;
        }
        w.reader=owner;
        w.transfer=Clamp01(w.transfer+dt*(owner>=0?.5f:-.697f));
        if(w.transfer<1)return;
        w.decoded=w.tape;w.copiedAt=w.time;w.spareSignal=owner;action[owner]=-1;
        if(!w.deep)Noise(owner,key,15.2f);
        else if(w.noiseUntil<w.time+.42f){w.noise=Flat(key);w.noiseUntil=w.time+1.91f;}
    }
}
public partial class Panel {
    public int selected=-1;
    void ArchivePage(){
        Header("E. WARD     /     SURVEY UNIT","FIELD RECORDINGS");
        T(.74f,.296f,FieldArchive.Count+"   /   6   RECOVERED",.0223f,Teal,false,TextAnchor.MiddleRight);
        for(int n=0;n<6;n++){
            int c=n/3;int row=n%3;
            float x=c==0?-.389f:.389f;
            if(row==0)T(x-.356f,.178f,c==0?"HOLLOW ACRE":"LOW WATER",.022f,Orange,false);
            var y=.092f-row*.103f;
            if(FieldArchive.Saved(n))Add("replay"+n,"0"+(n+1)+"     "+FieldArchive.Titles[n],x,y,.718f,.087f,selected==n,.0325f);
            else {
                Rect(x,y,.718f,.087f,"21241f",-.003f);
                T(x-.329f,y,"0"+(n+1)+"    /    "+FieldArchive.Places[n],.0223f,Fade,false);
                T(x+.327f,y,"LOST",.0202f,Fade,false,TextAnchor.MiddleRight);
            }
        }
        Rule(-.191f);
        if(selected>=0&&FieldArchive.Saved(selected)){
            bool answer=selected==5&&reply>=4;
            T(-.742f,-.245f,answer?"E. WARD     /     RETURN CHANNEL":"0"+(selected+1)+"   /   "+FieldArchive.Titles[selected],.0278f,Orange);
            var transcript=answer?new[]{"Stop. Don't knock again.","I sealed that door from the outside.","I'm still out here."}:FieldArchive.Words[selected];
            for(int i=0;i<3;i++)T(-.74f,-.305f-i*.048f,transcript[i],.0216f,Paper,false);
            ReturnPanel();
        }else{
            T(-.744f,-.244f,"Follow the double chirp. One recorder per deployment.",.0225f,Paper,false);
            T(-.744f,-.307f,"Hold the yellow key for a spare flare. The sound carries.",.0225f,Pale,false);
            T(-.744f,-.371f,FieldArchive.Count==6?"Tape 06 still has an open return channel.":"Extract to keep the tape for your squad.",.0225f,Teal,false);
        }
        Back();
    }
}
}
