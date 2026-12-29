using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
// Use the existing movement boxes as the broad phase of the lamp test.
// For a few open or rounded machines only, test the actual silhouette.
// These references are filled once when the farm is constructed. No extra
// collider, physics layer, renderer, material or per-tick array is needed.
internal struct LampSilhouette {
    internal struct Part {
        public EntityId id;
        public Transform pivot;
        #if ACRE_QA
        public BoxCollider proxy;
        #endif
        public void Bind(BoxCollider box){
            id=box.GetEntityId();
            pivot=box.transform.parent;
            #if ACRE_QA
            proxy=box;
            #endif
        }
    }
    internal static Part Bed,Wheel,Hopper,Railing,Cart,Vent;
    internal static Vector3 Engine;
    #if ACRE_QA
    internal static bool Bypass;
    internal static int Examined,Passed,Extra;
    #endif

    // One stack-local snapshot for each lamp update. Fetch a movable part's
    // pose at most once, only when a ray actually reaches its collider.
    readonly Vector3 lamp;
    Vector3 trolley;
    Matrix4x4 gate;
    float slatsX;
    bool seenGate,seenCart,seenSlats;
    internal LampSilhouette(Vector3 source):this(){lamp=source;}

    // Shortest radial distance along the ray, clipped to a finite cylinder.
    // a is the axial component and b,c span its round cross-section.
    static bool Drum(float a,float b,float c,float u,float v,float w,float length,float radius,bool wheel=false){
        float t=-(b*v+c*w)/(v*v+w*w+.000001f);
        if(Mathf.Abs(u)<.0001f){
            if(Mathf.Abs(a)>length)return false;
            if(t<0)t=0;
        }else{
            float sign=u<0?-length:length;
            float enter=(-sign-a)/u,leave=(sign-a)/u;
            if(leave<0)return false;
            if(t>leave)t=leave;
            if(t<enter)t=enter;
            if(t<0)t=0;
        }
        float x=b+t*v,y=c+t*w,r2=x*x+y*y;
        if(r2>radius*radius)return false;
        if(!wheel||r2>=.506f*.506f||r2<=.212f*.212f)return true;
        // Three crossing pairs of spokes on the two flywheels.
        return Mathf.Abs(.362f*x-.932f*y)<.057f||Mathf.Abs(.988f*x-.153f*y)<.057f||
            Mathf.Abs(.626f*x+.780f*y)<.057f;
    }
    static bool EngineShadow(Vector3 q,Vector3 d){
        if(q.y<=.408f)return true;
        // Crank, round horizontal generator, finned barrel, elevated oil tank.
        float x=q.x+.126f,y=q.y-.878f;
        if(Drum(q.z,x,y,d.z,d.x,d.y,.457f,.381f)||
           Drum(q.x-1.926f,q.y-.688f,q.z+.04f,d.x,d.y,d.z,.432f,.362f)||
           Drum(q.x-.848f,q.y-.805f,q.z+.024f,d.x,d.y,d.z,.541f,.326f)||
           Drum(q.y-1.264f,q.x-.853f,q.z+.043f,d.y,d.x,d.z,.276f,.355f))return true;
        if(q.y<.812f&&q.x>-.572f&&q.x<1.167f)return true;
        if(q.y<1.158f&&q.x>1.727f&&q.x<2.137f)return true;
        return Drum(q.z-.522f,x,y,d.z,d.x,d.y,.079f,.622f,true)||
               Drum(q.z+.522f,x,y,d.z,d.x,d.y,.079f,.622f,true);
    }

    static bool OpenRailing(Vector3 q,out float filter){
        // The lower half is boarded. The upper rails are narrower than a
        // sample row. Apply a filtered penumbra at the receiver, so a small
        // change of head height cannot switch off a whole row of the beam.
        filter=0;
        if(q.y<.808f||q.z<.066f||q.z>1.503f)return false;
        if(q.z>1.362f&&q.y<1.206f)return false;
        if(Mathf.Abs(q.y-.116f-.736f*q.z)<.046f)return false;
        float edge=Mathf.Min(Mathf.Abs(q.y-.969f),Mathf.Abs(q.y-1.238f));
        filter=Mathf.Max(0,1-edge*9.84f)*.552f;
        return true;
    }
    static bool OpenLouvre(Vector3 q){
        if(q.y<1.492f||q.y>1.954f||Mathf.Abs(q.x)>.759f)return false;
        float pitch=(q.y-1.545f)/.154f;
        return Mathf.Abs(pitch-Mathf.Round(pitch))>.233f;
    }
    static bool OpenCart(Vector3 q,Vector3 d){
        if(q.y<.691f||q.x<-.363f&&q.y<1.12f)return false;
        if(q.x>.269f&&q.y<.824f)return false;
        return !Drum(q.y-.706f,q.x+.16f,q.z+.162f,d.y,d.x,d.z,.525f,.163f)&&
               !Drum(q.y-.565f,q.x+.16f,q.z-.163f,d.y,d.x,d.z,.411f,.16f);
    }

    internal float Depth(in RaycastHit hit){
        float length=hit.distance;
        if(length>11.6f||length<.003f||Yard.Underground)return length;
        #if ACRE_QA
        if(Bypass)return length;
        #endif
        // EntityId is available directly on the hit. Avoid a native lookup
        // of the Collider on every ray through ordinary walls and floors.
        Vector3 p=hit.point;
        if(p.y>2.251f||p.y<.397f)return length;
        var id=hit.colliderEntityId;
        Vector3 d;
        bool clear,cart=false;
        float filter=0;
        if(p.x<0){
            if(p.z> -18.215f)return length;
            if(id.Equals(Cart.id)){
                if(!seenCart){trolley=Cart.pivot.position;seenCart=true;}
                d=(p-lamp)/length;
                clear=OpenCart(p-trolley,d);
                cart=true;
            }else if(id.Equals(Bed.id)||id.Equals(Wheel.id)||id.Equals(Hopper.id)){
                d=(p-lamp)/length;
                clear=!EngineShadow(p-Engine,d);
            }else return length;
        }else if(id.Equals(Railing.id)){
            if(!seenGate){gate=Railing.pivot.worldToLocalMatrix;seenGate=true;}
            clear=OpenRailing(gate.MultiplyPoint3x4(p),out filter);
            d=(p-lamp)/length;
        }else if(id.Equals(Vent.id)){
            if(!seenSlats){slatsX=Vent.pivot.position.x;seenSlats=true;}
            clear=OpenLouvre(new Vector3(p.x-slatsX,p.y,0));
            d=(p-lamp)/length;
        }else return length;
        #if ACRE_QA
        Examined++;
        #endif
        if(!clear)return length;
        #if ACRE_QA
        Passed++;
        #endif
        // The unoccupied strip immediately behind the trolley ends at the
        // continuous south cladding. Its inside face is at -21.8 + .165/2.
        if(cart&&d.z<-.14f){
            float t=(-21.7175f-p.z)/d.z;
            float x=p.x+t*d.x,y=p.y+t*d.y;
            if(x> -16.68f&&x< -13.671f&&y>.172f&&y<2.63f)return length+t;
        }
        #if ACRE_QA
        Extra++;
        #endif
        // Resume just inside this one solid. The physics query therefore
        // skips it, but a wall or prop beyond still casts its own shadow.
        const float epsilon=.009f;
        return Physics.Raycast(p+epsilon*d,d,out var beyond,39-length-epsilon,Walls,QueryTriggerInteraction.Ignore)?
            length+Mathf.Max(0,epsilon+beyond.distance-filter):39;
    }
}
}
