using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void FarmIntake(Yard y){
        // A disused bypass tank stands off the west wall. The clear wedge
        // behind it offers cover, with a second route on the fence side.
        const string iron="616554",oxide="8b5233",copper="927451",shadow="4b4638";
        var p=P(-25.29f,-.016f,-3.229f);
        y.ShadePatch(p,1.337f,2.593f,.867f);
        y.Barrier(p+Y*.885f,P(1.129f,1.807f,3.266f));
        for(int k=-1;k<=1;k+=2){
            var shoe=p+Z*1.011f*k;
            y.Box(shoe+Y*.068f,P(1.504f,.182f,.483f),"787862",1);
            y.Box(shoe+Y*.301f,P(1.298f,.343f,.336f),shadow,0);
            for(int j=-1;j<=1;j+=2)y.Rod(shoe+P(.432f*j,.263f,0),shoe+P(.614f*j,.72f,0),.137f,oxide,0,depth:.284f);
        }
        var tank=p+Y*1.039f;
        Casting(y,tank,Z,"6d7969",3,17,-1.734f,.026f,-1.677f,.399f,-1.551f,.562f,
            -1.419f,.655f,-1.328f,.673f,1.329f,.673f,1.441f,.649f,1.592f,.526f,1.712f,.287f,1.743f,.033f);
        for(int j=0;j<4;j++){
            float z=j==0?-1.341f:j==1?-1.016f:j==2?1.016f:1.342f;
            var collar=tank+Z*z;
            y.Tube(collar-Z*.034f,collar+Z*.034f,.689f,.689f,j==0||j==3?iron:oxide,0,17,capped:false);
        }
        var plug=tank+Y*.666f+Z*.218f;
        y.Tube(plug-Y*.149f,plug+Y*.115f,.23f,.221f,iron,0,12);
        y.Tube(plug+Y*.093f,plug+Y*.143f,.273f,.259f,shadow,0,13);
        y.Hose(new[]{plug+P(-.104f,.137f,0),plug+P(-.091f,.206f,0),plug+P(.091f,.206f,0),plug+P(.104f,.136f,0)},
            .019f,copper,6,0);
        var head=tank-Z*1.721f;
        y.Tube(head,head-Z*.168f,.163f,.151f,shadow,0,10);
        y.Tube(head-Z*.151f,head-Z*.209f,.204f,.201f,oxide,0,11);
        for(int i=0;i<6;i++){
            float a=i*1.047195f;
            var nut=head+P(.162f*Mathf.Cos(a),.162f*Mathf.Sin(a),-.209f);
            y.Tube(nut,nut-Z*.016f,.023f,.022f,"91816a",0,6);
        }
        y.Hose(new[]{head-Z*.206f,head-Z*.421f,head+P(.03f,-.138f,-.511f),
            head+P(.158f,-.663f,-.538f),head+P(.187f,-.767f,-.625f),head+P(.156f,-.817f,-.778f),
            head+P(.058f,-.809f,-1.158f),head+P(.026f,-.88f,-1.239f),head+P(.03f,-1.091f,-1.243f)},.087f,iron,7,0);
        var spindle=head+P(-.17f,.231f,-.336f);
        y.Tube(head-Z*.348f,spindle,.047f,.049f,oxide,0,7);
        y.Hoop(spindle,X*.161f,Y*.163f,.022f,"813525",13,5,0);
        for(int k=0;k<3;k++)y.Rod(spindle,spindle+Quaternion.AngleAxis(120*k,Z)*X*.156f,.025f,oxide,0);
        y.Tube(spindle+Z*.016f,spindle-Z*.039f,.046f,.054f,copper,0,7);
        var gauge=head+P(.185f,.319f,.079f);
        y.Tube(gauge+Z*.159f,gauge,.037f,.033f,copper,0,6);
        Gauge(y,gauge,X,Y,.104f,.044f);
        // The original blind flange and sight tube are on the return side.
        // Arc-shaped edges on each end carry old runoff below the welds.
        var far=tank+Z*1.732f;
        y.Tube(far-Z*.078f,far+Z*.027f,.231f,.218f,iron,0,12);
        y.Tube(far+Z*.028f,far+Z*.061f,.192f,.19f,"524638",0,10);
        for(int j=0;j<6;j++){
            var a=far+Quaternion.AngleAxis(j*60,Z)*X*.153f;
            y.Tube(a+Z*.052f,a+Z*.084f,.025f,.022f,"907753",0,6);
        }
        y.Hose(new[]{far+Z*.056f,far+Z*.178f,far+P(0,.043f,.219f),far+P(.007f,.282f,.224f)},.031f,copper,7,0);
        y.Tube(far+P(.007f,.263f,.224f),far+P(.007f,.303f,.224f),.058f,.051f,"6b6052",0,7);
        var tube=tank+P(.739f,-.018f,-.626f);
        y.Tube(tube-Y*.369f,tube+Y*.369f,.022f,.022f,"bea76e",0,8);
        for(int k=-1;k<2;k+=2){
            var connector=tube+Y*.369f*k;
            y.Tube(connector-X*.289f,connector+X*.035f,.041f,.038f,shadow,0,7);
            y.Tube(connector-Y*.041f,connector+Y*.038f,.045f,.043f,oxide,0,7);
            y.Hoop(tank+Z*(k==1?1.419f:-1.419f),X*.654f,Y*.654f,.019f,"5f6251",17,4);
        }
        for(int i=0;i<7;i++){
            var mark=tube-X*.041f+Y*((i-3)*.085f);
            y.Box(mark,P(.032f,.008f,i%3==0?.169f:.081f),copper,0);
        }
        y.Box(tube-X*.063f,P(.018f,.678f,.197f),shadow,3);
        y.Hose(new[]{head-Z*.364f,head+P(.062f,-.094f,-.466f),head+P(.159f,-.653f,-.478f),
            head+P(.164f,-.807f,-.674f),head+P(.069f,-.789f,-1.161f)},.019f,shadow,5,0);
        foreach(var joint in new[]{head-Z*.241f,head-Z*.406f})y.Tube(joint-Z*.023f,joint+Z*.023f,.109f,.108f,"645747",0,9);
        var collarB=head+P(.153f,-.624f,-.542f);
        y.Tube(collarB-Y*.054f,collarB+Y*.055f,.114f,.119f,oxide,0,9);
        y.Barrier(head+P(.092f,-.488f,-.368f),P(.273f,1.16f,.435f));
        y.ShadePatch(head+P(.083f,0,-.619f),.325f,.919f,.731f);
        // Soldered runs trace the masonry. A single vent throws a narrow
        // silhouette into the lane while the knee-high line turns underground.
        var wall=P(-23.594f,2.381f,-8.437f);
        y.Hose(new[]{wall-Y*.54f,wall-Y*.166f,wall+Z*.146f,wall+Z*8.54f,wall+P(0,-.13f,8.711f),
            wall+P(0,-1.79f,8.736f),wall+P(-.06f,-1.922f,8.747f),wall+P(-.218f,-1.968f,8.767f),
            wall+P(-.389f,-2.038f,8.812f),wall+P(-.39f,-2.486f,8.811f)},.077f,"65563b",8,0);
        for(int j=0;j<5;j++) {
            var a=wall+Z*(.437f+1.87f*j);
            y.Box(a+X*.072f,P(.171f,.254f,.131f),shadow,0);
            y.Tube(a-Z*.05f,a+Z*.051f,.098f,.098f,copper,0,8,capped:false);
        }
        var vent=P(-23.563f,1.572f,2.797f);
        y.Box(vent,P(.183f,1.604f,2.496f),"6a6352",3);
        y.Plane(vent-X*.099f,Z*2.366f,Y*1.462f,"252820",11);
        for(int j=-2;j<=2;j++)y.Box(vent+P(-.121f,0,.438f*j),P(.077f,1.479f,.055f),iron,0);
        y.Box(vent+P(-.153f,-.042f,0),P(.067f,.065f,2.466f),shadow,0);
        for(int j=0;j<2;j++)y.BoxQ(vent+P(-.219f,.206f*j-.417f,.331f*j),P(.06f,.187f,1.675f),
            Quaternion.Euler(j==0?27:-13,0,0),"7b6748",2);
        y.Box(vent+P(-.09f,-.814f,0),P(.381f,.1f,2.654f),"807256",1);
        y.Brush(Leaf.Streak,vent+P(.023f,-1.127f,0),-Z*1.991f,Y*.778f,"867147",0,0,-X);
        for(int i=0;i<19;i++){
            float z=i<11?y.R(-5.219f,-1.662f):y.R(1.267f,4.613f);
            float x=i<11?-25.37f+y.R(-.581f,.612f):y.R(-24.197f,-23.611f);
            Grass(y,Rooted(x,z),y.R(.327f,.71f),8231+i,i%3==1?Leaf.Rush:Leaf.Dock,i%4==1);
        }
        y.Brush(Leaf.Leak,head-P(0,.969f,.373f),X*1.723f,Z*.983f,"6d5038",0,0,Y,drape:true);
    }

    static void WestGable(Yard y){
        const string trim="645440",cedar="826348",duct="515746";
        // Raised returns interrupt the ends of the old brick pump house.
        for(int s=-1;s<=1;s+=2){
            float z=-1.91f+s*7.184f;
            y.Box(P(-18.082f,.153f,z),P(10.681f,.426f,.133f),"857963",1,step:3.783f);
            y.Box(P(-18.09f,3.561f,z),P(10.691f,.218f,.153f),trim,13,step:3.794f);
            for(int j=0;j<2;j++)y.Box(P(-23.321f+j*10.451f,1.823f,z),P(.238f,3.711f,.269f),trim,3,step:2.113f);
            var grille=P(-18.157f,4.266f,z);
            y.Box(grille,P(1.531f,.731f,.103f),duct,3);
            y.Plane(grille+Z*.059f*s,X*(1.4f*s),Y*.652f,"282820",0);
            for(int j=0;j<5;j++){
                var strip=grille+P(0,.233f-.116f*j,.13f*s);
                y.BoxQ(strip,P(1.409f,.023f,.193f),Quaternion.Euler(21*s,0,0),j==0?cedar:trim,0,step:1.52f);
            }
            if(s>0){
                // A spliced high-pressure pipe with a disconnected hose droop.
                var outlet=P(-20.942f,1.243f,z+.21f);
                y.Hose(new[]{outlet-Z*.314f,outlet, outlet+P(.041f,-.194f,.077f),
                    outlet+P(.119f,-.576f,.106f),outlet+P(.482f,-.889f,.266f),
                    outlet+P(1.376f,-1.011f,.335f),outlet+P(1.701f,-1.246f,.347f)},.082f,trim,7,0);
                y.Tube(outlet-Z*.149f,outlet-Z*.091f,.198f,.197f,"716956",3,10);
                var board=P(-15.716f,1.719f,z+.116f);
                y.Box(board,P(2.996f,1.562f,.154f),"4d5141",3);
                for(int j=0;j<11;j++){
                    var a=board+P(-1.342f+.267f*j,.036f*Mathf.Sin(j*2.42f),.104f);
                    y.Box(a,P(.245f,1.408f,.086f),j%4==1?trim:cedar,2,turn:1,step:1.5f);
                }
                y.Rod(board+P(-1.321f,.586f,.213f),board+P(1.39f,-.611f,.213f),.098f,trim,2,depth:.209f);
            }else{
                // Motor starter wired across to the high bypass on the west wall.
                var c=P(-20.87f,1.584f,z-.097f);
                y.Box(c,P(.799f,1.22f,.243f),duct,3);
                y.Press(c-Z*.122f,X*.746f,Y*1.135f,.015f,.026f,"707461",trim,0);
                y.Box(c+P(0,.162f,-.161f),P(.493f,.28f,.031f),trim,0);
                y.Stamp(Print.Lockout,c+P(0,.162f,-.179f),X*.456f,Y*.198f,"d8c093",.069f);
                y.Hose(new[]{c+Y*.52f,c+Y*1.064f,c+P(-.087f,1.17f,.007f),c+P(-.215f,1.21f,.004f),
                    c+P(-2.31f,1.21f,.004f),c+P(-2.463f,1.096f,.019f),c+P(-2.458f,.016f,.016f)},.029f,"777963",6,0);
                y.Wire(c+P(.143f,.631f,0),P(-19.063f,3.102f,-9.184f),.719f,.02f,"35352c",9);
                y.Box(P(-19.038f,3.079f,-9.171f),P(.209f,.176f,.222f),"626454",0);
            }
        }
    }

    static void MixingHatch(Yard y){
        const string timber="81523b",iron="655443",beam="8e7654",black="403a2f";
        var basePt=P(.151f,0,26.642f);
        y.Box(P(0,.179f,26.633f),P(16.788f,.402f,.142f),"645744",1,step:3.44f);
        for(int j=0;j<13;j++){
            if(j>4&&j<8)continue;
            var p=P(-8.061f+j*1.346f,2.421f,26.604f);
            y.Box(p,P(.096f,4.636f,.076f),j%2==0?"87513c":"784535",3,step:2.47f);
        }
        y.Box(basePt+Y*1.584f,P(3.461f,3.272f,.105f),black,2,step:1.81f);
        for(int s=-1;s<=1;s+=2){
            var panel=basePt+P(s*.843f,1.619f,.076f);
            y.Box(panel,P(1.641f,3.141f,.082f),s<0?timber:"724834",3,scale:.313f,turn:1);
            for(int k=-1;k<=1;k+=2){
                y.Box(panel+P(.754f*k,0,.063f),P(.11f,3.074f,.089f),beam,13,step:3.18f);
                y.Box(panel+P(0,1.436f*k,.06f),P(1.561f,.182f,.084f),beam,13,step:1.72f);
                y.Box(panel+P(.656f*s,k*1.116f,.114f),P(.51f,.091f,.039f),iron,3);
                var pin=panel+P(.864f*s,1.121f*k,.131f);
                y.Tube(pin-Y*.143f,pin+Y*.146f,.046f,.046f,black,0,7);
            }
            y.Rod(panel+P(.664f*s,-1.31f,.067f),panel+P(-.636f*s,1.271f,.067f),.093f,beam,2,depth:.132f);
            var handle=basePt+P(s*.163f,1.179f,.226f);
            y.Hose(new[]{handle-Z*.063f-Y*.169f,handle-Y*.131f,handle+Y*.122f,
                handle+Y*.146f-Z*.071f},.021f,"86745b",6,0);
        }
        y.Box(basePt+P(0,3.238f,.029f),P(3.719f,.23f,.223f),beam,13,step:2.12f);
        y.BoxQ(basePt+P(.094f,1.623f,.302f),P(4.254f,.214f,.082f),Quaternion.Euler(0,0,11),timber,2,step:2.28f);
        y.BoxQ(basePt+P(.191f,1.079f,.363f),P(3.839f,.198f,.069f),Quaternion.Euler(0,0,-8),"775538",2,step:2.28f);
        y.Barrier(basePt+P(.14f,1.148f,.193f),P(3.791f,2.362f,.357f));
        y.Box(P(-.031f,3.245f,26.624f),P(16.678f,.183f,.152f),iron,13,step:4.716f);
        // A short drying rack holds a sagging, torn remnant of feed canvas.
        var rack=P(-5.174f,1.984f,26.971f);
        for(int j=-1;j<=1;j+=2){
            y.Rod(rack+X*1.283f*j-Z*.384f,rack+X*1.283f*j+Z*.176f,.087f,beam,2);
            y.Rod(rack+X*1.283f*j+Z*.133f,rack+X*1.283f*j-Z*.332f-Y*.454f,.065f,iron,0);
        }
        y.Tube(rack-X*1.362f,rack+X*1.362f,.044f,.045f,"81775c",0,8);
        Vector3 Canvas(float u,float t){
            float a=u*17.446f+3.61f;
            float h=1.123f+.141f*Mathf.Cos(5.17f*u)+.077f*Mathf.Sin(15.2f*u);
            if(u>.627f&&u<.746f)h*=.748f;
            return rack+P(-1.101f+u*1.538f+.087f*t*t,
                .057f-.082f*Mathf.Sin(u*3.14159f)-h*t,.059f+.043f*Mathf.Cos(a+t*1.39f)+.083f*t*t);
        }
        y.Cloth(Canvas,"7c7958",15,5,1.637f,1.351f,1,true,true);
        for(int k=0;k<3;k++){
            var point=Canvas(.081f+.387f*k,.04f);
            y.Hoop(point,Y*.058f,Z*.059f,.011f,black,8,4,0);
        }
        // A few remaining warp threads and a flap caught near the torn seam.
        // Match the rendered vertices so the broken edge stays continuous.
        foreach(int j in new[]{1,5,6,10,11,14}){
            var a=Canvas(j/15f,1);
            int count=j==11||j==5?4:2;
            for(int t=0;t<count;t++){
                var from=Vector3.Lerp(a,Canvas((j+1)/15f,1),.041f+t*.173f);
                float fall=y.R(.021f,.153f);
                var end=from+P(y.R(-.024f,.013f),-fall,y.R(-.011f,.013f));
                y.Blade(from-X*.003f+Y*.004f,from+X*.002f+Y*.004f,end,t==1?"786642":"716142",true,Z);
            }
        }
        var foldA=Canvas(11/15f,1);
        var foldB=Canvas(12/15f,1);
        var foldC=foldA+P(.053f,-.251f,.036f);
        y.Facet(foldA,foldB,foldC+P(.037f,-.061f,.02f),foldC,"6a6648",1,1.233f,.874f,true,Z);
        y.ShadePatch(rack,1.257f,.41f,.591f);
        for(int j=0;j<21;j++){
            float x=j<12?y.R(-7.414f,-3.296f):y.R(4.659f,7.997f);
            Grass(y,Rooted(x,y.R(26.786f,27.201f)),y.R(.296f,.583f),2149+j,j%4==1?Leaf.Dock:Leaf.Bend,j%6==0);
        }
    }
}
}
