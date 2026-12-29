using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class LowWater {
    partial void LineService(){
        yard.Subgroup(8);RagScreen();
        yard.Subgroup(9);Bypass();
        yard.Subgroup(30);FlowRegulator();
        yard.Subgroup(10);Transformer();
        yard.Subgroup(11);Switchgear();
        yard.Subgroup(0);
        NorthRooms();FrontRooms();FieldNotes();
    }
    partial void NorthRooms();
    partial void FrontRooms();
    partial void FieldNotes();

    // A section of handrail has the original chipped yellow enamel only on its
    // top tube. The feet and midrail have been replaced in galvanised steel.
    void Guard(Vector3 a,Vector3 b,float height=1.023f,int posts=3,bool solid=true){
        Vector3 u=(b-a).normalized;
        for(int k=0;k<posts;k++){
            var leg=Vector3.Lerp(a,b,k/(float)(posts-1));
            Run(leg,leg+Y*height,.038f,k==posts-1?Oxide:Bare,false,7);
            Ferrule(leg+Y*.041f,Y,.088f,.082f,Ferro,7);
        }
        Run(a+Y*height-u*.048f,b+Y*height+u*.048f,.044f,Ochre,false,8);
        Run(a+Y*(height*.519f),b+Y*(height*.519f),.029f,Bare,false,6);
        if(solid)yard.Barrier((a+b)*.5f+Y*(height*.5f),P((a-b).magnitude+.064f,height,.091f),Frame(u),"Safety rail");
    }
    void Ladder(Vector3 foot,Vector3 u,float tall){
        Vector3 n=Normal(u);
        for(int s=-1;s<2;s+=2){
            var rail=foot+u*(s*.256f);
            Run(rail,rail+Y*tall,.042f,Ferro,false,8);
            Ferrule(rail+Y*(tall-.341f),Y,.731f,.044f,Ochre,7);
            for(int j=0;j<3;j++){
                var brace=rail+Y*(.181f+(tall-.492f)*j*.5f);
                Run(brace-n*.313f,brace,.031f,Oxide,false,6);
            }
        }
        for(float t=.25f;t<tall-.078f;t+=.278f){
            var p=foot+Y*t;
            Run(p-u*.256f,p+u*.256f,.023f,Bare,false,7);
        }
    }
    void Trough(Vector3 start,Vector3 end,float w){
        var u=(end-start).normalized;
        var f=Normal(u);
        var p=(start+end)*.5f;var l=(end-start).magnitude;
        yard.Plane(p+Y*.006f,u*l,f*w,"525344",Grate,1.162f,.387f);
        for(int s=-1;s<2;s+=2)yard.BoxQ(p+Y*.009f+f*(s*w*.5f),P(l,.018f,.057f),Frame(u),"907654",Wall);
        for(float t=.044f;t<l;t+=1.267f)yard.BoxQ(start+u*t+Y*.007f,P(.037f,.012f,w),Frame(u),Bare,Wall);
    }
    void Wheelcase(Vector3 p,Vector3 u,float r){
        var n=Normal(u);
        Ferrule(p,n,.109f,r,"605e4d",20);
        Ferrule(p+n*.054f,n,.061f,r*.824f,Midnight,17);
        for(int k=0;k<15;k++){
            float angle=2*PI*k/15;
            var d=(u*Cos(angle)+Y*Sin(angle));
            var q=Quaternion.LookRotation(d,n);
            yard.BoxQ(p+d*r,P(r*.18f,.097f,r*.224f),q,"817a63",Wall,false,1.132f,.331f);
            if(k%3==0)yard.Rod(p+n*.097f,p+n*.097f+d*r*.807f,r*.152f,"827454",Wall);
        }
        Ferrule(p+n*.114f,n,.124f,r*.334f,Ferro,10);
        Ferrule(p+n*.168f,n,.065f,r*.238f,Crown,6);
    }
    void RagScreen(){
        // Rotating intake strainer. The frame cantilevers over an open pit,
        // with the debris comb held up by a seized train of reduction gears.
        var basePt=P(-17.679f,0,4.031f);
        var axle=basePt+Y*1.37f;
        var concrete="887d67";
        yard.Box(basePt+Y*.112f,P(4.428f,.224f,3.727f),concrete,Crack,true);
        yard.Box(basePt+Y*.211f,P(4.223f,.107f,3.496f),"443f36",Grate);
        yard.Barrier(basePt+Y*1.295f,P(3.941f,2.138f,2.421f),0,"Intake drum");
        for(int k=-1;k<2;k+=2){
            Vector3 u=k*X;
            var side=basePt+u*1.808f;
            yard.Box(side+Y*.413f,P(.446f,.527f,3.526f),concrete,Wall);
            yard.Box(side+Y*.686f,P(.496f,.114f,3.492f),Bare,Wall);
            var a=side+Y*1.351f;
            yard.Box(a,P(.372f,.559f,.598f),IntakePaint,Wall);
            for(int j=-1;j<2;j+=2){
                var block=side+Y*.819f+Z*(j*1.313f);
                yard.Rod(block,a,.245f,IntakePaint,Wall,false,.296f);
                yard.Box(block,P(.429f,.223f,.43f),Ferro,Wall);
                Ferrule(block+Y*.121f,Y,.121f,.071f,Crown,6);
            }
            Ferrule(a,u,.581f,.237f,Bare,10);
            Ferrule(a+u*.258f,u,.111f,.197f,Midnight,9);
            Ferrule(axle+u*1.451f,u,.163f,1.283f,IntakePaint,24);
            Ferrule(axle+u*1.543f,u,.067f,1.159f,"4a5245",23);
            for(int j=0;j<7;j++){
                var ray=Z*Cos(PI*2*j/7)+Y*Sin(PI*2*j/7);
                var start=axle+u*1.594f;
                yard.Rod(start,start+ray*1.197f,.121f,"748475",Wall,false,.074f);
            }
            var guard=side+Z*1.662f+Y*.702f;
            Guard(guard-Z*2.708f,guard,1.331f,3,false);
        }
        Run(axle-X*1.447f,axle+X*1.447f,1.16f,"383e31",false,28,.383f);
        for(int j=0;j<29;j++){
            float t=PI*2*j/29;
            var point=axle+(Y*Cos(t)+Z*Sin(t))*1.163f;
            yard.BoxQ(point,P(2.877f,.069f,.102f),Quaternion.AngleAxis(t*Rad2Deg,X),j%4==1?Oxide:"786d58",Wall,false,.718f,.367f);
        }
        for(int j=-5;j<=5;j++){
            var band=axle+X*(.268f*j);
            Run(band-X*.024f,band+X*.023f,1.222f,j%3==1?Oxide:Ferro,false,24,.355f);
        }
        var scraper=axle-Y*.322f-Z*1.242f;
        yard.BoxQ(scraper,P(3.257f,.463f,.113f),Quaternion.Euler(-21,0,0),"80603f",Wall);
        yard.Box(scraper-Y*.241f+Z*.096f,P(3.412f,.122f,.541f),"a18760",Wall);
        for(int k=0;k<12;k++)yard.Box(scraper+X*(.247f*k-1.351f)+Y*.265f,P(.064f,.201f,.053f),Bare,Wall);
        var drive=axle+X*2.213f;
        Wheelcase(drive,Z,.653f);
        Wheelcase(drive+Y*.468f+Z*.927f,Z,.361f);
        yard.Box(drive-X*.18f+Y*.648f+Z*.911f,P(.338f,.471f,.672f),Ferro,Wall);
        var tag=scraper-Z*.101f;
        Plaque(Gauge.Shut,tag,X,1.351f,.266f,.062f);
        var comb=basePt-Z*1.619f+Y*.219f;
        Guard(comb-X*1.99f,comb-X*.921f,.922f,2,false);
        Guard(comb+X*.897f,comb+X*1.968f,.922f,2,false);
        // Bags, fibre and webbing wound into the strainer rather than a pile
        // of random litter. Torn ends disappear around the rotating cylinder.
        for(int j=0;j<6;j++){
            var yaw=-.621f+.071f*j;
            var p=axle+X*(-1.264f+j*.311f)+Y*.322f-Z*1.202f;
            var upper=p+Y*(.359f+.213f*(j%3))+Z*(.161f+.094f*(j%3));
            var lower=p+Y*(-.716f+.137f*(j%3))-Z*.111f;
            var side=X*(.059f+j*.017f);
            yard.Facet(upper-side,upper+side,p+side*.415f,p-side,"66462e",Wall,.828f,.761f,true,-Z);
            yard.Blade(p-side,p+side*.4f,lower+X*yaw*.14f,j%2==0?"8e6747":"4c3025",true,-Z);
        }
        yard.Subgroup(47);
        var crown=P(-17.248f,3.701f,11.487f);
        yard.Box(crown,P(4.482f,1.097f,.458f),Ferro,Wall);
        Plaque(Gauge.Wet,crown-Z*.252f,X,4.173f,.974f,.083f);
        Trough(P(-20.433f,0,-8.97f),P(-20.433f,0,11.84f),.476f);
    }

    void Bypass(){
        // A corroded low-level bypass stands in front of the intake. The far
        // return manifold disappears through the pier to the canal outside.
        var p=P(-17.323f,1.063f,-4.021f);
        yard.Box(Flat(p)+Y*.157f,P(3.144f,.314f,1.104f),"8a7556",Wall,true);
        const float bend=.482f,r=.258f;
        Run(p-X*.621f,p+X*.617f,r,Oxide,false,13);
        for(int k=-1;k<2;k+=2){
            var d=k*X;
            var knee=p+d*1.093f;
            Sweep(knee,d,-Y,bend,r,Oxide,12);
            Run(knee-Y*.477f,Flat(knee)+Y*.284f,r,Oxide,false,12);
            Collar(knee-d*.631f,d,.274f,k<0?"926648":Ferro,6);
            Ferrule(Flat(knee)+Y*.345f,Y,.171f,.353f,Ferro,14);
        }
        yard.Barrier(p-Y*.313f,P(2.562f,1.026f,.589f));
        Ferrule(p,Y,.735f,.312f,"6b614d",12);
        Run(p+Y*.317f,p+Y*.741f,.096f,Bare,false,8);
        Wheel(p+Y*.824f,X,Z,.372f,"aa4e29");
        yard.Subgroup(17);
        var passage=P(-21.708f,1.988f,8.89f);
        Ferrule(passage,X,.374f,1.447f,"524f44",23);
        Ferrule(passage+X*.199f,X,.132f,1.278f,"151d1b",22);
        for(int j=-5;j<=5;j++){
            float z=j*.213f;
            var h=Sqrt(1.59f-z*z);
            var bar=passage+Z*z+X*.288f;
            Run(bar-Y*h,bar+Y*h,.038f,Bare,false,6);
        }
        var source=passage+X*2.077f;
        Run(passage+X*.271f,source-X*.577f,.381f,"7f7454",false,14);
        Sweep(source,X,-Y,.604f,.381f,"7f7454",14);
        Run(source-Y*.601f,Flat(source),.381f,"7f7454",true,14);
        Collar(source-Y*.719f,Y,.409f,Ferro,6);
        Collar(passage+X*.84f,X,.405f,Bare,6);
        yard.Barrier((passage+source)*.5f-Y*.104f,P(2.364f,.827f,.857f));
        Guard(P(-20.423f,0,7.747f),P(-18.657f,0,7.747f),1.083f,2);
        for(int s=-1;s<2;s+=2){
            yard.Subgroup(47);
            var point=P(-19.636f+.401f*s,3.436f,-9.921f);
            Run(point,point+Z*21.844f,s<0?.113f:.174f,s<0?Ochre:"754b33",false,9);
            foreach(float z in new[]{-7.11f,-.436f,7.187f}){
                var strap=P(point.x,point.y,z);
                Ferrule(strap,Z,.109f,s<0?.141f:.207f,Bare,10);
                Run(strap+Y*.133f,strap+Y*.993f,.023f,Midnight,false,5);
            }
        }
    }

    void FlowRegulator(){
        var wall=P(-9.329f,1.33f,1.817f);
        for(int k=-1;k<2;k+=2){
            var post=wall+Z*(k*1.191f);
            yard.Box(post,P(.256f,2.513f,.185f),"73755d",Wall);
            for(int j=0;j<3;j++){
                var shoe=post+Y*(j*.962f-.918f);
                yard.Box(shoe,P(.364f,.104f,.298f),Ferro,Wall);
            }
        }
        yard.Box(wall+X*.095f,P(.096f,2.571f,2.456f),"605946",Sheet);
        for(int j=0;j<3;j++){
            var pipe=wall-X*.326f+Z*(.664f*(j-1));
            Run(Flat(pipe),pipe+Y*3.121f,j==1?.198f:.118f,j==1?IntakePaint:"866548",false,9);
            Collar(pipe-Y*.341f,Y,j==1?.211f:.131f,Bare);
            if(j!=1){
                Ferrule(pipe+Y*.292f,Y,.407f,.184f,Ferro,10);
                Run(pipe+Y*.294f,pipe-X*.292f+Y*.294f,.045f,Bare,false,6);
                Wheel(pipe-X*.293f+Y*.295f,-Z,Y,.186f,j==0?"be6434":Ochre,4);
            }else{
                Run(pipe+Y*.239f,pipe+Y*.239f-X*.234f,.069f,Bare,false,6);
                GaugeCase(pipe+Y*.239f-X*.336f,-Z,.196f,false,.611f);
            }
        }
        yard.Barrier(wall-X*.177f,P(.477f,2.571f,2.531f));
        var side=wall-Z*1.891f-X*.15f;
        Ladder(Flat(side),-Z,3.846f);
    }

    void Bushing(Vector3 p,float size){
        // Conical porcelain sheds, wider on the drip edge and dark in the throat.
        Run(p,p+Y*.778f*size,.063f*size,"917653",false,8);
        int count=4;
        for(int i=0;i<count;i++){
            Vector3 mid=p+Y*((i*.12f+.098f)*size);
            yard.Tube(mid,mid+Y*.084f*size,.149f*size,.072f*size,"ae9f7f",Wall,10,false,.247f);
        }
        Ferrule(p+Y*.623f*size,Y,.133f*size,.072f*size,Bare,6);
        Ferrule(p+Y*.757f*size,Y,.087f*size,.083f*size,Crown,6);
    }
    void Transformer(){
        var basePt=P(17.621f,0,-2.614f);
        var tank=basePt+Y*1.175f;
        const string paint="576a61",top="7e927f";
        yard.Box(basePt+Y*.174f,P(3.927f,.349f,3.914f),"8b897e",Wall,true);
        yard.Box(tank,P(2.001f,1.861f,2.636f),paint,Wall,true);
        yard.Box(tank+Y*.943f,P(2.274f,.164f,2.791f),top,Wall);
        yard.Box(tank+Y*.931f,P(2.337f,.059f,2.844f),Tar,Wall);
        for(int s=-1;s<2;s+=2){
            Vector3 side=X*s;
            var wing=tank+side*1.413f;
            yard.Barrier(wing,P(.85f,1.544f,2.637f));
            for(int j=0;j<12;j++){
                var p=wing+Z*(-1.184f+.213f*j);
                yard.Box(p,P(.892f,1.417f,.092f),j%3==0?"5b6b62":"626e61",Wall,false,.744f,.457f);
                yard.Box(p+side*.442f,P(.051f,1.406f,.067f),top,Wall);
            }
            for(int a=-1;a<2;a+=2){
                var cooler=wing+Y*(a*.698f);
                Run(cooler-Z*1.257f,cooler+Z*1.267f,.118f,Ferro,false,8);
                for(int j=-1;j<2;j+=2){
                    var line=cooler+Z*(1.127f*j);
                    Run(line-side*.42f,line+side*.098f,.094f,top,false,8);
                    Ferrule(line-side*.282f,X,.087f,.131f,Oxide,7);
                }
            }
            for(int k=-1;k<2;k+=2){
                var corner=basePt+side*.966f+Z*(k*1.241f)+Y*2.244f;
                yard.Hoop(corner,X*.108f,Y*.118f,.029f,Oxide,10,5,0,0,180f);
                Ferrule(corner-Y*.046f,Y,.181f,.109f,Tar,7);
            }
        }
        for(int j=0;j<3;j++){
            var pad=basePt+P((j-1)*.699f,2.21f,-.478f);
            Ferrule(pad,Y,.226f,.175f,Tar,10);
            Bushing(pad+Y*.082f,1.235f);
            var wire=pad+Y*1.024f;
            var high=wire+Z*.352f+Y*.703f;
            yard.Hose(new[]{wire,wire+Y*.389f,high-Z*.259f-Y*.09f,high,high+Z*.608f,high+Z*1.084f-Y*.269f,high+Z*1.153f-Y*.589f},
                .037f,j==2?"8f6542":Midnight,6,0,.534f);
            var connection=high+Z*1.14f-Y*.589f;
            Ferrule(connection,Y,.168f,.098f,Bare,6);
            Run(connection,P(connection.x,4.654f,connection.z),.046f,Tar,false,6);
        }
        var bus=tank+P(0,1.657f,.691f);
        Ferrule(bus,X,2.637f,.354f,"717862",15);
        for(int k=-1;k<2;k+=2){
            var end=bus+X*(k*1.288f);
            Ferrule(end,X,.116f,.393f,Ferro,15);
            var foot=bus+X*(k*.813f);
            yard.Box(foot-Y*.446f,P(.139f,.44f,.329f),Bare,Wall);
        }
        var panel=tank-Z*1.373f;
        Plaque(Gauge.Volts,panel,X,1.441f,.414f,.088f);
        var lever=panel+P(-.223f,.53f,-.137f);
        Ferrule(lever,Z,.319f,.097f,Midnight,9);
        yard.Rod(lever-Z*.172f,lever-Z*.142f+X*.385f+Y*.156f,.081f,Bare,Wall);
        yard.Box(lever+X*.359f+P(0,.152f,-.214f),P(.132f,.081f,.204f),"ac3821",Wall);
        GaugeCase(panel+P(.569f,.533f,-.104f),X,.142f,true,.241f);
        var tag=lever+P(.287f,-.014f,-.292f);
        yard.Wire(lever+P(.343f,.161f,-.216f),tag+Y*.089f,.021f,.016f,Midnight,3);
        yard.GaugeStamp(Gauge.Hold,tag,X*.135f,Y*.218f,.09f);
        Guard(basePt+P(-1.89f,.356f,-1.885f),basePt+P(-.49f,.356f,-1.885f),1.02f,2,false);
        Guard(basePt+P(.49f,.356f,-1.885f),basePt+P(1.89f,.356f,-1.885f),1.02f,2,false);
        yard.Subgroup(48);
        var wall=P(20.721f,3.468f,-9.876f);
        for(int k=0;k<4;k++){
            var cable=wall-X*(k*.214f);
            yard.Wire(cable,cable+Z*5.851f,.428f+.054f*k,.066f,Tar,9);
            Run(cable+Z*5.834f,cable+Z*5.834f+Y*1.223f,.062f,Tar,false,6);
        }
        yard.Box(wall-X*.348f+Z*5.828f,P(1.276f,.274f,.462f),Ferro,Wall);
        Trough(P(17.618f,0,-9.671f),P(17.618f,0,11.79f),.533f);
    }
    void Cubicle(Vector3 foot,Vector3 u,float height,int variant){
        var n=Normal(u);
        var q=Frame(u);
        var front=foot+Y*(height*.5f);
        string skin=variant==0?"748578":variant==2?"77755e":"6a7466";
        yard.BoxQ(front-n*.361f,P(1.273f,height,.697f),q,skin,Wall,true,.61f,.64f);
        yard.BoxQ(front-n*.29f+Y*(height*.5f-.014f),P(1.323f,.111f,.831f),q,Ferro,Wall);
        yard.BoxQ(foot+Y*.119f-n*.302f,P(1.298f,.24f,.839f),q,Midnight,Wall);
        yard.Press(front+Y*.122f,u*1.221f,Y*(height-.411f),.027f,.024f,skin,"a7a48c");
        var door=front+Y*.104f+n*.028f;
        var rail=door+Y*(height*.5f-.555f);
        if(variant!=3){
            yard.BoxQ(rail,P(1.089f,.552f,.075f),q,Midnight,Wall);
            for(int j=0;j<3;j++){
                var pointer=rail+u*((j-1)*.343f)+n*.104f;
                if(variant==1||j==1)GaugeCase(pointer,u,.117f,j!=0,.148f+.189f*variant+.109f*j);
                else{
                    yard.BoxQ(pointer-n*.047f,P(.196f,.143f,.046f),q,Bare,Wall);
                    for(int k=-1;k<2;k+=2){
                        var light=pointer+u*(k*.047f);
                        yard.Tube(light-n*.046f,light,.033f,.032f,k<0?"5c291c":"b46e2e",-1,7,false,k<0?.74f:1.06f);
                    }
                }
            }
            var selector=door+u*.091f+Y*.063f;
            Ferrule(selector+n*.044f,n,.096f,.149f,Tar,10);
            yard.Rod(selector+n*.115f-Y*.062f,selector+n*.116f+Y*.113f+u*.083f,.076f,"aa5130",Wall);
        }else{
            var cabin=door+u*.052f;
            yard.BoxQ(cabin,P(.957f,1.469f,.071f),q,Midnight,Wall);
            for(int k=0;k<6;k++){
                var fuse=cabin+Y*(.581f-.219f*k)+n*.082f;
                Run(fuse-u*.364f,fuse+u*.369f,.052f,Bare,false,7);
                for(int j=-1;j<2;j+=2){
                    var block=fuse+u*(.287f*j);
                    yard.BoxQ(block,P(.086f,.164f,.153f),q,Oxide,Wall);
                }
            }
            var hinge=door-u*.601f;
            var leaf=Quaternion.AngleAxis(62,Y)*u;
            var panel=hinge+leaf*.598f;
            var outDir=Normal(leaf);
            yard.BoxQ(panel,P(1.192f,2.087f,.062f),Frame(leaf),skin,Wall,true);
            Plaque(Gauge.Volts,panel+outDir*.061f,leaf,.761f,.217f,.084f);
        }
        var lockPt=door-u*.501f;
        yard.BoxQ(lockPt,P(.057f,.294f,.111f),q,Bare,Wall);
        for(int j=0;j<5;j++){
            var louver=door+Y*(-height*.5f+.315f+.048f*j);
            yard.BoxQ(louver,P(.857f,.031f,.065f),q,"3b423c",Wall);
        }
        for(int s=-1;s<2;s+=2){
            var lead=foot+u*(s*.291f)+Y*height-n*.21f;
            Run(lead,lead+Y*(4.66f-height),.046f,variant==2?"937850":"43453a",false,7);
            Ferrule(lead+Y*.131f,Y,.176f,.077f,Ferro,7);
        }
    }
    void Switchgear(){
        // Feeder rack follows the beam line. The third cubicle was still open
        // when the operator left. Its lid is real geometry on a real hinge.
        for(int k=0;k<5;k++)Cubicle(P(9.978f,0,-2.786f+1.326f*k),Z,2.642f,k==2?3:k%3);
        yard.Subgroup(18);
        var p=P(10.788f,0,9.836f);
        yard.Box(p+Y*.323f,P(2.331f,.646f,1.416f),"697e74",Sheet,true);
        yard.Box(p+Y*.683f,P(2.416f,.123f,1.493f),Bare,Wall);
        var spool=p+P(0,1.244f,-.346f);
        for(int j=-1;j<2;j+=2){
            var wheel=spool+Z*(j*.362f);
            Ferrule(wheel,Z,.055f,.543f,"a8804f",18);
            Ferrule(wheel+Z*(j*.043f),Z,.067f,.144f,Tar,8);
        }
        Ferrule(spool,Z,.7f,.447f,Midnight,17);
        for(int k=0;k<4;k++)Ferrule(spool+Z*((k-1.51f)*.149f),Z,.039f,.462f,"3d413c",15);
        var trap=P(20.248f,.917f,9.754f);
        yard.Box(trap,P(1.741f,1.834f,1.88f),"65634d",Sheet,true);
        yard.Box(trap+Y*.948f,P(1.839f,.112f,1.964f),"8a8a68",Wall);
        Plaque(Gauge.Motor,trap-Z*.964f+Y*.42f,X,.387f,.248f);
        for(int k=0;k<3;k++){
            var cable=trap+P((k-1)*.438f,1.023f,0);
            Bushing(cable,1f);
            yard.Wire(cable+Y*.771f,cable-X*2.014f+Y*1.923f,.436f,.058f,Midnight,8);
            Run(cable-X*2.014f+Y*1.923f,cable-X*2.014f+Y*2.731f,.039f,Midnight,false,6);
        }
    }
}
}
