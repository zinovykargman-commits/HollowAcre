#if ACRE_QA
using UnityEngine;
using System;
using System.Collections;
namespace HollowAcre {
public partial class Operation {
    partial void StartMulti(){StartCoroutine(SquadProof());}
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
        bool shot=false,frozen=false,success=false;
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
                } else if(!launched&&world.phase==Phase.Station&&net.PlayerCount==3){
                    if(allAt==0)allAt=wall;
                    if(!ready&&menu.page==Page.Squad&&wall>allAt+.643f){
                        if(Slot==1)gun.Equip(1);
                        if(Leader&&Environment.GetEnvironmentVariable("ACRE_BLACKOUT")=="1")Press("conditions");
                        Press("ready");ready=true;
                    }
                    if(wall>allAt+1.49f&&!photo){
                        photo=true;Cap("roster",true);
                        int present=0;for(int j=0;j<4;j++)if(peers[j]!=null&&peers[j].root.gameObject.activeInHierarchy)present++;
                        Check(present==2,"two other operators render");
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
                    if(!onsite){onsite=true;phaseAt=wall;Check(ready&&briefed,"ready and briefed");Check(world.blackout==(Environment.GetEnvironmentVariable("ACRE_BLACKOUT")=="1"),"shared conditions");}
                    float t=wall-phaseAt;
                    if(t<2.1f){
                        Position(Mission.Spawn(Slot,true),Plan.Trap+Y*1.43f);
                        pilot.r.trigger=0;
                        if(!shot&&t>.899f){pilot.r.trigger=1;shot=true;}
                        if(t>1.87f&&old!="shown"){old="shown";Cap("teammates",true);}
                    }else if(world.ice!=7){
                        var use=world.blackout?(!world.Cold(0)?0:!world.Cold(1)?1:2):Slot;
                        Vector3 goal=Plan.Stations[use];var place=goal-Art.Flat(goal).normalized*1.15f;
                        if(world.blackout){
                            // Cover the same compressor from three sides when there is only one power feed.
                            var radial=Quaternion.Euler(0,58*(Slot-1),0)*Art.Flat(goal).normalized;
                            place=goal-radial*1.18f;
                        }
                        Position(place,goal);
                        pilot.l.first=!world.Cold(use);
                        if(world.blackout)AutoArm();
                        if(world.Cold(use)&&!frozen){frozen=true;Cap("cold",true);}
                    }else if(!world.trapped){
                        if(!frozen){frozen=true;Cap("cold",true);}
                        var v=Plan.Switch+new Vector3(-1.139f*Slot,0,-1.14f);
                        Position(v,Plan.Trap+Y*1.6f);if(world.blackout)AutoArm();
                        pilot.l.first=Slot==0;
                        if(world.lure==1&&old!="lure"){
                            old="lure";Cap("lead",true);
                        }
                    }else{
                        Vector3 d=Plan.Truck+X*(1.295f+.934f*Slot);
                        Position(d,Plan.Truck);pilot.l.first=Slot==0;if(world.blackout)AutoArm();
                    }
                }else if(world.Complete){
                    pilot.l.first=false;
                    if(!success){
                        finish=wall;success=true;
                        Check(world.phase==Phase.Success&&world.trapped&&world.ice==7,"synchronized success");
                        Check(world.fired[0]>0&&world.fired[1]>0&&world.fired[2]>0,"shots attributed to all players");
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
