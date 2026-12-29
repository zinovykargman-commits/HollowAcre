// Original screen-printed plates, dispatch paperwork and instrument faces.
// Compile with Framework csc /r:System.Drawing.dll. Supply FieldKit.png, the
// project's Type directory and Workshop.png, in that order.
using System;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

class FieldKit {
    static readonly Random rng=new Random(344793);
    static readonly PrivateFontCollection typefaces = new PrivateFontCollection();
    static Graphics g;
    static FontFamily bold, type;
    static int w,h;
    const string Paper="e3d7ae", Ink="252b28", Oxide="813d2d", Ochre="dfb661", Cream="f2eaca", Navy="34423f";
    static Color C(string s,int alpha=255){return Color.FromArgb(alpha,ColorTranslator.FromHtml("#"+s));}
    static int R(int a,int b){return rng.Next(a,b);}
    static void Fill(float x,float y,float a,float b,string color,int alpha=255){
        using(var q=new SolidBrush(C(color,alpha)))g.FillRectangle(q,x,y,a,b);
    }
    static void Frame(float x,float y,float a,float b,string color,float width=2,int alpha=255){
        using(var pen=new Pen(C(color,alpha),width))g.DrawRectangle(pen,x,y,a,b);
    }
    static void Rule(float x,float y,float x1,float y1,string color,float width=2,int alpha=255){
        using(var pen=new Pen(C(color,alpha),width))g.DrawLine(pen,x,y,x1,y1);
    }
    static void Disc(float x,float y,float r,string color,int alpha=255, float line=0){
        if(line==0){using(var q=new SolidBrush(C(color,alpha)))g.FillEllipse(q,x-r,y-r,r*2,r*2);}
        else{using(var q=new Pen(C(color,alpha),line))g.DrawEllipse(q,x-r,y-r,r*2,r*2);}
    }
    static void Letter(float x,float y,float height,string str,string color=Ink,bool condensed=true,float limit=0,bool center=false,int alpha=255){
        using(var font=new Font(condensed?bold:type,height,condensed?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var paint=new SolidBrush(C(color,alpha))){
            float measured=g.MeasureString(str,font,9999,StringFormat.GenericTypographic).Width;
            float scale=limit>0?Math.Min(1,limit/measured):1;
            var p=g.Save();
            g.TranslateTransform(x-(center?measured*scale*.5f:0),y);
            g.ScaleTransform(scale,1);
            g.DrawString(str,font,paint,0,0,StringFormat.GenericTypographic);
            g.Restore(p);
        }
    }
    static void Board(int x,int y,int width,int height,string paper) {
        g.ResetTransform();g.ResetClip();g.TranslateTransform(x,y);
        w=width;h=height;
        g.SetClip(new Rectangle(-3,-3,w+6,h+6));Fill(-3,-3,w+6,h+6,paper);
        for(int i=0;i<w*h/5400+14;i++){
            int u=R(0,w),v=R(0,h);
            Rule(u,v,Math.Min(u+R(10,232),w),v+R(-2,3),i%3==0?"242922":"ffefbd",R(1,4),R(3,18));
        }
    }
    static void Age(int amt=100) {
        for(int i=0;i<amt;i++) {
            int u=R(0,w),v=R(0,h),k=R(0,4);
            if(k==0)u=R(1,14);else if(k==1)u=w-R(1,16);else if(k==2)v=R(1,15);else v=h-R(1,15);
            string tint=i%7==0?"ded5ae":i%5==0?"272b21":"774932";
            int length=R(4,39);
            for(int m=0;m<length;m++){
                int x=u+(k<2?R(-3,3):m),y=v+(k>=2?R(-3,3):m);
                Disc(x,y,R(1,5)*.74f,tint,R(19,149));
            }
        }
        for(int i=0;i<amt*4;i++){
            int u=R(1,w),v=R(0,h);
            Rule(u,v,u+R(-15,23),v+R(-6,8),i%2==0?"191d18":"ede4c9",.45f+(float)rng.NextDouble()*.94f,R(6,55));
        }
    }
    static void Pin(int x,int y){
        Disc(x+1,y+2,7,Ink,165);Disc(x,y,6,"a19b7d");
        Disc(x,y,4,"565444");Rule(x-3,y-2,x+3,y+2,Ink,2);
    }
    static void Badge(float u,float v,float s,string color){
        Disc(u,v,s,color,255,3.3f);
        for(int i=0;i<3;i++){
            var p=g.Save();g.TranslateTransform(u,v);g.RotateTransform(i*120);
            Rule(0,-s*.92f,0,-s*.29f,color,s*.164f);
            Rule(-s*.246f,-s*.58f,0,-s*.29f,color,s*.116f);
            Rule(s*.246f,-s*.58f,0,-s*.29f,color,s*.116f);g.Restore(p);
        }
        Disc(u,v,s*.171f,color,255,2.3f);
    }
    static void Code(int x,int y,int width,int height,string tint) {
        int k=x;
        while(k<x+width-4) {
            int m=R(1,4);
            Fill(k,y,m,height,tint);
            k+=m+R(1,4);
        }
    }
    static void Controls() {
        Board(4,4,1400,888,"252f2e");
        Frame(10,10,w-20,h-20,"b2af90",3);
        Badge(96,72,35,Ochre);
        Letter(159,21,79,"FIELD EQUIPMENT",Cream,true,680);
        Letter(811,45,33,"OPERATOR CARD   /   09",Ochre,false,497);
        Rule(47,137,1354,137,"b5b093",3);
        string[] left={"LEFT STICK","RIGHT STICK","EITHER HAND","RIGHT HIP","TRIGGER","A","OFF HAND GRIP","","X","B","Y"};
        string[] body={"Move  /  Click to run","Snap turn","Grip to carry / release to drop","Release at right hip to stow","Fire  /  Select on panel","Release magazine","Support / reload","Seat a magazine, then rack the action","Interact  /  Hold for cryo or aid","Headlamp","Mission panel  /  Return"};
        for(int i=0;i<left.Length;i++){
            int y=150+61*i+(i>=2?12:0)+(i>=8?12:0);
            if(i==2||i==8)Rule(47,y-6,1354,y-6,"999681",2);
            if(i==5||i>=8){
                Disc(94,y+28,24,Ochre,235,2.5f);
                Letter(94,y-1,44,left[i],Cream,true,36,true);
            } else Letter(68,y,45,left[i],Ochre,true,313);
            Letter(421,y,46,body[i],Cream,false,899);
        }
        Rule(390,146,390,845,"aaa78d",2,136);
        Pin(31,32);Pin(w-31,32);Pin(31,h-32);Pin(w-31,h-32);
        Age(290);
    }
    static void Gun(bool longgun) {
        Board(1412,longgun?184:4,632,172,"c3b693");
        Frame(7,7,618,158,"5f5842",3);
        Fill(20,20,124,132,Navy);
        Letter(82,18,91,longgun?"C4":"A9",Cream,true,105,true);
        Letter(82,121,20,longgun?"02":"01",Paper,false,105,true);
        Letter(166,17,65,longgun?"CARBINE":"SIDEARM",Ink,true,234);
        Letter(166,98,40,longgun?"5.56 mm":"9 mm",Ink,false,202);
        Code(414,36,177,57,Ink);
        Letter(414,105,20,longgun?"R / 090-6-22":"P / 021-5-14",Ink,false,177);Age(42);
    }
    static void Other() {
        Board(1412,364,632,128,"ceb568");
        for(int i=0;i<61;i++){
            int x=21+i*10;Rule(x,10,x,10+(i%5==0?32:i%2==0?20:12),Ink,i%5==0?3:2);
            if(i%5==0)Letter(x,46,21,(22+i).ToString(),Ink,false,33,true);
        }
        Rule(16,76,616,76,Ink);
        Letter(18,85,25,"REC 09      FM    46.70     CH 03",Ink,false,592);
        Rule(269,2,269,123,Oxide,7);
        Board(1412,500,632,194,"797858");
        Frame(7,7,w-14,h-14,Paper,2,125);
        Badge(81,98,49,Paper);
        Letter(157,16,57,"NIGHT SURVEY   /   09",Paper,true,429);
        Letter(157,87,28,"RESPIRATOR FILTERS",Paper,false,418);
        Letter(157,134,24,"LOT 37-B     QTY 12      II",Paper,false,437);
        Age(80);
        Board(1412,704,632,188,"883c2b");
        Frame(10,10,w-20,h-20,Paper,5,192);
        Letter(32,5,89,"COLD STORAGE",Cream,true,554);
        Letter(33,117,29,"KEEP SEALED DURING TRANSPORT",Paper,false,558);
        Age(75);
    }
    static void Names(){
        string[] texts={"PUMP HOUSE","HATCHERY","BARN","LOADING PEN","EXTRACTION","+ RESUPPLY","RECOVERY  09","MORTALITY LOG"};
        string[] baseColors={"533b26","3c483f","693c32","494232","3e473e","4d5942","3e4339","c7ba96"};
        for(int i=0;i<8;i++){
            Board(4+i%2*512,900+i/2*142,504,134,baseColors[i]);
            for(int j=0;j<41;j++){int y=R(0,h);Rule(0,y,w,y+R(-1,3),j%2==0?Ink:Paper,R(1,3),R(3,25));}
            string text=i==7?Ink:Cream;
            if(i>=3)Frame(6,6,w-12,h-12,text,2.6f,143);
            if(i==0||i==1||i==2){
                Letter(49,24,66,"0"+(i+1),"d09d5d",true,51,true);
                Rule(83,22,83,h-22,"caad74",2.3f,195);
                Letter(286,11,85,texts[i],text,true,355,true);
            }else Letter(252,12,85,texts[i],text,true,420,true);
            Pin(16,67); Pin(w-16,67);Age(81);
        }
        string[] labels={"CLEANING KIT","MAG SPRINGS","CARTRIDGES","SPARE PARTS","EAR PROTECTION","SEALS"};
        for(int i=0;i<labels.Length;i++){
            Board(4+336*(i%3),1468+164*(i/3),328,156,i==2?"b3b9ac":"c2b691");
            Letter(18,8,26,"S-0"+(i+3)+"     BIN  "+(4+5*i),Ink,false,284);
            Rule(13,46,315,46,Ink,1.8f);
            Letter(164,51,43,labels[i],Ink,true,290,true);
            Code(28,111,112,28,Ink);Letter(183,109,19,"SI   61-C",Oxide,false,128);
            Age(13);
        }
        Board(4,1808,1008,232,"c4b99a");
        Frame(6,6,w-12,h-12,Oxide,7);
        Fill(19,20,205,h-40,Oxide);
        Disc(110,115,67,Cream,255,5);
        Disc(125,93,29,Cream);Disc(108,124,36,Cream);
        using(var q=new SolidBrush(C(Cream)))g.FillPolygon(q,new[]{new Point(135,101),new Point(174,91),new Point(145,84)});
        Disc(127,80,6,Oxide);Disc(103,67,8,Cream);Disc(116,61,11,Cream);Disc(128,66,7,Cream);
        Rule(62,166,166,57,Oxide,16);Rule(62,166,166,57,Cream,8);
        Letter(259,7,111,"NO VISITORS",Oxide,true,675);
        Letter(259,145,43,"BIOSECURE POULTRY UNIT",Ink,false,679);
        Age(151);
    }
    static void Dispatch(){
        Board(1028,900,504,680,"dfd5b2");
        Frame(20,22,464,636,"695d46",2);
        Badge(71,70,31,Ink);
        Letter(121,33,35,"RETURN MANIFEST",Ink,true,319);
        Letter(121,79,14,"RECOVERY TEAM 09    /    SHEET 04",Ink,false,336);
        Fill(20,118,464,27,Ink);
        Letter(38,120,17,"TIME    CALL          RETURN    COUNT",Paper,false,430);
        string[] who={"S. WELLS","J. ROSS","V. KLINE","R. SONG","A. CAMP","L. NIXON","R. MOREY","P. WALL","L. REED"};
        for(int i=0;i<13;i++){
            int y=152+i*28;
            Rule(21,y+23,484,y+23,"837967",1);
            if(i<9){
                Letter(39,y,15,(i<3?"21":"22")+"."+R(10,59),Ink,false);
                Letter(124,y,16,who[i],Ink,false);
                Letter(310,y,16,i<2?"22.0"+(1+i):"-----",Ink,false);
                Letter(427,y,16,i<2?"1":"0",Ink,false);
            }
        }
        float[] divisions={111,296,407};
        foreach(float x in divisions)Rule(x,144,x,513,"837967",1);
        var q=g.Save();g.TranslateTransform(137,393);g.RotateTransform(-11);Frame(0,0,311,69,Oxide,4,225);
        Letter(155,0,51,"UNACCOUNTED FOR",Oxide,true,289,true,218);g.Restore(q);
        Letter(37,542,16,"LAST TRANSMISSION        23.16 LOCAL",Ink,false,426);
        Letter(37,575,18,"DO NOT ANSWER THE RADIO",Oxide,false,420);
        Code(42,608,169,31,Ink);Letter(248,613,15,"HA-09-F96   COPY 4",Ink,false);
        Rule(253,0,251,680,"8a7654",2,76);Rule(251,0,249,680,"ffefc3",2,142);Age(21);
        Board(1540,900,504,380,"b7b6a0");
        Frame(8,8,w-16,h-16,Ink,4);
        Fill(15,15,w-30,95,Navy);
        Letter(252,11,77,"WASH DOWN",Cream,true,406,true);
        Letter(252,113,64,"FOOTWEAR",Ink,true,395,true);
        Letter(252,199,38,"BEFORE LEAVING",Ink,false,445,true);
        Rule(27,266,w-27,266,Navy,4);Letter(252,280,29,"MILL CREEK  /  POULTRY",Oxide,false,436,true);
        Letter(252,318,26,"FLOCK CONTROL  14-A",Ink,false,435,true);
        Age(108);
        Board(1540,1288,504,292,"605b44");
        for(int i=0;i<2;i++){
            int u=133+239*i,v=145;
            Disc(u,v,115,"282e2d"); Disc(u,v,108,"c9c29b");
            Disc(u,v,103,"e5dcba");
            Disc(u,v,96,"605b4e",189,2);
            for(int j=0;j<=50;j++){
                double theta=(226-j*5.39)*Math.PI/180;
                float dx=(float)Math.Cos(theta),dy=-(float)Math.Sin(theta);
                float k=j%5==0?70:80;
                Rule(u+k*dx,v+k*dy,u+92*dx,v+92*dy,j>41?Oxide:Ink,j%5==0?3:1.5f);
                if(j%10==0)Letter(u+55*dx,v+55*dy-9,15,(j*(i==0?4:2)).ToString(),Ink,false,37,true);
            }
            Letter(u,v+22,19,i==0?"PSI":"°F",Ink,false,56,true);
            Letter(u,v+53,12,"M-C",Ink,false,55,true);
            Rule(u+23,v+17,u+(i==0?-58:53),v-41,Oxide,5);Disc(u,v,12,Ink);
        }
        for(int k=0;k<4;k++){
            Board(1028+(k%2)*512,1588+(k/2)*228,504,217,k==0?"37433a":k==1?"b8ad86":k==2?"783e31":"ac9356");
            if(k==0){
                Frame(11,11,w-22,h-22,Paper,2.5f,201);
                Letter(29,8,75,"MEDICAL SUPPLY",Cream,true,432);
                Letter(29,112,28,"CHECK SEALS BEFORE USE",Cream,false,438);
                Letter(29,159,23,"PACK  7A  /   SITE  09",Paper,false,434);
            } else if(k==1){
                Letter(27,14,55,"DIESEL FUEL",Ink,true,296);
                Code(342,25,123,44,Ink);Rule(20,84,w-20,84,Ink,3);
                Letter(32,96,37,"NO OPEN FLAMES",Oxide,false,429);
                Letter(32,151,28,"U.S.   /   20 LITERS",Ink,false,430);
            } else if(k==2){
                Letter(250,2,103,"RETURN AIR",Cream,true,414,true);
                Letter(250,141,33,"KEEP VENT CLEAR",Paper,false,408,true);
                Frame(7,7,w-14,h-14,Paper,3);
            }else{
                Letter(36,9,50,"LIVE CIRCUIT",Ink,true,295);Rule(37,72,466,72,Ink,4);
                Letter(40,86,52,"DISCONNECT",Ink,true,281);Letter(40,149,27,"BEFORE SERVICE",Ink,false,295);
                Point[] a={new Point(424,81),new Point(366,139),new Point(407,139),new Point(384,202),new Point(453,119),new Point(412,119)};
                using(var glyph=new SolidBrush(C(Ink)))g.FillPolygon(glyph,a);
            }
            Age(62);
        }
    }
    static void Workshop(){
        // Daily farm records. Counts continue for two shifts after the house
        // emptied. They have no effect on the three target nests.
        Board(4,4,360,464,"cfc6a2");
        Frame(11,14,338,437,Navy,2);
        Letter(22,21,23,"MILL CREEK POULTRY",Navy,true,242);
        Letter(274,23,18,"NO. 04",Oxide,false,55);
        Letter(22,54,14,"PRODUCTION     /     HOUSE B",Navy,false,283);
        Rule(11,84,349,84,Navy,2);
        Fill(12,85,336,27,Navy);
        Letter(22,89,14,"DATE    LIVE    LOST    EGGS   BY",Cream,false,321);
        var live=new[]{615,615,613,601,559,347,18,0,0,0};
        var eggs=new[]{518,497,486,517,396,260,71,114,191,302};
        for(int i=0;i<12;i++){
            int y=114+23*i;
            Rule(11,y+21,349,y+21,"77765e",1);
            if(i>=live.Length)continue;
            Letter(20,y,14,"10/"+(18+i),Ink,false);
            Letter(91,y,16,live[i].ToString(),Ink,false);
            Letter(162,y,16,(i==0?0:live[i-1]-live[i]).ToString(),Ink,false);
            Letter(228,y,16,eggs[i].ToString(),i>6?Oxide:Ink,false);
            Letter(297,y,15,i<8?"JM":i==8?"LE":"",Ink,false);
        }
        foreach(int x in new[]{77,145,210,281})Rule(x,111,x,387,"77765e",1);
        using(var pen=new Pen(C("9d3825",219),3)){
            g.DrawEllipse(pen,216,271,62,74);
            g.DrawEllipse(pen,214,272,68,69);
        }
        Letter(23,406,11,"SUPERVISOR  ____________________",Ink,false,318);
        var state=g.Save();g.TranslateTransform(144,375);g.RotateTransform(-8);
        Frame(0,0,175,47,Oxide,3,220);Letter(88,0,35,"RECOUNT",Oxide,true,147,true,225);g.Restore(state);
        Rule(170,2,167,464,"9a8a69",2,104);Rule(171,0,169,463,Paper,3,107);Age(22);
        Board(372,4,342,464,"dbcba2");
        Frame(11,14,320,436,Ink,2);
        Letter(23,21,31,"WATER SERVICE CARD",Ink,true,292);
        Rule(23,68,316,68,Ink,2);Letter(23,76,13,"WELL HOUSE      MC-144 / 3",Ink,false,298);
        Fill(12,105,318,27,Navy);Letter(23,110,13,"DATE    PSI    WORK       TECH",Cream,false,305);
        string[] work={"CHECK","GREASE","SCREEN","PRIME","CLEAR","CLEAR","CLOG","CLOG","CLOG"};
        for(int i=0;i<11;i++){
            int y=135+i*22;
            Rule(13,y+20,329,y+20,Ink,1,174);
            if(i>=work.Length)continue;
            Letter(22,y,14,"10/"+(19+i),Ink,false);
            Letter(92,y,15,(112-i*9).ToString(),i>=7?Oxide:Ink,false);
            Letter(151,y,14,work[i],i>=7?Oxide:Ink,false);
            Letter(262,y,14,i<5?"RG":"SL",Ink,false);
        }
        foreach(int x in new[]{76,136,249})Rule(x,132,x,376,Ink,1,174);
        Letter(24,399,17,"ISOLATE  No. 3",Oxide,false,276);
        Letter(23,425,10,"COPY 01  /  RETAIN IN PUMP HOUSE",Ink,false,290);
        Disc(173,16,8,"765c45");Disc(173,16,5,Ink);Age(32);
        Board(722,4,298,132,"d3b05c");
        Frame(7,7,284,118,Ink,4);
        Letter(149,10,52,"HIGH VOLTAGE",Ink,true,250,true);
        Rule(21,78,277,78,Ink,3);Letter(149,88,20,"480 V    3 PHASE",Ink,false,252,true);Age(41);
        Board(722,144,298,184,"c8b88e");
        for(int k=0;k<2;k++)Fill(13,17+142*k,272,8,"55705a");
        for(int j=0;j<7;j++){
            Rule(60,134,60,39,"556348",3);
            for(int k=-1;k<=1;k+=2)Rule(60,119-11*j,60+k*19,104-11*j,"556348",6);
        }
        Letter(173,31,28,"MILL CREEK",Navy,true,174,true);
        Letter(175,61,47,"LAYER 16",Ink,true,184,true);
        Letter(173,125,15,"COMPLETE FEED",Navy,false,182,true);Age(39);
        Board(722,336,298,132,"ad9f7b");
        Fill(12,12,274,53,Oxide);Letter(149,12,42,"DANGER",Cream,true,230,true);
        Letter(149,68,35,"DO NOT OPERATE",Ink,true,253,true);Frame(5,5,288,122,Ink,3,198);Age(48);
        for(int i=0;i<2;i++){
            Board(4+i*252,476,244,244,"403e33");
            Disc(122,122,122,"6a6b5b");Disc(122,122,118,"252b28");
            Disc(122,122,111,"c1b792");Disc(122,122,102,"dccfa9");
            Disc(122,122,99,"6d6a54",230,1.6f);
            for(int k=0;k<=60;k++){
                double angle=(225-4.5*k)*Math.PI/180;
                float dx=(float)Math.Cos(angle),dy=-(float)Math.Sin(angle);
                int r=k%5==0?73:82;
                Rule(122+r*dx,122+r*dy,122+94*dx,122+94*dy,k>=50?Oxide:Ink,k%5==0?3.2f:1.62f);
                if(k%10==0) Letter(122+56*dx,122+56*dy-10,14,(k*(i==0?3:2)).ToString(),Ink,false,33,true);
            }
            Letter(122,97,13,"MCR",Ink,true,48,true);
            Letter(122,140,19,i==0?"PSI":"DEG F",Ink,false,66,true);
            Letter(122,186,10,i==0?"348 / 4":"403 / 7",Ink,false,83,true);
            Rule(108,111,136,111,Ink,1);Age(15);
        }
        Board(508,476,248,244,"283432");
        Frame(6,6,236,232,"b6ab8e",3);
        foreach(int x in new[]{20,227})foreach(int y in new[]{20,222})Pin(x,y);
        Letter(124,18,22,"PUMP CONTROL",Paper,true,184,true);
        Letter(124,54,15,"OFF",Paper,false,60,true);
        Letter(43,84,15,"HAND",Paper,false,58,true);Letter(199,84,15,"AUTO",Paper,false,58,true);
        for(int j=-1;j<2;j++)Rule(124+60*j,j==0?77:105,124+42*j,j==0?94:116,Paper,3);
        Disc(124,147,39,"c1b28f",160,2);Letter(124,204,12,"PH - 3",Paper,false,89,true);Age(24);
        Board(764,476,256,244,"696950");
        Frame(5,5,246,234,Ink,2);Letter(128,14,37,"MODEL  14",Ink,true,195,true);
        Fill(12,69,232,23,Navy);Letter(128,72,13,"FILTER & SEPARATOR",Paper,false,213,true);
        string[] facts={"RATE        140 GPM","PRES        175 PSI","MFR         16 - 71","SER.       662-3704"};
        for(int i=0;i<4;i++){Letter(20,97+i*27,13,facts[i],Ink,false,213);Rule(14,119+i*27,242,119+i*27,Ink,1,170);}
        Age(53);
        for(int j=0;j<3;j++){
            Board(4+j*340,728,332,104,j==2?"803c2f":"354139");
            Frame(6,6,320,92,"aca484",2);
            Pin(22,51);Pin(310,51);
            Letter(165,3,72,"PUMP 0"+(j+1),Paper,true,232,true);
            Age(47);
        }
        Board(4,840,332,180,"c2af72");
        Fill(10,11,312,54,Ink);Letter(166,9,44,"CAUTION",Ochre,true,258,true);
        Letter(166,72,32,"KEEP HANDS CLEAR",Ink,true,289,true);
        Letter(165,123,20,"MOVING PARTS",Ink,false,288,true);Age(33);
        Board(344,840,332,180,"b7aa89");
        Fill(14,12,304,34,Oxide);Letter(165,12,26,"MILL CREEK POULTRY",Paper,true,271,true);
        Letter(165,56,38,"HATCHING EGGS",Ink,true,284,true);
        Letter(165,115,20,"STORE COOL & DRY",Ink,false,269,true);
        Frame(7,6,318,168,Navy,2);Age(44);
        Board(684,840,332,180,"beac85");
        Letter(165,12,28,"FARM SUPPLY",Ink,false,275,true);Rule(20,60,312,60,Oxide,5);
        Letter(166,53,60,"BARN LIME",Oxide,true,275,true);
        Letter(166,132,18,"NET WT. 50 LBS",Ink,false,254,true);Age(41);
    }
    static void Wear(Bitmap img){
        var rect=new Rectangle(0,0,img.Width,img.Height);
        var lockbits=img.LockBits(rect,ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);
        var bytes=new byte[img.Width*img.Height*4];
        Marshal.Copy(lockbits.Scan0,bytes,0,bytes.Length);
        for(int y=0;y<img.Height;y++){
            double grain=0,band=0;
            for(int x=0;x<img.Width;x++){
                double n=rng.NextDouble()-.5;
                grain=.86*grain+n*3; band=.97*band+n*1.43;
                double wear=n*19+grain+band+4*Math.Sin(.153*y+.031*x)+2*Math.Cos(.11*x+.173*y);
                int k=(y*img.Width+x)*4;
                for(int q=0;q<3;q++)bytes[k+q]=(byte)Math.Max(0,Math.Min(255,bytes[k+q]+wear));
            }
        }
        Marshal.Copy(bytes,0,lockbits.Scan0,bytes.Length);
        img.UnlockBits(lockbits);
    }
    static void Main(string[] args){
        typefaces.AddFontFile(System.IO.Path.Combine(args[1],"BarlowCondensed-Bold.ttf"));
        typefaces.AddFontFile(System.IO.Path.Combine(args[1],"IBMPlexMono-Medium.ttf"));
        foreach(var face in typefaces.Families)if(face.Name.Contains("Barlow"))bold=face;else type=face;
        using(var image=new Bitmap(2048,2048,PixelFormat.Format32bppArgb)){
            using(g=Graphics.FromImage(image)){
                g.Clear(C(Navy));g.SmoothingMode=SmoothingMode.AntiAlias;
                g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
                Controls();Gun(false);Gun(true);Other();Names();Dispatch();
            }
            Wear(image);image.Save(args[0],ImageFormat.Png);
        }
        if(args.Length>2)using(var image=new Bitmap(1024,1024,PixelFormat.Format32bppArgb)){
            using(g=Graphics.FromImage(image)){
                g.Clear(C(Navy));g.SmoothingMode=SmoothingMode.AntiAlias;
                g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
                Workshop();
            }
            Wear(image);image.Save(args[2],ImageFormat.Png);
        }
    }
}
