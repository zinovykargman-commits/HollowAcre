"""Shared metric garment and hard-surface construction for the two human rigs."""
import sys,pathlib,math,random,bpy
from mathutils import Matrix,Vector as V,Euler
from math import cos,sin,pi,exp,sqrt
root=pathlib.Path(__file__).resolve().parent
sys.path.insert(0,str(root))
from acre_mesh import export
from cloth_finish import finish
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
rng=random.Random(909)
global group
group='Core'
pivots={}
def tag(n,x,y,z):
    global group
    group=n;pivots[n]=(x,y,z)
    return V(pivots[n])
def sr(c):return ((int(c,16)/255+.055)/1.055)**2.4
def color(n,hex,r=.72,lit=False):
    mat=bpy.data.materials.new(n)
    mat.diffuse_color=(*[sr(hex[i:i+2]) for i in (0,2,4)],1)
    mat.roughness=r
    if lit:mat['glow']=1
    return mat
cloth=color('Ripstop | petrol','384646',.91)
pleat=color('Twill | abrasion','506062',.84)
dark=color('Nylon | shadow','222b2e',.76)
green=color('Aramid | olive','687059',.83)
web=color('Weave | lichen','858468',.88)
flex=color('Elastomer','181d21',.62)
black=color('Aperture','0c1115',.52)
rubber=color('Rubber | worn','323739',.62)
plate=color('Composite | slate','525a55',.53)
metal=color('Gunmetal','555d5f',.39)
buckle=color('Clasp','92937d',.43)
lens=color('Visor | HAZ','754414',.06)
shade=color('Visor | low','48271c',.16)
sheen=color('Mirror | cyan','86afaf',.11)
visor=color('Rebreather','293439',.37)
glass=color('Glass | dark','202732',.09)
glow=color('EL | ID','9af8df',.1,True)
tagcol=color('EL | amber','f69b36',.08,True)
yellow=color('Cordura | high viz','d79942',.79)
med=color('Trauma red','b1462f',.68)
white=color('Patch | letters','cecbb2',.65)
def obj(n,v,f,m,smooth=True,bev=0,tints=None):
    me=bpy.data.meshes.new(n);me.from_pydata(v,[],f);me.materials.append(m);me.update()
    ob=bpy.data.objects.new(n,me);bpy.context.collection.objects.link(ob);ob['part']=group
    if smooth:
        for q in me.polygons:q.use_smooth=True
    if tints:
        col=me.color_attributes.new(name='Tint',type='FLOAT_COLOR',domain='POINT')
        for i,c in enumerate(tints):col.data[i].color=(c,c,c,1)
    if bev:
        mod=ob.modifiers.new('Bound edge','BEVEL');mod.width=bev;mod.segments=1;mod.harden_normals=True
        mod=ob.modifiers.new('Normals','WEIGHTED_NORMAL');mod.keep_sharp=True
    return ob
def box(n,p,size,m,d=.0,rot=(0,0,0)):
    x,y,z=(a*.5 for a in size);M=rot if isinstance(rot,Matrix) else Euler(rot).to_matrix()
    v=[V(p)+M@V((x*i,y*j,z*k)) for k in (-1,1) for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]]
    f=[(3,2,1,0),(4,5,6,7)]+[(i,(i+1)%4,(i+1)%4+4,i+4) for i in range(4)]
    return obj(n,v,f,m,False,d)
def strap(n,a,b,w,d,m,front=(0,1,0),bev=0):
    a=V(a);b=V(b);z=(b-a).normalized();x=V(front).cross(z).normalized()
    if x.length<.1:x=V((1,0,0)).cross(z).normalized()
    y=z.cross(x).normalized()
    return box(n,(a+b)/2,(w,d,(b-a).length),m,bev,Matrix([x,y,z]).transposed())
def rings(n,rows,m,tones=None):
    a=len(rows[0]);b=len(rows)
    f=[(i*a+j,i*a+(j+1)%a,(i+1)*a+(j+1)%a,(i+1)*a+j) for i in range(b-1) for j in range(a)]
    f.extend([tuple(range(a-1,-1,-1)),tuple(range((b-1)*a,b*a))])
    return obj(n,[x for r in rows for x in r],f,m,tints=tones)
def loft(n,levels,m,count=14,wr=0,fac=.91):
    rows=[];tones=[]
    for k,(z,x,y,w,d) in enumerate(levels):
        row=[]
        for j in range(count):
            a=j*2*pi/count;f=wr*(.42*sin(5*a+z*19)+.23*sin(9*a-z*11)+.33*sin(3*a+z*31))
            v=V((x+cos(a)*(w+f),y+sin(a)*(d+f),z+wr*.87*cos(2*a+z*18)))
            row.append(v)
            tones.append((.87+.14*cos(2*a)+.094*sin(a*7+z*27)+.05*rng.random())*(.7 if k==0 else 1))
        rows.append(row)
    return rings(n,rows,m,tones)
def curve(n,pts,r,m,count=8,ratio=1):
    if isinstance(r,(float,int)):r=[r]*len(pts)
    v=list(map(V,pts));rows=[];right=None
    for j,p in enumerate(v):
        axis=(v[min(j+1,len(v)-1)]-v[max(0,j-1)]).normalized()
        if right is None:right=V((1,0,0)) if abs(axis.x)<.83 else V((0,1,0))
        right=(right-axis*right.dot(axis)).normalized();up=axis.cross(right)
        rows.append([p+r[j]*(right*cos(2*pi*i/count)+ratio*up*sin(2*pi*i/count)) for i in range(count)])
    return rings(n,rows,m)
def tube(n,a,b,r,m,count=9):return curve(n,[a,b],r,m,count)
def oval(n,p,r,m,a=12,b=7):
    return loft(n,[(p[2]-r[2]*cos(j*pi/b),p[0],p[1],r[0]*max(.04,sin(j*pi/b)),r[1]*max(.04,sin(j*pi/b))) for j in range(b+1)],m,a)
def loop(n,z,x,y,w,d,h,m,scale=1):
    return loft(n,[(z-h/2,x,y,w,d),(z+h/2,x,y,w*scale,d*scale)],m,16)
