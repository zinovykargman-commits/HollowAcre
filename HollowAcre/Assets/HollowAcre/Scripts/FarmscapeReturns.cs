using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // The widened returns expose the working backs of all three buildings.
    // They keep their own identities and leave the same continuous through-route.
    static void YardReturns(Yard y){
        var keep=y.rng;
        y.rng=new System.Random(1426701);
        y.Detail(5);
        WashLocker(y);
        y.Detail(0);
        FanHousing(y);
        y.Detail(6);
        FarmIntake(y);
        y.Detail(0);
        WestGable(y);
        MixingHatch(y);
        y.rng=keep;
    }

    static void WashLocker(Yard y){
        // Walk-in wash locker at the back of the hatchery. The roller leaf
        // travels over a sealed cabinet. Both pulls stay inside the clear span.
        const string pale="97a28e",blue="58675f",sill="656854",edge="505448",rust="765638";
        var top=P(17.943f,2.504f,6.123f);
        y.BoxQ(top,P(4.621f,.129f,2.108f),Quaternion.Euler(5.87f,0,0),"686d63",4,true,.674f);
        y.Box(P(17.933f,2.379f,7.135f),P(4.691f,.203f,.074f),"596251",0);
        y.Box(P(17.921f,2.605f,5.32f),P(4.691f,.152f,.219f),blue,3);
        for(int j=0;j<3;j++){
            float x=j==0?15.951f:j==1?17.654f:19.962f;
            y.Box(P(x,1.201f,5.978f),P(.121f,2.468f,1.513f),j==1?"747663":blue,4,true,.774f,turn:1);
            y.Box(P(x,1.141f,6.721f),P(.136f,2.307f,.133f),sill,0);
            y.Box(P(x,.152f,6.711f),P(.187f,.356f,.189f),edge,0);
            y.Rod(P(x,2.17f,6.689f),P(x,2.357f,7.03f),.082f,sill,0);
            y.Rod(P(x,2.416f,5.141f),P(x,2.279f,7.134f),.119f,edge,3);
            y.ShadePatch(P(x,0,6.711f),.323f,.512f,.618f);
        }
        // The shallow shelf above the hood leaves standing room in the bay.
        y.Box(P(16.799f,2.226f,5.462f),P(1.619f,.076f,.465f),sill,0,true);
        y.Box(P(16.812f,1.361f,5.273f),P(1.617f,1.731f,.057f),"6a7164",4);
        y.Box(P(16.807f,.239f,5.29f),P(1.617f,.565f,.101f),edge,0);
        y.Box(P(16.817f,1.85f,5.303f),P(1.637f,.119f,.097f),rust,0);
        for(int j=0;j<4;j++){
            var hook=P(16.25f+.374f*j,1.856f,5.334f);
            y.Hose(new[]{hook,hook-Y*.046f+Z*.082f,hook-Y*.021f+Z*.12f,hook+Y*.027f+Z*.123f},.011f,"8e866d",5);
        }
        // A stiff, salt-stained rubber apron still hangs from the third peg.
        // Its shoulder strap has slipped down at one side over a broken buckle.
        var loop=P(16.997f,1.861f,5.444f);
        y.Hose(new[]{loop+P(-.144f,-.262f,.066f),loop+P(-.039f,.002f,-.015f),
            loop+P(.022f,.021f,-.016f),loop+P(.061f,-.044f,.049f),
            loop+P(.152f,-.297f,.078f)},.012f,"795134",6,0);
        Vector3 Oilskin(float u,float v){
            float taper=.174f+.159f*Mathf.SmoothStep(0,1,Mathf.Clamp01((v-.244f)*5));
            float ripple=Mathf.Cos(u*17.448f+v*.934f)*(.027f+v*.029f);
            return loop+P(taper*(2*u-1)+.036f*v-.05f*v*v,-.236f-v*1.186f-.089f*u+.036f*Mathf.Sin(7.37f*u)*v,
                .083f+ripple-.03f*v+.057f*v*v*v+.033f*Mathf.Sin(u*7.989f+v*.21f));
        }
        y.Cloth(Oilskin,"78563e",11,6,.619f,1.216f,3,true,true);
        for(int k=0;k<2;k++){
            var hem=Oilskin(.083f+.834f*k,.034f);
            y.Hoop(hem+Z*.011f,X*.021f,Y*.019f,.005f,"8d7a54",7,4);
            y.Rod(hem+Z*.011f,loop+(k==0?P(-.144f,-.262f,.066f):P(.152f,-.297f,.078f)),.018f,"785035",0);
            var waist=Oilskin(k,.426f);
            y.Hose(new[]{waist+X*(k==0?.037f:-.037f),waist-X*(k==0?.054f:-.059f)-Y*.053f,waist+P(k==0?-.083f:.086f,-.317f,.021f),
                waist+P(k==0?-.049f:.096f,k==0?-.433f:-.698f,.063f)},.009f,"77502e",4,0);
        }
        var trunk=P(16.236f,1.235f,5.381f);
        y.Box(trunk,P(.115f,.171f,.083f),edge,0);
        y.Tube(trunk,trunk+Z*.123f,.027f,.028f,"8f744c",0,7);
        y.Hose(new[]{trunk+Z*.122f,trunk+P(.111f,-.079f,.133f),trunk+P(.125f,-.507f,.191f),
            trunk+P(.092f,-.623f,.171f),trunk+P(.011f,-.684f,.16f),trunk+P(-.072f,-.618f,.14f),
            trunk+P(-.087f,-.251f,.067f),trunk+P(-.093f,-.133f,.083f)},.017f,"33352d",6,0);
        y.Tube(trunk+P(-.093f,-.145f,.083f),trunk+P(-.107f,.094f,.148f),.036f,.027f,"7e7965",0,8);
        y.Tube(trunk+P(-.107f,.093f,.147f),trunk+P(-.099f,.144f,.123f),.029f,.05f,"79705d",0,8);
        // Rubber duckboards and twin channels stay below the capsule step.
        y.Box(P(16.803f,-.009f,5.971f),P(1.617f,.042f,1.238f),"353c31",3,true);
        for(int j=0;j<12;j++)y.Plane(P(16.81f,.013f,5.449f+j*.092f),X*1.521f,-Z*.058f,"646052",2);
        y.Box(P(16.81f,.003f,6.684f),P(1.611f,.038f,.171f),sill,0,true);
        // Adjacent sealed supply bay and clipped inspection sheet.
        y.Box(P(18.811f,1.154f,5.936f),P(2.199f,2.361f,1.467f),"526057",3,true);
        for(int j=0;j<3;j++){
            var cabinet=P(18.098f+.706f*j,1.188f,6.671f);
            y.Press(cabinet,-X*.676f,Y*2.106f,.017f,.023f,j==1?"748276":"68746b",edge,4);
            for(int k=0;k<5;k++){
                var slit=cabinet+P(0,.619f+.065f*k,.03f);
                y.Plane(slit,X*.413f,Y*.039f,"2a342d");
                y.BoxQ(slit+P(0,.021f,.012f),P(.443f,.018f,.041f),Quaternion.Euler(19,0,0),pale,0);
            }
            y.Box(cabinet+P(.247f,-.109f,.037f),P(.053f,.146f,.065f),rust,0);
        }
        var rail=P(17.943f,2.316f,6.854f);
        y.Box(rail,P(4.361f,.076f,.122f),edge,0);
        y.Box(rail+Y*.061f,P(4.376f,.053f,.157f),sill,0);
        y.Barrier(P(16.817f,2.381f,6.013f),P(1.608f,.141f,1.378f));
        y.ShadePatch(P(18.797f,0,6.635f),1.482f,.639f,.737f);
        var hinge=P(16.827f,0,6.869f);
        var pull=hinge+P(-.681f,1.169f,.138f);
        var back=hinge+P(-.681f,1.169f,-.139f);
        y.Mechanism("Wash locker","slideDoor",hinge,pull,X*1.309f,Quaternion.identity,1.194f,door=>{
            Vector3 D(float a,float h,float d)=>hinge+P(a,h,d);
            door.Box(D(0,.751f,0),P(1.696f,1.414f,.071f),"697269",4,true,.653f,turn:1);
            door.Box(D(0,2.099f,0),P(1.699f,.276f,.079f),blue,4);
            LampSilhouette.Vent.Bind(door.Barrier(D(0,1.847f,0),P(1.672f,.781f,.068f)));
            for(int k=-1;k<=1;k+=2){
                door.Box(D(.811f*k,1.152f,0),P(.082f,2.207f,.094f),edge,0);
                door.Box(D(0,1.725f+.272f*k,0),P(1.648f,.069f,.097f),sill,0);
                door.Box(D(.631f*k,2.195f,.036f),P(.081f,.272f,.103f),rust,0);
                var spindle=D(.631f*k,2.293f,.086f);
                door.Tube(spindle-Z*.077f,spindle+Z*.032f,.052f,.059f,"80735b",0,8);
                door.Tube(spindle+Z*.032f,spindle+Z*.051f,.023f,.02f,"4e4d40",0,6);
            }
            for(int j=0;j<3;j++){
                var p=D(0,1.545f+.154f*j,0);
                door.BoxQ(p,P(1.568f,.018f,.109f),Quaternion.Euler(18,0,0),j==2?"626953":"7b816a",0,step:1.99f);
            }
            door.Box(D(0,.211f,.044f),P(1.554f,.318f,.031f),"676352",3);
            door.Rod(D(-.77f,.424f,.05f),D(.771f,1.426f,.05f),.091f,sill,0);
            door.Box(D(-.046f,.203f,-.05f),P(1.442f,.274f,.031f),"514936",3);
            foreach(float x in new[]{-.679f,.662f}){
                door.Tube(D(x,.229f,.059f),D(x,.229f,.069f),.021f,.02f,rust,0,6);
                door.Tube(D(x,.229f,-.058f),D(x,.229f,-.073f),.021f,.019f,"8a7759",0,6);
            }
            foreach(var handle in new[]{pull,back}){
                var n=handle==pull?Z:-Z;
                var h=handle-n*.088f;
                door.Box(h,P(.139f,.41f,.039f),rust,0);
                door.Hose(new[]{h+Y*.154f,handle+Y*.13f,handle-Y*.126f,h-Y*.153f},.023f,"bea974",7,0);
            }
        },back);
        // A short run of earthen pipe collects wash water at the sill.
        var conduit=P(19.934f,.229f,6.19f);
        y.Hose(new[]{conduit,conduit+X*.16f,conduit+P(.217f,-.041f,0),
            conduit+P(.239f,-.177f,0),conduit+P(.28f,-.231f,.009f),conduit+P(.574f,-.251f,.032f)},.061f,"726246",7,0);
        y.Tube(conduit+P(.514f,-.196f,.026f),conduit+P(.532f,-.191f,.026f),.077f,.081f,edge,0,9);
        y.Brush(Leaf.Leak,conduit+P(.673f,-.238f,.226f),X*1.131f,Z*.989f,"76634a",0,0,Y,drape:true);
        for(int j=0;j<11;j++){
            var p=Rooted(y.R(19.517f,20.192f),y.R(6.848f,7.221f),.041f);
            Grass(y,p,y.R(.26f,.561f),1145+j,j%4==2?Leaf.Dock:Leaf.Rush,j%4==1);
        }
    }

    static void FanHousing(Yard y){
        const string metal="737565",frame="484d43",belt="685947",pale="8a846c";
        // The fan on the hatchery's inner wall exhausts through a short
        // sheet-metal hood. Corroded runoff has discoloured its lower course.
        var p=P(17.482f,2.241f,-9.114f);
        y.BoxQ(p+P(0,.994f,-.336f),P(2.236f,.057f,.791f),Quaternion.Euler(-12,0,0),frame,4);
        for(int k=-1;k<=1;k+=2){
            var at=p+X*.996f*k+P(0,.938f,-.023f);
            y.Blade(at,at-Z*.638f-Y*.116f,at-Y*.351f,metal,true,X*k);
            y.Rod(at-Z*.586f-Y*.123f,at-Y*.447f,.041f,belt,0);
        }
        y.Brush(Leaf.Streak,p+P(-.048f,-1.571f,.073f),X*1.863f,Y*1.179f,"77452c",0,0,-Z);
        // East return. Girts interrupt the sheets, with a shut winter vent
        // and a disconnected feed duct leading to the runoff.
        var sill=P(23.562f,.172f,-1.881f);
        y.Box(sill,P(.163f,.397f,14.024f),belt,1,step:3.56f);
        y.Box(sill+Y*.197f,P(.173f,.038f,14.071f),pale,0,step:3.64f);
        y.Box(sill+Y*3.224f,P(.136f,.143f,14.615f),frame,0,step:3.66f);
        for(int i=0;i<7;i++){
            var a=P(23.543f,1.844f,-8.739f+i*2.279f);
            y.Box(a,P(.122f,3.597f,.118f),i%3==1?metal:frame,0,step:2.29f);
            if(i!=2&&i!=4)continue;
            var c=a+P(.04f,.211f,.943f);
            y.Box(c,P(.151f,1.114f,1.453f),frame,0);
            y.Plane(c+X*.08f,-Z*1.334f,Y*1.009f,"2d342c");
            for(int k=0;k<7;k++){
                var strip=c+P(.132f,.414f-k*.141f,0);
                y.BoxQ(strip,P(.172f,.038f,1.326f),Quaternion.Euler(0,0,34),k%5==1?"846f58":metal,0);
            }
            y.Brush(Leaf.Streak,c+P(-.059f,-1.079f,0),Z*1.336f,Y*1.117f,"866646",0,0,X);
        }
        var desc=P(23.701f,3.415f,-6.124f);
        y.Hose(new[]{desc-X*.165f,desc-Y*.177f,desc-Y*2.102f,desc+P(.092f,-2.284f,.102f),
            desc+P(.19f,-2.432f,.243f),desc+P(.21f,-2.814f,.257f)},.087f,"795f43",8,0);
        for(int i=0;i<3;i++){
            var seat=desc-Y*(.272f+.723f*i);
            y.Box(seat-X*.104f,P(.206f,.094f,.136f),frame,0);
            y.Tube(seat-Y*.049f,seat+Y*.048f,.103f,.104f,metal,0,8);
        }
        // Braced clerestory above the front opening and one cracked sash.
        var vent=P(18.119f,4.264f,5.273f);
        y.Box(vent,P(2.846f,1.012f,.134f),frame,0,step:1.58f);
        y.Plane(vent+Z*.073f,X*2.693f,Y*.924f,"282b24");
        for(int i=0;i<5;i++)y.BoxQ(vent+P(0,.329f-i*.154f,.132f),P(2.669f,.027f,.238f),Quaternion.Euler(21,0,0),metal,0,step:2.81f);
        y.Box(vent+Z*.194f,P(.094f,1.161f,.119f),belt,0);
        y.Box(P(18.1f,.133f,5.26f),P(10.695f,.382f,.125f),"77755c",1,step:3.691f);
        for(int j=0;j<5;j++){
            float x=12.966f+j*2.581f;
            y.Box(P(x,1.86f,5.274f),P(.114f,3.687f,.144f),j%2==0?frame:belt,0,step:2.11f);
        }
        var box=P(21.652f,1.753f,5.327f);
        y.Box(box,P(1.499f,.961f,.179f),frame,0);
        y.Plane(box+Z*.093f,X*1.404f,Y*.868f,"272c26",11);
        for(int j=0;j<3;j++)y.Box(box+P(.458f*j-.459f,0,.094f),P(.034f,.877f,.073f),pale,0);
        y.Rod(box+P(-.736f,-.42f,.171f),box+P(.684f,.273f,.171f),.046f,"795237",2,depth:.202f);
        y.Brush(Leaf.Streak,box-Y*.839f-Z*.078f,-X*1.113f,Y*.747f,"735235",0,0,Z);
        for(int j=0;j<11;j++)Grass(y,Rooted(y.R(20.854f,23.113f),y.R(5.274f,5.735f)),y.R(.389f,.714f),1263+j,j%3==0?Leaf.Dock:Leaf.Bend,false);
    }
}
}
