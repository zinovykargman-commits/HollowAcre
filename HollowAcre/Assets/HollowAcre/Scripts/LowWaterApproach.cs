using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class LowWater {
    partial void FrontRooms(){
        yard.Subgroup(19);Landing();
        yard.Subgroup(20);HeaderPipes();
        yard.Subgroup(21);ServiceDoors();
        yard.Subgroup(22);BridgeSteps();
        yard.Subgroup(23);MainShadows();
        yard.Subgroup(0);
    }
    void Buoy(Vector3 center,Vector3 u){
        var n=Normal(u);var q=Frame(u);
        for(int k=0;k<4;k++){
            float a=90*k+18;
            yard.Hoop(center,u*.376f,Y*.376f,.093f,"c45c31",7,8,0,a,72f);
            yard.Hoop(center,u*.376f,Y*.376f,.096f,"d1c6a0",3,8,0,a+72f,18f);
        }
        // The four rope eyes pass through the cloth straps.
        Vector3 Loop(float t)=>center+(u*Cos(t)+Y*Sin(t))*.449f;
        for(int j=0;j<4;j++){
            float s=(j*90+9)*Deg2Rad;
            var p=Loop(s);var end=Loop(s+PI*.5f);
            var kink=(Loop(s+PI*.25f)-center)*1.9f+center-Y*.066f;
            yard.Bend(p,kink,end,.014f,"b7a17a",8,4,0);
            Ferrule(p,n,.076f,.032f,Crown,6);
        }
        var peg=center+Y*.248f;
        yard.BoxQ(peg-n*.112f,P(.141f,.224f,.106f),q,Tar,0);
        Run(peg-n*.131f,peg+n*.083f,.029f,Bare,false,6);
        Run(peg+n*.083f,peg+Y*.093f+n*.083f,.029f,Bare,false,6);
    }
    void Landing(){
        // Approach from the cage. A red rescue ring is the first immediate
        // clue to the water line. White patches on the rope read at range.
        var holder=P(3.539f,1.639f,-16.386f);
        yard.Box(holder+Z*.126f,P(1.276f,1.649f,.14f),"6c735b",Wall);
        yard.Press(holder+Z*.052f,X*1.207f,Y*1.582f,.019f,.023f,"7c8067","91896d");
        Buoy(holder-Z*.124f,X);
        var light=holder+Y*.838f;
        yard.Box(light,P(1.027f,.184f,.361f),"525349",Wall);
        yard.Box(light-Z*.049f-Y*.107f,P(.816f,.054f,.196f),TubeWhite,-1,false,.4f,1.1f);
        var drum=P(5.938f,1.349f,-16.817f);
        for(int s=-1;s<2;s+=2){
            var p=drum+X*(s*.424f);
            Run(Flat(p),p+Y*2.945f,s<0?.173f:.196f,s<0?"73775b":"9b6338",false,11);
            Collar(p+Y*(s<0?-.419f:.881f),Y,.196f,Bare,5);
            Ferrule(Flat(p)+Y*.113f,Y,.227f,.277f,Ferro,10);
            yard.Barrier(p+Y*.267f,P(.473f,3.43f,.458f));
        }
        var cart=P(5.346f,0,-17.842f);
        yard.Box(cart+Y*.221f,P(1.677f,.161f,.933f),Bare,Wall,true);
        yard.Box(cart+Y*.294f,P(1.731f,.044f,.996f),"5f644c",Grate);
        for(int j=-1;j<2;j+=2){
            for(int k=-1;k<2;k+=2){
                var axle=cart+P(j*.708f,.139f,k*.377f);
                Ferrule(axle,Z,.109f,.141f,Midnight,10);
                Ferrule(axle,Z,.143f,.073f,Bare,6);
            }
            var post=cart+P(.789f,.246f,j*.398f);
            Run(post,post+Y*.893f,.036f,Bare,false,8);
            Sweep(post+Y*.984f,Y,-Z*j,.094f,.036f,Bare,7);
        }
        var grip=cart+P(.789f,1.226f,0);
        Ferrule(grip,Z,.633f,.041f,Tar,8);
        var load=cart+P(-.165f,.529f,0);
        yard.Box(load,P(1.083f,.429f,.711f),"6a774f",Wall,true);
        yard.Box(load+Y*.214f,P(1.116f,.078f,.744f),"868561",Wall);
        for(int j=-1;j<2;j+=2){
            var strap=load+X*(.337f*j);
            yard.Box(strap+Y*.016f,P(.083f,.486f,.749f),Tar,Wall);
            yard.Box(strap+Y*.167f-Z*.373f,P(.107f,.107f,.027f),Bare,Wall);
        }
        HardHat(load+P(-.102f,.256f,-.034f),-X,"9e5b33");
        // A shift roll and compressed-air cabinets sit on the dry side of
        // the opening. The crew can read its two empty sign-out columns.
        var kiosk=P(-4.245f,1.527f,-16.507f);
        yard.Box(kiosk+Z*.126f,P(1.376f,1.894f,.368f),"526965",Wall,true);
        yard.Press(kiosk-Z*.076f,X*1.311f,Y*1.824f,.034f,.036f,"64766d","898d75");
        Plaque(Gauge.Roster,kiosk-Z*.146f+Y*.053f,X,.837f,1.026f,.121f);
        var awning=kiosk+Y*1.007f-Z*.043f;
        yard.Box(awning,P(1.51f,.117f,.717f),Ferro,Wall);
        yard.Box(awning-Z*.183f-Y*.052f,P(1.189f,.069f,.175f),Sodium,-1,false,.4f,1.1f);
        var line=P(-6.277f,3.731f,-16.14f);
        for(int j=0;j<2;j++){
            var pipe=line+X*(j*.321f);
            Run(pipe,pipe-Z*6.818f,.134f,j==0?Bare:Oxide,false,9);
            Collar(pipe-Z*2.313f,Z,.15f,Ferro);
        }
        var stand=P(-5.763f,0,-16.71f);
        for(int k=0;k<3;k++){
            var foot=stand+X*(k*.398f-.378f);
            var tip=foot+Y*1.361f;
            Run(foot,tip,.171f,k==1?"98644a":"696c57",false,11);
            yard.Tube(tip,tip+Y*.16f,.171f,.087f,Ferro,Wall,11);
            Ferrule(tip+Y*.196f,Y,.157f,.059f,Crown,6);
            Ferrule(tip+Y*.257f,X,.159f,.039f,Oxide,6);
            Ferrule(tip-Y*.171f,Y,.097f,.177f,k==1?"c6b988":"6f8368",11);
        }
        yard.Barrier(stand+Y*.739f,P(1.147f,1.561f,.39f));
        Guard(stand-Z*.201f-X*.611f,stand-Z*.201f+X*.611f,1.037f,2,false);
        Trough(P(-6.858f,0,-17.802f),P(3.532f,0,-17.802f),.321f);
    }

    void HeaderPipes(){
        // The old cross main has been rerouted around the newer cargo cage.
        // Entry sightlines run beneath rather than through the valve bodies.
        Vector3 offset=P(0,2.864f,-15.362f);
        for(int k=0;k<3;k++){
            var spine=offset+P(0,.139f*k,.383f*k);
            float r=k==0?.206f:k==1?.104f:.076f;
            string col=k==0?"675440":k==1?IntakePaint:Oxide;
            Run(spine-X*19.854f,spine+X*19.864f,r,col,false,k==0?14:9);
            for(int j=-3;j<=3;j++){
                var p=spine+X*(j*5.028f-.824f);
                if(k<2)Collar(p,X,r,Oxide,j==-1&&k==0?5:0);
                if(k!=0)continue;
                yard.Box(p+P(0,-.242f,.394f),P(.126f,.084f,1.374f),Ferro,Wall);
                for(int s=-1;s<2;s+=2){
                    var rod=p+P(0,-.264f,.389f+s*.559f);
                    Run(rod,rod+Y*1.132f,.021f,Bare,false,6);
                }
            }
        }
        var bend=P(-1.225f,3.041f,-14.62f);
        Ferrule(bend,X,.127f,.134f,Ferro,10);
        Ferrule(bend-Y*.119f,Y,.199f,.061f,Bare,8);
        var light=Z*-10.37f;
        for(int j=-1;j<2;j+=2){
            var start=light+X*(j*2.898f);
            Run(start+Y*.165f,start+Y*3.338f,.091f,j<0?"7b7055":"a57245",false,8);
            Ferrule(start+Y*1.499f,Y,.188f,.128f,Ferro,9);
            var bendPt=start+Y*3.561f;
            Sweep(bendPt,Y,X*j,.226f,.091f,j<0?"7b7055":"a57245",8);
            Run(bendPt+X*j*.222f,bendPt+X*j*8.456f,.091f,j<0?"7b7055":"a57245",false,8);
            Ferrule(bendPt+X*j*1.928f,X,.154f,.122f,Bare,8);
            var box=start+P(j*.521f,1.467f,-.043f);
            yard.Box(box,P(.671f,1.229f,.347f),Ferro,Wall);
            yard.Press(box-Z*.176f,X*.652f,Y*1.159f,.023f,.024f,j<0?"6a8178":"8c5139","a09576");
            var fuse=box-Z*.231f+Y*.131f;
            Ferrule(fuse,Z,.071f,.141f,"4d4b40",12);
            Ferrule(fuse-Z*.048f,Z,.063f,.105f,"95835f",9);
            yard.Rod(fuse-Z*.096f-Y*.08f,fuse-Z*.102f+Y*.133f+X*j*.071f,.057f,"453c33",Wall);
            for(int k=0;k<3;k++)yard.Box(box+P(0,-.334f+k*.057f,-.201f),P(.368f,.032f,.049f),Midnight,Wall);
            var hanger=start+P(j*.62f,3.112f,-.566f);
            for(int k=0;k<3;k++){
                var cable=hanger-Z*(.167f*k);
                var end=cable+X*(j*8.046f);
                yard.Wire(cable,end,.395f+.097f*k,.029f,Tar,12);
                Run(cable,hanger+P(0,.421f,.487f),.024f,Tar,false,5);
                Run(end,end+P(0,.567f,.414f),.024f,Tar,false,5);
            }
            // Two short bollards, set outside the straight path through the frame.
            var bollard=start-Z*.447f;
            Ferrule(bollard+Y*.494f,Y,.988f,.127f,Ochre,10);
            Ferrule(bollard+Y*.136f,Y,.272f,.176f,Ferro,10);
            Ferrule(bollard+Y*.817f,Y,.123f,.131f,Midnight,10);
            yard.Barrier(bollard+Y*.494f,P(.291f,.988f,.291f));
        }
        Trough(P(-19.67f,0,-11.236f),P(19.67f,0,-11.236f),.377f);
    }

    void ServiceDoors(){
        for(int s=-1;s<2;s+=2){
            yard.Subgroup(s<0?21:24);
            var u=-s*Z;var n=-X*s;
            var p=P(19.687f*s,1.376f,-13.317f);
            var q=Frame(u);
            yard.BoxQ(p,P(3.397f,2.759f,.316f),q,"3d423a",Wall,true);
            for(int k=-1;k<2;k+=2){
                var leaf=p+n*.174f+u*(k*.748f);
                yard.Press(leaf,u*1.461f,Y*2.573f,.061f,.047f,s<0?"657169":"606658","776b52");
                var handle=leaf-u*(k*.597f)+n*.112f;
                yard.BoxQ(handle,P(.228f,.429f,.09f),q,"3f4740",Wall);
                yard.BoxQ(handle+n*.079f,P(.065f,.323f,.094f),q,Bare,Wall);
                for(int j=0;j<4;j++){
                    var rib=leaf+n*.074f+Y*(.993f-j*.661f);
                    yard.BoxQ(rib,P(1.229f,.113f,.074f),q,Ferro,Wall);
                }
                var shutter=leaf+Y*.629f+n*.064f;
                yard.BoxQ(shutter,P(.867f,.356f,.163f),q,Ferro,Wall);
                yard.BoxQ(shutter+n*.088f,P(.773f,.249f,.027f),q,"202d2c",Grate);
                for(int j=-2;j<=2;j++)yard.BoxQ(shutter+n*.119f+u*(j*.154f),P(.018f,.311f,.021f),q,Bare,Wall);
            }
            var light=p+Y*1.58f+n*.166f;
            yard.BoxQ(light,P(1.367f,.191f,.586f),q,Midnight,Wall);
            yard.BoxQ(light-Y*.105f,P(.986f,.061f,.309f),q,s>0?"957663":"bfcbb9",-1,false,.5f,s>0?.556f:1.04f);
            var island=P(s*8.327f,0,-15.592f);
            yard.Box(island+Y*.75f,P(3.831f,1.496f,.767f),s<0?"6a806d":"65583c",Sheet,true);
            yard.Box(island+Y*1.539f,P(3.901f,.1f,.868f),Bare,Wall);
            for(int j=-1;j<2;j+=2)yard.Box(island+X*(j*1.718f)+Y*.714f+Z*.379f,P(.14f,1.422f,.19f),Ferro,Wall);
            var shelf=island+X*.376f+Z*.401f;
            Plaque(s>0?Gauge.Volts:Gauge.Automatic,shelf+Y*1.089f+Z*.029f,-X,s>0?1.031f:.501f,s>0?.293f:.341f,.055f);
            var duct=P(s*17.853f,.927f,-15.388f);
            yard.Box(duct,P(2.226f,1.869f,1.069f),"656852",Wall,true);
            yard.Box(duct+Y*.953f,P(2.341f,.086f,1.123f),"858b78",Wall);
            for(int j=0;j<4;j++){
                var sleeve=duct+Z*.552f+Y*(-.582f+.231f*j);
                yard.Box(sleeve,P(1.785f,.17f,.12f),j==2?Midnight:Slate,Wall);
                yard.Box(sleeve+Z*.082f,P(.586f,.047f,.037f),Bare,Wall);
            }
        }
    }

    void BridgeSteps(){
        // Narrow maintenance gallery above the intake, supported from the
        // original portal frames. Access is by a folded extension ladder.
        var p=P(-7.932f,4.211f,3.575f);
        yard.Box(p,P(1.681f,.219f,13.677f),"70634e",Grate);
        for(int k=-1;k<2;k+=2){
            var beam=p+X*(k*.745f);
            yard.Box(beam-Y*.172f,P(.184f,.279f,13.771f),Ferro,Wall);
            yard.Box(beam-Y*.294f,P(.251f,.047f,13.786f),Bare,Wall);
        }
        Guard(p+P(.805f,.118f,-6.663f),p+P(.805f,.118f,6.581f),1.052f,9,false);
        foreach(float z in new[]{-3.061f,-1.777f,2.691f,5.587f,9.041f}){
            var foot=P(-8.791f,3.194f,z);
            yard.Rod(foot,foot+X*1.524f+Y*.847f,.111f,Bare,Wall);
            yard.Box(foot+X*.818f+Y*.768f,P(1.717f,.139f,.141f),Ferro,Wall);
        }
        var ladder=P(-8.344f,.247f,-1.611f);
        Ladder(ladder,Z,3.778f);
        yard.Barrier(ladder+Y*1.691f,P(.443f,3.781f,.696f));
        var lamp=P(-7.346f,3.277f,5.394f);
        Ferrule(lamp+Y*.483f,Y,.779f,.024f,Tar,6);
        yard.Box(lamp+Y*.182f,P(.238f,.611f,.252f),Ferro,Wall);
        yard.Tube(lamp-Y*.143f,lamp-Y*.019f,.164f,.168f,"d8481e",-1,10,false,1.051f);
        Ferrule(lamp-Y*.168f,Y,.081f,.162f,Oxide,10);
        for(int k=-1;k<2;k+=2)yard.Box(lamp+X*(k*.144f)-Y*.088f,P(.021f,.167f,.153f),Tar,Wall);
        yard.Halo(lamp-Y*.083f,.83f,"ff682e",.513f);
        var cable=lamp+Y*.412f;
        yard.Wire(cable,cable+P(-1.401f,.321f,1.709f),.242f,.028f,Tar,7);
        var riser=P(-8.271f,2.652f,2.911f);
        Ferrule(riser,Y,.197f,.192f,Oxide,10);
        Run(Flat(riser),riser+Y*1.457f,.166f,Bare,true,10);
        Wheel(riser-Y*.883f+X*.41f,Z,Y,.234f,"a74931");
        Ferrule(riser-Y*.883f+X*.175f,X,.377f,.063f,Crown,7);
    }
    void MainShadows(){
        var frame=P(8.577f,0,-1.653f);
        // A return bank against the west face of the relay wall. The gap at
        // the torn grille is clear all the way down to the water.
        for(int j=-1;j<2;j+=2){
            var line=frame+Z*(j*.562f);
            Run(line,line+Y*7.749f,.143f,j>0?"72624c":"83785c",true,10);
            Collar(line+Y*1.568f,Y,.146f,Ferro,6);
            Collar(line+Y*4.611f,Y,.154f,Oxide);
            Sweep(line+Y*8.087f,Y,X,.342f,.143f,Bare,10);
        }
        yard.Subgroup(31);
        var bay=P(8.48f,0,9.681f);
        yard.Box(bay+Y*1.349f,P(.779f,2.697f,1.394f),"5e6656",Wall,true);
        yard.Box(bay+Y*2.682f,P(.919f,.139f,1.531f),Ferro,Wall);
        var glass=bay+Y*1.727f-X*.442f;
        yard.Box(glass,P(.105f,.834f,1.197f),Bare,Wall);
        yard.Box(glass-X*.064f,P(.031f,.727f,1.101f),"192320",Grate);
        for(int k=0;k<4;k++)Run(bay+Y*2.646f+Z*(k*.21f-.318f),bay+Y*9.6f+Z*(k*.21f-.318f),.05f,Oxide,false,6);
        var pad=P(5.628f,.16f,10.841f);
        yard.Box(pad,P(3.929f,.332f,1.688f),"847660",Wall,true);
        for(int j=-1;j<=1;j++){
            var foot=pad+X*(j*1.22f)+Y*.313f;
            Ferrule(foot,Y,.429f,.478f,"484e46",13);
            var pipe=foot+Y*1.366f;
            Run(foot,pipe-Y*.429f,.343f,j==1?"705139":RelayPaint,true,14);
            Sweep(pipe,Y,Z,.447f,.341f,j==1?"705139":RelayPaint,12);
            Run(pipe+Z*.44f,pipe+Z*1.026f,.342f,j==1?"705139":RelayPaint,false,13);
            Collar(foot+Y*.665f,Y,.341f,Ferro,6);
            Collar(pipe+Z*.636f,Z,.337f,"8f7758");
        }
        yard.Subgroup(32);
        var crossing=P(-4.82f,1.818f,11.615f);
        yard.Box(crossing,P(3.653f,1.977f,.347f),"57574b",Wall,true);
        yard.Box(crossing-Z*.181f,P(3.397f,1.686f,.048f),"26332c",Grate);
        for(int j=-3;j<=3;j++){
            var bar=crossing+X*(.437f*j)-Z*.217f;
            yard.Box(bar,P(.052f,1.711f,.098f),Ferro,Wall);
        }
        for(int s=-1;s<2;s+=2){
            var p=P(2.173f*s,0,-8.637f);
            yard.Subgroup(46);
            Trough(p,P(2.173f*s,0,9.992f),.413f);
            var rack=P(6.978f*s,0,-9.166f);
            ShellBatch(rack);
            yard.Box(rack+Y*.704f,P(2.477f,1.391f,1.263f),"636956",Sheet,true);
            yard.Box(rack+Y*1.422f,P(2.509f,.096f,1.315f),Ferro,Wall);
            for(int j=0;j<4;j++){
                var pipe= rack+X*(s*(.812f-j*.448f))+Y*1.416f;
                Run(pipe,pipe+Y*5.339f,.103f,j%2==0?"756047":"827c6b",false,8);
                Ferrule(pipe+Y*.377f,Y,.164f,.143f,Bare,9);
                Sweep(pipe+Y*5.686f,Y,-Z,.348f,.102f,Bare,8);
                Run(pipe+Y*5.686f-Z*.34f,pipe+Y*5.686f-Z*.737f,.104f,Bare,false,8);
            }
        }
    }
}
}
