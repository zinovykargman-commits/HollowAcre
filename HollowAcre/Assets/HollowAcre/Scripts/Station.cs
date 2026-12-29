using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;

namespace HollowAcre {
public static partial class Site {
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
    const string Steel="576566",Black="202927",Dry="c4a875",Painted="8b9380",Acid="e5aa47",Rim="b8c2ad";
    const string Rail="534f41", Pale="989984", Rubber="1c1d19", Enamel="495347";
    public static Yard Station(){
        var y=new Yard("01 / Forward station");
        Transform r=y.root;
        // A retrofit in an old workshop. Only three overhead tubes still run.
        y.Light(P(-.31f,2.78f,-76.4f),"f5f4e7",5.6f,5.1f);
        y.Light(P(-2.26f,2.23f,-73.39f),"accee2",3.48f,4.25f);
        y.Light(P(1.51f,2.7f,-73.48f),"e6cca1",1.72f,3.89f);
        y.Light(P(3.98f,2.697f,-74.21f),"fc5533",2.27f,3.74f);
        y.Light(P(-1.94f,1.54f,-76.68f),"ffbc65",1.3f,2.03f);
        y.Light(P(-4.39f,2.83f,-79.09f),"bbcdc6",2.84f,4.76f);
        y.Light(P(1.09f,2.92f,-81.749f),"c0d0c5",2.36f,5.11f);
        y.Light(P(.39f,2.13f,-82.726f),"ffefce",1.19f,4.29f);
        y.Light(P(2.51f,1.374f,-76.77f),"e8e7d4",.69f,2.56f);
        y.Box(P(0,-.155f,-78),P(12.6f,.3f,12.7f),"b9b4a8",1,true,.237f,.645f,step:.39f);
        y.Box(P(0,3.86f,-78),P(12.5f,.22f,12.65f),"5e5b50",15,false,.27f);
        for(int i=0;i<4;i++){
            Quaternion q=Quaternion.Euler(0,i*90,0);
            Vector3 mid=P(0,0,-78)+q*P(0,0,6.08f);
            y.BoxQ(mid+Y*1.9f,P(12.3f,3.8f,.24f),q,"ccbf9e",0,true,.294f);
            y.BoxQ(mid+Y*.59f-q*Z*.145f,P(12,1.18f,.055f),q,"616754",0);
            y.BoxQ(mid+Y*1.2f-q*Z*.16f,P(12,.042f,.035f),q,"6c6348");
            y.BoxQ(mid+Y*.096f-q*Z*.175f,P(12,.18f,.065f),q,Black);
            for(int j=-2;j<3;j++) {
                Vector3 col=mid+q*(X*(2.6f*j)-Z*.22f);
                y.BoxQ(col+Y*1.87f,P(.18f,3.74f,.18f),q,Steel,10);
                y.BoxQ(col+Y*.42f-q*Z*.06f,P(.23f,.84f,.14f),q,"936d36",10);
                y.BoxQ(col+Y*2.95f-q*Z*.037f,P(.28f,.13f,.20f),q,Rim);
            }
        }
        Overhead(y);
        for(int s=-1;s<=1;s+=2){
            // Inset drain and chipped safety paint. No emissive edges.
            float dx=s<0?-2.83f:3.29f;
            y.Box(P(dx,-.003f,-78),P(.158f,.007f,11.84f),"534e43",11,scale:1.5f);
            for(int z=0;z<6;z++)y.Box(P(dx,.001f,-83.74f+z*2.024f),P(.191f,.006f,.024f),Rail,10);
            for(int j=0;j<10;j++){
                float z=-83.32f+j*.901f;
                if(s<0&&j>3&&j<8)continue;
                float x=s*5.45f;
                var m=P(x,0,z);
                string paint=(j==8&&s>0||j==2)?"724d32":(j%3==1?"8a8d77":"6a7566");
                y.Box(m+Y*1.181f,P(.75f,2.36f,.88f),"565745",10,true);
                y.Box(m+Y*1.21f-X*s*.39f,P(.046f,2.16f,.795f),paint,10);
                y.Box(m+Y*1.14f-X*s*.422f-Z*.297f,P(.035f,.23f,.04f),Rim);
                for(int l=0;l<5;l++)y.Box(m-X*s*.415f+Y*(1.86f+l*.05f),P(.02f,.018f,.494f),Rubber);
                y.Box(m-X*s*.421f+Y*1.56f,P(.018f,.134f,.26f),"353328");
                Label(r,(s==1?"B":"A")+(j+1).ToString("00"),P(x-s*.435f,1.568f,z),.058f,"88816c",true,yaw:s*90);
                if(j%3==0)Crate(y,m+Y*2.36f,.84f,.43f,.63f,"8f8463");
            }
        }
        Dispatch(y);Counter(y);Egress(y);SpareParts(y);
        Crate(y,P(-4.89f,0,-74.3f),1.42f,.97f,1.09f);
        Crate(y,P(-4.74f,.97f,-74.37f),1.1f,.57f,.89f);
        Crate(y,P(-3.97f,0,-75.4f),1.24f,.71f,.96f,"807662");
        Crate(y,P(4.43f,0,-82.24f),1.03f,.63f,1.55f);
        y.Box(P(-5.69f,1.8f,-78.34f),P(.32f,2.99f,3.96f),"222923",10,true);
        y.Transfer(P(-5.495f,2.685f,-78.34f),Z*1.68f,Y*.351f,1033,1270,996,216);
        Label(r,"LEFT STICK     Move  /  Click to run\nRIGHT STICK    Snap turn\nRIGHT GRIP     Take weapon from rack\nRIGHT TRIGGER  Fire  /  Select on panel\nA              Release magazine\nLEFT GRIP      Pull a mag from your vest\n               Seat it, then rack the action\nX              Use  /  Hold for cryo or aid\nB              Headlamp\nY              Mission panel  /  Return",
            P(-5.5f,1.611f,-78.33f),.09f,"c4c0a6",false,TextAnchor.MiddleCenter,-90);
        Range.Backstop(y);
        y.Dump();return y;
    }
    static void Overhead(Yard y){
        for(int i=-1;i<=1;i++){
            float z=-78+i*3.68f+.88f;
            y.Box(P(0,3.57f,z),P(11.95f,.33f,.094f),Rail,10);
            y.Box(P(0,3.394f,z),P(11.95f,.044f,.24f),Rail,10);
            for(int s=-1;s<=1;s+=2)y.Rod(P(s*4.93f,3.41f,z),P(s*5.85f,2.48f,z),.13f,Rail,10);
        }
        // Insulated pipes at left, an offset air trunk at right with riveted joins.
        for(int i=0;i<3;i++){
            Vector3 a=P(-3.93f+.32f*i,3.079f,-83.94f);
            float d=i==1?.078f:.123f;
            y.Tube(a,a+Z*11.94f,d,d,i==1?"823d23":"898679",10);
            for(int u=0;u<6;u++)y.Tube(a+Z*(.53f+u*2.12f),a+Z*(.602f+u*2.12f),d+.021f,d+.021f,Steel);
        }
        var c=P(2.63f,3.055f,-78);
        y.Box(c,P(.91f,.531f,11.84f),"8e8e81",10,false,.287f);
        for(int i=-3;i<=3;i++){
            var p=c+Z*(1.697f*i);
            y.Box(p,P(.975f,.593f,.051f),Rail,10);
            for(int k=-1;k<=1;k+=2)y.Box(p+X*k*.471f+Y*.342f,P(.027f,.805f,.062f),Steel);
        }
        y.Box(P(-5.785f,3.351f,-74.41f),P(.398f,.389f,.37f),Rail,10);
        for(int i=0;i<4;i++){
            var p=P(-5.65f,3.25f+.058f*i,-74.41f);
            var b=P(-2.74f,3.29f,-74.09f+.082f*i);
            y.Wire(p,b,.24f+.151f*i,.023f,Rubber,13);
            y.Wire(b,P(2.22f,3.21f,-73.57f),.24f+.049f*i,.017f,i==1?"763820":Rubber,17);
        }
        LightBank(y,P(-.31f,2.882f,-76.41f),1.94f,"fff4db",3);
        LightBank(y,P(1.08f,3.036f,-81.86f),1.382f,"b0c6ba",1);
        LightBank(y,P(-4.337f,2.937f,-79.33f),1.197f,"a3b2ac",1);
        y.Wire(P(-1.22f,3.42f,-76.41f),P(-3.28f,3.19f,-76.96f),.211f,.026f,Rubber);
    }
    static void LightBank(Yard y,Vector3 p,float width,string tint,int tubes){
        y.Box(p+Y*.074f,P(width+.133f,.081f,.331f),"676854",10);
        for(int s=-1;s<2;s+=2){
            var q=p+s*X*width*.47f;
            y.Box(q,P(.067f,.126f,.305f),Rail,10);
            y.Rod(q+Y*.116f,new Vector3(q.x,3.759f,q.z),.018f,Black);
            y.BoxQ(p+Z*s*.161f+Y*.032f,P(width+.157f,.132f,.028f),Quaternion.Euler(s*-26,0,0),"797967",10);
        }
        for(int j=-1;j<=1;j++){
            var a=p+Z*j*.078f;
            y.Tube(a-X*width*.467f,a+X*width*.467f,.021f,.021f,tubes==1&&j!=0?"5e6059":tint,-1,10,false,tubes==1&&j!=0?.73f:1.1f);
        }
        y.Halo(p-Y*.023f,.984f,tint,.101f);
    }
    static void Dispatch(Yard y){
        // Wire-reinforced observation window into the intake room.
        y.Box(P(0,1.96f,-72.38f),P(6.8f,3.6f,.36f),"b7b399",0,true,.328f);
        y.Box(P(0,.59f,-72.59f),P(6.79f,1.18f,.08f),"646654",15);
        Vector3 s=P(-1.721f,1.958f,-72.66f);
        y.Box(s,P(3.288f,1.873f,.157f),"292922",10);
        for(int i=0;i<5;i++)for(int j=0;j<3;j++){
            var a=s+P((i-2)*.623f,(j-1)*.567f,0);
            y.Box(a,P(.601f,.54f,.173f),"3a4a4b");
            y.Plane(a-Z*.089f,-X*.59f,Y*.534f,"f2f3e8",-3,scale:1f,rough:.31f);
            if(i==0||i==4)y.Box(a-Z*.098f,P(.022f,.539f,.028f),Black);
        }
        for(int i=0;i<5;i++)for(int j=-1;j<2;j+=2){
            Vector3 a=s+Y*.818f+X*(i-2)*.622f-Z*.105f;
            y.Rod(a+X*j*.279f,a-Y*.357f+X*j*.265f,.012f,Black);
        }
        for(int k=-1;k<=1;k+=2){
            y.Box(s+Y*k*.911f-Z*.093f,P(3.31f,.102f,.11f),Rail,10);
            y.Box(s+X*k*1.589f-Z*.092f,P(.108f,1.882f,.102f),Rail,10);
        }
        // Partially drawn bent Venetian slats, two broken tapes.
        for(int j=0;j<13;j++){
            float ang=j<6?-3.65f:-1.42f;
            var p=s+P(-.294f,.87f-.057f*j,-.163f);
            y.BoxQ(p,P(2.401f,.013f,.081f),Quaternion.Euler(-27,0,ang),j%3==1?"70756d":"8b8a73",10);
        }
        y.Rod(s+P(-1.26f,.87f,-.212f),s+P(-1.26f,-.04f,-.212f),.019f,Rail);
        y.Rod(s+P(.511f,.879f,-.212f),s+P(.511f,.124f,-.212f),.02f,Rail);
        y.Wire(s+P(.753f,.79f,-.21f),s+P(.794f,.63f,-.23f),1.22f,.011f,Black,14);
        y.Box(s-Y*.958f-Z*.073f,P(3.486f,.097f,.401f),"958d78",13);
        // Pinboard with a folded, annotated map and separate overlapping shift sheets.
        var b=P(1.289f,2.018f,-72.72f);
        y.Box(b,P(2.675f,1.803f,.143f),"694f3a",13);
        y.Box(b-Z*.075f,P(2.568f,1.683f,.027f),"805e3d",6);
        var o=b+P(-.146f,.111f,-.105f);
        var q=Quaternion.Euler(0,0,-3.2f);
        y.Transfer(o,q*X*2.12f,q*Y*1.112f,0,0,2048,1024);
        for(int j=0;j<4;j++){
            var k=o+q*P((j%2==0?-1:1)*1.019f,(j<2?-1:1)*.508f,-.002f);
            y.Tube(k,k-Z*.023f,.019f,.024f,j%2==1?"922a19":"1e2522",-1,7);
        }
        Slip(y,b+P(1.027f,.224f,-.12f),.383f,-9,1);
        Slip(y,b+P(.921f,-.431f,-.128f),.39f,7,0);
        Slip(y,b+P(-.964f,-.517f,-.13f),.331f,6,1);
        for(int j=0;j<3;j++){
            var p=b+P(-.594f+j*.4f,-.65f,-.134f);
            y.BoxQ(p,P(.346f,.157f,.014f),Quaternion.Euler(0,0,8-j*5),"baaa79",13);
            for(int k=0;k<4;k++)y.BoxQ(p+P(-.034f,.046f-k*.029f,-.01f),P(.213f-k*.021f,.0083f,.003f),Quaternion.Euler(0,0,8-j*5),"50472f");
        }
        y.Box(b+P(0,1,-.142f),P(1.28f,.096f,.202f),"474c42",10);
        y.Tube(b+P(-.575f,.942f,-.199f),b+P(.575f,.942f,-.199f),.029f,.029f,"f5d99f",-1,8,false,1.12f);
        for(int k=-1;k<=1;k+=2)y.Rod(b+P(.494f*k,.92f,.131f),b+P(.494f*k,1,-.153f),.035f,Steel);
        // Painted utility riser and a small service telephone.
        for(int i=0;i<3;i++){
            var a=P(-3.7f-.154f*i,0,-72.901f);
            y.Tube(a,a+Y*3.731f,.068f,.068f,i==0?"964527":"696a5a",10,10);
            for(int j=0;j<4;j++)y.Tube(a+Y*(.37f+j*.871f),a+Y*(.457f+j*.871f),.085f,.085f,Rail,10,9);
        }
        y.Box(P(-3.81f,1.74f,-73.065f),P(.64f,.877f,.289f),"6b7464",10);
        y.Box(P(-3.81f,1.74f,-73.221f),P(.532f,.751f,.043f),Enamel,10);
        y.Transfer(P(-3.81f,1.925f,-73.254f),X*.437f,Y*.107f,1033,1503,996,216);
        y.Wire(P(-3.9f,1.34f,-73.11f),P(-4.85f,1.87f,-73.5f),.736f,.024f,Rubber);
    }
    static void Slip(Yard y,Vector3 at,float w,float ang,int idx){
        var q=Quaternion.Euler(0,0,ang);
        y.Transfer(at,q*X*w,q*Y*(w*1.41f),idx*510,1034,500,717);
        y.BoxQ(at+q*Y*w*.683f-Z*.007f,P(.103f,.042f,.008f),Quaternion.Euler(0,0,ang+7),"b9af85");
    }
    static void Counter(Yard y){
        var b=P(0,0,-76.55f);
        // Oak worktop with steel banding and three mismatched surplus drawer units.
        y.Barrier(b+Y*.455f,P(4.82f,.88f,1.13f));
        y.Box(b+Y*.85f,P(4.95f,.093f,1.22f),"715237",13,true,.52f);
        y.Box(b+Y*.9105f,P(5.012f,.074f,1.243f),"a49880",13,false,.337f);
        y.Box(b+Y*.798f,P(4.854f,.072f,1.16f),Rail,10);
        for(int i=0;i<3;i++){
            var u=b+X*(i==0?-1.838f:i==1?-.178f:1.85f);
            float w=i==0?1.024f:i==1?1.817f:.925f;
            string c=i==0?"844635":i==1?"777c64":"646f61";
            y.Box(u+Y*.45f,P(w,.752f,1.089f),"26251e",10);
            for(int k=-1;k<2;k+=2){
                var p=u+X*k*w*.446f;
                y.Box(p+Y*.067f,P(.101f,.142f,1.006f),Rubber,10);
                y.Box(p+Y*.41f,P(.098f,.807f,1.109f),c,10);
            }
            int drawers=i==0?5:i==1?3:2;
            float ht=.669f/drawers;
            for(int j=0;j<drawers;j++){
                var a=u+Y*(.092f+ht*(j+.52f))-Z*(.549f+(j==1&&i==0?.091f:0f));
                y.Box(a+Z*.116f,P(w*.851f,ht-.013f,.255f),c,10,false,.71f);
                y.Box(a-Z*.023f+Y*ht*.16f,P(w*.701f,.029f,.052f),Rail,10);
                y.Box(a-Z*.054f+Y*ht*.148f,P(w*.681f,.014f,.024f),"aba391",10);
                y.Box(a-Z*.021f-X*(w*.27f)-Y*ht*.215f,P(.118f,.036f,.011f),"ad9e7d");
            }
        }
        for(int i=0;i<2;i++){
            var p=b+P(i==0?-1.036f:1.066f,.953f,0);
            float w=i==0?.857f:1.29f;
            y.Box(p,P(w,.011f,.728f),i==0?"454138":"3e4839",12,false,1.14f);
            for(int k=-1;k<=1;k+=2)y.Box(p+Z*k*.342f+Y*.006f,P(w-.036f,.003f,.006f),"716854");
            // Stamped brass calibre tags carried on the lip of the counter.
            var l=p-P(0,.104f,.633f);
            y.Box(l,P(.384f,.157f,.022f),"4c4636",10);
            y.Transfer(l-Z*.012f,X*.349f,Y*.135f,6+i*515,1780,484,213,"dfceac");
            for(int k=-1;k<=1;k+=2)y.Tube(l+X*k*.182f-Z*.011f,l+X*k*.182f-Z*.017f,.007f,.007f,Rail,-1,6);
        }
        for(int i=-2;i<=2;i++){
            var a=b+P(i*.937f,.867f,-.622f);
            y.Box(a,P(.028f,.129f,.012f),Rail,10);
            for(int j=-1;j<2;j+=2)y.Tube(a+Y*.04f*j-Z*.01f,a+Y*.04f*j-Z*.015f,.008f,.008f,Steel,-1,6);
        }
        // Open lower bay holds boxed respirator filters.
        Crate(y,b+P(1.049f,.02f,.016f),.533f,.34f,.892f,"6c704f",false);
        Crate(y,b+P(1.021f,.362f,.035f),.532f,.294f,.776f,"6a5944",false);
        // Printed accident report, clipboard, pencil, envelopes at the center.
        var page=b+P(-.104f,.958f,-.304f);var turn=Quaternion.Euler(0,-14,0);
        y.BoxQ(page,P(.305f,.019f,.432f),turn,"86653f",13);
        y.Transfer(page+Y*.011f,turn*X*.267f,turn*Z*.372f,0,1034,500,718);
        y.BoxQ(page+Y*.021f+turn*Z*.179f,P(.119f,.016f,.04f),turn,Steel,10);
        var pencil=page+Y*.019f+turn*P(.104f,0,-.143f);
        y.Tube(pencil,pencil+turn*Z*.161f,.006f,.006f,"af822c",-1,6);
        y.Tube(pencil,pencil-turn*Z*.014f,.006f,0,"ddb481",-1,6);
        for(int j=0;j<3;j++){
            var p=b+P(.259f,.96f+j*.022f,.277f);
            var r=Quaternion.Euler(0,16-j*9,0);
            y.BoxQ(p,P(.39f,.022f,.287f),r,j==1?"92754f":"9b854d",13);
            y.BoxQ(p+Y*.002f,P(.393f,.016f,.289f),r,"c5b89e");
        }
        y.Transfer(b+P(.265f,1.018f,.281f),Z*.238f,-X*.35f,510,1034,500,717);
        // A dented clamp lamp with a bent two-piece arm beside the pistol.
        var lamp=b+P(-2.19f,.944f,.213f);
        y.Tube(lamp,lamp+Y*.054f,.161f,.149f,"4b5446",10,16);
        var elbow=lamp+P(-.117f,.535f,.036f);
        var top=lamp+P(.349f,.903f,-.127f);
        for(int s=-1;s<=1;s+=2){
            var st=X*s*.021f;
            y.Rod(lamp+Y*.041f+st,elbow+st,.022f,Rail,10);
            y.Rod(elbow+st,top+st,.019f,Enamel,10);
        }
        foreach(var p in new[]{elbow,top}){
            y.Tube(p-Z*.036f,p+Z*.041f,.047f,.047f,"68675b",10,12);
            y.Tube(p-Z*.051f,p-Z*.033f,.022f,.022f,Steel,10,8);
        }
        Vector3 down=P(.386f,-.881f,-.124f).normalized;
        y.Tube(top,top+down*.092f,.042f,.056f,Enamel,10,16);
        y.Tube(top+down*.083f,top+down*.223f,.057f,.155f,"606d50",10,24);
        y.Tube(top+down*.22f,top+down*.246f,.158f,.157f,Rail,10,24);
        y.Tube(top+down*.246f,top+down*.25f,.147f,.147f,"ffdfa5",-1,24,false,1.1f);
        y.Tube(top+down*.25f,top+down*.283f,.042f,.031f,"ffe2a1",-1,12,false,1.1f);
        y.Halo(top+down*.295f,.53f,"fbd194",.264f);
        y.Wire(lamp+X*.022f+Y*.265f,b+P(-2.427f,.97f,.495f),.061f,.013f,Rubber);
        // A small open ammunition tin with hinge knuckles and a paper seal.
        var tin=b+P(-1.894f,.95f,-.207f);
        y.Box(tin+Y*.104f,P(.393f,.208f,.233f),"646b46",10);
        y.Box(tin+Y*.214f,P(.401f,.027f,.24f),Rail,10);
        y.Box(tin+Y*.228f,P(.362f,.013f,.209f),"1b1915");
        var lid=Quaternion.Euler(-18,0,0);
        y.BoxQ(tin+P(0,.336f,.149f),P(.409f,.224f,.023f),lid,"687449",10);
        y.BoxQ(tin+P(0,.331f,.13f),P(.356f,.17f,.016f),lid,"3e4733",10);
        y.Box(tin+P(0,.129f,-.122f),P(.174f,.074f,.014f),"ad9f72",13);
        for(int j=-4;j<=4;j++){
            var p=tin+P(j*.034f,.229f,0);
            y.Box(p,P(.031f,.039f,.164f),j%2==0?"927545":"6d553b",13);
        }
        for(int j=0;j<7;j++){
            var p=b+P(-1.565f+j*.026f,.956f,-.244f+y.R(-.052f,.066f));
            var d=Quaternion.Euler(0,y.R(-18,24),0)*Z;
            y.Tube(p,p+d*.034f,.0077f,.0076f,"d5a756",-1,7,false,.26f);
            y.Tube(p+d*.034f,p+d*.049f,.006f,.0016f,"bc7550",-1,7,false,.28f);
        }
        // Field transceiver and handset. A coiled lead drops over the end.
        var m=b+P(2.061f,.95f,.075f);
        y.Box(m+Y*.184f,P(.586f,.36f,.396f),"4e5643",10);
        y.Box(m+P(0,.193f,-.212f),P(.538f,.319f,.033f),"272b21",10);
        for(int i=0;i<9;i++)y.Box(m+P(-.123f,.119f+.018f*i,-.238f),P(.23f,.01f,.024f),"696a58");
        y.Box(m+P(.136f,.258f,-.236f),P(.178f,.066f,.004f),"736236",rough:1.17f);
        for(int i=0;i<2;i++){
            var a=m+P(.086f+.108f*i,.118f,-.23f);
            y.Tube(a,a-Z*.073f,.045f,.039f,"282920",10);
            y.Box(a+P(.01f,.027f,-.074f),P(.006f,.019f,.004f),Rim);
        }
        y.Tube(m+P(.24f,.353f,.144f),m+P(.27f,1.006f,.163f),.011f,.0035f,Rubber,-1,8);
        y.Box(m+P(.323f,.21f,-.119f),P(.092f,.201f,.122f),"373d31",10);
        y.Wire(m+P(.32f,.148f,-.126f),m+P(.451f,.028f,-.05f),.021f,.016f,Rubber,9);
        y.Wire(m+P(.451f,.028f,-.05f),m+P(.509f,-.141f,.19f),.536f,.016f,Rubber,18);
        // Cup and loop handle, coffee set just below a chipped enamel lip.
        Vector3 cup=b+P(-.421f,.947f,.164f);
        y.Tube(cup,cup+Y*.142f,.058f,.063f,"d5cba7",10,18);
        y.Tube(cup+Y*.138f,cup+Y*.146f,.065f,.065f,"32382e",-1,18);
        y.Tube(cup+Y*.146f,cup+Y*.147f,.058f,.058f,"2e1d13",-1,18,false,.18f);
        Vector3 Arc(float t)=>cup-X*(.053f+.049f*Mathf.Sin(t))+Y*(.079f+.047f*Mathf.Cos(t));
        for(int i=0;i<9;i++)y.Rod(Arc(i*Mathf.PI/9),Arc((i+1)*Mathf.PI/9),.014f,"b2ad94");
    }
    static void Egress(Yard y){
        Vector3 d=P(4.08f,0,-73.52f);
        y.Barrier(d+Y*1.59f,P(2.53f,3.18f,.31f));
        y.Box(d+Y*1.68f,P(2.55f,3.38f,.331f),"9c9583",15);
        y.Box(d+Y*1.364f-Z*.193f,P(1.91f,2.758f,.142f),Rail,10);
        y.Box(d+Y*1.315f-Z*.294f,P(1.681f,2.62f,.094f),"697060",10);
        for(int j=0;j<3;j++){
            var p=d+P(-.809f,.28f+.9f*j,-.352f);
            y.Tube(p,p+Y*.209f,.039f,.039f,Steel,10,8);
            y.Box(p+X*.112f+Y*.053f,P(.224f,.093f,.029f),Rail,10);
        }
        y.Box(d+P(0,1.926f,-.35f),P(.71f,.638f,.063f),Rubber,10);
        y.Box(d+P(0,1.926f,-.389f),P(.581f,.53f,.022f),"583a2e",-3,rough:.32f);
        for(int j=-2;j<=2;j++)y.Box(d+P(j*.126f,1.926f,-.408f),P(.018f,.543f,.031f),Steel,10);
        y.Box(d+P(0,1.09f,-.366f),P(1.394f,.181f,.041f),"4a493e",10);
        y.Box(d+P(.073f,1.091f,-.427f),P(1.234f,.06f,.11f),"a59462",10);
        y.Box(d+P(.65f,1.09f,-.408f),P(.127f,.221f,.133f),Steel,10);
        y.Box(d+P(0,.266f,-.355f),P(1.635f,.403f,.016f),"9a9381",10);
        y.Box(d+P(0,2.925f,-.24f),P(.83f,.232f,.23f),"282921",10);
        y.Transfer(d+P(0,2.925f,-.36f),X*.761f,Y*.188f,1033,1036,996,216,"ffead1");
        y.Box(d+P(0,2.791f,-.299f),P(.364f,.049f,.128f),"ff4525",rough:1.12f);
        y.Halo(d+P(0,2.739f,-.466f),1.29f,"f94924",.466f);
        y.Box(d+P(-1.074f,1.18f,-.255f),P(.154f,.298f,.166f),Rubber,10);
        y.Box(d+P(-1.074f,1.257f,-.341f),P(.071f,.03f,.016f),"c3cb90",rough:1.1f);
        for(int i=-1;i<=1;i+=2)y.Tube(d+P(i*.971f,0,-.198f),d+P(i*.971f,3.691f,-.198f),.044f,.044f,Steel,10,8);
        y.Wire(d+P(-.971f,3.502f,-.212f),d+P(.062f,3.022f,-.277f),.229f,.014f,Rubber);
    }
    static void SpareParts(Yard y){
        // Rolled hose, single utility shelf and compact cylinders on the crate stack.
        var c=P(-4.112f,.719f,-75.41f);
        for(int j=0;j<3;j++){
            var p=c+X*(j*.239f-.229f)+Z*.118f;
            float h=j==2?.42f:.623f;
            y.Tube(p,p+Y*h,.103f,.104f,j==1?"74452b":"697262",10,14);
            y.Tube(p+Y*h,p+Y*(h+.067f),.104f,.042f,Pale,10,14);
            y.Tube(p+Y*(h+.061f),p+Y*(h+.134f),.036f,.032f,Steel,10,10);
            y.Tube(p+Y*h*.7f,p+Y*h*.752f,.105f,.105f,"c0b58c",-1,14);
        }
        var hose=P(-3.606f,.729f,-75.717f);
        for(int j=0;j<4;j++){
            Vector3 Ring(int k)=>hose+P(Mathf.Cos(k*.392699f)*.203f,.028f*j,Mathf.Sin(k*.392699f)*.213f);
            for(int k=0;k<16;k++)y.Rod(Ring(k),Ring(k+1),.027f,"312f27");
        }
        // Floor expansion joints, remnant paint, drag marks and offcuts.
        for(int j=0;j<4;j++)y.Plane(P(0,.0011f,-73.26f-j*3.211f),X*11.863f,-Z*.013f,"4c493c",15);
        for(int j=-1;j<=1;j++)y.Plane(P(.664f+3.761f*j,.0012f,-78),X*.015f,-Z*11.93f,"534c43",15);
        for(int j=0;j<4;j++){
            float x=-2.484f+1.298f*j;
            y.Plane(P(x,.002f,-77.996f),X*1.268f,-Z*.059f,"aa823a",15,.721f);
            for(int i=0;i<4;i++){
                var a=P(x+y.R(-.512f,.51f),.0024f,-77.997f);
                y.Plane(a,X*y.R(.015f,.128f),-Z*.065f,"8e8873",1);
            }
        }
        for(int j=0;j<49;j++){
            var a=P(y.R(-3.62f,3.216f),.0027f,y.R(-81.882f,-77.354f));
            float u=y.R(.027f,.389f);
            y.Blade(a,a+X*y.R(.003f,.017f),a+Z*u+X*u*.34f,j%3==1?"716755":"615b50",true,Y);
        }
        for(int j=0;j<5;j++){
            var a=P(y.R(-3.7f,-2.49f),.006f,y.R(-78.5f,-76.329f));
            var d=Quaternion.Euler(0,y.R(0,180),0);
            y.Transfer(a,d*X*.186f,d*Z*.271f,510*(j%2),1034,500,717,j%2==0?"aea789":"82795b");
        }
    }
    public static void Crate(Yard y,Vector3 ground,float w,float h,float l,string ink="616b4c",bool coll=true) {
        var m=ground+Y*h*.5f;
        y.Box(m,P(w,h*.896f,l),ink,10,coll,.71f);
        y.Box(ground+Y*h*.922f,P(w+.038f,h*.105f,l+.036f),ink,10);
        y.Box(ground+Y*h*.869f,P(w+.022f,.02f,l+.02f),Black);
        for(int s=-1;s<2;s+=2){
            y.Box(m+X*(s*w*.36f),P(.052f,h,l+.06f),Black);
            y.Box(m+Z*(s*l*.51f)+Y*.045f,P(w*.32f,h*.162f,.023f),Black);
            y.Box(m+Z*(s*l*.526f)+Y*.045f,P(w*.22f,h*.052f,.028f),Rim);
        }
    }
}
}

