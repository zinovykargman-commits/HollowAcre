using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static UnityEngine.Mathf;
namespace HollowAcre {

public partial class Simulation {
    // A witness can lose sight of the animal without it ever teleporting.
    // The stored gaze doubles as a withdrawal waypoint on a host handover.
    static readonly Vector3[] cover={
        new Vector3(5.87f,0,19.31f),new Vector3(6.06f,0,22.52f),
        new Vector3(-6.58f,0,17.94f),new Vector3(4.01f,0,17.46f),
        new Vector3(-14.76f,0,-4.68f),new Vector3(14.84f,0,-2.53f),
        new Vector3(-9.27f,0,8.19f),new Vector3(8.80f,0,9.71f),
        new Vector3(-14.57f,0,-16.61f),new Vector3(4.03f,0,21.46f)
    };
    float nextWatch=5.34f,nextFeint=10.71f,eyeContact=-1;
    int decisions;
    static readonly Vector3 up=Vector3.up;
    static readonly Vector3 forward=Vector3.forward;
    // The maintenance bench has an open underside. A crouched, dark operator
    // clears the steel front lip. A lit headlamp or a very close search gives it away.
    static bool UnderBench(PlayerPose p){
        var h=p.head;
        return h.x>=-20.46f&&h.x<=-18.33f&&h.z>=-14.84f&&h.z<=-14.16f&&h.y<1.027f;
    }
    bool WithinView(Vector3 head,Vector3 at){
        return !Physics.Linecast(head,at,Walls,QueryTriggerInteraction.Ignore);
    }
    bool TryShelter(Creature a,Vector3 witness,out Vector3 point){
        float min=12.35f;point=a.pos;
        Vector3 away=Flat(a.pos-witness).normalized;
        // Favor a real occluder beside the trail over a longer run to safety.
        for(int j=0;j<cover.Length+2;j++){
            var p=j<cover.Length?cover[j]:a.pos+Quaternion.Euler(0,j==cover.Length?48:-48,0)*away*3.51f;
            Vector3 d=p-a.pos;float reach=d.magnitude;
            if(reach<1.62f||reach>6.87f||Vector3.Dot(away,d)<-.45f)continue;
            float score=reach+2.5f*(1-Vector3.Dot(away,d/reach));
            if(score>=min||!RouteGrid.Clear(a.pos,p,.453f))continue;
            bool hidden=!WithinView(witness,p+up*1.862f);
            score+=hidden?-5.48f:1.32f;
            if(score<min){min=score;point=p;}
        }
        return min<12.35f;
    }
    // A sound can have a short, visible investigation of its own. All
    // decisions below are host-only. Clients articulate the nose and leading
    // shoulder from the replicated point of interest, state and event clock.
    float lastLook=-200,inspectAfter=6.18f,signalAt,impactAt,searchLength;
    Vector3 inspectStop;
    static bool Threshold(Vector3 from,Vector3 to,out Vector3 step){
        // Positions of the actual open portals. Use the route to the last
        // known point, never the position of somebody hiding on the other side.
        step=from;
        float distance=GroundDistance(from,to);
        if(distance<1.54f||distance>13.62f)return false;
        Vector3 center,normal;
        float limit;
        if(Abs(from.x)<2.75f&&Abs(from.z-13.91f)<1.33f){
            center=new Vector3(0,0,13.91f);normal=forward;limit=2.04f;
        }else if(Abs(Abs(from.x)-12.8f)<1.231f&&Abs(from.z+1.91f)<2.04f){
            center=new Vector3(Sign(from.x)*12.8f,0,-1.91f);normal=Vector3.right;limit=1.28f;
        }else if(Abs(from.z+16.59f)<1.68f&&(Abs(from.x+13.5f)<1.131f||Abs(from.x+21.5f)<1.131f)){
            center=from.x> -17.5f?new Vector3(-13.5f,0,-16.7f):new Vector3(-21.5f,0,-16.4f);
            normal=Vector3.right;limit=.976f;
        }else return false;
        Vector3 offset=Flat(from-center);
        float before=Vector3.Dot(offset,normal),beyond=Vector3.Dot(to-center,normal);
        if(Abs(beyond)<.61f||before*beyond>.11f)return false;
        var across=offset-normal*before;
        if(across.sqrMagnitude>(limit+.675f)*(limit+.675f))return false;
        // One oblique step into the spill of light, avoiding the jamb.
        float drift=across.sqrMagnitude>(limit-.61f)*(limit-.61f)?.067f:.66f;
        step=from+Vector3.ClampMagnitude(normal*(Sign(beyond)*drift)-across*.77f,.945f);
        return true;
    }
    static bool AcrossPortal(Vector3 from,Vector3 to){
        // A beam just swept through the actual opening. Look first, before
        // either shoulder reaches the jamb. Only for confirmed visual contact.
        var d=to-from;
        if(Abs(d.z)>.23f&&Abs(from.z-13.91f)<4.78f){
            float t=(13.91f-from.z)/d.z;
            if(t>.078f&&t<.98f&&t*t*d.sqrMagnitude<22.43f&&Abs(from.x+d.x*t)<2.065f)return true;
        }
        if(Abs(d.x)>.23f&&Abs(Abs(from.x)-12.8f)<4.25f){
            float t=(Sign(from.x)*12.8f-from.x)/d.x;
            if(t>.083f&&t<.96f&&t*t*d.sqrMagnitude<14.93f&&Abs(from.z+1.91f+d.z*t)<1.367f)return true;
        }
        return false;
    }
    void ResumeSearch(Creature a){
        var w=state;
        inspectStop=a.pos;
        signalAt=w.noiseUntil;impactAt=disturbanceUntil;
        searchLength=(w.blackout?1.533f:1.937f)+.147f*((a.eventId+w.run)%4);
        inspectAfter=w.time+Max(0,14.07f-a.age);
        nextWatch=Max(nextWatch,w.time+Max(0,9.17f-a.age));
    }
    void Inspect(Creature a,Vector3 mark,Vector3 step){
        a.Enter(BehaviourState.Investigate);
        a.gaze=mark;
        ResumeSearch(a);
        if(RouteGrid.Clear(a.pos,step,.467f))inspectStop=step;
        a.speed=Min(1.65f,a.speed);
        pathTime[0]=0;
    }
    bool CanInspect(Creature a,PlayerPose player,bool spotted,bool heard,float gap){
        Mission w=state;
        if(w.time<inspectAfter||w.ice==7||w.panic>0||a.flinch>.031f||
            a.state!=BehaviourState.Chase&&a.state!=BehaviourState.Stalk&&a.state!=BehaviourState.Listen)return false;
        // Gunfire and a fresh nest alarm take priority. Checking a sound
        // never interrupts a strike, a stun, a lay, or the final lure.
        if(w.time+.65f>w.searchAt||spotted&&gap<3.73f)return false;
        if(w.noiseUntil>w.time+2.89f&&(!spotted||GroundDistance(w.noise,a.pos)<12.59f))return false;
        Vector3 mark=spotted?player.head:trail+up*1.556f;
        if(!spotted&&(!onTrail||w.time-observedAt>9.53f))return false;
        if(Threshold(a.pos,mark,out var step)){
            var forwardNow=Quaternion.Euler(0,a.yaw,0)*forward;
            if(Vector3.Dot(forwardNow,Flat(step-a.pos))>.055f){
                Inspect(a,mark,step);return true;
            }
        }
        if(spotted&&gap>4.87f&&gap<11.76f&&AcrossPortal(a.pos,mark)&&
            Vector3.Dot(player.headRot*forward,Flat(a.pos-player.root))>.31f*gap){
            Inspect(a,mark,a.pos+Flat(mark-a.pos).normalized*.785f);
            return true;
        }
        if(heard||spotted||!onTrail||a.state!=BehaviourState.Chase)return false;
        // A dropped magazine can be investigated even after the sound ends.
        // A newer sighting or an unbroken view takes precedence over the trick.
        bool diversion=w.time<disturbanceUntil+4.121f&&GroundDistance(disturbance,trail)<.17f;
        bool corner=w.time-lastLook<4.28f&&w.time-lastLook>.39f&&w.time-observedAt>.39f;
        if(!diversion&&!corner)return false;
        float away=GroundDistance(a.pos,trail);
        if(away>2.039f||away<.934f)return false;
        Vector3 d=Flat(trail-a.pos)/away;
        if(Vector3.Dot(Quaternion.Euler(0,a.yaw,0)*forward,d)<.512f)return false;
        // If the object is behind a solid surface, follow the path to it.
        // Do not press the face into the wall or make a claw reach through it.
        if(!WithinView(a.pos+up*1.89f,trail+up*.78f)||
            !WithinView(a.pos+up*1.8f,a.pos+d*1.256f+up*1.8f))return false;
        Inspect(a,trail+up*(diversion?sourceHeight:.256f),a.pos+d*Min(.765f,Max(0,away-1.247f)));
        return true;
    }
    void Examine(Creature a,PlayerPose player,bool spotted,bool heard,float gap,float dt){
        Mission w=state;
        bool low=a.gaze.y<.634f;
        bool newSound=w.noiseUntil>signalAt+.007f||disturbanceUntil>impactAt+.007f;
        bool breakOff=w.ice==7||w.panic>0||a.flinch>.031f||newSound||
            spotted&&(gap<3.12f||low)||heard&&!spotted&&a.age>.239f;
        if(spotted)a.gaze=player.head;
        else if((newSound||heard)&&onTrail)a.gaze=trail+up*.946f;
        float hold=spotted?Min(searchLength,w.blackout?.91f:1.349f):searchLength;
        if(!breakOff&&a.age<hold){
            Steer(a,a.gaze,a.age<.39f?145:76,dt);
            Vector3 stride=Flat(inspectStop-a.pos);
            if(a.age<.748f&&stride.sqrMagnitude>.0004f){
                a.speed=MoveTowards(a.speed,Min(1.257f,stride.magnitude*6.413f),dt*5.912f);
                a.pos=Pilot.Move(a.pos,Vector3.ClampMagnitude(stride,a.speed*dt),2.46f,out bool blocked,.435f);
                if(blocked)inspectStop=a.pos;
            }else a.speed=0;
            return;
        }
        pathTime[0]=0;
        if(breakOff||spotted||heard||onTrail&&GroundDistance(a.pos,trail)>2.689f){
            a.Enter(BehaviourState.Chase);
            w.alert=Max(w.alert,spotted||breakOff?5.27f:2.437f);
            return;
        }
        // The trail ended. A quiet operator gets a real window to slip past.
        // Consume only the impact we just examined, never a newer alarm.
        if(w.noiseUntil==disturbanceUntil)w.noiseUntil=Min(w.noiseUntil,w.time);
        disturbanceUntil=-1;onTrail=false;w.alert=0;
        listenAgain=w.time+4.62f;w.patience=w.time+(w.blackout?3.73f:6.16f);
        w.wander=(w.wander+3+w.run%2)%Plan.Running.Length;
        a.Enter(BehaviourState.Stalk);
    }
    void Study(Creature a,Vector3 mark){
        eyeContact=-1;a.gaze=mark;a.Enter(BehaviourState.Watch);
        pathTime[0]=0;a.speed=0;
        nextWatch=state.time+13.37f+((state.run+decisions++)%5)*1.32f;
    }
    bool HuntDecision(Creature a,int who,float gap,bool seen,bool noticed,float dt){
        Mission w=state;
        var player=team[who];
        bool watch=a.state==BehaviourState.Watch,feint=a.state==BehaviourState.Withdraw;
        bool spotted=seen&&noticed;
        if(a.state==BehaviourState.Investigate){
            Examine(a,player,spotted,noticed,gap,dt);return true;
        }
        bool disturbanceHeard=w.time<disturbanceUntil||w.time<w.noiseUntil;
        if(watch||feint){
            // A metallic impact wakes a lying-in-wait animal. Do not let the
            // patrol target replace a merely heard position behind cover.
            if(disturbanceHeard||a.flinch>.14f||w.ice==7||spotted&&gap<3.15f){
                if(spotted)a.gaze=player.head;
                else if(onTrail)a.gaze=trail+up*.88f;
                if(watch&&gap<10.91f)w.searchAt=Max(w.searchAt,w.time+3.54f);
                a.Enter(BehaviourState.Chase);w.alert=Max(w.alert,5.2f);pathTime[0]=0;
                return true;
            }
        }
        if(watch){
            a.speed=0;
            if(spotted){
                if(a.age<.283f)Steer(a,player.root,172,dt);
                a.gaze=player.head;
            }
            // The walk from the truck to the stall is longer than a stare.
            // Wait for a witness at the door before starting the close beat.
            // Metal, a shot or a nest alarm can still break this at any time.
            bool opening=w.run%3==1&&w.time-a.age<11.2f&&GroundDistance(a.pos,cover[0])<.78f;
            if(eyeContact<0&&spotted&&(!opening||gap<8.82f))eyeContact=a.age;
            float wait=eyeContact<0?(opening?10.371f:3.758f):
                eyeContact+(spotted?(w.blackout?1.52f:2.22f):1.572f);
            if(a.age>wait+.228f*((w.run+a.eventId)%4)){
                a.Enter(spotted||onTrail?BehaviourState.Chase:BehaviourState.Stalk);
                if(spotted){
                    w.alert=Max(6,w.alert);
                    if(gap<10.91f)w.searchAt=Max(w.searchAt,w.time+3.54f);
                }
                pathTime[0]=0;
            }
            return true;
        }
        if(feint){
            var goal=Flat(a.gaze);
            if(a.age<2.09f&&GroundDistance(a.pos,goal)>.354f){
                Run(0,goal,3.39f,dt);return true;
            }
            a.speed=0;
            var mark=spotted?player.head:onTrail?trail+up*1.39f:Plan.Trap+up*1.53f;
            if(Flat(mark-a.pos).sqrMagnitude>.01f)
                a.yaw=MoveTowardsAngle(a.yaw,Atan2(mark.x-a.pos.x,mark.z-a.pos.z)*Rad2Deg,dt*228);
            if(a.age>=2.39f||Vector3.Dot(Quaternion.Euler(0,a.yaw,0)*forward,Flat(mark-a.pos).normalized)>.974f)
                Study(a,mark);
            return true;
        }
        if(CanInspect(a,player,spotted,noticed,gap))return true;
        if(w.ice==7||disturbanceHeard||w.time<nextWatch||a.flinch>.05f||gap<3.83f)return false;
        if(a.state==BehaviourState.Stalk&&w.time<11.2f&&w.run%3==1&&!spotted){
            // One opening patrol stops in the break between the barn stalls.
            var gate=cover[0];
            if(GroundDistance(a.pos,gate)<.36f||a.age>5.03f){
                var mark=new Vector3(5.12f,1.64f,14.61f);
                Steer(a,mark,189,dt);
                if(a.age>5.61f||Vector3.Dot(Quaternion.Euler(0,a.yaw,0)*forward,Flat(mark-a.pos).normalized)>.978f)Study(a,mark);
                return true;
            }
            Run(0,gate,1.56f,dt);return true;
        }
        if(!spotted||gap>13.25f||a.age<.58f)return false;
        Vector3 toward=Flat(a.pos-player.root).normalized;
        bool looked=Vector3.Dot(player.headRot*forward,toward)>.686f;
        if(a.state==BehaviourState.Stalk&&looked){
            Study(a,player.head);return true;
        }
        if(a.state!=BehaviourState.Chase||a.age<.90f||w.panic>0)return false;
        if(w.time>=nextFeint&&looked&&gap>5.13f&&((a.eventId+w.run+decisions)&1)!=0){
            nextFeint=w.time+20.25f;
            if(TryShelter(a,player.head,out var shelter)){
                a.gaze=shelter+up*1.37f;
                a.Enter(BehaviourState.Withdraw);pathTime[0]=0;return true;
            }
        }
        if(looked&&gap>5.31f&&gap<10.47f){
            Study(a,player.head);return true;
        }
        return false;
    }

    static Vector3 NestFloor(int index,int variant){
        var point=Flat(Plan.Stations[index]);
        var heading=Flat(point-Plan.Nests[index]).normalized;
        // Every candidate is clear of the nest, interactable and wide enough
        // for the hatchling. A prop moved into the way disqualifies that spot.
        for(int step=0;step<5;step++){
            int n=(variant+step)%5;
            float turn=n==0?0:n==1?69:n==2?-68:n==3?31:-34;
            var p=point+Quaternion.Euler(0,turn,0)*heading*(n==0?.91f:n<3?1.39f:2.36f);
            if(!Physics.CheckCapsule(p+up*.336f,p+up*1.15f,.301f,Walls,QueryTriggerInteraction.Ignore)
                &&RouteGrid.Clear(point,p,.245f))return p;
        }
        return point+heading*.91f;
    }
    void Hatching(int i,Clutch egg,Creature animal){
        var w=state;
        animal.pos=egg.spot;animal.hp=Mission.BroodLife;
        animal.yaw=180-i*73;animal.gaze=Plan.Arrival+up*1.04f;
        broodInquiry[i+1]=broodEar[i+1]=0;broodSignal[i+1]=w.time;
        if(egg.strain==2&&!w.trapped&&!w.AdultDown&&w.lure==0){
            // The loud hatch is a signal from the nest. It gives the adult
            // that position, never the player's position.
            var a=w.beings[0];
            if(GroundDistance(a.pos,egg.spot)<30&&a.state!=BehaviourState.Strike&&a.state!=BehaviourState.Windup){
                Remember(egg.spot,Vector3.zero);
                w.alert=Max(4.5f,w.alert);
                if(a.state==BehaviourState.Watch||a.state==BehaviourState.Listen||a.state==BehaviourState.Stalk){
                    a.Enter(BehaviourState.Chase);pathTime[0]=0;
                }
            }
        }
        animal.Enter(BehaviourState.Emerging);pathTime[i+1]=0;
    }
    // A hatchling remembers one point, carried in the usual gaze snapshot.
    // Only ears, sight and expiry deadlines are kept on the host.
    readonly float[] broodInquiry=new float[4],broodEar=new float[4],broodSignal=new float[4];
    void BroodMark(int n,Creature f,Vector3 point){
        f.gaze=point;
        broodInquiry[n]=state.time+4.41f+.528f*n;
    }
    bool BroodHeard(int n,Creature f){
        var w=state;
        if(w.noiseUntil<=w.time||w.noiseUntil<=broodSignal[n])return false;
        broodSignal[n]=w.noiseUntil;
        // Dropped gear already passed each listener's separate range test.
        if(w.noiseUntil==disturbanceUntil)return false;
        Vector3 ear=f.pos+up*.858f,source=w.noise+up*.642f;
        float reach=22.48f;
        if((ear-source).sqrMagnitude>reach*reach)return false;
        if(!WithinView(ear,source))reach*=.636f;
        if((ear-source).sqrMagnitude>reach*reach)return false;
        BroodMark(n,f,source);return true;
    }
    void BroodTrail(int n,Creature f,bool noticed,bool visible,int id,float range){
        bool alarm=BroodHeard(n,f);
        if(visible&&(noticed||range<4.36f)){
            BroodMark(n,f,team[id].head);
        }else if(noticed&&!alarm&&state.time>=broodEar[n]){
            var p=team[id].root;
            BroodMark(n,f,new Vector3(Round(p.x*1.34f)/1.34f,.71f,Round(p.z*1.34f)/1.34f));
            broodEar[n]=state.time+.531f;
        }else if(!alarm&&state.time>=broodInquiry[n]){
            // Check an entrance, then sweep the nearby aisle. The next part
            // of a patrol won't move in lockstep with someone inside a locker.
            Vector3 goal=SweepPoint(team[id].root,f.pos);
            if(GroundDistance(f.pos,goal)<1.34f||GroundDistance(f.gaze,goal)<.28f)
                goal=Plan.Running[(state.run+n+(int)state.time)%Plan.Running.Length];
            BroodMark(n,f,goal+up*1.04f);
        }
    }
    bool BroodWatching(int n,Creature f,bool detected,bool visible,int id,float range){
        if(n==0||f.state!=BehaviourState.Watch)return false;
        f.speed=0;
        if(detected&&visible)f.gaze=team[id].head;
        if(BroodHeard(n,f)||range<4.36f&&visible||detected||f.age>4.68f){
            f.Enter(BehaviourState.Chase);pathTime[n]=0;
        }
        return true;
    }

    // Reconstruct the segment swept by the actual reaching claws. Host ticks
    // precede the render solve by one frame. Use that pose only while fresh.
    static float ToTorso(Vector3 a,Vector3 b,Vector3 root,float crown){
        var d=b-a;
        var t=Clamp01(Vector3.Dot(Flat(root-a),Flat(d))/Max(.0001f,Flat(d).sqrMagnitude));
        var point=a+d*t;
        var test=root;test.y=Clamp(point.y,root.y+.258f,Max(root.y+.69f,crown-.061f));
        if(test.y!=point.y){
            // Closest point to a rounded end of the vertical capsule.
            t=Clamp01(Vector3.Dot(test-a,d)/Max(.0001f,d.sqrMagnitude));
            point=a+d*t;
        }
        return (point-test).sqrMagnitude;
    }
    // Seeing over a closed partition does not put the operator within
    // reach. Path around the end even when both heads are above the rail.
    bool SwingRoom(int index,Creature f,PlayerPose victim){
        float h=index==0?1.244f:.621f;
        var target=victim.root+up*Min(h+.064f,victim.head.y-victim.root.y-.089f);
        return WithinView(f.pos+up*h,target);
    }
    bool Touches(int index,Creature f,Vector3 dir,PlayerPose victim,float range,float prev){
        Vector3 delta=Flat(victim.root-f.pos);
        float dist=delta.magnitude;
        if(dist>range+.194f||Vector3.Dot(dir,delta)<.472f*dist&&dist>.3f)return false;
        if(!WithinView(f.pos+up*(index==0?1.53f:.85f),victim.head)||!SwingRoom(index,f,victim))return false;
        if(!f.sample.Fresh(f)||f.sample.limbs==null){
            // Dedicated simulation and first snapshot use the center of the
            // same arc, without reading another frame's transforms.
            return prev<=.155f&&f.age>=.155f&&dist<=range+.117f;
        }
        float size=index==0?1:.429f+.019f*index;
        if(f.sample.age<.097f)return false;
        float radius=.241f+.092f*size;
        float digit=.231f+.046f*size;
        var root=victim.root;float crown=victim.head.y;
        foreach(var limb in f.sample.limbs){
            if(ToTorso(limb.elbow,limb.wrist,root,crown)<radius*radius||
                ToTorso(limb.wrist,limb.palm,root,crown)<radius*radius||
                ToTorso(limb.palm,limb.longTip,root,crown)<digit*digit||
                ToTorso(limb.palm,limb.inner,root,crown)<digit*digit||
                ToTorso(limb.palm,limb.outer,root,crown)<digit*digit)return true;
        }
        // The player may walk inside the sweep and meet the shoulder.
        return dist<.984f*size&&f.age>=.151f;
    }
}
}
