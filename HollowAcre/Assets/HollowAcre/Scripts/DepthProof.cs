#if ACRE_QA
using System.Collections;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Operation {
    // Focused desktop regression. Live geometry and normal command handling.
    // Only the starting states are staged. No external sessions or save writes.
    IEnumerator DepthProof(){
        Sim(63);Click("solo");Click("farm");Click("deploy");world.time=41.53f;Sim(27);
        world.protect[0]=260;world.patience=world.spawnTime=world.searchAt=999;
        float dt=1/72f;eye.fieldOfView=71;
        void Empty(Mission m){foreach(var c in m.beings)c.Enter(BehaviourState.Inactive);}
        void FreezeWorld(){Empty(world);world.spawnTime=world.searchAt=999;world.protect[0]=260;}
        void Put(PlayerPose[] r,int i,Vector3 baseAt,Vector3 aim,bool lamp=false){
            var h=baseAt+Y*1.653f;
            r[i]=new PlayerPose{head=h,root=baseAt,headRot=Quaternion.LookRotation(aim-h),height=1.653f,flags=lamp?Suit.Torch:0};
        }
        var roster=new PlayerPose[4];
        void RunStagger(bool pursue){
            var state=new Mission{present=1,run=9};state.BeginField();state.time=7;
            var adult=state.beings[0];adult.pos=Plan.Arrival+Z*6.26f;adult.yaw=180;adult.gaze=Plan.Arrival+Y*1.64f;adult.Enter(BehaviourState.Chase);
            state.searchAt=state.spawnTime=999;
            Put(roster,0,Plan.Arrival,adult.pos+Y*1.56f);
            var sim=new Simulation(farmGrid,roster,state);
            void Burst(int count){
                for(int j=0;j<count;j++){
                    var muzzle=roster[0].head+Z*.42f;
                    sim.Shoot(0,new Command{gun=2,pos=muzzle,dir=(adult.pos+Y*1.21f-muzzle).normalized});
                    for(int t=0;t<8;t++)sim.Tick(dt);
                }
            }
            Burst(7);
            Check(state.stuns==1&&adult.state==BehaviourState.Stun,"first stagger still makes reloading possible");
            Vector3 from=adult.pos;
            if(!pursue){
                for(int t=0;t<166;t++)sim.Tick(dt);
                Check(adult.state==BehaviourState.Stun&&GroundDistance(from,adult.pos)<.01f,"cease fire retains the full reload window");
                for(int t=0;t<93;t++)sim.Tick(dt);
                Check(adult.state!=BehaviourState.Stun&&adult.hp<Mission.AdultLife,"normal recovery cannot heal bullet damage");
                return;
            }
            Burst(5);float left=adult.hp;
            Check(adult.state==BehaviourState.Breakout&&GroundDistance(adult.pos,from)<.01f,"sustained fire triggers a stationary tell before movement");
            var other=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(state));
            Check(other.beings[0].state==BehaviourState.Breakout&&other.breakGoal==state.breakGoal&&other.staggerAfter==state.staggerAfter,"host migration retains the committed target");
            Burst(3);Check(adult.hp<left&&state.stuns==1,"rush is damageable without a chain stun");
            for(int t=0;t<55;t++)sim.Tick(dt);
            Debug.Log($"HA_RUSH from={from} to={adult.pos} aim={state.breakGoal} hp={adult.hp:F1}");
            Check(GroundDistance(from,adult.pos)>.93f&&state.health[0]==100,"rush crosses the firing line without free contact damage");
        }
        RunStagger(false);RunStagger(true);
        var book=new ServiceRecord();
        foreach(bool dead in new[]{false,true}){
            var state=new Mission{present=1,run=34};state.BeginField();book.Begin(state);
            state.time=dead?62:96;state.phase=Phase.Success;state.trapped=true;
            state.beings[0].Enter(dead?BehaviourState.Falling:BehaviourState.Contained);
            book.Finish(state);
            Check(book.RouteBest(state,1)==(int)state.time&&book.routeImproved,"store separate route for "+ServiceRecord.Route(state));
        }
        FreezeWorld();var egg=world.eggs[2];var switchAt=Containment.Pad(2);
        Vector3 spot=Flat(Plan.Stations[2])+X*1.097f-Z*.186f;
        egg.live=true;egg.spot=spot+Z*.657f-X*.19f;egg.left=8.92f;egg.source=2;egg.strain=1;
        Position(spot,switchAt);Sim(17);
        Check(focus==2,"looking at cryo wins over the egg near boots");
        yield return null;Cap("switch-near-egg",true);
        Position(spot,egg.spot+Y*.189f);Sim(15);Check(focus==15,"looking at the loose egg selects it");
        pilot.l.pose.position=switchAt;Sim(11);
        Check(lastTask==2&&world.chill[2]>.014f&&egg.frost==0,"physical glove wins over the viewed object");
        Position(spot,egg.spot+Y*.189f);Sim(4);
        egg.left=3.302f;Sim(8);yield return null;Cap("shell-warning",true);
        pilot.l.first=true;Sim(34);yield return null;Cap("shell-freezing",true);
        Check(egg.frost>.33f&&egg.live,"frost builds only while held");
        Position(spot,switchAt);Sim(40);float cold=world.chill[2];Sim(48);
        Check(!egg.live&&world.securedEggs==1&&world.chill[2]==cold,"held X completes the egg without rolling onto the switch");
        pilot.l.first=false;Sim(6);
        // Keep the test slate's downed operator on an aisle to the west.
        var me=Plan.Arrival+Z*3;
        Position(me,me+Z*4+Y*1.58f);
        world.present=3;world.health[1]=0;world.bleed[1]=13.5f;
        team[1].root=me-X*9+Z;team[1].head=team[1].root+Y*.698f;
        pilot.l.pose.position=pilot.p.head+At(-.089f,-.154f,.477f);Sim(22);
        world.present=3;world.health[1]=0;world.bleed[1]=13.5f;
        team[1].root=me-X*9+Z;team[1].head=team[1].root+Y*.698f;
        for(int n=0;n<12;n++)ui.Tick(dt,world,pilot,gun,team,0,-1,"",false,true,true,"Lead",false);
        bool bearing=false;
        foreach(var label in ui.wrist.GetComponentsInChildren<TextMesh>())if(label.text=="AID 02  W 9m  14s")bearing=true;
        Check(bearing,"co-op wrist cue names the partner, cardinal direction, range and time");
        yield return null;Cap("aid-bearing",true);
        Check(ui.wrist.gameObject.activeSelf,"wrist available while partner needs help");
        for(int j=0;j<2;j++){
            team[1].root=me+(X+Z)*(j==0?19.7f:.61f);team[1].head=team[1].root+Y*.693f;
            for(int n=0;n<12;n++)ui.Tick(dt,world,pilot,gun,team,0,-1,"",false,true,true,"Lead",false);
            bool fits=false;
            foreach(var label in ui.wrist.GetComponentsInChildren<TextMesh>())
                if(label.text==(j==0?"AID 02  NE 28m  14s":"AID 02  CLOSE  14s")){
                    var rend=label.GetComponent<Renderer>();
                    var span=rend.localBounds.size.x*label.transform.localScale.x;
                    Debug.Log($"HA_AID text={label.text} width={span:F5}");
                    fits=span>0&&span<.141f;
                }
            Check(fits,j==0?"wrist fits a diagonal two-digit bearing":"wrist fits a nearby casualty");
            yield return null;Cap(j==0?"aid-far":"aid-near",true);
        }
        world.present=1;world.health[1]=100;
        world.phase=Phase.Success;Sim(44);Click("return");Sim(43);
        Click("water");Click("deploy");world.time=41.52f;Sim(31);FreezeWorld();eye.fieldOfView=69;
        var pump=LowWater.Pumps[0];var place=Flat(pump)-Z*.899f;Position(place,pump);
        pilot.l.pose.position=pump-Z*.051f;
        Sim(251);Check(world.Cold(0),"physical starter brings west pump online");
        Empty(world);Sim(296);
        Check(world.vents==0&&world.CanVent(0),"resting palm never auto-vents");
        Position(place,pump);Sim(22);yield return null;Cap("ready-to-vent",true);
        pilot.l.pose.position=pump-Z*.038f;Sim(34);
        Check(world.ventHold[0]>.359f&&!world.Venting(0),"starter detent commits a distinct second hold");
        Sim(42);yield return null;Cap("bleed-stroke",true);
        Check(world.vents==1&&world.Venting(0)&&!world.CanVent(0)&&world.Cold(0),"one purge keeps the main pump online");
        Position(place,pump+At(-.491f,-.688f,-.149f));Sim(47);yield return null;Cap("pressure-drop",true);
        var packet=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(world));
        Check(packet.Venting(0)&&!packet.CanVent(0)&&packet.lineReady[0]==world.lineReady[0],"joining operator sees the active purge and refill delay");
        packet.time=packet.ventAt[0]+.677f;
        Check(LowWater.LineSag(packet,1)==0,"an idle pump has no pressure surge");
        packet.ice=3;
        Check(LowWater.LineSag(packet,1)>.98f&&LowWater.LineSag(packet,0)==0,"pressure wave reaches only the paired gauge");
        packet.time+=2;
        Check(LowWater.LineSag(packet,1)==0&&packet.CanVent(1),"paired gauge recovers and leaves its own valve available");
        world.time=world.ventAt[0]+5.914f;Sim(5);
        Check(!world.CanVent(0)&&!world.Venting(0),"cooldown outlasts lure");
        world.time=world.lineReady[0]+.134f;Sim(11);
        Check(world.CanVent(0),"the line regains pressure");
        void Senses(bool beam){
            var m=new Mission{present=1,run=51,deep=true};m.BeginField();m.time=15;m.ice=1;m.ventAt[0]=15;
            m.searchAt=999;Empty(m);
            var a=m.beings[0];a.pos=At(-14,0,-8.26f);a.yaw=180;a.gaze=At(-14,.38f,-11);a.hp=44;
            a.Enter(BehaviourState.Listen);
            Put(roster,0,At(-14,0,-13.48f),a.pos+Y*.392f,beam);
            var ai=new Simulation(waterGrid,roster,m);
            for(int t=0;t<24;t++)ai.Tick(dt);
            Debug.Log($"HA_BLEED beam={beam} state={a.state} victim={a.victim} gaze={a.gaze} source={LowWater.ReliefDrain(0)}");
            Check(beam?a.victim==0:a.victim<0&&GroundDistance(a.gaze,LowWater.ReliefDrain(0))<.28f,
                beam?"direct lamp gives away the operator despite valve noise":"valve plume diverts an uncommitted hunter");
        }
        Senses(false);Senses(true);
        // Treat Voss using one continuous hold; keep it depressed well into
        // the follow phase. A separate touch is required for a guide command.
        FreezeWorld();world.ice=3;
        var patient=world.evac[0];var beside=patient-Z*.861f;
        Position(beside,patient+Y*.874f);pilot.l.first=true;Sim(370);
        Check(world.Following(0)&&world.escort[0]==0&&!world.Waiting(0),"dressing cannot turn into a wait order");
        pilot.l.first=false;Position(beside,patient+Y*1.23f);Sim(42);
        yield return null;Cap("guide-worker",true);
        pilot.l.pose.position=shift[0].position+Y*1.266f-Z*.162f;pilot.l.squeeze=1;Sim(49);
        Check(world.Waiting(0),"grip shoulder to wait");
        Check(SurveyMeter.WarningBeat(2.3f)==0&&SurveyMeter.WarningBeat(1.5f)>.99f&&SurveyMeter.WarningBeat(1)<.01f&&
            SurveyMeter.WarningBeat(.5f)>.99f&&SurveyMeter.WarningBeat(0)==0,"two map beats only in the final two seconds");
        var stillAt=world.evac[0];
        Sim(46);
        Check(world.Waiting(0)&&shift[0].WaitPose<.094f,"acknowledgement waits until the guiding glove clears");
        pilot.l.squeeze=0;Position(beside-Z*.54f,patient+Y*1.35f);Sim(42);
        Check(shift[0].WaitPose>.96f,"visible palm acknowledgement after a wait order");
        yield return null;Cap("wait-reply",true);
        Position(beside-Z*2.82f,patient+Y*1.29f);Sim(54);
        Check(GroundDistance(stillAt,world.evac[0])<.012f&&world.Waiting(0),"worker holds position quietly");
        yield return null;Cap("waiting-worker",true);
        var backup=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(world));
        backup.present=3;
        Put(roster,0,beside-Z*3,patient+Y);Put(roster,1,beside,patient+Y);
        var second=new Simulation(waterGrid,roster,backup);
        for(int t=0;t<59;t++){second.Control(1,2);second.Tick(dt);}
        Check(backup.escort[0]==1&&!backup.Waiting(0),"second operator takes the lead using the same control");
        backup.present=1;second.Tick(dt);
        Check(backup.escort[0]==0,"worker recovers from an escort disconnect");
        world.time=world.quietUntil[0]+.09f;Sim(65);
        Check(!world.Waiting(0)&&GroundDistance(stillAt,world.evac[0])>.195f,"wait expires automatically, no stranded worker");
        // A partial held at a closed case can top off without restoring
        // health or all three chest pouches. Closing distance alone won't do.
        FreezeWorld();world.ammoWait[0]=0;world.health[0]=62;world.noiseUntil=-2;
        world.boarded=1;world.escort[0]=-1;
        var ammo=LowWater.Ammo[0];
        pilot.l.first=false;pilot.l.squeeze=0;pilot.r.squeeze=1;
        var perch=Flat(ammo)-Z*.73f;
        Position(perch,ammo);
        pilot.p.head-=Y*.319f;pilot.p.headRot=Quaternion.LookRotation(ammo-pilot.p.head);
        gun.Equip(1);gun.DrawForReel();Sim(26);
        pilot.l.squeeze=1;gun.Eject(true);gun.reserves[0]=0;
        pilot.l.pose.position=ammo+At(.04f,.181f,-.117f);Sim(24);
        Check(world.packing[0]>.19f&&world.fills[0]==0,"partial magazine starts the quiet option");
        yield return null;Cap("quiet-refill",true);
        pilot.l.pose.position=ammo-Z*.58f+Y*.239f;Sim(15);
        Check(gun.partialMag&&world.packing[0]==0&&world.fills[0]==0,"backing out costs nothing");
        pilot.l.pose.position=ammo+At(.04f,.181f,-.117f);Sim(76);
        Debug.Log($"HA_PACK held={gun.heldCount} contact={touchingHand} flags={team[0].flags} fill={world.fills[0]} health={world.health[0]} pack={world.packing[0]}");
        Check(gun.heldCount==gun.capacity&&gun.spares==2&&world.fills[0]==1&&world.singleFill[0]==1,"only the held magazine fills");
        Check(world.health[0]==62&&world.noiseUntil<world.time&&!ServiceRecord.Clean(world)&&world.ammoWait[0]>3,"quiet issue grants no aid and counts as a refill");
        var copy=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(world));
        Check(copy.singleFill[0]==1&&copy.ammoWait[0]>3,"issue receipt survives transfer");
        Sim(34);Check(world.fills[0]==1,"no repeats during cooldown");
        pilot.l.pose.position=ammo-Z*.61f+Y*.24f;pilot.l.squeeze=0;world.ammoWait[0]=0;Sim(2);
        pilot.l.first=true;Sim(13);
        Check(world.fills[0]==2&&world.singleFill[0]==1&&gun.spares==3&&world.health[0]==78&&world.noiseUntil>world.time,"full case is loud and restores health");
        ui.Hide();body.root.gameObject.SetActive(false);
        gun.Equip(0);
        var rack=Node("Witness QA",drain.root);
        Vector3 point=ammo+Y*.593f-Z*.897f;
        for(int model=0;model<2;model++){
            int id=model+1;
            var sets=model==0?new[]{1,7,15}:new[]{3,11,30};
            uint before=0;
            foreach(int n in new[]{0,1,2,3,4,5,6,7,8}){
                var count=MagazineWindow.Gauge(id,n==0?1:n==8?sets[2]:model==0?1+2*(n-1):4+n*2).GetIndexCount(0);
                Check(count>=before,"witness brass increases with contents "+model+" / "+n);
                before=count;
            }
            for(int i=0;i<3;i++){
                var mag=gun.guns[model].Spare(rack);
                mag.SetPositionAndRotation(point+X*((i-1)*.144f),Quaternion.Euler(0,90,0));
                MagazineWindow.Apply(mag,id,sets[i]);
            }
            yield return null;
            Lens(point-Z*.483f+X*.039f+Y*.019f,point,model==0?32:36,1);
            Cap("mag-window-"+id);
            for(int j=0;j<rack.childCount;j++)rack.GetChild(j).gameObject.SetActive(false);
        }
        Debug.Log($"HA_DEPTH_END checks={checks} failed={failed}");Application.Quit();
    }
}
}
#endif
