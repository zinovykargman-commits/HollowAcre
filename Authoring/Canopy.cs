// Four original half-crowns for the radial conifer meshes. Compile with csc /r:System.Drawing.dll.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
class Crowns {
 static Random r=new Random(794);
 static Graphics g;
 static float F(double a,double b){return (float)(a+(b-a)*r.NextDouble());}
 static void Limb(float x,float y,float w,float len,float ang,int depth,int shade){
  float px=x,py=y;
  int parts=depth==3?9:depth==2?6:depth==1?4:1;
  using(var p=new Pen(Color.FromArgb(shade,shade,shade),w)){
   for(int j=1;j<=parts;j++){
    float u=(float)j/parts;
    float a=ang+F(-.08,.08)-u*(depth==3?.66f:.35f);
    float x1=px+(float)Math.Cos(a)*len/parts,y1=py+(float)Math.Sin(a)*len/parts;
    p.Width=Math.Max(.7f,w*(1-u*.8f));g.DrawLine(p,px,py,x1,y1);
    if(depth>0){
      float m=F(.25,.62)*(1-.52f*u);
      for(int dir=-1;dir<=1;dir+=2){
        if(depth==1&&r.Next(6)==0)continue;
        float branch=a+dir*F(.56,1.21);
        Limb(x1,y1,w*.522f,len*m*(dir>0?1.28f:.83f),branch,depth-1,Math.Min(255,Math.Max(92,shade+r.Next(-26,37))));
      }
    }
    px=x1;py=y1;
   }
  }
 }
 static void Main(string[] args){
  var b=new Bitmap(2048,2048,PixelFormat.Format24bppRgb);
  using(g=Graphics.FromImage(b)){
    g.Clear(Color.Black);g.SmoothingMode=SmoothingMode.AntiAlias;
    for(int k=0;k<4;k++){
      g.SetClip(new Rectangle(512*k+3,3,505,2039));
      int branches=69-k*6;
      for(int j=0;j<branches;j++){
        float v=(j+F(.02,.98))/branches;
        float h=24+v*(k==3?1420:1690);
        if(k==2&&j>23&&j<30)continue;
        float f=(float)Math.Pow(v,.66);
        float len=(26+424*f)*F(.51,1.18)*(1-.18f*(float)Math.Sin(12*v+k))*(v>.87?.85f:1);
        float angle=v*.841f+F(-.256,.259)-(k==0?.33f:.112f);
        Limb(512*k+5,h,2.9f+v*6.8f,len,angle,3,r.Next(138,231));
      }
    }
  }
  b.Save(args[0],ImageFormat.Png);
 }
}
