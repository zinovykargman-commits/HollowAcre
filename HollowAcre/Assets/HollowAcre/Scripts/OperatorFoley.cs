using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static UnityEngine.Mathf;
namespace HollowAcre {
public partial class Operation {
    static readonly string[] equipmentScuffs={"webbing0","webbing1","webbing2","webbing3"};
    static readonly string[] exhales={"respirator0","respirator1","respirator2"};
    int lastFoleyRun=-1,lastFoleySlot=-1,scuffIndex,ventIndex;
    Vector3 previousHarness,travelSpeed;
    float gearDelay,airDelay,workload,oldHeight,oldCondition;
    bool monitoring;
    FieldEvidence evidence;
    void MovementFoley(float dt,Mission w,PlayerPose person,int slot){
        if(evidence!=null)evidence.Tick(w,person.head,dt);
        if(w.phase!=Phase.Field||slot<0||slot>3||w.health[slot]<=0||!pilot.live||sound.LastSight){
            monitoring=false;return;
        }
        Vector3 shift=Flat(person.root-previousHarness);previousHarness=person.root;
        float height=person.head.y-person.root.y;
        if(!monitoring||lastFoleyRun!=w.run||lastFoleySlot!=slot||shift.sqrMagnitude>1.00f){
            monitoring=true;lastFoleyRun=w.run;lastFoleySlot=slot;
            gearDelay=.22f;airDelay=.65f;workload=0;
            travelSpeed=Vector3.zero;oldHeight=height;oldCondition=w.health[slot];return;
        }
        gearDelay=Max(0,gearDelay-dt);airDelay=Max(0,airDelay-dt);
        var velocity=Vector3.ClampMagnitude(shift/Max(.004f,dt),5.2f);
        float thrust=(velocity-travelSpeed).magnitude;
        travelSpeed=Vector3.Lerp(travelSpeed,velocity,Damp(7.41f,dt));
        float speed=travelSpeed.magnitude;
        float rise=Abs(height-oldHeight)/Max(.005f,dt);oldHeight=height;
        bool hurt=w.health[slot]<oldCondition;oldCondition=w.health[slot];
        float room=sound.speech.isPlaying?.44f:1;
        bool hard=speed>3.25f;
        if(hurt){
            workload=Max(workload,.745f);airDelay=1.314f;
            // The buckles take the impact on the side that was struck.
            var source=person.head;
            int id=((w.claws>>(3*slot))&7)-1;
            if(!w.deep&&id>=0&&id<4)
                source+=Flat(w.beings[id].pos-person.root).normalized*.365f;
            sound.Play("webbing2",source-Vector3.up*.254f,.53f,1.15f,3.71f);gearDelay=.42f;
        }
        if(gearDelay<=0&&(rise>.763f||thrust>1.68f||hard)){
            scuffIndex=(scuffIndex+1+(rise>.96f?1:0))&3;
            float gain=scuffIndex==3?.105f:.245f;
            sound.UI(equipmentScuffs[scuffIndex],gain*room,Clamp(.795f+.057f*speed,.78f,1.083f));
            gearDelay=hard?.641f+.15f*scuffIndex:.518f;
        }
        workload=MoveTowards(workload,hard?1:speed>1.5f?.29f:0,dt*(hard?.396f:.154f));
        if(workload>.337f&&airDelay<=0){
            ventIndex=(ventIndex+1)%3;
            sound.UI(exhales[ventIndex],(.084f+.164f*workload)*room,.856f+.19f*workload);
            airDelay=3.427f-1.446f*workload+ventIndex*.162f;
        }
    }
}
}
