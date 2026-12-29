using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void Layers(Yard y,int bank,Vector3 m,int sections,int facing){
        const string edge="87846f",steel="746f60",tin="8d8973",oxide="79593e",dark="454638";
        const float width=1.267f,cell=.694f;
        float len=sections*width;
        Vector3 f=X*facing;
        Vector3 A(float d,float h,float z=0)=>m+f*d+Y*h+Z*z;
        // Each tier shares the old cover. Painted angle legs, stamped pans,
        // wire and the collection trough are all at their actual depth.
        y.Barrier(m+Y*1.214f,P(1.19f,2.4f,sections*1.267f));
        for(int j=0;j<=sections;j++){
            float z=width*(j-sections*.5f);
            var leg=A(.536f,1.206f,z);
            bool end=j==0||j==sections;
            y.Box(leg,P(.058f,2.397f,.059f),edge,0,scale:.893f,step:2.45f);
            if(end||j%2==0)y.Box(leg-f*1.067f,P(.06f,2.396f,.054f),steel,0,step:2.45f);
            if(end||j%3==0)for(int s=-1;s<2;s+=2){
                y.Box(A(.533f*s,.069f,z),P(.131f,.129f,.111f),dark,0);
                y.Box(A(.532f*s,.022f,z),P(.177f,.034f,.184f),oxide,0);
            }
            if(!end){
                y.Brush(Leaf.MeshWire,A(-.028f,1.299f,z),X*1.06f,Y*2.067f,"948f70",0,0,Z,.811f,.019f);
            }else{
                for(int k=0;k<3;k++){
                    var endplate=A(0,.591f+cell*k,z);
                    y.Box(endplate-Y*.187f,P(1.093f,.298f,.047f),bank%2==0?"767b62":"78735c",3,scale:.91f);
                    y.Brush(Leaf.MeshWire,endplate+Y*.138f,X*1.042f,Y*.364f,"c8bf9d",0,0,j==0?-Z:Z,.804f,.071f);
                    y.Box(endplate-Y*.024f,P(1.087f,.033f,.061f),dark,0);
                }
                if(j==sections) {
                    y.Rod(A(-.528f,.217f,z+.033f),A(.528f,2.31f,z+.034f),.034f,steel,0,depth:.012f);
                    y.Rod(A(.528f,.217f,z+.033f),A(-.528f,2.31f,z+.034f),.031f,steel,0,depth:.012f);
                }
            }
        }
        for(int k=0;k<3;k++){
            float floor=.247f+k*cell;
            y.Box(A(0,floor),P(1.089f,.061f,len+.041f),k==0?"736a53":"696757",3,scale:.67f,step:2.796f);
            y.Box(A(.537f,floor+.039f),P(.053f,.109f,len+.047f),edge,0,step:3.38f);
            // A darker worn back wall keeps the holes open while avoiding
            // overlapping transparent grids on mobile.
            y.Box(A(-.515f,floor+.323f),P(.047f,.668f,len-.009f),bank==3?"5b5445":"666656",4,scale:.66f,step:3.23f);
            y.Box(A(-.548f,floor+.042f),P(.057f,.118f,len+.044f),tin,0,step:3.38f);
            for(int j=0;j<sections;j++){
                var center=A(.559f,floor+.353f,(j-(sections-1)*.5f)*width);
                int id=bank*49+j*7+k*23;
                bool broken=(bank==3&&(j==2&&k==1||j==3&&k==0))||bank==0&&k==1&&j==2;
                bool gap=!broken&&(id==56||id==128||id==210||id==173);
                bool label=id%6==2||id%11==3;
                if(broken){
                    BentPen(y,center,f,id);
                }else{
                    // A deep side-return makes the galvanized wire visible at
                    // grazing angles. One tray has slipped open on its hinge.
                    var reach=gap?Z*1.117f+f*.282f:Z*1.212f;
                    var gate=center-Z*.601f+reach*.5f;
                    var lift=gap?Y*.62f-Z*.036f:Y*.633f;
                    y.Brush(Leaf.MeshWire,gate,reach,lift,(id&1)==0?"cac4ad":"aea98f",0,0,f,.811f,.044f);
                    if(gap){
                        y.Rod(gate-lift*.5f-reach*.5f,gate-lift*.5f+reach*.5f,.037f,edge,0);
                        y.Rod(gate+lift*.5f-reach*.5f,gate+lift*.5f+reach*.5f,.03f,edge,0);
                        y.Rod(gate+lift*.5f-reach*.5f,gate-lift*.5f-reach*.5f,.028f,oxide,0);
                        y.Rod(gate+lift*.5f+reach*.5f,gate-lift*.5f+reach*.5f,.033f,steel,0);
                    }
                    var clasp=gate+reach*.459f+Y*.05f;
                    if(!gap)y.Box(clasp,P(.051f,.045f,.152f),id%7==4?oxide:steel,0);
                    if(label){
                        var card=gate-reach*.268f+f*.033f+Y*.117f;
                        y.Plane(card,Y*.123f,Z*(facing*.194f),id%2==0?"c6b795":"a99b72",1,.77f);
                        for(int t=0;t<3;t++)
                            y.Plane(card+f*.002f+Y*(.029f-.028f*t),Y*(t==0?.018f:.006f),Z*(facing*(t==2?.086f:.156f)),t==0?"73352a":"716444");
                        y.Box(card+Y*.068f,P(.042f,.039f,.046f),dark,0);
                    }
                    if(id%5==3){
                        var h=gate-f*.632f-Y*.292f;
                        y.Brush(Leaf.Chaff,h,X*.723f,Z*.916f,"a7885c",0,0,Y);
                    }
                    if(id%5==2){
                        var h=gate-f*.461f-Y*.298f;
                        y.Brush(Leaf.Feathers,h,X*.763f,Z*.814f,"b8ae92",0,0,Y);
                    }
                }
                if(id%3!=2){
                    var drink=center-f*.294f+Y*.221f;
                    y.Tube(drink,drink-Y*.114f,.021f,.023f,"a9854b",0,5);
                    y.Tube(drink-Y*.121f,drink-Y*.106f,.039f,.056f,id%4==1?"774033":"8c482b",0,6);
                }
            }
            // Water main and folded trough. The feed edge is tipped upward
            // towards the workers, with daylight between steel and wire.
            y.Tube(A(.265f,floor+.574f,-len*.5f),A(.265f,floor+.574f,len*.5f),.022f,.022f,"917854",0,6);
            Vector3 trough=A(.612f,floor+.116f);
            y.Box(trough,P(.187f,.038f,len+.023f),steel,0,step:3.41f);
            y.Box(trough+f*.091f+Y*.036f,P(.023f,.084f,len+.05f),edge,0,step:3.517f);
            y.Plane(trough+Y*.024f,X*.153f,-Z*(len-.041f),bank==0?"725e39":"625538",7,1.256f,.812f,3.226f);
            y.Plane(trough+Y*.08f+f*.086f,X*.054f,-Z*(len+.006f),tin,0,step:3);
            for(int s=-1;s<=1;s+=2)y.Box(trough+Y*.036f+Z*(len*.5f*s),P(.197f,.116f,.031f),oxide,0);
        }
        y.Box(A(0,2.355f),P(1.198f,.085f,len+.124f),bank==0?"756953":"777a6b",4,scale:.674f,step:3.36f);
        y.Box(A(.558f,2.351f),P(.069f,.129f,len+.133f),edge,0,step:3.42f);
        var endA=A(.261f,0,len*.5f+.048f);
        y.Tube(endA+Y*.206f,endA+Y*2.462f,.024f,.024f,"937044",0,6);
        y.Tube(endA+Y*1.308f,endA+Y*1.367f,.067f,.066f,oxide,0,8);
        if(bank<3) {
            var drive=A(0,1.241f,(bank==0?1:-1)*(len*.5f+.093f));
            WaterMeter(y,drive,bank==0);
        }
    }

    static void WaterMeter(Yard y,Vector3 p,bool north){
        Vector3 n=north?Z:-Z;
        var u=north?-X:X;
        y.Box(p-n*.034f,P(.342f,.492f,.223f),"6e715e",3);
        y.Press(p+n*.089f,u*.301f,Y*.446f,.013f,.023f,"898367","615745",0);
        Gauge(y,p+n*.112f+Y*.076f,u,Y,.078f,north?.827f:.213f);
        y.Box(p+n*.131f-Y*.082f,P(.093f,.169f,.052f),"574a35",0);
        y.Rod(p+n*.159f-Y*.057f,p+n*.213f-Y*.144f,.048f,"815234",0);
        var beginning=p+Y*.237f;
        y.Hose(new[]{beginning,beginning+Y*.101f,beginning+Y*.164f+n*.077f,
            beginning+Y*.16f+n*.158f,beginning+Y*.114f+n*.193f,beginning+Y*.036f+n*.179f,
            beginning-Y*.083f+n*.136f+X*.083f,beginning-Y*.114f+X*.331f,beginning-Y*.214f+X*.38f-n*.12f},
            .016f,"454232",5);
    }

    static void BentPen(Yard y,Vector3 center,Vector3 f,int seed){
        // Wire cut loose near the latch, curled back above the tray. Keep the
        // torn edge just inside the trough's leading lip on the walkable side.
        const string tin="99927c",metal="747563",rust="74402c";
        Vector3 a=center-Z*.595f;
        var b=center+Z*.599f+f*.128f;
        y.Rod(a+Y*.296f,b+Y*.284f,.032f,metal,0);
        y.Rod(a-Y*.288f,b-Y*.307f,.028f,rust,0);
        for(int j=0;j<13;j++){
            float t=j/12f;
            Vector3 p=Vector3.Lerp(a,b,t);
            float wave=Mathf.Sin(j*.871f+seed*.31f);
            if(j<3||j>10){
                y.Rod(p-Y*.292f,p+Y*.292f+f*.031f*wave,.014f,tin,0);
            }else{
                var from=p+Y*.282f;
                var toward=f*(.073f+.048f*wave)+Z*(.199f*(t-.5f));
                y.Hose(new[]{from,from-Y*(.055f+.033f*wave),from+toward*.593f-Y*(.098f+.049f*wave),
                    from+toward-Y*(.085f+.076f*wave),from+toward*1.36f+Y*(-.024f+.069f*wave)},.007f,j%3==1?rust:metal,4);
                y.Rod(p-Y*.293f,p-Y*(.184f+.067f*wave)+f*.039f,.011f,metal,0);
            }
        }
        y.Brush(Leaf.Feathers,center+Y*.189f+f*.068f,Z*.548f,Y*.211f,"bfaa85",0,.035f,f);
        y.Hose(new[]{a+Y*.077f,a+P(0,.067f,.138f)+f*.023f,a+P(0,.05f,.257f)+f*.067f,
            a+P(0,.1f,.319f)+f*.096f,a+P(0,.138f,.423f)+f*.118f},.009f,metal,4);
        var bottom=center-f*.529f-Y*.304f;
        y.Brush(Leaf.Feathers,bottom,X*.931f,Z*1.023f,"d1c8ab",0,0,Y);
        y.Brush(Leaf.Leak,bottom+Y*.0017f,X*.799f,Z*.751f,"a06f54",0,0,Y);
        y.Brush(Leaf.Streak,center-f*1.038f,Z*.852f,Y*.59f,"965f41",0,0,f);
    }
}
}
