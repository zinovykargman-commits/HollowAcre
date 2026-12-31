using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;
namespace HollowAcre {
public partial class Panel {
    internal int reply;
    internal void ReturnPanel(){
        if(selected!=5||FieldArchive.Count!=6)return;
        if(reply<=1){
            Add("tapback",reply==1?"AGAIN":"KNOCK",.623f,-.259f,.256f,.09f,reply==1,.0318f);
            return;
        }
        string text=reply==2?"LISTENING":reply==3?"WEST PIPE":reply==4?"OPEN MIC":reply==5?"DOOR":"NO SIGNAL";
        Rect(.623f,-.259f,.251f,.084f,"221f19",-.003f);
        T(.623f,-.261f,text,.0264f,reply==4?Red:Orange,true,TextAnchor.MiddleCenter);
    }
}
public partial class Operation {
    float struck=-10,spacing;
    int replyHits;
    Vector3 replyFrom,replyBehind;
    void TapBack(){
        if(world.phase!=Phase.Station||menu.page!=Page.Archive||menu.selected!=5||
            FieldArchive.Count!=6||menu.reply>1)return;
        float gap=clock-struck;
        if(gap<.173f)return;
        if(playback){playback.Stop();playing=-1;}
        sound.UI("wardTap",.715f,menu.reply==0?1:.972f);
        pilot.r.Pulse(.287f,.057f);
        if(menu.reply==1&&gap<2.23f){
            spacing=gap;replyHits=0;
            replyFrom=pilot.p.head+new Vector3(-3.41f,.881f,-.173f);
            var axis=Quaternion.Euler(0,pilot.p.yaw,0);
            replyBehind=pilot.p.head+axis*new Vector3(.718f,-.361f,-1.482f);
            menu.reply=2;
        }else menu.reply=1;
        struck=clock;menu.Refresh(world);
    }
    void AnswerBack(){
        if(menu.reply==0)return;
        if(menu.page!=Page.Archive||menu.selected!=5){menu.reply=0;return;}
        float age=clock-struck;
        if(menu.reply==1){
            if(age>2.23f){menu.reply=0;menu.Refresh(world);}
            return;
        }
        // Both answering surfaces copy the operator's interval, even when
        // the second knock came almost two seconds after the first.
        float next=.932f+spacing;
        if(replyHits<2&&age>=.932f+replyHits*spacing){
            sound.Play("wardPipe",replyFrom,.92f,replyHits==0?.92f:1.06f,14);
            replyHits++;menu.reply=3;menu.Refresh(world);
        }
        if(menu.reply==3&&replyHits==2&&age>next+1.033f){
            PlayNote(6);menu.reply=4;menu.Refresh(world);
        }
        float door=age-next-12.037f;
        if(replyHits>=2&&replyHits<4&&door>=spacing*(replyHits-2)){
            sound.Play("wardDoor",replyBehind,.751f,replyHits==2?.914f:1.034f,12);
            pilot.l.Pulse(.123f,.062f);replyHits++;
            menu.reply=5;menu.Refresh(world);
        }
        if(menu.reply==5&&replyHits==4&&door>spacing+1.81f){menu.reply=6;menu.Refresh(world);}
    }
}
}
