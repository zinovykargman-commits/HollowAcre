using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
// Released gear is simulated by PhysX. The occupied hand uses the same collision
// hull as an adaptive, critically damped grip, solved on the tracking clock.
public sealed class GearContact : MonoBehaviour {
    [System.NonSerialized] public Soundscape audioBus;
    public float weight;
    internal PhysicalGear shell;
    void FixedUpdate(){
        // Check the result of each fixed step, including when rendering stalls.
        shell?.KeepOnSurface();
    }
    public System.Action<string> heard;
    float last=-2;
    void OnCollisionEnter(Collision collision){
        float speed=collision.relativeVelocity.magnitude;
        Contact(collision.contactCount>0?collision.GetContact(0).point:transform.position,speed);
    }
    internal void Contact(Vector3 pos,float speed){
        if(speed<.59f||Time.unscaledTime-last<.105f||audioBus==null)return;
        last=Time.unscaledTime;
        float gain=Mathf.Clamp(.10f+speed*.109f,.13f,.72f);
        bool hard=speed>1.78f&&Plan.Building(pos)>0;
        if(speed>1.12f)audioBus.Impact?.Invoke(pos,weight<.9f);
        audioBus.Play(hard?"gearFall":"knock",pos,gain,weight*Random.Range(.94f,1.068f),11);
        if(weight<.9f&&speed>1.54f)heard?.Invoke("knock");
    }
}
public sealed partial class Yard {
    internal static Mesh SupportMesh(){
        if(soilY==null)return null;
        int w=knotX.Length,h=knotZ.Length;
        var points=new Vector3[soilY.Length];
        var triangles=new int[(w-1)*(h-1)*6];
        int n=0;
        for(int j=0;j<h;j++)for(int i=0;i<w;i++){
            int a=i+j*w,b=a+1,c=a+w,d=c+1;
            points[a]=new Vector3(knotX[i],soilY[a],knotZ[j]);
            if(i+1==w||j+1==h)continue;
            bool diag=((i+j)&1)==0;
            triangles[n++]=a;triangles[n++]=c;triangles[n++]=diag?d:b;
            triangles[n++]=diag?a:b;triangles[n++]=diag?d:c;triangles[n++]=diag?b:d;
        }
        var mesh=new Mesh{name="Hollow Acre gear surface"};
        mesh.vertices=points;mesh.triangles=triangles;mesh.RecalculateBounds();
        return mesh;
    }
}
public sealed class PhysicalGear {
    static readonly Vector3 Y=Vector3.up,Z=Vector3.forward;
    public readonly Transform pivot;
    public readonly Rigidbody body;
    public readonly GearContact echo;
    public bool free=>!body.isKinematic;
    public bool blocked {get;private set;}
    public float impact {get;private set;}
    readonly bool longgun,mag;
    readonly Vector3[] support;
    public void KeepOnSurface(){
        if(!mag||body.isKinematic||body.IsSleeping())return;
        Vector3 p=body.position;
        if(p.y>.152f)return;
        // A convex shell moving broadside can jump a one-sided terrain triangle
        // between two fixed steps. Recover at the lowest point of its hull, not
        // at its grip. Ordinary resting contacts and spin stay with the solver.
        float floor=p.z< -50?0:Yard.Grade(p.x,p.z);
        if(p.y-floor>(longgun?.116f:.083f))return;
        Quaternion q=body.rotation;
        Vector3 up=Quaternion.Inverse(q)*Y;
        float low=0;
        for(int j=0;j<support.Length;j++)low=Mathf.Min(low,Vector3.Dot(up,support[j]));
        float depth=floor-(p.y+low);
        if(depth<.011f)return;
        body.position=p+Y*(depth+.0008f);
        var v=body.linearVelocity;
        if(v.y<-.45f){
            echo.Contact(p+Y*(floor-p.y),v.magnitude);
            v.y=-.32f;body.linearVelocity=v;
        }
    }
    readonly BoxCollider[] hull=new BoxCollider[7];
    readonly Collider[] close=new Collider[32];
    BoxCollider magazine;
    int count;
    Vector3 vel,angular,throwVelocity,throwSpin,oldTarget,oldHead;
    Quaternion oldPose,oldHeadRot;
    float age,lastImpact;
    bool fresh;
    public Vector3 gripPoint=>pivot.position;
    const int LooseLayer=9;
    const int Ground=10;
    const int contactMask=Walls|(1<<Ground);
    // Isolated collision layer. Terrain receives gear and brass but cannot
    // interfere with the squad's character movement or the route search.
    public static void Floor(Transform parent,Transform field=null){
        void Pad(string label,Vector3 p,float width,float depth,float angle=0){
            var t=Node(label,parent,p-Vector3.up*.05f);t.gameObject.layer=Ground;
            t.localRotation=Quaternion.Euler(0,0,angle);
            var floor=t.gameObject.AddComponent<BoxCollider>();
            floor.size=new Vector3(width,.1f,depth);floor.contactOffset=.0012f;
        }
        Pad("Armory floor",new Vector3(0,0,-80),28,27);
        if(field)parent=field;
        var shape=Yard.SupportMesh();
        if(!shape)return;
        var ground=Node("Terrain support",parent);
        ground.gameObject.layer=Ground;
        var soil=ground.gameObject.AddComponent<MeshCollider>();
        soil.sharedMesh=shape;soil.contactOffset=.0012f;
        // The broad navigation plane is still present when we build the grid.
        // Retire only that plane once the actual playable floor is available.
        if(field)foreach(var proxy in field.GetComponentsInChildren<BoxCollider>(true)){
            if(proxy.gameObject.layer==8&&proxy.size.x>70f&&proxy.size.z>70f&&proxy.bounds.max.y<0){
                proxy.enabled=false;break;
            }
        }
        Pad("Workshop slab",new Vector3(-17.5f,.004f,-17.8f),8.088f,8.092f);
        Pad("Wash grate",new Vector3(16.8075f,.013f,5.9745f),1.609f,1.247f);
        Pad("Wash sill",new Vector3(16.8075f,.022f,6.686f),1.609f,.176f);
        Pad("Barn planks",new Vector3(0,.003f,20.25f),16.88f,12.49f);
        Pad("Barn sill",new Vector3(0,.048f,13.664f),4.115f,.354f);
        for(int sign=-1;sign<=1;sign+=2){
            Pad("Service floor",new Vector3(sign*18.1f,.006f,-1.91f),10.61f,14.06f);
            float width=sign<0?1.077f:.883f;
            Pad("Apron",new Vector3(sign*(12.983f-.5f*width),.0015f,-1.91f),width,2.768f,sign*1.21f/width);
            Pad("Threshold",new Vector3(sign*12.758f,.024f,-1.91f),.208f,2.768f);
        }
        Pad("Hatchery step",new Vector3(13.278f,.012f,-1.91f),.342f,2.768f);
    }
    BoxCollider Add(Vector3 at,Vector3 extent){
        var b=pivot.gameObject.AddComponent<BoxCollider>();
        b.center=at;b.size=extent;b.contactOffset=.0025f;
        hull[count++]=b;return b;
    }
    static readonly Mesh[] magazineShapes=new Mesh[2];
    // Sample the authored curved side walls in support directions. The small
    // cooked convex hull is shared by all five copies of a given magazine.
    static Mesh MagazineHull(Mesh visual,bool carbine){
        int k=carbine?1:0;
        if(magazineShapes[k])return magazineShapes[k];
        var src=visual.vertices;
        var shell=new System.Collections.Generic.List<Vector3>(64);
        foreach(float dx in new[]{-.46f,.46f}){
            for(int a=0;a<24;a++){
                float angle=(a+.5f)*Mathf.PI/12;
                Vector3 n=new Vector3(dx,Mathf.Sin(angle),Mathf.Cos(angle));
                float far=float.NegativeInfinity;
                var v=Vector3.zero;
                for(int j=0;j<src.Length;j++){
                    float d=Vector3.Dot(src[j],n);
                    if(d>far){far=d;v=src[j];}
                }
                if(!shell.Contains(v))shell.Add(v);
            }
        }
        var indices=new System.Collections.Generic.List<int>();
        for(int i=2;i<shell.Count;i++){indices.Add(0);indices.Add(i-1);indices.Add(i);}
        var shape=magazineShapes[k]=new Mesh{name=carbine?"C4 magazine hull":"A9 magazine hull"};
        shape.SetVertices(shell);shape.SetTriangles(indices,0);
        return shape;
    }
    public PhysicalGear(Transform root,bool carbine,bool looseMag,Soundscape bus){
        pivot=root;longgun=carbine;mag=looseMag;
        root.gameObject.layer=LooseLayer;
        if(looseMag){
            var collider=root.gameObject.AddComponent<MeshCollider>();
            collider.convex=true;collider.contactOffset=.0015f;
            collider.sharedMesh=MagazineHull(root.GetComponent<MeshFilter>().sharedMesh,carbine);
            support=collider.sharedMesh.vertices;
        } else if(carbine){
            Add(new Vector3(0,.074f,.104f),new Vector3(.046f,.08f,.294f));  // receiver
            Add(new Vector3(0,.086f,.327f),new Vector3(.049f,.061f,.213f));
            Add(new Vector3(0,.09f,.478f),new Vector3(.029f,.031f,.115f));
            Add(new Vector3(0,.057f,-.164f),new Vector3(.043f,.095f,.258f));
            Add(new Vector3(0,-.026f,-.008f),new Vector3(.032f,.116f,.048f));
            Add(new Vector3(0,.143f,.049f),new Vector3(.052f,.065f,.081f));
            magazine=Add(new Vector3(0,-.038f,.116f),new Vector3(.027f,.155f,.071f));
        } else {
            Add(new Vector3(0,.052f,.045f),new Vector3(.033f,.065f,.198f));
            Add(new Vector3(0,.095f,-.016f),new Vector3(.032f,.025f,.026f));
            Add(new Vector3(0,-.023f,-.006f),new Vector3(.034f,.115f,.051f));
        }
        body=root.gameObject.AddComponent<Rigidbody>();
        body.mass=looseMag?(carbine?.401f:.218f):(carbine?3.16f:.89f);
        body.maxAngularVelocity=27;
        body.linearDamping=.047f;
        body.angularDamping=.415f;
        body.solverIterations=9;
        body.solverVelocityIterations=3;
        body.sleepThreshold=.001f;
        body.maxDepenetrationVelocity=2.5f;
        echo=root.gameObject.AddComponent<GearContact>();
        if(mag)echo.shell=this;
        echo.audioBus=bus;echo.weight=looseMag?1.26f:(carbine?.518f:.735f);
        Secure();
    }
    public void Secure(){
        if(!body.isKinematic){
            body.collisionDetectionMode=CollisionDetectionMode.Discrete;
            body.interpolation=RigidbodyInterpolation.None;
            body.isKinematic=true;
        }
        body.detectCollisions=false;blocked=false;impact=0;age=0;
        vel=angular=throwVelocity=throwSpin=Vector3.zero;
        fresh=true;
    }
    public void Toss(Vector3 pos,Quaternion q,Vector3 speed,Vector3 spin){
        pivot.SetPositionAndRotation(pos,q);
        body.position=pos;body.rotation=q;
        body.detectCollisions=true;body.isKinematic=false;
        body.interpolation=RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode=mag?CollisionDetectionMode.ContinuousSpeculative:CollisionDetectionMode.ContinuousDynamic;
        body.linearVelocity=Vector3.ClampMagnitude(speed,8.5f);
        body.angularVelocity=Vector3.ClampMagnitude(spin,19);
        body.WakeUp();
        blocked=false;
    }
    public void LetGo(bool gently=false){
        var offset=pivot.rotation*body.centerOfMass;
        Vector3 spin=Vector3.ClampMagnitude(throwSpin,longgun?10:15);
        var speed=throwVelocity+Vector3.Cross(spin,offset);
        // Do not turn a grip correction or a snap turn into a throw.
        if(gently||age<.081f){speed=Vector3.zero;spin=Vector3.zero;}
        // Torque from the last fingers leaving the grip. Only a free drop
        // from height gets this roll, never a set-down or a deliberate throw.
        else if(pivot.position.y>.24f&&Mathf.Abs(pivot.right.y)<.28f&&spin.sqrMagnitude<.24f&&
            !Physics.Raycast(pivot.position,-Y,.213f,contactMask,QueryTriggerInteraction.Ignore)){
            spin+=pivot.forward*(longgun?.624f:.98f);
        }
        Toss(pivot.position,pivot.rotation,speed,spin);
    }
    public void AttachedMagazine(bool on){if(magazine&&magazine.enabled!=on)magazine.enabled=on;}
    static Vector3 Delta(Quaternion a,Quaternion b){
        var q=a*Quaternion.Inverse(b);
        if(q.w<0)q=new Quaternion(-q.x,-q.y,-q.z,-q.w);
        Vector3 axis=new Vector3(q.x,q.y,q.z);
        float len=axis.magnitude;
        return axis*(len<.0001f?2:2*Mathf.Atan2(len,q.w)/len);
    }
    static Quaternion Exp(Vector3 v){
        float len=v.magnitude;
        if(len<.00001f)return Quaternion.identity;
        return Quaternion.AngleAxis(len*Mathf.Rad2Deg,v/len);
    }
    // Closed form spring solution is stable even if one rendering frame is late.
    static Vector3 Spring(Vector3 error,ref Vector3 speed,float stiffness,float dt){
        var c=(speed+stiffness*error)*dt;
        float e=Mathf.Exp(-stiffness*dt);
        speed=(speed-stiffness*c)*e;
        return (error+c)*e;
    }
    static bool Project(ref Vector3 pos,Quaternion rot,Vector3 local,Vector3 previous,float radius,ref Vector3 normal){
        Vector3 arc=pos+rot*local-previous;
        float length=arc.magnitude;
        if(length<.003f)return false;
        if(!Physics.SphereCast(previous,radius,arc/length,out var hit,length+.001f,contactMask,QueryTriggerInteraction.Ignore))return false;
        if(Vector3.Dot(arc,hit.normal)>-.0001f)return false;
        normal=hit.normal;
        var extra=arc*(1-Mathf.Max(0,hit.distance-.0015f)/length);
        pos+=normal*Mathf.Max(0,-Vector3.Dot(extra,normal));
        return true;
    }
    bool Separate(ref Vector3 pos,Quaternion rot,Vector3 previous,Quaternion prevRot,Vector3 head,out Vector3 normal){
        normal=Vector3.zero;
        var nose=longgun?new Vector3(0,.09f,.521f):new Vector3(0,.061f,.132f);
        var back=longgun?new Vector3(0,.062f,-.269f):new Vector3(0,.059f,-.041f);
        var center=pos+rot*(longgun?new Vector3(0,.033f,.122f):new Vector3(0,0,.045f));
        float bound=longgun?.477f:.158f;
        bool touch=false;
        // Keep the butt outside both eyes when the player draws close to the sights.
        Vector3 a=pos+rot*back,b=pos+rot*nose;
        Vector3 ab=b-a;
        Vector3 near=a+ab*Mathf.Clamp01(Vector3.Dot(head-a,ab)/Mathf.Max(.00001f,ab.sqrMagnitude));
        float gap=(near-head).magnitude;
        // When shouldered, let the stock settle below the cheek. Pushing away
        // along the stock's normal also moved the aiming eye out of the lens.
        // Constrain axial travel here, and keep the full guard when swung crosswise.
        var forward=rot*Z;
        float aft=Vector3.Dot(a-head,forward);
        float drop=Vector3.Dot(head-a,rot*Y);
        bool shoulder=longgun&&aft>-.046f&&drop>.065f&&drop<.156f;
        float min=longgun?.127f:.105f;
        if(shoulder){
            float radial=(a-head-forward*aft).sqrMagnitude;
            float room=Mathf.Max(.023f,Mathf.Sqrt(Mathf.Max(0,.102f*.102f-radial)));
            if(aft<room&&radial<min*min){
                var shift=forward*(room-aft);pos+=shift;center+=shift;
            }
        }else if(gap<min){
            Vector3 n=near-head;
            n-=rot*Vector3.up*Mathf.Max(0,Vector3.Dot(n,rot*Y));
            if(n.sqrMagnitude<.00003f)n=rot*Z;
            var shift=n.normalized*(min-gap);
            pos+=shift;center+=shift;
        }
        int found=Physics.OverlapSphereNonAlloc(center,bound+.025f,close,contactMask,QueryTriggerInteraction.Ignore);
        bool fast=(pos-previous).sqrMagnitude>.0064f||Quaternion.Angle(rot,prevRot)>11;
        if(!fast&&found==0)return false;
        var diff=pos-previous;
        if(diff.sqrMagnitude<.68f){
            touch|=Project(ref pos,rot,nose,previous+prevRot*nose,.015f,ref normal);
            if(longgun)touch|=Project(ref pos,rot,back,previous+prevRot*back,.022f,ref normal);
            if(fast)touch|=Project(ref pos,rot,Vector3.zero,previous,.018f,ref normal);
        }
        // Resolve the complete body, including the optic and inserted magazine.
        for(int pass=0;pass<3;pass++){
            bool moved=false;
            for(int k=0;k<found;k++){
                var c=close[k];
                var t=c.transform;
                Vector3 origin=t.position;Quaternion axis=t.rotation;
                for(int i=0;i<count;i++){
                    var shape=hull[i];
                    if(!shape.enabled)continue;
                    if(!Physics.ComputePenetration(shape,pos,rot,c,origin,axis,out var n,out float overlap)||overlap<.0001f)continue;
                    pos+=n*(overlap+.0012f);normal=n;moved=touch=true;
                }
            }
            if(!moved)break;
        }
        return touch;
    }
    public void Follow(Pose goal,Vector3 eye,Quaternion headRot,float dt,bool supported,bool precision,bool snap=false){
        dt=Mathf.Clamp(dt,.001f,.061f);
        var pos=pivot.position;var rot=pivot.rotation;
        var target=goal.position;var desired=goal.rotation;
        impact=0;lastImpact-=dt;
        var angle=Quaternion.Angle(oldHeadRot,headRot);
        bool turn=!fresh&&angle>23&&Quaternion.Angle(oldPose,desired)>22;
        if(snap||turn||(pos-target).sqrMagnitude>.92f||(!fresh&&(eye-oldHead).sqrMagnitude>.45f)){
            pos=target;rot=desired;vel=angular=throwVelocity=throwSpin=Vector3.zero;fresh=true;
        }
        var prev=pos;var former=rot;
        float k=longgun?53f:81f;
        float kr=longgun?42:65;
        if(supported){k+=18;kr+=14;}
        if(precision){k+=27;kr+=31;}
        if(fresh){oldTarget=target;oldPose=desired;fresh=false;}
        age+=dt;
        var measured=(target-oldTarget)/dt;
        var turning=Delta(desired,oldPose)/dt;
        oldTarget=target;oldPose=desired;oldHead=eye;oldHeadRot=headRot;
        // Do not lag by the full travel of the user's hand during an ordinary sweep.
        var damping=Vector3.ClampMagnitude(measured,4.5f)*(.53f/k);
        var centre=target+damping;
        pos=centre+Spring(pos-centre,ref vel,k,dt);
        var predicted=Exp(Vector3.ClampMagnitude(turning,9)*(.42f/kr))*desired;
        rot=Exp(Spring(Delta(rot,predicted),ref angular,kr,dt))*predicted;
        bool was=blocked;
        blocked=Separate(ref pos,rot,prev,former,eye,out Vector3 normal);
        if(blocked){
            if(!was&&lastImpact<=0){impact=Mathf.Clamp01(Mathf.Abs(Vector3.Dot(vel,normal))*.48f+.08f);lastImpact=.19f;}
            vel=Vector3.ProjectOnPlane(vel,normal);angular*=.61f;
        }
        var estimated=(pos-prev)/dt;
        throwVelocity=Vector3.Lerp(throwVelocity,Vector3.ClampMagnitude(estimated,8.5f),Damp(28,dt));
        throwSpin=Vector3.Lerp(throwSpin,Vector3.ClampMagnitude(Delta(rot,former)/dt,17),Damp(27,dt));
        pivot.SetPositionAndRotation(pos,rot);
    }
}
}
