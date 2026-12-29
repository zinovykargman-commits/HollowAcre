#if ACRE_QA
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;

namespace HollowAcre {
public partial class Operation {
    // Resolve sensors and attacks against the actual farm collision world.
    // Each test owns its simulation and its poses. The running squad is untouched.
    void HuntProof(){
        PlayerPose[] roster=null;
        Mission w=null;
        Creature a=null;
        Simulation sim=null;
        void Operator(int i,Vector3 foot,float y=1.68f,float pitch=0,float yaw=0,bool beam=false){
            roster[i]=new PlayerPose{
                root=foot,head=foot+Y*y,height=1.68f,headRot=Quaternion.Euler(pitch,yaw,0),
                flags=beam?Suit.Torch:0
            };
        }
        void Start(float gap,int mask=1){
            w=new Mission{present=mask,run=6};w.BeginField();w.time=7;
            w.patience=w.searchAt=w.spawnTime=999;
            a=w.beings[0];a.pos=Plan.Arrival+Z*gap;a.yaw=180;a.age=1.451f;
            roster=new PlayerPose[4];Operator(0,Plan.Arrival);
            sim=new Simulation(grid,roster,w);
        }
        // Use the normal command, wall and hit-volume path, including after
        // the adult staggers. Counts are a contract shared with the field guide.
        for(int kind=0;kind<2;kind++)for(int weapon=1;weapon<=2;weapon++)for(int vital=0;vital<=1;vital++){
            Start(5.9f);
            var target=w.beings[kind];
            if(kind!=0){
                target.pos=a.pos;target.yaw=180;target.Enter(BehaviourState.Chase);
                target.hp=Mission.BroodLife;a.pos+=X*9;
            }
            float size=kind==0?1:.429f+.019f*kind;
            int expected=kind==0?(vital==1?(weapon==1?10:13):(weapon==1?23:30)):
                (vital==1?4:(weapon==1?8:10));
            int hits=0;bool correct=true;
            int Round(){
                var skull=Specimen.EstimateHitPose(target,kind,Quaternion.Euler(0,180,0),size).skull;
                var aim=vital==1?skull:target.pos+Y*(1.22f*size);
                var muzzle=roster[0].head+Z*.42f-Y*.143f;
                w.time+=.187f;
                return sim.Shoot(0,new Command{gun=weapon,pos=muzzle,dir=(aim-muzzle).normalized});
            }
            while(target.Alive&&hits<45){
                if(Round()!=kind){correct=false;break;}
                correct&=(target.hitHeight==2.6f)==(vital==1);hits++;
            }
            int extra=Round();
            Debug.Log($"HA_DAMAGE type={kind} gun={weapon} vital={vital} hits={hits} expected={expected} last={extra} count={w.kills[0]} life={target.hp}");
            Check(correct&&hits==expected&&target.state==BehaviourState.Falling&&w.kills[0]==1&&extra<0&&target.hp==0,
                $"hit count and single kill, type {kind}, weapon {weapon}, critical {vital}");
            if(kind!=0||vital!=0)continue;
            Check(!Tasks.Available(3,w,0)&&!w.trapped,"killing the adult cannot skip the nest objectives");
            // Move into reach of each actual switch and hold the shared action.
            void Hold(int k,int frames){
                for(int n=0;n<frames;n++){sim.Control(0,k);sim.Tick(simFrame);}
                sim.Control(0,-1);
            }
            for(int k=0;k<3;k++){
                Operator(0,Flat(Plan.Stations[k])+Z*.65f);Hold(k,440);
            }
            Check(w.ice==7&&w.AdultDown&&!w.trapped,"all three nests can be frozen after lethal fire");
            Operator(0,a.pos-Z*.96f);
            Check(Tasks.Choose(w,0,roster)==3&&Tasks.Prompt(3,w,1).Contains("REMAINS"),"tagging replaces the lure at the remains");
            Hold(3,135);
            var netCopy=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(w));
            Check(w.trapped&&w.AdultDown&&netCopy.AdultDown&&netCopy.trapped&&w.lure==0,
                "tagged body survives the co-op snapshot");
            Operator(0,Flat(Plan.Truck)+Z*.91f);Hold(4,184);
            Check(w.phase==Phase.Success,"truck extraction accepts tagged remains");
        }
        Start(6.12f);w.ice=7;w.lure=1;w.gate=.54f;a.Enter(BehaviourState.Lured);a.hp=7;
        var lastMuzzle=roster[0].head+Z*.436f;
        sim.Shoot(0,new Command{gun=1,pos=lastMuzzle,dir=(a.pos+Y*1.28f-lastMuzzle).normalized});
        Check(w.AdultDown&&w.gate==0&&w.lure==0&&!w.trapped,"death during the call cancels the live gate without granting a free extraction");
        bool Noticed(float gap,float y,float pitch,float yaw=0,bool beam=false){
            Start(gap);Operator(0,Plan.Arrival,y,pitch,yaw,beam);
            sim.Tick(simFrame);
            return a.state==BehaviourState.Chase;
        }
        Check(!Noticed(16.47f,1.68f,0)&&!Noticed(16.47f,1.68f,0,90,true)&&
            Noticed(16.47f,1.68f,0,0,true),"only a directed beam gives away the distant operator");
        Check(Noticed(9.44f,1.68f,0)&&Noticed(9.44f,1.52f,65)&&!Noticed(9.44f,1.19f,0),
            "lowering the body hides it at distance, looking down alone does not");

        bool Heard(int interval,float speed,float gap){
            Start(gap);a.yaw=0;a.age=.519f;
            for(int j=0;j<51;j++){
                if(j%interval==0)Operator(0,Plan.Arrival+X*(j*simFrame*speed));
                sim.Tick(simFrame);
                if(a.Hostile)return true;
            }
            return false;
        }
        Check(!Heard(1,0,5.42f)&&Heard(1,1.91f,5.42f)&&Heard(4,1.91f,5.42f),
            "a step behind the adult is audible at local and held pose cadences");
        Check(!Heard(4,1.91f,8.87f)&&Heard(4,4.1f,8.87f),
            "a held walking pose does not turn into a distant sprint");

        Start(13.54f,3);Operator(0,a.pos-Z*7.76f,1.12f);Operator(1,a.pos-Z*10.85f+X*.44f);
        sim.Tick(simFrame);
        Check(a.victim==1&&a.Hostile,"a noticed operator outranks a closer hidden one");
        Operator(1,a.pos-Z*1.33f+X*1.12f);Operator(0,a.pos-Z*.37f-X*.43f);
        a.Enter(BehaviourState.Windup);
        for(int i=0;i<20;i++)sim.Tick(simFrame);
        Vector3 at=Quaternion.Euler(0,a.yaw,0)*Z;
        Check(a.victim==1&&Vector3.Dot(at,(roster[1].root-a.pos).normalized)>.954f,
            "attack keeps its original aim as another operator crosses");

        Start(1.68f);
        for(int k=0;k<2;k++){
            a.Enter(BehaviourState.Strike);w.protect[0]=0;
            for(int j=0;j<21;j++)sim.Tick(simFrame);
        }
        Check(w.health[0]==28&&GroundDistance(a.pos,roster[0].root)>1.18f,
            "repeated strikes reach the player without stepping into the headset");
        Start(1.68f);
        a.Enter(BehaviourState.Strike);Operator(0,Plan.Arrival+X*2.42f);
        for(int j=0;j<22;j++)sim.Tick(simFrame);
        Check(w.health[0]==100,"a sidestep after commitment avoids the claws");
        Start(0);
        a.pos=new Vector3(7.49f,0,19.66f);a.yaw=90;Operator(0,a.pos+X*1.78f);
        bool blocked=Physics.Linecast(a.pos+Y*1.53f,roster[0].head,Walls,QueryTriggerInteraction.Ignore);
        a.Enter(BehaviourState.Strike);a.age=.131f;sim.Tick(simFrame);
        Check(blocked&&w.health[0]==100,"a strike cannot pass through the barn sidewall");

        Start(0);
        a.pos=new Vector3(9.37f,0,19.51f);
        var trail=a.pos-Z*5.35f;
        Operator(0,trail);
        sim.Tick(simFrame);
        var hidden=new Vector3(7.46f,0,18.27f);
        Operator(0,hidden);
        blocked=Physics.Linecast(a.pos+Y*1.882f,roster[0].head,Walls,QueryTriggerInteraction.Ignore);
        for(int j=0;j<11;j++)sim.Tick(simFrame);
        Check(blocked&&a.state==BehaviourState.Chase&&GroundDistance(a.gaze,trail)<.01f,
            "losing sight leaves a fixed trail rather than a live target through the wall");
        w.noise=hidden;w.noiseUntil=w.time+2;
        sim.Tick(simFrame);
        Check(GroundDistance(a.gaze,hidden)<.01f,"a new sound can redirect the trail through cover");

        Start(19.4f);
        var young=w.beings[1];
        young.pos=new Vector3(9.37f,0,19.51f);
        young.yaw=180;young.hp=53;young.Enter(BehaviourState.Chase);
        Operator(0,trail);
        sim.Tick(simFrame);Operator(0,hidden);
        blocked=Physics.Linecast(young.pos+Y*.899f,roster[0].head,Walls,QueryTriggerInteraction.Ignore);
        for(int j=0;j<13;j++)sim.Tick(simFrame);
        Check(blocked&&GroundDistance(young.gaze,trail)<.01f,
            "a hatchling also loses the operator behind a closed wall");
        young.Enter(BehaviourState.Watch);
        var remoteChild=w.beings[2];remoteChild.pos=Plan.Arrival+Z*3;
        remoteChild.hp=55;remoteChild.Enter(BehaviourState.Watch);
        sim.Noise(0,hidden+Z*.34f,10);
        sim.Tick(simFrame);
        Check(young.state==BehaviourState.Chase&&GroundDistance(young.gaze,hidden+Z*.34f)<.01f&&
            remoteChild.state==BehaviourState.Watch&&w.noiseUntil==0,
            "only a nearby hatchling hears the gear impact through the partition");

        // No sound or animation is required for a sight-line check. Force
        // just the wash shutter to its two stops, then restore the live farm.
        bool Locker(bool open){
            Start(0);
            a.pos=new Vector3(16.65f,0,9.29f);a.yaw=180;
            Operator(0,new Vector3(16.65f,0,6.027f));
            farm.StepFixtures(roster[0].head,open?1<<9:0,0,open?-12:-11,0);
            Physics.SyncTransforms();
            sim.Tick(simFrame);
            return a.Hostile;
        }
        bool unseen=!Locker(false),exposed=Locker(true);
        farm.StepFixtures(eye.transform.position,world.fixtures,0,world.run,world.time);
        Physics.SyncTransforms();
        Check(unseen&&exposed,"shutting the wash locker breaks sight until its shutter rolls back");
        Start(0);
        a.pos=new Vector3(-19.58f,0,-17.33f);a.yaw=0;
        Operator(0,new Vector3(-19.58f,0,-14.55f),.867f);
        sim.Tick(simFrame);bool quiet=!a.Hostile;
        sim.Noise(0,roster[0].root+Z*.061f-X*.12f,9);
        sim.Tick(simFrame);
        Check(quiet&&a.Hostile,"a dark crouch under the bench conceals the operator until gear clatters");

        Start(5.31f);
        int Fire(float side,float y){
            Vector3 pos=roster[0].head+Z*.4f-Y*.159f;
            Vector3 target=a.pos+X*side+Y*y-Z*(y>2?.425f:.143f);
            w.time+=.164f;
            return sim.Shoot(0,new Command{gun=2,pos=pos,dir=(target-pos).normalized});
        }
        int left=Fire(-.416f,1.39f);float l=a.hitSide,low=a.hitHeight;
        int right=Fire(.416f,1.39f);float r=a.hitSide;
        int head=Fire(.117f,2.52f);
        Check(left==0&&right==0&&head==0&&l>.28f&&r<-.28f&&low<1.67f&&a.hitHeight==2.6f,
            "flank and skull hits carry different reactions");
        var json=JsonUtility.ToJson(w);
        var copy=JsonUtility.FromJson<Mission>(json);
        int bytes=Wire.Utf8.GetByteCount(json);
        Check(bytes<Wire.MaxWorld&&copy.beings[0].hitSide==a.hitSide&&copy.beings[0].hitHeight==a.hitHeight,
            "compact hit reaction survives a host snapshot");
        Debug.Log("HA_HUNT_SNAPSHOT bytes="+bytes+" limit="+Wire.MaxWorld);
        var rig=new Specimen(transform,0);
        void Pose(BehaviourState state,float age){
            rig.Hide();a.Enter(state);a.gaze=roster[0].head;
            a.age=age;rig.Tick(a,simFrame,w.time);a.SampleHitPose(rig);
        }
        int ShootAt(Vector3 target,int weapon,Vector3 muzzle){
            w.time+=.17f;
            return sim.Shoot(0,new Command{gun=weapon,pos=muzzle,dir=(target-muzzle).normalized});
        }
        Start(5.31f);Pose(BehaviourState.Retch,1.391f);
        string wire=JsonUtility.ToJson(w);
        Mission Snapshot()=>JsonUtility.FromJson<Mission>(wire);
        var follower=Snapshot();var remote=follower.beings[0];
        Check(!remote.sample.Fresh(remote)&&!wire.Contains("skull")&&!wire.Contains("shoulder"),
            "the network never accepts a client pose as a hit volume");
        follower.time+=.066f;remote.age+=.066f;CarryCreaturePoses(w,follower);
        Check(remote.sample.Fresh(remote)&&remote.sample.skull==a.sample.skull,
            "new packet before a shot keeps the currently displayed head");
        bool Stale(Mission next){
            CarryCreaturePoses(w,next);
            return next.beings[0].sample.state==BehaviourState.Inactive;
        }
        var run=Snapshot();run.run++;
        var station=Snapshot();station.phase=Phase.Station;
        var distant=Snapshot();distant.beings[0].pos+=X*2;
        var gone=Snapshot();gone.beings[0].Enter(BehaviourState.Inactive);
        var late=Snapshot();late.time+=.62f;
        Check(Stale(run)&&Stale(station)&&Stale(distant)&&Stale(gone)&&Stale(late),
            "new run, scene change, warp, despawn and stale packet drop the previous target pose");
        float health=a.hp;var gunPoint=roster[0].head+Z*.35f-Y*.16f;
        int skull=ShootAt(a.sample.skull,1,gunPoint);
        float loss=health-a.hp;
        Check(skull==0&&Mathf.Abs(loss-21.5f*2.39f)<.01f&&a.hitHeight==2.6f,
            "aiming at the folded head during egg laying awards the pistol critical");
        health=a.hp;
        int body=ShootAt(a.pos+Y*1.17f,2,gunPoint);
        Check(body==0&&Mathf.Abs(health-a.hp-16.55f)<.01f&&a.hitHeight<2.2f,
            "ordinary carbine shot still deals body damage after a head hit");
        Start(0);a.pos=new Vector3(7.49f,0,19.66f);a.yaw=90;
        Operator(0,a.pos+X*2.76f);
        var muzzle=roster[0].head-X*.23f;
        bool sealedWall=true;
        foreach(var posture in new[]{BehaviourState.Listen,BehaviourState.Strike,BehaviourState.Retch}){
            Pose(posture,posture==BehaviourState.Strike?.202f:1.391f);
            Vector3 point=a.sample.skull;
            bool occluded=Physics.Linecast(muzzle,a.pos+Y*1.52f,Walls,QueryTriggerInteraction.Ignore);
            int result=ShootAt(point,2,muzzle);
            Debug.Log($"HA_HUNT_WALL {posture} root={a.pos} aim={point} blocked={occluded} hit={result}");
            sealedWall&=occluded&&result<0;
        }
        Check(sealedWall&&a.hp==Mission.AdultLife,"a solid barn wall shields the animal even during a forward lunge");
        Operator(0,a.pos+X*1.71f);
        int fired=w.fired[0];
        Check(ShootAt(a.pos+Y*1.17f,1,a.pos+X*.49f+Y*1.52f)<0&&w.fired[0]==fired,
            "a muzzle pushed through the barn wall cannot shoot from the far side");

        Start(7.61f);rig.Hide();a.Enter(BehaviourState.Chase);
        float from=GroundDistance(a.pos,roster[0].root);
        for(int i=0;i<64;i++){
            sim.Tick(simFrame);rig.Tick(a,simFrame,w.time);a.SampleHitPose(rig);
            if(i==21||i==38||i==55){
                Vector3 side=X*(i==21?-.131f:i==38?.131f:0);
                int contact=ShootAt(a.sample.skull+side,2,roster[0].head+Z*.406f-Y*.12f);
                Check(contact==0&&a.hitHeight==2.6f&&(i==21?a.hitSide>.18f:i==38?a.hitSide<-.18f:true),
                    "moving head crosses the carbine sight, shot frame "+i);
            }
        }
        Check(GroundDistance(a.pos,roster[0].root)<from-.55f&&w.stuns==1&&a.state==BehaviourState.Stun,
            "three tracked carbine head hits stop a live pursuit");
        Start(5.31f);Pose(BehaviourState.Listen,.567f);
        bool wrists=true;
        foreach(var segment in a.sample.limbs){
            var aim=(segment.wrist-roster[0].head).normalized;
            int target=Simulation.Trace(w,roster[0].head,aim,24,out bool critical,out float impact);
            wrists&=target==0&&!critical&&impact<=Vector3.Distance(roster[0].head,segment.wrist);
        }
        Check(wrists,"both outstretched wrists register beneath the shoulder line");
        var gapStart=a.pos-Z*2+Y*.266f;
        Check(Simulation.Trace(w,gapStart,Z,4,out _,out _)<0,
            "open gap between the two planted shins stays clear");
        Start(6.74f);a.Enter(BehaviourState.Stalk);a.age=.781f;
        sim.Tick(simFrame);
        Check(a.state==BehaviourState.Watch,"a stalking adult stops if an operator meets its gaze");
        rig.Hide();
        for(int j=0;j<60;j++){sim.Tick(simFrame);rig.Tick(a,simFrame,w.time);}
        var meshes=rig.root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var joints=meshes[0].bones;
        var held=new Matrix4x4[joints.Length];
        for(int j=0;j<joints.Length;j++)held[j]=joints[j].localToWorldMatrix;
        Operator(0,Plan.Arrival+X*1.118f,1.33f);
        bool steady=true;
        int eyes=0;
        for(int k=0;k<29;k++){
            sim.Tick(simFrame);rig.Tick(a,simFrame,w.time);
            rig.Voice(.731f);
            for(int j=0;j<joints.Length;j++){
                bool moved=!held[j].Equals(joints[j].localToWorldMatrix);
                if(joints[j].name.StartsWith("Eye.")){if(k==28&&moved)eyes++;}
                else if(moved)steady=false;
            }
        }
        Check(steady&&eyes==2&&!rig.step&&a.state==BehaviourState.Watch,
            "silent confrontation locks the whole skeleton except both tracking eyes");
        Vector3 clank=roster[0].root+X*.417f+Z*.373f;
        sim.Noise(-1,clank,18);sim.Noise(3,clank,18);
        sim.Noise(0,clank,2);sim.Noise(0,clank+X*10.37f,23);
        sim.Noise(0,clank,float.NaN);sim.Noise(0,clank,90);
        sim.Tick(simFrame);
        Check(a.state==BehaviourState.Watch&&w.noiseUntil==0,
            "invalid, inaudible or distant reports cannot wake a watcher");
        sim.Noise(0,clank,11);sim.Noise(0,clank-X*2,11);sim.Tick(simFrame);
        Check(a.state==BehaviourState.Chase&&w.noiseUntil>w.time&&GroundDistance(w.noise,clank)<.001f,
            "a dropped magazine breaks the stare and duplicate events do not move the impact");

        // No forced placement of the hunter. Let an actual patrol walk in,
        // wait behind the bars and round the stall when the magazine falls.
        Start(0);w.run=37;w.BeginField();rig.Hide();
        for(int i=0;i<803&&a.state!=BehaviourState.Watch;i++)sim.Tick(simFrame);
        var stall=new Vector3(5.87f,0,19.31f);
        bool settled=a.state==BehaviourState.Watch&&GroundDistance(a.pos,stall)<.38f;
        // At a normal walking pace the first sight line opens around 17 s.
        for(int i=0;i<592;i++)sim.Tick(simFrame);
        Operator(0,new Vector3(3.39f,0,16.26f),1.68f,0,35,true);
        for(int j=0;j<44;j++){sim.Tick(simFrame);rig.Tick(a,simFrame,w.time);}
        Check(settled&&a.state==BehaviourState.Watch,"opening patrol settles inside the first barn partition");
        sim.Noise(0,new Vector3(3.78f,.07f,16.65f),8.6f);
        bool clears=true;
        for(int i=0;i<198;i++){
            sim.Tick(simFrame);rig.Tick(a,simFrame,w.time);a.SampleHitPose(rig);
            foreach(var arm in rig.limbs){
                if(Physics.CheckCapsule(arm.shoulder,arm.elbow,.076f,Walls,QueryTriggerInteraction.Ignore)||
                    Physics.CheckCapsule(arm.elbow,arm.wrist,.069f,Walls,QueryTriggerInteraction.Ignore))clears=false;
            }
        }
        Check(clears&&w.health[0]==64,"the adult folds its arms past the corner before striking");

        Start(0);
        a.pos=new Vector3(5.52f,0,18.69f);a.yaw=180;
        var behindRail=a.pos;
        Operator(0,new Vector3(5.52f,0,17.17f));
        a.Enter(BehaviourState.Chase);rig.Hide();
        bool through=false;
        for(int j=0;j<133;j++){
            sim.Tick(simFrame);rig.Tick(a,simFrame,w.time);a.SampleHitPose(rig);
            if(a.state==BehaviourState.Strike)through=true;
        }
        Check(!through&&w.health[0]==100&&GroundDistance(a.pos,behindRail)>1.18f,
            "a head visible over low boards sends the hunter around the rail instead of through it");

        // Stealth is a trade. Lowering the head and extinguishing the torch
        // can break visual contact. Looking down with the same height cannot.
        Check(!Noticed(5.87f,1.021f,0)&&Noticed(5.87f,1.021f,0,0,true)&&Noticed(5.87f,1.64f,51),
            "a stationary dark crouch can slip past at the same distance that a beam gives it away");
        void AtPump(){
            Start(0);w.time=13.88f;w.alert=7.85f;
            a.pos=new Vector3(-11.73f,0,-1.393f);
            Operator(0,new Vector3(-17.37f,0,.58f),1.68f,0,108,true);
            a.yaw=Quaternion.LookRotation(roster[0].root-a.pos).eulerAngles.y;
            a.Enter(BehaviourState.Chase);a.age=.918f;rig.Hide();
        }
        AtPump();
        var jamb=a.pos;
        bool free=true;
        float tilt=0;
        for(int j=0;j<75;j++){
            sim.Tick(simFrame);rig.Tick(a,simFrame,w.time);a.SampleHitPose(rig);
            tilt=Mathf.Max(tilt,Mathf.Abs(Mathf.DeltaAngle(0,rig.head.eulerAngles.z)));
            if(Physics.CheckSphere(rig.Mouth,.094f,Walls,QueryTriggerInteraction.Ignore))free=false;
            foreach(var arm in rig.limbs){
                if(Physics.CheckCapsule(arm.shoulder,arm.elbow,.068f,Walls,QueryTriggerInteraction.Ignore)||
                    Physics.CheckCapsule(arm.elbow,arm.wrist,.063f,Walls,QueryTriggerInteraction.Ignore))free=false;
            }
        }
        float reach=GroundDistance(jamb,a.pos);
        Check(a.state==BehaviourState.Investigate&&free&&tilt>9&&reach>.37f&&reach<1.04f&&w.health[0]==100,
            "the adult takes a short step through the pump doorway and samples the air before pursuit");
        var handover=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(w));
        var migrated=new Simulation(grid,roster,handover);
        for(int j=0;j<47;j++){sim.Tick(simFrame);migrated.Tick(simFrame);}
        Check(a.state==BehaviourState.Chase&&handover.beings[0].state==a.state&&a.eventId==handover.beings[0].eventId&&
            Mathf.Abs(a.age-handover.beings[0].age)<.017f&&w.health[0]==100,
            "the same visible threat ends the pause after host migration");
        AtPump();sim.Tick(simFrame);
        sim.Shoot(0,new Command{gun=2,pos=roster[0].head+X*.29f,dir=Y});sim.Tick(simFrame);
        Check(a.state==BehaviourState.Chase&&w.fired[0]==1,"a shot interrupts the inspection immediately");
        var decoy=new Vector3(3.5f,0,-16.81f);
        void Drop(){
            Start(0);w.time=13.88f;w.alert=7.85f;
            a.pos=new Vector3(-.107f,0,-12.4f);a.yaw=180;
            Operator(0,Plan.Arrival,1.04f);
            a.gaze=roster[0].root+Y*1.628f;
            a.Enter(BehaviourState.Watch);a.age=.918f;rig.Hide();
            sim.Noise(0,decoy,13.36f);
            for(int j=0;j<280&&a.state!=BehaviourState.Investigate;j++)sim.Tick(simFrame);
        }
        Drop();
        Check(a.state==BehaviourState.Investigate&&GroundDistance(a.gaze,decoy)<.008f&&a.gaze.y<.18f,
            "a hidden thrower can draw the adult to a floor impact instead of the thrower");
        for(int j=0;j<71;j++){sim.Tick(simFrame);rig.Tick(a,simFrame,w.time);a.SampleHitPose(rig);}
        var nail=(rig.limbs[0].wrist-decoy).sqrMagnitude<(rig.limbs[1].wrist-decoy).sqrMagnitude?
            rig.limbs[0].wrist:rig.limbs[1].wrist;
        int scalp=Simulation.Trace(w,roster[0].head,(a.sample.skull-roster[0].head).normalized,15,out bool skullHit,out _);
        Debug.Log($"HA_RAKE {a.state} mouth={rig.Mouth.y:F3} L={rig.limbs[0].wrist} R={rig.limbs[1].wrist} claw={nail} aim={scalp} critical={skullHit}");
        Check(a.state==BehaviourState.Investigate&&rig.Mouth.y<1.93f&&GroundDistance(nail,decoy)<.55f&&nail.y<.66f&&scalp==0&&skullHit,
            "the articulated floor search reaches the impact and the lowered head remains hittable");
        var freshJoin=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(w));
        var sideView=Quaternion.Euler(0,a.yaw,0)*X;
        int firstRay=Simulation.Trace(freshJoin,a.sample.skull+sideView*2.42f,-sideView,4,out bool temple,out _);
        Check(firstRay==0&&temple,"a late join can hit the lowered temple before receiving its first rendered pose");
        for(int j=0;j<170&&a.state==BehaviourState.Investigate;j++)sim.Tick(simFrame);
        Check(a.state==BehaviourState.Stalk&&w.health[0]==100,
            "a quiet operator can let the adult inspect an empty patch and walk away");
        Drop();var secondDrop=Plan.Arrival+Z*.573f;
        sim.Noise(0,secondDrop,13.36f);sim.Tick(simFrame);
        Check(a.state==BehaviourState.Chase&&GroundDistance(a.gaze,secondDrop)<.031f,
            "a second nearby clatter redirects the search even while the first noise is remembered");
        Debug.Log($"HA_INQUIRY pump={reach:F3} tilt={tilt:F2} floorGap={GroundDistance(nail,decoy):F3}");
        Start(7.44f);a.Enter(BehaviourState.Chase);a.age=1.21f;
        if((a.eventId+w.run)%2==0)a.eventId++;
        w.time=13;sim.Tick(simFrame);
        var last=a.pos;
        bool feint=a.state==BehaviourState.Withdraw;
        for(int k=0;k<137&&a.state==BehaviourState.Withdraw;k++)sim.Tick(simFrame);
        Check(feint&&GroundDistance(a.pos,last)>1.13f&&a.state==BehaviourState.Watch,
            "an observed hunter can back off, turn and wait after reaching cover");
        Start(1.77f);Pose(BehaviourState.Windup,.679f);
        float contactAge=-1,contactDist=0;
        for(int k=0;k<57;k++){
            sim.Tick(simFrame);rig.Tick(a,simFrame,w.time);a.SampleHitPose(rig);
            if(w.health[0]<100){contactAge=a.age;contactDist=GroundDistance(a.pos,roster[0].root);break;}
        }
        Check(contactAge>=.112f&&contactAge<=.276f&&contactDist>1.182f&&(w.claws&7)==1,
            "live rig records the striking adult during the reaching arc before recovery");
        Debug.Log($"HA_CONTACT t={contactAge:F4} distance={contactDist:F3}");

        // Sample the skin itself, including teeth and all fingers. A low
        // operator and an operator ducking after commitment need clearance
        // during ordinary combat as well as the separate last-sight scene.
        var skin=meshes[0];
        var baked=new Mesh();var points=new System.Collections.Generic.List<Vector3>(24000);
        float nearestEye=100;int posed=0;
        for(int form=0;form<3;form++){
            float height=form==0?1.85f:form==1?.94f:1.68f;
            Start(form==1?1.192f:1.58f);rig.Hide();
            Operator(0,Plan.Arrival,height);
            a.gaze=roster[0].head;a.victim=0;a.eventId=1+4*form;
            a.Enter(BehaviourState.Windup);
            for(int k=0;k<84;k++){
                if(k==36)Operator(0,Plan.Arrival+X*.21f,form==2?1.15f:height);
                sim.Tick(simFrame);rig.Tick(a,simFrame,w.time);a.SampleHitPose(rig);
                if(a.state!=BehaviourState.Strike||k%2!=0)continue;
                skin.BakeMesh(baked,true);baked.GetVertices(points);posed++;
                var mat=skin.transform.localToWorldMatrix;
                foreach(var p in points){
                    Vector3 offset=mat.MultiplyPoint3x4(p)-roster[0].head;
                    offset.x=Mathf.Abs(offset.x)-.032f;
                    nearestEye=Mathf.Min(nearestEye,offset.sqrMagnitude);
                }
            }
        }
        Destroy(baked);
        Check(posed>=27&&nearestEye>.105f*.105f,"three combat swipes clear both eyes when standing, crouched or ducking late");
        Debug.Log($"HA_SWIPE_CLEARANCE frames={posed} closest={Mathf.Sqrt(nearestEye):F4}");

        for(int variety=0;variety<3;variety++){
            Start(19.42f);a.Enter(BehaviourState.Watch);
            var egg=w.eggs[0];egg.live=true;egg.strain=variety;
            egg.spot=Plan.Arrival+Z*8.94f;egg.left=.0031f;
            sim.Tick(simFrame);
            bool cries=a.state==BehaviourState.Chase;
            bool shell=!egg.live&&w.beings[1].state==BehaviourState.Emerging;
            for(int k=0;k<76;k++)sim.Tick(simFrame);
            Check(shell&&cries==(variety==2)&&
                w.beings[1].state==(variety==1?BehaviourState.Watch:BehaviourState.Chase),
                "clutch outcome "+variety+" preserves the emergence interval and its alarm");
        }
        rig.Hide();Destroy(rig.root.gameObject);
        ClutchProof();
    }
    void ClutchProof(){
        var stage=Node("Clutch samples",transform);
        var animal=new Specimen(stage,0);
        var capsule=Node("Membrane",stage);
        var egg=Node("Shell",stage);
        var shade=Node("Shade",stage);
        foreach(int hold in new[]{1,4,7}){
            var show=new EggHandoff();
            var w=new Mission{run=hold,present=1};
            w.BeginField();
            var b=w.beings[0];
            b.pos=Z*20.4f;b.yaw=180;b.Enter(BehaviourState.Retch);
            var clutch=w.eggs[0];
            clutch.spot=b.pos-Z*1.52f;
            bool doubleImage=false,mouth=false,rest=false;
            int handoffs=0;
            Vector3 last=default;
            float gap=0;
            animal.Hide();
            for(int f=0;f<199;f++){
                if(f%hold==0){
                    w.time=12+f*simFrame;
                    b.age=f*simFrame;
                    clutch.live=b.age>=1.386f;
                    if(clutch.live)clutch.left=10.6f-(b.age-1.386f);
                }
                animal.Tick(b,simFrame,12+f*simFrame);
                show.Present(w,animal,capsule);
                show.Move(0,w,animal,egg,shade,simFrame);
                if(capsule.gameObject.activeSelf&&egg.gameObject.activeSelf)doubleImage=true;
                if(capsule.gameObject.activeSelf){mouth=true;last=capsule.position;}
                if(mouth&&egg.gameObject.activeSelf){
                    handoffs++;
                    gap=Vector3.Distance(last,egg.position);mouth=false;
                }
                rest=egg.gameObject.activeSelf&&GroundDistance(egg.position,clutch.spot)<.003f&&
                    Mathf.Abs(egg.position.y-Specimen.SurfaceAt(clutch.spot)-.282f)<.003f;
            }
            Check(!doubleImage&&handoffs==1&&rest&&gap<.018f,
                "single shell from mouth to ground with "+hold+"-frame snapshots, gap "+gap.ToString("F4"));
            var joined=new EggHandoff();
            joined.Present(w,animal,capsule);
            joined.Move(0,w,animal,egg,shade,simFrame);
            Check(!capsule.gameObject.activeSelf&&egg.gameObject.activeSelf&&GroundDistance(egg.position,clutch.spot)<.003f,
                "joining after release keeps the shell on the ground, cadence "+hold);
            clutch.live=false;
            show.Move(0,w,animal,egg,shade,simFrame);
            Check(!egg.gameObject.activeSelf&&!shade.gameObject.activeSelf,"frozen shell and shadow disappear, cadence "+hold);
            Debug.Log("HA_HANDOFF hold="+hold+" count="+handoffs+" gap="+gap.ToString("F5"));
        }
        stage.gameObject.SetActive(false);
        Destroy(stage.gameObject);
    }
}
}
#endif
