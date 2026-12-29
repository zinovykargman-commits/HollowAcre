using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // The two walls do different jobs. The range end carries personal equipment.
    // The opposite bay is a small parts cage for the outgoing recovery crew.
    static void StationStores(Yard y,int side){
        var q=Quaternion.Euler(0,side*90,0);
        for(int j=0;j<10;j++){
            if(side<0&&j>3&&j<8)continue;
            var m=P(side*5.45f,0,-83.32f+j*.901f);
            y.Barrier(m+Y*1.181f,P(.75f,2.36f,.88f));
            if(j%3==0)y.Barrier(m+Y*2.575f,P(.84f,.38528f,.63f));
            bool cage=side>0&&j>=3&&j<=6;
            if(!cage){
                if((side<0&&j==2)||(side>0&&j==8))KitBay(y,m,q,side<0);
                else if(side>0&&j==7)ToolsCabinet(y,m,q);
                else Locker(y,m,q,j,side);
            }
            if(j%3==0){
                if(j==3||j==9&&side<0)Pack(y,m+Y*2.383f,q*Quaternion.Euler(0,side*8,0),.91f,j==9?"766652":"69694c");
                else HardCase(y,m+Y*2.361f,q,P(.797f,.414f,.644f),j==0?"7f7e69":"65705a",j==0?Print.Filters:Print.Seals,false);
            }
        }
        if(side>0)StoreCage(y);
    }
    static void Locker(Yard y,Vector3 m,Quaternion q,int k,int side){
        Vector3 A(float x,float h,float z)=>m+q*P(x,h,z);
        Vector3 u=q*X,b=q*Z;
        bool paired=k==1||side>0&&k==2;
        bool red=side<0&&k==3;
        string paint=red?"984731":k%2==0?"5a6763":"767c69";
        y.BoxQ(A(0,1.204f,.003f),P(.87f,2.251f,.704f),q,"4b554f",0,false,.563f,.63f,step:1.25f);
        y.BoxQ(A(0,.062f,0),P(.832f,.124f,.654f),q,"2b302a",3);
        y.BoxQ(A(0,2.331f,0),P(.892f,.059f,.739f),q,"8c8c77",3);
        y.Plane(A(0,1.211f,-.351f),-u*.827f,Y*2.149f,"1d221f");
        for(int j=0;j<(paired?2:1);j++){
            float w=paired?.391f:.784f;
            float x=paired?(j==0?-.204f:.204f):0;
            var p=A(x,1.209f,-.357f);
            y.Press(p,u*w,Y*2.089f,.011f,.023f,paint,"8b8d79",0,.327f,.51f);
            // Cold-pressed vent lips, a recessed finger well and folded catch.
            int n=paired?4:3;
            for(int l=0;l<n;l++){
                var s=A(x,1.948f+.054f*l,-.382f);
                y.Plane(s,-u*(w*.56f),Y*.022f,"242920");
                y.Plane(s+Y*.014f-b*.009f,-u*(w*.574f),Y*.021f+b*.018f,"8a8a76",0);
            }
            float xf=x+w*(paired?.291f:.338f);
            y.Press(A(xf,1.103f,-.382f),u*.079f,Y*.265f,.01f,.009f,"393c32","696d60",-1);
            var a=A(xf,1.084f,-.403f);
            y.Rod(a-Y*.085f,a+Y*.086f,.027f,"888877");
            y.BoxQ(a+Y*.124f,P(.039f,.037f,.038f),q,"9c9a8a",3);
            y.BoxQ(a-Y*.079f,P(.04f,.019f,.05f),q,"77796e",3);
            var label=A(x,1.677f,-.387f);
            y.BoxQ(label,P(.196f,.092f,.012f),q,"3b4136");
            var kind=(Print)((int)Print.Tool+(k*3+j+1)%6);
            y.Stamp(kind,label-b*.0077f,u*.174f,Y*.072f,"dfdbc2",.111f);
            for(int l=-1;l<=1;l+=2){
                float h=1.22f+l*.784f;
                y.BoxQ(A(x-w*.495f,h,-.38f),P(.028f,.093f,.031f),q,"838670",0);
            }
        }
        if(red){
            var p=A(0,1.439f,-.384f);
            y.Stamp(Print.Medic,p,u*.603f,Y*.245f,"eae1c1");
        }
        if(!paired&&k==0){
            var a=A(-.064f,.49f,-.383f);
            for(int j=0;j<3;j++)y.Plane(a+Y*.045f*j,-u*.405f,Y*.014f,"2d352d");
        }
    }
    static void KitBay(Yard y,Vector3 m,Quaternion q,bool left){
        Vector3 A(float x,float h,float z)=>m+q*P(x,h,z);
        var u=q*X;var v=q*Z;
        y.BoxQ(A(0,1.191f,.331f),P(.875f,2.308f,.054f),q,"434940",4);
        for(int i=-1;i<=1;i+=2){
            y.BoxQ(A(i*.422f,1.196f,0),P(.034f,2.294f,.686f),q,"68705e",3);
            y.BoxQ(A(i*.421f,1.186f,-.349f),P(.043f,2.314f,.032f),q,"757965",0);
        }
        foreach(float h in new[]{.128f,.523f,1.863f,2.33f}){
            y.BoxQ(A(0,h,0),P(.86f,.052f,.718f),q,"687063",3);
            y.BoxQ(A(0,h-.01f,-.361f),P(.86f,.071f,.031f),q,"838678",0);
        }
        y.Tube(A(-.411f,1.755f,-.017f),A(.413f,1.755f,-.017f),.019f,.019f,"818578",-1,8);
        var hook=A(-.012f,1.759f,-.023f);
        y.Hoop(hook,Y*.038f,v*.032f,.006f,"9e9b86",9,4,-1,-139,261);
        y.Rod(hook-Y*.015f,hook-Y*.132f,.014f,"818373");
        for(int k=-1;k<=1;k+=2)y.Rod(hook-Y*.096f,hook+u*(k*.298f)-Y*.183f,.025f,"695742",13,depth:.053f);
        Carrier(y,A(-.014f,.94f,-.055f),q*Quaternion.Euler(0,left?6:-5,0),left);
        Helmet(y,A(left?.145f:-.129f,1.898f,-.039f),q*Quaternion.Euler(0,left?26:-21,0),left);
        var bundle=A(left?-.23f:.213f,1.895f,-.11f);
        y.Loft(bundle,q,new[]{new Vector4(0,.116f,.116f,0),new Vector4(.019f,.13f,.141f,0),new Vector4(.142f,.126f,.149f,0),new Vector4(.173f,.114f,.139f,0),new Vector4(.181f,.001f,.001f,0)},"999175",12,10,.46f,.009f);
        if(left)HardCase(y,A(0,.157f,-.028f),q,P(.746f,.317f,.554f),"757658",Print.Spares,false);
        else{
            Pack(y,A(0,.164f,-.02f),q,.784f,"7d7254");
            // Unevenly drawn safety strap across one bay.
            y.Rod(A(-.404f,.877f,-.354f),A(.329f,.774f,-.346f),.026f,"998452",12,depth:.049f);
        }
    }
    static void Carrier(Yard y,Vector3 basePt,Quaternion q,bool olive){
        Vector3 A(float x,float h,float z)=>basePt+q*P(x,h,z);
        var u=q*X;var f=-(q*Z);
        string body=olive?"787b55":"717361",canvas=olive?"aba272":"938e73";
        y.Loft(basePt,q,new[]{new Vector4(-.02f,.205f,.138f,0),new Vector4(.022f,.247f,.151f,.004f),
              new Vector4(.166f,.25f,.154f,.012f),new Vector4(.321f,.233f,.136f,.007f),new Vector4(.475f,.169f,.121f,0),
              new Vector4(.521f,.147f,.096f,0),new Vector4(.532f,.006f,.015f,0)},body,12,12,.53f,.008f,.87f);
        for(int s=-1;s<=1;s+=2){
            float a=s*.132f;
            y.Rod(A(a,.444f,-.094f),A(a,.649f,-.042f),.075f,canvas,12,depth:.033f);
            y.Rod(A(a,.649f,-.042f),A(a,.683f,.079f),.074f,canvas,12,depth:.033f);
            y.Rod(A(a,.683f,.079f),A(a,.445f,.115f),.074f,canvas,12,depth:.033f);
            y.BoxQ(A(a,.517f,-.092f),P(.09f,.041f,.04f),q,Rail,3);
            y.BoxQ(A(s*.243f,.183f,.02f),P(.053f,.253f,.187f),q,canvas,12);
            for(int k=0;k<3;k++)y.BoxQ(A(s*.258f,.104f+k*.068f,.02f),P(.033f,.022f,.175f),q,"534f3f",12);
        }
        y.Press(A(0,.298f,-.155f),u*.341f,Y*.315f,.018f,.017f,body,canvas,12);
        for(int row=0;row<3;row++)y.BoxQ(A(0,.284f+row*.042f,-.18f),P(.315f,.021f,.014f),q,canvas,12);
        for(int k=-1;k<=1;k++){
            float x=k*.114f;
            y.BoxQ(A(x,.118f,-.184f),P(.107f,.213f,.084f),q,body,12);
            y.Press(A(x,.161f,-.228f),u*.103f,Y*.094f,.006f,.012f,canvas,"80795a",12);
            y.BoxQ(A(x,.09f,-.231f),P(.029f,.063f,.02f),q,"4c4f3b",12);
            y.BoxQ(A(x,.105f,-.244f),P(.042f,.032f,.016f),q,"878069",3);
        }
        y.Stamp(Print.Seals,A(.035f,.42f,-.176f),u*.13f,Y*.043f,"ddd2ac",.035f);
    }
    static void Helmet(Yard y,Vector3 p,Quaternion q,bool olive){
        Vector3 A(float x,float h,float z)=>p+q*P(x,h,z);
        string shell=olive?"a4a27a":"737b6a";
        var curve=new[]{new Vector4(0,.148f,.174f,0),new Vector4(.037f,.158f,.197f,-.012f),
            new Vector4(.065f,.163f,.193f,-.012f),new Vector4(.143f,.141f,.164f,-.007f),
            new Vector4(.191f,.09f,.117f,.001f),new Vector4(.211f,.036f,.061f,.003f),
            new Vector4(.217f,.002f,.003f,0)};
        y.Loft(p,q,curve,shell,3,14,.94f,.001f,.71f,1.12f);
        y.Hoop(A(0,.036f,-.013f),q*X*.153f,q*Z*.193f,.008f,"353831",16,4);
        y.BoxQ(A(0,.084f,-.199f),P(.088f,.081f,.02f),q,"393e37",10);
        y.BoxQ(A(0,.091f,-.209f),P(.051f,.03f,.024f),q,"6e6f5e",0);
        for(int k=-1;k<=1;k+=2)y.BoxQ(A(.153f*k,.066f,0),P(.025f,.068f,.124f),q,Rail,12);
        y.Bend(A(-.107f,.062f,-.125f),A(-.177f,-.007f,-.358f),A(.093f,.037f,-.134f),.008f,"605b47",8,4);
    }
    static void ToolsCabinet(Yard y,Vector3 m,Quaternion q){
        Vector3 A(float x,float h,float z)=>m+q*P(x,h,z);
        y.BoxQ(A(0,1.198f,0),P(.873f,2.287f,.71f),q,"6a745e",0);
        y.Plane(A(0,1.214f,-.358f),-(q*X)*.815f,Y*2.05f,"202825");
        for(int j=0;j<7;j++){
            float h=.37f+j*.281f;
            var face=A(0,h,-.363f);
            y.Press(face,q*X*.782f,Y*.265f,.011f,.027f,j==4?"915338":"687066","969883",0);
            y.BoxQ(A(.101f,h+.05f,-.411f),P(.35f,.028f,.046f),q,"a59977",0);
            y.Stamp((Print)((int)Print.Tool+j%6),A(-.222f,h,-.395f),q*X*.181f,Y*.083f);
        }
        y.BoxQ(A(0,2.328f,0),P(.891f,.064f,.745f),q,"8a8e78",3);
    }
    static void HardCase(Yard y,Vector3 basePt,Quaternion q,Vector3 size,string paint,Print tag,bool detailed) {
        float w=size.x,h=size.y,d=size.z;
        Vector3 u=q*X,front=-(q*Z);
        Vector3 A(float x,float a,float z)=>basePt+q*P(x*w,a*h,z*d);
        y.BoxQ(A(0,.47f,0),P(w*.96f,h*.91f,d*.94f),q,paint,3,false,.39f,.672f);
        y.BoxQ(A(0,.854f,0),P(w*.99f,h*.046f,d*.98f),q,"33382f",0);
        y.BoxQ(A(0,.921f,0),P(w,h*.114f,d),q,paint,0);
        y.BoxQ(A(0,.066f,0),P(w*.984f,h*.079f,d*.98f),q,"494c3f",3);
        for(int s=-1;s<=1;s+=2){
            y.BoxQ(A(s*.446f,.485f,0),P(.043f,h*.939f,d+.012f),q,"45493d",0);
            y.BoxQ(A(s*.312f,.793f,-.493f),P(.068f,h*.224f,.032f),q,"494c40",0);
            y.BoxQ(A(s*.312f,.797f,-.497f),P(.05f,h*.157f,.034f),q,"989782",3);
            if(detailed){
                var b=A(s*.486f,.641f,0);
                y.BoxQ(b,P(.024f,.133f,d*.34f),q,"34382f");
                y.Rod(b+q*P(.035f*s,.016f,d*.135f),b+q*P(.035f*s,.016f,-d*.135f),.028f,"898473");
                for(int j=0;j<3;j++)y.BoxQ(A(s*.484f,.233f+.108f*j,.01f),P(.024f,.025f,d*.712f),q,"6e7360",0);
            }
        }
        var label=A(0,.446f,-.471f)+front*.003f;
        float tw=Mathf.Min(.42f,w*.55f);
        y.Stamp(tag,label,u*tw,Y*Mathf.Min(h*.381f,tw*.344f),"e6dcbf",.055f);
        y.Press(A(0,.981f,0),u*w*.63f,q*Z*d*.531f,.025f,.013f,paint,"707966",3);
    }
    static void SupplyChest(Yard y,Vector3 p,float w,float h,float d,string color,Print id,float yaw=0){
        y.Barrier(p+Y*h*.5f,P(w,h*.896f,d));
        HardCase(y,p,Quaternion.Euler(0,yaw,0),P(w,h,d),color,id,true);
    }
    static void Pack(Yard y,Vector3 p,Quaternion q,float size,string c){
        Vector3 A(float x,float h,float z)=>p+q*P(x,h,z)*size;
        var r=new[]{new Vector4(.002f,.289f,.189f,0),new Vector4(.059f,.382f,.236f,.018f),
            new Vector4(.148f,.402f,.268f,.019f),new Vector4(.292f,.371f,.237f,.009f),
            new Vector4(.362f,.325f,.179f,0),new Vector4(.393f,.255f,.107f,0),new Vector4(.407f,.071f,.003f,0)};
        for(int k=0;k<r.Length;k++)r[k]*=size;
        y.Loft(p,q,r,c,12,12,.617f,.009f);
        for(int s=-1;s<=1;s+=2){
            float k=.193f*s;
            y.Rod(A(k,.023f,-.197f),A(k,.203f,-.266f),.041f,"373c2f",12,depth:.024f);
            y.Rod(A(k,.194f,-.266f),A(k,.357f,-.174f),.042f,"373c2f",12,depth:.027f);
            y.Rod(A(k,.351f,-.169f),A(k,.404f,.033f),.043f,"373c2f",12,depth:.021f);
            y.BoxQ(A(k,.205f,-.269f),P(.06f,.044f,.021f),q,"81806a",3);
        }
        y.Bend(A(-.207f,.397f,0),A(.051f,.564f,.048f),A(.212f,.392f,.018f),.015f,"56533f",7,4);
        y.Press(A(0,.178f,-.264f),q*X*.259f*size,Y*.147f*size,.017f,.032f,c,"918564",12);
    }
    static void StoreCage(Yard y){
        var q=Quaternion.Euler(0,90,0);
        var c=P(5.45f,0,-79.2655f);
        Vector3 A(float x,float h,float z)=>c+q*P(x,h,z);
        y.BoxQ(A(0,1.178f,.336f),P(3.587f,2.319f,.052f),q,"454f45",4);
        for(int k=0;k<4;k++){
            float h=.137f+k*.724f;
            y.BoxQ(A(0,h,.012f),P(3.578f,.056f,.676f),q,"616c62",3);
            y.BoxQ(A(0,h,-.339f),P(3.593f,.078f,.05f),q,"8e937d",0);
        }
        for(int k=-2;k<=2;k++){
            y.BoxQ(A(k*.887f,1.203f,-.34f),P(.058f,2.316f,.054f),q,"a0a286",3);
            y.BoxQ(A(k*.887f,1.215f,.293f),P(.063f,2.304f,.07f),q,"777b65",3);
        }
        y.BoxQ(A(0,2.322f,.018f),P(3.608f,.069f,.759f),q,"777f74",3);
        HardCase(y,A(1.302f,.164f,0),q,P(.739f,.572f,.554f),"646d48",Print.Filters,false);
        HardCase(y,A(.438f,.164f,0),q,P(.806f,.577f,.556f),"794c37",Print.Cold,false);
        HardCase(y,A(-.439f,.164f,.011f),q,P(.804f,.571f,.539f),"7b7152",Print.Cold,false);
        Pack(y,A(-1.311f,.176f,-.044f),q,.948f,"686a4a");
        Pack(y,A(.46f,.895f,-.048f),q*Quaternion.Euler(0,3.5f,0),.914f,"927a5e");
        HardCase(y,A(-.419f,.891f,.013f),q,P(.778f,.471f,.543f),"606a58",Print.Medic,false);
        for(int j=0;j<3;j++){
            var t=A(1.075f+j*.247f,.91f,-.072f);
            y.Tube(t,t+Y*.436f,.101f,.106f,"85936e",3,10);
            y.Tube(t+Y*.41f,t+Y*.468f,.112f,.111f,Steel,0,9);
            y.Tube(t+Y*.268f,t+Y*.331f,.109f,.11f,"d9c8a0",0,10);
        }
        for(int i=0;i<5;i++){
            var h=A(-1.6f+i*.154f,.927f,-.021f);
            var r=q*Quaternion.Euler(0,0,i==4?-7:0);
            y.BoxQ(h+Y*.238f,P(.119f,.475f,.49f),r,i%2==0?"827556":"8c936f",3);
            y.BoxQ(h+Y*.377f-(r*Z)*.246f,P(.102f,.059f,.011f),r,"c2b899",0);
        }
        Pack(y,A(1.321f,1.624f,-.01f),q,.961f,"8e7754");
        HardCase(y,A(.43f,1.62f,0),q,P(.763f,.419f,.558f),"716957",Print.Spares,false);
        for(int j=0;j<3;j++){
            float x=-.295f-j*.604f;
            var m=A(x,1.807f,.025f);
            y.Tube(m+q*Z*.223f,m-q*Z*.2f,.171f,.185f,j==1?"7d8262":"a4926a",12,12);
            y.Hoop(m-q*Z*.206f,q*X*.121f,Y*.121f,.013f,"605a44",10,4);
            y.Hoop(m-q*Z*.207f,q*X*.058f,Y*.058f,.009f,"605a44",10,4);
        }
        // Welded doors retain the cases. One has been slid across the other.
        for(int k=0;k<2;k++){
            var m=A(k==0?.871f:-.479f,1.238f,-.399f-k*.056f);
            float width=1.711f;
            for(int s=-1;s<=1;s+=2){
                y.BoxQ(m+Y*(s*1.049f),P(width,.063f,.074f),q,"8d8f76",3);
                y.BoxQ(m+q*X*(s*.823f),P(.065f,2.105f,.071f),q,"a09d82",3);
            }
            y.BoxQ(m,P(width,.08f,.066f),q,"898975",3);
            y.BoxQ(m+q*P(-.665f,.011f,-.071f),P(.039f,.367f,.066f),q,"4b4e44",0);
            Diamond(y,m,q*X*1.629f,Y*2.052f,.114f,.007f,"5c6052");
        }
        y.Stamp(Print.Filters,A(-.55f,1.216f,-.508f),q*X*.48f,Y*.146f);
        var l=A(.32f,2.561f,-.655f);
        y.BoxQ(l,P(1.749f,.096f,.172f),q,Rail,3);
        y.BoxQ(l-Y*.067f,P(1.608f,.042f,.123f),q,"c5e0d2",rough:1.18f);
        for(int s=-1;s<2;s+=2)y.Rod(l+q*X*(s*.682f),l+q*X*(s*.683f)+Y*1.182f,.023f,"565d55");
    }
}
}
