using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;
namespace HollowAcre {
public sealed class Signals {
    static readonly string[] radio={
        "Unit Nine, I hear you. Kill the light if it looks your way.",
        "First nest is cold. Two still breathing.",
        "Two down. Wait. Who else is on this channel?",
        "All three are frozen. Get the lure running. Now.",
        "It's in the pen! Drop that gate!",
        "Gate's holding. Move. Get everyone to the truck.",
        "Head count confirmed. Driver, take us home.",
        "Unit Nine, respond. Anybody there?",
        "Get to your partner. Keep that mask sealed.",
        "I didn't say that. Get away from it."
    };
    static readonly string[] other={
        "If you can hear me, I'm still in the barn.",
        "It knows my name. How does it know my name?",
        "No, don't come in here. That's not me.",
        "There's room for you in here.",
        "One. Two. Three. Who's the fourth one?",
        "Keep looking at the switch. Don't turn around."
    };
    static readonly Vector3 Y=Vector3.up;
    public string subtitle="";
    public bool human;
    float until,wait,endWait;
    int priority=-1,cold,near=-1,count,spoke,down,triggered,shellHeard,shellChill;
    readonly float[] nextPulse=new float[3];
    bool sealedUp,atGate,ended;
    Soundscape sound;
    public Signals(Soundscape audio){sound=audio;}
    public void Reset(Mission w){
        until=wait=endWait=0;priority=-1;subtitle="";cold=w.Frozen;sealedUp=w.trapped;
        triggered=spoke=down=0;near=-1;count=0;atGate=ended=false;sound.QuietVoice();
        if(w.phase==Phase.Field){
            sound.BeginHunt();
            shellHeard=shellChill=0;
            for(int i=0;i<3;i++)nextPulse[i]=0;
        }
    }
    void Line(int idx,int rank,Vector3 origin=default,bool phantom=false){
        if(rank<priority&&until>.217f)return;
        if(!phantom&&idx<8&&(spoke&(1<<idx))!=0)return;
        if(!phantom)spoke|=1<<idx;
        priority=rank;human=!phantom;
        until=sound.Say(phantom?"mimic"+idx:"radio"+idx,!phantom,origin,phantom?.968f:1);
        subtitle=until>0?(phantom?"[ ? ]   ":"")+ (phantom?other[idx]:radio[idx]):"";
    }
    void ListenToNests(Mission w,Vector3 eye){
        for(int i=0;i<3;i++){
            int bit=1<<i;
            if(w.Cold(i)||(shellChill&bit)!=0||w.time<nextPulse[i])continue;
            if((Plan.Nests[i]-eye).sqrMagnitude>51.84f)continue;
            bool stressed=w.chill[i]>.16f;
            if(!stressed&&(shellHeard&bit)!=0)continue;
            // Same rising pulse that moves the shell cluster in Containment.
            if(Mathf.Sin(w.time*(2.04f+i*.184f)+i*4.3f)<.931f)continue;
            nextPulse[i]=w.time+1.64f;
            shellHeard|=bit;
            if(stressed)shellChill|=bit;
            sound.InShell(i,stressed);
        }
    }
    public void Update(float dt,Mission w,Vector3 eye,Quaternion gaze,int slot){
        if(!w.Field)return;
        if(sound.LastSight){
            subtitle="";until=0;priority=-1;
            return;
        }
        until-=dt;wait-=dt;
        if(until<=0){subtitle="";priority=-1;}
        if(w.Complete){
            // Allow the local fatal-edge detector to run before the operator's
            // radio asks the lost squad to answer.
            if(w.phase==Phase.Failure&&(endWait+=dt)<.175f)return;
            if(!ended){Line(w.phase==Phase.Success?6:7,9);ended=true;}
            return;
        }
        if(w.time>1.67f&&w.time<4.6f)Line(0,0);
        if(w.Frozen>cold){cold=w.Frozen;Line(cold,3);}
        if(w.lure>0&&w.Inside&&!atGate&&!w.trapped){atGate=true;Line(4,5);}
        if(w.trapped&&!sealedUp){sealedUp=true;Line(5,6);}
        int mask=0;for(int k=0;k<4;k++)if(k!=slot&&w.Here(k)&&w.health[k]<=0)mask|=1<<k;
        if((mask&~down)!=0)Line(8,5);down=mask;
        if(w.trapped||w.ice==7||w.health[slot]<=0)return;
        ListenToNests(w,eye);
        int site=Plan.Building(eye)-1;
        if(site>=0&&site<3&&!w.Cold(site)){
            if(near!=site){
                near=site;
                if((triggered&1<<site)==0)wait=.457f;
            }
            if((triggered&(1<<site))==0&&until<.16f&&wait<=0){
                int line=site==2?2:count==0?0:1;
                if(w.run%2==0)line=site==2?3:count==0?1:5;
                if(w.Count==3&&count==1&&site!=2)line=4;
                Vector3 side=gaze*Vector3.right;
                Vector3 spot=line==5?eye-gaze*Vector3.forward*1.041f+side*.388f:
                    Plan.Nests[site]+Y*1.72f+side*(site==1?-.946f:1.314f);
                Line(line,1,spot,true);
                triggered|=1<<site;count++;
            }
        }else near=-1;
        var a=w.beings[0];
        if(w.time>25&&count>0&&until<=0&&GroundDistance(a.pos,eye)<5.51f&&(triggered&8)==0&&a.state==BehaviourState.Listen){
            int j=w.Count==3?4:3;
            triggered|=8;Line(j,1,a.pos+Y*2.454f,true);
        }
        if(w.time>28&&count>0&&until<=0&&(triggered&8)!=0&&(triggered&16)==0){
            triggered|=16;Line(9,2);
        }
    }
}
}
