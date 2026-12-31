#if ACRE_QA
using System;
using System.IO;
using System.Collections;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Operation {
    bool testing;
    int checks,failed;
    const float simFrame=1f/72f;
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    partial void StartQA(){
        var args=Environment.GetCommandLineArgs();
        if(Array.IndexOf(args,"-xrproof")>=0){StartCoroutine(XRProof());return;}
        testing=true;
        AudioListener.volume=0;
        pilot.simulated=pilot.live=pilot.l.tracked=pilot.r.tracked=true;
        pilot.height=1.68f;pilot.p.height=1.68f;
        pilot.rawHead=Y*1.68f;pilot.Warp(Plan.Base);resetPose();
        if(Array.IndexOf(args,"-windrun")>=0){StartCoroutine(WindTake(Array.IndexOf(args,"-rushes")>=0));return;}
        if(Array.IndexOf(args,"-wardrun")>=0){StartCoroutine(WardTake(Array.IndexOf(args,"-rushes")>=0));return;}
        if(Array.IndexOf(args,"-fuserun")>=0){StartCoroutine(HotTake(Array.IndexOf(args,"-rushes")>=0,Array.IndexOf(args,"-wet")>=0));return;}
        if(Array.IndexOf(args,"-noteproof")>=0){StartCoroutine(NoteProof());return;}
        if(Array.IndexOf(args,"-signalproof")>=0){StartCoroutine(SignalProof());return;}
        if(Array.IndexOf(args,"-depthproof")>=0){StartCoroutine(DepthProof());return;}
        if(Array.IndexOf(args,"-paddockrun")>=0){StartCoroutine(PaddockRun(Array.IndexOf(args,"-rushes")>=0));return;}
        if(Array.IndexOf(args,"-fluidproof")>=0){StartCoroutine(FluidProof());return;}
        if(Array.IndexOf(args,"-reliefrun")>=0){StartCoroutine(ReliefRun(Array.IndexOf(args,"-rushes")>=0));return;}
        if(Array.IndexOf(args,"-spillrun")>=0){StartCoroutine(SpillwayRun(Array.IndexOf(args,"-rushes")>=0));return;}
        if(Array.IndexOf(args,"-ragproof")>=0){StartCoroutine(RagProof());return;}
        if(Array.IndexOf(args,"-crabfall")>=0){StartCoroutine(CrabFallCheck());return;}
        if(Array.IndexOf(args,"-neckstudy")>=0){StartCoroutine(HeadStudy());return;}
        if(Array.IndexOf(args,"-wetproof")>=0){StartCoroutine(WetProof());return;}
        if(Array.IndexOf(args,"-beamproof")>=0){StartCoroutine(BeamProof());return;}
        if(Array.IndexOf(args,"-exitproof")>=0){StartCoroutine(EgressProof());return;}
        if(Array.IndexOf(args,"-glassproof")>=0){StartCoroutine(GlassProof());return;}
        if(Array.IndexOf(args,"-waterreel")>=0){StartCoroutine(WaterReel(Array.IndexOf(args,"-rushes")>=0));return;}
        if(Array.IndexOf(args,"-serviceproof")>=0){StartCoroutine(ServiceProof());return;}
        if(Array.IndexOf(args,"-drainproof")>=0){StartCoroutine(LowProof());return;}
        if(Array.IndexOf(args,"-briefproof")>=0){StartCoroutine(BriefProof());return;}
        if(Array.IndexOf(args,"-paceproof")>=0){StartCoroutine(PaceProof());return;}
        if(Array.IndexOf(args,"-drill")>=0){StartCoroutine(RangeReel(Array.IndexOf(args,"-rushes")>=0));return;}
        if(Array.IndexOf(args,"-practiceproof")>=0){StartCoroutine(PracticeProof());return;}
        if(Array.IndexOf(args,"-handling")>=0){StartCoroutine(HandlingProof());return;}
        if(Array.IndexOf(args,"-horrorproof")>=0){StartCoroutine(HorrorProof());return;}
        if(Array.IndexOf(args,"-updateproof")>=0){StartCoroutine(UpdateProof());return;}
        if(Array.IndexOf(args,"-reel")>=0){StartCoroutine(Film(Array.IndexOf(args,"-rushes")>=0));return;}
        if(Array.IndexOf(args,"-multiplayer")>=0)StartMulti();
        else StartCoroutine(Tour(Array.IndexOf(args,"-menu")>=0));
    }
    System.Collections.IEnumerator BriefProof(){
        Sim(75);ui.Hide();menu.Open(Page.Hidden,world);body.root.gameObject.SetActive(false);
        weather.Clear();weather.fade=0;
        sound.Brief(.001f);var a=new Vector3(.28f,1.625f,-77.52f);
        Lens(a,new Vector3(-.101f,1.413f,-75.44f),36,0);armory.UpdateHalos(a);
        int cursor=0;
        float[] times={.02f,.725f,2.647f,5.63f,7.91f,11.27f,14.81f,17.64f,18.26f,19.26f,20.51f,23.61f,27.21f,29.24f,31.58f,34.45f,36.99f,38.81f,40.14f};
        for(int i=0;cursor<times.Length;i++){
            officer.Tick(a,simFrame,i*simFrame,true);
            if(i*simFrame>=times[cursor]){
                yield return null;Review.Shoot(eye,"gesture"+cursor,978,646);
                if(cursor==0||cursor==2||cursor==3||cursor==8||cursor==11){
                    Lens(new Vector3(-1.106f,1.325f,-77.05f),new Vector3(-.212f,1.28f,-75.64f),46,0);
                    Review.Shoot(eye,"side"+cursor,978,646);
                    Lens(a,new Vector3(-.101f,1.413f,-75.44f),36,0);
                }
                cursor++;
            }
        }
        Debug.Log("HA_BRIEF_END "+cursor);Application.Quit();
    }
    partial void StartMulti();
    void resetPose(){
        pilot.p.head=pilot.floor+Y*pilot.height;pilot.p.root=pilot.floor;pilot.p.headRot=Quaternion.identity;pilot.p.yaw=0;
        pilot.l.pose=new Pose(pilot.p.head+new Vector3(-.262f,-.503f,.298f),Quaternion.Euler(36,0,0));
        pilot.r.pose=new Pose(pilot.p.head+new Vector3(.245f,-.417f,.359f),Quaternion.Euler(23,0,0));
        pilot.r.aim=pilot.r.pose.rotation;pilot.l.aim=pilot.l.pose.rotation;
    }
    void Check(bool good,string label){
        if(good)checks++;
        else {failed++;Debug.LogError("HA_FLOW_FAIL "+label+" Phase="+world.phase+" t="+world.time+" room="+menu.page+" pos="+pilot.floor);}
    }
    void Position(Vector3 p,Vector3 look){
        pilot.floor=Flat(p);resetPose();
        var q=Quaternion.LookRotation(look-pilot.p.head);
        pilot.p.headRot=q;pilot.p.yaw=Kinetics.Angle(q,pilot.p.yaw);
        var yaw=Quaternion.Euler(0,pilot.p.yaw,0);
        pilot.l.pose=new Pose(pilot.p.head+yaw*new Vector3(-.236f,-.526f,.259f),yaw*Quaternion.Euler(42,0,0));
        pilot.r.pose=new Pose(pilot.p.head+yaw*new Vector3(.189f,-.344f,.419f),q*Quaternion.Euler(15,0,0));
        pilot.r.aim=pilot.r.pose.rotation;pilot.l.aim=pilot.l.pose.rotation;
    }
    void Sim(int n=1,float dt=simFrame){
        for(int j=0;j<n;j++){
            ref var t=ref pilot.p;
            t.left=pilot.l.pose.position;t.right=pilot.r.pose.position;t.leftRot=pilot.l.pose.rotation;t.rightRot=pilot.r.pose.rotation;
            pilot.l.Edges();pilot.r.Edges();
            eye.transform.SetPositionAndRotation(t.head,t.headRot);
            StepGame(dt);
        }
    }
    void DrawFromHip(bool left=false){
        if(!gun.atBelt)return;
        var palm=left?pilot.l:pilot.r;
        palm.squeeze=0;Sim(3);
        var saved=palm.pose;
        palm.pose.position=gun.hip;
        palm.squeeze=1;Sim(3);
        palm.pose=saved;Sim(21);
        Check(gun.inHand&&gun.leftHanded==left,"draw from hip");
    }
    void Click(string name){
        Sim(18);
        var pt=menu.PointAt(name);
        pilot.r.pose.position=pilot.p.head+new Vector3(.182f,-.235f,.26f);
        pilot.r.aim=pilot.r.pose.rotation=Quaternion.LookRotation(pt-pilot.r.pose.position);
        pilot.r.trigger=0;Sim(2);
        pilot.r.trigger=1;Sim(1);pilot.r.trigger=0;Sim(1);
        resetPose();
    }
    void Cap(string file,bool medium=false){
        Review.Shoot(eye,file,medium?1144:1496,medium?757:978);
    }
    void Sun(bool held){pilot.l.first=held;Sim();}
    IEnumerator UpdateProof(){
        eye.fieldOfView=60;Sim(65);yield return null;
        Click("info");Check(menu.page==Page.About,"updates page");Click("update");
        float start=Time.realtimeSinceStartup;
        while(release.Busy&&Time.realtimeSinceStartup-start<17){Sim();yield return null;}
        Sim(10);Cap("github-check");
        string target=Environment.GetEnvironmentVariable("ACRE_EXPECT_UPDATE");
        if(string.IsNullOrEmpty(target)){
            Check(!release.Busy&&!release.Available&&release.Status=="Up to date - v"+Application.version,"current release");
        } else {
            Check(!release.Busy&&release.Available&&release.Status=="v"+target+" ready. Press to download.","new release link");
            Click("update");Sim(6);
            Check(!release.Available&&release.Status=="Open this update on your Quest.","desktop handoff guard");
        }
        Debug.Log("HA_LIVE_UPDATE "+release.Status+" checks="+checks+" failed="+failed);Application.Quit();
    }
    IEnumerator Tour(bool menusOnly){
        eye.fieldOfView=60;
        Sim(65);
        yield return null;
        Check(menu.page==Page.Hub,"automatic entry");Cap("hub");
        Click("join");Check(menu.page==Page.Join,"join button");
        Click("!a");Click("!-");Click("!b");Click("!#");Click("!6");Click("!3");
        Check(menu.invite=="a-b"&&menu.pin=="63","keyboard input");
        yield return null;Cap("room-keyboard");
        Click("home");Click("info");yield return null;Cap("release");
        Click("back");Click("guide");yield return null;Cap("controller-guide");
        Click("instructions");Click("subtitles");Click("turning");
        Check(!pilot.tips&&!pilot.captions&&pilot.turnStyle==1,"options switched");
        Click("turning");Check(pilot.turnStyle==2,"continuous turning");
        Click("instructions");Click("subtitles");Click("turning");
        Check(pilot.tips&&pilot.captions&&pilot.turnStyle==0,"options restored");
        Click("back");Click("fit");yield return null;Cap("calibrate");Click("back");
        Click("hide");pilot.tips=false;
        Position(Plan.Base,new Vector3(0,1.496f,-76.48f));Sim(36);yield return null;
        Check(!menu.Visible&&gun.weapon==0,"explore before selection");Cap("armory-stocked");
        pilot.tips=true;pilot.l.second=true;Sim();pilot.l.second=false;Sim(8);
        Click("solo");yield return null;
        Check(menu.page==Page.Squad&&gun.weapon==2,"solo kit");Cap("deployment");
        bool hard=Array.IndexOf(Environment.GetCommandLineArgs(),"-blackout")>=0;
        Click("conditions");Check(world.blackout,"select blackout");Cap("blackout-prep");
        if(!hard){Click("conditions");Check(!world.blackout,"select standard");}
        Click("gear");yield return null;Cap("armory-panel");
        Click("pistol");Check(gun.weapon==1,"choose pistol");Click("hide");
        Position(new Vector3(1.02f,0,-77.546f),Plan.Guns[1]);Sim(34);
        pilot.r.pose.position=GunView.RestPosition(1);
        pilot.r.squeeze=1;Sim(4);
        Check(gun.weapon==2&&gun.inHand,"physical armory pickup");
        pilot.r.pose.position=gun.hip;Sim(15);pilot.r.squeeze=0;Sim(5);
        Check(gun.atBelt,"stow after pickup");
        Position(Plan.Base,new Vector3(0,1.496f,-76.48f));Sim(40);yield return null;
        Cap("armory");
        if(menusOnly){Debug.Log("HA_MENU_END passed="+checks+" failed="+failed);Application.Quit();yield break;}
        Position(new Vector3(4.053f,0,-74.81f),Plan.Exit);Sun(true);Sun(false);
        Check(menu.page==Page.Squad,"door starts prep");
        Click("deploy");Check(world.phase==Phase.Briefing,"briefing entered");
        Sim(84);yield return null;Cap("briefing-wide");
        Check(sound.command.isPlaying,"officer speaking");
        Position(Plan.Base,new Vector3(-.22f,1.612f,-75.16f));eye.fieldOfView=37;
        Sim(223);yield return null;Cap("officer");
        eye.fieldOfView=64;
        for(int k=0;k<8;k++){Sim(409);yield return null;if(world.phase==Phase.Field)break;}
        Check(world.phase==Phase.Field,"automatic deployment");Check(gun.weapon==2&&gun.spares==3,"carbine issued");
        Position(Plan.Arrival,new Vector3(0,1.995f,-2));Sim(49);yield return null;
        Check(world.blackout==hard,"condition retained");
        Cap("arrival");DrawFromHip();
        if(hard){
            pilot.r.second=true;Sim();pilot.r.second=false;Sim(17);Cap("lights-out");
            pilot.r.second=true;Sim();pilot.r.second=false;Sim(17);
        }Debug.Log("HA_TOUR deployed "+world.time);
        yield return RunField();
        Debug.Log("HA_TOUR_END passed="+checks+" failed="+failed);
        Application.Quit();
    }
    Vector3 AimAt(int target){
        var c=world.beings[target];
        var pos=world.deep?SurgeonPose.Get(c,target).center:c.pos+Y*(target==0?1.41f:.679f);
        return (pos-gun.primary.pose.position-Y*.022f).normalized;
    }
    int Aggressor(){
        int found=-1;float best=12;
        for(int j=0;j<4;j++){
            var enemy=world.beings[j];
            if(!enemy.Alive||enemy.state==BehaviourState.Stun||j==0&&world.lure!=0||world.deep&&enemy.state==BehaviourState.Lured)continue;
            float dist=GroundDistance(pilot.floor,enemy.pos);
            var centre=world.deep?SurgeonPose.Get(enemy,j).center:enemy.pos+Y*(j==0?1.483f:.694f);
            if(dist<best&&!Physics.Linecast(pilot.p.head,centre,Walls)) {found=j;best=dist;}
        }
        return found;
    }
    int reload;
    void AutoArm(){
        var l=gun.other;var r=gun.primary;
        pilot.r.first=false;r.stick=false;r.trigger=l.squeeze=0;
        if(reload==0&&gun.loaded==0&&gun.spares>0)reload=1;
        if(reload>0){
            r.aim=r.pose.rotation=Quaternion.Euler(0,pilot.p.yaw,0);
            if(reload<=4)pilot.r.first=true;
            else if(reload<15){
                int slot=gun.reserves[0]>0?0:gun.reserves[1]>0?1:2;
                l.pose.position=body.slots[slot].position;l.squeeze=1;
            }else if(reload<45){
                l.pose.rotation=gun.view.root.rotation;
                l.pose.position=gun.view.well.position+gun.view.root.rotation*gun.view.withdraw*Mathf.Lerp(.221f,.015f,Mathf.InverseLerp(15,39,reload));
                l.squeeze=1;
            }else if(reload>48)r.stick=true;
            if(++reload>55){reload=0;Check(gun.chamber,"live combat reload");}
            return;
        }
        int j=Aggressor();
        if(j<0)return;
        var target=AimAt(j);r.aim=r.pose.rotation=Quaternion.LookRotation(target);
        if(Vector3.Dot(gun.view.root.forward,target)>.991f)r.trigger=1;
    }
    IEnumerator RunField(){
        string[] shots={"pump-cryo","hatchery-cryo","barn-cryo","lure","contain","extraction"};
        Vector3[] path={new Vector3(-17.37f,0,.63f),new Vector3(17.11f,0,-4.48f),new Vector3(-1.567f,0,21.71f),new Vector3(4.254f,0,1.334f),new Vector3(4.254f,0,1.334f),new Vector3(-1.03f,0,-20.429f)};
        for(int step=0;step<path.Length;step++){
            Vector3 dest=path[step];int task=step<3?step:step==5?4:3;
            int j=0;Vector3 way=dest;bool captured=false;
            while(j<2800&&world.phase==Phase.Field){
                bool done=step<3?world.Cold(step):step==3?world.lure>0:step==4?world.trapped:world.Complete;
                if(done)break;
                Vector3 goal=Tasks.Spot(task,world,team);
                Vector3 p=pilot.floor;
                bool ready=GroundDistance(p,dest)<.151f;
                if(!ready){
                    if(j%12==0||GroundDistance(way,p)<.085f)way=grid.Next(p,dest,.276f);
                    p=Pilot.Move(p,Vector3.ClampMagnitude(way-p,4.21f/72),1.745f,out bool obstacle);
                    goal=way+Y*1.51f;
                }
                if((goal-(p+Y*1.68f)).sqrMagnitude<.0001f)goal+=Z;
                if(step==4)goal=Plan.Trap+Y*1.31f;
                Position(p,goal);
                pilot.l.first=ready;
                AutoArm();Sim();
                if(j%46==0)yield return null;
                if(ready&&!captured){
                    yield return null;
                    Cap(shots[step]);captured=true;
                    if(step==3){
                        var view=gun.view;
                        Debug.Log($"HA_LURE eye={pilot.p.head} target={gun.primary.pose.position} held={view.root.position} rot={view.root.eulerAngles} cuff={body.cuffs[1].position} gunStock={view.root.TransformPoint(0,.057f,-.269f)} tr={gun.blocked}");
                        var t=eye.transform;var was=t.position;var prev=t.rotation;
                        t.position=was+X*1.317f-Y*.072f;t.LookAt(was+Z*.19f-Y*.181f);ui.Hide();Cap("lure-external");
                        t.SetPositionAndRotation(was,prev);
                    }
                }else if(step==3&&ready&&captured&&world.gate>.91f&&world.gate<.93f){
                    yield return null;Cap("lure-settled");
                }
                j++;
            }
            pilot.l.first=false;pilot.r.trigger=0;
            Debug.Log("HA_TASK "+step+" time="+world.time.ToString("F1")+" HP="+world.health[Slot]+" rounds="+gun.loaded+" cold="+world.ice+" adult="+world.beings[0].state+" result="+world.phase+" p="+pilot.floor);
            Check(j<2800&&world.phase!=Phase.Failure,"end to end "+step);
            if(j>=2800||world.phase==Phase.Failure)break;
        }
        yield return null;Sim(24);Cap("debrief");
        Check(world.phase==Phase.Success,"mission success");
        if(world.Complete){
            Click("return");Sim(65);Check(world.phase==Phase.Station&&menu.page==Page.Squad,"replay");
        }
    }
}
}
#endif
