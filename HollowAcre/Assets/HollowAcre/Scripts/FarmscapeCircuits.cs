using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // Every lever moves downward to isolate the room. Keep the order in step
    // with the four switch bits shared by all players.
    static void FarmCircuits(Yard y){
        Isolator(y,P(-13.036f,1.216f,-.024f),-Z,3.17f,0);
        Isolator(y,P(13.037f,1.19f,-3.862f),Z,3.194f,1);
        Isolator(y,P(2.81f,1.255f,14.244f),-X,4.154f,2);
        Isolator(y,P(-13.756f,1.239f,-15.181f),-Z,3.34f,3);
    }
    static void Isolator(Yard y,Vector3 center,Vector3 u,float feed,int room){
        var n=Vector3.Cross(Y,u);
        var q=Quaternion.LookRotation(-n,Y);
        string metal=room==2?"72634e":"596252",ink="39382f",edge="888774";
        Vector3 F(float a,float h,float d)=>center+u*a+Y*h+n*d;
        void Plate(Vector3 p,float w,float h,float d,string c)=>y.BoxQ(p,P(w,h,d),q,c,0);
        // Galvanized pipe, two saddles, threaded nut and a cast-steel box.
        var elbow=F(.044f,.281f,-.082f);
        var cap=elbow+Y*(feed-elbow.y);
        y.Hose(new[]{elbow,cap-Y*.118f,cap-Y*.036f-n*.024f,cap-n*.077f,cap-n*.174f},.016f,edge,6,0);
        y.Tube(F(.044f,.213f,-.082f),elbow,.036f,.032f,ink,0,7);
        for(int k=0;k<2;k++){
            var saddle=Vector3.Lerp(elbow,cap,.19f+k*.556f);
            Plate(saddle-n*.021f,.087f,.033f,.061f,metal);
            y.Tube(saddle-Y*.018f,saddle+Y*.021f,.022f,.024f,edge,0,6);
        }
        Plate(center-n*.091f,.344f,.481f,.151f,metal);
        y.Press(F(0,0,-.016f),u*.36f,Y*.481f,.014f,.019f,room==3?"86754c":"868570",metal,0);
        y.Press(F(.009f,-.007f,.004f),u*.308f,Y*.414f,.008f,.007f,metal,ink,3);
        var hinge=F(0,-.037f,.041f);
        Plate(F(0,-.037f,.022f),.173f,.25f,.025f,ink);
        y.Tube(hinge-u*.087f,hinge+u*.087f,.041f,.041f,"414039",0,9);
        for(int k=-1;k<=1;k+=2){
            for(int j=-1;j<=1;j+=2){
                var b=F(k*.151f,.213f*j,.003f);
                y.Tube(b,b+n*.01f,.012f,.012f,"726553",0,6);
            }
            Plate(F(.124f*k,-.034f,.018f),.018f,.134f,.022f,"655744");
            Plate(F(.124f*k,-.009f,.034f),.014f,.021f,.011f,"d3c294");
        }
        y.Stamp(Print.HighVoltage,F(0,.141f,.014f),u*.174f,Y*.07f,"dbba80",.108f);
        y.ShadePatch(center,.276f,.305f,.321f);
        var grip=hinge+n*.128f+Y*.103f;
        y.Mechanism("Disconnect","breaker",hinge,grip,Vector3.zero,Quaternion.AngleAxis(-84,u),.212f,part=>{
            for(int k=-1;k<=1;k+=2){
                var pin=hinge+u*k*.053f;
                var end=grip+u*k*.058f;
                part.Rod(pin,end,.027f,"826340",0,depth:.036f);
                part.Tube(pin+n*.024f,pin+n*.047f,.019f,.017f,"b69a6a",0,7);
            }
            Casting(part,grip,u,"b85630",0,9,-.098f,.009f,-.096f,.025f,-.082f,.032f,
                -.068f,.03f,-.047f,.028f,.046f,.028f,.077f,.032f,.09f,.027f,.097f,.011f);
        });
    }
    static void RestlessStock(Yard y){
        // Partial stall gate. There is a shoulder-width entrance beside the
        // closed gate and over two metres clear when it is folded inward.
        var hinge=P(4.116f,.04f,21.207f);
        var handle=hinge+P(-.106f,1.102f,1.486f);
        for(int j=0;j<2;j++){
            var pin=hinge+Y*(.315f+.859f*j);
            y.Box(pin+P(.047f,0,-.117f),P(.095f,.106f,.164f),"574936",0);
            y.Tube(pin-Y*.091f,pin+Y*.102f,.043f,.043f,"6f5d41",0,7);
        }
        y.Mechanism("Stall latch","wireGate",hinge,handle,Vector3.zero,Quaternion.AngleAxis(86,Y),.786f,part=>{
            Vector3 A(float a,float h,float d)=>hinge+P(a,h,d);
            LampSilhouette.Railing.Bind(part.Barrier(A(0,.69f,.794f),P(.084f,1.24f,1.599f)));
            for(int k=0;k<2;k++){
                var pin=A(0,.106f,k*1.56f);
                part.Tube(pin,pin+Y*1.202f,.036f,.037f,"6c6047",0,7);
                part.Tube(pin+Y*1.192f,pin+Y*1.231f,.044f,.033f,"9b865e",0,7);
            }
            for(int j=0;j<5;j++){
                var p=A(0,.162f+j*.269f,0);
                part.Tube(p,p+Z*1.561f,.033f,.032f,j==4?"96754d":"6f6042",0,7,capped:false);
            }
            part.Hose(new[]{A(.019f,.195f,.034f),A(.02f,.207f,.124f),A(.021f,1.169f,1.431f),
                A(.019f,1.193f,1.549f)},.025f,"746048",6,0);
            for(int j=0;j<3;j++){
                var p=A(-.023f,.316f+.189f*j,.784f);
                part.BoxQ(p,P(.052f,.169f,1.489f),Quaternion.Euler(j-1,0,0),j==2?"786449":"81684a",2,step:1.66f);
                for(int k=-1;k<=1;k+=2)part.Plane(p-X*.028f+Z*.658f*k,Z*.031f,Y*.034f,"463926");
            }
            part.Box(A(-.033f,1.095f,1.478f),P(.063f,.169f,.187f),"5a493b",0);
            part.Hose(new[]{handle+P(.055f,.088f,0),handle+P(.007f,.074f,0),
                handle-P(0,.087f,0),handle+P(.057f,-.103f,0)},.021f,"bda06a",7,0);
        });
        // Old apron and harness lines soften the sightline without closing the
        // exit to the aisle. The ribbed leather is hung from the timber above.
        var pin0=P(6.762f,2.885f,19.227f);
        y.Box(pin0+Y*.055f,P(.204f,.153f,.244f),"4c4133",0);
        y.Suspended("Hanging tack",pin0,P(.7f,0,.44f),4.11f,1.59f,part=>{
            var ring=pin0+P(-.079f,-1.451f,.081f);
            part.Hose(new[]{pin0,pin0-Y*.131f,ring+Y*.027f,ring-X*.089f-Y*.179f,ring-Y*.233f,
                ring+X*.076f-Y*.169f,ring+Y*.033f},.019f,"695035",6,2);
            part.Hoop(ring,X*.084f,Y*.079f,.017f,"8b744d",11,5);
            part.Hose(new[]{pin0+Z*.05f,pin0-Z*.071f-Y*.162f,ring-P(.237f,.39f,.206f),
                ring-P(.211f,.471f,.228f),ring-P(.08f,.502f,.117f),ring-P(.014f,.091f,0)},.028f,"4c3523",6,2);
        });
    }
}
}
