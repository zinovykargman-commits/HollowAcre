// Print the survey map, issue forms and labels as one original surface atlas.
// Compile with Framework csc /r:System.Drawing.dll. The only argument is the output PNG.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Drawing.Imaging;
class Survey {
 static Random rnd=new Random(4387);
 static Graphics g;
 static SolidBrush ink=new SolidBrush(Color.FromArgb(49,47,36)),red=new SolidBrush(Color.FromArgb(137,38,27)),white=new SolidBrush(Color.FromArgb(229,221,189));
 static Pen graphite=new Pen(ink,2),pencil=new Pen(Color.FromArgb(132,85,64,50),1),marker=new Pen(red,7);
 static void T(int x,int y,int h,string s,bool bold=false,Brush fill=null){
   using(var f=new Font(bold?"Arial Narrow":"Consolas",h,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
    g.DrawString(s,f,fill??ink,x,y,StringFormat.GenericTypographic);
 }
 static int N(int a,int b){return rnd.Next(a,b);}
 static void Circle(int x,int y,int r){
   var p=new PointF[54];double jitter=0;
   for(int i=0;i<p.Length;i++){double a=(i-.3)*.125; jitter=jitter*.84+(rnd.NextDouble()-.5)*3.25;
    p[i]=new PointF((float)(x+Math.Cos(a)*(r+jitter)*1.22),(float)(y+Math.Sin(a)*(r+jitter)+Math.Cos(a)*9));}
   marker.LineJoin=LineJoin.Round;g.DrawLines(marker,p);
 }
 static void Map(){
   g.FillRectangle(new SolidBrush(Color.FromArgb(210,203,168)),0,0,2048,1024);
   g.SetClip(new Rectangle(40,40,1966,933));
   using(var grass=new SolidBrush(Color.FromArgb(43,50,84,42))){
    for(int i=0;i<3300;i++){
     int x=N(0,2048),y=N(0,1024);
     double creek=1410+Math.Sin(y*.009)*93+Math.Cos(y*.014)*35;
     if((x>533 && x<1352&& y>170&&y<840) || (x>1550 && y<700))continue;
     if(Math.Sin(x*.009)+Math.Cos(y*.02)+Math.Cos(x*.011-y*.009)<-.8)continue;
     g.FillEllipse(grass,x,y,N(2,57),N(3,42));
     if(i%6==0)g.DrawLine(pencil,x+5,y,x+10,y+9);
    }
   }
   var topo=new Pen(Color.FromArgb(130,128,90,53),1.4f);
   for(int n=-22;n<53;n++){
    var p=new Point[164];
    for(int i=0;i<p.Length;i++){
     int x=i*13;double t=n*.152;
     double y=73+21*n+Math.Sin(x*.004+t*.71)*83+Math.Sin(x*.021+t*.77)*15+Math.Cos(x*.012+t*.639)*43+Math.Cos(x*.067+t)*2.29;
     if(x>520&&x<1380)y=y*.84+78;
     p[i]=new Point(x,(int)y+N(-1,2));
    }
    topo.Width=n%5==1?2.6f:1.1f;g.DrawLines(topo,p);
   }
   for(int i=0;i<21;i++){
    g.DrawLine(pencil,30+99*i,37,30+99*i,983);
    g.DrawLine(pencil,37,30+99*i,2008,30+99*i);
    T(40+99*i,48,15,(149+i*2).ToString());T(42,33+99*i,14,(227+i*2).ToString());
   }
   var river=new Pen(Color.FromArgb(88,121,129),5.4f);
   var line=new Point[127];for(int i=0;i<127;i++){
     int y=i*9;line[i]=new Point((int)(1451+Math.Sin(y*.009)*79+Math.Cos(y*.02)*36+Math.Cos(y*.048)*11)+N(-3,4),y);}
   g.DrawLines(river,line);
   var rd=new Pen(Color.FromArgb(112,99,78),24);rd.LineJoin=LineJoin.Round;
   var verge=new Pen(white,18);verge.LineJoin=LineJoin.Round;
   var lane=new Point[]{new Point(109,1090),new Point(315,845),new Point(668,834),new Point(906,771),new Point(1481,795),new Point(1644,732),new Point(2077,551)};
   g.DrawLines(rd,lane);g.DrawLines(verge,lane);rd.Width=19;verge.Width=14;
   lane=new Point[]{new Point(907,774),new Point(910,642),new Point(939,507),new Point(931,249)};
   g.DrawLines(rd,lane);g.DrawLines(verge,lane);
   g.DrawLine(rd,669,486,1183,498);g.DrawLine(verge,669,486,1183,498);
   g.DrawRectangle(graphite,549,127,798,592);
   g.FillRectangle(ink,823,176,227,109);g.FillRectangle(ink,586,404,130,154);
   g.FillRectangle(ink,1145,419,138,148);g.FillEllipse(ink,630,206,59,59);g.FillEllipse(ink,703,237,46,46);
   g.FillRectangle(ink,627,604,123,94);
   T(642,637,27,"SHOP",true,white);
   g.DrawRectangle(new Pen(ink,5),878,334,117,98);g.FillEllipse(ink,1225,193,66,66);
   Circle(928,230,119);Circle(650,478,106);Circle(1215,491,98);
   T(819,181,31,"   3   BARN",true,white);T(532,572,26,"PUMP HOUSE",true,red);T(1132,614,29,"HATCHERY",true,red);
   T(1003,353,24,"PEN",true,red);
   g.DrawLine(marker,882,785,933,549);g.DrawLine(marker,933,549,898,581);g.DrawLine(marker,933,549,954,595);
   T(842,839,31,"ENTRY",true,red);
   g.FillRectangle(white,1517,58,450,261);g.DrawRectangle(new Pen(ink,4),1517,58,450,261);
   T(1542,82,32,"SECTOR   17 / NW");T(1541,131,62,"HOLLOW ACRE",true);
   T(1545,216,23,"NIGHT SURVEY    1 : 500");T(1544,259,20,"ROUTE 6       SHEET 3 OF 4");
   for(int j=0;j<6;j++){g.FillRectangle(j%2==0?ink:white,1612+j*57,885,57,14);g.DrawRectangle(graphite,1612+j*57,885,57,14);}
   T(1612,903,20,"0      10      20      30M");
   g.ResetClip();g.DrawRectangle(new Pen(ink,3),39,39,1967,935);
   for(int j=1;j<6;j++){
    int x=j*345-5;for(int i=0;i<14;i++)g.DrawLine(new Pen(Color.FromArgb(51-i*3,63,51,34),1.17f),x+i,0,x+i,1023);
    g.DrawLine(new Pen(Color.FromArgb(90,255,253,235),4f),x-1,0,x-1,1024);
   }
   g.DrawLine(new Pen(Color.FromArgb(87,52,39,22),2.3f),0,511,2048,511);
   g.DrawLine(new Pen(Color.FromArgb(101,255,255,221),4f),0,515,2048,515);
 }
 static void PumpPlan(){
   // The maintenance copy is a dyeline print with the two last seen positions
   // circled by hand and an electrician's errata strip along the right edge.
   var paper=new SolidBrush(Color.FromArgb(202,211,189));
   var blue=new SolidBrush(Color.FromArgb(33,57,73));
   var line=new Pen(blue,6);var thin=new Pen(blue,2);
   var grid=new Pen(Color.FromArgb(51,43,75,93),1.2f);
   g.FillRectangle(paper,0,0,2048,1024);
   for(int i=0;i<64;i++){
     g.DrawLine(grid,45+i*32,40,45+i*32,980);
     if(i<30)g.DrawLine(grid,40,46+32*i,2008,46+32*i);
   }
   g.DrawRectangle(line,40,39,1968,940);g.DrawRectangle(thin,51,49,1946,920);
   g.DrawLine(line,546,40,546,980);g.DrawLine(line,1491,40,1491,980);
   T(84,82,31,"BOROUGH OF",true,blue);T(80,120,62,"CINDER VALE",true,blue);
   T(82,210,34,"WATER DEPARTMENT",true,blue);
   g.DrawLine(thin,75,276,510,276);
   T(78,310,26,"NORTH SPILLWAY",false,blue);
   T(77,357,41,"PUMP HOUSE  06",true,blue);
   T(82,428,25,"LOWER GALLERY",false,blue);
   T(82,472,24,"SECTIONS A-A / B-B",false,blue);
   T(82,553,21,"EXISTING SITE       1:200",false,blue);
   g.DrawLine(line,86,674,480,674);
   for(int i=0;i<5;i++){
      g.DrawRectangle(thin,86+78*i,646,78,28);
      if(i%2==0)g.FillRectangle(blue,86+78*i,646,78,28);
   }
   T(84,689,18,"0     5     10    15    20    25",false,blue);
   g.TranslateTransform(101,794);g.RotateTransform(-6);
   g.DrawRectangle(new Pen(red,6),0,0,364,94);T(21,16,43,"LOW WATER",true,red);
   g.ResetTransform();
   // 17.6 drawing units per metre, north up.
   Func<int,int> col=x=>1015+(int)(x*17.6);
   Func<int,int> row=z=>525-(int)(z*17.6);
   var wall=new Pen(blue,12);
   Action<int,int,int,int> W=(x,z,x2,z2)=>g.DrawLine(wall,col(x),row(z),col(x2),row(z2));
   W(-22,-16,22,-16);W(-22,25,22,25);W(-22,-16,-22,25);W(22,-16,22,25);
   W(-7,-23,-7,-16);W(7,-23,7,-16);W(-7,-23,7,-23);
   g.DrawLine(new Pen(paper,19),col(-2),row(-16),col(2),row(-16));
   foreach(int x in new[]{-9,9}){
       W(x,-10,x,-8);W(x,-4,x,5);W(x,9,x,12);
       W(x,12,x,18);W(x,21,x,25);
   }
   foreach(int z in new[]{12,-10}){
     W(-22,z,-16,z);W(-12,z,-2,z);W(2,z,12,z);W(16,z,22,z);
   }
   foreach(int s in new[]{-1,1}){
     int x=col(s*5);g.DrawLine(new Pen(blue,6),x,row(8),x,row(-6));
     for(int j=0;j<3;j++){
       int y=row(j*5-4);g.FillRectangle(paper,x-27,y-31,54,62);g.DrawRectangle(thin,x-27,y-31,54,62);
       g.DrawEllipse(line,x-20,y-20,40,40);g.DrawLine(thin,x-12,y+10,x+12,y-10);
     }
     int px=col(s*14),py=row(s<0?-2:4);
     g.DrawRectangle(line,px-31,py-24,62,48);g.DrawEllipse(thin,px-17,py-17,34,34);
     g.DrawLine(thin,px-32,py,px-66,py);g.DrawLine(thin,px+32,py,px+68,py);
     Circle(px,py,52);
     int u=col(s*14),v=row(s<0?17:18);
     g.DrawLine(marker,u-17,v-15,u+18,v+16);g.DrawLine(marker,u-18,v+21,u+15,v-20);
   }
   T(670,116,27,"CHANGE",true,blue);T(1183,117,27,"CLARIFIER",true,blue);
   T(677,394,30,"INTAKE",true,blue);T(1208,582,29,"RELAY",true,blue);
   T(942,849,32,"LIFT BAY",true,red);T(875,175,22,"NORTH RETURN",false,blue);
   T(931,750,26,"HEADER",true,blue);g.DrawLine(marker,1017,823,1017,690);
   g.DrawLine(marker,1017,690,993,721);g.DrawLine(marker,1017,690,1043,721);
   T(1542,91,32,"SHIFT REPORT",true,blue);
   T(1544,152,24,"00.18   INTAKE FAULT",false,blue);T(1544,196,24,"00.26   CREW SENT",false,blue);
   T(1544,240,24,"00.49   LOST CONTACT",false,blue);
   g.DrawLine(line,1537,318,1957,318);
   T(1541,371,29,"LAST POSITIONS",true,red);
   T(1541,431,31,"P. VOSS",true,blue);T(1541,472,25,"CHANGE ROOM",false,blue);
   T(1541,550,31,"D. HALE",true,blue);T(1541,594,25,"CLARIFIER",false,blue);
   g.DrawLine(thin,1537,705,1957,705);
   T(1541,769,25,"BOTH STARTERS",true,red);
   T(1541,814,25,"BEFORE ENTRY",true,red);
   T(1541,915,17,"DRAWING  C.V. 6 / 213 - D",false,blue);
   for(int j=1;j<6;j++){
      int x=j*342;for(int i=0;i<17;i++)g.DrawLine(new Pen(Color.FromArgb(45-i*2,53,66,54),1.17f),x+i,0,x+i,1023);
      g.DrawLine(new Pen(Color.FromArgb(95,240,255,233),4f),x-1,0,x-1,1024);
   }
   g.DrawLine(new Pen(Color.FromArgb(87,52,39,22),2.3f),0,511,2048,511);
   g.DrawLine(new Pen(Color.FromArgb(101,255,255,221),4f),0,515,2048,515);
 }
 static void Form(int x,int y,int k){
    g.TranslateTransform(x,y);
    g.FillRectangle(new SolidBrush(k==1?Color.FromArgb(175,175,148):Color.FromArgb(217,210,188)),0,0,500,717);
    g.DrawRectangle(graphite,30,30,440,656);
    T(53,52,19,"SITE 09   "+(k==0?"FI-388   REV 3.1":"LOG  21B   NIGHT"));
    T(50,93,42,k==0?"FIELD RETURN":"DUTY ROSTER",true);
    g.FillRectangle(ink,32,151,439,33);T(49,157,17," REF        UNIT           TIME",false,white);
    for(int j=0;j<13;j++){
      int a=184+32*j;g.DrawLine(pencil,32,a,468,a);
      if(j<10-k){T(55,a+7,17,"0"+N(101,627));T(212,a+7,16,"MTF 0"+N(1,9));T(340,a+7,16,N(10,23)+" : "+N(10,59));}
    }
    g.DrawLine(graphite,34,606,465,606);T(41,630,17,"OFFICER");
    for(int i=0;i<5;i++)g.DrawBezier(graphite,190+27*i,665,176+27*i,620,210+27*i,N(575,711),220+27*i,650);
    g.TranslateTransform(189,449);g.RotateTransform(-14);
    g.DrawRectangle(new Pen(red,6),0,0,245,69);T(16,9,39,k==0?"RESTRICTED":"OVERDUE",true,red);
    g.ResetTransform();
 }
 static void Tag(int y,string s,Color bg,Color fg){
    g.FillRectangle(new SolidBrush(bg),1033,y,996,216);
    g.DrawRectangle(new Pen(fg,5),1045,y+11,970,193);
    var font=new Font("Arial",121,FontStyle.Bold,GraphicsUnit.Pixel);
    var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center};
    g.DrawString(s,font,new SolidBrush(fg),new Rectangle(1043,y,974,215),format);
    for(int i=0;i<2;i++)g.FillEllipse(ink,1057+i*929,y+98,13,13);
 }
 static void Main(string[] a){
   var b=new Bitmap(2048,2048,PixelFormat.Format24bppRgb);
   using(g=Graphics.FromImage(b)){
     g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
     g.Clear(Color.FromArgb(181,165,128));if(a.Length==2)PumpPlan();else Map();Form(0,1034,0);Form(510,1034,1);
     Tag(1036,"EXIT",Color.FromArgb(133,32,19),white.Color);Tag(1270,"ARMORY",ink.Color,white.Color);
     Tag(1503,"SERVICE  9",Color.FromArgb(185,152,90),ink.Color);Tag(1739,"KEEP CLEAR",Color.FromArgb(186,153,92),ink.Color);
     T(19,1795,83,"9 mm",true);T(542,1795,83,"5.56 mm",true);
     for(int i=0;i<2;i++){g.DrawRectangle(new Pen(ink,6),8+i*515,1780,481,212);T(25+i*515,1916,40,i==0?"A9   PISTOL":"C4   CARBINE");}
   }
   var rect=b.LockBits(new Rectangle(0,0,2048,2048),ImageLockMode.ReadWrite,PixelFormat.Format24bppRgb);
   var data=new byte[rect.Stride*2048];System.Runtime.InteropServices.Marshal.Copy(rect.Scan0,data,0,data.Length);
   for(int y=0;y<2048;y++)for(int x=0;x<2048;x++){
      int w=N(-20,22)+(int)(7*Math.Sin(x*.245)*Math.Cos(y*.661)+3*Math.Cos(x*.07+y*.11));
      if(y>=1036&&x>=1030&&rnd.NextDouble()<.063)w+=N(-40,90);
      int id=y*rect.Stride+x*3;
      for(int j=0;j<3;j++)data[id+j]=(byte)Math.Max(0,Math.Min(255,data[id+j]+w));
   }
   System.Runtime.InteropServices.Marshal.Copy(data,0,rect.Scan0,data.Length);b.UnlockBits(rect);
   b.Save(a[0],ImageFormat.Png);
 }
}
