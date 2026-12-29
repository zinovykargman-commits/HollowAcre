using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class Yard {
    // Give all the jambs and spandrels one UV origin so brick courses line up
    // across a real opening. Cast-iron framing closes the thinner reveal.
    public void WallRun(Vector3 mid,Vector3 wide,Vector3 high,string pigment,int tex,float scale){
        var b=Choose(mid);
        int first=b.p.Count;
        Side(b,mid,wide,high,Pigment(pigment,.733f),tex,scale,0,1.63f);
        float signed=Mathf.Sign(wide.z)*scale;
        for(int i=first;i<b.p.Count;i++) {
            var p=b.p[i];
            b.uv[i]=new Vector3(p.z*signed+.156f,p.y*scale+.116f,tex);
        }
    }
}
public static partial class Site {
    static void SashWall(Yard y,Vector3 o,int s,int bay,string masonry,int texture){
        bool pump=s<0;
        var wall=o+P(-s*5.3f,1.82f,bay*4.248f);
        var front=-X*s;
        var along=Z*bay;
        var win=wall+along*.372f+Y*.22f;
        const float depth=.187f,width=5.582f,height=3.66f,w=2.42f,h=1.34f;
        // Match the closed safety-glass barrier used for movement, line of
        // sight and projectiles. Nothing in this opening is player-operable.
        y.Barrier(wall,P(depth,height,width));
        float sc=pump?.485f:.321f;
        for(int t=-1;t<=1;t+=2){
            Vector3 step=front*(t*.5f*depth);
            var horizontal=Z*s*t;
            void Panel(float a,float b,float bottom,float top){
                Vector3 p=wall+along*((a+b)*.5f)+Y*((bottom+top)*.5f)+step;
                y.WallRun(p,horizontal*(b-a),Y*(top-bottom),masonry,texture,sc);
            }
            Panel(-width*.5f,width*.5f,-height*.5f,.22f-h*.5f);
            Panel(-width*.5f,width*.5f,.22f+h*.5f,height*.5f);
            Panel(-width*.5f,.372f-w*.5f,.22f-h*.5f,.22f+h*.5f);
            Panel(.372f+w*.5f,width*.5f,.22f-h*.5f,.22f+h*.5f);
            var reveal=wall+along*(t*width*.5f);
            y.Plane(reveal,X*t*bay*depth,Y*height,masonry,texture,sc);
            // Calcified opaque safety glazing with a shallow optical depth.
            // Physical steel light bars sit in front on both faces.
            y.Plane(win+front*(.011f*t),horizontal*2.374f,Y*1.302f,
                    t<0?"c8d1cd":pump?"e1d3b8":"ced5c8",-4,.57f,.284f,1.47f);
        }
        string paint=pump?"566052":"6a7362",frame=pump?"3d443c":"4a554b",bolt="554935";
        for(int t=-1;t<=1;t+=2){
            y.Box(win+Z*(1.195f*t),P(.277f,1.411f,.092f),paint,0,scale:1.491f);
            y.Box(win+Y*(.653f*t),P(.271f,.089f,2.382f),frame,3,step:2.44f);
            y.Box(win+Z*(1.157f*t)+front*.144f,P(.044f,1.28f,.018f),"8b8264",0);
            y.Box(win+Y*(.617f*t)+front*.139f,P(.043f,.027f,2.303f),paint,0,step:2.5f);
        }
        y.Box(win+Y*.019f,P(.119f,.046f,2.382f),frame,0,step:2.57f);
        y.Box(win+Y*.005f+front*.068f,P(.061f,.019f,2.36f),paint,0,step:2.51f);
        for(int i=-1;i<=1;i++){
            Vector3 strip=win+Z*i*.582f;
            y.Box(strip,P(.103f,1.263f,i==0?.044f:.029f),frame,0);
            y.Box(strip+front*.057f,P(.021f,1.242f,.018f),paint,0);
        }
        var sill=win+front*.058f-Y*.736f;
        y.Box(sill,P(.478f,.148f,2.678f),pump?"867760":"777762",pump?1:0,step:1.61f);
        y.Box(sill+front*.237f+Y*.03f,P(.029f,.078f,2.713f),paint,0,step:3);
        y.Box(win+Y*.756f+front*.012f,P(.308f,.137f,2.713f),pump?"886d53":"7c7468",pump?1:3);
        var catchPt=win+Z*.191f-front*.081f+Y*.043f;
        y.Box(catchPt,P(.056f,.11f,.068f),bolt,0);
        y.Rod(catchPt-front*.024f,catchPt-front*.071f+Z*.117f+Y*.045f,.026f,bolt);
        if(pump&&bay>0||!pump&&bay<0){
            // Salvage planks screwed into the sides of the masonry opening.
            // Their displaced ends and split paint vary between repairs.
            for(int j=0;j<2;j++){
                float end=j==0?.619f:-.222f;
                float start=j==0?-.423f:.487f;
                if(!pump){end=-end*.67f;start=-start*.81f;}
                Vector3 a=win+front*(.189f+j*.078f)-Z*1.354f+Y*start;
                Vector3 b=win+front*(.193f+j*.078f)+Z*1.333f+Y*end;
                Vector3 u=b-a,v=(Y*(b.z-a.z)-Z*(b.y-a.y)).normalized*(j==0?.221f:.15f);
                Vector3 p=(a+b)*.5f;
                y.Facet(a-v*.5f,a+v*.5f,b+v*.5f,b-v*.5f,j==0?"96775b":"75614d",2,.363f,.81f,true,front);
                y.Facet(a+v*.5f,a+v*.5f-front*.061f,b+v*.5f-front*.061f,b+v*.5f,"876855",2,.363f,.87f,true,Y);
                for(int k=-1;k<=1;k+=2){
                    var pin=p+u*(.456f*k)+v*(.19f*k);
                    y.Box(pin-front*.057f,P(.129f,.07f,.142f),"534734",2);
                    y.Tube(pin-front*.005f,pin+front*.009f,.017f,.014f,bolt,-1,5);
                }
            }
        }else if(!pump){
            // One end of the hatchery apron has a short rain louvre.
            for(int j=0;j<3;j++){
                var louver=win+Y*(.472f-j*.157f)+front*.198f;
                y.BoxQ(louver,P(.202f,.028f,2.309f),Quaternion.Euler(0,0,j==2?37:26),"757967",0,step:2.5f);
            }
        }else{
            // A cracked corner held together by the wire insert.
            var point=win-Z*.823f+Y*.247f+front*.014f;
            for(int j=0;j<7;j++){
                var u=Quaternion.AngleAxis(j*51+7*(j%2),X)*Z;
                var elbow=point+u*(.037f+j*.0094f);
                var tip=elbow+Quaternion.AngleAxis(j%2==0?12:-18,X)*u*(.08f+.055f*(j%3));
                y.Plane((point+elbow)*.5f,elbow-point,Vector3.Cross(front,u)*.008f,"201e18");
                y.Plane((elbow+tip)*.5f,tip-elbow,Vector3.Cross(front,u)*.004f,"665f4d");
            }
        }
    }
}
}
