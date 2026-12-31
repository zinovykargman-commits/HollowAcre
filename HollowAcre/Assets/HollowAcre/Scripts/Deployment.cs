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
    bool previousLatch,previousKill;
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
        Physics.SyncTransforms();farmGrid=grid=new RouteGrid();
        farm.FixtureCue=(key,point,level)=>sound.Play(key,point,level,1,17);
        sound.Impact=LocalImpact;
        officer=new Officer(armory.root,sound);range=new Range(armory.root);
        PhysicalGear.Floor(hostRoot,farm.root);
        for(int i=0;i<4;i++){foes[i]=new Specimen(farm.root,i);smooth[i]=new Creature();}
        body=new Suit(hostRoot,true){Brace=ResolveFree};
        gun=new Sidearm(hostRoot,pilot,body,sound);
        gun.InstallBench(armory.root);
        weather=new Atmosphere(transform,eye,sound);
        gun.onShot=LocalShot;
        weather.remoteSurface=RemoteSplash;
        gun.onCase=weather.Casing;
        gun.onMechanism=key=>{if(net.Connected)net.SendAction("mech",key);};
        release=new ReleaseCheck(this);
        menu=new Panel(transform,pilot,gun,net,release,sound);menu.pressed=Press;
        ui=new Readout(transform);
        SetupHorror(RevealOutcome);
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
        world=new Mission{present=Occupants(),phase=next,run=run,blackout=night,deep=run>0&&world!=null&&world.deep};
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
        LoadSite(field);
        if(shown==Phase.Field)menu.record.Begin(world);
        if(world.Complete)menu.record.Finish(world);
        if(previous==Phase.Briefing&&shown!=Phase.Briefing){
            sound.StopBrief();
            PlayerPrefs.SetInt(world.BriefKey,1);PlayerPrefs.Save();
        }
        ui.Hide();
        GearTransition();soil?.Reset();seal?.Reset();pushed=false;
        if(init||!world.Complete){
            menu.Open(Page.Hidden,world);
            pilot.Warp(Mission.Spawn(Slot,field));pilot.running=false;
            for(int j=0;j<4;j++)peers[j]?.Hide();
            gun.RefreshLoose();weather.Clear();signals.Reset(world);weather.fade=1;lastDamage=world.health[Slot];lastFill=world.fills[Slot];
            ice=world.ice;oldLure=world.lure;previousLatch=world.trapped;previousKill=world.AdultDown;focus=lastTask=touchingHand=xIntent=waitPump=-1;
            if(pilot.measuring)pilot.StopFit();
            gun.CancelGrip();
            if(shown==Phase.Station){
                if(net.Connected)net.SetReady(false);
                if(newPhase&&world.run>0)gun.Equip(0);
                welcoming=true;sinceStart=0;
            }
            if(shown==Phase.Briefing){
                if(gun.weapon==0)gun.Equip(Sidearm.Carbine);
                sound.Brief(world.time,world.deep);
            }
            if(shown==Phase.Field){
                gun.Equip(gun.weapon==0?Sidearm.Carbine:gun.weapon);
                lamp=true;ResetSite();
                for(int i=0;i<4;i++){events[i]=-1;foes[i].Hide();}
                for(int i=0;i<3;i++)brood[i]=false;
                sound.UI("snap",.66f);ui.Show(world.blackout&&!world.deep?"BLACKOUT   /   ONE CRYO UNIT AT A TIME":world.Objective,5);
            }
            blockShoot=.463f;
        }
        if(world.Complete&&!DeathPending)RevealOutcome();
        Debug.Log("HA_PHASE "+world.phase+" run "+world.run+" slot "+Slot);
        if(Leader)Publish(true);
    }
    void RevealOutcome(){
        if(!world.Complete||menu.page==Page.End)return;
        sound.UI(shown==Phase.Success?"confirm":"alarm",.712f,shown==Phase.Success?.86f:.596f);
        menu.Open(Page.End,world);
    }
    void Joined(int id){
        if(world.phase==Phase.Field)menu.record.ChangeCrew();
        gun.RefreshLoose();
        world.present=Occupants();
        if(net.IsHost){host.ResetSlot(id);Publish(true);}
        ui.Show(Handle(id)+" joined");
    }
    void Left(int id){
        if(world.phase==Phase.Field)menu.record.ChangeCrew();
        // Membership arrives directly from the room. Do not wait for a new
        // leader's first world sample to remove a departed operator.
        peers[id]?.Hide();
        world.present=Occupants();
        if(net.IsHost)Publish(true);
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
            // The relay transports snapshots without interpreting the kit.
            if(data.IndexOf("\"signals\"",StringComparison.Ordinal)<0){
                Leave(true);menu.error="Update every headset to "+Application.version+" before joining.";return;
            }
            var m=JsonUtility.FromJson<Mission>(data);
            if(m==null||!m.GearValid()||m.beings==null||m.beings.Length!=4||m.chill==null||m.chill.Length!=3||m.eggs==null||m.eggs.Length!=3||m.health==null||m.health.Length!=4||m.run<0||!float.IsFinite(m.time))return;
            if(m.evac==null||m.evac.Length!=2||m.firstAid==null||m.firstAid.Length!=2||m.escort==null||m.escort.Length!=2||
                m.prone==null||m.prone.Length!=4||m.towing==null||m.towing.Length!=4)return;
            if(m.ventAt==null||m.ventAt.Length!=2||m.ventHold==null||m.ventHold.Length!=2||
               m.lineReady==null||m.lineReady.Length!=2||m.quietUntil==null||m.quietUntil.Length!=2||
               m.guideReady==null||m.guideReady.Length!=2||m.guideHold==null||m.guideHold.Length!=2||
               m.packing==null||m.packing.Length!=4||m.singleFill==null||m.singleFill.Length!=4)return;
            m.present=Occupants();
            CarryCreaturePoses(world,m);
            world=m;
        }catch(ArgumentException){Debug.LogWarning("HA invalid room state");}
    }
    void ReceiveAction(int sender,string key,string data){
        if(sender<0||sender>=4||!net.Connected||net.Peers[sender]==null)return;
        if(key=="mag"){
            if(sender==Slot||data.Length>512)return;
            try {
                var s=JsonUtility.FromJson<LooseMag>(data);
                if(s.run!=world.run||s.field!=world.Field)return;
                if(peers[sender]==null)peers[sender]=new Teammate(hostRoot,sender);
                peers[sender].ReceiveMag(s);
            }catch(ArgumentException){}
            return;
        }
        if(key=="mech"){
            if(data=="rack"||data=="seat"||data=="eject"||data=="empty"||data=="latch"||data=="take"||data=="knock"||data=="holster")
                sound.Play(data,team[sender].gunPos,.51f,data=="knock"?.73f:1,9);
            return;
        }
        if(!net.IsHost||world.phase!=Phase.Field)return;
        if(key=="kit"&&data.Length<=512){
            try{if(host.Signal(sender,JsonUtility.FromJson<FieldOrder>(data)))Publish(true);}
            catch(ArgumentException){}
            return;
        }
        if(key=="use"){
            if(int.TryParse(data,out int k)&&k>=-1&&k<=24)host.Control(sender,k);
        }else if(key=="handle"){
            if(int.TryParse(data,out int index))TriggerFixture(sender,index);
        }else if(key=="impact"&&data.Length<=320){
            try{
                var cmd=JsonUtility.FromJson<Command>(data);
                if(cmd.target==world.run)host.Knock(sender,cmd.pos,cmd.gun==1);
            }catch(ArgumentException){}
        }else if(key=="shot"&&data.Length<=480){
            try{
                Command cmd=JsonUtility.FromJson<Command>(data);
                if(host.PeerShot(sender,cmd)>=0)enemyFluid?.Observe(-1,cmd.pos,cmd.dir);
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
        if(!dropped&&net.IsHost&&net.PlayerCount>1&&world!=null)net.LeaveWithWorld(JsonUtility.ToJson(world));
        else net.Disconnect();
        online=false;
        for(int i=0;i<4;i++)peers[i]?.Hide();
        sound.StopBrief();pilot.StopFit();shown=(Phase)(-1);oldSlot=-1;
        Session(Phase.Station,0);ApplyState();
        welcoming=false;
        menu.Open(dropped?Page.Join:Page.Hub,world);
        if(dropped)menu.error="Link lost. "+reason;
    }
    void Remote(float dt){
        int visible=0;
        for(int i=0;i<4;i++){
            var peer=net.Peers[i];
            if(peer==null||i==Slot||!peer.HasPose){
                peers[i]?.Hide();
                if(i!=Slot&&peer!=null){
                    team[i].root=Mission.Spawn(i,world.Field);team[i].head=team[i].root+Vector3.up*1.65f;
                }
                continue;
            }
            team[i]=peer.Visual();
            if(world.Anchored(i))PlaceDown(ref team[i],world.prone[i]);
            bool valid=team[i].root.sqrMagnitude<15000&&team[i].head.y>.02f&&team[i].height>1.09f&&team[i].height<2.31f;
            if(!valid||(world.Field!=(team[i].root.z>-50))){peers[i]?.Hide();continue;}
            visible|=1<<i;
            if(peers[i]==null)peers[i]=new Teammate(hostRoot,i);
            peers[i].body.signalHand=world.Field&&world.signals[i].Held?world.signals[i].mode-1:-1;
            peers[i].Tick(team[i],Handle(i),pilot.p.head,dt,sound,weather,world.health[i]);
            if(Yard.Underground&&peers[i].body.footstep&&GroundDistance(pilot.p.head,team[i].root)<8)drain.Wake(team[i].root,.73f);
        }
        weather.Others(team,Slot,visible);
    }

    bool lamp;
    Page anchor=Page.Hub;
    void Goto(Page page,bool recenter=true){
        if(menu.page==Page.Fit)pilot.StopFit();
        if(page==Page.Fit)pilot.Begin();
        if(page==Page.Gear||page==Page.Fit||page==Page.Manual||page==Page.About||page==Page.Archive){
            if(menu.page==Page.Hub||menu.page==Page.Squad||menu.page==Page.Field)anchor=menu.page;
        }
        if(page==Page.Hub||page==Page.Squad||page==Page.Field||page==Page.End)last=page;
        menu.Open(page,world,recenter);blockShoot=.224f;
    }
    void Press(string key){
        if(key=="tapback"){TapBack();return;}
        if(key!=null&&key.Length==7&&key.StartsWith("replay")&&menu.page==Page.Archive){
            int index=key[6]-'0';
            if(index>=0&&index<6&&FieldArchive.Saved(index)){
                menu.reply=0;struck=-10;
                menu.selected=index;menu.Refresh(world);PlayNote(index);
            }
            return;
        }
        switch(key){
        case "archive":menu.reply=0;menu.selected=-1;Goto(Page.Archive,false);break;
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
        case "instructions":pilot.tips=!pilot.tips;pilot.SaveOptions();menu.Refresh(world);break;
        case "subtitles":pilot.captions=!pilot.captions;pilot.SaveOptions();menu.Refresh(world);break;
        case "turning":pilot.turnStyle=(pilot.turnStyle+1)%3;pilot.SaveOptions();menu.Refresh(world);break;
        case "farm":case "water":
            if(Leader&&world.phase==Phase.Station){
                world.deep=key=="water";menu.Refresh(world);Publish(true);BriefBoard();
            }
            break;
        case "conditions":
            if(Leader&&world.phase==Phase.Station){
                world.blackout=!world.blackout;
                menu.Refresh(world);Publish(true);
            }
            break;
        case "fit":Goto(Page.Fit,false);break;
        case "refit":pilot.Begin();break;
        case "recover":
            if(!world.Complete&&gun.onGround&&world.health[Slot]>0){
                gun.Recall();Goto(Page.Hidden);ui.Show("Weapon secured at right hip",1.38f);
            }
            break;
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
    // Visual only. Damage and hit ownership still come from the leader.
    void RemoteSplash(Vector3 p,Vector3 d){
        if(world.phase==Phase.Field)enemyFluid?.Observe(-1,p,d);
        if(world.phase!=Phase.Field||d.y>=-.017f||(!world.deep&&p.x<12f))return;
        if((pilot.p.head-p).sqrMagnitude>196f)return;
        float limit=Physics.Raycast(p,d,out var end,12,Walls|(1<<10),QueryTriggerInteraction.Ignore)?end.distance:12;
        if(Simulation.Trace(world,p,d,limit,out _,out var span)<0&&
            (!world.deep||!SurgeonPack.GateAcross(world,p,p+d*span)))weather.SurfaceShot(p,d,span);
    }
    void LocalShot(Vector3 p,Vector3 d,int which){
        weather.Shot(p,d,which==2);
        bool obstructed=Physics.Linecast(pilot.p.head,p,out RaycastHit near,Walls,QueryTriggerInteraction.Ignore);
        if(obstructed){weather.Impact(near.point,near.normal,false);return;}
        bool found=Physics.Raycast(p,d,out RaycastHit end,62,Walls|(1<<10),QueryTriggerInteraction.Ignore);
        bool splash=false;
        int hit=-1;float dist=found?end.distance:62;
        if(world.phase==Phase.Station&&range.Trace(p,d,dist,out var plate)){
            weather.Impact(plate+range.touched.forward*.019f,range.touched.forward,false,range.touched);
            sound.Play("ping",plate,.65f,which==1?1.14f:.91f,15);
            gun.primary.Pulse(.294f,.039f);return;
        }
        if(world.phase==Phase.Field){
            hit=Simulation.Trace(world,p,d,dist,out bool vital,out dist);
            if(hit<0&&(!world.deep||!SurgeonPack.GateAcross(world,p,p+d*dist)))splash=weather.SurfaceShot(p,d,dist);
            var cmd=new Command{pos=p,dir=d,gun=which,target=world.run,serial=++shotSerial};
            if(Leader)host.Shoot(Slot,cmd);else net.SendAction("shot",JsonUtility.ToJson(cmd));
        }
        if(hit>=0){enemyFluid?.Observe(hit,p+d*dist,d);gun.primary.Pulse(.269f,.019f);}
        else if(found&&!splash)weather.Impact(end.point,end.normal,false);
    }
    void BaseInput(){
        help="";
        if(world.phase!=Phase.Station||menu.Visible)return;
        var p=pilot.p;
        int chosen=gun.Bench(out int hand);
        if(chosen>0){
            if(pilot.tips)help="HOLD GRIP     "+GunView.Names[chosen];
            if(gun.TakeFromBench(chosen,hand)){
                help="";
                if(net.Connected)net.SetReady(false);
                if(pilot.tips)ui.DemonstrateGrip();
            }
        }
        if(gun.weapon>0&&p.root.z< -77.11f&&(p.headRot*Vector3.forward).z<-.711f){
            // The illuminated backstop carries the instruction, leaving the sights clear.
            if(pilot.l.pressed1){
                gun.PracticeReset();range.Reset();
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
            else Goto(world.Field?Page.Field:net.Connected||last==Page.Squad||gun.onGround?Page.Squad:Page.Hub);
        }
        if(menu.Visible)menu.Tick(world,dt);
        BaseInput();
        if(world.phase==Phase.Briefing){
            if(Leader&&PlayerPrefs.GetInt(world.BriefKey,0)>0&&a.first)skip+=dt;else skip=0;
            if(skip>1.147f){world.BeginField();ApplyState();}
        }else if(!menu.Visible&&!world.Complete&&pilot.r.pressed2){
            lamp=!lamp;sound.UI("snap",.479f,lamp?1:.8f);pilot.r.Pulse(.13f);
        }
    }
    int touchingHand=-1,xIntent=-1,waitPump=-1,packedId=-1;
    // Once the switch has been depressed, the same palm cannot vent the
    // pump until it moves away. The X fallback also needs a new press.
    int OtherContact(int current,out int touching){
        touching=-1;
        if((uint)lastTask<16&&Tasks.Available(lastTask,world,Slot)&&
            Tasks.Reach(Tasks.Spot(lastTask,world,team),pilot.p,lastTask,lastTask==3&&world.AdultDown?.83f:0)){
            touching=PressPad(lastTask);
            if(touching>=0)return lastTask;
        }
        touching=PressPad(current);
        if(touching>=0)return current;
        for(int k=0;k<16;k++){
            if(k==current||k==lastTask||!Tasks.Available(k,world,Slot))continue;
            var spot=Tasks.Spot(k,world,team);
            if(GroundDistance(spot,pilot.p.root)>2.55f)continue;
            int hit=PressPad(k);
            if(hit>=0&&Tasks.Reach(spot,pilot.p,k,k==3&&world.AdultDown?.83f:0)){touching=hit;return k;}
        }
        return current;
    }
    static Vector3 EquipmentPad(int k){
        if(k<=3)return Containment.Pad(k);
        if(k==4)return new Vector3(-2.019f,1.333f,-20.4f);
        var p=Plan.Ammo[k-5];
        return p+new Vector3(-Mathf.Sign(p.x)*.147f,.0175f,0);
    }
    static bool EquipmentContact(int k,Vector3 hand,bool retain){
        if(k<4)return Containment.Contact(k,hand,retain);
        var d=hand-EquipmentPad(k);
        float depth=k==4?d.x:d.y;
        float halfWidth=k==4?.086f:.048f;
        return depth>(retain?-.13f:-.069f)&&depth<(retain?.047f:.021f)
            &&Mathf.Abs(k==4?d.y:d.x)<halfWidth+(retain?.033f:0)&&Mathf.Abs(d.z)<(retain?.121f:.092f);
    }
    int PressPad(int k){
        if(k<0||k>15)return -1;
        for(int i=0;i<2;i++){
            var hand=i==0?pilot.l:pilot.r;
            if(hand.reserved||!hand.tracked||gun.inHand&&(hand==gun.primary||gun.handling))continue;
            bool retain=touchingHand==i&&lastTask==k;
            if(world.deep&&k<9){
                if(WaterPad(k,i,hand.pose.position,retain,hand.grab||hand.fire)==i)return i;
                continue;
            }
            if(k>=9){
                if(!hand.fire&&!hand.grab)continue;
                if(k<13){
                    var ally=peers[k-9];if(ally==null||!ally.root.gameObject.activeInHierarchy)continue;
                    // Aid only engages on a downed teammate, at the chest or either shoulder.
                    var chest=ally.body.core.InverseTransformPoint(hand.pose.position);
                    var closest=new Vector3(Mathf.Clamp(chest.x,-.214f,.214f),Mathf.Clamp(chest.y,.215f,.424f),Mathf.Clamp(chest.z,-.087f,.117f));
                    float reach=retain?.153f:.104f;
                    if((chest-closest).sqrMagnitude<reach*reach)return i;
                }else if(Vector3.Distance(hand.pose.position,Tasks.Spot(k,world,team))<(retain?.294f:.245f))return i;
                continue;
            }
            if(k==3&&world.AdultDown){
                // The hand follows the local articulated body. The host checks
                // the common kill location, allowing for the length of the fall.
                if(!hand.fire&&!hand.grab)continue;
                var fall=foes[0];
                var contact=(fall.hips.position+fall.chest.position)*.5f;
                if(seal!=null&&seal.ready&&(hand.pose.position-seal.contact).sqrMagnitude<(retain?.097f:.063f))return i;
                if(Vector3.Distance(hand.pose.position,contact)<(retain?.594f:.522f))return i;
                continue;
            }
            var pad=EquipmentPad(k);
            if((hand.pose.position-pad).sqrMagnitude>.084f)continue;
            if(EquipmentContact(k,body.gloves[i].Tip(0),retain)||EquipmentContact(k,body.gloves[i].Tip(1),retain)
                ||EquipmentContact(k,hand.pose.position,retain))return i;
        }
        return -1;
    }
    void Work(float dt){
        focus=-1;
        if(world.phase!=Phase.Field)return;
        bool live=!menu.Visible&&pilot.live&&world.health[Slot]>0;
        if(!pilot.l.first||!live)xIntent=-1;
        if(heldWorker>=0&&(!world.deep||PressPad(heldWorker)<0&&!pilot.l.first))heldWorker=-1;
        if(waitPump>=0&&(!world.deep||PressPad(waitPump)<0&&!pilot.l.first))waitPump=-1;
        if(live){
            focus=Tasks.Choose(world,Slot,team);
            if(xIntent>=0&&Tasks.Available(xIntent,world,Slot)&&
                Tasks.Reach(Tasks.Spot(xIntent,world,team),pilot.p,xIntent,xIntent==3&&world.AdultDown?.83f:0))
                focus=xIntent;
        }
        int input=-1,touch=-1;
        bool carrying=KeepTow();
        if(carrying){focus=9+heldRescue;touch=heldHand;}
        else if(live&&(focus>=0||world.deep&&world.aided!=0&&(pilot.l.grab||pilot.r.grab)))focus=OtherContact(focus,out touch);
        FixtureInput();
        if(focus>=0){
            Vector3 point=Tasks.Spot(focus,world,team);
            if(touch<0&&!gun.handling&&!(focus==3&&world.AdultDown)){
                for(int i=0;i<2;i++){
                    var palm=i==0?pilot.l:pilot.r;
                    if(palm.reserved||!palm.tracked||!palm.fire||gun.inHand&&palm==gun.primary)continue;
                    if(Vector3.Distance(palm.pose.position,point)<.287f){touch=i;break;}
                }
            }
            if(pilot.l.first&&xIntent<0)xIntent=focus;
            if(touch>=0||pilot.l.first&&xIntent==focus)input=focus;
            if(focus>=5&&focus<9&&gun.partialMag&&!carrying){
                // Keep the latch closed. Bring the magazine to the tray and
                // keep holding it. X away from the tray still opens the case.
                var reach=world.packing[Slot]>0?.352f:.272f;
                if((gun.heldObject.position-point).sqrMagnitude<reach*reach){
                    packedId=gun.pickupId;
                    touch=gun.other==pilot.l?0:1;input=focus+15;
                }
            }
            if(world.deep&&(waitPump==focus&&world.Cold(focus)||heldWorker==focus&&world.Following(focus-2))){input=-1;touch=-1;}
            if(focus>=9&&focus<13&&touch>=0&&(touch==0?pilot.l:pilot.r).grab&&!pilot.l.first){
                heldHand=touch;heldRescue=focus-9;input=16+heldRescue;
            }
        }
        if(live&&focus<0&&RecorderInput(out int noteHand)){touch=noteHand;input=24;}
        touchingHand=touch;
        scene.button=!world.deep&&input<=3&&!(input==3&&world.AdultDown)?input:-1;
        if(Leader)host.Control(Slot,input);
        else if(input!=lastTask||input>=0&&(sendIn-=dt)<=0){
            sendIn=.093f;net.SendAction("use",input.ToString());
        }
        if(input>=0){
            if(input!=lastTask){
                if(input>=20)sound.UI("latch",.184f,1.35f);
                else if(!world.deep||input<2||input>3)sound.UI("latch",.519f);
                lastPing=0;
            }
            if((lastPing-=dt)<0){(touch==1?pilot.r:pilot.l).Pulse(input!=lastTask?.33f:.139f,.049f);lastPing=.156f;}
        }
        lastTask=input;
    }
    void Cues(float dt){
        if(world.phase!=Phase.Field)return;
        int id=Slot;
        if(lastFill!=world.fills[id]){
            lastFill=world.fills[id];
            if(lastFill>0&&world.singleFill[id]==lastFill){
                bool topped=gun.TopOff(packedId);
                ui.Show(topped?"MAGAZINE FULL    /    "+gun.heldCount:"KEEP HOLD UNTIL IT CLICKS",1.714f);
                packedId=-1;
            }else{
                gun.Resupply();ui.Show("MAGAZINES REPLENISHED",2);
                sound.UI("seat",.765f);pilot.l.Pulse(.336f);
            }
        }
        if(world.health[id]<lastDamage){
            weather.hurt=1;sound.UI("gasp",.881f);pilot.r.Pulse(.616f,.125f);pilot.l.Pulse(.591f,.142f);
        }
        if(lastDamage<=0&&world.health[id]>0){sound.UI("confirm",.648f);ui.Show("BACK ON YOUR FEET");}
        lastDamage=world.health[id];
        if(world.deep){WaterCues();return;}
        if(world.ice!=ice){
            for(int i=0;i<3;i++)if(world.Cold(i)&&(ice&(1<<i))==0)sound.Play("steam",Plan.Stations[i],.769f);
            ice=world.ice;
            sound.UI("confirm",.734f);ui.Show(world.Objective,4.222f);pilot.l.Pulse(.36f,.136f);
        }
        if(previousKill!=world.AdultDown){
            previousKill=world.AdultDown;
            if(previousKill)ui.Show("ADULT DOWN    /    "+world.Objective,4.1f);
        }
        if(world.lure!=oldLure&&!world.AdultDown){
            oldLure=world.lure;sound.Play("alarm",Plan.Switch,.754f);ui.Show(world.Objective,3.39f);
        }
        if(previousLatch!=world.trapped){
            previousLatch=world.trapped;
            if(world.AdultDown){
                sound.UI("confirm",.56f);sound.Play("latch",foes[0].chest.position,.639f,.75f,14);
                if(touchingHand>=0)(touchingHand==0?pilot.l:pilot.r).Pulse(.391f,.097f);
            }else sound.Play("gate",Plan.Trap,.929f);
            ui.Show(world.AdultDown?"REMAINS TAGGED    /    REGROUP AT THE TRUCK":"ADULT CONTAINED    /    REGROUP AT THE TRUCK",4.734f);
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
            if(!Leader){
                bool snap=!f.boot||GroundDistance(b.pos,color.pos)>1.91f;
                color.pos=snap?b.pos:Vector3.Lerp(color.pos,b.pos,Damp(16,dt));
                color.yaw=snap?b.yaw:Mathf.LerpAngle(color.yaw,b.yaw,Damp(16,dt));color.state=b.state;
                color.gaze=b.gaze;color.eventId=b.eventId;color.speed=b.speed;color.flinch=b.flinch;color.hitSide=b.hitSide;color.hitHeight=b.hitHeight;color.driveSide=b.driveSide;color.age=b.age;color.hp=b.hp;
                f.Tick(color,dt,clock);
            }else f.Tick(b,dt,clock);
            CreatureCue(i,b,f,events[i]!=b.eventId);
            events[i]=b.eventId;
        }
        soil?.Tick(dt);
        if(world.AdultDown&&world.ice==7)(seal??=new EvidenceSeal(hostRoot)).Tick(world,foes[0],sound);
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
        pilot.gripRelease=gun.inHand&&gun.leftHanded&&gun.locked;
        bool dragged=world.Anchored(Slot)&&world.health[Slot]<=0;
        if(!world.Field)followProne=false;
        else if(dragged){lastProne=world.prone[Slot];followProne=true;}
        pilot.Poll(dt,mobile&&!followProne,!menu.Visible,world.health[Slot]<=0);
        if(followProne&&pilot.live){
            pilot.Tow(lastProne,dt);
            if(!dragged&&(pilot.p.root-lastProne).sqrMagnitude<.0004f)followProne=false;
        }
        if(!pilot.live){
            if(wasLive){gun.CancelGrip();wasLive=false;}
            if(!net.Connected){weather.fade=1;return;}
        }else if(!wasLive){
            wasLive=true;
            if(menu.Visible)menu.Center();
        }
        if(!DeathPending)StationInput(dt);
        int id=Slot;blockShoot-=dt;
        if(!gun.primary.fire)blockShoot=Mathf.Min(.109f,blockShoot);
        bool canHandle=mobile&&!menu.Visible&&world.health[id]>0&&pilot.live;
        bool stow=menu.Visible||world.phase==Phase.Briefing||world.health[id]<=0||!pilot.live;
        ref var p=ref pilot.p;
        p.height=pilot.height;p.health=world.health[id];
        p.flags= (pilot.l.grab?Suit.GripL:0)|(pilot.r.grab?Suit.GripR:0)|(pilot.l.fire?Suit.TriggerL:0)|
            (pilot.r.fire?Suit.TriggerR:0)|(world.health[id]<=0?Suit.Down:0)|(lamp&&world.phase!=Phase.Briefing?Suit.Torch:0);
        body.reach=pilot.reach;body.leftReach=pilot.leftReach;body.rightReach=pilot.rightReach;
        body.Fit(p,dt,0,false);
        GearInput(dt,canHandle,ref p);
        TimerHand(canHandle&&flareHand<0);
        gun.Tick(dt,ref p,canHandle,stow,blockShoot>0);
        p.flags|=Suit.EncodeInputs(pilot.l, pilot.r);
        // Keep fingers spread over a wrapped forearm. Share this same grip
        // pressure with peers without changing trigger or grip input.
        if(world.deep&&world.phase==Phase.Field&&world.pumps==3&&world.aided!=3){
            for(int hand=0;hand<2;hand++){
                var side=hand==0?pilot.l:pilot.r;
                if(side.reserved||!side.tracked||(!side.grab&&!side.fire)||gun.inHand&&(side==gun.primary||gun.handling))continue;
                for(int j=0;j<2;j++){
                    if((world.aided&(1<<j))!=0||shift[j]==null||(side.pose.position-shift[j].Wound).sqrMagnitude>.061f)continue;
                    int bits=hand*4;
                    p.flags=(p.flags&~(0x0f0f0000<<bits))|(0x05060000<<bits);
                }
            }
        }
        body.signalHand=flareHand;
        body.Arms(p,dt);
        p.left=body.hands[0].position;p.right=body.hands[1].position;
        team[id]=p;
        if(net.Connected){net.SendPose(p);gun.SendLoose(dt,world,net);Remote(dt);}
        if((stepTimer-=dt)<=0&&body.footstep&&pilot.live){
            bool inside=Yard.Underground||Plan.Building(p.root)>0;
            sound.Step(p.root,inside,true,pilot.running?.567f:body.drop>.27f?.169f:.385f);stepTimer=.119f;
        }
        Work(dt);
        if(Leader){
            // Commit discrete progress in the exact simulation step. The
            // ordinary pose interval still governs all continuous movement.
            var before=world.CommitPoint();
            host.Tick(dt);
            Publish(before!=world.CommitPoint());
        }
        ApplyState();
        Cues(dt);
        GearVisual(dt);
        if(world.phase==Phase.Field&&!world.deep){
            trip??=new TripClock(hostRoot);
            trip.Tick(world,p.head,cable,dt,sound);
        }
        if(world.Field)ShowSite(p.head,dt);
        else {BriefBoard();range.Tick(dt);officer.Tick(p.head,dt,world.phase==Phase.Briefing?world.time:clock,world.phase==Phase.Briefing);armory.UpdateHalos(p.head);}
        var adult=world.beings[0];
        sound.Tick(dt,world.Field,world.phase==Phase.Field,p.head,adult.pos,adult.Hostile,world.trapped||world.AdultDown,world.health[id],world.ice,
            world.lure>0&&!world.trapped,world.phase==Phase.Briefing);
        signals.Update(dt,world,p.head,p.headRot,id);
        ui.call=Yard.Underground&&shiftRadio!=null&&string.IsNullOrEmpty(signals.subtitle)?shiftRadio.words:signals.subtitle;MixNotes(dt);ui.subtitles=pilot.captions;
        ui.Tick(dt,world,pilot,gun,team,id,focus,help,menu.Visible,Leader,net.Connected,Handle(id),touchingHand>=0);
        float fade=world.phase==Phase.Briefing?Mathf.InverseLerp(Mission.BriefLength-.89f,Mission.BriefLength-.082f,world.time):0;
        if(!pilot.live)fade=1;
        weather.fade=Mathf.MoveTowards(weather.fade,fade,dt*1.82f);
        float edge=pilot.blocked?.72f:pilot.running?.326f:0;
        weather.Tick(dt,eye,world.Field,lamp&&world.phase!=Phase.Briefing,world.time,Mathf.InverseLerp(38,0,world.health[id])*.285f,edge);
        HorrorTick(dt);
    }
}
}
