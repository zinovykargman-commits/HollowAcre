#if ACRE_QA
using System.Collections;
using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
public partial class Operation {
    IEnumerator NoteProof(){
        eye.fieldOfView=60;Sim(66);yield return null;Cap("hub");
        Click("archive");Check(menu.page==Page.Archive,"archive opens");Sim(12);Cap("archive");Click("back");
        Click("guide");Cap("manual");Click("back");Click("solo");Sim(12);Cap("staff");
        for(int n=0;n<6;n++){
            Click(n>=3?"water":"farm");Click("deploy");world.time=41.5f;Sim(38);
            Check(world.phase==Phase.Field&&world.tape==n,"rotation "+n+" "+world.tape+" "+world.phase);
            if(world.phase!=Phase.Field){Debug.Log("HA_NOTE_END missing deploy");Application.Quit();yield break;}
            world.protect[0]=518;world.spawnTime=world.searchAt=world.patience=500;
            foreach(var c in world.beings)c.Enter(BehaviourState.Inactive);
            world.nextPulse=world.time+.06f;
            var pad=FieldArchive.Base(n);var key=FieldArchive.Key(n);var d=FieldArchive.Turn(n);
            var facing=d*Z;var far=pad-facing*3.23f;var point=pad-facing*.99f;
            Position(far,key);Sim(15);eye.fieldOfView=62;
            recorder.obstacle.gameObject.SetActive(false);Physics.SyncTransforms();
            bool blocked=Physics.CheckCapsule(pad+Y*.3f,pad+Y*1.17f,.273f,Walls,QueryTriggerInteraction.Ignore);
            bool access=RouteGrid.Clear(point,pad,.203f);
            bool walk=RouteGrid.Clear(far,point,.281f);
            walk&=!Physics.CheckSphere(far+Y*1.5f,.36f,Walls,QueryTriggerInteraction.Ignore);
            recorder.obstacle.gameObject.SetActive(true);Physics.SyncTransforms();
            Debug.Log("HA_NOTE "+n+" box="+blocked+" access="+access+" walk="+walk+" at "+pad+" near "+point+" p "+pilot.p.head);
            yield return null;Cap("site"+n);
            Check(!blocked&&access&&walk,"tripod clear "+n);
            Position(point,key);Sim(48);yield return null;Cap("access"+n);
            pilot.l.first=true;Sim(63);pilot.l.first=false;Sim(8);
            Check(world.transfer>0&&world.transfer<.85f&&world.decoded<0,"cancel and decay "+n);
            Sim(62);Check(world.transfer==0,"released "+n);
            Position(pad-facing*.57f,key);Sim(18);pilot.p.head-=Y*.225f;
            Quaternion q=Quaternion.LookRotation(key-pilot.p.head);pilot.p.headRot=q;
            if(n%2==0){
                pilot.l.pose=new Pose(key+d*new Vector3(-.031f,.054f,-.09f),d*Quaternion.Euler(23,10,-17));
                pilot.l.squeeze=.958f;
            }else pilot.l.first=true;
            Sim(80);yield return null;Cap("copy"+n);
            if(n==0){Lens(pad+d*new Vector3(.223f,1.285f,-.671f),pad+Y*.848f,39,0);Cap("macro");eye.fieldOfView=60;}
            Check(world.transfer>.1f&&world.transfer<1,"manual progress "+n);
            int first=n%2==0?0:-1;Check(touchingHand==first,"held "+n);
            Sim(108);
            Debug.Log("HA_NOTE "+n+" transfer="+world.transfer+" decode="+world.decoded+" focus="+focus+" hand="+touchingHand+" reader="+world.reader);
            Check(world.decoded==n&&world.spareSignal==0&&world.reader==0,"copy "+n);
            Check(!FieldArchive.Saved(n),"extraction required "+n);
            pilot.l.squeeze=0;pilot.l.first=false;Sim(21);world.signals[0].mode=5;Sim(2);
            Check(world.signals[0].mode==0&&world.spareSignal<0,"one spare "+n);
            world.signals[0].mode=5;Sim(11);Check(world.signals[0].mode==5,"no second refill "+n);
            Check(sound.Clip("fieldNote"+n)!=null,"tape sound "+n);
            Sim(72);yield return null;Cap("receive"+n);
            Position(point,point+facing*3+Y*1.61f);Sim(8);Goto(Page.Field);Sim(18);if(n==2)Cap("pause");Goto(Page.Hidden);
            if(n==0){
                world.phase=Phase.Failure;Sim(21);Check(!FieldArchive.Saved(n),"no tape on failure");
                world.phase=Phase.Field;Sim(4);
            }
            world.phase=Phase.Success;Sim(48);yield return null;
            if(n==1)Cap("complete");Check(FieldArchive.Saved(n),"saved "+n);
            Click("return");Sim(55);
        }
        Click("archive");Sim(9);Click("replay4");Sim(4);yield return null;Cap("saved");
        Check(FieldArchive.Count==6&&menu.selected==4&&playing==4,"playback from squad");
        Click("replay5");Click("tapback");Sim(18);
        Check(menu.reply==1,"first knock waits for a reply");Cap("call");
        Sim(199);Check(menu.reply==0,"a single knock times out");
        Click("tapback");Sim(8);Click("tapback");float cadence=spacing;Sim(16);
        Check(menu.reply==2&&cadence>.2f&&cadence<1.6f,"double knock accepted");
        Sim(230);Cap("pipeline");Check(menu.reply==4&&replyHits==2&&playing==6,"recorder returns a voice");
        Click("replay4");Sim(4);Check(menu.reply==0&&playing==4,"other tapes cancel response");
        Click("back");Sim(5);Check(playing==-1&&menu.page==Page.Squad,"stop deck");
        int a=FieldArchive.Choose(true),b=FieldArchive.Choose(true);Check(a!=b&&a>=3&&b>=3,"rotation after full album");
        Click("archive");Click("replay5");Click("tapback");Sim(36);Click("tapback");
        Sim(1400);Cap("endline");Check(menu.reply==6&&replyHits==4&&spacing>cadence+.27f,"slower double knock answered in kind");
        Click("back");
        Debug.Log("HA_NOTE_END checks="+checks+" failed="+failed);Application.Quit();
    }
}
}
#endif
