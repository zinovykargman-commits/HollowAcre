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
            int count=Quest2?24:31;
            for(int i=0;i<count;i++){
                float angle=(sector+(i+V(.016f,.994f))/count)*45;
                var dir=Quaternion.Euler(0,angle,0)*Z;
                var foot=dir*V(30.1f,56.6f)/Mathf.Max(Mathf.Abs(dir.x),Mathf.Abs(dir.z))-Y*.132f;
                float h=V(6.8f,18.96f)*(.886f+.145f*Mathf.Sin(angle*.276f));
                var tip=foot+Y*h+X*V(-.71f,.537f)+Z*V(-.48f,.597f);
                float radius=h*V(.134f,.243f);
                y.Tube(foot,tip,.143f,.014f,"3b3225",9,5);
                int slices=Quest2?4:6;
                for(int j=0;j<slices;j++){
                    var fwd=Quaternion.Euler(0,angle+j*(360f/slices)+V(-12,12),0)*X;
                    float r=radius*V(.811f,1.13f);
                    int tile=random.Next(0,4);
                    var value=(byte)random.Next(73,148);var col=new Color32(value,value,value,255);
                    for(int row=0;row<=2;row++){
                        float u=row*.5f;
                        var a=Vector3.Lerp(foot,tip,u)+fwd*(row==1?.009f:0);
                        var side=fwd*r+Z*(row==1?.174f:0);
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
