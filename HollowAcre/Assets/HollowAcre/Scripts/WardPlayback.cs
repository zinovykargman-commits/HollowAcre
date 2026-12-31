using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
public partial class Operation {
    WardRecorder recorder;
    AudioSource playback;
    int playing=-1,queued=-1,visibleTape=-1;
    bool recorderNear,notified,tapePaused,wasTurning;
    float quietFor,lastPulse=-80,changeTip;
    static readonly string[] copied={"READING     . . .","READING     |","READING     ||","READING     |||","READING     ||||","READING     |||||","READING     ||||||","READING     |||||||","TAPE COPIED"};
    partial void NoteTransition(){
        notified=false;queued=playing=visibleTape=-1;quietFor=0;lastPulse=-80;
        tapePaused=recorderNear=wasTurning=false;changeTip=-100;
        if(playback)playback.Stop();
        if(menu!=null)menu.reply=0;struck=-10;
        if(world.phase==Phase.Success&&world.decoded>=0)FieldArchive.Keep(world.decoded);
        if(recorder!=null){recorder.root.gameObject.SetActive(false);recorder.obstacle.gameObject.SetActive(false);}
    }
    bool RecorderInput(out int hand){
        hand=-1;
        if(world.decoded>=0||menu.Visible||!pilot.live||world.health[Slot]<=0)return false;
        var point=FieldArchive.Key(world.tape);
        var dir=point-pilot.p.head;
        if(dir.sqrMagnitude>4.35f||GroundDistance(pilot.p.root,point)>1.59f||
            Physics.Linecast(pilot.p.head,point,Walls,QueryTriggerInteraction.Ignore))return false;
        for(int i=0;i<2;i++){
            var h=i==0?pilot.l:pilot.r;
            if(!HandFree(h)||!h.grab)continue;
            float reach=lastTask==24?.204f:.153f;
            if((h.pose.position-point).sqrMagnitude<=reach*reach){hand=i;return true;}
        }
        bool looking=Vector3.Dot(dir.normalized,pilot.p.headRot*Vector3.forward)>.823f;
        if(looking)recorderNear=true;
        if(pilot.l.first&&xIntent<0&&looking)xIntent=24;
        return pilot.l.first&&xIntent==24;
    }
    void PlayNote(int index){
        if(!playback){
            playback=Node("Tape monitor",hostRoot).gameObject.AddComponent<AudioSource>();
            playback.playOnAwake=false;playback.spatialBlend=0;playback.priority=32;playback.volume=.9f;
        }
        playback.Stop();playback.clip=sound.Clip("fieldNote"+index);tapePaused=false;
        if(playback.clip){playback.Play();playing=index;}
        else playing=-1;
    }
    void MixNotes(float dt){
        if(world.phase==Phase.Station){
            AnswerBack();
            if(menu.page!=Page.Archive&&playing>=0){playback.Stop();playing=-1;}
            return;
        }
        if(world.phase!=Phase.Field||queued<0&&playing<0)return;
        bool blocked=!string.IsNullOrEmpty(ui.call)||world.health[Slot]<=0||DeathPending;
        if(blocked)quietFor=0;else quietFor+=dt;
        if(playing>=0){
            if(blocked&&!tapePaused){playback.Pause();tapePaused=true;}
            if(!blocked&&tapePaused&&quietFor>.277f){playback.UnPause();tapePaused=false;}
            if(!tapePaused){
                if(playback.isPlaying)ui.call=FieldArchive.Words[playing][FieldArchive.Line(playing,playback.time)];
                else playing=-1;
            }
        }else if(queued>=0&&quietFor>.438f){
            PlayNote(queued);queued=-1;
        }
    }
    partial void NoteVisual(float dt){
        if(world.phase!=Phase.Field)return;
        int k=world.tape;
        if(k!=visibleTape){
            recorder??=new WardRecorder(hostRoot);recorder.Place(k);
            visibleTape=k;notified=world.decoded>=0&&world.time-world.copiedAt>1.3f;
        }
        var key=FieldArchive.Key(k);
        bool close=(key-pilot.p.head).sqrMagnitude<441;
        if(recorder.root.gameObject.activeSelf!=close)recorder.root.gameObject.SetActive(close);
        if(close)recorder.Update(world,pilot.p.head);
        if(world.decoded<0){
            if(world.pulseAt!=lastPulse){
                lastPulse=world.pulseAt;
                if(close&&world.time-lastPulse<.49f)sound.Play("beaconCall",key,.665f,1,20);
            }
            if(!wasTurning&&world.reader>=0)sound.Play("seat",key,.396f,1.18f,8);
            wasTurning=world.reader>=0;
            if(focus<0&&pilot.live&&!menu.Visible&&(recorderNear||lastTask==24))
                help=world.reader>=0?copied[Clamp(FloorToInt(world.transfer*8),0,8)]:"GRIP KEY OR HOLD X     /     TAPE + FLARE";
        }else if(!notified){
            notified=true;queued=k;quietFor=-.5f;
            sound.Play("beaconCut",key,.79f,1,22);
            if(world.reader==Slot){(touchingHand==1?pilot.r:pilot.l).Pulse(.44f,.083f);changeTip=clock+2.6f;}
        }else if(clock<changeTip&&focus<0)help="TAPE COPIED    /    EXTRA FLARE";
        recorderNear=false;
    }
}
}
