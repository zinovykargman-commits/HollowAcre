using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
public sealed partial class Specimen {
    FallenBody fallen;
    internal float contactSpeed;
    internal Vector3 contactAt;
    internal bool GroundHit(out Vector3 p,out float speed){
        p=contactAt;speed=contactSpeed;contactSpeed=0;return speed>0;
    }
    void Fall(Creature animal,float dt){
        if(fallen==null)fallen=new FallenBody(this);
        if(!fallen.active)fallen.Begin(animal);
        fixedStare=false;
        step=false;
        FollowAge(animal,dt,false);
        fallen.Advance(PoseAge);
    }

    // Bounded, local position-based dynamics. No extra rigid bodies, layers or
    // triggers for a remote operator's bullets to hit. The same pool serves the
    // next hatchling that reuses this creature slot. All distances in metres.
    sealed class FallenBody {
        const int H=0,C=1,N=2,S=3,B=4,L=5,R=13,Face=21,Nape=22,Flank=23,Count=25;
        const float h=1f/72f;
        readonly Specimen r;
        readonly float scale;
        Vector3[] p=new Vector3[Count];
        readonly Vector3[] prior=new Vector3[Count],rest=new Vector3[Count],before=new Vector3[Count],display=new Vector3[Count];
        readonly float[] incoming=new float[Count],radius=new float[Count],weight=new float[Count],floor=new float[Count];
        readonly Rod[] rods=new Rod[92];
        readonly Box[] boxes=new Box[24];
        readonly Collider[] nearby=new Collider[24];
        readonly Bone[] joints=new Bone[25];
        int links,boxCount,tick,quiet;
        Vector3 anchor;
        Quaternion pelvisRest,shoulderFrame;
        Bounds liveBounds;
        public int serial;
        public bool active;
        bool sleeping;
        float nextContact;
        int impacted;
        struct Rod {
            internal int a,b;
            internal float length,k,share;
            internal bool limit;
        }
        struct Bone {
            internal Transform t;
            internal Vector3 local,pos;
            internal Quaternion orient,rotation;
            public Bone(Transform bone){
                t=bone;local=t.localPosition;orient=t.localRotation;
                pos=t.position;rotation=t.rotation;
            }
            public void Restore(){t.SetLocalPositionAndRotation(local,orient);}
            public void Place(Vector3 point,Quaternion turn){
                t.SetPositionAndRotation(point,turn*rotation);
            }
        }
        // Cache nearby solid boxes once at impact. The farm's doors, gates,
        // bunkers, walls and stall panels are oriented boxes on the wall layer.
        struct Box {
            internal Quaternion rotation,inverse;
            internal Vector3 center,extent,min,max;
            internal void Repel(ref Vector3 point,float reach){
                if(point.x<min.x||point.x>max.x||point.z<min.z||point.z>max.z||point.y<min.y||point.y>max.y)return;
                var q=inverse*(point-center);
                var x=Abs(q.x)-extent.x;
                var y=Abs(q.y)-extent.y;
                var z=Abs(q.z)-extent.z;
                if(x>=reach||z>=reach||y>=reach)return;
                if(x>0||y>0||z>0){
                    var gap=new Vector3(Max(0,x)*Sign(q.x),Max(0,y)*Sign(q.y),Max(0,z)*Sign(q.z));
                    float sq=gap.sqrMagnitude;
                    if(sq<reach*reach&&sq>.00000001f)point+=rotation*gap*(reach/Sqrt(sq)-1);
                }else{
                    var gap=x>=y&&x>=z?X*((reach-x)*Sign(q.x)):z>=y?Z*((reach-z)*Sign(q.z)):Y*((reach-y)*Sign(q.y));
                    point+=rotation*gap;
                }
            }
        }
        public FallenBody(Specimen rig){
            r=rig;scale=r.scale;
        }
        void Place(int index,Vector3 point,float size,float inverseMass){
            p[index]=rest[index]=point;
            weight[index]=inverseMass;
            radius[index]=size*scale;
        }
        void Link(int a,int b,float k=1,float limit=0){
            rods[links++]=new Rod{a=a,b=b,k=k,share=weight[a]/(weight[a]+weight[b]),
                length=limit>0?limit*scale:Vector3.Distance(p[a],p[b]),limit=limit>0};
        }
        Quaternion Frame(int i,int j,Vector3 up){
            var forward=Vector3.Cross(p[j]-p[i],up);
            if(forward.sqrMagnitude<.0000001f)return r.root.rotation;
            return Quaternion.LookRotation(forward,up);
        }
        void Surroundings(){
            boxCount=0;
            float pad=.54f*scale;
            int n=Physics.OverlapSphereNonAlloc(anchor+Y*(1.04f*scale),3.24f*scale,nearby,Walls,QueryTriggerInteraction.Ignore);
            for(int i=0;i<n;i++){
                var box=nearby[i] as BoxCollider;
                nearby[i]=null;
                if(!box||box.bounds.max.y<=anchor.y+.058f*scale)continue;
                var t=box.transform;
                var e=Vector3.Scale(.5f*box.size,t.lossyScale);
                var bounds=box.bounds;
                boxes[boxCount++]=new Box{rotation=t.rotation,inverse=Quaternion.Inverse(t.rotation),
                    extent=new Vector3(Abs(e.x),Abs(e.y),Abs(e.z)),center=t.TransformPoint(box.center),
                    min=bounds.min-Vector3.one*pad,max=bounds.max+Vector3.one*pad};
            }
        }
        public void Begin(Creature animal){
            active=true;sleeping=false;serial=animal.eventId;
            r.contactSpeed=0;nextContact=0;impacted=0;
            tick=quiet=links=0;anchor=r.root.position;
            liveBounds=r.model.skin.localBounds;
            r.model.skin.localBounds=r.distanceSkin.localBounds=new Bounds(Y*1.13f,new Vector3(6.71f,3.94f,6.71f));
            // Preserve the actual joint bend and wrist roll from the last
            // animation frame, including a death during a lunge or a retch.
            joints[0]=new Bone(r.hips);joints[1]=new Bone(r.spine);joints[2]=new Bone(r.chest);
            joints[3]=new Bone(r.throat);joints[4]=new Bone(r.nape);joints[5]=new Bone(r.head);
            joints[6]=new Bone(r.jaw);joints[7]=new Bone(r.gut);
            Place(H,r.hips.position,.346f,.19f);
            Place(C,r.chest.position,.361f,.22f);
            Place(N,r.throat.position,.196f,.46f);
            Place(S,r.head.TransformPoint(0,.148f,.028f),.174f,.69f);
            Place(B,r.spine.TransformPoint(0,-.182f,.257f),.522f,.214f);
            Place(Face,r.head.TransformPoint(0,.035f,.166f),.061f,1.03f);
            Place(Nape,r.nape.position,.144f,.67f);
            for(int s=0;s<2;s++){
                int a=L+s*8,j=8+s*8;
                joints[j]=new Bone(r.thigh[s]);joints[j+1]=new Bone(r.knee[s]);
                joints[j+2]=new Bone(r.ankle[s]);joints[j+3]=new Bone(r.toe[s]);
                joints[j+4]=new Bone(r.upper[s]);joints[j+5]=new Bone(r.elbow[s]);
                joints[j+6]=new Bone(r.wrist[s]);joints[j+7]=new Bone(r.digit[s]);
                Place(a,r.thigh[s].position,.196f,.34f);
                Place(a+1,r.knee[s].position,.115f,.72f);
                Place(a+2,r.ankle[s].position,.1425f,1.09f);
                Place(a+3,r.toe[s].TransformPoint(0,-.015f,.225f),.0745f,1.33f);
                Place(a+4,r.upper[s].position,.158f,.41f);
                Place(a+5,r.elbow[s].position,.1045f,.91f);
                Place(a+6,r.wrist[s].position,.086f,1.12f);
                Place(a+7,r.digit[s].TransformPoint((s==0?1:-1)*.052f,-.243f,.126f),.081f,1.45f);
                // The widest lumbar section sits behind the hanging gullet.
                // Separate low contact patches let the animal roll onto a
                // flank without burying the lower ribs or levitating its back.
                Place(Flank+s,r.spine.TransformPoint((s*2-1)*.284f,-.145f,.032f),.356f,.614f);
            }
            joints[24]=new Bone(r.shade);
            pelvisRest=Quaternion.Inverse(Frame(L,R,p[C]-p[H]));
            shoulderFrame=Quaternion.Inverse(Frame(L+4,R+4,p[N]-p[H]));
            // A braced ribcage and pelvis with a compliant abdominal mass.
            Link(H,C);Link(C,N);Link(H,N,.72f);Link(B,H);Link(B,C);Link(B,N,.42f);
            Link(L,R);Link(L+4,R+4);Link(L,R+4,.69f);Link(R,L+4,.69f);
            for(int s=0;s<2;s++){
                int a=L+s*8;
                Link(H,a);Link(C,a);Link(B,a);Link(a,a+4,.81f);
                Link(C,a+4);Link(H,a+4,.74f);Link(N,a+4);Link(B,a+4,.74f);
                Link(a,a+1);Link(a+1,a+2);Link(a+2,a+3);
                Link(a+4,a+5);Link(a+5,a+6);Link(a+6,a+7);
                // Joint travel limits, including opposing elbows and knees.
                Link(a,a+2,.95f,.379f);Link(a+4,a+6,.95f,.423f);
                Link(a+1,a+3,.72f,.464f);Link(a+5,a+7,.73f,.761f);
                Link(a+1,B,.88f,.544f);Link(a+5,B,.91f,.598f);
                Link(a+6,B,.87f,.563f);Link(a+7,B,.76f,.535f);
                Link(a+5,H,.76f,.493f);Link(a+6,C,.84f,.404f);
                Link(a+4,S,.75f,.539f);Link(a+4,Nape,.24f);
                Link(a+5,S,.78f,.286f);Link(a+6,S,.78f,.25f);
                Link(Flank+s,H);Link(Flank+s,B);Link(Flank+s,C);Link(Flank+s,a);
                Link(Flank+s,a+4,.8f);
            }
            Link(Flank,Flank+1);
            Link(L+1,R+1,.86f,.253f);Link(L+2,R+2,.84f,.189f);
            Link(N,Nape);Link(Nape,S);Link(S,Face);Link(Nape,Face);
            Link(N,S,.85f,.502f);Link(C,S,.92f,.743f);Link(C,Nape,.69f,.481f);
            Link(N,Face,.77f,.356f);Link(S,B,.93f,.814f);
            var side=Abs(animal.hitSide)>.09f?animal.hitSide:((animal.eventId&1)==0?.41f:-.41f);
            float high=Clamp01((animal.hitHeight-.64f)*.57f);
            var face=r.root.rotation;
            var wind=Vector3.ClampMagnitude(r.vel*.255f,.704f*scale);
            // Impulse at the entry height pitches the upper body over the
            // planted feet. Only the struck shoulder and loose distal links
            // receive the secondary twist. Forward momentum remains additive.
            for(int i=0;i<Count;i++){
                var local=Quaternion.Inverse(face)*(p[i]-anchor)/scale;
                float lift=Clamp01((local.y-.14f)*.445f);
                float near=Clamp01(1-Abs(local.y-animal.hitHeight)*.841f);
                float scatter=i>=L&&i<Face?(i%8==4||i%8==0?1:.23f):0;
                var kick=new Vector3(
                    side*(.413f+1.13f*lift+.51f*near)+local.x*scatter*2.4f,
                    -.23f+.716f*near+.52f*scatter,
                    -.16f-lift*(1.94f+.84f*high)-1.51f*near+side*local.x*1.86f-1.825f*scatter);
                if(i==L+1||i==R+1)kick.z+=1.41f;
                var v=wind+face*(kick*Sqrt(scale));
                prior[i]=p[i]-h*v;
            }
            Surroundings();
        }
        void Constraints(){
            for(int j=0;j<links;j++){
                ref var rod=ref rods[j];
                var d=p[rod.b]-p[rod.a];float q=d.sqrMagnitude;
                if(q<.00000002f||rod.limit&&q>=rod.length*rod.length)continue;
                var delta=d*((1-rod.length/Sqrt(q))*rod.k);
                p[rod.a]+=delta*rod.share;
                p[rod.b]-=delta*(1-rod.share);
            }
            // The position used by the server to identify the remains is
            // the impact location. Don't let a corpse slide beyond tagging.
            var offset=p[C]-anchor;offset.y=0;
            float reach=1.35f*scale;
            if(offset.sqrMagnitude>reach*reach){
                var slide=offset*(1-reach/offset.magnitude);
                for(int i=0;i<Count;i++)p[i]-=slide;
            }
        }
        void Step(){
            for(int i=0;i<Count;i++){
                var here=before[i]=p[i];incoming[i]=(prior[i].y-here.y)/h;
                p[i]+=(here-prior[i])*(tick>125?.950f:.994f)-Y*(9.81f*h*h);
                prior[i]=here;
                floor[i]=SurfaceAt(p[i])+radius[i];
            }
            for(int pass=0;pass<6;pass++){
                Constraints();
                bool walls=pass==1||pass==5;
                for(int i=0;i<Count;i++){
                    if(walls)for(int j=0;j<boxCount;j++)boxes[j].Repel(ref p[i],radius[i]);
                    if(p[i].y<floor[i])p[i].y=floor[i];
                }
            }
            float maxSpeed=0;
            for(int i=0;i<Count;i++){
                var d=p[i]-prior[i];
                if(p[i].y<=floor[i]+.00072f*scale){
                    // Count the first real landing of a heavy section. Ignore
                    // toes, solver chatter and contacts replayed on a late join.
                    int part=i==H||i==B||i==Flank?1:i==C||i==N?2:i==S||i==Face||i==Nape?4:0;
                    float drop=incoming[i];
                    if(part!=0&&(impacted&part)==0&&drop>1.52f&&tick>5){
                        impacted|=part;
                        if(tick>=nextContact&&r.PoseAge-tick*h<.137f){
                            r.contactSpeed=drop;r.contactAt=new Vector3(p[i].x,floor[i]-radius[i],p[i].z);nextContact=tick+10;
                        }
                    }
                    float friction=Max(0,1-(.00151f+Abs(d.y)*.469f)/Max(.00001f,Sqrt(d.x*d.x+d.z*d.z)));
                    d.x*=friction;d.z*=friction;
                    d.y=Max(0,-d.y*.117f);
                }
                maxSpeed=Max(maxSpeed,d.sqrMagnitude);
                prior[i]=p[i]-Vector3.ClampMagnitude(d,.143f*Sqrt(scale));
            }
            if(maxSpeed<.00000036f*scale)quiet++;else quiet=0;
            tick++;
            if(tick>63&&quiet>=14||tick>=218)sleeping=true;
        }
        Quaternion Carry(Quaternion parent,int a,int b)=>
            Quaternion.FromToRotation(parent*(rest[b]-rest[a]),p[b]-p[a])*parent;
        // Cranial cross sections from specimen.py, relative to the skull
        // pivot. A single sphere misses the long crown behind the eye line.
        // Support the lowest point of each ellipse along the surface normal.
        static readonly Vector4[] profile={
            new Vector4(-.081f,.083f,.055f,.06f),new Vector4(-.034f,.062f,.109f,.126f),
            new Vector4(.026f,.039f,.137f,.171f),new Vector4(.115f,.026f,.156f,.177f),
            new Vector4(.149f,.020f,.171f,.181f),new Vector4(.197f,.014f,.178f,.186f),
            new Vector4(.248f,.008f,.175f,.189f),new Vector4(.299f,.002f,.165f,.185f),
            new Vector4(.334f,0,.147f,.165f),new Vector4(.366f,-.002f,.113f,.126f),
            new Vector4(.386f,-.003f,.065f,.071f),new Vector4(.394f,-.004f,.018f,.023f)
        };
        float Crown(Vector3 pivot,Quaternion rotation){
            float gap=pivot.y-SurfaceAt(p[S]);
            if(gap>.42f*scale)return 0;
            var down=Quaternion.Inverse(rotation)*Vector3.down;
            float extent=0;
            for(int i=0;i<profile.Length;i++){
                var q=profile[i];float x=down.x*q.z,z=down.z*q.w;
                extent=Max(extent,q.x*down.y+q.y*down.z+Sqrt(x*x+z*z));
            }
            return Clamp((extent-.002f)*scale-gap,0,.089f*scale);
        }
        Vector3 Shadow(Vector3 q){q.y=SurfaceAt(q)+.005f;return q;}
        void Pose(){
            var pelvis=Frame(L,R,p[C]-p[H])*pelvisRest;
            var torso=Frame(L+4,R+4,p[N]-p[H])*shoulderFrame;
            var body=Quaternion.Slerp(pelvis,torso,.47f);
            joints[0].Place(p[H],pelvis);
            joints[1].Place(p[H]+body*(joints[1].pos-rest[H]),body);
            joints[2].Place(p[C],torso);
            // Transport the chest frame through the cervical chain. Solving
            // the chin's noisy position independently can twist the nape by
            // 180 degrees on the first bounce and pinch the skinned neck.
            var neck=Carry(torso,N,Nape);
            var axis=Carry(neck,Nape,S);
            var restLook=axis*(rest[Face]-rest[S]);
            var head=Quaternion.FromToRotation(restLook,Vector3.Lerp(restLook,p[Face]-p[S],.284f))*axis;
            var pivot=p[S]+head*(joints[5].pos-rest[S]);
            var lift=Y*Crown(pivot,head*joints[5].rotation);
            pivot+=lift;
            var collar=p[Nape]+lift*.421f;
            neck=Quaternion.FromToRotation(p[Nape]-p[N],collar-p[N])*neck;
            joints[3].Place(p[N],neck);
            var nape=Quaternion.FromToRotation(neck*(joints[5].pos-rest[Nape]),pivot-collar)*neck;
            joints[4].Place(collar,nape);
            joints[5].Place(pivot,head);
            r.lookRotation=r.head.rotation;
            float slack=Clamp01(tick*.027f);
            r.jaw.localRotation=Quaternion.Slerp(joints[6].orient,Quaternion.Euler(22.5f,-3.7f,1.4f),slack);
            for(int s=0;s<2;s++){
                int a=L+s*8,j=8+s*8;
                var leg=pelvis;var arm=torso;
                for(int k=0;k<=2;k++){
                    leg=Carry(leg,a+k,a+k+1);arm=Carry(arm,a+4+k,a+5+k);
                    if(k==2){
                        // Long spread toes oppose rolling about the shin when
                        // they meet the floor. Pivot at the ankle and unwind
                        // that last roll only while the foot is bearing weight.
                        var tip=p[a+3];var sole=tip-p[a+2];
                        float planted=InverseLerp(.261f,.097f,(tip.y-SurfaceAt(tip))/scale);
                        if(planted>0){
                            var ground=Quaternion.FromToRotation(rest[a+3]-rest[a+2],sole);
                            leg=Quaternion.Slerp(leg,ground,planted);
                        }
                    }
                    joints[j+k].Place(p[a+k],leg);
                    joints[j+k+4].Place(p[a+k+4],arm);
                }
                SeatHand(s);
                r.contacts[s].position=Shadow(p[a+2]);
            }
            r.shade.position=Shadow((p[B]+p[C]+p[H])*(1f/3));
        }
        // A spread thumb or outer claw can extend below the central hand
        // particle when the palm rolls. Bend the wrist from its solved pose
        // toward the floor tangent, so contact doesn't stretch the fingers.
        void SeatHand(int s){
            var hand=r.wrist[s];
            var pivot=hand.position;
            float floorY=SurfaceAt(pivot);
            if(pivot.y>floorY+.61f*scale)return;
            float side=s*2-1;
            var tip=r.digit[s].TransformPoint(-.077f*side,-.268f,.132f);
            if(r.hooks[s]){
                var a=r.hooks[s].TransformPoint(-.096f*side,-.251f,.141f);
                var outer=r.spurs[s];
                var b=outer.TransformPoint(-.0035f*side,-.218f,.146f);
                // The curved outer finger can hit on its knuckles even if
                // the raised nail clears the boards. Account for pad radius.
                var middle=outer.TransformPoint(.027f*side,-.136f,.057f)-Y*(.013f*scale);
                var last=outer.TransformPoint(.018f*side,-.178f,.087f)-Y*(.011f*scale);
                if(a.y<tip.y)tip=a;
                if(b.y<tip.y)tip=b;
                if(middle.y<tip.y)tip=middle;
                if(last.y<tip.y)tip=last;
            }
            float depth=floorY+.013f*scale-tip.y;
            if(depth<=0)return;
            var lever=tip-pivot;
            float tilt=Min(20,Rad2Deg*Atan2(depth,Max(.089f*scale,Flat(lever).magnitude)));
            var axis=Vector3.Cross(lever,Y);
            if(axis.sqrMagnitude>.000001f)hand.rotation=Quaternion.AngleAxis(tilt,axis.normalized)*hand.rotation;
        }
        public void Advance(float age){
            if(sleeping)return;
            int end=Clamp(CeilToInt(age*72),1,218);
            if(tick>end)return;
            while(tick<end&&!sleeping)Step();
            if(sleeping){
                Pose();
                // Bound the sleeping mesh once, including splayed claws.
                var inv=r.root.worldToLocalMatrix;
                var b=new Bounds(inv.MultiplyPoint3x4(p[C]),Vector3.zero);
                for(int i=0;i<Count;i++)b.Encapsulate(inv.MultiplyPoint3x4(p[i]));
                b.Expand(1.34f);
                r.model.skin.localBounds=r.distanceSkin.localBounds=b;
                return;
            }
            // Fractional display samples preserve a smooth arc at 80/90 Hz.
            var live=p;
            float t=Clamp01(age*72f-(end-1));
            for(int i=0;i<Count;i++)display[i]=Vector3.LerpUnclamped(before[i],live[i],t);
            p=display;
            Pose();
            p=live;
        }
        public void Reset(){
            for(int j=0;j<joints.Length;j++)joints[j].Restore();
            r.model.skin.localBounds=r.distanceSkin.localBounds=liveBounds;
            active=false;
        }
    }
}
#if ACRE_QA
public partial class Operation {
    System.Collections.IEnumerator RagProof(){
        Sim(54);Session(Phase.Field,33);ApplyState();
        Position(Plan.Arrival,Plan.Arrival+Z*5+Y*1.68f);Sim(24);
        for(int i=0;i<4;i++)foes[i].Hide();
        yield return null;
        const float dt=1f/72;
        var scratch=new Mesh();
        var points=new System.Collections.Generic.List<Vector3>();
        var lo=new Vector3(99,99,99);var hi=-lo;
        var actor=new Specimen(farm.root,0);
        var test=new Creature{yaw=180,gaze=At(0,1.5f,4),state=BehaviourState.Chase,speed=2.91f};
        // Stop on the clear apron. A longer synthetic straight line at X=0
        // walks straight through the fence and measures the wall response.
        for(int i=0;i<167;i++){
            test.age=i/60f;test.pos=At(0,0,20-test.speed*test.age);actor.Tick(test,1f/60,test.age);
            if(i>=42){
                var d=actor.head.position-test.pos;lo=Vector3.Min(lo,d);hi=Vector3.Max(hi,d);
            }
        }
        Debug.Log($"HA_RAG_HEAD span_mm {(hi-lo)*1000:F2}");
        actor.Hide();
        for(int shot=0;shot<6;shot++){
            bool baby=shot==1||shot==3;
            var rig=baby?new Specimen(farm.root,shot):actor;
            var pos=shot==5?At(5.85f,0,17.19f):shot>=2?At(3.81f,0,19.38f):At(-.4f,0,19.11f);
            var a=new Creature{state=BehaviourState.Chase,yaw=shot<2||shot==5?183:267,pos=pos,gaze=pos-Z*4+Y*1.61f,speed=shot==5?0:2.91f};
            var stride=Quaternion.Euler(0,a.yaw,0)*Z*(shot==5?0:1.79f);
            for(int j=0;j<=43;j++){
                a.age=j*dt;a.pos=pos+(j-43)*dt*stride;rig.Tick(a,dt,2+j*dt);
            }
            a.hitSide=shot%2==0?.78f:-.84f;a.hitHeight=shot<2||shot==5?2.6f:.78f;
            a.speed=0;a.Enter(BehaviourState.Falling);
            if(shot==4)rig.Hide();
            var skin=rig.root.GetComponentInChildren<SkinnedMeshRenderer>(true);
            var weights=skin.sharedMesh.boneWeights;
            var boneSet=skin.bones;
            float worst=0,reach=0,peak=0;var final=Vector3.zero;
            for(int j=1;j<=246;j++){
                a.age=shot==4?11f:j*dt;
                rig.Tick(a,dt,3+j*dt);
                var skull=rig.head.TransformPoint(0,.148f,.028f);
                float low=(skull.y-Specimen.SurfaceAt(skull))/rig.trackScale;
                if(low<worst)worst=low;
                reach=Mathf.Max(reach,Vector2.Distance(new Vector2(pos.x,pos.z),new Vector2(rig.chest.position.x,rig.chest.position.z)));
                if(j==224)final=skull;
                if(j>224)peak=Mathf.Max(peak,(final-skull).magnitude);
                if(j!=15&&j!=43&&j!=61&&j!=85&&j!=129&&j!=246)continue;
                if(shot>=2&&j!=246)continue;
                skin.BakeMesh(scratch,false);scratch.GetVertices(points);
                var frame=skin.transform.localToWorldMatrix;
                float deep=99;int buried=0,lowest=0;
                for(int k=0;k<points.Count;k+=3){
                    var q=frame.MultiplyPoint3x4(points[k]);float y=q.y-Specimen.SurfaceAt(q);
                    if(y<deep){lowest=k;deep=y;}if(y<-.025f)buried++;
                }
                Debug.Log($"HA_RAG_FLOOR shot={shot} frame={j} head={low:F4} floor={deep:F4} low={boneSet[weights[lowest].boneIndex0].name} buried={buried}/{points.Count/3} at={skull:F3}");
                if(shot==4)continue;
                var camera=eye.transform;
                float s=rig.trackScale;
                var viewer=pos+(shot==5?new Vector3(-2.63f,1.69f,-2.21f):shot>=2?new Vector3(1.64f,1.74f,-3.63f):new Vector3(shot==1?3.7f:-3.71f,1.62f,1.61f))*s;
                var focus=pos+(shot==5?new Vector3(.62f,.481f,0):shot>=2?new Vector3(.69f,.55f,0):new Vector3(0,j<61?1.13f:.45f,.77f))*s;
                camera.position=viewer;camera.LookAt(focus);eye.fieldOfView=54;
                Shader.SetGlobalVector("_EyeLamp",new Vector4(viewer.x,viewer.y-.1f,viewer.z,.83f));
                Shader.SetGlobalVector("_LampAxis",camera.forward);
                Shader.SetGlobalVector("_LampRight",camera.right);
                yield return null;
                Review.Shoot(eye,$"rag-{shot}-{j:000}",808,626);
            }
            Debug.Log($"HA_RAG_SETTLE shot={shot} reach={reach:F4} drift={peak:F5} worst={worst:F4} active={rig.root.gameObject.activeInHierarchy}");
            rig.Hide();a.Enter(BehaviourState.Chase);
            rig.Tick(a,dt,8);Debug.Log($"HA_RAG_RESET shot={shot} height={(rig.head.position.y-pos.y)/rig.trackScale:F4}");
            rig.Hide();
        }
        Object.Destroy(scratch);
        Debug.Log("HA_RAG_END");Application.Quit();
    }
}
#endif
}
