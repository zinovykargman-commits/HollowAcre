using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
// One person talks at a time on this headset. The recording follows the mask.
// The echo is a different source in the room and can be located by turning.
public sealed class ShiftRadio {
    readonly AudioSource voice;
    readonly AudioLowPassFilter mask;
    readonly AudioClip[] clips=new AudioClip[11];
    readonly int[] said={0,0};
    readonly float[] helped=new float[2],called=new float[2];
    static readonly string[] text={
        "Hey! In here. In the change room.",
        "It was using my voice before I ever said a word.",
        "Okay. I can walk. I'm right behind you.",
        "Keep an eye on that pipe, will you?",
        "I'm in. I'm in.",
        "Please. By the tank. I can't feel my fingers.",
        "Don't answer them. That's how they find you.",
        "That'll hold. Help me up.",
        "How many of you came down here?",
        "Get me out of this place.",
        "In here."
    };
    public string words{get;private set;}="";
    public bool speaking=>left>0;
    public int total{get;private set;}
    internal bool SpeakingAt(int index)=>left>.025f&&talker==index;
    int last=-1,talker=-1;
    float left,prior,inspect;
    bool echoed,covered;
    float heardAt=-100;
    int copySource=-1;
    public ShiftRadio(Transform root){
        voice=Node("Shift / mask",root).gameObject.AddComponent<AudioSource>();
        voice.playOnAwake=false;voice.priority=24;voice.dopplerLevel=0;
        voice.spatialBlend=.935f;voice.minDistance=2.41f;voice.maxDistance=13.7f;
        voice.rolloffMode=AudioRolloffMode.Linear;
        mask=voice.gameObject.AddComponent<AudioLowPassFilter>();
        mask.cutoffFrequency=13920;mask.lowpassResonanceQ=1;
        for(int j=0;j<10;j++)clips[j]=Resources.Load<AudioClip>("Audio/"+(j<5?"voss":"hale")+(j%5));
        clips[10]=Resources.Load<AudioClip>("Audio/ductAnswer");
    }
#if ACRE_QA
    internal void PreviouslyTreated(int worker,float t){
        helped[worker]=t-5;said[worker]|=7;
    }
#endif
    public void Reset(){
        words="";voice.Stop();last=talker=-1;left=prior=inspect=0;echoed=covered=false;
        heardAt=-100;copySource=-1;
        said[0]=said[1]=0;total=0;
        for(int j=0;j<2;j++)helped[j]=called[j]=-200;
    }
    bool Play(int j,int which,Vector3 at,float time){
        int key=which==10?10:j*5+which;
        if(!clips[key])return false;
        if(which<5)said[j]|=1<<which;
        voice.transform.position=at;voice.clip=clips[key];voice.volume=which==10?.872f:.716f;
        voice.pitch=1;voice.Play();total++;
        talker=which==10?-1:j;
        words=(talker<0?"":j==0?"VOSS    ":"HALE    ")+text[key];
        left=clips[key].length;inspect=0;
        if(which==0)called[j]=time;
        return true;
    }
    public void Tick(Mission w,PumpWorker[] men,Vector3 ear,float dt,bool interrupted){
        if(w.run!=last||w.time<prior-.42f){Reset();last=w.run;}
        prior=w.time;
        if(w.phase!=Phase.Field||interrupted){
            voice.Stop();words="";talker=-1;left=-.09f;return;
        }
        if(copySource>=0&&(!w.Calling(copySource)||w.answeringAt!=heardAt)){
            voice.Stop();left=-.12f;copySource=-1;words="";
        }
        if(w.listener>=0&&heardAt!=w.answeringAt&&w.time-w.answeringAt<1.78f){
            var animal=w.beings[w.listener];var p=animal.pos+Vector3.up*.366f;
            int j=w.borrowed;
            int key=j*5+2;
            if((ear-p).sqrMagnitude<13.25f*13.25f&&clips[key]){
                copySource=w.listener;heardAt=w.answeringAt;echoed=true;
                float age=Max(0,w.time-heardAt);
                voice.Stop();voice.transform.position=p;voice.clip=clips[key];
                voice.pitch=.953f;voice.volume=.85f;voice.time=Min(age*.953f,voice.clip.length-.027f);
                voice.Play();talker=-1;total++;inspect=0;
                words="[ ? ]   "+text[key];left=(voice.clip.length-voice.time)/.953f;
            }
        }
        left-=dt;
        if(left<=0){words="";copySource=-1;}
        if(left>0){
            if(talker>=0)voice.transform.position=men[talker].face.position;
            var to=voice.transform.position;
            if((inspect-=dt)<=0){
                inspect=.106f;
                covered=(ear-to).sqrMagnitude>2.25f&&Physics.Linecast(ear,to,Walls);
            }
            mask.cutoffFrequency=Lerp(mask.cutoffFrequency,covered?1226:13672,Damp(14,dt));
            bool silence=talker>=0&&w.Waiting(talker);
            voice.volume=Lerp(voice.volume,silence?0:covered?.446f:talker<0?.864f:.739f,Damp(silence?32:14,dt));
            if(silence&&voice.volume<.016f){voice.Stop();left=0;words="";talker=-1;}
        }
        for(int j=0;j<2;j++)if((w.aided&(1<<j))!=0&&helped[j]<0)helped[j]=w.time;
        if(left>-.43f||w.pumps!=3)return;
        int nearest=GroundDistance(ear,w.evac[0])<GroundDistance(ear,w.evac[1])?0:1;
        for(int k=0;k<2;k++){
            int j=nearest^k,bit=1<<j;
            Vector3 mouth=men[j].face.position;
            float d=GroundDistance(ear,mouth);
            if((w.boarded&bit)!=0){
                if((said[j]&16)==0&&d<5.48f&&Play(j,4,mouth,w.time))return;
                continue;
            }
            if(helped[j]<0){
                if((said[j]&1)==0&&d<9.74f&&Play(j,0,mouth,w.time))return;
                if((said[j]&2)==0&&d<3.83f&&w.time-called[j]>7.86f&&w.firstAid[j]<.117f&&Play(j,1,mouth,w.time))return;
                continue;
            }
            // A silent hand signal suspends the worker's side of the exchange.
            // A mimic in a nearby pipe is still free to answer.
            if(w.Waiting(j))continue;
            float since=w.time-helped[j];
            if((said[j]&4)==0&&since<4.63f&&d<6.5f&&Play(j,2,mouth,w.time))return;
            if((said[j]&8)==0&&since>8.34f&&d<4.88f&&w.evac[j].z> -12.8f&&Play(j,3,mouth,w.time))return;
        }
        if(!echoed&&helped[0]>0&&w.time-helped[0]>6.8f&&w.boarded==0&&(said[0]&1)!=0&&ear.z> -11){
            // A crab repeats the exact call Voss made before treatment.
            for(int i=0;i<4;i++){
                var c=w.beings[i];
                float range=GroundDistance(c.pos,ear);
                if(!c.Alive||c.Hostile||range<3.1f||range>10.65f||GroundDistance(c.pos,men[0].position)<3.5f)continue;
                echoed=Play(0,10,c.pos+Vector3.up*.352f,w.time);break;
            }
        }
    }
}
}
