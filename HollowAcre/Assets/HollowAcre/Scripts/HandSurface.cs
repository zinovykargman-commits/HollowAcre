using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Operation {
    // Keep raw tracking in Pilot. Contacts displace only a free visual glove,
    // then IK solves to that wrist and the resulting pose goes to the squad.
    readonly Vector3[] touches=new Vector3[6],braced=new Vector3[2];
    readonly Collider[] nearby=new Collider[12];
    readonly bool[] leaning=new bool[2];
    Vector3 ResolveFree(int side,Transform hand,Glove glove,float dt){
        var palm=side==0?pilot.l:pilot.r;
        if(!palm.tracked||!pilot.live||pilot.measuring||menu.Visible||world.Complete||
            world.phase==Phase.Briefing||gun.inHand&&(palm==gun.primary||gun.handling)){
            leaning[side]=false;braced[side]=Vector3.zero;return Vector3.zero;
        }
        var pos=hand.position;
        var shift=Vector3.zero;
        int found=Physics.OverlapSphereNonAlloc(pos,.185f,nearby,Walls,QueryTriggerInteraction.Ignore);
        int box=-1;
        if(world.Field){
            for(int j=0;j<9;j++)if((pos-EquipmentPad(j)).sqrMagnitude<.080f){box=j;break;}
        }
        bool floor=pos.y<.21f;
        if(box>=0||found>0||floor){
            touches[0]=pos;
            for(int i=0;i<5;i++)touches[i+1]=glove.Tip(i);
            if(box>=0){
                var origin=EquipmentPad(box);
                var n=box==4?Vector3.right:box==3?Vector3.back:Vector3.up;
                float depth=Vector3.Dot(pos-origin,n);
                var radial=pos-origin-depth*n;
                if(depth>-.106f&&radial.sqrMagnitude<.056f){
                    float press=box<=3?scene.Deflection(box):0;
                    float resolve=0;
                    for(int i=0;i<6;i++){
                        var diff=touches[i]-origin;
                        float gap=Vector3.Dot(diff,n);
                        float radius=(diff-n*gap).magnitude;
                        float over=(i==0?.032f:.007f)-gap-press;
                        resolve=Max(resolve,over*InverseLerp(.19f,.135f,radius));
                    }
                    shift=n*resolve;
                }
            }else{
                for(int j=0;j<found;j++){
                    if(!(nearby[j] is BoxCollider solid)||!solid.enabled)continue;
                    Transform basis=solid.transform;
                    var bounds=solid.size*.5f;
                    var at=basis.InverseTransformPoint(pos+shift)-solid.center;
                    // The nearest face at the start of contact is the support plane.
                    var dist=new Vector3(Abs(at.x),Abs(at.y),Abs(at.z))-bounds;
                    int axis=dist.x>dist.z?0:2;if(dist.y>dist[axis])axis=1;
                    int x=(axis+1)%3,z=(axis+2)%3;
                    float sign=Sign(at[axis]);
                    if(dist[axis]<-.113f||dist[axis]>.157f)continue;
                    float correction=0;
                    for(int k=0;k<6;k++){
                        var here=basis.InverseTransformPoint(touches[k]+shift)-solid.center;
                        float r=k==0?.035f:.007f;
                        if(Abs(here[x])>bounds[x]+r||Abs(here[z])>bounds[z]+r)continue;
                        correction=Max(correction,bounds[axis]+r-here[axis]*sign);
                    }
                    var push=Vector3.zero;push[axis]=correction*sign;
                    shift+=basis.TransformVector(push);
                }
            }
            if(floor){
                float y=pos.z< -50?0:Yard.Grade(pos.x,pos.z);
                for(int i=0;i<6;i++)shift.y=Max(shift.y,y+(i==0?.036f:.0075f)-touches[i].y);
            }
        }
        if(world.deep&&world.phase==Phase.Field){
            for(int j=0;j<2;j++){
                var worker=this.shift[j];
                if(worker!=null&&(world.aided&(1<<j))==0&&(worker.Wound-pos).sqrMagnitude<.088f){
                    shift+=worker.Support(pos+shift,glove);
                }
            }
        }
        shift=Vector3.ClampMagnitude(shift,.148f);
        if(shift.sqrMagnitude>.000169f){
            if(!leaning[side])palm.Pulse(.104f,.026f);
            leaning[side]=true;
        }else if(shift.sqrMagnitude<.000012f)leaning[side]=false;
        var last=braced[side];
        if(shift.sqrMagnitude<last.sqrMagnitude&&Vector3.Dot(shift,last)>=0)
            shift=Vector3.Lerp(last,shift,Damp(58,dt));
        return braced[side]=shift.sqrMagnitude<.00000016f?Vector3.zero:shift;
    }
}
}
