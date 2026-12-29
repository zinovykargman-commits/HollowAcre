using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;

namespace HollowAcre {
public static partial class Site {
    // The original collision hull and extraction console are retained. A deeper,
    // open-backed body now reveals the recovery equipment behind the checkpoint.
    static void Truck(Yard y) {
        Vector3 o=P(-5.96f,0,-20.4f);
        Vector3 A(float x,float h,float z)=>o+P(x,h,z);
        y.Barrier(o+Y*.694f,P(6.424f,.421f,2.383f));
        y.Barrier(A(.89f,1.819f,0),P(4.017f,1.972f,2.582f));
        y.Barrier(A(-1.923f,1.268f,0),P(1.562f,.976f,2.449f));
        y.Barrier(A(-3.141f,1.162f,0),P(1.198f,.696f,2.274f));
        y.ShadePatch(A(-.08f,0,0),4.859f,1.896f,.84f);
        y.ShadePatch(A(1.07f,.04f,0),3.496f,1.796f,.791f);
        y.ShadePatch(A(-2.418f,0,0),1.987f,1.809f,.762f);
        const string paint="66705c",steel="6e705e",rubber="22241e",edge="747665",dark="353931";
        y.Box(A(-.233f,.67f,0),P(6.81f,.398f,1.811f),dark,3,step:2.15f);
        y.Box(A(.914f,.921f,0),P(4.026f,.097f,2.411f),steel,11,scale:1.84f,step:1.991f);
        y.Box(A(-1.053f,1.853f,0),P(.112f,1.91f,2.56f),paint,4);
        y.Box(A(.917f,2.783f,0),P(4.075f,.084f,2.631f),paint,0);
        // Chassis rails, the dropped axles and two folded fenders.
        for(int j=0;j<3;j++){
            float x=j==0?-2.52f:.783f+(j-1)*1.362f;
            y.Tube(A(x,.493f,-1.21f),A(x,.493f,1.21f),.136f,.141f,dark,0,7);
            y.Tube(A(x,.497f,-.241f),A(x,.497f,.241f),.224f,.197f,"494b42",0,8);
        }
        for(int s=-1;s<2;s+=2){
            y.Box(A(-.393f,.694f,.792f*s),P(6.612f,.307f,.171f),dark,0,step:2.18f);
            y.Box(A(.866f,1.849f,1.234f*s),P(4.036f,1.917f,.108f),paint,4,scale:.711f,step:1.72f);
            y.Box(A(.898f,1.539f,1.302f*s),P(4.023f,.073f,.041f),"837552",3,step:2.2f);
            for(int j=0;j<6;j++){
                var rib=A(-1.083f+j*.787f,1.844f,s*1.303f);
                y.Box(rib,P(.041f,1.928f,.061f),steel,3,step:1.634f);
                y.Box(rib+Y*.81f,P(.077f,.141f,.077f),dark,0);
            }
            for(int j=0;j<3;j++){
                float x=j==0?-2.52f:.783f+(j-1)*1.362f;
                WheelAssembly(y,A(x,.51f,1.195f*s),Quaternion.identity,.542f,.401f,s,Axle.Truck);
                var a=A(x,.86f,s*1.264f);
                if(j==0){
                    var arch=A(x,.498f,s*1.185f);
                    Vector3 Wing(float degrees)=>Quaternion.AngleAxis(degrees,Z)*Y;
                    for(int k=-4;k<4;k++){
                        Vector3 n=Wing(k*17),m=Wing((k+1)*17);
                        var p0=arch+n*.632f;
                        var p1=arch+m*.632f;
                        var lip=Z*(.307f*s);
                        y.Facet(p0+lip,p0-lip,p1-lip,p1+lip,edge,0,.79f,.614f,true,(m+n).normalized);
                        y.Facet(p0+lip,p1+lip,p1+lip-m*.069f,p0+lip-n*.069f,paint,0,.63f,.625f,true,Z*s);
                    }
                }else{
                    y.Box(a+Y*.267f,P(1.029f,.085f,.493f),edge,0);
                    for(int k=-1;k<=1;k+=2)
                        y.BoxQ(a+X*.531f*k+Y*.133f,P(.404f,.079f,.481f),Quaternion.Euler(0,0,-k*43),edge,0);
                }
                if(j==1)continue;
                y.Box(A(x+.611f,.526f,s*1.215f),P(.047f,.641f,.414f),rubber,3,scale:1.377f);
            }
            // Yellowed side marker lights, pressed reflectors, door hardware.
            y.Box(A(2.937f,1.778f,s*1.081f),P(.116f,2.106f,.252f),steel,0);
            y.Box(A(3.044f,1.151f,s*1.084f),P(.156f,.253f,.19f),dark,0);
            y.Box(A(3.132f,1.143f,s*1.084f),P(.041f,.153f,.142f),s==1?"e44b32":"76392d",rough:s==1?1.1f:.419f);
            y.Box(A(3.145f,1.257f,s*1.084f),P(.018f,.042f,.132f),"b08751",0);
            if(s==1)y.Halo(A(3.196f,1.146f,s*1.084f),.768f,"e72c1a",.465f);
            var door=A(3.61f,1.766f,s*1.403f);
            y.Box(door,P(1.394f,1.732f,.099f),"626d5b",3,true,.793f,yaw:s*-21);
            y.Box(A(3.63f,1.064f,s*1.403f),P(1.402f,.079f,.116f),"ba914e",0,yaw:s*-21);
            WheelTracks(y,o,s);
        }
        y.Box(A(3.436f,.841f,0),P(.793f,.154f,2.569f),Iron,10,true);
        y.Box(A(3.042f,2.762f,0),P(.201f,.113f,2.536f),"52584a",0);
        EnamelNotice(y,Print.Extraction,A(3.153f,2.706f,0),-90,1.488f,.339f,"3f5146",0,.337f);
        EnamelNotice(y,Print.Recovery,A(.933f,1.965f,1.361f),180,1.764f,.439f,"41453b",0,.166f);
        y.Box(A(3.714f,1.281f,0),P(.382f,.529f,.418f),"424d48",10);
        y.Box(A(3.918f,1.333f,0),P(.046f,.164f,.163f),Mint,rough:1.1f);
        TruckCab(y,o);
        RecoveryBay(y,o);
    }
    static void TruckCab(Yard y,Vector3 origin){
        Vector3 A(float x,float h,float z)=>origin+P(x,h,z);
        const string armor="666f60",edge="808371",inset="353c36",mat="272c27",dust="67624d",seam="434a41";
        // Hood and doghouse are stepped so both tyres sit in open wheel arches.
        y.Box(A(-1.923f,1.413f,0),P(1.558f,.676f,2.41f),armor,0,scale:.764f);
        y.Box(A(-1.531f,.941f,0),P(.759f,.289f,2.257f),seam,0);
        y.Box(A(-3.157f,1.187f,0),P(1.182f,.583f,1.767f),armor,0,scale:.573f);
        y.Box(A(-3.164f,1.509f,0),P(1.189f,.084f,1.688f),edge,0);
        y.Box(A(-3.109f,1.561f,0),P(1.229f,.066f,1.423f),armor,3);
        y.Box(A(-3.107f,1.603f,0),P(1.108f,.038f,.053f),edge,0);
        y.Box(A(-3.598f,.994f,0),P(.321f,.769f,1.993f),armor,3);
        // Slotted grille, its folded trim, and two tow points below the bumper.
        y.Press(A(-3.759f,1.079f,0),-Z*1.377f,Y*.828f,.055f,.037f,inset,edge,3);
        y.Box(A(-3.817f,1.077f,0),P(.041f,.64f,1.213f),"181c18",4,scale:1.729f);
        for(int j=0;j<12;j++){
            var bar=A(-3.851f,1.072f,-.562f+j*.102f);
            y.Box(bar,P(.053f,.636f,.036f),j%3==0?dust:edge,0,scale:1.13f);
        }
        y.Box(A(-3.858f,.917f,0),P(.068f,.053f,1.305f),seam,0);
        y.Box(A(-3.863f,1.302f,0),P(.064f,.059f,1.296f),armor,0);
        y.Box(A(-3.894f,.573f,0),P(.254f,.284f,2.421f),seam,0);
        y.Box(A(-4.019f,.677f,0),P(.043f,.053f,2.434f),edge,0);
        y.Box(A(-4.028f,.529f,0),P(.033f,.038f,2.386f),inset,0);
        // Cab interior sits behind the shaded windshield. The yard-side window
        // is rolled down over a worn seal, making the unoccupied seat visible.
        y.Box(A(-1.163f,2.064f,0),P(.098f,.748f,2.346f),seam,3);
        y.Box(A(-1.925f,2.464f,0),P(1.731f,.142f,2.43f),armor,0);
        y.Box(A(-1.879f,2.551f,0),P(1.52f,.063f,2.316f),edge,0);
        y.Box(A(-2.371f,1.796f,0),P(.351f,.168f,2.311f),mat,3);
        y.Box(A(-2.642f,1.729f,0),P(.162f,.075f,2.327f),seam,3);
        y.Box(A(-2.552f,2.431f,0),P(.391f,.061f,2.401f),dust,0);
        for(int s=-1;s<=1;s+=2){
            var f=A(-3.62f,1.062f,s*.934f);
            y.Box(f,P(.412f,.598f,.471f),armor,0);
            y.Box(f+Y*.337f,P(.41f,.099f,.471f),edge,3);
            y.Tube(f-X*.188f,f-X*.259f,.187f,.18f,mat,0,14);
            y.Tube(f-X*.243f,f-X*.274f,.153f,.158f,edge,0,14);
            y.Tube(f-X*.268f,f-X*.292f,.124f,.118f,s==1?"777669":"97957b",0,14,false,.237f);
            y.Box(f+P(-.23f,.247f,0),P(.043f,.083f,.189f),s>0?"946b36":"9d7144",0);
            y.Box(f+P(-.239f,-.217f,.043f*s),P(.037f,.047f,.195f),seam,0);
            y.BoxQ(A(-3.727f,.572f,s*1.24f),P(.478f,.274f,.156f),Quaternion.Euler(0,-23*s,0),seam,0);
            var tow=A(-3.997f,.45f,s*.689f);
            y.Box(tow,P(.236f,.12f,.173f),dust,0);
            y.Hoop(tow-X*.112f,Y*.078f,Z*.079f,.021f,"70553b",10,4);
            var door=A(-1.934f,1.478f,s*1.213f);
            y.Press(door,-X*s*1.361f,Y*.491f,.042f,.025f,"586354",edge,0);
            y.Box(door+Y*.23f+Z*.033f*s,P(1.347f,.049f,.102f),inset,3);
            y.Box(door+Z*.021f*s+P(.107f,-.082f,0),P(.485f,.119f,.063f),armor,3);
            for(int j=0;j<6;j++){
                var vent=A(-3.34f+j*.079f,1.324f,s*.896f);
                y.BoxQ(vent,P(.037f,.193f,.028f),Quaternion.Euler(0,0,14),inset,3);
            }
            var brace=A(-2.631f,1.735f,s*1.127f);var tip=A(-2.474f,2.403f,s*1.127f);
            y.Rod(brace,tip,.124f,edge,0);
            y.Box(A(-1.237f,2.044f,s*1.133f),P(.128f,.777f,.113f),armor,0);
            y.Box(A(-1.896f,2.406f,s*1.169f),P(1.394f,.076f,.104f),armor,3);
            if(s<0)y.Facet(brace,tip,A(-1.237f,2.411f,s*1.127f),A(-1.237f,1.731f,s*1.127f),"243134",0,.594f,.206f,true,Z*s);
            y.Box(A(-1.535f,1.787f,s*.575f),P(.58f,.125f,.705f),"494b40",3);
            y.BoxQ(A(-1.328f,2.021f,s*.569f),P(.143f,.461f,.716f),Quaternion.Euler(0,0,-7),"43443a",3);
            var pane=A(-2.572f,2.053f,s*.551f);
            y.BoxQ(pane,P(.032f,.699f,1.099f),Quaternion.Euler(0,0,-13),"273537",0,scale:.68f,rough:.22f);
            y.Rod(pane+P(-.145f,-.326f,-s*.259f),pane+P(-.088f,-.084f,s*.184f),.024f,mat,0);
            y.Rod(pane+P(-.091f,-.109f,-s*.032f),pane+P(-.081f,-.054f,s*.461f),.022f,mat);
            var light=A(-2.462f,2.558f,s*.966f);
            y.Box(light,P(.143f,.071f,.182f),seam,0);
            y.Box(light-X*.071f,P(.036f,.054f,.114f),"996b3c",0);
        }
        y.Rod(A(-2.659f,1.721f,0),A(-2.499f,2.419f,0),.047f,edge,0);
        var wheel=A(-2.186f,1.954f,-.677f);
        y.Rod(wheel,A(-2.381f,1.766f,-.677f),.054f,mat);
        y.Hoop(wheel,Z*.199f,(Y-X*.41f)*.185f,.023f,mat,12,5);
        y.Rod(wheel-Z*.193f,wheel+Z*.193f,.033f,mat);
        y.Box(A(-1.273f,2.702f,-1.06f),P(.106f,.197f,.104f),seam,0);
        y.Rod(A(-1.283f,2.777f,-1.06f),A(-1.155f,3.893f,-.974f),.013f,inset);
    }
    static void RecoveryBay(Yard y,Vector3 o){
        Vector3 A(float x,float h,float z)=>o+P(x,h,z);
        const string edge="696b5a",steel="797a6f",dark="333933",harness="9b8656";
        y.Box(A(.282f,1.897f,0),P(.095f,1.797f,2.382f),dark,4);
        for(int j=0;j<4;j++){
            var beam=A(.673f+j*.668f,2.699f,0);
            y.Box(beam,P(.063f,.092f,2.473f),edge,0);
            for(int s=-1;s<=1;s+=2){
                var a=beam+Z*(1.127f*s);
                y.Box(a-Y*.818f,P(.073f,1.652f,.088f),edge,0);
                y.Rod(a-Z*.261f*s,a-Y*.347f,.038f,dark,0);
            }
        }
        y.Box(A(2.262f,2.682f,0),P(.262f,.068f,1.533f),edge,3);
        y.Box(A(2.262f,2.642f,0),P(.172f,.033f,1.396f),"e2d0b2",rough:1.1f);
        y.Box(A(1.639f,1.275f,-.922f),P(2.19f,.595f,.43f),"646853",3);
        y.Box(A(1.637f,1.59f,-.918f),P(2.198f,.051f,.487f),edge,0);
        var toward=Quaternion.AngleAxis(-90,Y);
        HardCase(y,A(2.139f,1.618f,-.885f),toward,P(.441f,.373f,.606f),"938059",Print.Medic,false);
        HardCase(y,A(1.478f,.969f,.647f),toward,P(.813f,.429f,.885f),"676651",Print.Cold,false);
        HardCase(y,A(1.483f,1.392f,.653f),toward,P(.718f,.374f,.721f),"737858",Print.Clean,false);
        y.Stamp(Print.Filters,A(.338f,2.193f,-.141f),Z*1.041f,Y*.356f,"ddd1b3",.138f);
        for(int i=0;i<2;i++){
            var c=A(.803f+i*.377f,1.619f,-.902f);
            y.Tube(c,c+Y*.568f,.14f,.14f,"737d6b",0,10);
            y.Tube(c+Y*.568f,c+Y*.739f,.141f,.046f,"878673",0,10);
            y.Tube(c+Y*.736f,c+Y*.812f,.034f,.034f,dark,0,7);
            y.Tube(c+Y*.382f,c+Y*.443f,.148f,.148f,harness,3,10);
        }
        for(int j=0;j<2;j++){
            float x=1.349f+j*.32f;
            y.Box(A(x,1.772f,.651f),P(.048f,.031f,.741f),harness,3);
            y.Box(A(x,1.371f,.233f),P(.052f,.792f,.032f),harness,3);
            y.Box(A(x,1.434f,.212f),P(.097f,.108f,.027f),edge,0);
        }
        // A folded casualty litter strapped up the opposite wall. The unlit
        // floor strip behind the console keeps the pickup cue clean at eye level.
        var p=A(1.657f,2.213f,1.019f);
        y.Box(p,P(1.832f,.421f,.073f),"716747",3);
        for(int k=-1;k<=1;k+=2){
            var b=p+Y*.224f*k;
            y.Tube(b-X*1.091f,b+X*1.091f,.03f,.03f,steel,0,7);
            y.Tube(b+X*.949f,b+X*1.119f,.045f,.043f,dark,-1,6);
            y.Box(p+X*k*.662f-Z*.055f,P(.097f,.571f,.081f),harness,0);
        }
        // The gooseneck light projects past the body to the actual rear step.
        var hinge=A(2.934f,2.821f,-.733f);
        y.Box(hinge,P(.206f,.14f,.208f),edge,0);
        var end=A(3.767f,2.889f,.018f);
        y.Hose(new[]{hinge,hinge+Y*.137f,A(3.158f,2.975f,-.589f),A(3.71f,2.984f,-.212f),end},.033f,dark,6);
        y.Box(end,P(.236f,.089f,.527f),edge,0);
        y.Box(end-Y*.054f,P(.167f,.043f,.418f),"dbdacb",rough:1.1f);
        y.Halo(end-Y*.072f,.734f,"e7d5b2",.222f);
        var terminal=A(3.717f,1.278f,0);
        y.Press(terminal+X*.194f,Z*.331f,Y*.433f,.021f,.009f,"516052",steel,3);
        for(int k=-1;k<=1;k+=2){
            var pin=terminal+P(.209f,.168f,.132f*k);
            y.Tube(pin,pin+X*.009f,.016f,.016f,"a09b80",-1,6);
        }
        y.Hose(new[]{A(3.12f,1.431f,.524f),A(3.036f,1.521f,.77f),A(2.712f,1.481f,1.116f),
            A(2.703f,1.287f,1.138f),A(2.706f,.974f,1.133f)},.023f,"39382e",6);
    }
}
}
