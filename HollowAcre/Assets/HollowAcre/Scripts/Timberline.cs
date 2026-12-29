using UnityEngine;
using System.Collections.Generic;
using static HollowAcre.Art;
namespace HollowAcre {
public static partial class Site {
    // Volumetric tree crowns on a belt beyond the playable fence. Each radial slice
    // bows with height. All crowns stay fixed in world space as the headset turns.
    static void Timberline(Yard y){
        var material=Art.Material("Boughs");
        material.mainTexture=Resources.Load<Texture2D>("Art/Canopy");
        var random=new System.Random(3199891);
        float V(float a,float b)=>(float)random.NextDouble()*(b-a)+a;
        for(int sector=0;sector<8;sector++){
            var points=new List<Vector3>();var tex=new List<Vector2>();
            var tris=new List<int>();var ink=new List<Color32>();
            int count=Quest2?21:27;
            for(int i=0;i<count;i++){
                float angle=(sector+(i+V(.016f,.994f))/count)*45;
                var dir=Quaternion.Euler(0,angle,0)*Z;
                var at=dir*V(31.76f,56.62f)/Mathf.Max(Mathf.Abs(dir.x),Mathf.Abs(dir.z));
                var foot=Rooted(at.x,at.z,.33f);
                bool broad=i%4==1||i%5==3;
                float h=V(7.41f,18.657f)*(.87f+.167f*Mathf.Sin(angle*.273f))*(broad?.871f:1);
                var tip=foot+Y*h+X*V(-1.824f,.398f)+Z*V(-.878f,.811f);
                var crown=Vector3.Lerp(foot,tip,broad?V(.18f,.394f):V(-.04f,.123f));
                float radius=h*(broad?V(.324f,.473f):V(.167f,.281f));
                var trunk=Vector3.Cross(Y,dir)*V(.096f,.167f);
                y.Facet(foot-trunk,foot+trunk,tip+trunk*.14f,tip-trunk*.14f,"2c281e",-1,.4f,.983f,true,Y);
                int slices=Quest2?4:5;
                for(int j=0;j<slices;j++){
                    var fwd=Quaternion.Euler(0,angle+j*(360f/slices)+V(-12,12),0)*X;
                    float r=radius*V(.779f,1.267f);
                    int tile=random.Next(0,4);
                    var value=(byte)random.Next(73,148);var col=new Color32(value,value,value,255);
                    var bias=V(-.047f,.041f)*h;
                    for(int row=0;row<=2;row++){
                        float u=row*.5f;
                        var a=Vector3.Lerp(crown,tip,u)+fwd*(row==1?.035f:0);
                        var side=fwd*r*(row==2?.862f:1)+Z*(row==1?.21f:0)+Y*bias;
                        int k=points.Count;
                        points.Add(a-fwd*.014f);
                        points.Add(a+side-Y*(u==.5f?h*.025f:0));
                        tex.Add(new Vector2((tile+.014f)*.25f,.006f+.988f*u));tex.Add(new Vector2((tile+.992f)*.25f,.006f+.988f*u));
                        ink.Add(col);ink.Add(col);
                        if(row<2){tris.Add(k);tris.Add(k+1);tris.Add(k+2);tris.Add(k+2);tris.Add(k+1);tris.Add(k+3);}
                    }
                }
            }
            var mesh=new Mesh{name="Spruce crowns"};
            mesh.SetVertices(points);mesh.SetUVs(0,tex);mesh.SetColors(ink);mesh.SetTriangles(tris,0);
            mesh.RecalculateBounds();mesh.UploadMeshData(true);
            Art.Draw(Node("Pine belt "+sector,y.root),mesh,material);
            y.triangles+=tris.Count/3;y.batches++;
        }
    }
}
}
