using System.Collections.Generic;
using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
// Injection-molded case, rubber seal, face screws and a smoked glass inlay.
// One batch for the whole housing, persistent across pages.
public sealed class Terminal {
    readonly List<Vector3> vertices=new List<Vector3>(1200);
    readonly List<int> tri=new List<int>(3200);
    readonly List<Color32> ink=new List<Color32>(1200);
    readonly Mesh[] profile=new Mesh[2];
    readonly Material printed;
    readonly Transform led;
    public Terminal(Transform holder){
        var frame=Node("Field computer",holder);
        led=Node("Link lamp",frame,new Vector3(.723f,.529f,-.012f));
        var rubber=Art.Material("Terminal");
        rubber.renderQueue=3300;
        // Geometry is drawn from the back toward the viewer so the screen can
        // remain legible when the operator is standing against a wall.
        Plate(0,0,.904f,.589f,.059f,.062f,"121312");
        Plate(0,.005f,.902f,.58f,.059f,.042f,"514f43");
        Plate(0,.003f,.896f,.576f,.056f,.035f,"272c28");
        Plate(0,0,.889f,.559f,.041f,.018f,"494d41");
        Plate(0,-.002f,.885f,.552f,.04f,.013f,"383e35");
        Plate(0,0,.847f,.53f,.022f,.010f,"131714");
        Plate(0,0,.839f,.522f,.019f,.006f,"656556");
        Plate(0,0,.835f,.519f,.016f,.0002f,"121512");
        for(int s=-1;s<=1;s+=2){
            for(int u=-1;u<=1;u+=2){
                float a=.864f*s,b=.533f*u;
                Plate(a,b,.048f,.055f,.027f,-.003f,"121614");
                Plate(a,b+.006f,.046f,.049f,.026f,-.010f,"353831");
                Plate(a,b+.004f,.043f,.047f,.025f,-.016f,"232723");
                Screw(a,b,.0167f,(s+u)*23+12);
            }
            Screw(s*.864f,.122f,.0124f,s*59);
            for(int i=-5;i<=5;i++){
                float x=s*.865f,y=-.235f+.027f*i;
                Plate(x,y+.001f,.014f,.0063f,.004f,-.008f,"55574b");
                Plate(x,y-.001f,.014f,.005f,.004f,-.011f,"191b18");
            }
            for(int i=0;i<3;i++){
                float x=s*.632f+s*.039f*i;
                Plate(x,-.536f,.012f,.0036f,.002f,-.012f,"1e221c");
            }
        }
        Plate(0,-.548f,.199f,.023f,.011f,-.006f,"131711");
        Plate(0,-.546f,.191f,.019f,.009f,-.013f,"3a4038");
        for(int j=-9;j<=9;j++)Plate(.0182f*j,-.547f,.0035f,.014f,.0032f,-.015f,"272b22");
        Plate(-.671f,.535f,.106f,.011f,.004f,-.001f,"141913");
        for(int j=-4;j<=4;j++)Plate(-.668f+.021f*j,.535f,.0082f,.0062f,.003f,-.005f,"322e25");
        Plate(.722f,.533f,.053f,.0124f,.008f,-.004f,"131511");
        var shape=new Mesh{name="Terminal chassis"};
        shape.SetVertices(vertices);shape.SetColors(ink);shape.SetTriangles(tri,0);
        shape.UploadMeshData(true);
        Draw(frame,shape,rubber);
        var panel=Art.Material("Terminal");panel.renderQueue=3303;panel.SetFloat("_Mode",1);
        vertices.Clear();tri.Clear();ink.Clear();
        Plate(0,0,.824f,.509f,.009f,.002f,"252822");
        var glass=new Mesh{name="Terminal glass"};
        glass.SetVertices(vertices);glass.SetColors(ink);glass.SetTriangles(tri,0);
        glass.UploadMeshData(true);
        Draw(Node("Screen",frame),glass,panel);
        var lamp=Solid(led,"Pilot",new Vector3(0,.004f,0),new Vector3(.078f,.008f,.002f),"a7d392",1.1f);
        Letter.Glass(lamp,18);
        printed=Art.Material("Terminal");printed.SetFloat("_Mode",2);printed.renderQueue=3337;
        printed.SetColor("_Tint",Hex("a0a791"));
    }
    public void Signal(bool linked){
        led.localScale=new Vector3(linked?1:.27f,1,1);
    }
    void Screw(float x,float y,float radius,float degrees){
        Plate(x,y,radius,radius,radius,-.019f,"131610");
        Plate(x,y+.001f,radius*.77f,radius*.77f,radius*.77f,-.021f,"83806b");
        Plate(x,y,radius*.68f,radius*.68f,radius*.68f,-.022f,"565446");
        Plate(x,y,radius*.76f,radius*.135f,radius*.12f,-.023f,"23241d",degrees);
    }
    void Plate(float x,float y,float w,float h,float r,float z,string color,float rotate=0){
        int i=vertices.Count;
        var c=Ink(color);var q=Quaternion.Euler(0,0,rotate);
        var center=new Vector3(x,y,z);
        for(int k=0;k<4;k++){
            var a=new Vector3((k<1||k==3?1:-1)*(w-r),(k<2?1:-1)*(h-r),0);
            for(int j=0;j<=3;j++){
                float t=(k+j/3f)*Mathf.PI*.5f;
                var p=a+new Vector3(Mathf.Cos(t)*r,Mathf.Sin(t)*r,0);
                vertices.Add(center+q*p);ink.Add(c);
                int last=vertices.Count-1;
                if(last>=i+2){tri.Add(i);tri.Add(last);tri.Add(last-1);}
            }
        }
    }
    // Orthographic cutouts use the exact side profile of the issued equipment.
    public void Print(Transform content,int id,float x,float y){
        if(!profile[id]){
            var asset=MeshFile.Read(id==0?"Arms/WorldPistol":"Arms/WorldCarbine");
            vertices.Clear();tri.Clear();
            foreach(var part in asset.pieces){
                if(!part.mesh||part.key=="Round")continue;
                int start=vertices.Count;
                foreach(var pt in part.mesh.vertices){
                    var p=pt+part.center;vertices.Add(new Vector3(p.z,p.y,0));
                }
                foreach(var idx in part.mesh.triangles)tri.Add(start+idx);
            }
            var mesh=profile[id]=new Mesh{name=id==0?"Kestrel silhouette":"Harrier silhouette"};
            mesh.SetVertices(vertices);mesh.SetTriangles(tri,0);mesh.UploadMeshData(true);
            vertices.Clear();tri.Clear();
        }
        var shape=profile[id];var bounds=shape.bounds;
        float scale=Mathf.Min(.259f/bounds.size.x,.11f/bounds.size.y);
        var at=Node("Profile",content,new Vector3(x,y,-.011f)-bounds.center*scale);
        at.localScale=Vector3.one*scale;
        Draw(at,shape,printed);
    }
}
}
