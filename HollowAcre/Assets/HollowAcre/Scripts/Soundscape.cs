using System.Collections.Generic;
using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class Soundscape {
    readonly Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
    public System.Action<Vector3,bool> Impact;
    readonly AudioSource sump;
    readonly AudioSource[] motors=new AudioSource[2];
    static readonly string[] wading={"wade0","wade1","wade2","wade3","wade4","wade5"};
    int wetIndex;
    float standingWater=1;
    LowWater floor;
    public void Waterline(LowWater wetWell){
        floor=wetWell;
        Waterline(wetWell.WaterHeight);
    }
    // The open ditch, iron rain barrel and blocked culvert have different
    // acoustic reach. A wall between listener and spout damps the splash.
    readonly AudioSource[] runoff=new AudioSource[3];
    readonly float[] waterGain={.78f,.41f,.343f};
    readonly bool[] outletCovered=new bool[3];
    void RunoffAt(int k,string key,Vector3 at,float pitch,float radius){
        var a=runoff[k]=Emitter(key,true);a.enabled=true;
        if(!sounds.TryGetValue(key,out var clip))return;
        a.clip=clip;a.transform.position=at;
        a.maxDistance=radius;a.minDistance=1.69f;a.pitch=pitch;
        a.priority=178;a.volume=0;a.loop=true;loops.Add(a);
    }
    void RainDrains(float dt,Vector3 ear,bool outdoors,bool scan){
        for(int i=0;i<3;i++){
            var a=runoff[i];
            if(!a.clip)continue;
            Vector3 to=a.transform.position;
            bool near=outdoors&&(to-ear).sqrMagnitude<a.maxDistance*a.maxDistance;
            if(near){
                if(!a.isPlaying){
                    a.time=(i*.3187f)*a.clip.length;a.Play();
                }
                if(scan)outletCovered[i]=(to-ear).sqrMagnitude>2.64f&&Physics.Linecast(ear,to+Vector3.up*.225f,Walls,QueryTriggerInteraction.Ignore);
                Mix(a,waterGain[i]*(outletCovered[i]?.275f:1),dt,7);
            }else if(a.isPlaying){
                Mix(a,0,dt,13);
                if(a.volume<.002f)a.Stop();
            }
        }
    }
    public void Waterline(float height){
        standingWater=Mathf.Clamp01((height-.003f)/.119f);
    }
    readonly List<AudioSource> loops=new List<AudioSource>();
    readonly AudioSource[] spots=new AudioSource[24];
    readonly AudioSource[] mouths=new AudioSource[4];
    readonly AudioLowPassFilter[] occlusion=new AudioLowPassFilter[4];
    readonly float[] mouthGain=new float[4],voicePeak=new float[4];
    readonly bool[] covered=new bool[4];
    readonly float[] nextRush={-30,-30,-30,-30};
    readonly Dictionary<AudioClip,float[]> envelope=new Dictionary<AudioClip,float[]>();
    readonly AudioSource shock;
    static readonly string[] cries={"beastLunge0","beastLunge1","beastLunge2"};
    static readonly string[] footfalls={"beastStep0","beastStep1","beastStep2","beastStep3","beastStep4"};
    int attackIndex,footIndex,callIndex;
    float muted,callDelay;
    public bool LastSight{get;private set;}
    public readonly AudioSource command,wind,hum,drum,animal,pulse,bait,speech;
    public readonly AudioSource[] clusters=new AudioSource[3];
    readonly Transform holder;
    static readonly string[] steps={"step0","step1","step2","step3","step4","step5"};
    int seq,step;
    float sideTime=13,callTime=6.47f,warnAfter,beepAfter,echoTick;
    Vector3 listener;
    bool muffled,canCall,projecting;
    readonly AudioLowPassFilter breathFilter,transmission;
    bool waiting,spatialVoice,voiceOccluded,quietMouth;
    bool testing,queuedSniff,nose;
    float inhaleAt;
    float hush,inflection;
    readonly AudioLowPassFilter[] fxFilter=new AudioLowPassFilter[24];
    public Soundscape(Transform t){
        holder=Node("Acoustics",t);
        foreach(var c in Resources.LoadAll<AudioClip>("Audio"))sounds[c.name]=c;
        for(int i=0;i<spots.Length;i++)spots[i]=Emitter("Voice "+i,true);
        shock=Emitter("Close attack",false);shock.priority=1;
        for(int i=0;i<4;i++){
            var a=mouths[i]=Emitter("Vocal tract "+i,true);
            a.minDistance=i==0?2.71f:1.43f;a.priority=i==0?30:74;
            var filter=occlusion[i]=a.gameObject.AddComponent<AudioLowPassFilter>();
            filter.cutoffFrequency=21000;filter.lowpassResonanceQ=1;
        }
        foreach(var item in sounds){
            var key=item.Key;
            if(key.StartsWith("beast")&&!key.StartsWith("beastStep")||key=="scent"||key=="adultAir")
                MeasureEnvelope(item.Value);
        }
        speech=Emitter("Field radio",false);speech.priority=12;
        transmission=speech.gameObject.AddComponent<AudioLowPassFilter>();
        transmission.lowpassResonanceQ=1;transmission.cutoffFrequency=21000;transmission.enabled=false;
        command=Emitter("Officer",true);command.minDistance=4;command.spatialBlend=.67f;
        wind=Loop("field",false);hum=Loop("room",false);drum=Loop("chase",false);animal=Loop(sounds.ContainsKey("adultAir")?"adultAir":"breath",true);
        animal.maxDistance=19;animal.minDistance=2.3f;
        breathFilter=animal.gameObject.AddComponent<AudioLowPassFilter>();
        breathFilter.cutoffFrequency=21000;breathFilter.lowpassResonanceQ=1;
        pulse=Emitter("Vital warning",false);
        bait=Emitter("Pen lure",true);bait.maxDistance=40;bait.minDistance=4; bait.transform.position=Plan.Trap+Vector3.up*2;
        for(int i=0;i<3;i++){
            var a=clusters[i]=Loop("eggs",true);a.maxDistance=9;a.minDistance=1.3f;
            a.transform.position=Plan.Nests[i]+Vector3.up*.63f;
            if(a.clip)a.time=(i*.283f)*a.clip.length;
            // Only a muffled cry passes through a shell. This bus also carries
            // the dry taps, so extinguishing a nest quiets both layers together.
            var shell=a.gameObject.AddComponent<AudioLowPassFilter>();
            shell.lowpassResonanceQ=.92f;shell.cutoffFrequency=1850+310*i;
            a.pitch=i==0?.91f:i==1?1.038f:.813f;
        }
        RunoffAt(0,"tinRunoff",new Vector3(-22.16f,.77f,-20.64f),1.057f,9.66f);
        RunoffAt(1,"culvertRunoff",new Vector3(26.4f,-.08f,6.88f),.842f,15.81f);
        RunoffAt(2,"culvertRunoff",new Vector3(24.14f,.168f,-5.918f),1.107f,8.62f);
        PrepareRecovery();
        sump=Loop("sumpHall",false);
        for(int j=0;j<2;j++){
            var m=motors[j]=Loop("lineHum",true);
            m.transform.position=LowWater.Pumps[j]+Vector3.forward;
            m.pitch=j==0?.943f:1.026f;m.minDistance=2.83f;m.maxDistance=23;
            if(j>0&&m.clip)m.time=m.clip.length*.473f;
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
    public float Brief(float start,bool deep=false){
        if(!sounds.TryGetValue(deep?"briefDeep":"brief",out var voice))return 40.5f;
        command.clip=voice;command.priority=4;command.volume=.98f;command.pitch=1;command.maxDistance=19;
        command.time=Mathf.Clamp(start,0,voice.length-.05f);command.Play();return voice.length;
    }
    public void StopBrief(){command.Stop();}
    public void QuietVoice(){speech.Stop();spatialVoice=false;transmission.enabled=false;}
    public void BeginHunt(){
        callTime=6.47f;callDelay=0;
        canCall=projecting=waiting=spatialVoice=quietMouth=testing=queuedSniff=false;
        hush=0;sideTime=0;
        for(int i=0;i<nextRush.Length;i++)nextRush[i]=-30;
    }
    public void InShell(int i,bool stressed){
        if(LastSight||i<0||i>=clusters.Length)return;
        var a=clusters[i];
        if(!a.isPlaying)return;
        if(sounds.TryGetValue(footfalls[i*2],out var tap))a.PlayOneShot(tap,.61f);
        if(stressed&&sounds.TryGetValue("beastYoung",out var protest))
            a.PlayOneShot(protest,speech.isPlaying?.21f:.49f);
    }
    public float Say(string clip,bool onRadio,Vector3 origin,float pitch=1){
        if(LastSight||!sounds.TryGetValue(clip,out var c))return 0;
        speech.Stop();speech.transform.position=origin;speech.spatialBlend=onRadio?0:.976f;
        spatialVoice=!onRadio;inflection=pitch;
        voiceOccluded=spatialVoice&&Physics.Linecast(listener,origin,Walls,QueryTriggerInteraction.Ignore);
        transmission.enabled=spatialVoice;
        transmission.cutoffFrequency=voiceOccluded?1180f:18500f;
        speech.volume=onRadio?.704f:voiceOccluded?.595f:.917f;speech.minDistance=2.51f;speech.maxDistance=16.8f;
        speech.pitch=pitch;speech.clip=c;speech.Play();return c.length/pitch;
    }
    public bool Calling=>spatialVoice&&speech.isPlaying;
    void Distress(float dt,bool refresh){
        if(!Calling||!speech.clip)return;
        var source=speech.transform.position;
        if(refresh)voiceOccluded=Physics.Linecast(listener,source,Walls,QueryTriggerInteraction.Ignore);
        // The borrowed human voice gradually loses the top of its register.
        // No incoming player microphone data is used.
        float remain=speech.clip.length-speech.time;
        float end=Mathf.InverseLerp(.676f,.083f,remain);
        float strain=Mathf.Sin(speech.time*15.4f)*.012f;
        speech.pitch=inflection*(1-end*(.137f+strain));
        transmission.cutoffFrequency=Mathf.Lerp(transmission.cutoffFrequency,
            voiceOccluded?1102:Mathf.Lerp(18326,4880,end),Damp(14,dt));
        Mix(speech,(voiceOccluded?.654f:.96f)*(testing?.826f:1),dt,13);
    }
    public void Play(string key,Vector3 p,float gain=1,float pitch=1,float distance=23,bool local=false){
        if(LastSight||!sounds.TryGetValue(key,out var clip))return;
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
        if(Yard.Underground){
            wetIndex=(wetIndex+Random.Range(1,6))%6;
            float depth=floor!=null?floor.DepthAt(p):standingWater*.119f-LowWater.Grade(p.x,p.z);
            float wet=depth>.012f?Mathf.Clamp01((depth-.006f)/.117f):0;
            if(wet>.012f)Play(wading[wetIndex],p,amount*(local?.877f:.711f)*Mathf.Sqrt(wet),Random.Range(.89f,1.11f),10,local);
            if(wet>.89f)return;
            barn=true;amount*=.71f-.59f*wet;
        }
        if(Yard.InChannel(p)){
            Play("mudStep",p,amount*.851f,Random.Range(.891f,1.162f),11,local);
            amount*=.381f;
        }
        if(local&&Calling)amount*=.372f;
        else if(local&&projecting&&mouths[0].isPlaying)amount*=.79f;
        Play(steps[step+(barn?3:0)],p,amount,Random.Range(.9f,1.1f),10,local);
    }
    static void Mix(AudioSource s,float level,float dt,float freq=3){
        float target=Mathf.Clamp01(level);
        s.volume=Mathf.Abs(s.volume-target)<.0004f?target:Mathf.Lerp(s.volume,target,Damp(freq,dt));
    }
    void MeasureEnvelope(AudioClip clip){
        if(clip==null||clip.loadState!=AudioDataLoadState.Loaded||clip.channels!=1)return;
        const int rate=32;
        int chunk=Mathf.Max(1,clip.frequency/rate);
        int n=clip.samples;
        float[] signal=new float[chunk*4],control=new float[n/chunk+1];
        float max=.012f;
        for(int pos=0;pos<n;pos+=signal.Length){
            if(!clip.GetData(signal,pos))return;
            for(int j=0;j<4&&pos+j*chunk<n;j++){
                float power=0;
                int end=Mathf.Min(chunk*(1+j),n-pos);
                for(int i=j*chunk;i<end;i++)power+=signal[i]*signal[i];
                float level=Mathf.Sqrt(power/chunk);
                max=Mathf.Max(max,level);control[pos/chunk+j]=level;
            }
        }
        for(int j=0;j<control.Length;j++)control[j]=Mathf.Sqrt(control[j]/max);
        envelope[clip]=control;
    }
    float MouthShape(AudioSource src){
        if(!src.isPlaying||!src.clip||!envelope.TryGetValue(src.clip,out var levels))return 0;
        float point=src.time*32f;
        int k=Mathf.Clamp((int)point,0,levels.Length-1);
        return Mathf.Lerp(levels[k],levels[Mathf.Min(k+1,levels.Length-1)],point-k);
    }
    public void CutIn(bool gasp=true){
        LastSight=true;muted=0;
        QuietVoice();
        if(gasp&&sounds.TryGetValue("lastBreath",out var snap)){
            shock.panStereo=0;shock.volume=.817f;shock.pitch=1;shock.clip=snap;shock.Play();
        }
    }
    public void FinishStrike(float pitch,int pattern=0,int side=0){
        if(!LastSight)return;
        if(!sounds.TryGetValue(pattern==2?"lastBeak":"lastSight",out var vocal)&&!sounds.TryGetValue("lastSight",out vocal))return;
        shock.Stop();shock.clip=vocal;shock.volume=pattern==2?.706f:.755f;
        shock.pitch=pitch*(pattern==1?.889f:pattern==2?1.06f:1);shock.panStereo=side*.141f;shock.Play();
    }
    public void CutOut(){
        LastSight=false;shock.Stop();muted=0;
    }
    public void Claw(Vector3 at,bool adult,bool inside){
        footIndex=(footIndex+Random.Range(1,4))%footfalls.Length;
        bool careful=adult&&testing;
        Play(footfalls[footIndex],at,careful?.434f:adult?.824f:.463f,
            Random.Range(.923f,1.048f)*(careful?.874f:adult?1:1.39f),careful?12:adult?19:11);
        if(inside||!adult)Step(at,inside,false,careful?.126f:adult?.342f:.171f);
        if(adult&&!careful&&!inside&&sideTime<=0&&GroundDistance(at,listener)<13.7f){
            // A heavy step can break dry cover. Never place a random sound
            // behind the headset when nothing moved in that direction.
            Play("rustle",at,.243f,Random.Range(.816f,1.049f),12);
            sideTime=Random.Range(3.9f,7.1f);
        }
    }
    void Voiceline(int i,string key,Vector3 point,float level,float pitch,float radius){
        if(LastSight||!sounds.TryGetValue(key,out var clip))return;
        var a=mouths[i];
        if(i==0)projecting=key=="beastCall0"||key=="beastCall1";
        a.Stop();a.transform.position=point;a.pitch=pitch;
        covered[i]=(point-listener).sqrMagnitude>2.25f&&Physics.Linecast(listener,point,Walls,QueryTriggerInteraction.Ignore);
        occlusion[i].cutoffFrequency=covered[i]?1100f:21000f;
        mouthGain[i]=level;
        a.volume=level*(covered[i]?.498f:1);
        a.maxDistance=radius;a.clip=clip;a.Play();
    }
    public void React(int i,Creature b,Vector3 point,float clock,int strain=0){
        bool adult=i==0;
        float pitch=Random.Range(.935f,1.047f);
        switch(b.state){
        case BehaviourState.Chase:
            if(adult&&waiting){Voiceline(i,"beastBreak",point,.657f,pitch,31);nextRush[0]=clock+6.34f;break;}
            if(clock<nextRush[i]||mouths[i].isPlaying)return;
            nextRush[i]=clock+Random.Range(7.4f,12.51f);
            if(adult)Voiceline(i,Random.value<.5f?"beastChase0":"beastChase1",point,.829f,pitch,40);
            else Voiceline(i,"beastYoung",point,.468f,pitch*1.147f,18);
            break;
        case BehaviourState.Listen:
            if(adult&&callDelay<=0&&!mouths[i].isPlaying&&GroundDistance(listener,point)<10){
                callDelay=4.75f;Voiceline(i,"scent",point,.715f,pitch,13);
            }
            break;
        case BehaviourState.Investigate:
            if(adult){
                projecting=false;mouthGain[0]=0;
                inhaleAt=b.FirstSniff;queuedSniff=b.age<inhaleAt+.154f;nose=b.SamplesAir;callDelay=3.25f;
            }
            break;
        case BehaviourState.Watch:
            if(adult)projecting=false;
            mouthGain[i]=0;
            break;
        case BehaviourState.Withdraw:
            if(adult&&!speech.isPlaying)Voiceline(i,"beastUnder",point,.427f,pitch,17);
            break;
        case BehaviourState.Windup:
            attackIndex=(attackIndex+Random.Range(1,3))%3;
            Voiceline(i,adult?cries[attackIndex]:"beastYoung",point,adult?.916f:.652f,adult?pitch:pitch*.91f,adult?39:18);
            nextRush[i]=clock+5.8f;
            break;
        case BehaviourState.Retch:
            Voiceline(i,"rattle",point,.776f,.768f,27);break;
        case BehaviourState.Breakout:
            Play("hoofPlant",b.pos+Vector3.up*.117f,.419f,pitch*.886f,23);
            Voiceline(i,"beastBreak",point,.788f,pitch*.936f,33);
            nextRush[0]=clock+5.82f;break;
        case BehaviourState.Stun:
            Voiceline(i,"beastStun",point,.885f,pitch*.962f,28);break;
        case BehaviourState.Emerging:
            Play("hatch",point,strain==1?.397f:.627f,1.1f,17);
            if(strain==2)Voiceline(i,"beastWarn",point,.739f,pitch*1.277f,29);
            else if(strain!=1)Voiceline(i,"beastYoung",point,.56f,pitch,16);
            break;
        case BehaviourState.Falling:
            // Release the active call through MixVoice, avoiding a discontinuity
            // when the last shot interrupts a loud sustained vocal.
            mouthGain[i]=0;
            if(i==0){projecting=false;queuedSniff=false;}
            break;
        case BehaviourState.Contained:
            Voiceline(i,"beastCall1",point,.93f,.81f,35);break;
        }
    }
    public void TrackMouth(int i,Vector3 point,Specimen specimen,BehaviourState state){
        var mouth=mouths[i];mouth.transform.position=point;
        float level=voicePeak[i];
        if(i==0){
            canCall=state==BehaviourState.Listen||state==BehaviourState.Stalk;
            waiting=state==BehaviourState.Watch;
            testing=state==BehaviourState.Investigate;
            quietMouth=waiting||testing||state==BehaviourState.Withdraw;
            if(!testing)queuedSniff=false;
            if(queuedSniff&&specimen.PoseAge>=inhaleAt){
                queuedSniff=false;
                if(specimen.PoseAge<inhaleAt+.186f&&GroundDistance(listener,point)<16.65f){
                    Voiceline(0,nose?"scent":"beastUnder",point,nose?.776f:.716f,
                        nose?Random.Range(.936f,1.033f):Random.Range(.84f,1.065f),17);
                }
            }
            animal.transform.position=point;
            if(!mouth.isPlaying)level=MouthShape(animal)*.31f;
        }
        if(state!=BehaviourState.Watch&&state!=BehaviourState.Falling)specimen.Voice(level);
    }
    void MixVoice(float dt,bool resample,bool field){
        if(LastSight){
            muted+=dt;
            if(muted>1.535f&&shock.isPlaying)Mix(shock,0,dt,14.72f);
            // Let live tails fall away before the close attack. Never change system volume.
            if(muted<.257f){
                foreach(var a in spots)if(a.isPlaying){
                    a.volume*=Mathf.Exp(-dt*35);
                    if(a.volume<.004f)a.Stop();
                }
            }
        }
        for(int i=0;i<4;i++){
            var source=mouths[i];
            if(!source.isPlaying){voicePeak[i]=0;continue;}
            if(!field){source.Stop();voicePeak[i]=0;continue;}
            if(resample){
                Vector3 point=source.transform.position;
                covered[i]=(point-listener).sqrMagnitude>2.25f&&Physics.Linecast(listener,point,Walls,QueryTriggerInteraction.Ignore);
            }
            var filter=occlusion[i];
            filter.cutoffFrequency=Mathf.Lerp(filter.cutoffFrequency,covered[i]?1128:21000,Damp(18,dt));
            float leakage=i==0&&projecting?.681f:.416f;
            float duck=speech.isPlaying?(i==0&&testing?.91f:.716f):1;
            float goal=mouthGain[i]*(covered[i]?leakage:1)*duck;
            Mix(source,LastSight?0:goal,dt,LastSight?36:18);
            if((LastSight||mouthGain[i]<=0)&&source.volume<.004f)source.Stop();
            float peak=MouthShape(source);
            voicePeak[i]=Mathf.Lerp(voicePeak[i],peak,Damp(peak>voicePeak[i]?39:13,dt));
        }
    }
    public void Tick(float dt,bool field,bool active,Vector3 eye,Vector3 foe,bool hunting,bool trapped,float health,int cold,bool lure,bool briefing){
        callDelay-=dt;
        listener=eye;
        bool resample=(echoTick-=dt)<=0;
        MixVoice(dt,resample,field);
        if(LastSight){
            foreach(var loop in loops)Mix(loop,0,dt,23);
            return;
        }
        RainDrains(dt,eye,field&&!Yard.Underground,resample);
        if(field&&Yard.Underground){
            if(resample)echoTick=.147f;
            // Use the visible flood level, including its drawdown after starting a pump.
            Mix(sump,(.26f+.184f*standingWater)*(speech.isPlaying?.68f:1),dt,2.54f);
            for(int i=0;i<2;i++)Mix(motors[i],(cold&(1<<i))!=0?.371f:0,dt,.58f);
            Mix(wind,0,dt,14);Mix(hum,0,dt,9);Mix(drum,0,dt,8);Mix(animal,0,dt,18);
            for(int i=0;i<3;i++)Mix(clusters[i],0,dt,16);
            if(active&&health<40&&(warnAfter-=dt)<=0){
                warnAfter=health<=0?1.35f:.872f;UI("monitor",.41f,health<=0?.654f:.94f);
            }
            return;
        }
        standingWater=1;Mix(sump,0,dt,8);
        for(int j=0;j<2;j++)Mix(motors[j],0,dt,9);
        Distress(dt,resample);
        bool inside=Plan.Building(eye)!=0;
        float d=Vector3.Distance(eye,foe);
        float risk=active&&!trapped?Mathf.InverseLerp(hunting?26:12,1.4f,d):0;
        float roomForCall=projecting&&mouths[0].isPlaying&&d<47?.732f:1;
        float listening=active&&(waiting||testing)?Mathf.InverseLerp(15.2f,6.67f,d)*(testing?.754f:1):0;
        hush=Mathf.Lerp(hush,listening,Damp(listening>hush?3.6f:1.1f,dt));
        roomForCall*=(1-.76f*hush)*(Calling?.71f:1);
        Mix(wind,(!field?0:inside?.148f:.398f)*roomForCall,dt);
        Mix(hum,field?(inside?.217f*(1-.803f*hush)*(Calling?.57f:1):0):briefing?.171f:.342f,dt);
        Mix(drum,hunting?risk*(speech.isPlaying?.377f:.567f):0,dt,2.19f);drum.pitch=.84f+risk*.171f;
        if(resample){
            echoTick=.147f;
            muffled=active&&d<20&&Physics.Linecast(eye,foe+Vector3.up*1.75f,Walls,QueryTriggerInteraction.Ignore);
        }
        if(active&&d<21)breathFilter.cutoffFrequency=Mathf.Lerp(breathFilter.cutoffFrequency,muffled?941:21000,Damp(16,dt));
        Mix(animal,active&&!trapped&&!quietMouth?(muffled?.373f:.881f)*(mouths[0].isPlaying?.21f:1):0,dt,6);
        animal.pitch=.856f+.249f*risk;
        if(active&&health<40&&(warnAfter-=dt)<=0){
            warnAfter=health<=0?1.35f:.872f;
            UI("monitor",.44f,health<=0?.654f:.94f);
        }
        if(active&&lure&&(beepAfter-=dt)<=0){
            beepAfter=1.12f;
            Play("beacon",bait.transform.position,.87f,1,40);
        }
        for(int i=0;i<3;i++)Mix(clusters[i],field&&(cold&(1<<i))==0?.63f*(1-.78f*hush):0,dt);
        if(active){
            sideTime-=dt;
            // Count through the opening radio. Keep the long call out of a
            // strike, its recovery, the gag before a lay, and the lure run.
            callTime-=dt;
            if(!canCall)callTime=Mathf.Max(callTime,2.16f);
            if(canCall&&!trapped&&!speech.isPlaying&&!mouths[0].isPlaying&&!hunting&&callTime<=0){
                callTime=Random.Range(11.1f,19.7f);
                callIndex=1-callIndex;
                Voiceline(0,callIndex==0?"beastCall0":"beastCall1",animal.transform.position,.943f,Random.Range(.898f,1.06f),64);
            }
        }
    }
}
}
