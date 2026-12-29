using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void BarnSkin(Yard y){
        const string trim="9a8363",beam="836548",brace="7c6045",shadow="514036";
        // Side girts run the length of the building. Foundations, downturned
        // fascia and an old mixing door break the long painted side elevations.
        for(int side=-1;side<=1;side+=2){
            var f=X*side;
            var along=Z*side;
            Vector3 A(float d,float h,float z)=>P((8.4f+d)*side,h,z);
            y.Box(A(.108f,.249f,20.25f),P(.147f,.525f,12.581f),"6a5e50",1,step:3.193f);
            y.Box(A(.137f,.518f,20.25f),P(.117f,.046f,12.599f),"856549",2,step:3.19f);
            y.Box(A(.416f,4.302f,20.25f),P(.149f,.318f,14.112f),"7e5643",2,step:4.2f);
            y.Box(A(.483f,4.457f,20.25f),P(.24f,.126f,14.103f),"625241",0,step:4.31f);
            var downspout=A(.267f,.029f,26.313f);
            y.Hose(new[]{downspout+P(side*.292f,.111f,.232f),downspout+P(side*.057f,.203f,.063f),
                downspout+Y*.343f,downspout+Y*3.989f,downspout+Y*4.123f+f*.09f,
                downspout+Y*4.228f+f*.218f,downspout+Y*4.461f+f*.219f},.071f,"5c5346",8,0);
            for(int k=0;k<4;k++){
                float h=.746f+.965f*k;
                y.Box(downspout+Y*h-f*.051f,P(.242f,.039f,.169f),"66584a",0);
            }
            for(int j=0;j<12;j++){
                var p=A(.103f,2.376f,14.421f+j*1.073f);
                y.Box(p,P(.048f,3.727f,.068f),j%3==0?"7f4636":"905341",3,step:2.1f);
                if(j%3==1){
                    var bolt=A(.259f,4.245f,p.z);
                    y.Box(bolt,P(.451f,.113f,.087f),trim,13);
                }
            }
            y.Box(A(-.138f,.201f,20.229f),P(.117f,.389f,12.246f),"68543c",2,step:3.28f);
            y.Box(A(-.188f,.389f,20.22f),P(.083f,.081f,12.237f),"907856",13,step:3.3f);
            y.Box(A(-.214f,4.431f,20.273f),P(.213f,.237f,12.316f),beam,13,step:3.08f);
            if(side==1){
                var door=A(.164f,1.747f,16.635f);
                y.Box(door,P(.114f,3.493f,3.354f),"633f30",2,scale:.417f);
                for(int j=-1;j<2;j+=2){
                    y.Box(door+Y*1.648f*j+f*.1f,P(.108f,.192f,3.405f),trim,13,step:3.5f);
                    y.Box(door+along*1.574f*j+f*.096f,P(.113f,3.139f,.187f),beam,13,step:3.5f);
                }
                y.Rod(door+P(.093f,-1.465f,-1.445f),door+P(.103f,1.458f,1.46f),.153f,trim,13);
                y.Box(door+P(.126f,1.953f,1.118f),P(.211f,.112f,5.835f),shadow,0,step:3);
                for(int i=-1;i<2;i+=2)y.Box(door+P(.156f,1.723f,i*1.326f),P(.081f,.413f,.121f),shadow,0);
            }
        }
        // Opposite sides of the same sealed, wire-reinforced window. Its old
        // upper casements and broken diagonal repair brace are seen separately.
        for(int exterior=0;exterior<2;exterior++){
            Vector3 f=exterior==0?X:-X;
            var c=P(-8.4f,2.738f,18.622f)+f*(exterior==0?.094f:.141f);
            string color=exterior==0?"869995":"7b6850";
            y.Plane(c,-Z*f.x*3.793f,Y*1.483f,exterior==0?"7bafc6":"978871",-4,.76f,.384f,1.52f);
            for(int s=-1;s<=1;s+=2){
                y.Box(c+f*.055f+Z*(1.897f*s),P(.124f,1.77f,.164f),trim,13);
                y.Box(c+f*.061f+Y*(.778f*s),P(.146f,.144f,3.866f),brace,13,step:2.011f);
            }
            for(int j=-2;j<=2;j++)y.Box(c+f*.033f+Z*(.638f*j),P(.074f,1.498f,.056f),color,3,step:1.52f);
            y.Box(c+f*.041f+Y*.126f,P(.116f,.07f,3.774f),beam,13,step:2.04f);
            y.Box(c+f*.109f-Y*.843f,P(.289f,.127f,4.24f),shadow,2,step:2.38f);
            if(exterior==1) {
                for(int j=0;j<4;j++){
                    var a=c+f*(.174f+.022f*j)+P(0,-.53f+.313f*j,-1.968f);
                    var b=c+f*(.181f+.021f*j)+P(0,-.38f+.29f*j,j==2?-.236f:1.98f);
                    y.Rod(a,b,.057f,j%2==0?"86674b":"714f3e",2,depth:.16f);
                }
                y.Rod(c+f*.26f-Y*.671f-Z*1.561f,c+f*.27f+Y*.711f+Z*1.817f,.087f,brace,13,depth:.197f);
            }else{
                y.Rod(c+f*.115f+Y*.296f-Z*1.965f,c+f*.135f-Y*.487f+Z*.418f,.061f,"785942",2,depth:.173f);
                y.Rod(c+f*.131f-Y*.527f+Z*.749f,c+f*.13f+Y*.423f+Z*1.959f,.066f,"907555",13,depth:.198f);
                var latch=c+Y*.074f+Z*.397f+f*.121f;
                y.Box(latch,P(.093f,.141f,.071f),shadow,0);
                y.Rod(latch,latch+f*.071f-Y*.044f-Z*.103f,.021f,Iron,0);
            }
        }
    }

    static void BarnStock(Yard y){
        const string dark="534032",pine="876545",oak="a08460",strap="5f5746";
        Lamp(y,P(-3.8f,4.17f,20.41f),"f4c18a");
        y.Box(P(-3.8f,4.818f,20.347f),P(.221f,.219f,.437f),strap,0);
        y.Wire(P(-3.756f,4.789f,20.484f),P(-.088f,4.911f,20.312f),.392f,.022f,"332c24",7);
        // Hold the three partition hitboxes, the full bale stack and the two
        // loops on either side of the nest. A real bearing post carries each beam.
        y.Interior(3,1);
        for(int i=0;i<3;i++){
            float z=17.9f+i*3.15f;
            var p=P(4.21f,0,z);
            y.Barrier(p+P(1.77f,.69f,0),P(3.58f,1.38f,.135f));
            for(int j=0;j<6;j++){
                float h=.184f+j*.194f;
                y.Box(p+P(1.79f,h,.007f*Mathf.Sin(j+i)),P(3.519f,.177f,.067f),
                    j%3==2?"947656":j%2==0?"766047":"896f4c",2,scale:.471f,turn:1,step:1.886f);
                if((j+i)%3==0)y.Plane(p+P(1.747f,h-.063f,-.044f),-X*3.172f,Y*.026f,"50382b",2,step:3.462f);
            }
            for(int j=0;j<11;j++){
                var a=p+P(.231f+j*.307f,1.318f,0);
                var b=a+Y*.753f;
                if(i==1&&j==5)b+=X*.141f-Z*.175f;
                if(i==1&&j==4)b-=X*.114f+Z*.097f;
                y.Tube(a,b,.019f,.018f,strap,0,6,capped:false);
            }
            for(int j=0;j<2;j++){
                var post=p+X*3.536f*j;
                y.Box(post+Y*1.522f,P(.173f,3.034f,.189f),pine,13,step:1.62f);
                y.Box(post+Y*.165f,P(.202f,.314f,.211f),strap,0);
                y.Box(post+Y*2.856f,P(.244f,.247f,.266f),dark,2);
                y.Box(post+Y*1.298f,P(.192f,.09f,.189f),"654731",0);
                y.Rod(post+Y*2.247f,post+Y*2.912f+X*(j==1?-.801f:.798f),.141f,oak,13);
                y.Box(post+P(0,2.314f,-.103f),P(.152f,.207f,.031f),strap,0);
                for(int k=0;k<2;k++){
                    var bolt=post+P(0,2.259f+.094f*k,-.116f);
                    y.Tube(bolt,bolt-Z*.028f,.024f,.024f,"8b755c",-1,5);
                }
            }
            y.Box(p+P(1.776f,1.249f,0),P(3.631f,.154f,.149f),oak,13,step:1.84f);
            y.Box(p+P(1.776f,2.075f,0),P(3.611f,.109f,.108f),dark,13,step:1.84f);
            y.Box(p+P(1.776f,2.92f,0),P(3.941f,.219f,.23f),pine,13,step:2.0f);
        }
        y.Box(P(5.92f,3.166f,21.93f),P(4.33f,.27f,8.723f),"886b4f",2,turn:1);
        y.Box(P(3.854f,3.038f,21.86f),P(.247f,.398f,8.762f),dark,13,step:2.4f);
        y.Box(P(3.731f,3.276f,21.926f),P(.102f,.133f,8.833f),oak,13,step:2.377f);
        for(int j=0;j<13;j++){
            float z=17.714f+j*.703f;
            if(j%4==0)continue;
            y.Box(P(5.967f,2.982f,z),P(4.156f,.172f,.129f),j%3==1?pine:dark,13,step:2.19f);
        }
        for(int i=0;i<7;i++)Bale(y,P(5.0f+(i%3)*1.12f,3.32f+(i/3)*.714f,18.74f),1.125f);
        y.Interior(3,2);
        for(int i=0;i<4;i++)Bale(y,P(-6.62f+i%2*1.32f,i/2*.827f,17.19f),1.32f);
        Bale(y,P(-6.41f,0,23.61f),1.43f);
        y.Interior(3);
        y.Wire(P(-7.8f,4.27f,17),P(3.15f,4.78f,17.71f),1.74f,.024f,Black);
        y.Wire(P(-7.8f,4.37f,17.34f),P(3.15f,4.78f,17.92f),1.47f,.019f,Black);
        // Broken area of rail faces the hay grapple. Rub wear belongs only
        // where the rope drags across the cornice.
        for(int j=0;j<4;j++){
            var p=P(3.899f,3.318f,17.846f+j*2.617f);
            y.Box(p+Y*.501f,P(.096f,1.024f,.106f),pine,13);
            float h=y.R(.112f,.32f);
            y.Plane(p-X*.052f+Y*h,Z*.061f,Y*.188f,"74533b",2);
            if(j==1||j==3)continue;
            y.Box(p+P(-.026f,.947f,1.306f),P(.087f,.111f,2.606f),oak,2,step:2.811f);
            y.Box(p+P(-.019f,.379f,1.304f),P(.078f,.092f,2.599f),pine,2,step:2.81f);
        }
        y.Interior(3,1);
        Stallwork(y);
        y.Interior(3);
        HayTrolley(y);
    }
}
}
