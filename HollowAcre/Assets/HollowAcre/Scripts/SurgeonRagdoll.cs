using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
namespace HollowAcre {
// Local physics only. The authority already retired the hit volumes. Keep the
// plated bones in their existing one-draw skin and never create gameplay blockers.
internal sealed partial class SurgeonRig {
    Ragdoll corpse;
    Vector3 carry;
    static Vector3[][] supports;
    // Extreme vertices form a cheap convex contact proxy for every rigid plate.
    // Retain the complete cloud for the final ground clearance check.
    static Vector3[][] BuildSupports(Vector3[][] cloud){
        var result=new Vector3[cloud.Length][];
        for(int i=0;i<cloud.Length;i++){
            var verts=cloud[i];
            var points=new Vector3[26];
            int length=0;
            if(verts.Length!=0)for(int a=-1;a<=1;a++)for(int b=-1;b<=1;b++)for(int c=-1;c<=1;c++){
                if(a==0&&b==0&&c==0)continue;
                Vector3 axis=new Vector3(a,b,c),p=verts[0];
                float best=Vector3.Dot(axis,p);
                for(int k=1;k<verts.Length;k++){
                    float d=Vector3.Dot(axis,verts[k]);
                    if(d>best){best=d;p=verts[k];}
                }
                bool seen=false;
                for(int j=0;j<length;j++)if((points[j]-p).sqrMagnitude<.000001f){seen=true;break;}
                if(!seen)points[length++]=p;
            }
            System.Array.Resize(ref points,length);result[i]=points;
        }
        return result;
    }
    sealed class Ragdoll {
        // Each strut carries mass at its distal end. Its socket is fixed to
        // the preceding plate in the exact pose at death. Parent acceleration,
        // individual inertia and contacts determine the new joint rotation.
        sealed class Strut {
            internal Transform bone;
            internal int parent;
            internal Vector3 socket,axis,end,v,p;
            internal Quaternion bind,q;
            internal Vector3[] hull;
            internal float length,limit,weight;
        }
        struct Fixture {
            internal Vector3 origin,half;
            internal Quaternion direction,inverse;
            internal bool Push(Vector3 at,float margin,out Vector3 push){
                Vector3 v=inverse*(at-origin);
                float x=half.x-Abs(v.x)+margin,y=half.y-Abs(v.y)+margin,z=half.z-Abs(v.z)+margin;
                if(x<=0||y<=0||z<=0){push=default;return false;}
                if(x<y&&x<z)push=direction*X*(Sign(v.x)*x);
                else if(y<z)push=direction*Y*(Sign(v.y)*y);
                else push=direction*Z*(Sign(v.z)*z);
                return true;
            }
        }
        readonly SurgeonRig owner;
        readonly Strut[] links=new Strut[24];
        readonly Fixture[] boxes=new Fixture[14];
        readonly Vector3[] face=new Vector3[6];
        readonly Quaternion[] style=new Quaternion[6];
        readonly Vector3[] body;
        readonly float scale;
        static readonly Collider[] nearby=new Collider[24];
        Vector3 position,speed,spin,query,supportArm;
        float pressure;
        Quaternion rotation;
        float elapsed,still,queryTime,loaded,drag,sinceContact,energy;
        int count;
        internal int serial;
        internal bool held,sleep;
        internal Ragdoll(SurgeonRig rig){
            owner=rig;scale=SurgeonPose.Size(rig.index);
            if(supports==null)supports=BuildSupports(contactCloud);
            body=Hull(rig.shell);
            for(int i=0;i<8;i++){
                Add(i*2,rig.legs[i].baseJoint,-1,73,.72f);
                Add(i*2+1,rig.legs[i].knee,i*2,101,.56f);
            }
            for(int i=0;i<2;i++){
                var arm=rig.hands[i];int k=16+i*4;
                Add(k,arm.arm,-1,68,1);
                Add(k+1,arm.fore,k,78,.91f);
                Add(k+2,arm.wrist,k+1,77,1.19f);
                Add(k+3,arm.claw,k+2,37,.69f);
            }
        }
        Vector3[] Hull(Transform part){
            int i=System.Array.IndexOf(owner.hinges,part);
            return i>=0?supports[i]:System.Array.Empty<Vector3>();
        }
        void Add(int i,Transform bone,int parent,float limit,float mass){
            links[i]=new Strut{bone=bone,parent=parent,limit=limit,weight=mass,hull=Hull(bone)};
        }
        Transform Detail(int i){
            var hand=owner.hands[i/3];
            return i%3==0?hand.eye:i%3==1?hand.feel:hand.mouth;
        }
        void Surroundings(){
            query=position;queryTime=elapsed+.177f;count=0;
            int n=Physics.OverlapSphereNonAlloc(position,1.53f,nearby,Walls,QueryTriggerInteraction.Ignore);
            for(int j=0;j<n;j++){
                var source=nearby[j] as BoxCollider;nearby[j]=null;
                if(!source||count>=boxes.Length||source.bounds.max.y<.053f)continue;
                var tr=source.transform;Vector3 size=Vector3.Scale(source.size,tr.lossyScale)*.5f;
                boxes[count++]=new Fixture{origin=tr.TransformPoint(source.center),direction=tr.rotation,
                    inverse=Quaternion.Inverse(tr.rotation),half=new Vector3(Abs(size.x),Abs(size.y),Abs(size.z))};
            }
        }
        internal void Start(Creature f,Vector3 drift){
            elapsed=still=loaded=drag=0;sinceContact=1;energy=1;held=sleep=false;serial=f.eventId;
            position=owner.shell.position;rotation=owner.shell.rotation;
            var hit=Vector3.ClampMagnitude(f.gaze-position,.82f);
            Vector3 approach=-hit.normalized;
            if(hit.sqrMagnitude<.0004f)approach=rotation*new Vector3(-f.hitSide,0,-1).normalized;
            var kick=Vector3.ProjectOnPlane(approach,Y);
            if(kick.sqrMagnitude<.036f)kick=Vector3.ProjectOnPlane(rotation*-Z,Y);
            kick=kick.normalized;
            // Momentum follows the side that was struck. A wall-clinging
            // animal peels away from its support instead of driving into it.
            var normal=rotation*Y;
            if(f.victim<=-2&&Abs(normal.y)<.81f)kick=Vector3.Lerp(kick,normal,.79f);
            speed=Vector3.ClampMagnitude(drift,.89f)+kick*(1.06f/scale);
            speed.y+=normal.y<-.62f?-.38f:position.y>.78f?.094f:.912f;
            var impulse=kick+Y*(.72f-.42f*approach.y);
            spin=Vector3.ClampMagnitude(Vector3.Cross(hit,impulse)*16.8f+
                rotation*new Vector3(-2.73f,1.32f*f.hitSide,-3.85f*f.hitSide),10.8f);
            if(f.victim<=-2)spin*=.61f;
            var inv=Quaternion.Inverse(rotation);
            for(int i=0;i<6;i++){
                var tr=Detail(i);face[i]=inv*(tr.position-position);style[i]=inv*tr.rotation;
            }
            for(int i=0;i<links.Length;i++){
                var l=links[i];var joint=l.parent<0?owner.shell:links[l.parent].bone;
                var invJoint=Quaternion.Inverse(joint.rotation);
                l.socket=invJoint*(l.bone.position-joint.position);l.bind=invJoint*l.bone.rotation;
                l.p=l.bone.position;l.q=l.bone.rotation;
                if(i<16&&(i&1)==1)l.axis=owner.legs[i/2].tibia*scale;
                else if(i>=16&&i%4==3){
                    int side=i<20?-1:1;
                    l.axis=(new Vector3(-side*.382f,-.03f,.169f)*(side==1?1:.88f)+new Vector3(side*.052f,0,-.021f))*scale;
                }else l.axis=Quaternion.Inverse(l.q)*(links[i+1].bone.position-l.p);
                l.length=Max(.04f,l.axis.magnitude);l.end=l.p+l.q*l.axis;
                l.v=speed*.64f+Vector3.Cross(spin,l.end-position)*.54f;
            }
            Surroundings();
        }
        static float Floor(Vector3 p)=>p.z< -17.28f?LowWater.Grade(p.x,p.z):0;
        static Quaternion Rotate(Quaternion q,Vector3 omega,float dt){
            float rate=omega.magnitude;
            return rate<.00001f?q:Quaternion.AngleAxis(rate*dt*Rad2Deg,omega/rate)*q;
        }
        // Resolve impulses at the actual lever arm. The inverse inertia below
        // is for a flattened ellipsoid, in units of shell mass.
        void Impact(Vector3 r,Vector3 n,float depth){
            position+=n*depth;
            var velocity=speed+Vector3.Cross(spin,r);
            float vn=Vector3.Dot(n,velocity);
            if(vn>=0)return;
            float invI=16.9f/(scale*scale);
            Vector3 arm=Vector3.Cross(r,n);
            float j=-vn*(vn< -1.12f?1.214f:1)/(1+invI*arm.sqrMagnitude);
            var tangent=velocity-n*vn;
            Vector3 friction=Vector3.ClampMagnitude(tangent/(1+invI*r.sqrMagnitude),.61f*j);
            var force=j*n-friction;
            speed+=force;spin+=Vector3.Cross(r,force)*invI;
        }
        bool Carapace(float dt){
            speed+=Y*(-9.81f*dt);position+=speed*dt;
            rotation=Rotate(rotation,spin,dt);spin*=1-.39f*dt;
            if((position-query).sqrMagnitude>.25f||elapsed>queryTime)Surroundings();
            float ground=Floor(position)+.003f;
            float depth=0;Vector3 arm=default;
            for(int k=0;k<body.Length;k++){
                var v=rotation*(body[k]*scale);
                float over=ground-position.y-v.y;
                if(over>depth){depth=over;arm=v;}
            }
            bool contact=depth>0;
            if(contact)Impact(arm,Y,depth);
            for(int j=0;j<count;j++){
                var box=boxes[j];Vector3 best=default;
                for(int k=0;k<body.Length;k++){
                    var v=rotation*(body[k]*scale);
                    if(box.Push(position+v,.006f,out var d)&&d.sqrMagnitude>best.sqrMagnitude){best=d;arm=v;}
                }
                if(best.sqrMagnitude<.00000001f)continue;
                float m=best.magnitude;var n=best/m;
                Impact(arm,n,Min(m,.111f));contact|=n.y>.54f;
            }
            return contact;
        }
        float Joint(Strut l,float dt){
            Vector3 parent=l.parent<0?position:links[l.parent].p;
            Quaternion q=l.parent<0?rotation:links[l.parent].q;
            var socket=parent+q*l.socket;
            var socketVelocity=(socket-l.p)/dt;
            l.p=socket;
            Quaternion rest=q*l.bind;
            Vector3 desired=l.end+(l.v-Y*(dt*9.81f))*dt-l.p;
            var turn=Quaternion.FromToRotation(rest*l.axis,desired);
            var candidate=Quaternion.RotateTowards(rest,turn*rest,l.limit);
            float speedLimit=dt*816;
            candidate=Quaternion.RotateTowards(l.q,candidate,speedLimit);
            bool contact=false;
            // Project penetration about the joint instead of stretching a
            // shin or translating a severed wrist out of the floor.
            for(int pass=0;pass<3;pass++){
                Vector3 r=default,n=Y;
                float depth=0;
                float ground=Floor(l.p)+.0039f;
                if(l.p.y<l.length+.266f)for(int j=0;j<l.hull.Length;j++){
                    var t=candidate*(l.hull[j]*scale);
                    float m=ground-l.p.y-t.y;
                    if(m>depth){r=t;depth=m;}
                }
                Vector3 end=candidate*l.axis;
                for(int j=0;j<count;j++){
                    if(boxes[j].Push(l.p+end,.023f,out var push)&&push.sqrMagnitude>depth*depth){
                        depth=push.magnitude;r=end;n=push/depth;
                    }
                }
                if(depth<.00006f)break;
                contact=true;
                var axis=Vector3.Cross(r,n);
                float leverage=axis.magnitude;
                if(leverage<.004f)break;
                var lifted=Quaternion.AngleAxis(Min(.419f,depth/leverage)*Rad2Deg,axis/leverage)*candidate;
                var limited=Quaternion.RotateTowards(rest,lifted,l.limit+7);
                candidate=Quaternion.RotateTowards(l.q,limited,speedLimit*1.4f);
            }
            // Load on a folded limb also acts on the rigid shell. Do not
            // let it turn through its own socket to escape the ground.
            if(l.p.y<l.length+.28f){
                float y=Floor(l.p)+.0028f-l.p.y;
                for(int j=0;j<l.hull.Length;j++){
                    var r=candidate*(l.hull[j]*scale);
                    float depth=y-r.y;
                    if(depth>pressure){pressure=depth;supportArm=l.p+r-position;}
                }
            }
            l.q=candidate;
            var next=l.p+candidate*l.axis;
            // Remove radial velocity. Only tangential momentum survives a
            // pinned socket. The heavier cutting claws coast past the knees.
            var axisEnd=(next-l.p)/l.length;
            var v=Vector3.ProjectOnPlane((next-l.end)/dt-socketVelocity,axisEnd);
            float damping=(contact?.52f:Max(.42f,1-dt*(4.6f/l.weight)))*(1-drag);
            l.v=Vector3.ClampMagnitude(socketVelocity+v*damping,10.3f);
            if(contact)l.v*=.81f;
            float motion=(next-l.end).sqrMagnitude;l.end=next;
            return motion;
        }
        void Step(float dt){
            elapsed+=dt;
            var prior=position;
            bool contact=Carapace(dt);
            float movement=0;pressure=0;
            for(int i=0;i<links.Length;i++)movement=Max(movement,Joint(links[i],dt));
            if(pressure>0){
                // A row of compliant feet shares the load across the lower
                // plate. As more weight settles, one buckling toe can no
                // longer lever the entire body onto the opposite shoulder.
                Impact(supportArm*(.68f-.59f*drag),Y,pressure);
                for(int i=0;i<links.Length;i++){
                    links[i].p+=Y*pressure;links[i].end+=Y*pressure;
                }
                contact=true;
            }
            if(contact){
                if(position.y-Floor(position)<.41f*scale||elapsed>1.06f)held=true;
                sinceContact=0;
                if(speed.y>.03f)speed.y*=1-drag;
            }else sinceContact+=dt;
            // Different toes bear the load on successive integrations.
            // Count these short transfers as one contact manifold. A fall
            // past an edge clears it and restores free flight.
            if(held&&sinceContact<.064f&&Abs(speed.y)<.88f)loaded+=dt;
            else if(sinceContact>.121f||Abs(speed.y)>1.5f)loaded=0;
            drag=SurgeonPose.Ease(.084f,.526f,loaded);
            float grip=Min(.81f,dt*((contact?7.1f:0)+68f*drag));
            speed.x*=1-grip;speed.z*=1-grip;spin*=1-grip*.77f;
            var motion=(position-prior)/dt;
            float instantaneous=motion.sqrMagnitude+spin.sqrMagnitude*.046f+movement/(dt*dt)*.065f;
            energy=Lerp(energy,Min(instantaneous,8),1-Exp(-dt*16));
            if(loaded>.16f&&energy<.031f)still+=dt;
            else still=0;
            if(held&&contact&&(still>.108f||loaded>.748f&&motion.sqrMagnitude<.107f&&spin.sqrMagnitude<1.15f))sleep=true;
        }
#if ACRE_QA
        internal float Detachment(){
            float d=0;
            foreach(var l in links){
                var parent=l.parent<0?owner.shell:links[l.parent].bone;
                d=Max(d,(l.bone.position-parent.position-parent.rotation*l.socket).magnitude);
            }
            return d;
        }
        internal float Bend(){
            float d=0;
            foreach(var l in links){
                var parent=l.parent<0?owner.shell:links[l.parent].bone;
                d=Max(d,Quaternion.Angle(l.bone.rotation,parent.rotation*l.bind));
            }
            return d;
        }
#endif
        internal void Tick(float dt,float water,bool near){
            if(!sleep){
                int steps=Clamp(CeilToInt(dt*86f),1,12);float step=Clamp(dt/steps,.0005f,.012f);
                for(int i=0;i<steps&&!sleep;i++)Step(step);
                owner.Root.position=position-Y*.323f*scale;
                owner.shell.SetPositionAndRotation(position,rotation);
                for(int i=0;i<6;i++)Detail(i).SetPositionAndRotation(position+rotation*face[i],rotation*style[i]);
                for(int i=0;i<links.Length;i++)links[i].bone.SetPositionAndRotation(links[i].p,links[i].q);
                // The visual mesh has finer ridges than its reduced collision
                // proxy. Lift those last millimetres as a connected assembly.
                if(position.y<1.25f)owner.Root.position+=Y*owner.GroundCorrection(near,Floor(position));
            }
            owner.Supported=held;
            bool ground=position.y<.51f;
            if(owner.shade.gameObject.activeSelf!=ground)owner.shade.gameObject.SetActive(ground);
            if(ground)owner.shade.SetPositionAndRotation(Flat(position)+Y*(Max(Floor(position),water)+.004f),Quaternion.Euler(90,0,0));
        }
    }
}
}
