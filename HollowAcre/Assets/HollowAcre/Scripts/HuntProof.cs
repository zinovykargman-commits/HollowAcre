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
        Check(sealedWall&&a.hp==100,"a solid barn wall shields the animal even during a forward lunge");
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
