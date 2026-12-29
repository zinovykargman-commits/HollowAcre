"""Editable rigid surface toolkit for the two Hollow Acre VR props.

All modelling inputs here are millimetres. The scene, exported mesh and socket
data are metres, with X to the player's right, Y forward and Z up.
"""
from pathlib import Path
from math import pi, sin, cos, atan2, radians, sqrt
import math
import bpy, bmesh
from mathutils import Vector, Matrix, Quaternion

ROOT=Path(__file__).resolve().parent
MM=.001
MAT={}
GROUPS={}
ACTORS={}
ROOTS={}
RIG={}
LEVEL='final'

def v3(p): return Vector(p)*MM
def lin(v): return v/12.92 if v<=.04045 else ((v+.055)/1.055)**2.4
def srgb(s):
    s=s.lstrip('#')
    return tuple(lin(int(s[i:i+2],16)/255) for i in (0,2,4))

def material(key,label,hexcolor,rough,metal=0,emit=0):
    mat=bpy.data.materials.new(label)
    rgb=srgb(hexcolor)
    mat.diffuse_color=(*rgb,1)
    mat.roughness=rough;mat.metallic=metal
    mat.use_nodes=True
    bsdf=mat.node_tree.nodes.get('Principled BSDF')
    bsdf.inputs['Base Color'].default_value=(*rgb,1)
    bsdf.inputs['Metallic'].default_value=metal
    bsdf.inputs['Roughness'].default_value=rough
    if emit:
        mat['glow']=True
        bsdf.inputs['Emission Color'].default_value=(*rgb,1)
        bsdf.inputs['Emission Strength'].default_value=emit
    MAT[key]=mat
    return mat

def init(level='final'):
    global LEVEL
    LEVEL=level
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene=bpy.context.scene
    scene.unit_settings.system='METRIC'
    scene.unit_settings.scale_length=1
    scene.unit_settings.length_unit='MILLIMETERS'
    scene.render.engine='CYCLES'
    scene.render.resolution_percentage=100
    scene.render.fps=30
    scene.view_settings.view_transform='AgX'
    try: scene.view_settings.look='AgX - Medium High Contrast'
    except: pass
    scene.world=bpy.data.worlds.new('Grey booth')
    scene.world.use_nodes=True
    bg=scene.world.node_tree.nodes.get('Background')
    bg.inputs[0].default_value=(.145,.167,.197,1)
    bg.inputs[1].default_value=.56
    for d in (MAT,GROUPS,ACTORS,ROOTS,RIG):d.clear()
    # Physical finish in the source. Unity reads linear base, roughness and emission.
    material('rail','01 / Black oxide | rails','444d55',.37,.69)
    material('steel','02 / Phosphate steel','545f68',.36,.68)
    material('slide','03 / Blast-finished nitride','454e57',.31,.76)
    material('barrel','04 / Muzzle carbon','2b333a',.39,.74)
    material('edge','05 / Tumbled steel edges','6b757a',.29,.74)
    material('edge2','06 / Anodized high spots','525d61',.41,.50)
    material('chamber','07 / Brushed breech','7b8588',.30,.85)
    material('inner','08 / Inner shadow','101518',.64,.23)
    material('shadow','09 / Recess blue black','22292e',.53,.54)
    material('poly','10 / Mineral-filled polymer','414844',.66,.055)
    material('grip','11 / Nitrile grip','272e2e',.77,.015)
    material('panel','12 / Grip insert','343d3d',.68,.03)
    material('dots','13 / Micro relief','485052',.62,.02)
    material('pads','14 / Warm rubber','393a34',.67,.02)
    material('olive','15 / Ranger composite','535444',.58,.13)
    material('green','16 / Deep earth coating','424837',.61,.12)
    material('mag','17 / Manganese magazine steel','515b60',.43,.74)
    material('magdark','18 / Dark magazine panel','363f42',.49,.59)
    material('brass','19 / Ammunition brass','c6a266',.27,.79)
    material('copper','20 / Copper jacketing','c18050',.32,.7)
    material('mark','21 / Pale laser etching','b3bcb6',.55,.27)
    material('submark','22 / Etched graphite','8b9694',.5,.48)
    material('gold','23 / Service paint','dbaa5a',.55,.14)
    material('warn','24 / Safety red','c74d38',.55,.1)
    material('lamp','25 / Photoluminescent green','a3f4c3',.4,.0,1.6)
    material('white','26 / Ivory inlay','dedccb',.49,.04)
    material('optical','27 / Coated optical edge','28565e',.18,.65)
    material('neutral','Inspection | neutral clay','969a9c',.62,.16)

def group(name):
    if name in GROUPS:return GROUPS[name]
    order={'Frame':'01','Slide':'02','Bolt':'02','ChargingHandle':'03','Trigger':'04','Magazine':'05',
           'Round':'06','Sockets':'07','Tools':'08','Studio':'09'}.get(name,'10')
    target=bpy.data.collections.new(order+'  /  '+name)
    bpy.context.scene.collection.children.link(target)
    GROUPS[name]=target
    return target

def link(o,part):
    group(part).objects.link(o)
    if part not in ('Studio','Tools','Sockets'):
        o['part']=part
        ACTORS.setdefault(part,[]).append(o)
    return o

def raw(name,vertices,faces,mat='steel',part='Frame',bevel=0,segments=1,smooth=False,flat=False,edge=None):
    if not vertices or not faces:raise ValueError('missing geometry '+name)
    me=bpy.data.meshes.new(name)
    me.from_pydata([v3(p) for p in vertices],[],faces);me.update()
    if not flat:
        bm=bmesh.new();bm.from_mesh(me)
        bmesh.ops.recalc_face_normals(bm,faces=bm.faces[:])
        bm.to_mesh(me);bm.free()
    me.materials.append(MAT[mat])
    if edge and edge!=mat:me.materials.append(MAT[edge])
    ob=link(bpy.data.objects.new(name,me),part)
    if bevel>0:
        ob['radius_mm']=float(bevel)
        ob['radius_steps']=int(segments)
    if smooth or bevel>0:
        me.polygons.foreach_set('use_smooth',[True]*len(me.polygons))
        if not bevel and hasattr(me,'set_sharp_from_angle'):me.set_sharp_from_angle(angle=radians(38))
    if part=='Tools':
        ob.display_type='WIRE';ob.hide_render=True;ob['noexport']=True
    return ob

def finish_edges():
    for objs in ACTORS.values():
        for ob in objs:
            if ob.type!='MESH' or 'radius_mm' not in ob: continue
            m=ob.modifiers.new('Edge radius','BEVEL')
            m.width=ob['radius_mm']*MM
            m.segments=ob['radius_steps']
            m.limit_method='ANGLE';m.angle_limit=radians(29)
            m.use_clamp_overlap=True
            m.harden_normals=True
            if len(ob.data.materials)>1:m.material=1
            if ob.get('join_bevel'):
                ob.modifiers.new('Coincident bevel cleanup','WELD').merge_threshold=.000001
            m=ob.modifiers.new('Machined normals','WEIGHTED_NORMAL')
            m.mode='FACE_AREA_WITH_ANGLE';m.keep_sharp=True;m.weight=70
    if 'Tools' in GROUPS:
        for ob in GROUPS['Tools'].objects: ob.hide_set(True)
    bpy.context.view_layer.update()

def sockets(pivots):
    for name,pivot in pivots.items():
        e=link(bpy.data.objects.new(('PIVOT  ' if name in ACTORS else 'SOCKET  ')+name,None),'Sockets')
        e.empty_display_type='PLAIN_AXES';e.empty_display_size=.012 if name in ACTORS else .006
        e.location=v3(pivot); e['anchor']=name
        RIG[name]=e
        if name in ACTORS:ROOTS[name]=e
    bpy.context.view_layer.update()
    for part,objects in ACTORS.items():
        root=ROOTS[part]
        for o in objects:
            for mod in o.modifiers:
                if mod.type=='BOOLEAN' and mod.object is not None and mod.object.parent is None:
                    cutter=mod.object; cutter_pose=cutter.matrix_world.copy()
                    cutter.parent=root; cutter.matrix_world=cutter_pose
            world=o.matrix_world.copy()
            o.parent=root
            o.matrix_world=world
            if o.type=='MESH':
                # Center source objects on their geometry. Root pivots remain at the tracked anchors.
                vs=[v.co for v in o.data.vertices]
                center=sum(vs,Vector())/len(vs)
                o.data.transform(Matrix.Translation(-center));o.location+=center
    if 'Round' in ROOTS:
        r=ROOTS['Round']; pose=r.matrix_world.copy()
        r.parent=ROOTS['Magazine'];r.matrix_world=pose
    bpy.context.view_layer.update()

def cut(ob,tool,label='Relief'):
    m=ob.modifiers.new(label,'BOOLEAN')
    m.object=tool;m.operation='DIFFERENCE';m.solver='MANIFOLD'
    return ob

def geometry_loft(rings,closed=False,cap=True):
    n=len(rings[0]);N=len(rings)
    if not all(len(row)==n for row in rings): raise ValueError('ring vertex mismatch')
    vertices=[tuple(v) for row in rings for v in row]
    faces=[]
    for j in range(N if closed else N-1):
        a=n*j;b=n*((j+1)%N)
        for i in range(n):
            k=(i+1)%n; faces.append((a+i,a+k,b+k,b+i))
    if cap and not closed:faces.extend([tuple(range(n-1,-1,-1)),tuple(range(n*(N-1),n*N))])
    return vertices,faces
def loft(name,rings,mat='steel',part='Frame',bevel=0,segments=1,smooth=False,edge=None,closed=False):
    verts,faces=geometry_loft(rings,closed)
    return raw(name,verts,faces,mat,part,bevel,segments,smooth,edge=edge)
def axis_point(axis,d,u,v):
    return (d,u,v) if axis=='x' else (u,d,v) if axis=='y' else (u,v,d)
def profile(axis,d,pairs):
    return [axis_point(axis,d,u,v) for u,v in pairs]
def extrude(name,axis,start,end,pairs,mat='steel',part='Frame',bevel=0,segments=1,edge=None):
    return loft(name,[profile(axis,d,pairs) for d in (start,end)],mat,part,bevel,segments,edge=edge)
def slab(name,width,pairs,mat='steel',part='Frame',bevel=0,segments=1,x=0,edge=None):
    return extrude(name,'x',x-width*.5,x+width*.5,pairs,mat,part,bevel,segments,edge)
def ring(name,axis,start,end,outer,inner,mat='steel',part='Frame',bevel=0,segments=1,edge=None):
    rings=[profile(axis,start,outer),profile(axis,end,outer),profile(axis,end,inner),profile(axis,start,inner)]
    return loft(name,rings,mat,part,bevel,segments,edge=edge,closed=True)
def block(name,center,size,mat='steel',part='Frame',bevel=0,segments=1,edge=None):
    x,y,z=center;w,d,h=[v*.5 for v in size]
    return extrude(name,'z',z-h,z+h,[(x-w,y-d),(x+w,y-d),(x+w,y+d),(x-w,y+d)],mat,part,bevel,segments,edge)

def rounded(cx,cy,w,h,r,steps=2):
    x=w/2;y=h/2
    if r<=.00001:
        return [(cx-x,cy-y),(cx+x,cy-y),(cx+x,cy+y),(cx-x,cy+y)]
    r=min(r,x-.0001,y-.0001)
    pts=[]
    for i,(u,v) in enumerate(((x-r,y-r),(-x+r,y-r),(-x+r,-y+r),(x-r,-y+r))):
        for j in range(steps+1):
            a=(i+j/steps)*pi/2
            pts.append((cx+u+r*cos(a),cy+v+r*sin(a)))
    return pts

def oblong(cx,cy,w,h,steps=4):
    r=min(w,h)*.5;pts=[]
    for i in range(2):
        for j in range(steps+1):
            a=(-.5+i+j/steps)*pi
            x=(w*.5-r)*(1 if i==0 else -1)+r*cos(a)
            y=r*sin(a)
            if h>w:
                x,y=-((h*.5-r)*(1 if i==0 else -1)+r*cos(a)),r*sin(a)
                x,y=y,x
            pts.append((cx+x,cy+y))
    return pts
def pills(name,axis,start,end,pairs_list,mat='shadow',part='Frame',bevel=0,segments=1):
    verts=[];faces=[]
    for pairs in pairs_list:
        v,f=geometry_loft([profile(axis,d,pairs) for d in (start,end)])
        offset=len(verts)
        verts.extend(v);faces.extend([tuple(i+offset for i in p) for p in f])
    return raw(name,verts,faces,mat,part,bevel,segments)

def lathe(name,axis,offset,levels,mat='steel',part='Frame',sides=20,spin=0,closed=False,smooth=True):
    rings=[];u,v=offset
    for d,radius in levels:
        if isinstance(radius,tuple):w,h=radius
        else:w=h=radius
        rings.append([axis_point(axis,d,u+w*cos(2*pi*i/sides+spin),v+h*sin(2*pi*i/sides+spin)) for i in range(sides)])
    return loft(name,rings,mat,part,smooth=smooth,closed=closed)
def cyl(name,axis,center,r,length,mat='steel',part='Frame',sides=16,lip=0,spin=0,smooth=True):
    x,y,z=center
    d,(a,b)=(x,(y,z)) if axis=='x' else (y,(x,z)) if axis=='y' else (z,(x,y))
    k=length*.5
    levels=[(d-k,r),(d+k,r)]
    if lip>0:
        l=min(r*.45,lip,length*.38)
        levels=[(d-k,r-l),(d-k+l,r),(d+k-l,r),(d+k,r-l)]
    return lathe(name,axis,(a,b),levels,mat,part,sides,spin,smooth=smooth)
def tube(name,axis,offset,start,end,r,R,mat='steel',part='Frame',sides=20,lip=0,spin=0):
    if start>end:start,end=end,start
    l=min(lip,(R-r)*.35,(end-start)*.3)
    levels=[(start,R),(end,R),(end,r),(start,r)]
    if l>0:
        levels=[(start,R-l),(start+l,R),(end-l,R),(end,R-l),(end,r+l),(end-l,r),(start+l,r),(start,r+l)]
    return lathe(name,axis,offset,levels,mat,part,sides,spin,closed=True)
def line_slab(name,axis,a,b,start,end,width,mat='mark',part='Frame',bevel=0):
    u,v=a;x,y=b;length=((x-u)**2+(y-v)**2)**.5
    dx=-(y-v)/length*width/2;dy=(x-u)/length*width/2
    return extrude(name,axis,start,end,[(u+dx,v+dy),(x+dx,y+dy),(x-dx,y-dy),(u-dx,v-dy)],mat,part,bevel)
def bar(name,axis,start,end,center,length,height,angle,mat='steel',part='Frame',bevel=0):
    u,v=center; d=length*.5; r=radians(angle)
    return line_slab(name,axis,(u-d*cos(r),v-d*sin(r)),(u+d*cos(r),v+d*sin(r)),start,end,height,mat,part,bevel)

def glyph(name,text,center,size,facing='right',mat='mark',part='Frame',stretch=.87):
    font=bpy.data.curves.new(name,'FONT')
    font.body=text;font.align_x='CENTER';font.align_y='CENTER';font.fill_mode='FRONT'
    font.resolution_u=2;font.size=size*MM;font.space_character=1.07;font.offset=0
    font.materials.append(MAT[mat])
    ob=link(bpy.data.objects.new(name,font),part)
    ob.location=v3(center)
    tangent,vertical={
        'right':((0,1,0),(0,0,1)), 'left':((0,-1,0),(0,0,1)),
        'back':((1,0,0),(0,0,1)), 'front':((-1,0,0),(0,0,1)),
        'top':((1,0,0),(0,1,0)),'bottom':((-1,0,0),(0,1,0))
    }[facing]
    n=Vector(tangent).cross(Vector(vertical))
    ob.rotation_euler=Matrix([tangent,vertical,n]).transposed().to_euler()
    ob.scale.x=stretch
    return ob

def socket_screw(name,axis,center,r,length,mat='steel',part='Frame',sides=12,slot='hex'):
    x,y,z=center
    sign=1 if (x if axis=='x' else y if axis=='y' else z)>=0 else -1
    cyl(name+' | ring',axis,center,r,length,mat,part,sides,lip=min(.36,length*.25))
    step=length/2+.04
    if axis=='x':cc=(x+sign*step,y,z)
    elif axis=='y':cc=(x,y+sign*step,z)
    else:cc=(x,y,z+sign*step)
    if slot=='hex':cyl(name+' | socket',axis,cc,r*.49,.12,'inner',part,6,spin=.13,smooth=False)
    elif slot=='flat':
        u,v,w=cc
        d,p=(u,(v,w)) if axis=='x' else (v,(u,w)) if axis=='y' else (w,(u,v))
        bar(name+' | slot',axis,d-.05,d+.05,p,r*1.51,r*.31,32,'inner',part)

def panel_scale(name,points,mat,part='Frame'):
    """Small raised polygonal grip scales in one mesh."""
    verts=[];faces=[]
    for base,top in points:
        n=len(verts);verts.extend(base);verts.append(top)
        faces.extend((n+i,n+(i+1)%4,n+4) for i in range(4))
        faces.append((n+3,n+2,n+1,n))
    return raw(name,verts,faces,mat,part)

def shell(name,axis,offset,levels,mat,part='Round',sides=16):
    return lathe(name,axis,offset,levels,mat,part,sides=sides)
