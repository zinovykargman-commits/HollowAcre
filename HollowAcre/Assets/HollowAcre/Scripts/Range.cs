using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;
namespace HollowAcre {
/// <summary>Personal practice rack in the armory. Ammunition and the score reset independently of field state.</summary>
public class Range {
    const float Depth=-83.165f,Radius=.295f;
    static readonly Vector3 Z=Vector3.forward,Y=Vector3.up,X=Vector3.right;
    readonly Transform[] pivot=new Transform[3],lamps=new Transform[3];
    readonly float[] angle=new float[3],velocity=new float[3],feedback=new float[3];
    readonly TextMesh panel;
    public int Hits {get;private set;}
    public int Total {get;private set;}
    public int Centers {get;private set;}
    public static Vector3 Position(int i)=>new Vector3((i-1)*1.394f,i==1?1.718f:1.293f,Depth);
    public static void Backstop(Yard y){
        var c=new Vector3(0,0,-83.616f);
        y.Box(c+Y*1.464f,new Vector3(5.21f,2.927f,.354f),"485657",10,true);
        y.Box(c+Y*1.51f+Z*.209f,new Vector3(4.99f,2.611f,.093f),"202724",11,false,1.6f);
        for(int j=-3;j<=3;j++){
            Vector3 p=c+X*(j*.698f);
            y.Box(p+Y*1.47f+Z*.253f,new Vector3(.025f,2.31f,.026f),"37413d");
            if(j%2!=0)y.Box(p+Y*1.45f+Z*.265f,new Vector3(.048f,2.27f,.039f),"5e6e6a",10);
        }
        for(int k=0;k<2;k++){
            var p=c+Y*(k==1?2.57f:.317f)+Z*.381f;
            y.Box(p,new Vector3(5.026f,.117f,.151f),"49595b",10);
            for(int j=-8;j<=8;j++)y.Box(p+X*.285f*j+Z*.08f,new Vector3(.128f,.116f,.008f),j%2==0?"bc853b":"37362e");
        }
        for(int j=0;j<3;j++){
            var a=Position(j);
            for(int k=-1;k<2;k+=2){
                float x=a.x+k*.14f;
                y.Rod(new Vector3(x,2.61f,Depth),new Vector3(x,a.y+.327f,Depth),.018f,"807d65",10);
                y.Box(new Vector3(x,a.y+.334f,Depth),new Vector3(.071f,.072f,.077f),"726c59",10);
            }
        }
        y.Box(c+Z*.377f+Y*2.79f,new Vector3(2.53f,.225f,.043f),"5f5d49",10);
        Label(y.root,"PRACTICE RANGE",c+Z*.413f+Y*2.793f,.121f,"b7af8c",true,yaw:180);
        for(int j=-1;j<=1;j+=2)y.Box(c+Z*.412f+Y*2.777f+X*(j*1.166f),new Vector3(.03f,.038f,.022f),"85826f",10);
        y.Box(c+Z*.343f+Y*.628f,new Vector3(3.71f,.316f,.1f),"141710",rough:1.12f);
        Label(y.root,"X      Reset and refill",c+Z*.413f+Y*.179f,.077f,"dfc391",true,yaw:180);
    }
    public Range(Transform root){
        for(int i=0;i<3;i++){
            Transform t=pivot[i]=Node("Practice steel "+i,root,Position(i)+Y*.337f);
            var o=-Y*.337f;
            void Disc(float d,float z,string color){
                var disk=Solid(t,"Plate",o+Z*z,new Vector3(d,.0064f,d),color,.33f,PrimitiveType.Cylinder);
                disk.localRotation=Quaternion.Euler(90,0,0);
            }
            Disc(.59f,0,"777d70");Disc(.564f,.009f,"e4e2d2");Disc(.398f,.017f,"1d2829");Disc(.184f,.024f,"f08739");
            var g=lamps[i]=Glow(t,o+Z*.05f,Vector2.one*.636f,Mint,.97f);
            g.localRotation=Quaternion.Euler(0,180,0);g.gameObject.SetActive(false);
        }
        panel=Label(root,"",new Vector3(0,.64f,-83.174f),.108f,"cdcd95",true,yaw:180);
        Refresh();
    }
    void Refresh()=>Change(panel,"HITS   "+Hits+" / "+Total+"         CENTER   "+Centers);
    public void Reset(){
        Hits=Total=Centers=0;
        for(int i=0;i<3;i++){
            angle[i]=feedback[i]=velocity[i]=0;pivot[i].localRotation=Quaternion.identity;
            lamps[i].gameObject.SetActive(false);
        }
        Refresh();
    }
    public Transform touched {get;private set;}
    public bool Trace(Vector3 start,Vector3 direction,float distance,out Vector3 impact){
        touched=null;impact=default;
        if(direction.z>=-.045f)return false;
        float q=(Depth-start.z)/direction.z;
        Vector3 point=start+direction*q;
        if(q<0||q>distance+.28f||Mathf.Abs(point.x)>2.551f||point.y<.074f||point.y>2.95f)return false;
        Total++;
        for(int i=0;i<3;i++){
            var f=pivot[i].forward;
            float dot=Vector3.Dot(direction,f);
            if(dot>-.025f)continue;
            float t=Vector3.Dot(pivot[i].position-start,f)/dot;
            if(t<0||t>distance+.01f)continue;
            var hit=start+t*direction;
            float radius=Vector3.Distance(hit,pivot[i].TransformPoint(-Y*.337f));
            if(radius>Radius)continue;
            Hits++;if(radius<.092f)Centers++;
            touched=pivot[i];impact=hit;
            velocity[i]=Mathf.Clamp(velocity[i]+87+43*(1-radius/Radius),-135,156);
            feedback[i]=.173f;lamps[i].gameObject.SetActive(true);Refresh();return true;
        }
        Refresh();return false;
    }
    public void Tick(float dt) {
        for(int i=0;i<3;i++){
            if(feedback[i]>0&&(feedback[i]-=dt)<=0)lamps[i].gameObject.SetActive(false);
            if(Mathf.Abs(angle[i])+Mathf.Abs(velocity[i])<.005f)continue;
            float h=dt*.5f;
            for(int j=0;j<2;j++){
                velocity[i]-=angle[i]*84*h;
                velocity[i]*=Mathf.Exp(-h*3.611f);angle[i]+=velocity[i]*h;
            }
            pivot[i].localRotation=Quaternion.Euler(angle[i],0,0);
        }
    }
}
}
