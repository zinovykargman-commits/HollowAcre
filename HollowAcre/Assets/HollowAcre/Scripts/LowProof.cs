#if ACRE_QA
using System;
using System.Collections;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Operation {
    IEnumerator CastCheck(){
        Sim(65);Click("solo");Click("water");Click("deploy");
        world.time=41.437f;Sim(9);
        world.protect[Slot]=260;world.ice=3;
        foreach(int j in new int[]{0,1}){
            var centre=LowWater.Workers[j];var look=centre+Y*.75f;
            Position(centre-Z*2.38f,look);
            pilot.l.first=pilot.r.first=false;Sim(125);ui.Hide();
            body.root.gameObject.SetActive(false);gun.view.root.gameObject.SetActive(false);
            Lens(centre-Z*1.997f+Y*1.12f,look,37,1);yield return null;Cap("rest"+j);
            Lens(centre-X*1.827f+Y*.816f-Z*.59f,look,39,1);Cap("left"+j);
            Lens(centre+X*1.852f+Y*.816f-Z*.59f,look,39,1);Cap("right"+j);
            var man=shift[j];
            var caller=centre-Z*4.36f+Y*1.49f;
            man.talking=true;
            for(int i=0;i<86;i++)man.Tick(world,simFrame,pilot.p.head,caller);
            Check(man.Greeting>.88f,"audible call has gesture");
            Lens(centre-Z*2.53f+Y*1.01f,centre+Y*.842f,35,1);yield return null;Cap("hail"+j);
            man.talking=false;
            var initial=world.beings;
            world.beings=new Creature[]{new Creature{state=BehaviourState.Windup,pos=centre+X*.772f-Z*1.58f}};
            for(int i=0;i<62;i++)man.Tick(world,simFrame,pilot.p.head,caller);
            Check(man.Recoil>.93f,"near visible threat response");
            Lens(centre-Z*2.53f+Y*1.01f,centre+Y*.842f,35,1);yield return null;Cap("flinch"+j);
            world.beings=initial;
            Position(centre-Z*.834f,centre+Y*.697f);
            pilot.p.head=pilot.floor+Y*1.111f;
            pilot.p.headRot=Quaternion.LookRotation(look-pilot.p.head);
            Sim(115);
            Check(!man.Buckled&&man.DisplayedDressing==0,"wound initially untreated");
            var palm=pilot.l;
            var middle=man.Wound;
            Lens(middle-Z*.722f+Y*.29f,middle,37,1);Cap("injury"+j);
            Check(WaterPad(j+2,0,middle,false,true)==0&&WaterPad(j+2,0,middle+Z*1.51f,false,true)<0&&
                  WaterPad(j+2,0,middle,false,false)<0,"dressing grip and distance");
            float maxReach=0;
            int touched=0,clips=0;
            for(int i=0;i<218;i++){
                var source=man.Wound;
                var normal=(pilot.p.head-source).normalized;
                palm.pose.position=source+normal*.132f;
                maxReach=Mathf.Max(maxReach,Vector3.Distance(palm.pose.position,pilot.p.head));
                palm.aim=palm.pose.rotation=Quaternion.LookRotation(-normal);
                palm.squeeze=i<205?1:0;
                Sim();
                if(touchingHand==0)touched++;
                if(man.fastening!=null)clips++;
                if(i==130){
                    ui.Hide();body.root.gameObject.SetActive(true);
                    Lens(pilot.p.head,source,73,1);yield return null;Cap("grip"+j);
                    var hand=body.hands[0];
                    Check(Vector3.Distance(hand.position,source)<.254f,"glove on worker");
                    body.root.gameObject.SetActive(false);
                }
                if(i==83||i==178){
                    ui.Hide();body.root.gameObject.SetActive(false);
                    Lens(source-Z*.781f+Y*.364f,source,38,1);yield return null;Cap("cover"+j+"-"+i);
                    if(i==83)Check(man.DisplayedDressing>.28f&&man.DisplayedDressing<.85f&&!man.Buckled,"wrap in progress");
                    else Check(man.DisplayedDressing>.99f&&man.Buckled,"webbing closure");
                }
            }
            palm.squeeze=0;
            Debug.Log($"HA_DRESSING {j} maxReach={maxReach:F3} touched={touched} audio={clips} progress={world.firstAid[j]}");
            Check(touched>=185&&clips==3&&world.firstAid[j]>.99f&&world.escort[j]==Slot,"tracked grip treated worker");
            for(int frame=0;frame<=130;frame++){
                man.Tick(world,simFrame,pilot.p.head,pilot.p.head);
                if(frame==42||frame==124){
                    Lens(centre-Z*2.665f+Y*1.07f,centre+Y*.944f,44,1);
                    yield return null;Cap("up"+j+"-"+frame);
                    Lens(centre-X*2.45f+Y*1.116f+Z*.28f,centre+Y*.928f,46,1);Cap("profile"+j+"-"+frame);
                }
            }
            Lens(centre-Z*1.339f+Y*1.575f,centre+Y*1.488f,34,1);Cap("face"+j);
            body.root.gameObject.SetActive(true);gun.view.root.gameObject.SetActive(true);
        }
        Debug.Log($"HA_CAST_END checks={checks} failed={failed}");Application.Quit();
    }
    IEnumerator WaterDeathProof(){
        eye.fieldOfView=73;Sim(69);Click("solo");Click("water");Click("deploy");
        world.time=41.441f;Sim(42);
        var p=new Vector3(0,0,-5.3f);
        Position(p,new Vector3(0,.77f,7));
        int frames=0;
        while(frames<72*86&&world.phase==Phase.Field){
            if(frames%72==0)yield return null;
            if(frames==281)Cap("pack-entry");
            Sim();frames++;
        }
        var initial=eye.transform.position;var angle=eye.transform.rotation;
        Check(world.phase==Phase.Failure&&world.health[0]<=0,"unarmed player genuinely injured by crabs");
        Check(breach.Playing&&!encounter.Playing&&DeathPending&&!menu.Visible,"crab scare defers debrief");
        bool stable=true;
        for(int i=0;i<172;i++){
            Sim();
            stable&=Vector3.Distance(eye.transform.position,initial)<.0001f&&Quaternion.Angle(eye.transform.rotation,angle)<.056f;
            if(i==16||i==39||i==62||i==77||i==86||i==108||i==170){yield return null;Cap("visor"+i);}
        }
        Check(stable,"free head maintained through fatal encounter");
        Check(!breach.Playing&&!sound.LastSight&&menu.page==Page.End&&!DeathPending,"crab scare restores player");
        Click("return");Sim(63);
        Check(menu.page==Page.Squad&&world.deep&&world.phase==Phase.Station&&!Yard.Underground,"back to base after failure");
        Debug.Log($"HA_DEEP_DEATH_END checks={checks} failed={failed} live={frames/72f:F2}");Application.Quit();
    }
    IEnumerator LowProof(){
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-fatal")>=0){yield return WaterDeathProof();yield break;}
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-figures")>=0){yield return CastCheck();yield break;}
        bool combat=Array.IndexOf(Environment.GetCommandLineArgs(),"-survival")>=0;
        bool hard=Array.IndexOf(Environment.GetCommandLineArgs(),"-blackout")>=0;
        eye.fieldOfView=60;Sim(65);Click("solo");Click("water");if(hard)Click("conditions");
        yield return null;Cap("low-prep");
        Check(world.deep&&world.blackout==hard&&menu.page==Page.Squad,"select low water");
        Click("deploy");Sim(40);yield return null;
        Check(world.deep&&world.phase==Phase.Briefing&&sound.command.isPlaying&&sound.command.clip.name=="briefDeep","officer recording");
        Position(Plan.Base,new Vector3(-.03f,1.635f,-75.2f));eye.fieldOfView=42;
        Sim(319);yield return null;Cap("low-brief");
        world.time=21.42f;Sim(66);yield return null;Cap("low-map");
        world.time=41.38f;Sim(16);eye.fieldOfView=68;
        Check(world.phase==Phase.Field&&Yard.Underground&&drain.root.gameObject.activeInHierarchy&&
            !farm.root.gameObject.activeInHierarchy&&!armory.root.gameObject.activeInHierarchy&&grid==waterGrid,"one active field");
        Check(!Tasks.Available(2,world,Slot)&&!Tasks.Available(4,world,Slot),"rescue gates");
        Position(Plan.Arrival,new Vector3(0,1.74f,0));Sim(55);yield return null;Cap("low-arrival");DrawFromHip();
        pilot.l.pose.position=pilot.p.head+new Vector3(-.118f,-.104f,.447f);
        Sim(21);Check(ui.wrist.gameObject.activeSelf,"survey appears when inspecting wrist");Cap("water-survey");
        Position(Plan.Arrival,Z);Sim(5);Check(!ui.wrist.gameObject.activeSelf,"wrist closes");
        if(!combat)world.protect[Slot]=420;
        var points=new[]{LowWater.Pumps[0]-Z*.85f,LowWater.Pumps[1]-Z*.85f,LowWater.Workers[1]-Z*1.1f,LowWater.Workers[0]-Z*1.1f,LowWater.Exit+X*1.27f};
        int[] tasks={0,1,3,2,4};
        for(int section=0;section<points.Length;section++){
            int target=tasks[section];var goal=Flat(points[section]);
            Vector3 way=pilot.floor;int j=0;bool saved=false;
            for(;j<3200&&world.phase==Phase.Field;j++){
                if(target<2?world.Cold(target):target<4?(world.aided&(1<<(target-2)))!=0:world.Complete)break;
                Vector3 p=pilot.floor;
                bool near=GroundDistance(p,goal)<.125f;
                Vector3 face=Tasks.Spot(target,world,team);
                if(!near){
                    if(j%12==0||GroundDistance(way,p)<.08f)way=grid.Next(p,goal,.279f);
                    p=Pilot.Move(p,Vector3.ClampMagnitude(way-p,3.48f/72),1.756f,out _);
                    face=way+Y*1.5f;
                }
                if(section==4&&j>=172&&j<=258&&!near){
                    // Rotate the tracked pose, flashlight and body together.
                    // A camera-only spin would point through our own rucksack.
                    float turn=Mathf.SmoothStep(0,1,Mathf.InverseLerp(172,211,j));
                    var look=world.evac[0]+Y*1.291f;
                    var at=p+Y*pilot.height;
                    face=at+Vector3.Slerp((face-at).normalized,(look-at).normalized,turn);
                }
                Position(p,face);
                pilot.l.first=near;
                if(combat)AutoArm();
                else if(near&&target==0){
                    pilot.l.first=false;pilot.l.pose.position=LowWater.Pumps[0]-Z*.033f;
                }
                Sim();
                if(j%62==0)yield return null;
                if(!saved&&near&&Tasks.Fraction(target,world)>.25f){saved=true;yield return null;Cap("low-use"+target);}
                if(section==4&&j==230){
                    ui.Hide();yield return null;Cap("low-escort");
                }
            }
            pilot.l.first=false;pilot.r.trigger=0;
            Debug.Log($"HA_LOW_STEP {section} pos={pilot.floor} k={focus} pumps={world.pumps} aided={world.aided} safe={world.boarded} workers={world.evac[0]},{world.evac[1]} hp={world.health[Slot]} fired={world.fired[Slot]} kills={world.kills[Slot]} crabs={world.beings[0].state},{world.beings[1].state},{world.beings[2].state},{world.beings[3].state} t={world.time:F2} fail={failed} steps={j}");
            Check(j<3200&&world.phase!=Phase.Failure,"Low Water "+section);
            if(j>=3200||world.phase==Phase.Failure)break;
        }
        yield return null;Sim(28);Cap("low-end");
        Check(world.phase==Phase.Success&&world.boarded==3&&world.aided==3&&world.pumps==3,"both workers safe");
        Debug.Log("HA_SHIFT_CALLS "+shiftRadio.total);
        Check(shiftRadio.total>=3,"workers call during approach and escort");
        if(combat)Check(world.fired[Slot]>=4&&world.kills[Slot]>0,"live crab contact");
        if(world.phase==Phase.Success){
            Click("return");Sim(65);
            Check(world.phase==Phase.Station&&world.deep&&!Yard.Underground&&!drain.root.gameObject.activeSelf,"armory remembers Low Water");
            Click("farm");Click("deploy");world.time=41.41f;Sim(8);
            Check(!world.deep&&world.phase==Phase.Field&&farm.root.gameObject.activeSelf&&!drain.root.gameObject.activeSelf&&grid==farmGrid,"back to 3199");
            yield return null;Sim(52);Cap("return-farm");
            pilot.l.pose.position=pilot.p.head+new Vector3(-.04f,-.168f,.463f);
            Sim(25);Cap("acre-survey");
            Check((pilot.p.left-pilot.p.head).magnitude<1.25f&&(pilot.p.right-pilot.p.head).magnitude<1.25f,"hand origins rebound");
        }
        Debug.Log($"HA_LOW_END combat={combat} hard={hard} checks={checks} failed={failed}");Application.Quit();
    }
}
}
#endif
