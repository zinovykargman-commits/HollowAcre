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
    // Keep the real room and input loop alive across a second deployment.
    // Same people and sockets, different objectives, gear and briefing.
    // Mirror a human letting go of X as they move to another switch.
    // One continuous press intentionally remains attached to its first use.
    void ReleaseBetweenTargets(){
        if(!pilot.l.first||xIntent<0||xIntent==24)return;
        if(!Tasks.Available(xIntent,world,Slot)||!Tasks.Reach(Tasks.Spot(xIntent,world,team),pilot.p,xIntent))
            pilot.l.first=false;
    }
    void FarmFinish(int member){
        if(world.AdultDown){
            var remains=world.beings[0].pos;
            Position(remains+Quaternion.Euler(0,73*member,0)*Z*.917f,remains+Y*.584f);
        }else Position(Plan.Switch+new Vector3(-1.139f*member,0,-1.14f),Plan.Trap+Y*1.6f);
    }
    IEnumerator SecondSite(bool wasDeep){
        int number=world.run,mask=world.present;
        int member=Mission.Bits(mask&((1<<Slot)-1));
        bool deep=!wasDeep,hard=!world.blackout;
        bool launched=false,briefed=false,onsite=false,pressed=false,ended=false,ack=false;
        float trace=0;
        float start=Time.realtimeSinceStartup,phase=start,arrived=-1;
        Check(net.PlayerCount==3&&net.AllReady&&world.phase==Phase.Station,"squad holds after first deployment");
        pilot.l.first=pilot.r.first=false;
        pilot.l.trigger=pilot.r.trigger=pilot.l.squeeze=pilot.r.squeeze=0;
        reload=0;
        while(net.Connected&&Time.realtimeSinceStartup-start<78){
            float now=Time.realtimeSinceStartup;
            if(!launched&&world.phase==Phase.Station){
                if(Leader&&!pressed){
                    Press(deep?"water":"farm");Press("conditions");pressed=true;
                }
                if(Leader&&net.AllReady&&now>start+1.6f){Press("deploy");launched=true;}
            }else if(world.phase==Phase.Briefing){
                launched=true;
                if(!briefed){
                    briefed=true;phase=now;
                    Check(world.run==number+1&&world.deep==deep&&world.blackout==hard&&world.present==mask,"second deployment and roster");
                    Check(sound.command.isPlaying&&sound.command.clip.name==(deep?"briefDeep":"brief"),"other recording plays");
                    Check(world.trapped==false&&world.ice==0&&world.aided==0&&world.boarded==0&&world.fixtures==0,"objectives and switches reset");
                    Check(world.saved[0]==0&&world.bleed[1]==0&&world.proneMask==0&&world.health[1]==100,"no casualty carries over");
                    Check(world.decoded==-1&&world.signals[2].mode==0&&!world.marks[2].Visible(world.time)&&world.kicked==0&&world.balanced==0,"new deployment resets consumables and devices");
                    Debug.Log("HA_ROTATE briefing "+world.Title+" run "+world.run);
                }
                if(Leader&&now-phase>1.75f&&world.time<36)world.time=40.54f;
            }else if(world.phase==Phase.Field){
                if(!onsite){
                    onsite=true;phase=now;
                    Check(briefed&&Yard.Underground==deep&&grid==(deep?waterGrid:farmGrid),"correct floor after switching");
                    Check(farm.root.gameObject.activeSelf!=deep&&drain!=null&&drain.root.gameObject.activeSelf==deep,"old scene disabled");
                    Check(world.fired[Slot]==0&&world.kills[Slot]==0&&world.health[Slot]==100&&world.Count==3,"field stats reset");
                    DrawFromHip();Cap("second-start",true);
                }
                pilot.l.first=false;
                if(now-phase<.71f){
                    Position(Mission.Spawn(Slot,true),Plan.Trap+Y*1.54f);
                }else if(deep){
                    int side=member%2;
                    if(world.pumps!=3){
                        if(world.Cold(side))side=1-side;
                        var p=LowWater.Pumps[side];
                        Position(p-Z*1.04f+X*(member==2?.623f:0),p);
                        pilot.l.first=true;
                    }else if(world.aided!=3){
                        if((world.aided&(1<<side))!=0)side=1-side;
                        var p=LowWater.Workers[side];
                        Position(p-Z*.923f+X*(member==2?.684f:0),p+Y*.83f);
                        pilot.l.first=true;
                    }else{
                        Position(LowWater.Exit+X*(1.31f+.826f*member)+Z*(member==2?1.07f:0),LowWater.Exit);pilot.l.first=Leader;
                    }
                }else if(world.ice!=7){
                    int use=world.blackout?(!world.Cold(0)?0:!world.Cold(1)?1:2):member;
                    Vector3 p=Plan.Stations[use],radial=Quaternion.Euler(0,world.blackout?58*(member-1):0,0)*Art.Flat(p).normalized;
                    Position(p-radial*1.18f,p);pilot.l.first=!world.Cold(use);
                }else if(!world.trapped){
                    FarmFinish(member);
                    pilot.l.first=Leader;
                }else{
                    Position(Plan.Truck+X*(1.295f+.934f*member),Plan.Truck);pilot.l.first=Leader;
                }
                if(gun.inHand)AutoArm();
                ReleaseBetweenTargets();
                if(now>=trace){
                    trace=now+3;
                    Debug.Log($"HA_ROTATE_STEP age={world.time:F1} mask={world.ice} at={pilot.floor} previous={lastTask} intent={xIntent} focus={focus} gate={world.gate:F2} adult={world.beings[0].state} hp={world.health[Slot]}");
                }
            }else if(world.Complete){
                pilot.l.first=false;
                if(!ended){
                    ended=true;phase=now;
                    Check(onsite&&world.phase==Phase.Success&&world.present==mask,"second site extracted as same team");
                    Check(deep?world.aided==3&&world.boarded==3&&world.pumps==3:world.trapped&&world.ice==7,"correct second objectives");
                    Check(menu.record.improved&&menu.record.seconds>0,"second site records a full crew time");
                    Cap("second-end",true);
                    Debug.Log("HA_ROTATE "+world.Title+" "+world.phase+" roster "+world.present+" second clock "+menu.record.seconds);
                }
                if(Leader&&now-phase>1.66f)Press("return");
            }else if(ended&&world.phase==Phase.Station){
                // Verify attendance before tearing down any of the three
                // sockets. Returning to the station resets the ready flags.
                if(!ack&&menu.page==Page.Squad&&now>phase+2.84f){
                    ack=true;Check(net.PlayerCount==3&&world.present==mask,"all members present after returning");
                    if(!net.Peers[Slot].Ready)Press("ready");
                }
                if(ack&&arrived<0&&net.PlayerCount==3&&net.AllReady){
                    Check(ended&&net.Connected&&menu.page==Page.Squad,"armory after both deployments");
                    arrived=now;Debug.Log("HA_ROTATE all three ready again");
                }
                if(arrived>=0&&now>arrived+1.64f)break;
            }
            Sim(1,Mathf.Clamp(Time.unscaledDeltaTime,.005f,.06f));
            yield return null;
        }
        Check(ended&&arrived>=0&&world.phase==Phase.Station,"second return handshake");
    }
    IEnumerator SquadProof(){
        eye.fieldOfView=60;
        Application.targetFrameRate=55;
        var title=Environment.GetEnvironmentVariable("ACRE_NAME");
        float begin=Time.realtimeSinceStartup;
        Sim(70);
        Click("join");
        menu.invite="127.0.0.1:"+Environment.GetEnvironmentVariable("ACRE_LOCALPORT");
        menu.callsign=title;menu.pin="";
        if(Environment.GetEnvironmentVariable("ACRE_BRIDGE")=="1"){
            menu.invite="ws://"+menu.invite;menu.pin=Environment.GetEnvironmentVariable("ACRE_ROOMCODE");
        }
        Click("link");
        bool registered=false,ready=false,launched=false,briefed=false,onsite=false,photo=false;
        bool shot=false,frozen=false,success=false,drop=false,picked=false,confirmed=false;
        bool shelter=false,rescue=Environment.GetEnvironmentVariable("ACRE_AID")=="1",down=false,attackSeen=false,revived=false,checkedRescue=false;
        int looseMask=0,recoveredMask=0,armedMask=0,seenLoads=0,returned=0;
        bool pickedUpLoad=false,ejectSent=false;
        float releaseButton=0,previousFrame=0;
        bool wireTest=Environment.GetEnvironmentVariable("ACRE_BATCH")=="1",paired=false,restored=false;
        bool deep=Environment.GetEnvironmentVariable("ACRE_LOW")=="1";
        bool dragging=Environment.GetEnvironmentVariable("ACRE_TOW")=="1",pulled=false;
        float offset=dragging?2.34f:0;
        bool fieldGear=Environment.GetEnvironmentVariable("ACRE_GEAR")=="1";
        bool feather=Environment.GetEnvironmentVariable("ACRE_FEATHER")=="1",quietView=false;
        bool migration=Environment.GetEnvironmentVariable("ACRE_HANDOVER")=="1",inherited=false;
        int startCount=migration?4:3,mask=(1<<startCount)-1;
        bool exitsMidEscort=deep&&migration&&Environment.GetEnvironmentVariable("ACRE_ESCAPE")=="1";
        bool pressureTest=exitsMidEscort&&Environment.GetEnvironmentVariable("ACRE_TREAT")=="1",treated=false,sawWrap=false;
        bool fixture=!deep&&Environment.GetEnvironmentVariable("ACRE_FIXTURE")=="1",observed=false,reset=false;
        var stance=Vector3.zero;var target=Vector3.zero;bool positioned=false,changedLead=false;
        float allAt=0,phaseAt=0,timer=0,report=0,finish=0;
        string old="";
        float regrouped=-1;bool rejoined=false;
        yield return null;
        while(Time.realtimeSinceStartup-begin<92){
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
                        Check(world.blackout==(Environment.GetEnvironmentVariable("ACRE_BLACKOUT")=="1")&&deep==world.deep,"conditions retained on replay");
                        regrouped=wall;
                    }
                    // Wait for the three-way ready handshake before any fixture closes its socket.
                    if(regrouped>0&&wall>regrouped+1.44f){
                        if(Environment.GetEnvironmentVariable("ACRE_ROTATE")=="1")yield return SecondSite(deep);
                        break;
                    }
                } else if(!launched&&world.phase==Phase.Station&&net.PlayerCount==startCount){
                    if(allAt==0)allAt=wall;
                    if(!ready&&menu.page==Page.Squad&&wall>allAt+.643f){
                        if(Slot==1)gun.Equip(1);
                        if(Leader&&deep)Press("water");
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
                    if(!briefed){briefed=true;phaseAt=wall;Check(world.deep==deep&&sound.command.isPlaying&&sound.command.clip.name==(deep?"briefDeep":"brief"),"briefing audio starts on peer");}
                    if(Leader&&wall>phaseAt+2.5f&&world.time<35)world.time=40.1f;
                    if(phaseAt>0&&wall-phaseAt>1.06f&&timer==0){Cap("team-brief",true);timer=wall;}
                }else if(world.phase==Phase.Field){
                    if(!onsite){onsite=true;phaseAt=wall;DrawFromHip(Slot==1);Check(ready&&briefed,"ready and briefed");Check(world.blackout==(Environment.GetEnvironmentVariable("ACRE_BLACKOUT")=="1"),"shared conditions");}
                    float raw=wall-phaseAt,t=fixture&&raw>10.96f?raw-4.16f:raw;
                    bool gearWindow=fieldGear&&raw>=6.8f&&raw<15.887f;
                    if(fieldGear&&raw>=15.887f)t-=9.087f;
                    bool switchTest=fixture&&raw>=6.8f&&raw<=10.96f;
                    bool handoff=migration&&(!exitsMidEscort||world.aided==3);
                    if(t<13.2f+offset&&Leader&&deep&&rescue)for(int q=0;q<4;q++)world.protect[q]=2;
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
                        // Reading back two full screenshots can span the whole
                        // old 200 ms input window. Always deliver the button edge
                        // on an actual game tick before ordering the weapon drop.
                        if(!ejectSent&&t>1.51f){
                            releaseButton=t+.169f;ejectSent=true;
                            Debug.Log($"HA_EJECT_PRESS at={t:F3} previous={previousFrame:F3} seated={gun.seated}");
                        }
                        pilot.r.first=ejectSent&&t<releaseButton;previousFrame=t;
                        if(t>1.16f&&old==""){old="shown";Cap("own-kit",true);GroupPhoto("teammates");}
                        if(!drop&&ejectSent&&t>Mathf.Max(1.84f,releaseButton+.058f)){
                            Check(!gun.seated,"magazine physically released before dropping weapon");
                            gun.primary.squeeze=0;drop=true;
                        }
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
                        if(wireTest&&t>4.036f&&!paired&&Slot==1){
                            // Simulate the delayed transport flushing two queued
                            // trigger events plus a repeat and stale mission packet.
                            paired=true;
                            void Up(int serial,int run){
                                var cmd=new Command{target=run,serial=serial,gun=1,pos=pilot.p.head,dir=Y};
                                net.SendAction("shot",JsonUtility.ToJson(cmd));
                            }
                            Up(++shotSerial,world.run);Up(++shotSerial,world.run);Up(shotSerial,world.run);Up(shotSerial+1,world.run-1);
                        }
                        if(t>6.39f&&!confirmed){
                            confirmed=true;
                            if(wireTest)Check(world.fired[1]==3,"paired, stale and duplicate deliveries reconciled "+world.fired[1]);
                            Debug.Log($"HA_REMOTE {title} grip={armedMask} loose={looseMask} recovered={recoveredMask}");
                            Debug.Log($"HA_REMOTE {title} loose magazines={seenLoads} returned={returned} local={gun.loaded}");
                            Check((seenLoads|(1<<Slot))==mask,"other loads dropped and at rest");
                            Check((returned|(1<<Slot))==mask,"other loads removed from floor on recovery");
                            Check(pickedUpLoad&&gun.seated&&gun.loaded==gun.capacity-1,"recovered same ammunition count");
                            Check(armedMask==mask,"left and right grip replicated for all players");
                            Check(looseMask==mask,"drops replicated for all players");
                            Check(recoveredMask==mask&&gun.inHand,"recoveries replicated for all players");
                        }
                    }else if(gearWindow){
                        RoomKit(raw-6.8f);
                    }else if(switchTest){
                        if(Leader)for(int q=0;q<4;q++)world.protect[q]=2;
                        if(Slot==2){
                            if(!positioned){
                                positioned=true;
                                Check(Locate(0,out stance,out target),"clear stance for remote switch");
                            }
                            Position(stance,target);
                            pilot.l.pose.position=target;
                            pilot.l.squeeze=(raw>7.53f&&raw<8.28f)?1:0;
                            pilot.l.first=raw>9.37f&&raw<9.91f;
                        }
                        if(!observed&&raw>8.65f){
                            observed=true;Check(world.fixtures==1,"remote fixture shared after held grip");
                            if(Slot==2)Cap("shared-switch",true);
                        }
                        if(!reset&&raw>10.56f){
                            reset=true;Check(world.fixtures==0,"remote X resets shared fixture");
                        }
                    }else if(rescue&&t<13.12f+offset){
                        if(Leader&&!down&&t>7){
                            world.health[1]=0;world.bleed[1]=38;
                            Publish(true);
                        }
                        if(world.health[1]<=0)down=true;
                        if(Attacking)attackSeen=true;
                        if(dragging&&world.Towed(1)&&Art.GroundDistance(world.prone[1],Mission.Spawn(1,true))>.81f)pulled=true;
                        var baseSpot=Mission.Spawn(1,true);
                        if(Slot!=1&&!shelter){gun.Recall();pilot.r.squeeze=0;shelter=true;}
                        if(Slot==0){
                            var walk=dragging?Z*(1.875f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(9.04f,10.92f,t))):Vector3.zero;
                            Position(baseSpot+new Vector3(-.512f,0,.388f)+walk,baseSpot+walk+Y*.732f);
                            float crouch=Band(t,7.5f,8.53f,11.92f+offset,12.66f+offset)*.582f;
                            pilot.p.head-=Y*crouch;pilot.r.pose.position-=Y*crouch;
                            pilot.l.pose.position-=Y*crouch;
                            if(t>8.76f&&t<12.19f+offset&&world.health[1]<=0){
                                var ally=peers[1].body;
                                pilot.l.pose.position=ally.core.TransformPoint(-.186f,.364f,.107f);
                                pilot.l.squeeze=1;
                            }else pilot.l.squeeze=0;
                        }else if(Slot==2){
                            Position(baseSpot+new Vector3(1.99f,0,1.596f),baseSpot+Y*.728f);
                            if(t>8.31f&&old!="injured"&&old!="assistance"){Cap("injured",true);old="injured";}
                            if(t>9.56f&&old!="assistance"){Cap("assistance",true);old="assistance";}
                        }
                        if(wireTest&&dragging&&Slot==1&&down&&!revived){
                            pilot.live=t<=9.56f||t>=11.277f;
                            if(t>12.27f&&!restored&&world.health[1]<=0){
                                Check(world.Anchored(1)&&Art.GroundDistance(pilot.floor,world.prone[1])<.14f,"tracked origin converged after loss");
                                restored=true;
                            }
                        }
                        if(Slot==1&&down&&world.health[1]>0&&!revived){
                            revived=true;
                            var palm=gun.primary;palm.squeeze=0;Sim(3);
                            gun.Recall();DrawFromHip(true);
                        }
                        if(t>12.67f+offset&&!checkedRescue){
                            if(dragging)Check(pulled&&!world.Towed(1),"shoulder drag moved casualty and released");
                            if(shelter)DrawFromHip();
                            checkedRescue=true;
                            Check(down&&world.saved[0]==1&&world.health[1]==62,"contact rescue replicated");
                            Check(attackSeen==(Slot==1)&&!Attacking,"only casualty startled");
                            Check(Slot!=1||revived&&gun.inHand,"rearmed after rescue");
                            Debug.Log($"HA_REMOTE {title} down={down} startle={attackSeen} saved={world.saved[0]} hp={world.health[1]}");
                        }
                    }else if(handoff&&Slot==0){
                        Check(Leader&&world.run>0&&world.phase==Phase.Field,"leader exits during the mission");
                        if(pressureTest)Check(treated,"leader stabilized by touch");
                        if(exitsMidEscort)Check(world.aided==3&&world.escort[0]==0,"depart with a worker in tow");
                        Debug.Log("HA_HANDOFF lead exits after recovery");
                        Leave(false);
                        Debug.Log("HA_MULTI_END "+title+" checks="+checks+" failed="+failed+" left=True");
                        Application.Quit();yield break;
                    }else if(handoff&&net.PlayerCount==4){
                        // Other clients have not received the departure yet.
                        pilot.l.first=false;
                    }else if(deep){
                        if(handoff&&!inherited){
                            inherited=true;
                            Check(world.run>0&&world.present==14&&net.HostId>0&&net.PlayerCount==3,"new leader keeps station");
                            if(fieldGear){
                                Check(world.decoded==world.tape&&world.reader==2&&world.marks[2].seen==12,"tape and acknowledgement survive handoff");
                                Check(world.signals[2].mode==0&&world.spareSignal<0,"one spare issued under migration");
                                Check(feather?world.balanced==3&&world.kicked==0:world.kicked==3,"both starters retained across handoff");
                            }
                        }
                        int member=Slot-(handoff?1:0);
                        int side=exitsMidEscort&&world.aided!=3?(Slot==0?0:1):member%2;
                        if(exitsMidEscort&&inherited&&world.escort[0]>0)changedLead=true;
                        if(world.pumps!=3){
                            if(world.Cold(side))side=1-side;
                            var p=LowWater.Pumps[side];
                            Position(p-Z*1.078f+X*(member==2?.618f:0),p);
                            pilot.l.first=!(feather&&world.Surging(side)&&world.chill[side]>.397f);
                            if(feather&&!quietView&&world.Cushioned(side)){
                                quietView=true;Cap("shared-release",true);
                            }
                            if(!frozen&&world.chill[side]>.32f){Cap("shared-pump",true);frozen=true;}
                        }else if(world.aided!=3){
                            if(!exitsMidEscort&&(world.aided&(1<<side))!=0)side=1-side;
                            if(pressureTest&&Slot==2)side=0;
                            var p=LowWater.Workers[side];
                            Position(p-Z*.923f+X*(member==2?.684f:member==3?-.684f:0),p+Y*.83f);
                            pilot.l.first=!exitsMidEscort||Slot<2;
                            if(pressureTest){
                                pilot.l.first=false;
                                if(Slot<2){
                                    var hand=gun.other;
                                    var point=shift[side].Wound;
                                    Position(p-Z*.804f,point);
                                    pilot.p.head=pilot.floor+Y*1.06f;
                                    pilot.p.headRot=Quaternion.LookRotation(point-pilot.p.head);
                                    gun.primary.pose.position-=Y*.56f;
                                    var normal=(pilot.p.head-point).normalized;
                                    hand.pose.position=point+normal*.129f;hand.aim=hand.pose.rotation=Quaternion.LookRotation(-normal);
                                    hand.squeeze=1;
                                    if(touchingHand==(hand==pilot.l?0:1)&&world.firstAid[side]>.49f&&!treated){
                                        treated=true;Cap("treatment",true);
                                    }
                                }else{
                                    Position(p+X*(Slot==2?-1.62f:1.61f)-Z*.71f,p-Z*.41f+Y*.731f);
                                    pilot.p.head-=Y*.49f;
                                    pilot.p.headRot=Quaternion.LookRotation(p-Z*.41f+Y*.76f-pilot.p.head);
                                    pilot.r.pose.position-=Y*.498f;pilot.l.pose.position-=Y*.498f;
                                    if(!sawWrap&&world.firstAid[side]>.64f&&world.firstAid[side]<.98f){
                                        sawWrap=true;Cap("field-dressing",true);
                                    }
                                }
                            }
                        }else{
                            if(pressureTest&&Slot<2)gun.other.squeeze=0;
                            Position(LowWater.Exit+X*(1.31f+.826f*member)+Z*(member==2?1.07f:0),LowWater.Exit);
                            pilot.l.first=Leader;
                            if(world.boarded!=0&&old!="boarding"){old="boarding";Cap("boarding",true);}
                        }
                        if(gun.inHand&&!(pressureTest&&world.pumps==3&&world.aided!=3))AutoArm();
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
                        FarmFinish(Leader?0:Slot);if(world.blackout)AutoArm();
                        pilot.l.first=Leader;
                        if(world.lure==1&&old!="lure"){
                            old="lure";Cap("lead",true);
                        }
                    }else{
                        Vector3 d=Plan.Truck+X*(1.295f+.934f*(Slot-(migration?1:0)));
                        Position(d,Plan.Truck);pilot.l.first=Leader;if(world.blackout)AutoArm();
                    }
                    ReleaseBetweenTargets();
                }else if(world.Complete){
                    pilot.l.first=false;
                    if(!success){
                        finish=wall;success=true;
                        Check(world.deep==deep&&world.phase==Phase.Success&&(deep?world.boarded==3&&world.aided==3&&world.pumps==3:world.trapped&&world.ice==7),"synchronized success");
                        Check(world.fired[0]>0&&world.fired[1]>0&&world.fired[2]>0&&(!migration||world.fired[3]>0&&inherited),"shots attributed to all players");
                        if(feather){
                            Check(quietView&&world.balanced==3&&world.kicked==0&&world.sharedStart!=0,"released both starters, including shared panel");
                            Debug.Log($"HA_SHARED quiet={world.balanced} kicked={world.kicked} shared={world.sharedStart} observed={quietView}");
                        }
                        if(fieldGear)Check(copiedCheck&&FieldArchive.Saved(world.tape),"team archive retained at exit");
                        if(fixture)Check(observed&&reset,"both switch transitions observed");
                        if(pressureTest)Check(Slot==1?treated:sawWrap,"contact or dressing observed over network");
                        Check(migration?menu.record.seconds==0:menu.record.improved,"record eligibility follows roster");
                        if(exitsMidEscort)Check(changedLead,"worker followed another living operator before boarding");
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
