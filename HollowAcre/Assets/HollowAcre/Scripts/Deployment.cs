using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using System;
namespace HollowAcre {
public partial class Operation {
    partial void StartQA();
    Camera eye;
    readonly DisplayBudget displayBudget=new DisplayBudget();
    Pilot pilot;
    Suit body;
    Sidearm gun;
    Panel menu;
    Readout ui;
    ReleaseCheck release;
    readonly CoopClient net=new CoopClient();
    Mission world;
    Simulation host;
    RouteGrid grid;
    Phase shown=(Phase)(-1);
    Page last=Page.Hub;
    bool online,prepared,welcoming,paused,wasLive;
    int applied=-1,oldSlot=-1,ice=-1,lastFill=-1,oldLure=-1;
    float lastDamage=100,clock,blockShoot,sinceStart,skip,sendIn,worldIn,stepTimer;
    int focus=-1,lastTask=-1;
    string help="";
    bool previousLatch;
    float lastPing;
    readonly Creature[] smooth=new Creature[4];
    readonly int[] events={-1,-1,-1,-1};
    readonly bool[] brood=new bool[3];
    readonly PlayerPose[] team=new PlayerPose[4];
    readonly Teammate[] peers=new Teammate[4];
    readonly Specimen[] foes=new Specimen[4];
    Yard armory,farm;
    Soundscape sound;
    Signals signals;
    Atmosphere weather;
    Containment scene;
    Officer officer;
    Range range;
    Transform hostRoot;
    int Slot=>net.Connected?net.LocalId:0;
    bool Leader=>!net.Connected||net.IsHost;
    int Occupants(){
        if(!net.Connected)return 1;
        int m=0;for(int i=0;i<4;i++)if(net.Peers[i]!=null)m|=1<<i;
        return m;
    }
    string Handle(int i)=>net.Connected&&net.Peers[i]!=null?net.Peers[i].Name:menu.callsign;
    void Start(){
        var watch=System.Diagnostics.Stopwatch.StartNew();
        var camera=Node("Head",transform);eye=camera.gameObject.AddComponent<Camera>();
        camera.gameObject.AddComponent<AudioListener>();
        pilot=new Pilot(eye);
        pilot.Warp(Plan.Base);
        hostRoot=Node("Operators",transform);sound=new Soundscape(transform);signals=new Signals(sound);
        armory=Site.Station();farm=Site.Farm();scene=new Containment(farm);
        Physics.SyncTransforms();grid=new RouteGrid();
        officer=new Officer(armory.root,sound);range=new Range(armory.root);
        for(int j=0;j<2;j++)new GunView(j+1,armory.root).SetOnStand(j);
        for(int i=0;i<4;i++){foes[i]=new Specimen(farm.root,i);smooth[i]=new Creature();}
        body=new Suit(hostRoot,true);
        gun=new Sidearm(hostRoot,pilot,body,sound);
        weather=new Atmosphere(transform,eye,sound);
        gun.onShot=LocalShot;
        gun.onCase=weather.Casing;
        gun.onMechanism=key=>{if(net.Connected)net.SendAction("mech",key);};
        release=new ReleaseCheck(this);
        menu=new Panel(transform,pilot,gun,net,release,sound);menu.pressed=Press;
        ui=new Readout(transform);
        net.WorldReceived+=ReceiveWorld;
        net.PlayerJoined+=Joined;
        net.PlayerLeft+=Left;
        net.AuthorityChanged+=Authority;
        net.ActionReceived+=ReceiveAction;
        Session(Phase.Station,0);
        ApplyState();
        prepared=true;
        Application.onBeforeRender+=BeforeEyes;
        Debug.Log("HA_BOOT "+(Quest2?"Quest 2":"Enhanced")+" "+watch.ElapsedMilliseconds+"ms "+SystemInfo.deviceModel);
        #if ACRE_QA
        StartQA();
        #endif
    }
    void BeforeEyes(){if(prepared&&!paused)pilot.LateHead();}
    void OnApplicationPause(bool p){
        paused=p;
        if(prepared&&!p){pilot.Resume();weather.fade=1;gun.CancelGrip();}
    }
    void OnDestroy(){
        Application.onBeforeRender-=BeforeEyes;net.Dispose();
    }
    void Session(Phase next,int run){
        bool night=run>0&&world!=null&&world.blackout;
        world=new Mission{present=Occupants(),phase=next,run=run,blackout=night};
        host=new Simulation(grid,team,world);
        if(next==Phase.Field)world.BeginField();
        worldIn=0;skip=0;
    }
    void ApplyState(){
        bool newPhase=world.phase!=shown||applied!=world.run, init=oldSlot!=Slot;
        if(!newPhase&&!init)return;
        Phase previous=shown;
        applied=world.run;shown=world.phase;oldSlot=Slot;
        bool field=world.Field;
        armory.root.gameObject.SetActive(!field);farm.root.gameObject.SetActive(field);
        weather.blackout=field&&world.blackout;
        if(field)foreach(var halo in farm.halos)halo.gameObject.SetActive(!world.blackout);
        Physics.SyncTransforms();
        if(previous==Phase.Briefing&&shown!=Phase.Briefing){
            sound.StopBrief();
            PlayerPrefs.SetInt("ha-briefed",1);PlayerPrefs.Save();
        }
        ui.Hide();
        if(init||!world.Complete){
            menu.Open(Page.Hidden,world);
            pilot.Warp(Mission.Spawn(Slot,field));pilot.running=false;
            weather.Clear();signals.Reset(world);weather.fade=1;lastDamage=world.health[Slot];lastFill=world.fills[Slot];
            ice=world.ice;oldLure=world.lure;previousLatch=world.trapped;focus=lastTask=-1;
            if(pilot.measuring)pilot.StopFit();
            gun.CancelGrip();
            if(shown==Phase.Station){
                if(net.Connected)net.SetReady(false);
                if(newPhase&&world.run>0)gun.Equip(0);
                welcoming=true;sinceStart=0;
            }
            if(shown==Phase.Briefing){
                if(gun.weapon==0)gun.Equip(Sidearm.Carbine);
                sound.Brief(world.time);
            }
            if(shown==Phase.Field){
                gun.Equip(gun.weapon==0?Sidearm.Carbine:gun.weapon);
                lamp=true;scene.Reset();
                for(int i=0;i<4;i++){events[i]=-1;foes[i].Hide();}
                for(int i=0;i<3;i++)brood[i]=false;
                sound.UI("snap",.66f);ui.Show(world.blackout?"BLACKOUT   /   ONE CRYO UNIT AT A TIME":world.Objective,5);
            }
            blockShoot=.463f;
        }
        if(world.Complete){
            sound.UI(shown==Phase.Success?"confirm":"alarm",.712f,shown==Phase.Success?.86f:.596f);
            menu.Open(Page.End,world);
        }
        Debug.Log("HA_PHASE "+world.phase+" run "+world.run+" slot "+Slot);
        if(Leader)Publish(true);
    }
    void Joined(int id){
        if(net.IsHost){world.present=Occupants();host.ResetSlot(id);Publish(true);}
        ui.Show(Handle(id)+" joined");
    }
    void Left(int id){
        peers[id]?.Hide();if(net.IsHost){world.present=Occupants();Publish(true);}
        ui.Show("Operator 0"+(id+1)+" disconnected");
    }
    void Authority(bool leader){
        if(leader){
            if(!online)Session(Phase.Station,0);
            host=new Simulation(grid,team,world);world.present=Occupants();Publish(true);
        }else if(!online)Session(Phase.Station,0);
        if(!online){oldSlot=-1;shown=(Phase)(-1);online=true;}
        Debug.Log("HA_AUTH "+Slot+" "+leader);
    }
    void ReceiveWorld(string data){
        if(net.IsHost)return;
        try{
            var m=JsonUtility.FromJson<Mission>(data);
            if(m==null||m.beings==null||m.beings.Length!=4||m.chill==null||m.chill.Length!=3||m.eggs==null||m.eggs.Length!=3||m.health==null||m.health.Length!=4||m.run<0||!float.IsFinite(m.time))return;
            world=m;
        }catch(ArgumentException){Debug.LogWarning("HA invalid room state");}
    }
    void ReceiveAction(int sender,string key,string data){
        if(sender<0||sender>=4||!net.Connected||net.Peers[sender]==null)return;
        if(key=="mech"){
            if(data=="rack"||data=="seat"||data=="eject"||data=="empty"||data=="latch")
                sound.Play(data,team[sender].right,.512f,1,9);
            return;
        }
        if(!net.IsHost||world.phase!=Phase.Field)return;
        if(key=="use"){
            if(int.TryParse(data,out int k)&&k>=-1&&k<16)host.Control(sender,k);
        }else if(key=="shot"){
            try{
                Command cmd=JsonUtility.FromJson<Command>(data);
                host.Shoot(sender,cmd);
            }catch(ArgumentException){}
        }
    }
    void Publish(bool force=false){
        if(!net.Connected||!net.IsHost)return;
        if(!force&&worldIn>0)return;
        worldIn=world.phase==Phase.Field?.081f:.207f;
        net.SendWorld(JsonUtility.ToJson(world),force);
    }
    void Leave(bool dropped=false){
        string reason=dropped?net.Status:"";
        net.Disconnect();online=false;
        for(int i=0;i<4;i++)peers[i]?.Hide();
        sound.StopBrief();pilot.StopFit();shown=(Phase)(-1);oldSlot=-1;
        Session(Phase.Station,0);ApplyState();
        welcoming=false;
        menu.Open(dropped?Page.Join:Page.Hub,world);
        if(dropped)menu.error="Link lost. "+reason;
    }
    void Remote(float dt){
        for(int i=0;i<4;i++){
            var peer=net.Peers[i];
            if(peer==null||i==Slot||!peer.HasPose){
                peers[i]?.Hide();
                if(i!=Slot&&peer!=null){
                    team[i].root=Mission.Spawn(i,world.Field);team[i].head=team[i].root+Vector3.up*1.65f;
                }
                continue;
            }
            team[i]=peer.SamplePose(.093f);
            bool valid=team[i].root.sqrMagnitude<15000&&team[i].head.y>.02f&&team[i].height>1.09f&&team[i].height<2.31f;
            if(!valid||(world.Field!=(team[i].root.z>-50))){peers[i]?.Hide();continue;}
            if(peers[i]==null)peers[i]=new Teammate(hostRoot,i);
            peers[i].Tick(team[i],Handle(i),pilot.p.head,dt,sound,weather,world.health[i]);
        }
        weather.Others(team,Slot,Occupants());
    }

    bool lamp;
    Page anchor=Page.Hub;
    void Goto(Page page,bool recenter=true){
        if(menu.page==Page.Fit)pilot.StopFit();
        if(page==Page.Fit)pilot.Begin();
        if(page==Page.Gear||page==Page.Fit||page==Page.Manual||page==Page.About){
            if(menu.page==Page.Hub||menu.page==Page.Squad||menu.page==Page.Field)anchor=menu.page;
        }
        if(page==Page.Hub||page==Page.Squad||page==Page.Field||page==Page.End)last=page;
        menu.Open(page,world,recenter);blockShoot=.224f;
    }
    void Press(string key){
        switch(key){
        case "home":
            if(net.Connecting)net.Disconnect();
            Goto(net.Connected?Page.Squad:Page.Hub,false);break;
        case "solo":
            if(gun.weapon==0)gun.Equip(Sidearm.Carbine);
            Goto(Page.Squad,false);break;
        case "join":Goto(Page.Join,false);break;
        case "link":
            if(net.Connecting){net.Disconnect();menu.Refresh(world);break;}
            if(menu.callsign.Trim().Length==0)menu.callsign="Echo"+UnityEngine.Random.Range(10,99);
            PlayerPrefs.SetString("ha-id",menu.callsign);PlayerPrefs.Save();
            menu.error="";net.Connect(menu.invite,menu.pin,menu.callsign);
            break;
        case "leave":Leave();break;
        case "guide":Goto(Page.Manual,false);break;
        case "info":Goto(Page.About,false);break;
        case "update":release.Press();break;
        case "conditions":
            if(Leader&&world.phase==Phase.Station){
                world.blackout=!world.blackout;
                menu.Refresh(world);Publish(true);
            }
            break;
        case "fit":Goto(Page.Fit,false);break;
        case "refit":pilot.Begin();break;
        case "gear":Goto(Page.Gear,false);break;
        case "pistol": case "carbine":
            if(world.phase==Phase.Station){
                gun.Equip(key=="pistol"?1:2);
                if(net.Connected&&net.Peers[Slot].Ready)net.SetReady(false);
                Goto(Page.Squad,false);
            }
            break;
        case "hide":
            if(world.Complete)break;
            Goto(Page.Hidden);welcoming=false;break;
        case "ready":
            if(!net.Connected)return;
            if(gun.weapon==0)gun.Equip(2);
            net.SetReady(!net.Peers[Slot].Ready);menu.Refresh(world);break;
        case "deploy":
            if(world.phase!=Phase.Station||!Leader||net.Connected&&!net.AllReady)return;
            if(gun.weapon==0)gun.Equip(Sidearm.Carbine);
            Session(Phase.Briefing,world.run+1);ApplyState();break;
        case "return":if(Leader&&world.Complete){Session(Phase.Station,world.run);ApplyState();}break;
        case "back":Goto(world.Field?Page.Field:net.Connected?Page.Squad:anchor,false);break;
        case "abort":Goto(Page.Abort,false);break;
        }
    }
    void LocalShot(Vector3 p,Vector3 d,int which){
        weather.Shot(p,d,which==2);
        bool obstructed=Physics.Linecast(pilot.p.head,p,out RaycastHit near,Walls,QueryTriggerInteraction.Ignore);
        if(obstructed){weather.Impact(near.point,near.normal,false);return;}
        bool found=Physics.Raycast(p,d,out RaycastHit end,62,Walls,QueryTriggerInteraction.Ignore);
        int hit=-1;float dist=found?end.distance:62;
        if(world.phase==Phase.Station&&range.Trace(p,d,dist,out var plate)){
            weather.Impact(plate,Vector3.forward,false);
            sound.Play("ping",plate,.65f,which==1?1.14f:.91f,15);
            pilot.r.Pulse(.294f,.039f);return;
        }
        if(world.phase==Phase.Field){
            hit=Simulation.Trace(world,p,d,dist,out bool vital,out dist);
            var cmd=new Command{pos=p,dir=d,gun=which};
            if(Leader)host.Shoot(Slot,cmd);else net.SendAction("shot",JsonUtility.ToJson(cmd));
        }
        if(hit>=0){weather.Impact(p+d*dist,-d,true);pilot.r.Pulse(.269f,.019f);}
        else if(found)weather.Impact(end.point,end.normal,false);
    }
    void BaseInput(){
        help="";
        if(world.phase!=Phase.Station||menu.Visible)return;
        var p=pilot.p;
        int chosen=-1;float best=2.514f;
        for(int j=0;j<2;j++){
            var delta=Plan.Guns[j]-pilot.r.pose.position;
            float d=delta.magnitude;
            if(d<.38f||d<best&&Vector3.Dot(delta.normalized,pilot.r.aim*Vector3.forward)>.967f){
                chosen=j;best=d;
            }
        }
        if(chosen>=0){
            help="RIGHT GRIP   /   "+GunView.Names[chosen+1];
            if(pilot.r.pinch){
                gun.Equip(chosen+1);if(net.Connected)net.SetReady(false);
                ui.Show(chosen==0?"Kestrel A9 equipped":"Harrier C4 equipped",1.52f);
            }
        }
        if(gun.weapon>0&&p.root.z< -77.11f&&(p.headRot*Vector3.forward).z<-.711f){
            help="X   /   RESET TARGETS AND REFILL";
            if(pilot.l.pressed1){
                gun.CancelGrip();gun.Equip(gun.weapon);range.Reset();
                ui.Show("Practice reset   /   Three spare magazines");pilot.l.Pulse(.27f);
            }
        }
        if(GroundDistance(p.root,Plan.Exit)<1.945f){
            help="X   /   DEPLOYMENT";if(pilot.l.pressed1)Goto(Page.Squad);
        }
    }
    void StationInput(float dt){
        var a=pilot.l;
        if(world.phase==Phase.Station&&welcoming&&pilot.live&&(sinceStart+=dt)>.41f){
            welcoming=false;
            if(net.Connected&&gun.weapon==0)gun.Equip(2);
            Goto(net.Connected||world.run>0?Page.Squad:Page.Hub);
        }
        if(a.pressed2){
            if(world.phase==Phase.Briefing)return;
            welcoming=false;
            if(world.Complete)Goto(Page.End);
            else if(menu.Visible)Goto(Page.Hidden);
            else Goto(world.Field?Page.Field:net.Connected?Page.Squad:last==Page.Squad?Page.Squad:Page.Hub);
        }
        if(menu.Visible)menu.Tick(world,dt);
        BaseInput();
        if(world.phase==Phase.Briefing){
            if(Leader&&PlayerPrefs.GetInt("ha-briefed",0)>0&&a.first)skip+=dt;else skip=0;
            if(skip>1.147f){world.BeginField();ApplyState();}
        }else if(!menu.Visible&&!world.Complete&&pilot.r.pressed2){
            lamp=!lamp;sound.UI("snap",.479f,lamp?1:.8f);pilot.r.Pulse(.13f);
        }
    }
    void Work(float dt){
        focus=-1;
        if(world.phase!=Phase.Field)return;
        if(!menu.Visible&&pilot.live&&world.health[Slot]>0)focus=Tasks.Choose(world,Slot,team);
        int input=-1;
        if(focus>=0){
            Vector3 point=Tasks.Spot(focus,world,team);
            bool touching=Vector3.Distance(pilot.l.pose.position,point)<.287f;
            if(pilot.l.first||touching&&pilot.l.fire&&!gun.handling)input=focus;
        }
        if(Leader)host.Control(Slot,input);
        else if(input!=lastTask||input>=0&&(sendIn-=dt)<=0){
            sendIn=.093f;net.SendAction("use",input.ToString());
        }
        if(input>=0){
            if(input!=lastTask){sound.UI("latch",.519f);lastPing=0;}
            if((lastPing-=dt)<0){pilot.l.Pulse(.139f,.049f);lastPing=.156f;}
        }
        lastTask=input;
    }
    void Cues(float dt){
        if(world.phase!=Phase.Field)return;
        int id=Slot;
        if(lastFill!=world.fills[id]){
            lastFill=world.fills[id];gun.Resupply();ui.Show("MAGAZINES REPLENISHED",2);
            sound.UI("seat",.765f);pilot.l.Pulse(.336f);
        }
        if(world.health[id]<lastDamage){
            weather.hurt=1;sound.UI("gasp",.881f);pilot.r.Pulse(.616f,.125f);pilot.l.Pulse(.591f,.142f);
        }
        if(lastDamage<=0&&world.health[id]>0){sound.UI("confirm",.648f);ui.Show("BACK ON YOUR FEET");}
        lastDamage=world.health[id];
        if(world.ice!=ice){
            for(int i=0;i<3;i++)if(world.Cold(i)&&(ice&(1<<i))==0)sound.Play("steam",Plan.Stations[i],.769f);
            ice=world.ice;
            sound.UI("confirm",.734f);ui.Show(world.Objective,4.222f);pilot.l.Pulse(.36f,.136f);
        }
        if(world.lure!=oldLure){
            oldLure=world.lure;sound.Play("alarm",Plan.Switch,.754f);ui.Show(world.Objective,3.39f);
        }
        if(previousLatch!=world.trapped){
            previousLatch=world.trapped;sound.Play("gate",Plan.Trap,.929f);
            ui.Show("ADULT CONTAINED    /    REGROUP AT THE TRUCK",4.734f);
        }
        for(int i=0;i<3;i++){
            var c=world.eggs[i];
            if(c.live&&!brood[i])sound.Play("eggs",c.spot,.551f,1.119f,13);
            if(!c.live&&brood[i]&&c.left>0)sound.Play("steam",c.spot,.593f,1.273f,13);
            brood[i]=c.live;
        }
    }


    void Creatures(float dt){
        for(int i=0;i<4;i++){
            Creature b=world.beings[i];var f=foes[i];
            if(b.state==BehaviourState.Inactive){f.Hide();continue;}
            f.Detail((b.pos-pilot.p.head).magnitude);
            var color=smooth[i];
            if(events[i]!=b.eventId){
                if(events[i]!=-1){
                    var point=b.pos+Vector3.up*(i==0?1.795f:.775f);
                    switch(b.state){
                    case BehaviourState.Chase:if(i==0&&GroundDistance(pilot.floor,point)>.21f)sound.Play("growl",point,.673f,.876f,26);break;
                    case BehaviourState.Windup:sound.Play("call",point,i==0?.884f:.53f,i==0?.902f:1.267f,33);break;
                    case BehaviourState.Retch:sound.Play("rattle",point,.812f,.716f);break;
                    case BehaviourState.Stun:sound.Play("growl",point,.884f,.668f);break;
                    case BehaviourState.Emerging:sound.Play("hatch",point,.732f,1.1f);break;
                    case BehaviourState.Contained:sound.Play("call",point,.761f,.744f,29);break;
                    }
                }
                events[i]=b.eventId;
            }
            if(!Leader){
                bool snap=!f.boot||GroundDistance(b.pos,color.pos)>1.91f;
                color.pos=snap?b.pos:Vector3.Lerp(color.pos,b.pos,Damp(16,dt));
                color.yaw=snap?b.yaw:Mathf.LerpAngle(color.yaw,b.yaw,Damp(16,dt));color.state=b.state;
                color.gaze=b.gaze;color.speed=b.speed;color.flinch=b.flinch;color.age=b.age;
                f.Tick(color,dt,clock);
            }else f.Tick(b,dt,clock);
            if(f.step&&GroundDistance(eye.transform.position,b.pos)<17)
                sound.Step(b.pos,Plan.Building(b.pos)>0,false,i==0?.763f:.369f);
        }
        scene.Tick(world,pilot.p.head,dt,foes[0]);
    }
    void Update(){
        #if ACRE_QA
        if(testing)return;
        #endif
        if(!prepared||paused)return;
        StepGame(Mathf.Clamp(Time.unscaledDeltaTime,.001f,.06f));
    }
    void StepGame(float dt){
        clock+=dt;worldIn-=dt;displayBudget.Step(dt);
        net.Pump();
        if(online&&!net.Connected&&!net.Connecting)Leave(true);
        if(Leader)world.present=Occupants();
        ApplyState();
        bool mobile=!menu.Visible&&!world.Complete&&world.phase!=Phase.Briefing;
        pilot.Poll(dt,mobile,!menu.Visible,world.health[Slot]<=0);
        if(!pilot.live){
            if(wasLive){gun.CancelGrip();wasLive=false;}
            if(!net.Connected){weather.fade=1;return;}
        }else if(!wasLive){
            wasLive=true;
            if(menu.Visible)menu.Center();
        }
        StationInput(dt);
        int id=Slot;blockShoot-=dt;
        if(!pilot.r.fire)blockShoot=Mathf.Min(.109f,blockShoot);
        bool canShoot=mobile&&!menu.Visible&&world.health[id]>0&&blockShoot<=0&&pilot.live;
        bool stow=menu.Visible||world.phase==Phase.Briefing||world.health[id]<=0||!pilot.r.tracked;
        ref var p=ref pilot.p;
        p.height=pilot.height;p.health=world.health[id];
        p.flags= (pilot.l.grab?Suit.GripL:0)|(pilot.r.grab?Suit.GripR:0)|(pilot.l.fire?Suit.TriggerL:0)|
            (pilot.r.fire?Suit.TriggerR:0)|(world.health[id]<=0?Suit.Down:0)|(lamp&&world.phase!=Phase.Briefing?Suit.Torch:0);
        body.reach=pilot.reach;body.Fit(p,dt);team[id]=p;
        gun.Tick(dt,ref p,canShoot,stow);
        body.Arms(p,0);
        team[id]=p;
        if(net.Connected){net.SendPose(p);Remote(dt);}
        if((stepTimer-=dt)<=0&&body.footstep&&pilot.live){
            bool inside=Plan.Building(p.root)>0;
            sound.Step(p.root,inside,true,pilot.running?.567f:body.drop>.27f?.169f:.385f);stepTimer=.119f;
        }
        Work(dt);
        if(Leader){host.Tick(dt);Publish();}
        ApplyState();
        Cues(dt);
        if(world.Field){Creatures(dt);farm.UpdateHalos(p.head);}
        else {range.Tick(dt);officer.Tick(p.head,dt,world.phase==Phase.Briefing?world.time:clock,world.phase==Phase.Briefing);armory.UpdateHalos(p.head);}
        var adult=world.beings[0];
        sound.Tick(dt,world.Field,world.phase==Phase.Field,p.head,adult.pos,adult.Hostile,world.trapped,world.health[id],world.ice,
            world.lure>0&&!world.trapped,world.phase==Phase.Briefing);
        signals.Update(dt,world,p.head,p.headRot,id);
        ui.call=signals.subtitle;
        ui.Tick(dt,world,pilot,gun,team,id,focus,help,menu.Visible,Leader,net.Connected,Handle(id));
        float fade=world.phase==Phase.Briefing?Mathf.InverseLerp(Mission.BriefLength-.89f,Mission.BriefLength-.082f,world.time):0;
        if(!pilot.live)fade=1;
        weather.fade=Mathf.MoveTowards(weather.fade,fade,dt*1.82f);
        float edge=pilot.blocked?.72f:pilot.running?.326f:0;
        weather.Tick(dt,eye,world.Field,lamp&&world.phase!=Phase.Briefing,world.time,Mathf.InverseLerp(38,0,world.health[id])*.285f,edge);
    }
}
}

