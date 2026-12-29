using System;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
public partial class Operation {
    LowWater drain;
    SurgeonScene colony;
    RouteGrid farmGrid,waterGrid;
    int attended,safe,fixtureAim=-1,heldRescue=-1,heldHand=-1;
    float impactAfter;
    int shotSerial;
    bool followProne;
    Vector3 lastProne;
    readonly float[] canTrip=new float[4];
    partial void PatientStart();
    partial void PatientTick(float dt);
    Texture2D farmPaper,stationPaper;
    int currentPaper=-1;
    void BriefBoard(){
        int target=world.deep?1:0;
        if(currentPaper==target)return;
        officer.deep=world.deep;
        if(!farmPaper)farmPaper=Resources.Load<Texture2D>("Art/Survey");
        if(world.deep&&!stationPaper)stationPaper=Resources.Load<Texture2D>("Art/Spillway");
        Shader.SetGlobalTexture("_Print",world.deep&&stationPaper?stationPaper:farmPaper);
        currentPaper=target;
    }

    void LoadSite(bool field){
        // Stop the old collision set before building walkable cells. Both sites
        // use the same tracking-space origin for the four network slots.
        officer.deep=world.deep;
        GlassRegion(!field?0:world.deep?3:1);
        if(!field)ResetPullout();
        armory.root.gameObject.SetActive(!field);
        farm.root.gameObject.SetActive(field&&!world.deep);
        Yard.Underground=field&&world.deep;
        if(world.deep&&(field||world.phase==Phase.Briefing)&&drain==null){
            drain=new LowWater();
            Physics.SyncTransforms();
            waterGrid=new RouteGrid();
            colony=new SurgeonScene(drain.root,sound,drain.Wake,drain);
            breach=new SurgeonDeath(transform,eye,sound);
            PatientStart();
        }
        if(drain!=null){
            if(!Yard.Underground)colony.Hide();
            drain.root.gameObject.SetActive(Yard.Underground);
        }
        grid=Yard.Underground?waterGrid:farmGrid;
        weather.WaterSurface(farm,Yard.Underground?drain:null);
        host.Map(grid);
        weather.blackout=field&&world.blackout;
        if(field&&!world.deep)foreach(var halo in farm.halos)halo.gameObject.SetActive(!world.blackout);
        Physics.SyncTransforms();
    }
    void ResetSite(){
        ResetPullout();
        shotSerial=0;followProne=false;
        attended=world.aided;safe=world.boarded;
        heldRescue=heldHand=fixtureAim=-1;
        shiftRadio?.Reset();
        if(world.deep)drain.Reset();else scene.Reset();
        for(int j=0;j<4;j++)canTrip[j]=0;
    }
    void ShowSite(Vector3 eyePosition,float dt){
        EquipmentMovement(dt);
        if(!world.deep){
            GlassRegion(Plan.Building(eyePosition)!=0?2:1);
            Creatures(dt);
            farm.StepFixtures(eyePosition,world.fixtures,dt,world.run,world.time);
            farm.UpdateHalos(eyePosition);
            return;
        }
        for(int j=0;j<2;j++)drain.Progress(j,world.chill[j]);
        drain.Tick(eyePosition,world.time,dt,world.pumps,world.blackout);
        sound.Waterline(drain);
        colony.Tick(world,eyePosition,dt);
        PatientTick(dt);
    }
    void WaterCues(){
        if(ice!=world.ice){
            for(int j=0;j<2;j++)if(world.Cold(j)&&(ice&(1<<j))==0){
                sound.Play("ignition",LowWater.Pumps[j],.88f,j==0?.957f:1.04f,27);
                var pump=LowWater.Pumps[j];
                sound.Play("bleedValve",pump+new Vector3(j==0?-.49f:.49f,-.37f,-.02f),.523f,j==0?.973f:1.021f,11.8f);
                sound.Play("sumpRush",pump+new Vector3(j==0?-.61f:.61f,-1.08f,-.33f),.36f,j==0?1:.872f,15.6f);
                if(GroundDistance(pilot.p.head,pump)<2) (touchingHand==1?pilot.r:pilot.l).Pulse(.54f,.19f);
            }
            ui.Show(world.Objective,3.45f);ice=world.ice;
        }
        if(attended!=world.aided||safe!=world.boarded){
            bool returning=safe!=world.boarded;
            int bits=returning?safe^world.boarded:attended^world.aided;
            string name=bits==1?"VOSS":bits==2?"HALE":"BOTH WORKERS";
            ui.Show(world.boarded==3?"BOTH MEN IN LIFT    /    REGROUP":name+(returning?"   /   IN LIFT":"   /   FOLLOWING"),3.74f);
            sound.UI("snap",.273f,returning?1.11f:.82f);
            pilot.l.Pulse(.233f,.084f);
            attended=world.aided;safe=world.boarded;
        }
    }
    void LocalImpact(Vector3 point,bool heavy){
        if(world==null||world.phase!=Phase.Field||clock<impactAfter)return;
        impactAfter=clock+.182f;
        if(GroundDistance(point,pilot.p.head)<8)weather.EquipmentSplash(point,heavy);
        if(Leader)host.Knock(Slot,point,heavy);
        else net.SendAction("impact",JsonUtility.ToJson(new Command{target=world.run,pos=point,gun=heavy?1:0}));
    }
    static bool HandleClear(Vector3 from,Vector3 point){
        Vector3 v=point-from;
        return v.sqrMagnitude<.045f||!Physics.Raycast(from,v.normalized,v.magnitude-.18f,Walls,QueryTriggerInteraction.Ignore);
    }
    void TriggerFixture(int id,int index){
        if(world.deep||world.phase!=Phase.Field||!world.Here(id)||world.health[id]<=0||world.time<canTrip[id]||
            (uint)index>=(uint)farm.FixtureCount||index>30)return;
        var p=team[id];
        var point=farm.FixturePoint(index,p.head);
        if(!(GroundDistance(point,p.root)<1.62f&&HandleClear(p.head,point)))return;
        if(!farm.CanMoveFixture(index,(world.fixtures&(1<<index))==0,team,world.present)){
            if(id==Slot)ui.Show("MOVE CLEAR OF THE PANEL",1.15f);
            return;
        }
        world.fixtures^=1<<index;
        canTrip[id]=world.time+.29f;host.Noise(id,point,index<4?13f:18.5f);
        Publish(true);
    }
    void FixtureInput(){
        fixtureAim=-1;
        if(world.deep||menu.Visible||!pilot.live||world.health[Slot]<=0||focus>=0)return;
        var p=pilot.p;
        float score=2;
        for(int i=0;i<farm.FixtureCount;i++){
            var point=farm.FixturePoint(i,p.head);
            var to=point-p.head;
            if(to.sqrMagnitude>2.36f||GroundDistance(point,p.root)>1.175f)continue;
            float alignment=Vector3.Dot(to.normalized,p.headRot*Vector3.forward);
            float rank=to.sqrMagnitude*.18f+1-alignment;
            if(alignment<.863f||rank>score||!HandleClear(p.head,point))continue;
            fixtureAim=i;score=rank;
        }
        bool trip=pilot.l.pressed1&&fixtureAim>=0;
        for(int i=0;i<2;i++){
            var hand=i==0?pilot.l:pilot.r;
            if(!hand.tracked||gun.inHand&&(hand==gun.primary||gun.handling))continue;
            int ix=farm.FindFixture(hand.pose.position,.179f);
            if(ix<0)continue;
            fixtureAim=ix;trip|=hand.pinch||hand.tap;
            if(trip){hand.Pulse(.31f,.055f);break;}
        }
        if(fixtureAim<0)return;
        help="X    /    "+farm.FixtureHint(fixtureAim);
        if(trip){
            if(Leader)TriggerFixture(Slot,fixtureAim);
            else net.SendAction("handle",fixtureAim.ToString());
        }
    }
    int WaterPad(int k,int i,Vector3 hand,bool retain,bool squeeze){
        if(k==2||k==3){
            if(!squeeze)return -1;
            // Touch the rendered dressing or support the shoulder as before.
            // Leave a larger release margin for the injured arm's movement.
            var man=shift[k-2];
            if(man!=null){
                var point=man.Wound;
                float radius=retain?.254f:.173f;
                if((hand-point).sqrMagnitude<radius*radius||
                    (hand-point).sqrMagnitude<.092f&&
                    Vector3.Distance(body.gloves[i].Tip(1),point)<radius*.732f)return i;
            }
            Vector3 target=world.evac[k-2]+Vector3.up*.857f;
            return Vector3.Distance(hand,target)<(retain?.39f:.312f)?i:-1;
        }
        Vector3 p=Tasks.Spot(k,world,team);
        float reach=retain?.207f:.139f;
        var delta=hand-p;
        if(delta.sqrMagnitude>.13f)return -1;
        if(delta.sqrMagnitude<reach*reach||Vector3.Distance(body.gloves[i].Tip(0),p)<reach||
            Vector3.Distance(body.gloves[i].Tip(1),p)<reach)return i;
        return -1;
    }
    bool KeepTow(){
        if(heldRescue<0||heldHand<0)return false;
        var hand=heldHand==0?pilot.l:pilot.r;
        if(!hand.grab||!hand.tracked||menu.Visible||!pilot.live||gun.inHand&&hand==gun.primary||
            !Tasks.Available(heldRescue+9,world,Slot)||!Tasks.Reach(Tasks.Spot(heldRescue+9,world,team),pilot.p,9+heldRescue,.16f)){
            heldRescue=heldHand=-1;return false;
        }
        return true;
    }
    // Use the host's transport position on every observer. Never change the
    // person's tracked orientation or head-to-controller offsets.
    static void PlaceDown(ref PlayerPose p,Vector3 goal){
        Vector3 d=goal-p.root;
        p.root=goal;p.head+=d;p.left+=d;p.right+=d;p.gunPos+=d;
    }
}
}
