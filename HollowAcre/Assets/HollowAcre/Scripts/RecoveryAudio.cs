using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;
namespace HollowAcre {
public sealed partial class Soundscape {
    AudioSource winch,starter;
    float lastLever,turnSound,starterAt,holdMotor;
    int previousMission=-1;
    bool latched,complete,rescued;
    static readonly Vector3 grille=new Vector3(0,1.51f,-18.77f);
    static readonly Vector3 ignition=new Vector3(-8.37f,1.74f,-21.06f);
    static readonly Vector3 block=new Vector3(-9.08f,1.16f,-20.4f);
    void PrepareRecovery(){
        AudioSource Machine(string key,Vector3 pos,float distance){
            var source=Emitter(key,true);
            source.loop=true;source.priority=104;source.volume=0;
            source.maxDistance=distance;source.minDistance=2.7f;
            source.transform.position=pos;
            if(sounds.TryGetValue(key,out var track))source.clip=track;
            loops.Add(source);return source;
        }
        winch=Machine("liftRail",grille,17);
        starter=Machine("compression",block,31);
    }
    public void ResetExtraction(){
        if(previousMission>=0){
            foreach(var a in spots)if(a.isPlaying&&a.clip){
                string track=a.clip.name;
                if(track=="liftWinch"||track=="liftLatch"||track=="lineHum"||track=="turnOver"||track=="turnKey")a.Stop();
            }
        }
        if(winch.isPlaying)winch.Stop();
        if(starter.isPlaying)starter.Stop();
        previousMission=-1;lastLever=holdMotor=turnSound=starterAt=0;
        winch.volume=starter.volume=0;
        complete=latched=false;
    }
    public void Extraction(Mission mission,float lever,float dt){
        if(previousMission!=mission.run||rescued!=mission.deep){
            ResetExtraction();
            previousMission=mission.run;rescued=mission.deep;
            if(mission.Complete){
                // A spectator who arrives at debrief did not hear the start.
                complete=latched=true;lastLever=lever;
            }
        }
        bool lift=mission.deep,success=mission.phase==Phase.Success;
        bool active=mission.phase==Phase.Field&&!LastSight;
        var actor=lift?winch:starter;
        float delta=lever-lastLever;
        if(Abs(delta)>.0001f){
            holdMotor=.159f;
            if(delta>0)turnSound=1;else turnSound=-1;
        }else holdMotor-=dt;
        if(lever<=.003f){latched=false;starterAt=0;}
        bool running=active&&lever>.006f&&holdMotor>0&&(lift?lever<.862f:turnSound>0);
        if(!lift&&running){
            if(starterAt==0)Play("turnKey",ignition,.72f,.94f,28);
            starterAt+=dt;
            running=starterAt>.18f;
        }
        if(running&&actor.clip){
            if(!actor.isPlaying)actor.Play();
            actor.pitch=lift?(turnSound<0?1.31f:.982f):Lerp(.874f,1.093f,lever);
            Mix(actor,lift?.248f:.285f,dt,23);
        }else if(actor.isPlaying){
            Mix(actor,0,dt,32);
            if(actor.volume<.003f)actor.Stop();
        }
        if(lift&&lever>.861f&&!latched&&mission.phase!=Phase.Failure){
            latched=true;
            Play("liftLatch",grille,.684f,.943f,19);
        }
        if(lever<.654f)latched=false;
        if(!complete&&success){
            complete=true;
            if(lift){
                Play("liftWinch",new Vector3(0,2.86f,-20.71f),.713f,.928f,18);
                Play("lineHum",grille+Vector3.up*1.371f,.217f,.612f,16);
            }else Play("turnOver",block,.816f,.946f,36);
        }
        lastLever=lever;
    }
}

public partial class Operation {
    float progressVisual;
    void ResetPullout(){
        sound.ResetExtraction();
        if(drain!=null)drain.LiftClosure(0);
        farm.RecoveryLights(0,.25f);
        progressVisual=0;
    }
    void EquipmentMovement(float dt){
        float fraction=world.phase==Phase.Failure?0:world.extraction;
        // Between snapshots the local mechanism keeps moving. Authority
        // remains the shared extraction counter, including a cancelled pull.
        progressVisual=world.phase==Phase.Success?1:MoveTowards(progressVisual,fraction,dt*1.4f);
        if(world.deep)drain.LiftClosure(progressVisual);
        else farm.RecoveryLights(progressVisual,dt);
        sound.Extraction(world,progressVisual,dt);
    }
}
}
