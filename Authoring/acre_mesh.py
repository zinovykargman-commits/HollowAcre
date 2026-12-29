"""Blender -> Hollow Acre mesh bundle. +Y forward / +Z up. All positions in meters.
A part is a merged set of objects with the same obj['part'] string. Pivot points can
also be empty sockets. Materials use linear diffuse_color RGB and roughness, or
mat['glow']=1 for emissive. For skinning, supply skin=['Root',...] in group order.
"""
import bpy, struct, math, os, pathlib
from mathutils import Vector
def rgb8(c):
    return max(0,min(255,round((12.92*c if c<=.0031308 else (1.055*max(0,c)**(1/2.4)-.055))*255)))
def xyz(v):return (v[0],v[2],v[1])
def export(path,pivots,skin=None,objects=None):
    directory=os.path.dirname(os.path.abspath(str(path)))
    os.makedirs(directory,exist_ok=True)
    deps=bpy.context.evaluated_depsgraph_get()
    skin=skin or []
    lookup={k:i for i,k in enumerate(skin)}
    if set(skin)-set(pivots):raise ValueError('Provide pivots for all bones')
    bundles={k:({},bytearray(),[]) for k in pivots}
    for ob in (objects if objects is not None else bpy.context.scene.objects):
        if ob.type not in ('MESH','CURVE','FONT','SURFACE') or ob.hide_render or ob.get("noexport"):continue
        k=ob.get('part','Frame')
        if k not in bundles:bundles[k]=({},bytearray(),[])
        unique,buf,tris=bundles[k]
        pivot=Vector(pivots.get(k,(0,0,0)))
        obj=ob.evaluated_get(deps)
        mesh=obj.to_mesh(preserve_all_data_layers=True,depsgraph=deps)
        try:
            if not len(mesh.polygons):continue
            mesh.calc_loop_triangles()
            mat=obj.matrix_world.copy()
            norm=mat.to_3x3().inverted_safe().transposed()
            flip=mat.to_3x3().determinant()<0
            uv=mesh.uv_layers.active
            vc=mesh.color_attributes.get('Tint')
            groups={g.index:lookup[g.name] for g in ob.vertex_groups if g.name in lookup}
            mats=[]
            for material in mesh.materials:
                if not material:
                    mats.append(((.18,.18,.18),150))
                else:
                    mats.append((tuple(material.diffuse_color[:3]),255 if material.get('glow') else min(250,round(max(.04,material.roughness)*250))))
            if not mats:mats=[((.15,.15,.15),160)]
            for tri in mesh.loop_triangles:
                face=[];color,rough=mats[min(len(mats)-1,tri.material_index)]
                for li in tri.loops:
                    loop=mesh.loops[li]
                    vert=mesh.vertices[loop.vertex_index]
                    co=mat@vert.co-pivot
                    n=(norm@mesh.corner_normals[li].vector).normalized()
                    if uv:st=tuple(uv.data[li].uv)
                    else:st=(co[0]+co[2]*.43,co[1]+co[2]*.79)
                    mul=vc.data[loop.vertex_index if vc.domain=='POINT' else li].color if vc else (1,1,1)
                    clr=tuple(rgb8(color[i]*mul[i]) for i in range(3))
                    data=struct.pack('<8f4B',*xyz(co),*xyz(n),*st,*clr,rough)
                    if skin:
                        weights=sorted(((g.weight,groups[g.group]) for g in vert.groups if g.group in groups and g.weight>.0001),reverse=True)[:4]
                        if not weights: weights=[(1,0)]
                        total=sum(g[0] for g in weights)
                        weights.extend([(0,0)]*(4-len(weights)))
                        data+=struct.pack('<4B4f',*(g[1] for g in weights),*(g[0]/total for g in weights))
                    ix=unique.get(data)
                    if ix is None:
                        ix=len(unique);unique[data]=ix;buf.extend(data)
                    face.append(ix)
                if len(set(face))==3:tris.extend(face if flip else (face[0],face[2],face[1]))
        finally:obj.to_mesh_clear()
    with open(path,'wb') as f:
        def s(k):
            t=k.encode('utf8'); f.write(struct.pack('<H',len(t)));f.write(t)
        f.write(b'HAC2');f.write(struct.pack('<II',len(bundles),len(skin)))
        for bone in skin:s(bone)
        for k,(unique,buf,tris) in bundles.items():
            s(k);f.write(struct.pack('<3fII',*xyz(pivots.get(k,(0,0,0))),len(unique),len(tris)))
            f.write(buf);f.write(struct.pack('<%dI'%len(tris),*tris))
    print('ACRE_MESH',os.path.basename(path),len(bundles),'parts',sum(len(x[0]) for x in bundles.values()),'vertices',sum(len(x[2])//3 for x in bundles.values()),'tris')
