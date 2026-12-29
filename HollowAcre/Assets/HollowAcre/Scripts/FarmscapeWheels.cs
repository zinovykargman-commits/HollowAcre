using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    enum Axle {Steer,Drive,Truck}
    [System.Diagnostics.Conditional("ACRE_QA")]
    static void WheelTracks(Yard y,Vector3 o,int s){
        for(int j=0;j<43;j++){
            float dist=.119f*j;
            var track=o+P(2.622f+dist,.01f,s*1.203f-.142f*Mathf.Sin(dist*1.19f));
            float ink=(1f-Mathf.Clamp01(dist*.167f))*(.52f+.268f*Mathf.Sin((j+s)*1.21f));
            if((j+s)%17==0)continue;
            for(int k=-1;k<=1;k+=2){
                float a=ink*(k==1?.849f:.736f);
                y.ShadePatch(track+Z*.081f*k,.047f,.121f,a,19f*k-2.8f*j/8);
            }
            y.ShadePatch(track,.482f,.228f,ink*.364f);
        }
    }
    // A continuous tyre carcass, bead and dish. The narrow front wheels have
    // integral guide ribs. Rear drive lugs bury their roots in the shoulder.
    static void WheelAssembly(Yard y,Vector3 hub,Quaternion turn,float r,float width,int sign,Axle kind){
        bool drive=kind==Axle.Drive,front=kind==Axle.Steer,truck=kind==Axle.Truck;
        int count=drive?24:front?20:Quest2?16:20;
        Vector3 lateral=turn*(Z*sign);
        float lean=Mathf.Abs(lateral.y);
        float depth=r*Mathf.Sqrt(1-lean*lean)+width*.241f*lean;
        hub.y=Yard.Grade(hub.x,hub.z)+depth-.008f;
        Vector4 Section(float s,float radius)=>new Vector4(s*width,r*radius,r*radius,0);
        Quaternion roll=turn*Quaternion.AngleAxis(90*sign,X);
        string tread=truck?"222622":drive?"2f2c25":"39362e";
        if(front){
            y.Loft(hub,roll,new[]{
                Section(-.359f,.464f),Section(-.488f,.576f),Section(-.51f,.771f),
                Section(-.414f,.887f),Section(-.332f,.907f),Section(-.315f,.959f),
                Section(-.223f,.964f),Section(-.175f,.905f),Section(-.068f,.936f),
                Section(-.049f,1f),Section(.052f,1f),Section(.07f,.933f),
                Section(.174f,.904f),Section(.214f,.963f),Section(.311f,.957f),
                Section(.331f,.91f),Section(.414f,.886f),Section(.501f,.773f),
                Section(.497f,.594f),Section(.399f,.492f),Section(.331f,.467f)
            },tread,-1,count,1,rough:.893f);
        }else{
            y.Loft(hub,roll,new[]{
                Section(-.366f,.473f),Section(-.471f,.571f),Section(-.507f,.757f),
                Section(-.436f,.878f),Section(-.341f,truck?.963f:.911f),
                Section(0,truck?.985f:.941f),Section(.347f,truck?.96f:.911f),
                Section(.435f,.887f),Section(.519f,.757f),Section(.493f,.599f),
                Section(.437f,.516f),Section(.361f,.479f)
            },tread,-1,count,1,rough:.89f);
        }
        // Cylinder under the bead closes the wheel back on the visible inside face.
        y.Tube(hub-lateral*width*.381f,hub+lateral*width*.332f,r*.518f,r*.49f,
            truck?"454938":"685842",3,count,false,.747f);
        var cap=hub+lateral*width*.353f;
        y.Loft(hub,roll,new[]{Section(.332f,.503f),Section(.488f,.559f),Section(.574f,.556f),
            Section(.573f,.518f),Section(.427f,.46f),Section(.36f,.326f),Section(.426f,.226f)
        },truck?"696c60":"b4a380",0,count,1,rough:.74f,scale:.993f);
        y.Tube(cap-lateral*.018f,cap+lateral*width*.101f,r*.36f,r*.262f,truck?"53594c":"8c7650",3,13);
        var centre=hub+lateral*.445f*width;
        y.Tube(centre,centre+lateral*.071f,r*.215f,r*.17f,truck?"3e4439":"754730",3,10);
        y.Tube(centre+lateral*.067f,centre+lateral*.09f,r*.126f,r*.142f,"605743",0,10);
        var radialRoot=hub+lateral*width*.434f;
        int nuts=truck?8:6;
        for(int i=0;i<nuts;i++){
            var angle=turn*Quaternion.Euler(0,0,i*360f/nuts);
            var bolt=radialRoot+angle*Y*r*.287f;
            y.Tube(bolt-lateral*.02f,bolt+lateral*.021f,.018f,.019f,i%3==1?"635a47":"484336",-1,5);
            var vent=hub+lateral*width*.402f+angle*Quaternion.Euler(0,0,180f/nuts)*Y*r*.393f;
            Vector3 u=angle*X*r*.048f,v=angle*Y*r*.038f;
            y.Facet(vent-u,vent+v,vent+u,vent-v,"2b2c25",-1,1,.891f,true,lateral);
        }
        // Heavy rear paddle lugs are moulded chevrons, with all four outer
        // sides terminating below the shell. Highway treads use shallower bars.
        if(!front){
            int n=drive?19:20;
            for(int j=0;j<n;j++){
                Quaternion spin=turn*Quaternion.Euler(0,0,j*360f/n);
                var main=spin*Y;var tangent=spin*X;var axle=spin*Z;
                int cols=drive?2:1;
                for(int k=0;k<cols;k++){
                    float s=k==1?-1:1;
                    var a=hub+main*(r*(drive?.987f:.993f))+axle*width*(drive?-.032f:-.372f)*s+tangent*r*(drive?.083f:.015f);
                    var b=hub+main*(r*(drive?.952f:.988f))+axle*width*(drive?.446f:.374f)*s-tangent*r*(drive?.129f:.024f);
                    var across=tangent*(drive?r*.055f:r*.047f);
                    Vector3 p=a-across,q=a+across,t=b+across*.846f,v=b-across*.846f;
                    var root=-main*(r*(drive?.106f:.054f));
                    string tone=drive?((j+k)%4==0?"4a4033":"39342b"):"2b2d27";
                    y.Facet(p,q,t,v,tone,-1,1,.913f,true,main);
                    y.Facet(p,p+root,v+root,v,"272720",-1,1,.93f,true,-tangent);
                    if(drive){
                        y.Facet(q,t,t+root,q+root,"302e27",-1,1,.941f,true,tangent);
                        y.Facet(t,v,v+root,t+root,tone,-1,1,.95f,true,axle*s);
                    }
                }
            }
        }
        float yaw=turn.eulerAngles.y;
        y.ShadePatch(hub,r*.847f,width*.954f,.842f,yaw);
        y.ShadePatch(hub,r*1.333f,width*1.351f,.531f,yaw);
    }
}
}
