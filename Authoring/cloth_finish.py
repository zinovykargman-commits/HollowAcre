"""Deterministic vertex cavity and panel projection for real-time equipment."""
import bpy,math
from mathutils import Vector
from mathutils.bvhtree import BVHTree

def shade_group(objects,radius=.073,count=16):
    # Do not bake a pose: group the static parts sharing the same pivot, or
    # a single hand in bind space. Dye under straps stays dark during a reload.
    pts=[];faces=[]
    for ob in objects:
        v0=len(pts);matrix=ob.matrix_world
        pts.extend(matrix@v.co for v in ob.data.vertices)
        faces.extend([v0+i for i in face.vertices] for face in ob.data.polygons)
    if not pts:return
    cast=BVHTree.FromPolygons(pts,faces).ray_cast
    coeff=[]
    for k in range(count):
        p=(k+.5)/count;a=k*2.3999632
        coeff.append((math.sqrt(p)*math.cos(a),math.sqrt(p)*math.sin(a),math.sqrt(1-p)))
    for ob in objects:
        if ob.data.materials[0].get('glow'):continue
        mat=ob.matrix_world
        normal=mat.to_3x3().inverted_safe().transposed()
        data=ob.data
        previous=data.color_attributes.get('Tint')
        tint=previous or data.color_attributes.new(name='Tint',type='FLOAT_COLOR',domain='POINT')
        for k,v in enumerate(data.vertices):
            n=(normal@v.normal).normalized()
            if n.length<.72:n=Vector((0,0,1))
            a=n.orthogonal().normalized();b=n.cross(a)
            origin=mat@v.co+n*.00035
            amount=0
            for x,y,z in coeff:
                hit=cast(origin,a*x+b*y+n*z,radius)
                if hit[0] is not None:
                    amount+=(1-hit[3]/radius)**1.4
            factor=1-.68*(amount/count)**.79
            c=tint.data[k].color[:] if previous else (1,1,1,1)
            tint.data[k].color=(c[0]*factor,c[1]*factor,c[2]*factor,1)
        if not data.uv_layers.active:
            uv=data.uv_layers.new(name='Cloth pattern')
            for poly in data.polygons:
                ax=max(range(3),key=lambda j:abs(poly.normal[j]))
                u,v=((1,2),(0,2),(0,1))[ax]
                for k in poly.loop_indices:
                    p=data.vertices[data.loops[k].vertex_index].co
                    uv.data[k].uv=(p[u],p[v])

def finish(items,radius=.073,count=16):
    bpy.context.view_layer.update()
    piles={}
    for ob in items:
        if ob.type=='MESH' and not ob.hide_render:
            piles.setdefault(ob.get('part'),[]).append(ob)
    for group in piles.values():shade_group(group,radius,count)
    bpy.context.view_layer.update()
