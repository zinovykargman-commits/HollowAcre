// Cinder Vale screen printing. Build with csc /r:System.Drawing.dll GaugePlate.cs.
// Arguments: output GaugePlate.png, directory containing the two game's typefaces.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing.Drawing2D;
using System.IO;

class GaugePlate {
    const string White="ebdfbd",Dark="293733",Coal="191e1d",Red="93392d",Gold="f1b749",Navy="254645",Rust="723827";
    static Graphics g;
    static FontFamily bold,mono;
    static PrivateFontCollection fonts=new PrivateFontCollection();
    static Random rnd=new Random(6098);
    static GraphicsState saved;
    static int w,h;
    static Color C(string c,int alpha=255){return Color.FromArgb(alpha,ColorTranslator.FromHtml("#"+c));}
    static void Fill(float x,float y,float a,float b,string c,int opacity=255) {
        using(var brush=new SolidBrush(C(c,opacity)))g.FillRectangle(brush,x,y,a,b);
    }
    static void Stroke(float x,float y,float a,float b,string c,float thickness=2,int opacity=255) {
        using(var pen=new Pen(C(c,opacity),thickness))g.DrawLine(pen,x,y,a,b);
    }
    static void Border(int inset,string c,float thickness=2) {
        using(var pen=new Pen(C(c),thickness))g.DrawRectangle(pen,inset,inset,w-1-inset*2,h-1-inset*2);
    }
    static void Disk(float x,float y,float radius,string c,float thickness=0,int opacity=255){
        using(var brush=new SolidBrush(C(c,opacity))) {
            if(thickness==0)g.FillEllipse(brush,x-radius,y-radius,2*radius,2*radius);
            else using(var pen=new Pen(brush,thickness))g.DrawEllipse(pen,x-radius,y-radius,2*radius,2*radius);
        }
    }
    static void Text(string value,float x,float y,float height,string c,int width=0,bool type=false,bool mid=false){
        using(var ink=new SolidBrush(C(c)))
        using(var face=new Font(type?mono:bold,height,type?FontStyle.Regular:FontStyle.Bold,GraphicsUnit.Pixel)){
            var size=g.MeasureString(value,face,5000,StringFormat.GenericTypographic);
            float scale=width>0?Math.Min(1,width/size.Width):1;
            var save=g.Save();g.TranslateTransform(x-(mid?size.Width*scale*.5f:0),y-size.Height*.52f+height*.025f);
            g.ScaleTransform(scale,1);g.DrawString(value,face,ink,0,0,StringFormat.GenericTypographic);g.Restore(save);
        }
    }
    static void Start(int x,int y,int width,int height,string coat){
        w=width;h=height;saved=g.Save();g.TranslateTransform(x,y);g.SetClip(new Rectangle(0,0,w,h));Fill(0,0,w,h,coat);
    }
    static void Finish(int weather=6,bool screws=false){
        if(screws)for(int i=0;i<4;i++){
            int x=(i&1)==0?13:w-13,y=i<2?13:h-13;
            Disk(x,y,5,Coal);Disk(x,y,3.5f,"9e936e");Stroke(x-2,y+2,x+2,y-2,Coal,2);
        }
        for(int j=0;j<w*h/126;j++){
            var col=rnd.Next(4)==0?White:j%4==0?Rust:Dark;
            int x=rnd.Next(w),y=rnd.Next(h);
            Fill(x,y,rnd.Next(1,7),rnd.Next(1,4),col,rnd.Next(8,weather*7+14));
        }
        for(int j=0;j<w*h/1390;j++){
            int x=rnd.Next(w),y=rnd.Next(h);
            Stroke(x,y,x+rnd.Next(-4,6),y+rnd.Next(6,65),Dark,rnd.Next(1,3),rnd.Next(5,weather*4+10));
        }
        for(int j=0;j<(w+h)*weather/14;j++){
            int x=rnd.Next(w),y=rnd.Next(h);
            if((j&1)==1)x=rnd.Next(3)*2==0?rnd.Next(8):w-rnd.Next(8);else y=(j&2)==0?rnd.Next(7):h-rnd.Next(6);
            Fill(x,y,rnd.Next(1,11),rnd.Next(1,6),j%5==0?Coal:Rust,rnd.Next(20,117));
        }
        g.Restore(saved);
    }
    static void Seal(int x,int y,int r,string c){
        Disk(x,y,r,c,r*.048f);Disk(x,y,r*.92f,c,r*.016f);
        float a=x,b=y;
        Fill(a-r*.56f,b-r*.26f,r*1.12f,r*.11f,c);
        for(int k=0;k<3;k++){
            float u=x+r*(k*.354f-.353f);
            Fill(u-r*.087f,b-r*.584f,r*.174f,r*.52f,c);
        }
        for(int j=0;j<3;j++)for(int k=0;k<30;k++){
            float u=r*(k/30f*1.303f-.651f),v=r*((k+1)/30f*1.303f-.651f);
            float z=b+r*(.12f+.204f*j);
            Stroke(a+u,z+r*.048f*(float)Math.Sin(u/r*10),a+v,z+r*.048f*(float)Math.Sin(v/r*10),c,r*.062f);
        }
    }
    static void Meter(int x,string units,int max){
        Start(x,244,232,232,Coal);Disk(116,116,114,"aea17e");Disk(116,116,112,"e2d9b9");Disk(116,116,107,Coal,2);
        for(int j=0;j<51;j++){
            double radians=(135+j*5.4)*Math.PI/180;
            float ca=(float)Math.Cos(radians),sa=(float)Math.Sin(radians),a=j%5==0?80:89;
            Stroke(116+ca*99,116+sa*99,116+ca*a,116+sa*a,j>40?Red:Dark,j%5==0?3:1.76f);
            if(j%5==0)Text((j*max/50).ToString(),116+ca*68,116+sa*68,15.2f,j>40?Red:Coal,30,false,true);
        }
        Text("CV • 6",116,79,13,Dark,59,true,true);
        Text(units,116,157,18,Coal,79,false,true);
        Text("WATER SERVICE",116,191,10,Dark,90,true,true);
        Stroke(81,175,151,175,Rust,1);Finish(2);
    }
    static void Brand(){
        Start(8,8,988,225,Navy);Border(8,White,3);Border(14,White,1);
        Seal(130,112,82,White);
        Text("CINDER VALE",261,88,128,White,647);Stroke(265,145,944,145,White,2);
        Text("PUMPING   STATION   No. 6",267,173,45,White,643,true);Finish(9,true);
        for(int j=0;j<2;j++){
            int x=1008+520*j;
            Start(x,8,508,130,j==0?Navy:Red);Border(6,White);
            Text(j==0?"INTAKE":"RELAY",32,47,66,White,255);
            Text("DRAIN PUMP",33,97,25,White,257,true);Fill(319,11,4,108,White);
            Text("0"+(j+1),404,64,119,White,142,false,true);Finish(8,true);
            Start(x,148,508,84,j==0?"d5cba9":"234339");
            Border(5,j==0?Dark:White);Text(j==0?"HOLD   TO   START":"HOLD   TO   VENT",253,43,57,j==0?Dark:White,456,false,true);Finish(6,true);
            Start(490+142*j,244,130,138,j==0?Navy:Red);Border(6,White);
            Text(j==0?"01":"02",65,69,112,White,104,false,true);Finish(8);
            Start(490+130*j,393,118,178,j==0?"d2a64c":"d2c59f");Border(5,Dark);
            Fill(8,9,102,53,Red);Text(j==0?"HOLD":"ISOLATE",59,35,30,White,92,false,true);
            Text(j==0?"BREAKER":"AIR",59,77,18,Dark,100,true,true);
            Text(j==0?"14  B":"7",59,112,52,Dark,90,false,true);Stroke(16,139,102,139,Rust,2);Text("CV-6",59,155,15,Dark,83,true,true);Finish(5);
        }
        Meter(8,"kPa",200);Meter(250,"AMPS",100);
        Start(782,244,208,133,"ad8f53");Border(7,Dark);
        Text("TYPE  E  /  6",104,28,17,Dark,163,true,true);Text("RIVERTON",104,58,36,Dark,175,false,true);
        Stroke(18,83,190,83,Dark,2);Text("1400 RPM   80 HP",104,102,15,Dark,167,true,true);Finish(7,true);
    }
    static void Duty(){
        Start(1008,244,420,514,"d9cda7");
        Fill(15,14,390,75,Navy);Seal(67,52,29,White);
        Text("NIGHT SHIFT",119,43,41,White,257);Text("MAINTENANCE   /   06",120,73,15,White,257,true);
        Text("BADGE",31,118,17,Coal,72,true);Text("POST",112,118,17,Coal,170,true);
        Text("IN",292,118,17,Coal,44,true);Text("OUT",346,118,17,Coal,44,true);
        string[] lines={"ELEVATOR","CHANGE ROOM","CLARIFIER","INTAKE","SOUTH MAIN","CRANE","RELIEF"};
        string[] badge={"114","057","216","403","128","021","204"};
        for(int k=0;k<lines.Length;k++){
            float y=137+k*42;Stroke(20,y,399,y,Dark,1.3f);
            Text(badge[k],37,y+21,20,Coal,55,true);Text(lines[k],110,y+20,18,Coal,169,true);
            Text(k<3?"22":"18",292,y+20,18,Dark,49,true);
            if(k==1||k==2){Fill(27,y+3,369,37,"bc682e",47);continue;}
            Stroke(358,y+16,362,y+25,Navy,3.1f);Stroke(362,y+25,382,y+8,Navy,3.1f);
        }
        Stroke(20,431,399,431,Dark,1.4f);
        foreach(int x in new int[]{21,96,271,330,398})Stroke(x,101,x,431,Coal,1.3f);
        Text("OPEN WORK ORDER",28,454,19,Dark,242,true);
        Text("CLEAN STRAINERS",27,480,24,Red,250,true);
        var q=g.Save();g.TranslateTransform(311,471);g.RotateTransform(-8);
        Text("OVERDUE",0,0,24,Red,156,false,true);
        Stroke(-66,-17,68,-17,Red,3);Stroke(-66,15,68,15,Red,3);g.Restore(q);Finish(4);
        Start(1438,244,300,204,White);Border(6,Dark,4);Fill(15,14,270,63,Red);
        Text("DANGER",150,44,62,White,253,false,true);
        Text("AUTOMATIC START",150,105,35,Dark,263,false,true);
        Text("LOCK OUT BEFORE",150,144,22,Dark,250,true,true);Text("SERVICING",150,172,22,Dark,222,true,true);Finish(9,true);
        Start(1748,244,288,204,"bea778");Border(6,Coal);Text("SERVICE LIFT",144,41,42,Coal,250,false,true);
        Stroke(20,69,268,69,Dark,2);Text("MAXIMUM LOAD",144,87,17,Dark,245,true,true);
        Text("2,500 kg",144,124,51,Dark,244,false,true);Text("NO LOOSE CARGO",144,174,16,Coal,249,true,true);Finish(9,true);
        Start(8,486,466,121,"173f35");Border(6,White);
        Text("CHANGE   ROOM",230,60,65,White,413,false,true);Finish(9,true);
        Start(8,620,466,121,Navy);Border(6,White);Text("CLARIFIER",230,60,69,White,413,false,true);Finish(9,true);
        Start(8,751,466,121,"b49d68");Border(6,Dark);Text("CARGO   LIFT",230,60,64,Dark,399,false,true);Finish(9,true);
        Start(8,883,466,128,"233531");Border(6,White);Text("MEDICAL",244,64,77,White,255,false,true);Fill(34,59,55,13,White);Fill(55,38,13,55,White);Finish(6,true);
        Start(750,393,238,178,"cabc99");Border(5,Dark);Seal(51,45,28,Dark);Text("06",151,74,112,Dark,126,false,true);
        Text("MUNICIPAL WORKS",118,147,17,Dark,212,true,true);Finish(5);
        for(int j=0;j<2;j++){
            Start(490+j*257,582,246,150,"ddd0ac");Fill(7,7,232,32,Navy);
            Text("WATER SERVICES",123,21,19,White,210,true,true);
            Seal(51,90,30,Navy);
            Text(j==0?"057":"216",159,79,62,Navy,115,false,true);Text(j==0?"P. VOSS":"D. HALE",158,122,19,Rust,146,true,true);Finish(3);
        }
        Start(490,744,504,266,"4e554d");Border(8,White,4);Text("RETURN",32,62,82,White,440);Stroke(34,110,472,110,White,3);
        Text("MUNICIPAL WATER",33,145,26,White,440,true);Text("KEEP CLEAR",34,209,60,Gold,442);Finish(9,true);
        Start(1438,460,598,116,"e8ddba");Border(6,Dark);Text("SHUT   BEFORE   LIFTING",296,56,51,Dark,535,false,true);Finish(8,true);
        Start(1438,588,598,170,"d1a445");Border(9,Dark,6);Text("6.6 kV",117,80,70,Dark,179,false,true);
        Fill(230,13,5,139,Dark);Text("HIGH VOLTAGE",410,56,48,Dark,296,false,true);Text("KEEP LOCKED",410,116,37,Dark,285,true,true);Finish(10,true);
        Start(1008,770,1028,241,Navy);Border(9,White,4);Text("C V W",48,88,98,White,247);Text("1937",54,177,41,White,170,true);Fill(317,18,6,200,White);
        Text("WET  WELL",352,117,154,White,632);Finish(11,true);
    }
    public static void Main(string[] args){
        fonts.AddFontFile(Path.Combine(args[1],"BarlowCondensed-Bold.ttf"));
        fonts.AddFontFile(Path.Combine(args[1],"IBMPlexMono-Medium.ttf"));
        foreach(var face in fonts.Families){if(face.Name.IndexOf("Barlow")>=0)bold=face;else mono=face;}
        using(var image=new Bitmap(2048,1024,PixelFormat.Format24bppRgb))
        using(g=Graphics.FromImage(image)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;g.Clear(C(Coal));Brand();Duty();
            image.Save(args[0],ImageFormat.Png);
        }
    }
}
