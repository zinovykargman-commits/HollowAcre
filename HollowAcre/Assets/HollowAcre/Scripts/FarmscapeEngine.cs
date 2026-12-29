using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // A stationary one-cylinder engine left belted to a generator. The tall
    // cylinder and flywheels interrupt vision through the southern half of the bay.
    static void ShedEngine(Yard y){
        const string japan="4d5949",trim="616a54",flat="35362f",iron="756c58",cast="776147";
        var origin=P(-18.588f,.005f,-18.952f);
        Vector3 A(float x,float h,float z)=>origin+P(x,h,z);
        LampSilhouette.Engine=origin;
        LampSilhouette.Bed.Bind(y.Barrier(A(.757f,.441f,0),P(3.367f,.881f,1.281f)));
        LampSilhouette.Wheel.Bind(y.Barrier(A(-.033f,1.066f,0),P(1.298f,.672f,1.198f)));
        LampSilhouette.Hopper.Bind(y.Barrier(A(.99f,1.22f,-.084f),P(.893f,.834f,.739f)));
        y.ShadePatch(origin+X*.673f,2.61f,1.284f,.871f);
        y.Box(A(.719f,.071f,0),P(3.412f,.133f,1.475f),"7b7969",1);
        y.Box(A(.714f,.139f,0),P(3.298f,.066f,1.342f),cast,0);
        for(int n=-1;n<=1;n+=2) {
            y.Box(A(.606f,.226f,.297f*n),P(3.217f,.164f,.178f),flat,0);
            for(int j=0;j<5;j++){
                var pin=A(-.739f+.705f*j,.171f,.562f*n);
                y.Tube(pin,pin+Y*.041f,.056f,.051f,"4e5045",0,6);
                y.Tube(pin+Y*.04f,pin+Y*.059f,.026f,.021f,trim,0,6);
            }
        }
        y.Box(A(.213f,.36f,0),P(1.774f,.179f,.838f),trim,3);
        y.Box(A(.179f,.571f,0),P(1.582f,.273f,.7f),japan,0);
        y.Box(A(.466f,.782f,-.032f),P(1.071f,.235f,.592f),trim,0);
        y.Tube(A(-.14f,.851f,-.448f),A(-.14f,.851f,.443f),.363f,.363f,japan,0,15);
        var axle=A(-.126f,.878f,0);
        y.Tube(axle-Z*.721f,axle+Z*.735f,.099f,.1f,iron,0,9);
        for(int s=-1;s<=1;s+=2){
            var hub=axle+Z*.522f*s;
            Casting(y,hub,Z,"704e34",0,20,-.068f,.535f,-.073f,.592f,-.047f,.621f,.048f,.621f,
                .071f,.593f,.071f,.533f,.057f,.516f,-.057f,.516f,-.068f,.535f);
            Casting(y,hub,Z,iron,0,11,-.102f,.072f,-.119f,.127f,-.079f,.161f,
                .071f,.164f,.114f,.141f,.119f,.086f);
            for(int j=0;j<6;j++){
                float a=j*1.04719755f+.37f;
                Vector3 d=X*Mathf.Cos(a)+Y*Mathf.Sin(a);
                var q=Vector3.Cross(Z,d);
                y.Hose(new[]{hub+d*.137f,hub+d*.226f-q*.026f,hub+d*.482f-q*.021f,hub+d*.548f},.046f,cast,5,0,.641f,.774f);
            }
            y.Tube(axle+Z*.64f*s,axle+Z*.701f*s,.093f,.084f,flat,0,6);
            y.Tube(axle+Z*.697f*s,axle+Z*.711f*s,.051f,.046f,"af8650",0,8);
            y.Hoop(hub+Z*.071f*s,X*.585f,Y*.585f,.009f,"8d805e",22,4);
        }
        // The tank has rolled rims, hammered brass cap and a dip tube. The
        // horizontal barrel below it has individual cooling fins.
        var head=A(.918f,.813f,-.019f);
        y.Tube(head-X*.383f,head+X*.459f,.264f,.279f,flat,0,11);
        for(int j=0;j<7;j++){
            var a=head+X*(j*.087f-.285f);
            y.Tube(a,a+X*.031f,.316f,.316f,j%3==1?"5f5d4b":"6e614b",0,10);
        }
        var hopper=A(.853f,.973f,-.043f);
        Casting(y,hopper,Y,japan,3,14,0,.212f,.09f,.288f,.136f,.311f,.447f,.341f,
            .49f,.351f,.518f,.331f,.541f,.319f,.558f,.101f);
        for(int j=0;j<2;j++){
            var p=hopper+Y*(j==0?.129f:.497f);
            y.Tube(p,p+Y*.026f,j==0?.324f:.36f,j==0?.324f:.36f,trim,0,14,capped:false);
        }
        y.Tube(hopper+Y*.526f,hopper+Y*.61f,.11f,.112f,"514533",0,10);
        y.Tube(hopper+Y*.602f,hopper+Y*.651f,.117f,.112f,"9c7642",0,10);
        y.Box(hopper+Y*.653f,P(.149f,.021f,.051f),"806539",0);
        var reading=A(.937f,1.302f,.369f);
        y.Tube(reading-Z*.171f,reading,.042f,.041f,iron,0,7);
        Gauge(y,reading,-X,Y,.106f,.147f,false);
        var selector=A(1.258f,.947f,.392f);
        y.Box(selector,P(.152f,.231f,.147f),japan,0);
        y.Hose(new[]{selector,selector+P(.079f,.088f,.146f),selector+P(.055f,.408f,.126f)},.022f,"908367",6,0);
        y.Tube(selector+P(.053f,.373f,.124f),selector+P(.05f,.468f,.114f),.053f,.047f,"935332",0,9);
        var coupling=A(1.39f,.677f,-.046f);
        y.Tube(coupling-X*.154f,coupling+X*.249f,.081f,.076f,iron,0,9);
        var dynamo=A(1.928f,.681f,-.04f);
        y.Box(dynamo-Y*.322f,P(.844f,.127f,.776f),trim,0);
        Casting(y,dynamo,X,trim,0,14,-.374f,.119f,-.349f,.234f,-.281f,.313f,-.21f,.337f,
            .278f,.331f,.391f,.272f,.413f,.222f,.435f,.069f);
        for(int j=0;j<11;j++){
            var q=Quaternion.AngleAxis(j*28f-54f,X);
            y.BoxQ(dynamo+q*Y*.343f,P(.463f,.053f,.026f),q,japan,0);
        }
        y.Hoop(dynamo+X*.379f,Y*.263f,Z*.263f,.022f,iron,14,5);
        y.Box(dynamo+Y*.391f,P(.411f,.183f,.388f),flat,0);
        y.Press(dynamo+Y*.397f+Z*.192f,-X*.398f,Y*.171f,.013f,.021f,trim,japan,0);
        y.Stamp(Print.HighVoltage,dynamo+Y*.407f+Z*.218f,-X*.164f,Y*.078f,"c9b475",.042f);
        y.Hose(new[]{dynamo+P(.079f,.432f,-.112f),dynamo+P(.084f,.426f,-.453f),
            A(2.081f,.735f,-.683f),A(2.163f,.263f,-.769f),A(2.274f,.087f,-.812f),
            A(2.43f,.026f,-.865f),A(3.134f,.028f,-.953f),A(3.779f,.027f,-.86f),
            A(4.416f,.042f,-.934f),A(4.858f,.171f,-1.109f),A(4.912f,1.832f,-1.127f)},.023f,"36342c",6,0);
        y.Box(A(4.916f,1.997f,-1.129f),P(.117f,.373f,.231f),"626951",0);
        // Routed exhaust from the cylinder to the fixed stack above the bay.
        y.Hose(new[]{A(.973f,.945f,-.211f),A(.971f,.951f,-.542f),A(.913f,1.065f,-.651f),
            A(.681f,1.177f,-.669f),A(.203f,1.253f,-.674f),A(-.036f,1.418f,-.675f),
            A(-.081f,1.579f,-.675f),A(-.081f,3.135f,-.675f)},.077f,"60523c",8,0);
        Casting(y,A(-.081f,1.919f,-.675f),Y,iron,0,10,0,.079f,.11f,.134f,.628f,.135f,.711f,.082f);
        y.Tube(A(-.081f,2.064f,-.675f),A(-.081f,2.103f,-.675f),.147f,.147f,flat,0,10);
        y.Stamp(Print.Guard,A(1.684f,.371f,.321f),-X*.264f,Y*.098f,"e5c38b",.046f);
        // Gravity oiler on a replenished boss. Its feed line clears the rotating
        // side of the wheel and runs back along the cooling-fin manifold.
        var glass=A(.374f,1.179f,.124f);
        y.Tube(glass-Y*.189f,glass+Y*.029f,.033f,.033f,cast,0,8);
        y.Tube(glass-Y*.016f,glass+Y*.03f,.077f,.074f,"906943",0,9);
        Casting(y,glass,Y,"795638",0,9,.027f,.052f,.048f,.055f,.118f,.059f,.153f,.049f);
        y.Tube(glass+Y*.141f,glass+Y*.169f,.063f,.062f,"a28249",0,9);
        y.Tube(glass+Y*.154f,glass+Y*.22f,.012f,.009f,iron,0,6);
        y.Box(glass+Y*.219f,P(.092f,.014f,.018f),cast,0);
        y.Hose(new[]{glass-Y*.076f,glass+P(.017f,-.078f,.142f),A(.421f,1.049f,.328f),
            A(.477f,.812f,.367f),A(.536f,.751f,.384f),A(.991f,.738f,.371f),
            A(1.104f,.711f,.342f),A(1.105f,.649f,.237f)},.014f,"8f5931",6,0);
        var crimp=A(.629f,.75f,.384f);
        y.Box(crimp-Z*.041f,P(.043f,.092f,.11f),japan,0);
        y.Tube(crimp+Z*.007f,crimp+Z*.034f,.017f,.014f,"978365",0,6);
        for(int j=0;j<3;j++){
            var lug=A(.532f+j*.202f,.506f,.363f);
            y.Tube(lug-Z*.031f,lug+Z*.016f,.034f,.033f,"70543e",0,6);
        }
        var couplingCover=A(1.418f,.712f,-.046f);
        y.Hoop(couplingCover,Y*.211f,Z*.211f,.017f,"836037",11,4,0,-99,201);
        for(int j=-1;j<=1;j+=2){
            var strut=couplingCover+Z*.207f*j;
            y.Rod(strut,strut-Y*.296f,.027f,cast,0);
            y.Box(strut-Y*.291f,P(.121f,.046f,.072f),flat,0);
        }
    }

    static void WeldingTrolley(Yard y){
        var basePt=P(-14.616f,.008f,-20.764f);
        var handle=basePt+P(-.412f,1.064f,.222f);
        y.Mechanism("Bottle cart","casters",basePt,handle,-X*1.486f,Quaternion.identity,1.153f,w=>{
            const string steel="7f7960",cast="4f5143",hose="2f3028";
            Vector3 L(float x,float h,float z)=>basePt+P(x,h,z);
            LampSilhouette.Cart.Bind(w.Barrier(L(0,.664f,0),P(.832f,1.307f,.61f)));
            w.Box(L(0,.186f,.013f),P(.908f,.088f,.71f),cast,0);
            for(int k=-1;k<=1;k+=2){
                for(int j=-1;j<=1;j+=2){
                    var axle=L(k*.318f,.086f,j*.287f);
                    w.Tube(axle-Z*.046f,axle+Z*.048f,.084f,.084f,"302e26",0,9);
                    w.Tube(axle-Z*.057f,axle+Z*.057f,.039f,.039f,steel,0,7);
                    w.Rod(axle+Z*.05f,axle+Y*.113f+Z*.05f,.034f,steel,0);
                }
                w.Rod(L(.318f,.229f,k*.289f),L(.318f,.811f,k*.289f),.051f,cast,0);
            }
            w.Rod(L(.324f,.786f,.302f),L(.324f,.786f,-.302f),.066f,"8c6540",0);
            for(int i=0;i<2;i++){
                var o=L(-.16f,.222f,i==1?.163f:-.162f);
                float h=i==0?.936f:.672f;
                var tone=i==0?"496052":"794430";
                Casting(w,o,Y,tone,3,11,.006f,.143f,.044f,.156f,h-.061f,.152f,h,.138f,
                    h+.054f,.097f,h+.069f,.045f,h+.089f,.038f);
                w.Tube(o+Y*(h-.168f),o+Y*(h-.107f),.157f,.155f,i==0?"bba06c":"8c7758",0,11,capped:false);
                w.Tube(o+Y*(h+.074f),o+Y*(h+.171f),.032f,.034f,"a27b42",0,7);
                var knob=o+Y*(h+.169f);
                w.Tube(knob,knob+Z*.089f,.028f,.027f,"956e40",0,7);
                w.Hoop(knob+Y*.034f,X*.052f,Z*.052f,.009f,steel,9,4);
                w.Hose(new[]{knob+Z*.087f,knob+X*.175f+Z*.08f,
                    L(.194f,.844f,-.012f),L(.318f,.769f,.053f),L(.386f,.536f,.137f),
                    L(.373f,.403f,.254f),L(.285f,.393f,.33f),L(.181f,.437f,.377f),L(.134f,.61f,.326f)},
                    .016f,i==0?"495d45":"683323",5,0);
            }
            for(int n=0;n<3;n++)w.Hoop(L(.159f,.545f,.337f+n*.027f),X*(.146f+n*.011f),Y*.211f,.015f,hose,11,5);
            w.Box(L(.171f,.432f,.042f),P(.289f,.405f,.529f),"775b3d",0);
            w.Box(L(.192f,.646f,.022f),P(.318f,.066f,.537f),steel,0);
            w.Hose(new[]{L(-.367f,.201f,-.283f),L(-.412f,.997f,-.283f),
                L(-.416f,1.067f,-.226f),L(-.412f,1.067f,.234f),
                L(-.41f,1.001f,.287f),L(-.366f,.224f,.287f)},.028f,steel,7,0);
            w.Tube(L(-.412f,1.067f,-.161f),L(-.412f,1.067f,.199f),.033f,.033f,"b08a54",0,8);
            w.Box(L(-.377f,.534f,.018f),P(.039f,.114f,.551f),cast,0);
            w.Wire(L(-.339f,.556f,.188f),L(.308f,.773f,.283f),.111f,.025f,"736447",8);
        });
    }
}
}
