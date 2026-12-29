"""Bench fixtures. One stamped sheet and a pair of adjustable padded saddles per mat.
Dimensions here are millimetres. +Y follows the barrel and Z=0 is the tabletop.
"""
import bpy, sys, pathlib, math
from mathutils import Vector, Euler
from math import pi,cos,sin
here=pathlib.Path(__file__).resolve().parent
sys.path.insert(0,str(here))
from acre_mesh import export
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.unit_settings.system="METRIC"
def finish(label,col,roughness):
    m=bpy.data.materials.new(label)
    m.diffuse_color=(*[((int(col[k:k+2],16)/255+.055)/1.055)**2.4 for k in range(0,6,2)],1)
    m.roughness=roughness
    return m
olive=finish('Enamel | grey olive','666956',.58)
paint=finish('Enamel | bright edge','87866f',.49)
raw=finish('Brushed steel','878981',.39)
shadow=finish('Dark oxide','262a29',.75)
nut=finish('Oiled steel','4d514b',.38)
fibre=finish('Ribbed urethane','353737',.82)
mark=finish('Inspection lacquer','c99853',.56)
def solid(name,loc,v,f,m,bevel=0,angles=(0,0,0)):
    me=bpy.data.meshes.new(name)
    me.from_pydata([Vector(p)*.001 for p in v],[],f)
    me.materials.append(m);me.update()
    ob=bpy.data.objects.new(name,me)
    bpy.context.collection.objects.link(ob);ob['part']=part
    ob.location=Vector(loc)*.001;ob.rotation_euler=angles
    if bevel:
        edge=ob.modifiers.new('Break edge','BEVEL')
        edge.width=.001*bevel;edge.segments=1;edge.harden_normals=True
        ob.modifiers.new('Face normals','WEIGHTED_NORMAL').keep_sharp=True
def sides(n):
    return [tuple(reversed(range(n))),tuple(range(n,2*n))]+[(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)]
def box(name,at,d,m,b=.0,r=(0,0,0)):
    solid(name,at,[(i*d[0]*.5,j*d[1]*.5,k*d[2]*.5) for k in (-1,1) for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]],sides(4),m,b,r)
def roundbar(at,r,h,m,side=False,n=8):
    solid('Keeper',at,[(r*cos(i*2*pi/n),r*sin(i*2*pi/n),k*h*.5) for k in (-1,1) for i in range(n)],sides(n),m,0,(0,pi*.5 if side else 0,0))
def saddle(y,top,gap,span,lip):
    pad=top-12
    box('Foot',(0,y,6),(126,span+25,9),olive,1.8)
    for sign in (-1,1):
        x=sign*48
        box('Nonslip pad',(x,y,1.9),(30,span+24,3.8),shadow,1)
        roundbar((x,y,11.28),7,1.7,nut)
        roundbar((x,y,13.3),4.9,3.34,raw,n=6)
        box('Witness stripe',(x,y+4.1,14.87),(1.8,6,.63),mark)
    if pad>16:
        # Inverted U section with rolled lips, not a block.
        box('Web',(0,y+span*.454,10+(pad-10)/2),(40,4,pad-9),olive,.85)
        for sign in (-1,1):
            x=sign*19
            box('Rolled flange',(x,y,10+(pad-10)/2),(3.5,span,pad-9),olive,.64)
            box('Edge',(x,y-span*.45,10+(pad-10)/2),(4,3,pad-11),paint,.5)
            roundbar((sign*21,y,pad-18),7.33,2.5,nut,True)
            roundbar((sign*23,y,pad-18),4.85,3.86,raw,True,6)
            box('Wear on slot',(sign*20.88,y,15+(pad-52)*.5),(.55,7,max(7,pad-52)),shadow)
            for j in range(max(0,int((pad-55)/15))):
                roundbar((sign*21.18,y,24+j*15),2.42,.31,fibre,True,8)
    w=gap*2+22
    box('Yoke',(0,y,pad+2.5),(w,span+1,6),olive,1.5)
    box('Rubber lining',(0,y,top-3.8),(w-4,span+2,7.6),fibre,1)
    for s in (-1,1):
        x=s*(gap+8)
        box('Lip',(x,y,pad+(lip+10)*.5),(5,span+1,lip+9),paint,1)
        box('Rubber cheek',(s*(gap+3),y,top+lip*.5-3.1),(6,span+3,lip+6.2),fibre,1.1)
        box('Cover',(s*(gap+6),y,top+lip-1),(13,span+3,3),shadow,1)
        if top>55:
            roundbar((s*(gap+11),y,top+lip*.4),3.5,1.5,nut,True)
part='Pistol'
box('Sliding channel',(0,46,4.18),(40,194,8.36),nut,1.4)
saddle(-18,24.7,17.4,32,12)
saddle(106,136.15,15.9,29,18)
part='Carbine'
box('Sliding channel',(0,17,4.18),(40,669,8.36),nut,1.4)
box('Channel slot',(0,17,8.36),(12,660,1.03),shadow)
for side in (-1,1):
    box('Sliding rail',(side*14,17,9),(3,660,2.31),raw,.46)
    for j in range(12):box('Gauge mark',(side*8.4,17+23*j,9.14),(4.2,1.27,.67),paint)
saddle(-273,143,23.8,24,25)
saddle(309,207.2,25.4,32,29)
for o in scene.objects:
    if o.get('part')=='Carbine':o.location.x+=.417
bpy.context.view_layer.update()
bpy.ops.wm.save_as_mainfile(filepath=str(here/'Counter.blend'),compress=True)
export(here.parent/'HollowAcre/Assets/HollowAcre/Resources/Arms/Cradles.bytes',
       {'Pistol':(0,0,0),'Carbine':(.417,0,0)})
