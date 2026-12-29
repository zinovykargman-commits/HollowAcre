#if ACRE_QA
using UnityEngine;
using System;
using System.Collections;
namespace HollowAcre {
public partial class Operation {
    partial void StartMulti(){StartCoroutine(SquadProof());}
    void GroupPhoto(string frame){
        int j=Slot==0?2:0;
        var t=eye.transform;var dir=t.rotation;var prev=t.position;
        var gaze=team[j].root+Y*(frame=="dropped"?.27f:1.21f);
        t.position=team[j].root+new Vector3(.648f,1.553f,1.888f);
        t.LookAt(gaze);ui.Hide();
        // The photographer backs away from their first-person rig. Keep their
        // held kit out of the observer view without disturbing physics.
        bool wasVisible=body.root.gameObject.activeSelf;
        var own=gun.inHand?gun.view.root.GetComponentsInChildren<Renderer>(true):Array.Empty<Renderer>();
        bool[] hidden=new bool[own.Length];
        try{
            for(int i=0;i<own.Length;i++){hidden[i]=own[i].forceRenderingOff;own[i].forceRenderingOff=true;}
            body.root.gameObject.SetActive(false);
            foreach(var mate in peers)mate?.ViewLabel(t.position);
            Review.Shoot(eye,frame,1276,970);
        }finally{
            for(int i=0;i<own.Length;i++)own[i].forceRenderingOff=hidden[i];
            body.root.gameObject.SetActive(wasVisible);
            t.SetPositionAndRotation(prev,dir);
            foreach(var mate in peers)mate?.ViewLabel(prev);
        }
    }
    IEnumerator SquadProof(){
        eye.fieldOfView=60;
        Application.targetFrameRate=55;
        var title=Environment.GetEnvironmentVariable("ACRE_NAME");
        float begin=Time.realtimeSinceStartup;
        Sim(70);
        Click("join");
        menu.invite="127.0.0.1:"+Environment.GetEnvironmentVariable("ACRE_LOCALPORT");
        menu.callsign=title;menu.pin="";Click("link");
        bool registered=false,ready=false,launched=false,briefed=false,onsite=false,photo=false;
        bool shot=false,frozen=false,success=false,drop=false,picked=false,confirmed=false;
        bool shelter=false,rescue=Environment.GetEnvironmentVariable("ACRE_AID")=="1",down=false,attackSeen=false,revived=false,checkedRescue=false;
        int looseMask=0,recoveredMask=0,armedMask=0,seenLoads=0,returned=0;
        bool pickedUpLoad=false;
        bool migration=Environment.GetEnvironmentVariable("ACRE_HANDOVER")=="1",inherited=false;
        int startCount=migration?4:3,mask=(1<<startCount)-1;
        float allAt=0,phaseAt=0,timer=0,report=0,finish=0;
        string old="";
        float regrouped=-1;bool rejoined=false;
        yield return null;
        while(Time.realtimeSinceStartup-begin<82){
            float wall=Time.realtimeSinceStartup;
            if(report<wall){
                report=wall+5;
                Debug.Log($"HA_MULTI {title} {world.phase} slot={Slot} {net.PlayerCount} peers ready={net.AllReady} status={net.Status} ice={world.ice} trapped={world.trapped} age={world.time} interaction={focus} root={pilot.floor} HP={world.health[Slot]}");
            }
            if(!net.Connected&&registered&&!success){
                Check(false,"room lost, "+net.Status);break;
            }
            if(net.Connected){
                if(!registered){registered=true;Debug.Log("HA_MULTI connected "+title+" slot "+Slot);}
                if(world.phase==Phase.Station&&success){
                    if(!rejoined&&menu.page==Page.Squad&&wall>finish+2.7f){
                        Check(net.PlayerCount==3,"server kept squad");
                        Check(menu.page==Page.Squad,"regrouped at deployment terminal");
                        if(!net.Peers[Slot].Ready)Press("ready");
                        rejoined=true;
                    }
                    if(rejoined&&regrouped<0&&net.PlayerCount==3&&net.AllReady){
                        Check(world.blackout==(Environment.GetEnvironmentVariable("ACRE_BLACKOUT")=="1"),"conditions retained on replay");
                        regrouped=wall;
                    }
                    // Wait for the three-way ready handshake before any fixture closes its socket.
                    if(regrouped>0&&wall>regrouped+1.44f)break;
                } else if(!launched&&world.phase==Phase.Station&&net.PlayerCount==startCount){
                    if(allAt==0)allAt=wall;
                    if(!ready&&menu.page==Page.Squad&&wall>allAt+.643f){
                        if(Slot==1)gun.Equip(1);
                        if(Leader&&Environment.GetEnvironmentVariable("ACRE_BLACKOUT")=="1")Press("conditions");
                        Press("ready");ready=true;
                    }
                    if(wall>allAt+1.49f&&!photo){
                        photo=true;Cap("roster",true);
                        int present=0;for(int j=0;j<4;j++)if(peers[j]!=null&&peers[j].root.gameObject.activeInHierarchy)present++;
                        Check(present==startCount-1,"all other operators render");
                    }
                    if(Leader&&ready&&net.AllReady&&wall>allAt+2.81f){
                        Press("deploy");launched=true;
                    }
                }else if(world.phase==Phase.Briefing){
                    launched=true;
                    if(!briefed){briefed=true;phaseAt=wall;Check(sound.command.isPlaying,"briefing audio starts on peer");}
                    if(Leader&&wall>phaseAt+2.5f&&world.time<35)world.time=40.1f;
                    if(phaseAt>0&&wall-phaseAt>1.06f&&timer==0){Cap("team-brief",true);timer=wall;}
                }else if(world.phase==Phase.Field){
                    if(!onsite){onsite=true;phaseAt=wall;DrawFromHip(Slot==1);Check(ready&&briefed,"ready and briefed");Check(world.blackout==(Environment.GetEnvironmentVariable("ACRE_BLACKOUT")=="1"),"shared conditions");}
                    float t=wall-phaseAt;
                    for(int k=0;k<startCount;k++){
                        var p=team[k];
                        if((p.flags&Suit.Loose)!=0)looseMask|=1<<k;
                        if(p.gun>0&&(p.flags&Suit.Stowed)==0&&((p.flags&Suit.LeftMain)!=0)==(k==1)){
                            armedMask|=1<<k;
                            if((looseMask&(1<<k))!=0)recoveredMask|=1<<k;
                        }
                    }
                    for(int j=0;j<startCount;j++){
                        if(j==Slot||peers[j]==null)continue;
                        if(peers[j].SeesLoose(j==1?1:2,1,out var load)){
                            if(load.y<.17f&&load.y>=Yard.Grade(load.x,load.z)-.004f)seenLoads|=1<<j;
                        }else if((seenLoads&(1<<j))!=0)returned|=1<<j;
                    }
                    if(t<6.8f){
                        Position(Mission.Spawn(Slot,true),Plan.Trap+Y*1.43f);
                        gun.primary.trigger=0;
                        if(!shot&&t>.899f){gun.primary.trigger=1;shot=true;}
                        pilot.r.first=t>1.51f&&t<1.711f;
                        if(t>1.16f&&old==""){old="shown";Cap("own-kit",true);GroupPhoto("teammates");}
                        if(!drop&&t>1.84f){gun.primary.squeeze=0;drop=true;}
                        if(t>2.98f&&old!="ground"){old="ground";GroupPhoto("dropped");}
                        if(drop&&!picked&&t>3.48f){
                            Check(gun.onGround,"local loose in shared room");
                            var h=gun.primary;h.pose.position=gun.handle+Y*.035f;h.squeeze=1;picked=true;
                        }
                        if(t>4.24f&&t<5.91f&&gun.LastMag){
                            var other=gun.other;var v=gun.view;
                            other.squeeze=1;
                            if(!pickedUpLoad&&!gun.heldMag)other.pose.position=gun.LastMag.position;
                            else{
                                pickedUpLoad=true;
                                other.pose.rotation=v.root.rotation;
                                other.pose.position=v.well.position+v.root.rotation*v.withdraw*Mathf.Lerp(v.removeLength+.066f,.019f,Mathf.InverseLerp(4.849f,5.567f,t));
                            }
                        }else if(pickedUpLoad)gun.other.squeeze=0;
                        if(t>6.39f&&!confirmed){
                            confirmed=true;
                            Debug.Log($"HA_REMOTE {title} grip={armedMask} loose={looseMask} recovered={recoveredMask}");
                            Debug.Log($"HA_REMOTE {title} loose magazines={seenLoads} returned={returned} local={gun.loaded}");
                            Check((seenLoads|(1<<Slot))==mask,"other loads dropped and at rest");
                            Check((returned|(1<<Slot))==mask,"other loads removed from floor on recovery");
                            Check(pickedUpLoad&&gun.seated&&gun.loaded==gun.capacity-1,"recovered same ammunition count");
                            Check(armedMask==mask,"left and right grip replicated for all players");
                            Check(looseMask==mask,"drops replicated for all players");
                            Check(recoveredMask==mask&&gun.inHand,"recoveries replicated for all players");
                        }
                    }else if(rescue&&t<13.12f){
                        if(Leader&&!down&&t>7){
                            world.health[1]=0;world.bleed[1]=38;
                            Publish(true);
                        }
                        if(world.health[1]<=0)down=true;
                        if(encounter.Playing)attackSeen=true;
                        var baseSpot=Mission.Spawn(1,true);
                        if(Slot!=1&&!shelter){gun.Recall();pilot.r.squeeze=0;shelter=true;}
                        if(Slot==0){
                            Position(baseSpot+new Vector3(-.512f,0,.388f),baseSpot+Y*.732f);
                            float crouch=Band(t,7.5f,8.53f,11.92f,12.66f)*.582f;
                            pilot.p.head-=Y*crouch;pilot.r.pose.position-=Y*crouch;
                            pilot.l.pose.position-=Y*crouch;
                            if(t>8.76f&&t<12.19f&&world.health[1]<=0){
                                var ally=peers[1].body;
                                pilot.l.pose.position=ally.core.TransformPoint(-.186f,.364f,.107f);
                                pilot.l.squeeze=1;
                            }else pilot.l.squeeze=0;
                        }else if(Slot==2){
                            Position(baseSpot+new Vector3(1.99f,0,1.596f),baseSpot+Y*.728f);
                            if(t>8.31f&&old!="injured"&&old!="assistance"){Cap("injured",true);old="injured";}
                            if(t>9.56f&&old!="assistance"){Cap("assistance",true);old="assistance";}
                        }
                        if(Slot==1&&down&&world.health[1]>0&&!revived){
                            revived=true;
                            var palm=gun.primary;palm.squeeze=0;Sim(3);
                            gun.Recall();DrawFromHip(true);
                        }
                        if(t>12.67f&&!checkedRescue){
                            if(shelter)DrawFromHip();
                            checkedRescue=true;
                            Check(down&&world.saved[0]==1&&world.health[1]==62,"contact rescue replicated");
                            Check(attackSeen==(Slot==1)&&!encounter.Playing,"only casualty startled");
                            Check(Slot!=1||revived&&gun.inHand,"rearmed after rescue");
                            Debug.Log($"HA_REMOTE {title} down={down} startle={attackSeen} saved={world.saved[0]} hp={world.health[1]}");
                        }
                    }else if(migration&&Slot==0){
                        Check(Leader&&world.run>0&&world.phase==Phase.Field,"leader exits during the mission");
                        Debug.Log("HA_HANDOFF lead exits after recovery");
                        Leave(false);
                        Debug.Log("HA_MULTI_END "+title+" checks="+checks+" failed="+failed+" left=True");
                        Application.Quit();yield break;
                    }else if(migration&&net.PlayerCount==4){
                        // Other clients have not received the departure yet.
                        pilot.l.first=false;
                    }else if(world.ice!=7){
                        if(migration&&!inherited){
                            inherited=true;
                            Debug.Log($"HA_HANDOFF {Slot} newLead={net.HostId} mask={world.present} run={world.run} t={world.time:F2} rescued={world.saved[0]}");
                            Check(world.run>0&&world.present==14&&net.HostId>0&&net.PlayerCount==3,"leader transfers in field");
                            Check(!rescue||world.saved[0]>=1&&world.health[1]>0,"rescue survives handover");
                        }
                        int member=Slot-(migration?1:0);
                        var use=world.blackout?(!world.Cold(0)?0:!world.Cold(1)?1:2):member;
                        Vector3 goal=Plan.Stations[use];var place=goal-Art.Flat(goal).normalized*1.15f;
                        if(world.blackout){
                            // Cover the same compressor from three sides when there is only one power feed.
                            var radial=Quaternion.Euler(0,58*(member-1),0)*Art.Flat(goal).normalized;
                            place=goal-radial*1.18f;
                        }
                        Position(place,goal);
                        pilot.l.first=!world.Cold(use);
                        if(world.blackout)AutoArm();
                        if(world.Cold(use)&&!frozen){frozen=true;Cap("cold",true);}
                    }else if(!world.trapped){
                        if(!frozen){frozen=true;Cap("cold",true);}
                        var v=Plan.Switch+new Vector3(-1.139f*(Leader?0:Slot),0,-1.14f);
                        Position(v,Plan.Trap+Y*1.6f);if(world.blackout)AutoArm();
                        pilot.l.first=Leader;
                        if(world.lure==1&&old!="lure"){
                            old="lure";Cap("lead",true);
                        }
                    }else{
                        Vector3 d=Plan.Truck+X*(1.295f+.934f*(Slot-(migration?1:0)));
                        Position(d,Plan.Truck);pilot.l.first=Leader;if(world.blackout)AutoArm();
                    }
                }else if(world.Complete){
                    pilot.l.first=false;
                    if(!success){
                        finish=wall;success=true;
                        Check(world.phase==Phase.Success&&world.trapped&&world.ice==7,"synchronized success");
                        Check(world.fired[0]>0&&world.fired[1]>0&&world.fired[2]>0&&(!migration||world.fired[3]>0&&inherited),"shots attributed to all players");
                        Cap("team-end",true);
                    }
                    if(Leader&&wall>finish+1.777f)Press("return");
                }
            }
            Sim(1,Mathf.Clamp(Time.unscaledDeltaTime,.005f,.06f));
            yield return null;
        }
        Check(registered&&success&&regrouped>0&&world.phase==Phase.Station,"returned to armory after shared completion");
        Debug.Log("HA_MULTI_END "+title+" checks="+checks+" failed="+failed+" online="+net.Connected);
        net.Disconnect();Application.Quit();
    }
}
}
#endif
