using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
public partial class Operation {
    int flareHand=-1;
    float ignoreGrip,heatPulse;
    bool fireReady,ignited,kitNear;
    Vector3 previousGrip,releaseVelocity;
    float predictionUntil;
    float quickHint;
    readonly Vector3[] sampleSpeed=new Vector3[6];
    int speedCursor;
    string kitHint;
    void GearTransition(){
        winding=-1;cable=deniedUntil=0;trip?.Reset();
        flareHand=-1;fireReady=ignited=kitNear=false;predictionUntil=ignoreGrip=quickHint=0;
        pilot.l.reserved=pilot.r.reserved=false;kitHint="";
        if(!world.Field)HideSignalKit();
        NoteTransition();
    }
    bool SendGear(int kind,int hand,Vector3 pos,Vector3 velocity=default){
        var o=new FieldOrder{run=world.run,kind=kind,hand=hand,pos=pos,velocity=velocity};
        if(Leader){
            if(!host.Signal(Slot,o))return false;
            Publish(true);return true;
        }
        net.SendAction("kit",JsonUtility.ToJson(o));
        predictionUntil=clock+.47f;return true;
    }
    bool HandFree(Palm h)=>h.tracked&&!h.reserved&&(!gun.inHand||h!=gun.primary&&!gun.handling);
    void GearInput(float dt,bool active,ref PlayerPose p){
        pilot.l.reserved=pilot.r.reserved=false;
        kitHint="";
        if(world.phase!=Phase.Field)return;
        team[Slot]=p;
        var s=world.signals[Slot];
        if(Leader||clock>predictionUntil){
            if(!s.Held)flareHand=-1;
            else {flareHand=s.mode-1;ignited=s.Live(world.time);}
        }
        // The right stick retains priority for a locked action.
        if(active&&pilot.r.clicked&&!(gun.inHand&&gun.primary==pilot.r&&gun.locked)){
            if(SendGear(4,1,p.headRot*Vector3.forward)){
                sound.UI("latch",.32f,1.38f);pilot.r.Pulse(.17f,.031f);
            }
        }
        if(flareHand<0){
            if(!active||heldRescue>=0||s.mode!=0||clock<ignoreGrip||world.health[Slot]<=0)return;
            Vector3 pocket=SignalStick.Pocket(body);
            bool nearby=false;
            for(int i=0;i<2;i++){
                Palm hand=i==0?pilot.l:pilot.r;
                if(!HandFree(hand)||(hand.pose.position-pocket).sqrMagnitude>.149f*.149f)continue;
                if(gun.inHand&&(hand.pose.position-body.slots[0].position).sqrMagnitude<(hand.pose.position-pocket).sqrMagnitude+.002f)continue;
                if(!kitNear)hand.Pulse(.132f,.028f);
                nearby=true;
                if(pilot.tips)kitHint="GRIP   /   TAKE FLARE";
                if(!hand.pinch||!Sidearm.CanTouch(p.head,hand.pose.position))continue;
                if(!SendGear(1,i,hand.pose.position))continue;
                flareHand=i;ignited=false;fireReady=!hand.fire;heatPulse=0;
                previousGrip=hand.pose.position;releaseVelocity=Vector3.zero;
                System.Array.Clear(sampleSpeed,0,sampleSpeed.Length);
                hand.Pulse(.31f,.061f);sound.UI("take",.54f,.82f);break;
            }
            kitNear=nearby;
        }
        if(flareHand<0)return;
        Palm h=flareHand==0?pilot.l:pilot.r;
        h.reserved=true;
        bool valid=h.tracked&&active&&pilot.live;
        Vector3 here=valid?h.pose.position:previousGrip;
        var velocity=(here-previousGrip)/Max(.001f,dt);
        if(velocity.sqrMagnitude>385||!valid){
            System.Array.Clear(sampleSpeed,0,sampleSpeed.Length);releaseVelocity=Vector3.zero;
        }else {
            sampleSpeed[speedCursor++%sampleSpeed.Length]=Vector3.ClampMagnitude(velocity,8.28f);
            Vector3 mean=Vector3.zero;
            for(int n=0;n<sampleSpeed.Length;n++)mean+=sampleSpeed[n];
            releaseVelocity=mean*(1.41f/sampleSpeed.Length);
        }
        previousGrip=here;
        if(!h.grab||!valid){
            var pos=valid?SignalStick.Grip(here,h.pose.rotation,flareHand):here;
            if(releaseVelocity.sqrMagnitude<.21f)releaseVelocity=Vector3.zero;
            SendGear(3,flareHand,pos,releaseVelocity);
            if(!ignited)sound.UI("holster",.39f,.827f);
            ignoreGrip=clock+.185f;h.reserved=false;kitNear=false;flareHand=-1;ignited=false;return;
        }
        if(!h.fire)fireReady=true;
        if(!ignited&&fireReady&&h.tap){
            if((here-p.head).sqrMagnitude<.112f){
                kitHint="HOLD AWAY FROM YOUR FACE";quickHint=clock+1.05f;h.Pulse(.19f,.072f);
            }else if(SendGear(2,flareHand,here)){
                ignited=true;heatPulse=.062f;h.Pulse(.59f,.112f);
            }
        }
        if(ignited&&(heatPulse-=dt)<=0){
            heatPulse=.123f+.05f*Sin(15*clock);
            h.Pulse(.068f+.04f*Cos(43*clock),.036f);
        }
        if(pilot.tips){
            if(!ignited)kitHint=clock<quickHint?"HOLD AWAY FROM YOUR FACE":"TRIGGER   /   STRIKE FLARE      RELEASE   /   STOW";
            else kitHint=world.deep?"RELEASE TO THROW   /   KEEP THE PACK BACK":"THROW TO DISTRACT IT    /    MOVE AWAY";
        }
    }
}
}
