using System.Collections.Generic;
using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed class Soundscape {
    readonly Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
    readonly List<AudioSource> loops=new List<AudioSource>();
    readonly AudioSource[] spots=new AudioSource[24];
    public readonly AudioSource command,wind,hum,drum,animal,pulse,bait,speech;
    public readonly AudioSource[] clusters=new AudioSource[3];
    readonly Transform holder;
    static readonly string[] steps={"step0","step1","step2","step3","step4","step5"};
    int seq,step;
    float sideTime=9,callTime=11,warnAfter,beepAfter,echoTick;
    Vector3 listener;
    bool muffled;
    readonly AudioLowPassFilter breathFilter;
    readonly AudioLowPassFilter[] fxFilter=new AudioLowPassFilter[24];
    public Soundscape(Transform t){
        holder=Node("Acoustics",t);
        foreach(var c in Resources.LoadAll<AudioClip>("Audio"))sounds[c.name]=c;
        for(int i=0;i<spots.Length;i++)spots[i]=Emitter("Voice "+i,true);
        speech=Emitter("Field radio",false);speech.priority=12;
        command=Emitter("Officer",true);command.minDistance=4;command.spatialBlend=.67f;
        wind=Loop("field",false);hum=Loop("room",false);drum=Loop("chase",false);animal=Loop("breath",true);
        animal.maxDistance=19;animal.minDistance=2.3f;
        breathFilter=animal.gameObject.AddComponent<AudioLowPassFilter>();
        breathFilter.cutoffFrequency=21000;breathFilter.lowpassResonanceQ=1;
        pulse=Emitter("Vital warning",false);
        bait=Emitter("Pen lure",true);bait.maxDistance=40;bait.minDistance=4; bait.transform.position=Plan.Trap+Vector3.up*2;
        for(int i=0;i<3;i++){
            var a=clusters[i]=Loop("eggs",true);a.maxDistance=9;a.minDistance=1.3f;
            a.transform.position=Plan.Nests[i]+Vector3.up*.63f;
            if(a.clip)a.time=(i*.283f)*a.clip.length;
        }
        Debug.Log("HA_AUDIO "+sounds.Count+" clips");
    }
    AudioSource Emitter(string name,bool spatial){
        var a=Node(name,holder).gameObject.AddComponent<AudioSource>();
        a.playOnAwake=false;a.spatialBlend=spatial?1:0;a.dopplerLevel=0;a.rolloffMode=AudioRolloffMode.Linear;
        a.minDistance=.8f;a.maxDistance=25;a.priority=145;return a;
    }
    AudioSource Loop(string sound,bool spatial) {
        var a=Emitter(sound,spatial);
        a.loop=true;a.volume=0;a.priority=120;
        if(sounds.TryGetValue(sound,out var clip)){a.clip=clip;a.Play();}
        loops.Add(a);return a;
    }
    public float Brief(float start){
        if(!sounds.TryGetValue("brief",out var voice))return 40.5f;
        command.clip=voice;command.priority=4;command.volume=.98f;command.pitch=1;command.maxDistance=19;
        command.time=Mathf.Clamp(start,0,voice.length-.05f);command.Play();return voice.length;
    }
    public void StopBrief(){command.Stop();}
    public void QuietVoice(){speech.Stop();}
    public float Say(string clip,bool onRadio,Vector3 origin,float pitch=1){
        if(!sounds.TryGetValue(clip,out var c))return 0;
        speech.Stop();speech.transform.position=origin;speech.spatialBlend=onRadio?0:.846f;
        speech.volume=onRadio?.704f:.932f;speech.minDistance=1.3f;speech.maxDistance=14;
        speech.pitch=pitch;speech.clip=c;speech.Play();return c.length/pitch;
    }
    public void Play(string key,Vector3 p,float gain=1,float pitch=1,float distance=23,bool local=false){
        if(!sounds.TryGetValue(key,out var clip))return;
        AudioSource a=null;
        for(int i=0;i<spots.Length;i++){
            a=spots[(seq++)%spots.Length];if(!a.isPlaying)break;
        }
        a.Stop();a.transform.position=p;a.clip=clip;a.spatialBlend=local?0:1;
        // A wall damps the direct sound, while short radio prompts and local actions stay clear.
        var index=(seq-1)%spots.Length;
        var delta=p-listener;
        bool behind=!local&&delta.sqrMagnitude>2.25f&&delta.sqrMagnitude<distance*distance&&
            Physics.Linecast(listener,p+Vector3.up*.133f,Walls,QueryTriggerInteraction.Ignore);
        if(behind&&fxFilter[index]==null){
            var effect=fxFilter[index]=a.gameObject.AddComponent<AudioLowPassFilter>();
            effect.lowpassResonanceQ=1;effect.cutoffFrequency=1287;
        }
        if(fxFilter[index]!=null)fxFilter[index].enabled=behind;
        a.pitch=pitch;a.volume=Mathf.Clamp01(gain*(behind?.517f:1));a.maxDistance=distance;
        a.priority=local?17:key=="call"||key=="alarm"?59:155;a.Play();
    }
    public void UI(string clip="confirm",float gain=.52f,float pitch=1)=>Play(clip,Vector3.zero,gain,pitch,5,true);
    public void Step(Vector3 p,bool barn,bool local,float amount=.5f){
        step=(step+Random.Range(1,3))%3;
        Play(steps[step+(barn?3:0)],p,amount,Random.Range(.9f,1.1f),10,local);
    }
    static void Mix(AudioSource s,float level,float dt,float freq=3){
        float target=Mathf.Clamp01(level);
        s.volume=Mathf.Abs(s.volume-target)<.0004f?target:Mathf.Lerp(s.volume,target,Damp(freq,dt));
    }
    public void Tick(float dt,bool field,bool active,Vector3 eye,Vector3 foe,bool hunting,bool trapped,float health,int cold,bool lure,bool briefing){
        bool inside=Plan.Building(eye)!=0;
        float d=Vector3.Distance(eye,foe);
        float risk=active&&!trapped?Mathf.InverseLerp(hunting?26:12,1.4f,d):0;
        Mix(wind,!field?0:inside?.148f:.398f,dt);
        Mix(hum,field?(inside?.217f:0):briefing?.171f:.342f,dt);
        Mix(drum,hunting?risk*(speech.isPlaying?.377f:.567f):0,dt,2.19f);drum.pitch=.84f+risk*.171f;
        listener=eye;
        if((echoTick-=dt)<=0){
            echoTick=.147f;
            muffled=active&&d<20&&Physics.Linecast(eye,foe+Vector3.up*1.75f,Walls,QueryTriggerInteraction.Ignore);
        }
        if(active&&d<21)breathFilter.cutoffFrequency=Mathf.Lerp(breathFilter.cutoffFrequency,muffled?941:21000,Damp(16,dt));
        Mix(animal,active&&!trapped?(muffled?.317f:.691f):0,dt,5);
        animal.transform.position=foe+Vector3.up*1.75f;animal.pitch=.886f+.22f*risk;
        if(active&&health<40&&(warnAfter-=dt)<=0){
            warnAfter=health<=0?1.35f:.872f;
            UI("monitor",.44f,health<=0?.654f:.94f);
        }
        if(active&&lure&&(beepAfter-=dt)<=0){
            beepAfter=1.12f;
            Play("beacon",bait.transform.position,.87f,1,40);
        }
        for(int i=0;i<3;i++)Mix(clusters[i],field&&(cold&(1<<i))==0?.63f:0,dt);
        if(active){
            
            if((sideTime-=dt)<0) {
                sideTime=Random.Range(11f,21f);
                float ang=Random.Range(-Mathf.PI,Mathf.PI);
                Play("rustle",eye+new Vector3(Mathf.Cos(ang)*4,-.45f,Mathf.Sin(ang)*4),.29f,Random.Range(.8f,1f),11);
            }
            if(!trapped&&!speech.isPlaying&&(callTime-=dt)<0){
                callTime=Random.Range(9.1f,18.2f);
                Play(hunting?"growl":"rattle",foe+Vector3.up*2,.829f,Random.Range(.85f,1.07f),32);
            }
        }
    }
}
}
