using UnityEngine;
using System.Collections.Generic;
namespace HollowAcre {
// The authored magazine already has witness apertures. Change only the brass
// visible behind them. Shared steps preserve the original material and draw count.
internal static class MagazineWindow {
    static readonly int[][] marks={new[]{1,3,5,7,9,11,13,15},new[]{5,7,9,10,12,14,16,18}};
    static readonly Mesh[,] levels=new Mesh[2,9];
    internal static int Level(int weapon,int rounds){
        int n=0;var scale=marks[weapon-1];
        while(n<8&&rounds>=scale[n])n++;
        return n;
    }
    internal static Mesh Gauge(int weapon,int count){
        int gun=weapon-1;
        int level=Level(weapon,count);
        if(levels[gun,level]==null)Prepare(gun);
        return levels[gun,level];
    }
    internal static void Apply(Transform mag,int weapon,int count){
        var top=mag.GetChild(0);
        top.gameObject.SetActive(count>0);
        if(count>0)top.GetComponent<MeshFilter>().sharedMesh=Gauge(weapon,count);
    }
    static void Prepare(int gun){
        bool rifle=gun==1;
        var original=MeshFile.Read(rifle?"Arms/Carbine":"Arms/Pistol")["Round"].mesh;
        var xyz=original.vertices;
        var tris=original.triangles;
        var pts=new List<Vector3>(xyz);
        var dirs=new List<Vector3>(original.normals);
        var uv=new List<Vector2>(original.uv);
        var color=new List<Color32>(original.colors32);
        var slices=new List<int>[9];
        for(int i=0;i<slices.Length;i++)slices[i]=new List<int>();
        int[] second=rifle?new int[xyz.Length]:null;
        // The lower four rifle windows are empty in the authored preview.
        // Continue the top four down the curved magazine in their grooves.
        float Curve(float z)=>107.67f-z*.086f+Mathf.Pow(Mathf.Max(0,-z-22),2)*.00137f;
        for(int i=0;i<tris.Length;i+=3){
            var middle=(xyz[tris[i]]+xyz[tris[i+1]]+xyz[tris[i+2]])/3;
            int slice=0;
            if(Mathf.Abs(middle.x)>.007f){
                slice=1+Mathf.Clamp(Mathf.RoundToInt((-middle.y*1000-(rifle?86.93f:27.5f))/(rifle?9.33f:10.04f)),0,rifle?3:7);
            }
            for(int j=0;j<3;j++){
                int v=tris[i+j];slices[slice].Add(v);
                if(!rifle||slice==0)continue;
                if(second[v]==0){
                    var point=xyz[v];
                    float z=66.1f+point.y*1000;
                    point.y-=.03732f;point.z+=(Curve(z-37.32f)-Curve(z))*.001f;
                    point.x+=Mathf.Sign(point.x)*.00018f;
                    second[v]=pts.Count;
                    pts.Add(point);dirs.Add(dirs[v]);uv.Add(uv[v]);color.Add(color[v]);
                }
                slices[slice+4].Add(second[v]);
            }
        }
        var faces=new List<int>(tris.Length*2);
        for(int level=0;level<=8;level++){
            faces.AddRange(slices[level]);
            var m=new Mesh{name=original.name+" / window "+level};
            m.SetVertices(pts);m.SetNormals(dirs);m.SetColors(color);m.SetUVs(0,uv);m.SetTriangles(faces,0);
            m.UploadMeshData(true);levels[gun,level]=m;
        }
    }
}
}
