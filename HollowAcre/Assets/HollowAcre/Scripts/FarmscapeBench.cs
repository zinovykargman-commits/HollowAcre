using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void BenchAndDrawers(Yard y){
        const string wood="856a45",iron="4d5546",edge="676b53",tan="a88960",dark="3b3830";
        // The left bay is open to a physical crouch. Only the planked top,
        // feet and drawer cupboard obstruct the movement capsule.
        var home=P(-18.857f,.004f,-14.48f);
        Vector3 T(float x,float h,float z)=>home+P(x,h,z);
        y.Barrier(T(.013f,1.093f,0),P(3.97f,.097f,1.04f));
        for(int k=0;k<4;k++){
            var c=T(.013f,1.097f,-.395f+k*.264f);
            y.Box(c,P(3.95f,.09f,.259f),k==0?tan:k==2?"8e734e":wood,2,scale:.695f,rough:.56f,step:2.02f);
            if(k==0)for(int j=0;j<4;j++){
                var b=c+X*(j*1.206f-1.829f);
                y.Tube(b+Y*.043f,b+Y*.048f,.018f,.017f,"5e5847",0,6);
            }
        }
        for(int s=-1;s<=1;s+=2){
            var post=T(-1.846f,.552f,s*.407f);
            y.Box(post,P(.128f,1.066f,.111f),iron,0,true);
            y.Box(post-Y*.514f,P(.179f,.062f,.167f),edge,0);
            y.Box(post-Y*.332f,P(.199f,.06f,.136f),dark,0);
            y.Box(post+Y*.462f,P(.194f,.063f,.146f),edge,0);
            y.Box(T(-.526f,1.027f,s*.392f),P(2.739f,.055f,.074f),iron,0);
        }
        y.Rod(T(-1.848f,.964f,-.417f),T(-1.848f,.227f,.399f),.076f,iron,0);
        y.Box(T(-.523f,.295f,.419f),P(2.798f,.271f,.044f),wood,2);
        y.Box(T(-.088f,1.239f,.477f),P(3.787f,.227f,.081f),wood,13,step:2.14f);
        // Rear tool rail is supported by the old window mullions. Gaps and
        // empty hooks on one side correspond to tools abandoned on the bench.
        y.Box(T(-.021f,1.506f,.494f),P(3.696f,.119f,.069f),"756046",13,step:1.923f);
        for(int j=0;j<9;j++){
            var a=T(-1.726f+.41f*j,1.501f,.453f);
            y.Hose(new[]{a+Z*.004f,a-Z*.063f+Y*.003f,a-Z*.073f+Y*.024f},.0077f,"856f4f",5,0);
            y.Tube(a+Z*.004f,a-Z*.005f,.017f,.017f,"5f523f",0,6);
            if(j==0||j==3||j==5||j==7)continue;
            var peg=a-Z*.043f;
            if(j==2){SlipPliers(y,peg);continue;}
            if(j==6){Adjustable(y,peg);continue;}
            float len=j==1?.259f:j==4?.183f:.291f;
            float r=j==4?.019f:.023f;
            var high=peg-Y*(r-.014f);
            y.Hoop(high,X*r,Y*r,.0077f,"837d6b",10,4);
            var low=high-Y*len+X*(.014f*Mathf.Sin(j*23));
            y.Rod(high-Y*(r*.899f),low,.023f,"746a57",0,depth:.012f);
            y.Rod(high-Y*.046f-Z*.0063f,low+Y*.031f-Z*.0063f,.011f,"625a47",3,depth:.0016f);
            y.Hoop(low-Y*r,X*(r*1.4f),Y*(r*1.471f),.0106f,"736f5c",9,4,0,16,194);
        }
        var drawers=T(1.29f,0,-.066f);
        y.Barrier(drawers+Y*.519f,P(1.087f,1.031f,.83f));
        y.Box(drawers+P(0,.502f,.346f),P(1.116f,.988f,.132f),dark,0);
        for(int s=-1;s<=1;s+=2)y.Box(drawers+P(.539f*s,.52f,.001f),P(.062f,1.032f,.843f),iron,0);
        y.Box(drawers+Y*.331f,P(1.032f,.557f,.763f),edge,3);
        y.Box(drawers+Y*.069f,P(1.157f,.121f,.811f),dark,0);
        for(int i=0;i<2;i++){
            var face=drawers+P(-.252f+.509f*i,.353f,-.382f);
            y.Press(face,X*.505f,Y*.448f,.017f,.023f,i==1?"5c644f":"5c614e",iron,3);
            y.Box(face+P(i==1?-.188f:.19f,.127f,-.037f),P(.096f,.022f,.031f),"857057",0);
        }
        y.Box(drawers+P(0,.816f,.005f),P(1.116f,.032f,.806f),dark,0);
        for(int k=0;k<2;k++)SlidingDrawer(y,drawers+Y*(.928f-k*.218f),k);
        // Bench-mounted vice cast in two halves, turned screw and a loose
        // cross pin in the slide. Feet meet the top at 1.146 m.
        var vice=T(-1.541f,1.144f,-.271f);
        y.Tube(vice,vice+Y*.061f,.187f,.155f,iron,0,12);
        y.Tube(vice+Y*.048f,vice+Y*.142f,.132f,.109f,"697365",0,12);
        y.Box(vice+Y*.156f,P(.157f,.106f,.329f),"757966",0);
        for(int k=-1;k<=1;k+=2){
            var a=vice+Y*.233f+Z*k*.093f;
            y.Box(a,P(.189f,.15f,.097f),"525e50",3);
            y.Box(a+Y*.061f-Z*(k*.039f),P(.204f,.064f,.034f),"96947c",0);
        }
        var bore=vice+P(0,.162f,-.27f);
        y.Tube(bore+Z*.13f,bore,.031f,.031f,"8b826b",0,8);
        y.Tube(bore+Z*.044f,bore-Z*.007f,.047f,.046f,"695e49",0,8);
        var axis=P(.521f,.854f,0);
        y.Tube(bore-axis*.174f,bore+axis*.104f,.013f,.012f,"a79c7f",0,7);
        y.Tube(bore-axis*.179f,bore-axis*.152f,.023f,.022f,iron,0,7);
        // An open spanner, old pump oiler and a stained service sheet.
        Spanner(y,T(-.816f,1.154f,-.272f),Quaternion.AngleAxis(21,Y),.332f);
        var oiler=T(-.372f,1.143f,.141f);
        Casting(y,oiler,Y,"91442c",3,11,0,.09f,.017f,.104f,.164f,.102f,.203f,.057f,.213f,.032f);
        var nozzle=oiler+Y*.222f;
        y.Hose(new[]{nozzle,nozzle+P(.044f,.074f,.036f),nozzle+P(.192f,.168f,.039f),
            nozzle+P(.229f,.152f,.043f)},.014f,"9c8453",6,0,end:.317f);
        y.Hoop(oiler+P(-.114f,.124f,-.012f),X*.065f,Y*.084f,.011f,"805535",9,5,0,53,248);
        Documents(y,T(.441f,1.169f,-.174f),X,Z,Print.Service,.313f);
        y.Brush(Leaf.Leak,T(-1.091f,1.146f,.073f),X*.653f,Z*.439f,"624e33",0,0,Y);
        y.ShadePatch(home,2.68f,.911f,.693f);
    }

    static void SlidingDrawer(Yard y,Vector3 center,int index){
        const string dark="494032",edge="766148",lining="665539";
        var grab=center-Z*.532f;
        var face=center-Z*.411f;
        y.Mechanism(index==0?"Tool drawer":"Parts drawer","drawer",center,grab,-Z*(index==0?.381f:.333f),
                    Quaternion.identity,.369f,part=>{
            part.Box(center-Y*.082f,P(.963f,.022f,.778f),lining,2,true);
            part.Box(center+Z*.341f,P(.969f,.159f,.038f),dark,2);
            for(int k=-1;k<=1;k+=2){
                var wall=center+X*.483f*k;
                part.Box(wall,P(.036f,.161f,.752f),edge,2);
                part.Box(wall+X*.02f*k,P(.011f,.043f,.746f),"615d4e",0);
            }
            part.Box(face,P(1.035f,.191f,.043f),"535847",0,true);
            part.Press(face-Z*.022f,X*1.005f,Y*.168f,.011f,.011f,index==0?"687055":"606749","414639",3);
            part.Hose(new[]{grab+P(-.129f,0,.093f),grab-X*.123f,grab+X*.123f,grab+P(.128f,0,.093f)},.017f,"a78f5c",7,0);
            part.Box(face+P(.366f,.018f,-.038f),P(.133f,.05f,.009f),"393c32",0);
            part.Plane(face+P(.366f,.018f,-.044f),-X*.109f,Y*.033f,"a69269",0);
            if(index==0){
                Spanner(part,center+P(.03f,-.063f,-.26f),Quaternion.AngleAxis(-18,Y),.395f);
                Spanner(part,center+P(.098f,-.062f,-.06f),Quaternion.AngleAxis(7,Y),.278f);
                for(int j=0;j<3;j++){
                    var end=center+P(-.39f+.072f*j,-.048f,-.319f+.03f*j);
                    part.Tube(end,end+Z*.133f,.022f,.024f,j==1?"af793b":"874129",3,8);
                    part.Tube(end+Z*.124f,end+Z*(.243f+.033f*j),.008f,.007f,"a99d7c",0,6);
                }
                part.Box(center+P(.264f,-.029f,-.063f),P(.014f,.105f,.578f),edge,2);
                for(int i=0;i<6;i++){
                    var a=center+P(.312f+.088f*(i%2),-.067f,-.267f+.107f*(i/2));
                    part.Tube(a,a+Y*.022f,.034f,.032f,i%3==0?"9b7443":"948873",0,6);
                    part.Tube(a+Y*.02f,a+Y*.079f,.014f,.014f,"7c715c",0,7);
                }
            }else{
                part.Box(center+P(.08f,-.036f,-.166f),P(.617f,.048f,.341f),"584337",2,yaw:-6);
                part.Box(center+P(.107f,.003f,-.137f),P(.522f,.033f,.308f),"c8aa72",1,yaw:8);
                part.Box(center+P(.029f,.025f,-.188f),P(.556f,.023f,.304f),"b5a177",1,yaw:-11);
                for(int i=0;i<4;i++){
                    var nut=center+P(-.361f+.036f*Mathf.Sin(i),-.052f,-.3f+.093f*i);
                    part.Hoop(nut,X*.043f,Z*.043f,.011f,i==2?"998565":"947142",8,5);
                }
            }
        });
    }
    static void Spanner(Yard y,Vector3 middle,Quaternion turn,float distance){
        var axis=turn*X;
        var across=turn*Z;
        var a=middle-axis*distance*.44f;
        var b=middle+axis*distance*.453f;
        y.Rod(a+axis*.029f,b-axis*.031f,.029f,"918975",0,depth:.014f);
        y.Hoop(a,axis*.032f,across*.033f,.011f,"888571",9,5);
        y.Hoop(b,axis*.043f,across*.042f,.013f,"96917b",9,5,0,47,248);
    }
}
}
