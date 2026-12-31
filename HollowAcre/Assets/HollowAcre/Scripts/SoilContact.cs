using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
// Two short-lived sprays. The particles share a single surface and stay on
// the soil side of a threshold. Never tint or shake the player's view.
sealed class SoilContact {
    const int N=18;
    readonly Mesh dirt=new Mesh{name="Wet earth"};
    readonly MeshRenderer draw;
    readonly Vector3[] vertices=new Vector3[8*N],velocity=new Vector3[2*N],origin=new Vector3[2*N];
    readonly float[] age={1,1};
    readonly float[] life=new float[2*N],size=new float[2*N];
    int start;
    public SoilContact(Transform parent){
        draw=Draw(Node("Ground contact",parent),dirt,polish);
        var index=new int[2*N*12];
        var c=new Color32[vertices.Length];var normals=new Vector3[vertices.Length];
        var tri=new[]{0,2,1,0,1,3,1,2,3,2,0,3};
        for(int i=0;i<N*2;i++){
            for(int j=0;j<12;j++)index[i*12+j]=i*4+tri[j];
            for(int j=0;j<4;j++){
                c[i*4+j]=Ink(i%4==0?"827765":i%4==2?"504032":"302b24",i%4==0?.26f:.515f);
                normals[i*4+j]=(j==1?Vector3.left:j==2?Vector3.forward:Vector3.up);
            }
        }
        dirt.MarkDynamic();dirt.vertices=vertices;dirt.colors32=c;dirt.normals=normals;dirt.triangles=index;
        draw.enabled=false;
    }
    public void Scatter(Vector3 point,Vector3 dir,float speed){
        if(Plan.Building(point)!=0)return;
        int bank=start++%2;
        age[bank]=0;
        for(int j=bank*N;j<(bank+1)*N;j++){
            float a=j*2.399963f+start;
            Vector3 v=new Vector3(Sin(a),0,Cos(a));
            origin[j]=point+v*(.059f+.014f*(j%5));
            origin[j].y=Yard.Grade(origin[j].x,origin[j].z)+.022f;
            velocity[j]=(dir*.865f+v*(.68f+.119f*(j%7))+Vector3.up*(.93f+(j*13%11)*.135f))*speed;
            life[j]=.206f*velocity[j].y;
            size[j]=(.007f+.0029f*(j%5))*Sqrt(speed);
        }
    }
    public void Tick(float dt){
        if(age[0]>.71f&&age[1]>.71f){if(draw.enabled)draw.enabled=false;return;}
        age[0]+=dt;age[1]+=dt;
        for(int j=0;j<2*N;j++){
            int k=j*4;float t=age[j/N];
            if(t>=life[j]){
                vertices[k]=vertices[k+1]=vertices[k+2]=vertices[k+3]=origin[j];continue;
            }
            Vector3 p=origin[j]+velocity[j]*t-Vector3.up*(4.905f*t*t);
            float r=size[j]*Clamp01((life[j]-t)*12);
            var a=new Vector3(Cos(j+t*31),Sin(j+t*31),0)*r;
            var b=Vector3.Cross(a,Vector3.forward);
            vertices[k]=p+a*1.67f;vertices[k+1]=p-a+b;vertices[k+2]=p-a-b;vertices[k+3]=p+Vector3.forward*r;
        }
        draw.enabled=true;dirt.vertices=vertices;dirt.RecalculateBounds();
    }
    public void Reset(){age[0]=age[1]=1;draw.enabled=false;}
}
public partial class Operation {
    SoilContact soil;
    bool pushed;
    void GroundCue(int i,Creature b,Specimen f,bool changed){
        if(i==0){
            if(b.state!=BehaviourState.Breakout||changed)pushed=false;
            if(b.state==BehaviourState.Breakout&&!pushed&&f.PoseAge>=Creature.PushOff){
                pushed=true;
                if(f.PoseAge<Creature.PushOff+.18f){
                    var point=f.limbs[b.driveSide<0?1:0].ankle;
                    sound.Play("hoofDrive",point,.738f,.871f,25);
                    if((point-pilot.p.head).sqrMagnitude<225)
                        (soil??=new SoilContact(hostRoot)).Scatter(point,-f.root.forward,.858f);
                }
            }
        }
        if(b.state==BehaviourState.Falling&&f.GroundHit(out var p,out float speed)){
            float k=InverseLerp(1.48f,5.4f,speed);
            sound.Play("hoofDrive",p,(i==0?.724f:.276f)*(.58f+.42f*k),i==0?.653f:1.152f,22);
            sound.Play(Plan.Building(p)==0?"mudStep":"beastStep1",p,(i==0?.817f:.322f)*(.55f+.45f*k),i==0?.72f:1.26f,19);
            if((p-pilot.p.head).sqrMagnitude<196)
                (soil??=new SoilContact(hostRoot)).Scatter(p,Vector3.zero,(i==0?.638f:.331f)+.544f*k);
#if ACRE_QA
            Debug.Log($"HA_BODY_CONTACT at={b.age:F3} speed={speed:F2} position={p}");
#endif
        }
    }
}
}
