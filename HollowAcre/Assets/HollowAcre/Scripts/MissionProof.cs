#if ACRE_QA
using System;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Review {
    void MissionProof(Yard y) {
        Physics.SyncTransforms();var grid=new RouteGrid();
        PlayerPose[] list=new PlayerPose[4];
        void Place(int i,Vector3 spot,Vector3 aim){
            var p=new PlayerPose{root=Flat(spot),height=1.66f,head=Flat(spot)+Vector3.up*1.66f};
            p.headRot=Quaternion.LookRotation(aim-p.head);
            list[i]=p;
        }
        var w=new Mission{present=1};w.BeginField();
        var sim=new Simulation(grid,list,w);
        void Tick(float secs,int use=-1,int player=0){
            for(int j=0;j<(int)(60*secs);j++){sim.Control(player,use);sim.Tick(1/60f);}
        }
        void Near(int i,Vector3 p){var goal=Tasks.Spot(i,w,list);Place(0,p,goal);int a=Tasks.Choose(w,0,list);
            Check(a==i,"can interact with "+i+" from "+p+" : "+a);}
        for(int i=0;i<3;i++){
            var p=Plan.Stations[i];
            var pt=p-Flat(p).normalized*.911f;
            Near(i,pt);
        }
        for(int i=0;i<4;i++){
            var p=Plan.Ammo[i];Near(i+5,p-Flat(p).normalized*1.05f);
        }
        Place(0,Plan.Arrival,Plan.Trap);
        w.protect[0]=10000;
        for(int i=0;i<3;i++){
            var p=Plan.Stations[i];
            Near(i,p-Flat(p).normalized*1.07f);
            Tick(4,i);Check(w.Cold(i),"froze "+i);
        }
        Near(3,Plan.Switch-Vector3.forward*.891f);
        Tick(1.12f,3);Check(w.lure==1,"lure start");
        for(int j=0;j<190&&!w.Inside;j++)Tick(.104f);
        Check(w.Inside,"adult reached pen "+w.beings[0].pos);
        Tick(.91f,3);Check(w.trapped,"gate latched");
        Near(4,Plan.Truck+Vector3.right*1.26f);Tick(2,4);
        Check(w.phase==Phase.Success,"extracted");
        foreach(var from in new[]{Plan.Arrival,new Vector3(-18.3f,0,2.63f),new Vector3(17.63f,0,-3.23f),new Vector3(-5.58f,0,18.36f),new Vector3(0,0,15.36f),new Vector3(6,0,-2.58f)}){
            w=new Mission{present=1};w.BeginField();sim=new Simulation(grid,list,w);
            w.beings[0].pos=from;w.beings[0].Enter(BehaviourState.Lured);
            w.lure=1;w.ice=7;
            Tick(19);
            Check(w.Inside,"lure route from "+from+" to "+w.beings[0].pos);
        }
        w=new Mission{present=1};w.BeginField();sim=new Simulation(grid,list,w);
        Place(0,Plan.Arrival,Plan.Trap);Tick(75);
        Check(w.phase==Phase.Failure,"unattended mission fails "+w.health[0]+" "+w.beings[0].pos);
        w=new Mission{present=3};w.BeginField();sim=new Simulation(grid,list,w);
        Place(0,Plan.Arrival,Plan.Trap);Place(1,Plan.Arrival+Vector3.right,Plan.Trap);w.health[1]=0;w.bleed[1]=20;
        Tick(3.2f,10);Check(w.health[1]==62&&w.saved[0]==1,"revive");
        w.beings[0].pos=Plan.Arrival+Vector3.forward*4;
        w.beings[0].yaw=180;
        var unit=w.beings[0];
        for(int i=0;i<7;i++){
            var p=list[0].head;
            sim.Shoot(0,new Command{pos=p,dir=(unit.pos+Vector3.up*1.42f-p).normalized,gun=1});
            Tick(.15f);
        }
        Check(unit.state==BehaviourState.Stun&&unit.Alive,"adult stagger");
        var copy=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(w));
        Check(copy.present==3&&copy.beings[0].state==w.beings[0].state&&copy.saved[0]==1,"round trip snapshot");
        w=new Mission{present=3,blackout=true};w.BeginField();sim=new Simulation(grid,list,w);
        for(int j=0;j<2;j++){
            var position=Plan.Stations[j];Place(j,position-Flat(position).normalized,position);w.protect[j]=300;
        }
        void Pair(int frames,int x,int y){
            for(int j=0;j<frames;j++){sim.Control(0,x);sim.Control(1,y);sim.Tick(1/72f);}
        }
        Pair(114,0,1);Check(w.powered==0&&w.chill[0]>.25f&&w.chill[1]==0,"generator grants one switch");
        Pair(45,-1,1);Check(w.powered==1&&w.chill[1]>.1f,"switch transfer");
        Pair(55,0,1);Check(w.powered==1,"cannot steal power");
        Pair(315,0,1);Check(w.Cold(1)&&!w.Cold(0)&&w.powered==0,"free unit when complete");
        Pair(390,0,1);Check(w.Frozen==2&&w.powered==-1,"automatic handoff");
        Check(w.eggs[2].live||w.beings[3].Alive||w.eggs[0].source==-1&&w.eggs[0].live,"brood pressure");
        copy=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(w));
        Check(copy.blackout&&copy.Frozen==2&&copy.powered==-1,"condition snapshot");
        w=new Mission{present=1};w.BeginField();sim=new Simulation(grid,list,w);
        Place(0,Plan.Arrival,Plan.Trap);w.protect[0]=60;w.spawnTime=100;w.searchAt=100;
        w.beings[0].Enter(BehaviourState.Retch);Tick(1.45f);
        Check(w.eggs[0].live&&w.eggs[0].source==-1,"adult expelled egg");
        Tick(10.8f);Check(w.beings[1].Alive&&!w.eggs[0].live,"brood hatches");
        w.eggs[2].live=true;w.eggs[2].spot=Plan.Arrival;w.eggs[2].left=8;
        Tick(1,15);Check(!w.eggs[2].live&&!w.beings[3].Alive,"intercept hatch");
        foreach(int gun in new[]{1,2}){
            w=new Mission{present=3,run=51};w.BeginField();sim=new Simulation(grid,list,w);
            Place(0,Plan.Arrival,Plan.Trap);
            Place(1,Plan.Arrival+Vector3.right,Plan.Trap);w.time=10;
            int rounds=0;void Send(int serial,int mission=51){
                sim.PeerShot(1,new Command{serial=serial,target=mission,gun=gun,pos=list[1].head,dir=Vector3.up});
                rounds=w.fired[1];
            }
            Send(1);Send(2);
            Check(rounds==2,"coalesced legitimate shots "+gun);
            Send(3);Check(rounds==2,"third burst bounded "+gun);
            w.time+=.31f;Send(1);Send(4,50);Check(rounds==2,"duplicate and old operation ignored "+gun);
            Send(4);Check(rounds==3,"normal cadence restored "+gun);
            w.protect[0]=120;w.health[1]=0;w.bleed[1]=38;
            for(int j=0;j<120;j++){
                var spot=Plan.Arrival+Vector3.forward*(j*.014f);
                Place(0,spot,spot+Vector3.right*.72f+Vector3.up*.76f);
                sim.Control(0,17);sim.Tick(1/72f);
            }
            Check(w.Towed(1)&&GroundDistance(list[1].root,w.prone[1])>.86f,"controlled drag despite stale pose");
            Vector3 parked=w.prone[1];
            w=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(w));
            sim=new Simulation(grid,list,w);Tick(1);
            Check(!w.Towed(1)&&w.Anchored(1)&&(w.DownAt(1,list)-parked).sqrMagnitude<.001f,"tracking loss and authority migration preserve casualty");
            Place(0,parked-Vector3.forward*.716f,parked+Vector3.up*.77f);
            Tick(3,10);
            Check(!w.Anchored(1)&&w.health[1]==62&&w.saved[0]==1,"revive at settled location clears marker");
        }
        Debug.Log("HA_MISSION_PROOF "+passed+" checks passed");
    }
}
}
#endif
