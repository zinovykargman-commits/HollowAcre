using UnityEngine;
using HollowAcre.Net;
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
        "I didn't say that. Get away from it.",
        "Head count confirmed."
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
    float aloneFor,replyAfter;
    Vector3 mouth,echo;
    bool alone,clacking;
    // Local audibility and isolation are intentionally independent. One
    // operator may hear the imitation while a companion is in another shed.
    public void Witness(Mission w,PlayerPose[] team,int id,Vector3 point){
        mouth=point;alone=true;
        for(int i=0;i<4;i++)if(i!=id&&w.Here(i)&&w.health[i]>0&&
            (team[i].head-team[id].head).sqrMagnitude<40.96f){
            alone=false;return;
        }
    }
    float until,wait,endWait;
    int priority=-1,cold,near=-1,count,spoke,down,triggered,shellHeard,shellChill;
    readonly float[] nextPulse=new float[3],iceQuietUntil=new float[3];
    readonly int[] shellStage=new int[3];
    readonly bool[] frostHeard=new bool[3];
    bool sealedUp,atGate,ended,dead;
    Soundscape sound;
    public Signals(Soundscape audio){sound=audio;}
    public void Reset(Mission w){
        aloneFor=0;replyAfter=-1;clacking=false;alone=false;
        until=wait=endWait=0;priority=-1;subtitle="";cold=w.Frozen;sealedUp=w.trapped;dead=w.AdultDown;
        triggered=spoke=down=0;near=-1;count=0;atGate=ended=false;sound.QuietVoice();
        if(w.phase==Phase.Field){
            sound.BeginHunt();
            shellHeard=shellChill=0;
            for(int i=0;i<3;i++){nextPulse[i]=iceQuietUntil[i]=0;shellStage[i]=0;frostHeard[i]=false;}
        }
    }
    void Line(int idx,int rank,Vector3 origin=default,bool phantom=false){
        if(rank<priority&&until>.217f)return;
        if(!phantom&&idx<8&&(spoke&(1<<idx))!=0)return;
        if(!phantom)spoke|=1<<idx;
        priority=rank;human=!phantom;
        clacking=phantom;echo=origin;
        until=sound.Say(phantom?"mimic"+idx:"radio"+idx,!phantom,origin,phantom?.968f:1);
        subtitle=until>0?(phantom?"[ ? ]   ":"")+ (phantom?other[idx]:radio[idx]):"";
    }
    void LooseSounds(Mission w,Vector3 eye){
        for(int i=0;i<3;i++){
            var egg=w.eggs[i];
            if(!egg.live){shellStage[i]=0;frostHeard[i]=false;continue;}
            int stage=EggHandoff.TapStage(egg.left);
            bool cold=egg.frost>.028f;
            if(GroundDistance(eye,egg.spot)<9.12f){
                var origin=egg.spot+Vector3.up*.24f;
                if(!cold&&stage>shellStage[i])
                    sound.Play("beastStep"+(3+((i+stage)&1)),origin,.26f+.112f*stage,1.39f+.103f*stage,10);
                if(cold&&!frostHeard[i]&&w.time>iceQuietUntil[i]){
                    sound.Play("steam",origin,.292f,1.48f,7.72f);
                    iceQuietUntil[i]=w.time+2.17f;
                }
            }
            shellStage[i]=stage;frostHeard[i]=cold;
        }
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
    static int Listener(Mission w,int site){
        int count=0;
        for(int i=0;i<4;i++)if(w.Here(i)&&w.health[i]>0)count++;
        int selected=(w.run+site)%Mathf.Max(1,count);
        for(int i=0;i<4;i++)if(w.Here(i)&&w.health[i]>0&&selected--==0)return i;
        return -1;
    }
    public void Update(float dt,Mission w,Vector3 eye,Quaternion gaze,int slot){
        if(!w.Field)return;
        if(sound.LastSight){
            subtitle="";until=0;priority=-1;
            return;
        }
        until-=dt;wait-=dt;
        aloneFor=alone?aloneFor+dt:0;
        if(clacking&&until<=.139f){
            bool breathing=!w.deep&&w.beings[0].state==BehaviourState.Investigate&&GroundDistance(mouth,eye)<13.71f;
            if(!breathing&&sound.Calling&&w.phase==Phase.Field)sound.Play("beastClick",echo,.307f,.842f,14);
            clacking=false;
        }
        if(until<=0){subtitle="";priority=-1;}
        if(w.deep){
            int injured=0;
            for(int k=0;k<4;k++)if(k!=slot&&w.Here(k)&&w.health[k]<=0)injured|=1<<k;
            if(!w.Complete&&(injured&~down)!=0)Line(8,5);
            down=injured;
            if(w.phase==Phase.Failure&&!ended&&(endWait+=dt)>.178f){Line(7,9);ended=true;}
            if(w.phase==Phase.Success&&!ended&&(endWait+=dt)>.566f){Line(10,9);ended=true;}
            return;
        }
        if(w.Complete){
            // Allow the local fatal-edge detector to run before the operator's
            // radio asks the lost squad to answer.
            if(w.phase==Phase.Failure&&(endWait+=dt)<.175f)return;
            if(!ended){Line(w.phase==Phase.Success?6:7,9);ended=true;}
            return;
        }
        LooseSounds(w,eye);
        if(w.AdultDown&&!dead){
            dead=true;
            if(!human||priority<6){sound.QuietVoice();subtitle="";until=0;priority=-1;}
        }
        if(!dead&&w.time>1.67f&&w.time<4.6f)Line(0,0);
        if(w.Frozen>cold){cold=w.Frozen;if(!dead||cold<3)Line(cold,3);}
        if(w.lure>0&&w.Inside&&!atGate&&!w.trapped){atGate=true;Line(4,5);}
        if(!dead&&w.trapped&&!sealedUp){sealedUp=true;Line(5,6);}
        int mask=0;for(int k=0;k<4;k++)if(k!=slot&&w.Here(k)&&w.health[k]<=0)mask|=1<<k;
        if((mask&~down)!=0)Line(8,5);down=mask;
        if(dead||w.trapped||w.health[slot]<=0)return;
        var a=w.beings[0];
        if(w.ice==7){
            Vector3 sw=Plan.Switch-eye;
            if(w.lure==0&&until<=0&&aloneFor>1.71f&&(triggered&32)==0&&!a.Hostile&&
                a.state!=BehaviourState.Watch&&sw.sqrMagnitude<13&&GroundDistance(mouth,eye)<12.4f&&
                Vector3.Dot(gaze*Vector3.forward,sw.normalized)>.81f){
                triggered|=32;Line(5,1,mouth,true);
            }
            return;
        }
        // Do not start a new imitation as a watcher breaks cover. Its first
        // footfall and attack tell the operator much more than a second voice.
        if((a.state==BehaviourState.Watch||a.state==BehaviourState.Investigate)&&GroundDistance(a.pos,eye)<12||
            (a.Hostile||a.state==BehaviourState.Recover)&&GroundDistance(a.pos,eye)<7.12f)return;
        ListenToNests(w,eye);
        int site=Plan.Building(eye)-1;
        if(site>=0&&site<3&&!w.Cold(site)){
            if(near!=site){
                near=site;
                if((triggered&1<<site)==0)wait=.43f+.167f*((w.run+slot*3+site)%5);
            }
            if((triggered&(1<<site))==0&&until<.1f&&wait<=0&&w.time>5.3f){
                // The source stays in the room when a listener walks away.
                bool solitary=aloneFor>1.28f;
                if(solitary||slot==Listener(w,site)||w.Count==1){
                    bool warning=((w.run+slot+site)&1)==0;
                    int line=site==2?(warning?0:2):warning?1:3;
                    if(w.Count==3&&count==1&&site!=2)line=4;
                    var spot=Plan.Nests[site]+Y*(site==2?1.147f:.913f);
                    if((eye-spot).sqrMagnitude<130){
                        Line(line,1,spot,true);
                        triggered|=1<<site;count++;
                        if(replyAfter<0)replyAfter=w.time+until+.933f;
                    }
                }
            }
        }else near=-1;
        if(w.time>13.54f&&aloneFor>2.18f&&until<=0&&(triggered&8)==0&&
            (a.state==BehaviourState.Withdraw||a.state==BehaviourState.Listen||a.state==BehaviourState.Stalk)){
            float gap=GroundDistance(mouth,eye);
            if(gap>2.71f&&gap<10.66f){
                bool turnsAway=Vector3.Dot(gaze*Vector3.forward,(mouth-eye).normalized)<-.24f;
                if(turnsAway||a.state==BehaviourState.Withdraw){
                    bool bySwitch=(Plan.Switch-eye).sqrMagnitude<14.44f&&Vector3.Dot(gaze*Vector3.forward,(Plan.Switch-eye).normalized)>.67f;
                    triggered|=8;Line(turnsAway&&bySwitch?5:w.Count==3?4:2,1,mouth,true);
                    replyAfter=w.time+until+1.22f;
                }
            }
        }
        // A reply delivered several rooms later, or across a lunge, sounds like
        // a fresh order. Let the unanswered transmission stay unanswered instead.
        if(replyAfter>0&&w.time>replyAfter+3.2f)replyAfter=-1;
        bool safeGap=GroundDistance(mouth,eye)>7.12f;
        if(until<=0&&replyAfter>0&&w.time>replyAfter&&(triggered&16)==0&&safeGap){
            triggered|=16;Line(9,2);
        }
    }
}
}
