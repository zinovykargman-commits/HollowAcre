using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // The pulley has been off the engine for a long time. Old belt outlines on
    // the wall and the grease can below it follow the mechanic's working height.
    static void SpareDrive(Yard y){
        const string steel="676655",oxide="804b30",ash="836a48",iron="52503f",belt="39362d",tan="90714e";
        Vector3 Wall(float x,float h,float d=0)=>P(x,h,-21.708f+d);
        var shelf=Wall(-18.681f,.86f,.178f);
        y.Box(shelf,P(2.634f,.078f,.349f),ash,2,true,.628f,.719f);
        y.Box(shelf+P(.013f,-.023f,.174f),P(2.668f,.038f,.031f),iron,3,step:1.96f);
        for(int i=0;i<2;i++){
            var p=shelf+P(i==0?-1.092f:.967f,-.052f,-.121f);
            y.Box(p-Y*.176f,P(.067f,.444f,.082f),iron,0);
            y.Tube(p-Y*.362f,p+P(0,-.361f,.072f),.021f,.019f,"7a755e",0,6);
            y.Rod(p-Y*.326f,p+Z*.268f,.047f,steel,0);
            y.Box(p+Z*.135f,P(.07f,.043f,.315f),iron,0);
        }
        y.Box(Wall(-18.846f,1.834f,.083f),P(3.535f,.262f,.099f),ash,2,step:1.87f);
        y.Box(Wall(-18.825f,1.741f,.127f),P(3.461f,.045f,.041f),"584d39",13,step:1.81f);
        y.Brush(Leaf.Streak,Wall(-19.773f,1.698f,.012f),-X*1.191f,Y*1.93f,"66482e",0,0,Z);
        y.Brush(Leaf.Streak,Wall(-17.965f,1.073f,.01f),-X*.804f,Y*1.417f,"785233",0,0,Z);
        var wheel=Wall(-19.567f,1.831f,.228f);
        y.Tube(wheel-Z*.241f,wheel+Z*.17f,.053f,.046f,iron,0,8);
        Casting(y,wheel,Z,"865437",0,Quest2?13:18,-.051f,.374f,-.052f,.446f,-.036f,.45f,
            -.031f,.421f,.033f,.421f,.037f,.446f,.051f,.444f,.05f,.373f,-.051f,.374f);
        y.Tube(wheel-Z*.082f,wheel+Z*.084f,.111f,.108f,oxide,0,10);
        y.Tube(wheel+Z*.077f,wheel+Z*.099f,.079f,.076f,"8c7557",0,8);
        for(int i=0;i<5;i++){
            var radial=Quaternion.AngleAxis(72*i-17.1f,Z)*X;
            var along=Vector3.Cross(Z,radial);
            y.Rod(wheel+radial*.078f+along*.028f,wheel+radial*.403f-along*.036f,.058f,oxide,0);
            var bolt=wheel+Z*.05f+radial*.401f;
            y.Tube(bolt,bolt+Z*.013f,.012f,.011f,steel,0,5);
        }
        // The unused V-belts have set hard around the old pegs.
        for(int j=0;j<3;j++){
            var rail=Wall(-18.745f+j*.462f,1.834f,.134f);
            y.Tube(rail-Z*.06f,rail+Z*.157f,.026f,.022f,tan,0,6);
            y.Tube(rail+Z*.14f,rail+Z*.163f,.034f,.032f,steel,0,7);
            if(j==1)continue;
            for(int n=0;n<(j==2?1:2);n++){
                var hook=rail+Z*(.061f+n*.057f)+Y*.033f;
                float high=j==2?.713f:n==0?.541f:.599f;
                float width=j==2?.175f:.129f+n*.043f;
                Vector3 Band(float a,float h,float z)=>hook+P(width*a,-high*h,z);
                y.Hose(new[]{Band(0,0,0),Band(-.571f,.066f,.002f),Band(-.899f,.26f,.003f),Band(-1,.643f,-.019f),
                    Band(-.809f,.874f,-.014f),Band(-.28f,1,0),Band(.374f,.987f,.014f),Band(.938f,.82f,.019f),
                    Band(1,.538f,.008f),Band(.812f,.201f,.003f),Band(.436f,.035f,-.002f),Band(0,0,0)},
                    n==0?.016f:.013f,j==2?"483429":belt,4,0);
            }
        }
        var can=Wall(-19.22f,.902f,.224f);
        Casting(y,can,Y,"805439",3,10,0,.093f,.014f,.108f,.172f,.106f,.216f,.052f,.245f,.043f);
        y.Tube(can+Y*.216f,can+Y*.265f,.051f,.056f,steel,0,8);
        y.Hose(new[]{can+Y*.257f,can+P(.063f,.305f,0),can+P(.231f,.36f,.042f),
            can+P(.281f,.367f,.039f)},.013f,"9e8255",5,0,end:.451f);
        y.Hoop(can+P(-.103f,.141f,.009f),X*.065f,Y*.087f,.012f,iron,8,4);
        for(int j=0;j<4;j++){
            var c=Wall(-18.953f+.191f*j,.904f,.173f+(j%2)*.071f);
            float h=j==0?.056f:j==2?.189f:.092f;
            y.Tube(c,c+Y*h,.078f,.079f,j%2==0?iron:steel,0,8);
            y.Tube(c+Y*h,c+Y*(h+.015f),.084f,.085f,j==1?tan:"705735",0,8);
        }
        var narrow=Wall(-17.429f,1.514f,.142f);
        y.Rod(narrow+Y*.618f,narrow-Y*.379f,.038f,"705e4b",0);
        y.Rod(narrow+Y*.608f-X*.061f,narrow+Y*.584f+X*.069f,.092f,steel,0);
        y.ShadePatch(Wall(-18.66f,0,.198f),1.863f,.371f,.504f);
        y.Barrier(Wall(-18.68f,1.611f,.104f),P(2.858f,1.285f,.219f));
        // A single dented steel locker in the dead corner. The lower hinge
        // and the folded front lip have peeled away from one another.
        var cabinet=Wall(-20.881f,.884f,.554f);
        y.Box(cabinet,P(.786f,1.755f,.912f),"585f50",3,true,.711f);
        var face=cabinet+X*.399f;
        y.Box(face,P(.031f,1.676f,.846f),"34382f",11);
        y.Press(face+X*.016f,Z*.779f,Y*1.596f,.027f,.032f,"626d5d","454937",3);
        for(int k=0;k<5;k++){
            var p=face+P(.046f,.409f+k*.073f,0);
            y.Plane(p,-Z*.446f,Y*.042f,"2d3329");
            y.BoxQ(p+P(.022f,.016f,0),P(.056f,.019f,.481f),Quaternion.Euler(0,0,-18),steel,0);
        }
        for(int i=0;i<2;i++){
            var p=face+P(.027f,i==0?-.502f:.533f,-.416f);
            y.Tube(p-Y*.067f,p+Y*.083f,.029f,.03f,oxide,0,7);
        }
        y.Box(face+P(.06f,.042f,.319f),P(.051f,.187f,.062f),iron,0);
        y.Hoop(face+P(.104f,.006f,.318f),X*.038f,Y*.042f,.007f,"897451",8,4);
        y.Box(face+P(.114f,-.049f,.318f),P(.041f,.069f,.079f),"846331",0);
        y.BoxQ(face+P(.064f,-.693f,.032f),P(.038f,.136f,.775f),Quaternion.Euler(.8f,-5,0),steel,3);
        y.Box(cabinet+Y*.897f,P(.836f,.048f,.992f),steel,0);
        var point=cabinet+Z*.464f;
        y.Box(point+P(.244f,0,0),P(.037f,1.614f,.019f),"555445",3);
        y.Box(point+P(-.254f,0,0),P(.041f,1.612f,.024f),"515243",3);
        y.Brush(Leaf.Streak,point-Y*.446f,-X*.455f,Y*.856f,"674930",0,0,Z);
        y.Box(point+P(.074f,.169f,-.004f),P(.162f,.281f,.024f),"7b765d",2);
        for(int j=0;j<5;j++)y.Plane(point+P(.074f,.253f-.036f*j,.011f),X*(j==0?.117f:.091f),Y*.006f,"57503f",0);
        y.ShadePatch(cabinet,.742f,.829f,.778f);
        // Oil patches and a worn spot left by the removed half of the unit.
        var stain=P(-18.653f,.016f,-19.925f);
        y.Brush(Leaf.Leak,stain,X*1.327f,Z*.776f,"5d4933",0,0,Y,drape:true);
        y.Brush(Leaf.Streak,stain+P(.614f,.001f,.056f),X*1.24f,Z*.731f,"6f5838",0,0,Y,drape:true);
        y.Brush(Leaf.Leak,P(-17.893f,.017f,-18.056f),X*1.678f,Z*.605f,"64482f",0,0,Y,drape:true);
        for(int j=0;j<5;j++){
            var p=stain+P(j*.169f,.007f,Mathf.Sin(j*1.47f)*.113f);
            y.Hoop(p,X*.045f,Z*.045f,.007f,j==2?oxide:iron,7,3);
            if(j==2)y.Tube(p-X*.05f,p+X*.066f,.009f,.011f,iron,0,5);
        }
    }

    static void BayServices(Yard y) {
        const string dark="474a3e",iron="5c6250",aged="795f44",red="825438",sill="686648";
        // The old compressor fed an airline round the wash side of the bay.
        // A failed rubber section has fallen into the strip below the windows.
        var start=P(-21.762f,1.516f,-18.247f);
        y.Tube(start+X*.229f,start,.059f,.053f,iron,0,8);
        y.Hose(new[]{start,start+P(0,.087f,.14f),start+P(.014f,.907f,.148f),
            start+P(.039f,1.112f,.214f),start+P(.067f,1.154f,.334f),start+P(.064f,1.158f,3.268f),
            start+P(.056f,1.133f,3.44f),start+P(.034f,1.026f,3.491f),start+P(.015f,.105f,3.53f),
            start+P(.018f,.012f,3.633f),start+P(.062f,-.037f,4.461f),start+P(.142f,-.079f,4.549f),
            start+P(.366f,-.106f,4.602f),start+P(3.622f,-.113f,4.604f),start+P(4.449f,-.116f,4.611f)},
            .031f,aged,7,0);
        for(int i=-1;i<=1;i+=2)y.Box(P(-21.644f,2.676f,-16.43f+i*1.219f),P(.176f,.116f,.064f),dark,0);
        var valve=P(-17.316f,1.399f,-13.635f);
        y.Tube(valve-Z*.051f,valve+Z*.118f,.049f,.043f,red,0,7);
        y.Hoop(valve+Z*.106f,X*.1f,Y*.097f,.013f,red,9,4);
        for(int k=0;k<3;k++)y.Rod(valve+Z*.106f,valve+Z*.106f+Quaternion.AngleAxis(k*120,Z)*X*.1f,.013f,red,0);
        for(int k=0;k<4;k++){
            var a=P(-21.395f+1.326f*k,1.41f,-13.641f);
            y.Box(a-Z*.071f,P(.065f,.173f,.157f),dark,0);
            y.Tube(a-X*.035f,a+X*.034f,.052f,.052f,iron,0,7,false,.671f,capped:false);
        }
        y.Hose(new[]{valve,valve+P(.098f,-.047f,.018f),valve+P(.117f,-.19f,.044f),
            valve+P(.316f,-.914f,.153f),valve+P(.451f,-1.259f,.223f),valve+P(.798f,-1.401f,.342f),
            valve+P(1.484f,-1.447f,.478f),valve+P(1.786f,-1.429f,.581f),valve+P(2.244f,-1.366f,.366f)},
            .027f,"4a4d35",7,0);
        var stop=valve+P(2.244f,-1.366f,.366f);
        y.Tube(stop-X*.052f,stop+X*.112f-Z*.063f,.039f,.036f,"8e7a54",0,7);
        y.Brush(Leaf.Leak,stop,X*1.06f,Z*.817f,"715636",0,0,Y,drape:true);
        // The cover over the rain butt is a repaired piece of gutter.
        y.Box(P(-21.941f,2.746f,-17.816f),P(.287f,.103f,8.623f),dark,0,step:2.331f);
        for(int j=0;j<4;j++){
            var bracket=P(-21.825f,2.543f,-21.251f+2.264f*j);
            y.Rod(bracket+P(-.15f,.179f,0),bracket+P(.267f,-.088f,0),.047f,iron,0);
        }
        var lower=P(-18.074f,1.27f,-21.961f);
        y.Box(lower,P(.501f,.514f,.178f),dark,3);
        y.Box(lower-Z*.093f,P(.469f,.474f,.074f),sill,3);
        y.Tube(lower+Y*.177f,lower+Y*1.351f,.054f,.054f,iron,0,7);
        y.Tube(lower+Y*1.278f,lower+Y*1.382f,.11f,.078f,dark,0,8);
        y.Wire(lower+Y*1.342f,P(-20.681f,2.633f,-21.981f),.442f,.02f,"37352c",7);
        y.Box(P(-20.678f,2.603f,-21.971f),P(.131f,.264f,.182f),aged,0);
        for(int j=0;j<2;j++){
            var p=lower+P(.089f*j-.046f,-.252f,0);
            y.Hose(new[]{p,p-Y*.157f,p+P(.104f,-.256f,-.047f),p+P(.428f,-.376f,-.069f),
                p+P(.572f,-.52f,-.063f),p+P(.568f,-1.087f,-.059f)},.021f,j==0?sill:dark,6,0);
        }
        y.Brush(Leaf.Streak,lower+P(.218f,-.632f,.071f),X*1.177f,Y*1.113f,"7a4c32",0,0,-Z);
        y.Brush(Leaf.Streak,P(-14.477f,.841f,-21.897f),X*.819f,Y*1.49f,"62442b",0,0,-Z);
        var saved=y.rng;
        y.rng=new System.Random(4861729);
        for(int i=0;i<31;i++){
            Vector3 p;
            if(i<14)p=Rooted(y.R(-21.5f,-16.103f),y.R(-13.751f,-13.227f),.032f);
            else if(i<24)p=Rooted(y.R(-13.387f,-12.784f),y.R(-15.326f,-13.719f),.03f);
            else p=Rooted(y.R(-13.491f,-12.891f),y.R(-21.939f,-20.858f),.031f);
            Grass(y,p,y.R(.203f,i%7==0?.684f:.437f),1421+i,i%2==0?Leaf.Dock:Leaf.Bend,i%3==0);
        }
        y.Brush(Leaf.Leak,P(-12.771f,0,-16.622f),X*1.944f,Z*.892f,"6f543f",0,0,Y,drape:true);
        y.rng=saved;
    }
}
}
