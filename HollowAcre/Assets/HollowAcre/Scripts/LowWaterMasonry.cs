using System;
using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;
namespace HollowAcre {
public sealed partial class LowWater {
    const string Chalk="c4b998",Ferro="575b55",Rust="995034",Crown="aba179",Moss="728278",Tar="363c38",
        Ochre="d19b44",Ivory="d7d4bc",Bare="88887a",Slate="6b7374",Midnight="313734",Cast="6d766b",Reed="73836f";
    const int Wall=0,Base=1,Sheet=4,Brick=8,Blue=10,Grate=11,Crack=15;
    const float face=.18f;
    static Quaternion Frame(Vector3 across)=>Quaternion.LookRotation(Vector3.Cross(across,Y),Y);
    static Vector3 Normal(Vector3 across)=>Vector3.Cross(Y,across);
    static Vector3 Tooth(float r,float h,float ang)=>P(r*Cos(ang),h,r*Sin(ang));

    void ShellBatch(Vector3 p){
        // Keep static batches within each side of a solid wall. Neighbouring
        // arch reveals form a separate group because they belong to both rooms.
        int cell;
        if(p.z<-16)cell=40;
        else if(p.z<-10)cell=p.x< -7?42:p.x>7?43:41;
        else if(p.z<=12){
            if(p.x< -9)cell=47;
            else if(p.x>9)cell=48;
            else cell=p.x< -3?44:p.x>3?45:46;
        }else cell=p.x< -8?49:p.x>8?50:51;
        yard.Subgroup(cell);
    }

    partial void Structure(){
        foreach(var c in drains){
            Vector3 r=c.b-c.a, p=Flat((c.a+c.b)*.5f);
            ShellBatch(p);
            yard.Plane(p,X*r.x,-Z*r.z,"aea994",Base,.295f,.58f,Quest2?1.154f:.854f);
            var ceiling=c.b.y;
            yard.Plane(p+Y*ceiling,X*r.x,Z*r.z,ceiling>7?"687067":"777263",ceiling>6?Sheet:Wall,.3f,.75f,Quest2?1.757f:1.185f);
        }
        // Lift and approach. The cargo cage opens on to an older transverse
        // main. The station grows upwards in three steps beyond a worker's eye.
        Dressed(P(0,0,-23),X,-7,7,4.3f,2,1);
        for(int s=-1;s<2;s+=2){
            Dressed(P(7*s,0,0),Z,-23,-16,4.3f,2,s);
            Dressed(P(20*s,0,0),Z,-16,-10,3.73f,1,s);
        }
        Dressed(P(0,0,-16),X,-20,-2.53f,4.32f,1);
        Dressed(P(0,0,-16),X,2.53f,20,4.32f,1);
        Throat(P(0,0,-16),X,5.06f,3.261f,4.32f,1);
        Dressed(P(0,0,-10),X,-22,-15.82f,4.46f,1);
        Dressed(P(0,0,-10),X,15.82f,22,4.66f,1);
        Dressed(P(0,0,-10),X,-12.18f,-2.42f,4.46f,0);
        Dressed(P(0,0,-10),X,2.42f,12.18f,4.66f,0);
        Throat(P(0,0,-10),X,4.84f,3.318f,4.54f,2);
        Throat(P(-14,0,-10),X,3.64f,3.075f,4.46f,0);
        Throat(P(14,0,-10),X,3.64f,3.075f,4.66f,0);
        // Main compressor shell. Arches face each other on the service axes.
        for(int s=-1;s<2;s+=2){
            var edge=X*(s*22);
            var split=X*(s*9);
            float h=s<0?4.45f:4.66f;
            Dressed(edge,Z,-10,12,h,s<0?1:2,s);
            Dressed(split,Z,-10,-7.76f,4.72f,0);
            Dressed(split,Z,-4.24f,5.19f,4.72f,0);
            Dressed(split,Z,8.81f,12,4.72f,0);
            Throat(split-Z*6,Z,3.52f,3.06f,4.72f,0);
            Throat(split+Z*7,Z,3.62f,3.12f,4.72f,0);
            Upper(split,Z,-10,12,4.71f,9.6f,s);
            Dressed(edge,Z,12,25,s<0?4.04f:5.12f,s<0?2:1,s);
            var cross=X*(s*8);
            Dressed(cross,Z,12,17.65f,5.8f,1);
            Dressed(cross,Z,21.55f,25,5.8f,1);
            Throat(cross+Z*19.6f,Z,3.9f,3.14f,5.8f,0);
        }
        Upper(-Z*10,X,-9,0,4.45f,9.6f,1);
        Upper(-Z*10,X,0,9,4.54f,9.6f,1);
        Dressed(Z*12,X,-22,-15.88f,4.45f,1);
        Dressed(Z*12,X,-12.12f,-2.11f,5.82f,1);
        Dressed(Z*12,X,2.11f,12.12f,5.82f,1);
        Dressed(Z*12,X,15.88f,22,5.12f,1);
        Throat(P(-14,0,12),X,3.76f,3.12f,4.46f,0);
        Throat(P(14,0,12),X,3.76f,3.12f,5.12f,0);
        Throat(P(0,0,12),X,4.22f,3.43f,5.82f,2);
        Upper(Z*12,X,-9,9,5.81f,9.60f,-1);
        Dressed(Z*25,X,-22,-8,4.04f,2,-1);
        Dressed(Z*25,X,-8,8,5.8f,1,-1);
        Dressed(Z*25,X,8,22,5.12f,0,-1);
        LongRibs();
        MountLights();
        yard.Subgroup(0);
    }

    void Upper(Vector3 datum,Vector3 u,float start,float end,float h0,float h1,int side){
        var p=datum+u*((start+end)*.5f)+Y*((h0+h1)*.5f);
        Vector3 normal=Normal(u);
        ShellBatch(p-normal*(side*.216f));
        float width=end-start;
        yard.Plane(p-normal*(side*face),u*(width*side),Y*(h1-h0),"a68d75",Brick,.472f,.82f,.932f);
        yard.Barrier(p,P(width,h1-h0,.36f),Frame(u));
        var lintel=datum+u*((start+end)*.5f)-normal*(side*.214f);
        yard.BoxQ(lintel+Y*(h0+.05f),P(width,.17f,.199f),Frame(u),"919383",Wall);
        yard.BoxQ(lintel+Y*(h1-.41f),P(width,.254f,.229f),Frame(u),"706e61",Wall);
    }

    void Dressed(Vector3 datum,Vector3 axis,float start,float end,float h,int treatment,int side=0){
        if(side==0||datum.z==-16)TrackWall(datum,axis,start,end,h);
        float width=end-start;
        var norm=Normal(axis);
        var p=datum+axis*((start+end)*.5f);
        var q=Frame(axis);
        yard.Barrier(p+Y*(h*.5f),P(width,h,.36f),q);
        float high=treatment==1?1.31f:treatment==0?1.18f:1.57f;
        for(int s=-1;s<2;s+=2){
            if(side!=0&&s!=-side)continue;
            var b=p+norm*(s*face);var u=axis*s;
            ShellBatch(b);
            Strata(b,u,width,h,high);
            var baseInk=treatment==1?"777652":treatment==0?"59807c":"7f9185";
            yard.Plane(b+Y*.147f,Y*.294f,u*width,"545348",Crack,.38f,.51f,.951f);
            yard.Plane(b+Y*((high+.294f)*.5f),Y*(high-.294f),u*width,baseInk,Wall,.348f,.591f,.953f);
            yard.Plane(b+Y*((high+h)*.5f),u*-width,Y*(h-high),treatment==1?"b49d8a":treatment==0?"b9b8a4":"b3bba6",
                treatment==1?Brick:Wall,treatment==1?.539f:.329f,.778f,Quest2?1.232f:.85f);
            yard.Plane(b+norm*(s*.002f)+Y*(high-.036f),Y*.07f,u*width,treatment==1?"8d6444":"576254",Wall,.54f);
            yard.Plane(b+norm*(s*.002f)+Y*(high-.103f),Y*.033f,u*width,treatment==1?"d3a655":"cac090",Crack,.59f);
            // A staining band from an old spring flood. Discontinuous sill plates
            // and set-out holes stop cast sections reading like repeating boxes.
            yard.Plane(b+norm*(s*.0026f)+Y*.273f,Y*.139f,u*width,"696749",Crack,.642f,.44f);
            int n=RoundToInt(width/(treatment==1?4.9f:3.31f));
            for(int i=1;i<n;i++){
                float k=width*((float)i/n-.5f);
                var joint=b+axis*k;
                if(treatment==1){
                    yard.BoxQ(joint+norm*s*.038f+Y*(h*.5f),P(.225f,h,.144f),q,"918f81",Wall,step:1.2f);
                    yard.BoxQ(joint+norm*s*.055f+Y*.32f,P(.33f,.64f,.17f),q,"706854",Crack,step:1.61f);
                }else{
                    yard.Plane(joint+norm*s*.0028f+Y*h*.5f,Y*h,u*.0125f,"57534a",Wall);
                    if(i%2==0)yard.Plane(joint+u*.013f+norm*s*.0034f+Y*h*.5f,Y*h,u*.009f,"c6c0ac",Wall);
                }
            }
        }
    }
    void Throat(Vector3 floor,Vector3 u,float width,float h,float ceiling,int grade){
        int region=floor.z<-11f?52:floor.z< -9f?53:floor.z>12?56:floor.z>8?55:54;
        if(floor.x< -4)region+=5;
        if(floor.x>4)region+=10;
        yard.Subgroup(region);
        Vector3 front=Normal(u);
        var q=Frame(u);
        string color=grade==2?"77938c":"76817c";
        float half=width*.5f;
        float span=grade==0?.462f:.69f;
        // Cut a bevel into each portal. The collision rectangle starts over
        // 2.5m from grade. A crouched player can stand up under every lintel.
        yard.BoxQ(floor+Y*((h+ceiling)*.5f),P(width,ceiling-h,.36f),q,"a29c85",Wall,true,.28f,.81f);
        yard.BoxQ(floor+Y*(h+.053f),P(width+.42f,.191f,.61f),q,"565854",Wall);
        for(int s=-1;s<2;s+=2){
            Vector3 jamb=floor+u*(s*half);
            yard.BoxQ(jamb+Y*h*.5f,P(.182f,h,.565f),q,color,Wall,true,.36f,.51f);
            yard.BoxQ(jamb+Y*.352f,P(.22f,.704f,.652f),q,"5e594c",Crack,false,.64f,.39f);
            yard.BoxQ(jamb+Y*(h*.5f)+u*(.106f*s),P(.093f,h,.641f),q,"55594e",Wall);
            Vector3 a=jamb+Y*(h-span),b=jamb-u*(s*span)+Y*h;
            yard.Rod(a,b,.14f,color,Wall,false,.52f);
            yard.Facet(a-front*.256f,b-front*.256f,b+front*.256f,a+front*.256f,"7c8274",Wall,.5f,.65f,true);
            for(int f=-1;f<2;f+=2){
                Vector3 normal=front*f;
                var j=jamb+normal*.253f;
                yard.Blade(a+normal*.181f,b+normal*.181f,jamb+Y*h+normal*.181f,"595f53",true,normal);
                yard.Rod(a+normal*.26f,b+normal*.26f,.13f,color,Wall);
                yard.Plane(j+normal*.039f+Y*1.09f,Y*.83f,u*(.099f*f),grade==1?"a77644":"c59952",Crack,.615f);
                if(grade>0)for(int n=0;n<3;n++){
                    var t=j+normal*.044f+Y*(.82f+.249f*n);
                    yard.Facet(t-u*.048f-Y*.065f,t-u*.048f+Y*.035f,t+u*.048f+Y*.102f,t+u*.048f+Y*.003f,
                        "292b24",Wall,.43f,.743f,true,normal);
                }
            }
        }
        yard.Plane(floor+Y*.002f,front*-.55f,u*width,"9d8a68",Grate,.583f,.399f);
        for(int s=-1;s<2;s+=2)yard.BoxQ(floor+Y*.004f+front*s*.293f,P(width,.009f,.032f),q,"89806b",0,false,.56f,.424f);
    }

    void LongRibs(){
        // Old riveted portal frames in the hall rise past the service gallery.
        foreach(float z in new[]{-9.41f,-3.26f,3.98f,11.32f}){
            for(int s=-1;s<2;s+=2){
                var p=P(s*8.47f,0,z);
                ShellBatch(p);
                yard.Box(p+Y*.347f,P(.841f,.694f,.947f),"8a7760",Crack,true);
                yard.Box(p+Y*4.79f,P(.283f,9.58f,.517f),"495246",Wall,true);
                for(int j=-1;j<2;j+=2)yard.Box(p+Y*4.81f+X*(j*.139f),P(.057f,9.57f,.707f),"64685a",Wall);
                var elbow=p+Y*7.02f;
                yard.Rod(elbow,p+Y*9.31f-X*(s*3.11f),.303f,"686255",Wall,false,.478f);
                yard.Box(p+Y*8.83f,P(.724f,.688f,.751f),"706b59",Wall);
            }
            var top=P(0,8.92f,z);ShellBatch(top);
            yard.Box(top,P(17.05f,.62f,.173f),"5b5e4a",Wall);
            for(int j=-1;j<2;j+=2)yard.Box(top+Y*(.29f*j),P(17.05f,.079f,.431f),"7b735e",Wall);
            for(int k=-2;k<=2;k++){
                var rib=top+X*(k*2.94f);
                yard.Box(rib,P(.062f,.676f,.46f),"736c58",Wall);
            }
        }
        for(int s=-1;s<2;s+=2){
            float high=s<0?3.92f:4.24f;
            foreach(float z in new[]{-6.8f,-.86f,6.84f}){
                var beam=P(15.45f*s,high,z);ShellBatch(beam);
                yard.Box(beam,P(12.95f,.264f,.227f),Ferro,Wall);
                yard.Box(beam-Y*.167f,P(12.95f,.074f,.351f),"8b8270",Wall);
            }
            for(int j=0;j<3;j++){
                var p=P(s*(4.51f+6.67f*j),3.45f,-13);ShellBatch(p);
                yard.Box(p,P(.229f,.31f,6),Slate,Wall);
                yard.Box(p-Y*.163f,P(.358f,.073f,6),Bare,Wall);
                for(int k=-1;k<2;k+=2){
                    var leg=p+Z*(2.53f*k);
                    yard.Rod(leg-Y*.088f-Z*k*.516f,leg-Y*.741f+Z*k*.321f,.209f,Ferro,Wall);
                }
            }
            float ceiling=s<0?4.04f:5.12f;
            foreach(float z in new[]{14.19f,19.5f,23.81f}){
                var p=P(15*s,ceiling-.135f,z);ShellBatch(p);
                yard.Box(p,P(14,.276f,.306f),"757567",Wall);
            }
        }
        yard.Subgroup(51);
        foreach(float z in new[]{14.03f,21.83f})yard.Box(P(0,5.529f,z),P(16,.46f,.371f),Ferro,Wall);
    }
}
}
