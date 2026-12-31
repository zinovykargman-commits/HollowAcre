#if ACRE_QA
using System.Collections;
using System;
using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;
namespace HollowAcre {
public partial class Operation {
    bool markButton,readButton,seenFlare,seenMark,seenAck,copiedCheck,maskCheck,switched;
    void RoomKit(float t){
        // Run between the armory loadout check and the rescue drill.
        // Inputs go through the same control path and room protocol.
        if(Leader)for(int j=0;j<4;j++)world.protect[j]=2;
        if(t>7.53f){
            Position(Mission.Spawn(Slot,true),Plan.Trap+Y*1.43f);
            gun.primary.squeeze=1;gun.primary.trigger=gun.other.squeeze=gun.other.trigger=0;
            pilot.l.first=pilot.r.first=pilot.r.stick=false;return;
        }
        var stand=FieldArchive.Base(world.tape);
        var face=FieldArchive.Turn(world.tape);
        var focusAt=FieldArchive.Key(world.tape);
        var sight=stand+face*At(.371f,1.444f,4.1f);
        var other=gun.other;
        var feet=stand+face*(Slot==2?At(.01f,0,-1.09f):Slot==1?At(1.49f,0,-2.243f):Slot==3?At(-1.69f,0,-2.61f):At(.03f,0,-3.618f));
        var q=world.marks[2];var s=world.signals[2];
        Vector3 look=t<2?Slot==2?sight:q.Visible(world.time)?q.point:sight:focusAt;
        Position(feet,look);
        gun.primary.trigger=other.trigger=0;
        gun.primary.squeeze=1;other.squeeze=0;
        pilot.l.first=pilot.r.first=false;pilot.r.stick=false;
        if(Slot==2){
            if(t>.42f&&!markButton){markButton=true;pilot.r.stick=true;}
            if(t>.31f&&t<2.467f){
                var grip=SignalStick.Pocket(body);
                var raised=feet+face*At(-.313f,1.334f,.389f);
                other.pose.position=Vector3.Lerp(grip,raised,EaseAt(t,1.26f,1.815f));
                other.pose.rotation=face*Quaternion.Euler(11,19,13);
                other.squeeze=t>.898f?1:0;other.trigger=t>1.68f&&t<2.362f?1:0;
            }
        }
        if(Slot==3&&q.Visible(world.time)&&t>1&&!readButton){
            readButton=true;pilot.r.stick=true;
        }
        if(Slot==2&&t>3.446f&&t<6.674f)pilot.l.first=true;
        if(q.Visible(world.time))seenMark=true;
        if((q.seen&12)==12)seenAck=true;
        if(s.Live(world.time)){
            seenFlare=true;
            if(!switched&&t>2.036f){
                switched=true;Cap("fire-shared",true);
            }
        }
        if(!copiedCheck&&t>7.106f){
            copiedCheck=true;
            Check(seenMark&&seenAck&&q.seen==12,"two operators share and acknowledge one bearing");
            Check(seenFlare&&s.mode==4&&s.Live(world.time),"lit signal released by teammate reaches ground");
            Check(world.decoded==world.tape&&world.reader==2,"copied from remote input");
            Debug.Log($"HA_GEAR seen={seenMark} ack={q.seen} flare={s.mode} at={s.at} copied={world.decoded} tape={world.tape} reader={world.reader} spare={world.spareSignal}");
            Cap("copy-shared",true);
        }
    }
}
}
#endif
