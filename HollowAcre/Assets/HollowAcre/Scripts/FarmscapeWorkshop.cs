using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void Gumboot(Yard y,Vector3 origin,Quaternion rotation,string tone,bool turned){
        Vector3 A(float x,float h,float z)=>origin+rotation*P(x,h,z);
        Vector4 S(float h,float w,float length,float z)=>new Vector4(h,w,length,z);
        // The toe stays low, the back of the sole meets the heel and the
        // reinforced shaft flares at the opening. The inside of the cuff is dark.
        y.Loft(origin,rotation,new[]{
            S(.008f,.061f,.148f,.065f),S(.023f,.073f,.164f,.072f),
            S(.042f,.073f,.162f,.072f),S(.055f,.065f,.153f,.071f)
        },"262822",0,10,.759f);
        y.Loft(origin,rotation,new[]{
            S(.051f,.067f,.154f,.072f),S(.074f,.069f,.157f,.071f),
            S(.113f,.062f,.128f,.048f),S(.15f,.057f,.079f,.003f),
            S(.184f,.062f,.078f,-.008f),S(.277f,.072f,.088f,-.014f),
            S(.385f,.084f,.102f,turned?-.014f:-.002f),S(.391f,.079f,.094f,-.007f)
        },tone,0,11,.761f,.002f,.522f);
        y.Loft(origin,rotation,new[]{
            S(.392f,.079f,.094f,-.007f),S(.339f,.071f,.086f,-.009f),S(.316f,.001f,.001f,-.009f)
        },"252921",0,11,.74f);
        y.Loft(origin,rotation,new[]{S(.341f,.085f,.102f,-.009f),S(.372f,.087f,.104f,-.007f)},
            "9a8256",0,11,.78f);
        y.BoxQ(A(0,.009f,-.041f),P(.107f,.019f,.089f),rotation,"2a2822",0);
        for(int i=0;i<4;i++)y.BoxQ(A(0,.011f,.077f+i*.036f),P(.116f,.016f,.019f),rotation,"262822",0);
    }
    static void Washbench(Yard y){
        const string edging="7e816f",green="696f5a",steel="8b8d7c",rust="6f462f",dark="404138",porcelain="b9af8f";
        Vector3 origin=P(-21.94f,0,4.63f);
        Vector3 A(float x,float h,float z)=>origin+P(x,h,z);
        y.Barrier(origin+Y*.43f,P(2.487f,.88f,.741f));
        y.Box(A(0,.44f,0),P(2.407f,.671f,.657f),dark,3);
        y.Box(A(.536f,.817f,0),P(1.384f,.172f,.674f),dark,3);
        y.Box(A(0,.083f,0),P(2.47f,.153f,.699f),green,0);
        for(int j=0;j<4;j++){
            var front=A(-.89f+.593f*j,.517f,-.329f);
            y.Press(front,X*.573f,Y*.72f,.016f,.019f,j%2==1?"667261":"5b6758",edging,3);
            var hand=front+P(j%2==0?.213f:-.213f,.19f,-.018f);
            y.Hose(new[]{hand+Y*.084f,hand+Y*.079f-Z*.056f,hand-Y*.079f-Z*.056f,hand-Y*.084f},.013f,steel,5,0);
        }
        // Enamel basin sits inside an actual cut in the wood, with a depressed
        // waste grate, copper risers and a long worn gooseneck tap.
        y.Box(A(.521f,.935f,0),P(1.474f,.123f,.779f),"8e7b5f",13,scale:.719f);
        y.Box(A(-1.169f,.935f,0),P(.179f,.122f,.775f),"7d725c",13);
        y.Box(A(-.639f,.796f,0),P(.884f,.064f,.652f),dark,0);
        Vector4 Rim(float h,float u,float v)=>new Vector4(h,u,v,0);
        y.Loft(A(-.639f,0,0),Quaternion.identity,new[]{
            Rim(1.002f,.424f,.342f),Rim(1.006f,.391f,.298f),Rim(.982f,.374f,.279f),
            Rim(.911f,.36f,.263f),Rim(.858f,.343f,.246f),Rim(.839f,.291f,.214f),
            Rim(.832f,.065f,.063f),Rim(.825f,.049f,.049f)
        },"bbb199",0,16,.388f,0,.417f,.919f);
        for(int s=-1;s<=1;s+=2) {
            y.Box(A(-.642f,.922f,.335f*s),P(1.005f,.159f,.091f),porcelain,0);
            y.Box(A(-.642f+.412f*s,.936f,0),P(.082f,.126f,.633f),porcelain,0);
            var faucet=A(-.639f+s*.107f,.987f,.327f);
            y.Tube(faucet,faucet+Y*.107f,.034f,.029f,steel,0,7);
            y.Tube(faucet+Y*.101f,faucet+Y*.13f,.042f,.036f,s>0?"70564b":"576666",0,7);
            y.Rod(faucet+Y*.117f-X*.047f,faucet+Y*.121f+X*.047f,.021f,dark,0);
        }
        var drain=A(-.641f,.829f,.001f);
        y.Tube(drain,drain+Y*.006f,.073f,.068f,dark,0,9);
        for(int k=0;k<4;k++)y.Plane(drain+X*(k*.025f-.039f)+Y*.007f,X*.013f,-Z*.1f,edging,0);
        y.Hose(new[]{A(-.647f,.986f,.336f),A(-.647f,1.23f,.336f),A(-.647f,1.278f,.312f),
            A(-.647f,1.295f,.228f),A(-.647f,1.287f,.139f),A(-.647f,1.241f,.071f),
            A(-.647f,1.179f,.069f)},.022f,"ad9e7d",7,0,.341f);
        y.Tube(A(-.647f,1.175f,.069f),A(-.647f,1.214f,.069f),.029f,.028f,"786148",0,8);
        y.Box(A(0,1.172f,.373f),P(2.482f,.398f,.044f),green,3);
        // A shaded shelf light and narrow rack of service items.
        var shelf=A(0,1.737f,.172f);
        y.Box(shelf,P(2.642f,.056f,.367f),"8b704f",13);
        y.Box(shelf-Z*.174f+Y*.012f,P(2.651f,.087f,.032f),rust,0);
        for(int m=-1;m<2;m+=2){
            y.Rod(shelf+X*m*1.183f-Z*.136f,shelf+P(1.183f*m,-.292f,.192f),.047f,green,0);
            y.Rod(shelf+P(1.183f*m,.027f,.193f),shelf+P(1.183f*m,-.318f,.193f),.047f,green);
        }
        y.Box(A(.089f,1.653f,.087f),P(.773f,.132f,.167f),dark,3);
        y.Tube(A(-.248f,1.584f,.053f),A(.432f,1.584f,.053f),.027f,.027f,"dfbb83",-1,8,false,1.1f);
        y.Halo(A(.086f,1.572f,.038f),.636f,"ebb977",.128f);
        y.Hose(new[]{A(.389f,1.639f,.13f),A(.581f,1.512f,.288f),A(.624f,1.423f,.317f),
            A(.659f,1.353f,.339f),A(.659f,1.351f,.385f)},.015f,"443a32",4);
        y.Box(A(.659f,1.348f,.347f),P(.081f,.083f,.078f),edging,0);
        for(int j=0;j<6;j++){
            var item=A(-1.064f+j*.228f,1.765f,.181f+.063f*Mathf.Sin(j*1.746f));
            var r=j==3?.078f:j==5?.066f:.094f;
            var h=.218f+.071f*Mathf.Cos(j*2.531f);
            string c=j==0?"7a563c":j==2?"8b7748":j==4?"96916d":"695640";
            if(j==0||j==4){
                y.Box(item+Y*.161f,P(.177f,.316f,.21f),c,0);
                y.Box(item+Y*.315f,P(.181f,.018f,.22f),steel,0);
                y.Tube(item+P(.031f,.322f,0),item+P(.031f,.366f,0),.04f,.04f,dark,0,7);
                y.Press(item-Z*.106f+Y*.136f,X*.134f,Y*.131f,.004f,.003f,"a69d73",edging,1);
                for(int i=0;i<4;i++)y.Plane(item+P(0,.177f-.027f*i,-.111f),-X*(i==3?.054f:.102f),Y*.008f,"5e5c45");
                continue;
            }
            Casting(y,item,Y,c,0,8,0,r,h*.613f,r,h*.81f,r*.806f,h*.876f,r*.474f,h,r*.47f);
            y.Tube(item+Y*h,item+Y*(h+.035f),r*.534f,r*.51f,j%2==1?dark:rust,0,7);
            y.Tube(item+Y*(h*.178f),item+Y*(h*.501f),r*1.021f,r*1.021f,"b7aa82",3,8,capped:false);
        }
        var crate=A(.812f,1.765f,.139f);
        y.Box(crate+Y*.112f,P(.616f,.222f,.284f),"615f4a",3);
        y.Box(crate+Y*.233f,P(.641f,.042f,.299f),"7f7c61",0);
        y.Stamp(Print.Seals,crate+P(.028f,.105f,-.144f),X*.248f,Y*.107f,"d3c5a2",.096f);
        Documents(y,A(.861f,1.344f,.319f),X,Y,Print.Service,.271f);
        // A work rag, tin for loose washers and spanners on the right half.
        var cup=A(.399f,.995f,.206f);
        Casting(y,cup,Y,"8b7151",0,9,0,.068f,.152f,.067f,.159f,.073f,.163f,.061f,.143f,.058f);
        y.Tube(cup+Y*.126f,cup+Y*.132f,.059f,.058f,"282a22",-1,9);
        for(int j=-1;j<=1;j+=2){
            var r=cup+X*.029f*j;
            y.Rod(r+Y*.119f,r+P(.046f*j,.272f+j*.034f,.011f),.014f,steel);
            y.Rod(r+P(.043f*j,.269f+j*.034f,.01f),r+P(.063f*j,.37f+j*.034f,.015f),.033f,j==1?"793c29":"3c4738",0);
        }
        var bottom=A(.36f,1.004f,-.116f);
        for(int j=0;j<2;j++){
            var dir=Quaternion.AngleAxis(j==0?23:-14,Y)*X;
            var a=bottom+Z*(.135f*j)-X*(.237f*j);
            y.Rod(a+dir*.022f,a+dir*.216f,.023f,"6a6554",0,depth:.012f);
            y.Hoop(a,dir*.031f,Vector3.Cross(Y,dir)*.033f,.011f,steel,10,5,0,222,272);
            y.Hoop(a+dir*.236f,dir*.022f,Vector3.Cross(Y,dir)*.022f,.008f,steel,8,4);
            y.Plane(a+dir*.12f+Y*.009f,dir*.103f,Vector3.Cross(Y,dir)*.009f,"4c483b",0);
        }
        y.Brush(Leaf.Leak,A(.522f,.999f,-.078f),X*.587f,Z*.373f,"b49065",0,0,Y);
        for(int j=0;j<3;j++)y.Hoop(A(.581f+j*.052f,1.002f,.009f-.08f*j),X*.018f,Z*.018f,.0041f,"666153",8,4);
        Vector3 Rag(float u,float v){
            float wave=Mathf.Sin(20.19f*u+1.7f*v);
            float sag=.5f+.5f*Mathf.Sin(13.071f*u-.5f*v);
            float x=.686f+.434f*u+.064f*v-.024f*Mathf.Sin(v*5f);
            float z=.038f-.843f*Mathf.Min(.5f,v)+.081f*(u-.5f)*Mathf.Max(0,1-2*v);
            float y=1.021f+.014f*wave+.009f*sag;
            if(v<.5f)return A(x,y,z);
            float t=v*2-1;
            return A(x+.028f*t*wave,y-(.324f-.071f*sag)*t,z-.02f-.037f*t*wave-.033f*t);
        }
        y.Cloth(Rag,"ad9a78",12,6,.62f,.97f);
        var hem=new Vector3[13];
        for(int j=0;j<13;j++)hem[j]=Rag(j/12f,.94f)-Z*.004f;
        y.Hose(hem,.004f,"5c5647",4);
        Gumboot(y,A(.335f,.008f,-.557f),Quaternion.Euler(0,166,0),"756749",false);
        Gumboot(y,A(.694f,.093f,-.66f),Quaternion.Euler(0,-147,86),"695c3f",true);
        Washer(y,P(-18.71f,1.548f,4.763f));
    }

    static void Washer(Yard y,Vector3 c){
        const string frame="63584c",red="873c28",edge="7e6442";
        y.Box(c+Z*.149f,P(.307f,.814f,.169f),frame,0);
        y.Tube(c-Z*.251f,c+Z*.167f,.253f,.253f,"574432",0,15);
        y.Tube(c+Z*.058f,c+Z*.116f,.434f,.43f,edge,3,14);
        y.Tube(c-Z*.289f,c-Z*.229f,.427f,.428f,frame,0,16);
        y.Tube(c-Z*.306f,c-Z*.284f,.366f,.356f,"644131",3,15);
        y.Tube(c-Z*.353f,c-Z*.301f,.124f,.123f,edge,0,11);
        y.Rod(c-Z*.334f,c-Z*.361f-X*.259f-Y*.093f,.046f,"8c7a5b",0);
        y.Tube(c-Z*.363f-X*.257f-Y*.094f,c-Z*.481f-X*.257f-Y*.094f,.036f,.039f,"383931",0,7);
        var hose=new Vector3[47];
        for(int j=0;j<hose.Length;j++){
            float a=(j/(float)(hose.Length-1))*19.442f;
            hose[j]=c+(-X*Mathf.Cos(a)+Y*Mathf.Sin(a))*.347f+Z*(.034f-j*.0054f);
        }
        y.Hose(hose,.039f,red,5,0);
        y.Hose(new[]{hose[hose.Length-1],c+P(-.361f,-.009f,-.21f),c+P(-.392f,-.362f,-.255f),
            c+P(-.632f,-1.241f,-.415f),c+P(-.843f,-1.464f,-.488f),c+P(-1.071f,-1.501f,-.549f),
            c+P(-1.26f,-1.501f,-.812f),c+P(-1.327f,-1.501f,-1.088f),
            c+P(-1.183f,-1.501f,-1.34f),c+P(-.954f,-1.501f,-1.374f),c+P(-.724f,-1.501f,-1.234f)},.039f,red,6,0);
        var end=c+P(-.724f,-1.501f,-1.234f);
        var dir=P(.846f,0,.531f);
        y.Tube(end,end+dir*.104f,.049f,.049f,"9f7443",0,7);
        y.Tube(end+dir*.101f,end+dir*.223f,.043f,.028f,frame,0,7);
        y.Brush(Leaf.Leak,end+dir*.372f-Y*.036f,X*.921f,Z*.69f,"8d7462",0,0,Y);
    }
    static void PumpFloor(Yard y){
        // Oil, worn cement joints, grated channels and a low, painted splash
        // strip. All floor trim stays below the character's step threshold.
        const string green="61664e",slip="71624e";
        foreach(int s in new[]{-1,1}){
            var wall=P(-18.1f,.436f,-1.91f+s*6.907f);
            y.Plane(wall,X*(-s*10.376f),Y*.871f,green,1,.573f,.748f,2);
            y.Box(wall-Y*.348f,P(10.395f,.151f,.074f),"52493d",1,step:2.91f);
            y.Plane(wall+Y*.431f-Z*s*.015f,X*(-s*10.358f),Y*.044f,"a09278",0,step:3);
        }
        y.Plane(P(-23.286f,.434f,-1.91f),-Z*13.768f,Y*.868f,green,1,.57f,.744f,2.842f);
        for(int k=0;k<4;k++){
            var joint=P(-18.1f,.009f,-7.383f+k*3.453f);
            y.Plane(joint,X*10.349f,-Z*.012f,slip,0,1.03f,.581f,2.137f);
        }
        for(int j=0;j<3;j++){
            var joint=P(-20.59f+j*2.719f,.01f,-1.91f);
            y.Plane(joint,X*.013f,-Z*13.714f,"705f4d",0,.96f,.605f,2.216f);
        }
        Drain(y,P(-19.647f,.008f,-4.146f),Z,4.768f,.197f,68);
        Drain(y,P(-20.816f,.008f,3.28f),X,1.671f,.241f,24);
        y.Brush(Leaf.Leak,P(-20.764f,.014f,3.711f),X*2.167f,Z*1.372f,"64544a",0,0,Y);
        y.Brush(Leaf.Leak,P(-16.679f,.015f,-5.713f),X*2.336f,Z*3.403f,"755641",0,0,Y);
        var step=P(-19.387f,.015f,2.76f);
        for(int j=0;j<6;j++){
            var heel=step+P(.247f*j,.0005f*j,-.337f*j);
            var rotation=Quaternion.AngleAxis(18+j*7,Y);
            y.Brush(Leaf.Boot,heel,rotation*X*((j%2==0?1:-1)*.249f),rotation*(-Z*.418f),"705542",0,0,Y);
        }
    }
}
}
