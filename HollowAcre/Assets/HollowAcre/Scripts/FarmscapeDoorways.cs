using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // Printed enamel on a folded dark return. The print is part of the scene's
    // regular lighting batch, with a little retroreflection for night legibility.
    static void EnamelNotice(Yard y,Print style,Vector3 centre,float yaw,float width,float height,
                       string backing,float roll=0,float fill=.184f,string tint="f0e8d2"){
        var q=Quaternion.Euler(0,yaw,roll);
        var u=q*X;var v=q*Y;var f=-(q*Z);
        y.BoxQ(centre,P(width,height,.049f),q,backing,0,false,.781f,.566f,step:2.9f);
        var face=centre+f*.028f;
        y.Stamp(style,face,u*(width-.015f),v*(height-.016f),tint,fill);
        if(width>=1.33f){
            y.Facet(face-u*width*.5f+v*height*.465f,face-u*width*.5f+v*height*.496f,
                    face+u*width*.5f+v*height*.496f,face+u*width*.5f+v*height*.46f,"69513d",3,.94f,.49f);
        }
    }
    static void ServiceThreshold(Yard y,Vector3 origin,int side){
        bool pump=side<0;
        var wall=origin-X*side*5.3f;
        var outwards=-side*X;
        var u=-side*Z;
        Vector3 A(float x,float h,float z)=>wall+u*x+Y*h+outwards*z;
        const string rust="7e4d37",tin="797862",head="867a5e",iron="43453c",rubber="26261e";
        // Outside apron slopes down to the yard. Each repair has a cut corner,
        // a recessed joint and steel nosing. It is flush with the walkable floor.
        for(int j=0;j<3;j++){
            float a=-1.351f+j*.903f,b=a+.895f;
            float n=pump?.862f:.668f;
            float front=n+Mathf.Sin(j*1.9f)*.054f;
            float rear=-.183f;
            float h=.0108f+j*.0011f;
            var a0=A(a,h,rear);var a1=A(b,h,rear);
            var d0=A(a,-.007f,front);var d1=A(b,-.011f,front-.018f);
            string color=pump?(j==2?"998b70":j==1?"a39379":"88785f"):"908b79";
            y.Facet(a0,a1,d1,d0,color,pump?15:1,.86f,.798f,true,Y);
            y.Facet(d0,d1,d1-Y*.064f,d0-Y*.064f,"635847",1,.621f,.84f,true,outwards);
            if(j==2||j==0){
                var left=j==0?d0:d1;
                var right=j==0?d1:d0;
                var inward=j==0?a0:a1;
                y.Blade(left+Y*.003f,Vector3.Lerp(left,right,.194f)+Y*.003f,Vector3.Lerp(left,inward,.14f)+Y*.003f,"514536",true,Y);
            }
        }
        y.Box(A(0,.007f,.042f),P(.207f,.032f,2.764f),pump?"7a7059":"81796c",0,scale:.91f);
        for(int j=0;j<3;j++)y.Plane(A(0,.024f,-.031f+j*.069f),u*2.691f,outwards*.014f,j==2?head:iron);
        for(int j=0;j<9;j++){
            var p=A(-1.28f+j*.32f,.022f,.018f);
            y.Tube(p,p+Y*.005f,.014f,.012f,"7a6d54",-1,5);
        }
        for(int k=-1;k<=1;k+=2){
            var jamb=A(k*1.407f,1.442f,.231f);
            y.Box(jamb,P(.066f,2.874f,.187f),iron,3);
            y.Box(jamb+outwards*.042f+u*.067f*k,P(.042f,2.861f,.046f),tin,0);
            y.Box(jamb-u*.051f*k+outwards*.046f,P(.037f,2.819f,.031f),rust,0);
            var foot=A(k*1.419f,.155f,.249f);
            y.Box(foot,P(.143f,.331f,.239f),"4b4637",3);
            y.Box(foot+Y*.16f,P(.158f,.053f,.265f),head,0);
            y.Box(foot-Y*.128f+outwards*.033f,P(.211f,.043f,.291f),"777055",3);
            y.ShadePatch(foot,.289f,.243f,.629f);
            for(int j=0;j<4;j++){
                var pin=A(k*1.414f,.17f+j*.817f,j==0?.324f:.27f);
                y.Tube(pin,pin+outwards*.024f,.023f,.02f,j==0?rust:head,-1,6);
            }
        }
        if(pump){
            // Partially raised rolling door and exposed counterweight at the
            // right. Its drive chain hangs against the jamb, outside the aisle.
            var p=A(0,2.895f,-.223f);
            y.Tube(p-u*1.45f,p+u*1.45f,.205f,.205f,"59584b",4,13,false,.598f,1.72f);
            for(int k=-1;k<=1;k+=2){
                var end=p+u*k*1.413f;
                y.Tube(end-u*.044f,end+u*.044f,.216f,.213f,rust,3,11);
            }
            y.Box(A(0,2.879f,.115f),P(.158f,.288f,2.926f),tin,3);
            for(int j=0;j<4;j++){
                var a=A(0,2.971f-j*.076f,.203f);
                y.Box(a,P(.063f,.065f,2.81f),j==0?head:tin,0,scale:1.431f);
                y.Plane(a+outwards*.034f-Y*.021f,Y*.014f,u*2.806f,iron);
            }
            y.Box(A(0,2.683f,.21f),P(.102f,.046f,2.87f),rubber,3);
            y.Box(A(1.59f,2.768f,.256f),P(.214f,.317f,.331f),"746653",0);
            y.Tube(A(1.59f,2.777f,.361f),A(1.59f,2.777f,.426f),.134f,.121f,iron,3,10);
            y.Hose(new[]{A(1.519f,2.79f,.428f),A(1.544f,1.157f,.373f),A(1.569f,1.11f,.378f),
                A(1.628f,1.107f,.364f),A(1.662f,1.153f,.355f),A(1.683f,2.787f,.419f)},.009f,"494436",4);
            for(int j=0;j<17;j++){
                var link=A(1.526f+(j%2)*.003f,2.55f-j*.077f,.417f-j*.0025f);
                y.Plane(link,Y*.032f,u*.017f,j%2==0?head:tin);
            }
            y.Box(A(1.851f,1.133f,.157f),P(.099f,.236f,.159f),tin,3);
            for(int j=0;j<2;j++)y.Tube(A(1.851f,1.177f-j*.091f,.205f),A(1.851f,1.177f-j*.091f,.231f),
                .029f,.028f,j==1?"8a3726":"3d5145",0,8);
            y.Stamp(Print.Live,A(-2.298f,1.322f,.47f),u*.393f,Y*.162f,"e8debb",.138f);
            y.Box(A(-2.297f,1.313f,.425f),P(.081f,.21f,.417f),"64533f",0);
            // An old boot print breaks at the leading edge of the repair.
            var footprint=Quaternion.AngleAxis(16,Y);
            y.Brush(Leaf.Boot,A(-.743f,.008f,.377f),footprint*u*.281f,-outwards*.443f+Y*.008f,"a18d72",0,0,Y);
        }else{
            // A pair of old dairy sliders, latched back against the side walls.
            y.Box(A(0,2.943f,.278f),P(.179f,.159f,6.038f),iron,0);
            y.Box(A(0,3.014f,.339f),P(.241f,.047f,6.071f),tin,3);
            for(int k=-1;k<=1;k+=2){
                var c=A(k*2.163f,1.415f,.273f);
                y.Box(c,P(.106f,2.746f,1.312f),k==-1?"72776a":"656f62",3,scale:.374f,turn:1);
                for(int i=-1;i<=1;i+=2){
                    y.Box(c+u*.62f*i+outwards*.055f,P(.062f,2.681f,.077f),head,3);
                    var pin=c+Y*1.433f+u*i*.471f;
                    y.Box(pin,P(.154f,.288f,.083f),iron,3);
                    y.Tube(pin+outwards*.081f,pin+outwards*.135f,.074f,.069f,rust,0,8);
                }
                for(int j=0;j<3;j++)y.Box(c+outwards*.062f+Y*(j-1)*1.209f,P(.067f,.12f,1.203f),tin,0);
                y.Box(c+outwards*.067f-Y*.893f,P(.065f,.498f,1.124f),"5b5442",4,scale:.719f);
                var handle=c-u*.441f*k+outwards*.118f-Y*.361f;
                y.Hose(new[]{handle+Y*.221f,handle+Y*.201f+outwards*.066f,
                    handle+outwards*.066f,handle-Y*.026f},.021f,"a29c83",6);
                if(k==1)y.Stamp(Print.Clean,c+outwards*.059f+Y*.554f,u*.61f,Y*.468f,"e9d9bc",.173f);
            }
            y.Box(A(0,.004f,-.478f),P(.341f,.012f,2.329f),"292923",3);
            for(int j=0;j<31;j++)y.Plane(A(-1.109f+.0739f*j,.012f,-.475f),u*.035f,outwards*.301f,"656455",0);
            y.Brush(Leaf.Feathers,A(.62f,.012f,-1.113f),u*.83f,outwards*.679f,"d2c6b2",0,0,Y);
        }
    }
}
}
