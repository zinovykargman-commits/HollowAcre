using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
public static partial class Site {
    static void Services(Yard y){
        Exhaust(y,P(-4.677f,2.245f,-72.498f),X,Y,.453f,116);
        // Four shielded tubes under the cable tray use the same mounting hardware.
        void Shield(Vector3 p,Quaternion q,float width,string tint){
            var x=q*X;var z=q*Z;
            y.BoxQ(p+Y*.081f,P(width+.116f,.089f,.217f),q,"737967",0);
            y.Tube(p-x*width*.48f,p+x*width*.48f,.031f,.031f,tint,-1,9,false,1.08f);
            for(int k=-1;k<=1;k+=2){
                var m=p+x*k*width*.46f;
                y.BoxQ(m,P(.062f,.118f,.174f),q,"716751",3);
                y.Rod(m+Y*.091f,m+Y*.336f+z*.138f,.023f,Steel);
                y.BoxQ(p+z*k*.096f+Y*.035f,P(width+.11f,.119f,.022f),q*Quaternion.Euler(-k*28,0,0),"8b8876",0);
            }
        }
        Shield(P(-3.753f,2.658f,-75.157f),Quaternion.identity,1.081f,"abc0bc");
        Shield(P(4.139f,2.732f,-75.962f),Quaternion.Euler(0,90,0),.91f,"e4cf9f");
        Shield(P(-4.507f,2.546f,-81.332f),Quaternion.Euler(0,-90,0),1.116f,"c6b792");
        // The ceiling duct is supported by paired strap hangers. The little service
        // spigot and a dropped elbow serve the west equipment stack.
        for(int k=0;k<3;k++){
            float z=-75.884f-k*3.287f;
            var a=P(2.62f,2.793f,z);
            y.Box(a-Y*.017f,P(.786f,.047f,.592f),"333c36",0);
            for(int j=-4;j<=4;j++)
                y.BoxQ(a+P(0,-.044f,.055f*j),P(.675f,.021f,.034f),Quaternion.Euler(29,0,0),"73746b",3);
        }
        var duct=P(2.16f,3.063f,-78.723f);
        y.Stamp(Print.Air,duct,Z*.417f,Y*.174f,"b0a996",.039f);
        for(int s=-1;s<=1;s+=2){
            float x=-3.94f+(s==1?.621f:.046f);
            y.Tube(P(x,3.073f,-75.61f),P(x,2.82f,-75.61f),.058f,.059f,Steel,3,7);
            var p=P(x,2.827f,-75.61f);
            y.Hose(new[]{p,p+P(0,-.112f,.034f),p+P(0,-.163f,.142f),p+P(0,-.171f,.502f)},.044f,"8f8d7b",7,0);
        }
        y.Box(P(-3.727f,2.989f,-75.023f),P(1.453f,.054f,.173f),"686558",0);
        y.Box(P(-4.976f,2.871f,-81.332f),P(.755f,.076f,1.246f),"5b5c4d",3);
        y.Box(P(4.743f,3.061f,-75.954f),P(1.178f,.107f,.976f),"515449",3);
        // A clipped cable tray to the airlock. Small service loops stand clear
        // of the hatch and of the range lights on the other side.
        for(int k=0;k<3;k++){
            var a=P(-2.541f+.052f*k,3.507f,-83.919f);
            y.Wire(a,a+Z*3.17f,.198f+.037f*k,.021f,k==1?"6f4435":"363530",8);
            y.Wire(a+Z*3.17f,a+Z*6.862f,.113f+.027f*k,.021f,k==1?"6f4435":"363530",8);
            y.Wire(a+Z*6.862f,P(-2.419f,3.149f,-76.007f),.105f,.019f,"302f29",5);
        }
        var switchGear=P(-3.81f,1.572f,-73.269f);
        y.Stamp(Print.Live,switchGear,X*.343f,Y*.167f,"b0a784");
        for(int i=0;i<3;i++){
            var d=switchGear+P((i-1)*.113f,.168f,0);
            y.Box(d,P(.053f,.074f,.043f),"47483e",0);
            y.BoxQ(d-Y*.014f-Z*.024f,P(.034f,.047f,.022f),Quaternion.Euler(i==1?-22:29,0,0),i==1?"8a392a":"908b7c",3);
        }
        var end=P(2.063f,2.995f,-75.56f);
        y.Box(end,P(.201f,.291f,.511f),"656453",0);
        y.Wire(end-X*.084f,P(1.682f,2.753f,-76.945f),.102f,.016f,"24251e",7);
        // Narrow grated trenches. The apparently solid strips break into tapered slots.
        foreach(float x in new[]{-2.83f,3.29f}){
            for(int i=0;i<129;i++){
                var p=P(x,.0022f,-83.647f+.0888f*i);
                y.Plane(p,X*.103f,-Z*.024f,"282b24");
                if(i%12==0){
                    y.Plane(p+X*.069f,X*.012f,-Z*.018f,"999780");
                    y.Plane(p-X*.069f,X*.012f,-Z*.018f,"999780");
                }
            }
        }
    }
    static void BreathingSet(Yard y){
        // A pair of rescue cylinders in their transport harness. The feed line
        // descends into a half mask so the set can be read in silhouette.
        var p=P(-4.182f,.711f,-75.429f);
        y.Box(p+P(0,.441f,.117f),P(.66f,.894f,.073f),"475049",3);
        for(int s=-1;s<=1;s+=2){
            var a=p+X*s*.151f;
            y.Loft(a,Quaternion.identity,new[]{new Vector4(.011f,.094f,.094f,0),new Vector4(.038f,.119f,.119f,0),
                new Vector4(.087f,.126f,.126f,0),new Vector4(.667f,.127f,.127f,0),new Vector4(.724f,.116f,.116f,0),
                new Vector4(.773f,.091f,.091f,0),new Vector4(.799f,.044f,.044f,0)},s>0?"879386":"7c8b83",0,14,1,0,.466f);
            y.Tube(a,a+Y*.061f,.133f,.134f,"373931",3,12);
            y.Tube(a+Y*.797f,a+Y*.866f,.043f,.037f,"a79465",0,9);
            y.Tube(a+Y*.829f-X*.051f,a+Y*.829f+X*.066f,.034f,.038f,"9f895b",0,8);
            y.Tube(a+Y*.86f,a+Y*.895f,.055f,.055f,"703a2e",0,8);
            foreach(float h in new[]{.176f,.498f})y.Tube(a+Y*h,a+Y*(h+.066f),.13f,.13f,"474736",12,13);
            y.Tube(a+Y*.596f,a+Y*.684f,.131f,.13f,s>0?"bbab75":"ccc2a3",0,14);
            y.Box(a+P(0,.338f,-.123f),P(.129f,.152f,.019f),"bbb597",1);
            y.Stamp(Print.Seals,a+P(0,.334f,-.134f),X*.108f,Y*.061f,"c6bf9d");
        }
        for(int k=-1;k<=1;k+=2){
            var d=p+P(k*.302f,.44f,.073f);
            y.Rod(d-Y*.383f,d+Y*.353f,.037f,"373b35",3);
            y.Box(d+P(0,.343f,.026f),P(.093f,.111f,.088f),"585e4d",3);
        }
        y.Hose(new[]{p+P(-.287f,.744f,.101f),p+P(-.289f,.894f,.081f),p+P(-.24f,.963f,.066f),
                p+P(-.192f,.982f,.066f),p+P(.19f,.982f,.066f),p+P(.261f,.952f,.066f),p+P(.293f,.896f,.071f),p+P(.293f,.717f,.071f)},.017f,"716f5d",6);
        y.Bend(p+P(-.167f,.831f,0),p+P(.076f,1.013f,0),p+P(.162f,.831f,0),.012f,Rubber,7,5);
        var gauge=p+P(.25f,.783f,-.085f);
        y.Tube(gauge+Z*.089f,gauge,.063f,.061f,Rail,0,11);
        y.Tube(gauge,gauge-Z*.009f,.051f,.05f,"c5bba1",0,12);
        y.Rod(gauge-Y*.012f-Z*.012f,gauge+X*.021f+Y*.036f-Z*.012f,.005f,"743025");
        // The hose and diaphragm rest on the edge of the case.
        var hose=P(-3.693f,.729f,-75.55f);
        var coil=new Vector3[46];
        for(int i=0;i<coil.Length;i++){
            float angle=i*Mathf.PI*.13333f;
            coil[i]=hose+P(Mathf.Cos(angle)*.166f,i*.00216f,Mathf.Sin(angle)*.184f);
        }
        y.Hose(coil,.016f,"38372d",4);
        y.Bend(p+P(.214f,.829f,-.016f),P(-3.294f,1.406f,-75.447f),coil[45],.015f,"45402e",12,5);
        var mask=hose+P(.014f,.116f,-.022f);
        var tilt=Quaternion.Euler(77,-22,2);
        y.Loft(mask,tilt,new[]{new Vector4(0,.133f,.107f,0),new Vector4(.048f,.119f,.094f,0),
            new Vector4(.092f,.084f,.073f,0),new Vector4(.099f,.051f,.049f,0)},"45493e",3,10,.83f);
        var f=p+P(-.021f,.274f,-.179f);
        y.Box(f,P(.041f,.497f,.036f),"474634",3);
        y.Box(f+Y*.177f,P(.073f,.073f,.046f),"90866e",0);
        Pack(y,P(-4.852f,1.54f,-74.312f),Quaternion.Euler(0,-13,0),1.114f,"9b805a");
    }
    static void ExitGear(Yard y,Vector3 d){
        for(int s=-1;s<=1;s+=2){
            y.Box(d+P(s*.368f,1.925f,-.397f),P(.047f,.632f,.041f),"80806d",0);
            y.Box(d+P(0,1.926f+s*.302f,-.397f),P(.743f,.043f,.042f),"858573",0);
            y.Box(d+P(s*.62f,1.087f,-.434f),P(.137f,.166f,.116f),"4b5248",3);
            for(int j=0;j<3;j++){
                var r=d+P(s*.364f,1.68f+j*.244f,-.422f);
                y.Tube(r,r-Z*.006f,.014f,.014f,Rim,-1,6);
            }
        }
        y.Box(d+P(0,.017f,-.416f),P(1.861f,.046f,.348f),"777567",11,scale:1.97f);
        y.Box(d+P(-.409f,2.464f,-.414f),P(.426f,.119f,.127f),"74786c",0);
        y.Rod(d+P(-.518f,2.516f,-.47f),d+P(.066f,2.61f,-.513f),.028f,"535549",0);
        y.Rod(d+P(.066f,2.608f,-.513f),d+P(.36f,2.701f,-.287f),.028f,"7a7a6b",0);
        y.Box(d+P(.016f,1.092f,-.489f),P(.431f,.047f,.015f),"b6a674",0);
        y.Bend(d+P(-1.074f,1.294f,-.277f),d+P(-1.236f,1.664f,-.241f),d+P(-.974f,1.92f,-.211f),.018f,"424339",7,5);
        y.Press(d+P(-1.073f,1.12f,-.339f),X*.119f,Y*.143f,.007f,.012f,"474c43","747a66",0);
        for(int j=0;j<3;j++)for(int i=0;i<3;i++)
            y.Plane(d+P(-1.108f+i*.032f,1.091f+j*.036f,-.354f),-X*.018f,Y*.018f,"959477");
        // Kill the bright far edge of the airlock housing with a real reveal.
        y.Box(d+P(1.172f,1.723f,.827f),P(.17f,3.398f,1.55f),"7f816f",0);
        y.Box(d+P(-1.17f,1.723f,.547f),P(.178f,3.398f,1.388f),"777965",0);
        var cage=d+P(.233f,2.944f,-1.57f);
        y.Box(cage+Y*.052f,P(.576f,.066f,.29f),"5c5947",3);
        y.Tube(cage-X*.229f,cage+X*.229f,.042f,.042f,"e2dcc6",-1,9,false,1.12f);
        for(int j=-1;j<=1;j+=2)y.Rod(cage+X*j*.217f,cage+X*j*.217f+Y*.805f,.016f,"433f38");
    }
    static void FireLine(Yard y){
        // Sloped baffles and a catch tray. Slot positions and swing arcs remain clear.
        const string casing="626861";
        var p=P(0,0,-83.197f);
        for(int s=-1;s<=1;s+=2){
            var u=p+X*s*2.563f;
            y.BoxQ(u+P(.051f*s,1.419f,.124f),P(.281f,2.848f,.25f),Quaternion.Euler(0,27*s,0),casing,0);
            for(int i=0;i<3;i++){
                y.Box(u+P(.013f*s,.306f+i*1.101f,.222f),P(.127f,.199f,.085f),"7b8071",3);
                var k=u+P(.031f*s,.311f+i*1.097f,.256f);
                y.Tube(k,k+Z*.048f,.021f,.022f,"99987e",-1,7);
            }
            // Heavy acoustic curtains drawn back from the firing line.
            for(int i=0;i<11;i++){
                float x=s*(2.812f+i*.172f);
                var a=P(x,1.43f,-83.537f);
                var c=i%3==1?"676650":"75705a";
                var v=Y*(2.712f-i%3*.061f);
                y.Plane(a+Z*.173f,X*.085f-Z*.166f,v,c,12,.657f);
                y.Plane(a+X*.085f+Z*.173f,X*.088f+Z*.166f,v,"827863",12,.657f);
            }
            y.Rod(P(2.722f*s,2.881f,-83.371f),P(4.613f*s,2.881f,-83.371f),.091f,"514b3d",0);
        }
        y.BoxQ(p+P(0,2.983f,.121f),P(5.395f,.119f,.829f),Quaternion.Euler(-6,0,0),"727161",3);
        y.Box(p+P(0,3.012f,.525f),P(5.428f,.148f,.073f),"5c6258",0);
        y.Box(p+P(0,2.884f,.397f),P(2.184f,.034f,.084f),"c3b795",rough:1.09f);
        y.Plane(p+P(0,.002f,.699f),X*5.611f,-Z*1.082f,"494941",11,1.488f,.9f);
        for(int j=0;j<19;j++){
            int s=(j%2==0?1:-1);
            var t=p+P(s*(.396f+Mathf.Sin(j*2.337f)*1.972f),.0082f,.63f+Mathf.Sin(j*3.76f)*.478f);
            y.Tube(t,t+Quaternion.Euler(0,j*137.5f,0)*Z*(j%2==0?.041f:.027f),.005f,.005f,"ab8a53",-1,5,false,.42f);
        }
    }
}
}
