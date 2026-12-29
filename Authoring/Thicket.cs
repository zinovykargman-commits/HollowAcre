// Original Midwestern verge plants, field straw, seasonal debris and boot impressions.
// Compile with the Framework compiler and /r:System.Drawing.dll. Argument 1 is Thicket.png.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

class Thicket {
    static Graphics g;
    static Random rng;
    static float F(float a=0,float b=1){return a+(float)rng.NextDouble()*(b-a);}
    static int I(int a,int b){return rng.Next(a,b);}
    static PointF P(float x,float y){return new PointF(x,y);}
    static PointF Add(PointF a,PointF b){return P(a.X+b.X,a.Y+b.Y);}
    static PointF Mul(PointF a,float t){return P(a.X*t,a.Y*t);}
    static PointF Kiss(PointF a,PointF b,float t){return Add(Mul(a,1-t),Mul(b,t));}
    static PointF Arc(PointF a,PointF b,PointF c,float t){return Kiss(Kiss(a,b,t),Kiss(b,c,t),t);}
    static PointF D(float angle){return P((float)Math.Cos(angle),(float)Math.Sin(angle));}
    static PointF Rot(PointF v){return P(-v.Y,v.X);}
    static int Sat(float a){return Math.Max(0,Math.Min(255,(int)a));}
    static Color Shade(int c,float f=1,int alpha=255){
        return Color.FromArgb(alpha,Sat(((c>>16)&255)*f),Sat(((c>>8)&255)*f),Sat((c&255)*f));
    }
    static void Fill(PointF[] v,Color c){using(var q=new SolidBrush(c))g.FillPolygon(q,v);}
    static void Line(PointF a,PointF b,Color c,float width=1){
        using(var q=new Pen(c,width)){q.StartCap=LineCap.Round;q.EndCap=LineCap.Round;g.DrawLine(q,a,b);}
    }
    static void Speck(float x,float y,float w,float h,Color c){
        using(var q=new SolidBrush(c))g.FillEllipse(q,x-w*.5f,y-h*.5f,w,h);
    }
    static void Start(int i){
        g.ResetTransform();g.ResetClip();rng=new Random(34442+527*i);
        g.TranslateTransform((i%4)*512,(i/4)*512);
        g.SetClip(new Rectangle(8,8,496,496));
    }
    // Quadratic taper with a separate central crease. Stem tips are deliberately
    // discontinuous. Dry leaves fold outward instead of scaling as flat triangles.
    static void Leaf(PointF from,PointF bend,PointF to,float wide,int c,float value=1,bool dry=false){
        const int count=9;
        var rim=new PointF[count*2];
        var core=new PointF[count];
        float f=F(.17f,.44f);
        for(int i=0;i<count;i++){
            float t=i/(float)(count-1);
            var o=Arc(from,bend,to,t);
            var dir=Add(Kiss(bend,to,t),Mul(Kiss(from,bend,t),-1));
            float len=(float)Math.Sqrt(dir.X*dir.X+dir.Y*dir.Y)+.0001f;
            var s=Mul(Rot(dir),wide/len*(float)Math.Pow(Math.Max(.001,Math.Sin(.09+t*3.034)),.81)*(.56f+.34f*(1-t)));
            if(dry)s=Mul(s,F(.57f,1.19f));
            rim[i]=Add(o,Mul(s,f));
            rim[count*2-1-i]=Add(o,Mul(s,-(1-f)));
            core[i]=o;
        }
        using(var q=new LinearGradientBrush(from,to,Shade(c,value*.56f),Shade(c,value*1.28f)))g.FillPolygon(q,rim);
        if(wide>4){
            var fold=new PointF[count*2];
            for(int i=0;i<count;i++){fold[i]=rim[i];fold[count*2-1-i]=core[i];}
            Fill(fold,Shade(c,value*1.36f,115));
            using(var spine=new Pen(Shade(c,value*1.73f,146),Math.Min(wide*.067f,2.16f)))g.DrawLines(spine,core);
            if(wide>19)for(int j=1;j<count-2;j++){
                var a=Kiss(core[j],rim[count*2-j-2],F(.67f,.97f));
                Line(core[j],a,Shade(c,value*1.3f,99),F(.6f,1.6f));
            }
        }
    }
    static void Seed(PointF tip,float angle,float length,float width,int c){
        var axis=D(angle);var u=Rot(axis);
        var baseP=Add(tip,Mul(axis,-length));Line(tip,baseP,Shade(c,.84f),1.73f);
        int k=I(12,28);
        for(int i=0;i<k;i++){
            float t=F(.03f,.924f);var from=Kiss(baseP,tip,t);
            float dir=i%2==0?-1:1;
            float r=width*F(.25f,1.15f)*(1-t*.75f);
            var to=Add(from,Add(Mul(u,dir*r),Mul(axis,length*F(.17f,.46f))));
            Line(from,to,Shade(c,F(.64f,1.28f)),F(.72f,1.85f));
            Speck(to.X,to.Y,F(1.44f,4.4f),F(3.5f,8.67f),Shade(c,F(.84f,1.21f)));
        }
    }
    static void Grass(int k){
        Start(k);
        int[] tones={0xaa986b,0x76794f,0x978653,0x737947};
        int stalks=k==0?84:k==1?53:k==2?46:30;
        for(int i=0;i<stalks;i++){
            int c=i%5==1?0xb99b5e:i%3==2?0x777453:tones[k];
            float x=256+(F(-1,1)+F(-1,1))*88,w=k==1?F(8,19):F(3,12);
            var p=P(x,F(476,529));
            float a=F(-171,163)+(x-251)*.49f;
            float len=F(77,k==2?269:k==3?218:459)*Math.Max(.535f,1-Math.Abs(x-256)*.00261f);
            float ex=Math.Max(14,Math.Min(498,x+a));
            var b=P(x+F(-21,28)+a*.15f,498-len*F(.83f,1.07f));
            var t=P(ex,497-len*F(.53f,1.02f)+Math.Abs(a)*.259f);
            if(k==1){
                b=P(x-37+a*.39f,484-len);
                t=P(Math.Max(21,x*.661f+F(-54,91)),484-len*.784f+35);
            }
            Leaf(p,b,t,w,c,F(.58f,1.22f));
        }
        if(k==2||k==0)for(int i=0;i<(k==2?16:5);i++){
            var p=P(F(147,361),501);
            var t=P(F(28,469),F(41,254));
            var v=P((p.X+t.X)*.46f,t.Y+F(49,221));
            using(var pen=new Pen(Shade(0x988554,F(.71f,1.19f)),F(2.6f,4.1f)))g.DrawBezier(p,Kiss(p,v,.76f),Kiss(v,t,.22f),t,pen);
            Seed(t,-1.546f+F(-.38f,.228f),F(47,94),F(6,21),0xcfaf71);
            var a=Arc(p,v,t,F(.31f,.69f));
            Leaf(a,Add(a,P(13,-65)),Add(a,P(F(-82,113),F(-112,-49))),F(4,12),0x968958,F(.68f,1.22f));
        }
        if(k==3)for(int i=0;i<12;i++){
            var p=P(F(151,361),501);var t=P(F(41,467),F(58,312));
            var v=P((p.X+t.X)*.476f,280);
            using(var pen=new Pen(Shade(0x615f3b,F(.81f,1.22f)),3.6f))g.DrawBezier(p,Kiss(p,v,.66f),Kiss(v,t,.26f),t,pen);
            for(int j=0;j<8;j++){
                float k1=j/9f;
                var from=Arc(p,v,t,.21f+.68f*k1);
                float side=j%2==0?-1:1;
                var to=Add(from,P(side*F(23,99)*(1-k1*.55f),F(-68,15)));
                Leaf(from,Add(from,P(side*29,-51)),to,F(25,49),j%3==2?0x97804b:0x687044,F(.75f,1.19f),true);
            }
            Seed(t,-1.52f,F(39,81),F(17,27),0x8e7144);
        }
    }
    static void Maize(int i) {
        Start(i);
        int stem=i==4?0x8d7748:0x7c7747;
        var p=P(i==4?248:298,512);
        var v=P(i==4?231:256,261);
        var top=P(i==4?276:167,62);
        using(var pen=new Pen(Shade(stem),9.8f))g.DrawBezier(p,Kiss(p,v,.7f),Kiss(v,top,.27f),top,pen);
        for(int j=0;j<13;j++){
            float t=.059f+j*.066f,s=j%2==0?1:-1;
            var a=Arc(p,v,top,t);
            float span=F(111,248)*(1-t*.37f);
            float rise=F(78,191);
            var b=Add(a,P(s*span*.561f,-rise));
            var c=Add(a,P(s*span,F(-96,82)));
            int color=j%4==0?0x9f7545:j%5==0?0x847747:0xa59462;
            Leaf(a,b,c,F(22,48),color,F(.67f,1.18f),true);
            var d=Arc(a,b,c,.68f);
            if(j%3==0)Leaf(d,Add(d,P(s*12,27)),Add(d,P(s*74,F(63,123))),15,0xb9a673,F(.68f,1.2f),true);
            Speck(a.X,a.Y,14,6,Shade(0x5a593c));
        }
        for(int j=0;j<8;j++){
            float angle=F(-2.82f,-.29f);
            var t=Add(top,Mul(D(angle),F(38,73)));
            Line(top,t,Shade(0x9e8757),2.87f);Seed(t,angle,F(28,58),8,0xc5ad71);
        }
    }
    static void Twig(PointF p,float angle,float len,float width,int level,bool broad){
        var mid=Add(p,Mul(D(angle+F(-.44f,.33f)),len*.44f));var t=Add(mid,Mul(D(angle),len*.61f));
        int c=broad?0x776541:0x7a6550;
        var hue=Shade(c,F(.713f,1.177f));
        Line(p,mid,hue,width);Line(mid,t,hue,width*.825f);
        Line(Add(mid,P(-.7f,-.42f)),Add(t,P(-.7f,-.42f)),Shade(0xb79c6f,.961f,149),Math.Min(2,width*.42f));
        if(level<=0){
            if(!broad||F()<.33f)return;
            for(int k=0;k<2;k++){
                var a=angle+F(-1.5f,1.2f);
                var b=Add(t,Mul(D(a),F(25,52)));
                Leaf(t,Add(Kiss(t,b,.47f),P(F(-10,9),-9)),b,F(11,28),I(0,3)==1?0x9d7c45:0x6e7145,F(.69f,1.16f),true);
            }
            return;
        }
        Twig(t,angle+F(-.456f,.445f),len*F(.54f,.89f),Math.Max(1.78f,width*.637f),level-1,broad);
        float side=I(0,2)==0?-1:1;
        Twig(Kiss(mid,t,F(.03f,.71f)),angle+F(.413f,1.058f)*side,len*F(.491f,.817f),Math.Max(1.61f,width*.55f),level-1,broad);
        if(level>=2&&F()>.41f)Twig(mid,angle-F(.315f,.892f)*side,len*F(.4f,.74f),Math.Max(1.4f,width*.45f),level-2,broad);
    }
    static void Bramble(int k){
        Start(k);
        if(k==6)for(int i=0;i<7;i++)Twig(P(F(81,449),506),F(-2.21f,-.873f),F(84,173),F(5,12),4,true);
        else{
            Twig(P(242,511),-1.437f,158,17,6,false);
            Twig(P(244,448),-2.092f,97,8,5,false);
        }
    }
    static void Vines(){
        Start(8);
        for(int k=0;k<19;k++){
            float len=F(118,483),x=F(28,478),drift=F(-83,79);
            PointF p=P(x,0);
            for(int j=1;j<=21;j++){
                float t=j/21f;
                var a=P(x+drift*t+(float)Math.Sin(7.51*t+k)*12+F(-7,6),t*len);
                Line(p,a,Shade(0x735f43,F(.69f,1.089f)),F(2,6)*(1-t*.76f));
                if(F()>.56f){
                    float s=I(0,2)==0?1:-1;
                    Leaf(a,Add(a,P(13*s,-9)),Add(a,P(F(4,33)*s,F(9,46))),F(9,24),k%2==1?0x7f7140:0x72603b,F(.704f,1.21f),true);
                }
                p=a;
            }
        }
    }
    static void MeshWire(){
        Start(9);
        // Spot-welded kennel mesh. Horizontal runs are behind the drawn wire,
        // with a little oxidation and irregularity around the pressure welds.
        PointF[,] points=new PointF[19,7];
        for(int x=0;x<=18;x++)for(int y=0;y<=6;y++){
            points[x,y]=P(11+490*x/18f+F(-1.53f,1.53f),11+490*y/6f+F(-2,2));
        }
        for(int h=0;h<2;h++)for(int u=0;u<19;u++)for(int v=0;v<7;v++){
            if(h==0&&u==18||h==1&&v==6)continue;
            var a=points[u,v];var b=points[u+1-h,v+h];
            float d=h==0?F(6,8):F(3.6f,4.6f);
            var step=h==0?P(0,-2):P(-1,0);
            int c=h==0?0x786d56:0x98917c;
            Line(a,b,Shade(0x3d3e32,F(.83f,1.05f)),d+1.3f);
            Line(a,b,Shade(c,F(.75f,1.143f)),d);
            Line(Add(a,step),Add(b,step),Shade(0xd1caae,F(.86f,1.12f)),d*.29f);
            if(h==0)Speck(a.X,a.Y,F(5,9),F(9,17),Shade(0x624b33,F(.81f,1.26f),197));
        }
    }
    static void Scatter(int k){
        Start(k);
        if(k==10)for(int i=0;i<24;i++){
            var q=g.Save();
            g.TranslateTransform(F(49,469),F(37,478));
            g.RotateTransform(F(0,360));
            float size=F(.42f,1.28f);
            g.ScaleTransform(size,size);
            int c=i%3==0?0x857158:0xd4c9aa;
            Leaf(P(0,24),P(16,-21),P(1,-52),35,c,F(.71f,1.08f),true);
            for(int j=0;j<13;j++){
                float t=F(-25,21);
                Line(P(5,t+4),P(j%2==1?-7:14,t-F(6,17)),Shade(c,F(.68f,1.38f)),F(.71f,2.3f));
            }
            Line(P(-3,37),P(7,-21),Shade(0xe4d6b5),1.62f);
            g.Restore(q);
        } else for(int i=0;i<297;i++){
            var p=P(F(32,477),F(29,481));float angle=F(-3.14f,3.14f);
            var q=Add(p,Mul(D(angle),F(12,99)));
            int color=i%4==1?0x845528:i%5==0?0x78623d:0xaa8844;
            Line(p,q,Shade(color,F(.65f,1.19f)),F(1.21f,5.6f));
            if(i%4==0)Line(q,Add(q,Mul(D(angle+F(-.67f,.7f)),F(8,38))),Shade(0xbe9e5c,F(.62f,1.11f)),2.73f);
        }
    }
    static void Boot(){
        Start(12);
        var q=g.Save();g.TranslateTransform(256,256);g.RotateTransform(3);
        for(int j=0;j<15;j++){
            int y=-213+j*30;if(j==9||j==10)continue;
            int w=j==0?52:j==1?79:j<7?91:j==14?55:73;
            for(int s=-1;s<=1;s+=2){
                var a=P(s*w,y+9);
                var b=P(s*w*.461f,y+1);var c=P(s*8,y+11);
                var ink=Shade(0x604b37,F(.73f,1.31f),I(131,221));
                Line(a,b,ink,F(12,19));Line(b,c,ink,F(9,16));
                for(int k=0;k<38;k++){
                    var u=Kiss(a,c,F());
                    Speck(u.X+F(-12,16),u.Y+F(-16,16),F(1,7),F(1,5),Shade(0x55422d,F(.62f,1.15f),I(97,229)));
                }
            }
        }
        g.Restore(q);
        var old=g.CompositingMode;g.CompositingMode=CompositingMode.SourceCopy;
        for(int i=0;i<752;i++)Speck(F(133,367),F(27,492),F(2,14),F(1,8),Color.Transparent);
        g.CompositingMode=old;
    }
    static void Rust(int k){
        Start(k);
        if(k==13){
            for(int i=0;i<115;i++){
                var p=P(F(48,471),F(36,465));
                float r=F(.46f,3.56f);
                if(i<34){p=P(F(123,377),F(168,328));r=F(6,38);}
                string s=i%2==0?"warm":"cool";
                int color=s=="warm"?0x8c7355:0x786549;
                for(int j=0;j<4;j++)Speck(p.X+F(-r,r),p.Y+F(-r,r),r*F(.86f,2.26f),r*F(.48f,1.57f),Shade(color,F(.47f,.94f),I(58,194)));
                if(i%3==1)Line(p,Add(p,P(F(-8,7),F(11,57))),Shade(color,.84f,144),F(.64f,2.82f));
            }
            var mode=g.CompositingMode;g.CompositingMode=CompositingMode.SourceCopy;
            for(int j=0;j<2731;j++){
                var center=P(F(37,479),F(39,484));
                float r=F(1,7);
                for(int i=0;i<4;i++)Speck(center.X+F(-5,5),center.Y+F(-4,4),r*F(.4f,2),r*F(.42f,1.38f),Color.Transparent);
            }
            g.CompositingMode=mode;
        }else{
            // Ragged mineral scale starts at individual seams and pit marks.
            // Only a few rivulets traverse the full height of the sheet.
            for(int i=0;i<31;i++){
                float x=i<14?F(194,287):i<23?F(297,367):F(63,451);
                var a=P(x,F(21,144)+.21f*Math.Abs(x-236));
                float w=F(.58f,4.87f),v=i%12==0?F(351,478):a.Y+F(23,162);
                int c=F()>.49f?0xb98c56:0x8f6e4b;
                for(int j=0;j<17;j++){
                    Speck(a.X+F(-17,13),a.Y+F(-12,8),F(2,17),F(2,21),Shade(c,F(.65f,1.14f),I(26,117)));
                }
                for(int j=0;j<13;j++){
                    var b=P(a.X+F(-2.8f,2.8f),a.Y+(v-a.Y)/(13-j));
                    if(j%4!=1||F()>.39f)Line(a,b,Shade(c,F(.711f,1.193f),I(39,125)),w*(1-j*.056f));
                    Speck(b.X+F(-5,5),b.Y,F(.73f,4),F(2,6),Shade(c,F(.66f,1.156f),I(52,161)));
                    a=b;
                }
            }
        }
    }
    static void Pressed(){
        Start(15);
        g.ResetClip();
        g.SetClip(new Rectangle(0,0,512,512));
        using(var brush=new SolidBrush(Shade(0x6a512b)))g.FillRectangle(brush,0,0,512,512);
        var straw=new[]{0xa17d42,0xa78749,0xb39561,0x837145,0xc79b57,0xb39a65,0x7c602e,0x8a6e36,0x9e7740};
        // A cross-section through the binding chamber has darker, slightly
        // diagonal comb marks, old leaf matter and small knots of hollow stalks.
        for(int i=0;i<390;i++)Speck(F(0,512),F(0,512),F(23,131),F(6,37),Shade(straw[I(0,straw.Length)],F(.35f,1.21f),I(81,196)));
        for(int layer=0;layer<3;layer++){
            for(int i=0;i<(layer==0?3600:layer==1?2740:1160);i++){
                var a=P(F(-118,534),F(-28,546));
                float t=F(-.69f,.64f)+.22f*(float)Math.Sin(a.X*.03631f+a.Y*.031f);
                if(i%4==1)t=F(-1.55f,1.55f);
                var dir=D(t);var off=Rot(dir);
                float w=layer==0?F(1.91f,5.4f):layer==1?F(1.18f,3.5f):F(.82f,2.21f);
                float len=layer==0?F(34,173):layer==1?F(13,142):F(6,119);
                float amp=F(.538f,1.371f)*(.942f-.137f*(float)Math.Cos((a.X+.143f*a.Y)*.071f));
                int baseC=straw[I(0,straw.Length)];
                var b=Add(a,Mul(dir,len));
                var c=Add(Kiss(a,b,F(.27f,.82f)),Mul(off,F(-.094f,.13f)*len));
                var d=Mul(off,.63f*w);
                Line(Add(a,d),Add(c,d),Shade(0x362913,F(.63f,1.3f),183),w+1.35f);
                Line(Add(c,d),Add(b,d),Shade(0x31260f,F(.68f,1.24f),208),w+1.24f);
                Line(a,c,Shade(baseC,amp),w);
                Line(c,b,Shade(baseC,amp*F(.61f,1.31f)),w*.81f);
                var offset=Mul(off,-w*.344f);
                Line(Add(a,offset),Add(c,offset),Shade(baseC,amp*1.7f,178),w*.34f);
                if(i%7==1){
                    Line(Add(c,Mul(off,-w*.38f)),Add(c,Mul(off,w*.53f)),Shade(0xe5d6a8,amp),w*.636f);
                    Speck(a.X,a.Y,w*1.14f,w*1.27f,Shade(0x2f210e,.93f,177));
                }
            }
            if(layer==0)for(int k=0;k<12;k++){
                float x=F(-71,541);
                var a=P(x,-5);
                for(int j=0;j<35;j++){
                    var b=Add(a,P(F(-6,8),F(9,23)));
                    Line(a,b,Shade(0x362b17,.86f,I(64,132)),F(2,16));
                    a=b;
                }
            }
        }
    }
    static void Grain(Bitmap image){
        var rect=new Rectangle(0,0,image.Width,image.Height);
        var b=image.LockBits(rect,ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);
        var p=new byte[image.Width*image.Height*4];Marshal.Copy(b.Scan0,p,0,p.Length);
        for(int k=0;k<p.Length;k+=4)if(p[k+3]>8){
            float v=F(.882f,1.109f);
            for(int i=0;i<3;i++)p[k+i]=(byte)Sat(p[k+i]*v);
        }
        // Colour dilation avoids a light outline in the mipmapped cutouts.
        var q=(byte[])p.Clone();int stride=4*image.Width;
        var step=new[]{4,-4,stride,-stride};
        for(int pass=0;pass<5;pass++){
            for(int k=stride;k<q.Length-stride;k+=4)if(q[k+3]==0){
                foreach(int j in step)if(q[k+j+3]>pass+1){
                    for(int n=0;n<3;n++)p[k+n]=q[k+j+n];p[k+3]=7;break;
                }
            }
            Array.Copy(p,q,p.Length);
        }
        for(int k=3;k<p.Length;k+=4)if(p[k]<=7)p[k]=0;
        Marshal.Copy(p,0,b.Scan0,p.Length);image.UnlockBits(b);
    }
    static void Main(string[] args){
        using(var image=new Bitmap(2048,2048,PixelFormat.Format32bppArgb)){
            using(g=Graphics.FromImage(image)){
                g.Clear(Color.FromArgb(0,59,52,31));g.SmoothingMode=SmoothingMode.AntiAlias;
                for(int i=0;i<4;i++)Grass(i);
                Maize(4);Maize(5);Bramble(6);Bramble(7);Vines();MeshWire();Scatter(10);Scatter(11);Boot();Rust(13);Rust(14);Pressed();
            }
            Grain(image);image.Save(args[0],ImageFormat.Png);
        }
    }
}
static class Drafting {
    public static void DrawBezier(this Graphics g,PointF p,PointF a,PointF b,PointF end,Pen pen){g.DrawBezier(pen,p,a,b,end);}
}
