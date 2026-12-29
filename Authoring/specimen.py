"""Hollow Acre • the supplied flash photo is our proportion reference. Z up Y forward."""
import bpy, os, sys, math, random, pathlib
from mathutils import Vector as V, Matrix, Euler, noise
from math import sin,cos,pi,sqrt,exp
root=pathlib.Path(__file__).resolve().parent
sys.path.insert(0,str(root))
from acre_mesh import export
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
rng=random.Random(3199)
lab=os.environ.get('ACRE_CREATURE_OUT')
tau=2*pi
def sat(v):return min(1.,max(0.,v))
def smooth(a,b,v):
    v=sat((v-a)/(b-a));return v*v*(3-2*v)
def blend(a,b,f):
    if isinstance(a,str):a={a:1}
    if isinstance(b,str):b={b:1}
    return {k:a.get(k,0)*(1-f)+b.get(k,0)*f for k in set(a)|set(b)}
def ct(a):return ((a/255+.055)/1.055)**2.4
def material(n,hexcol,r=.45,glow=False):
    m=bpy.data.materials.new(n)
    c=[ct(int(hexcol[i:i+2],16)) for i in [0,2,4]]
    m.diffuse_color=(*c,1);m.roughness=r
    if glow:m['glow']=1
    return m
skin=material('Dermis | cold','a69f8e',.565)
face=material('Dermis | cyanosis','938878',.517)
plum=material('Subdermal fold','7b5350',.46)
tendon=material('Tendon','c4ae9d',.39)
crease=material('Dark crease','614546',.42)
sore=material('Orbital rim','583537',.36)
black=material('Recess','1c1114',.44)
lip=material('Lip','433134',.40)
gum=material('Gum','63272a',.27)
tongue=material('Glossa','4b2426',.289)
ivory=material('Enamel','a49a83',.36)
nail=material('Keratin','594843',.39)
saliva=material('Saliva','998875',.12)
sclera=material('Exposed vitreous','6b6354',.216)
pupil=material('Reflector','f5ffff',.12,True)
eye=material('Black vitreous','1d1614',.157)
pivot={'Skin':(0,0,0),'Hips':(0,-.082,1.06),'Spine':(0,-.075,1.37),'Chest':(0,-.046,1.74),'Throat':(0,.04,2.02),'Nape':(0,.132,2.295),'Head':(0,.188,2.475),'Jaw':(0,.256,2.542),'Gullet':(0,.403,1.294)}
parents={'Spine':'Hips','Chest':'Spine','Throat':'Chest','Nape':'Throat','Head':'Nape','Jaw':'Head','Gullet':'Spine'}
def group(s):return '.L' if s<0 else '.R'
for s in (-1,1):
    suffix=group(s)
    pivot['Eye'+suffix]=(s*(.101+.0017*s),.3191-.00105*s,2.686-.0027*s)
    pivot['Blink'+suffix]=pivot['Eye'+suffix]
    parents['Blink'+suffix]='Head'
    parents['Eye'+suffix]='Head'
    defs=[('Arm','Chest',(.484,.031,1.86)),('Elbow','Arm',(.737,-.086,1.242)),('Wrist','Elbow',(.859,.119,.667)),('Digits','Wrist',(.87,.212,.473)),('Femur','Hips',(.298,-.058,1.095)),('Knee','Femur',(.365,.068,.604)),('Ankle','Knee',(.35,-.122,.151)),('Toes','Ankle',(.37,.086,.058))]
    for name,parent,(x,y,z) in defs:
        pivot[name+suffix]=(s*x,y,z);parents[name+suffix]=parent if parent in ['Chest','Hips'] else parent+suffix
for i,(p,parent) in enumerate([((0,.23,1.541),'Spine'),((0,.178,1.885),'Chest'),((0,.181,2.224),'Throat')]):
    pivot['Crop'+str(i)]=p
    parents['Crop'+str(i)]=parent
for s in (-1,1):
    for key,x,y in [('Hook',.8215,.173),('Spur',.9205,.245)]:
        coord=key+group(s)
        pivot[coord]=(s*x,y,.506)
        parents[coord]='Digits'+group(s)
bp={k:V(v) for k,v in pivot.items()};bones=list(pivot.keys())[1:]
def shade(p,f=1.):
    q=V(p);a=noise.noise(q*4.9,noise_basis='PERLIN_ORIGINAL')
    b=noise.noise(q*18.5,noise_basis='PERLIN_ORIGINAL')
    c=noise.noise(q*41.3,noise_basis='PERLIN_ORIGINAL')
    d=.815+.326*a+.279*b+.171*c
    return (max(.006,(d+.042*b)*f),max(.003,(d-.091*abs(a)-.122*abs(b))*f),max(.003,(d-.06*a-.102*abs(c))*f))
def mesh(name,verts,faces,mat,weights,tints=None):
    me=bpy.data.meshes.new(name)
    me.from_pydata(verts,[],faces);me.materials.append(mat);me.update()
    ob=bpy.data.objects.new(name,me);bpy.context.collection.objects.link(ob);ob['part']='Skin'
    for p in me.polygons:p.use_smooth=True
    groups={}
    if tints:
        cols=me.color_attributes.new(name='Tint',type='FLOAT_COLOR',domain='POINT')
        for i,col in enumerate(tints):cols.data[i].color=(*col,1.)
    if isinstance(weights,str):ob.vertex_groups.new(name=weights).add(list(range(len(verts))),1,'REPLACE')
    else:
        for i,w in enumerate(weights):
            if isinstance(w,str):w={w:1}
            for k,val in w.items():
                if val<=.0001:continue
                if k not in groups:groups[k]=ob.vertex_groups.new(name=k)
                groups[k].add([i],val,'REPLACE')
    return ob
def ringmesh(name,rings,mat,weights,tints=None):
    n=len(rings[0]);m=len(rings)
    fs=[(i*n+j,i*n+(j+1)%n,(i+1)*n+(j+1)%n,(i+1)*n+j) for i in range(m-1) for j in range(n)]
    fs+=[tuple(reversed(range(n))),tuple(range((m-1)*n,m*n))]
    obj=mesh(name,[v for row in rings for v in row],fs,mat,weights,tints)
    # Unroll in the direction of the tissue, with a split along the side of each loop.
    # Projecting from a single camera had stretched the grain into streaks on the flanks.
    lengths=[sum((r[(j+1)%n]-p).length for j,p in enumerate(r)) for r in rings]
    s=max(lengths)*.837
    distances=[0.]
    for r,q in zip(rings[1:],rings[:-1]):
        distances.append(distances[-1]+sum((a-b).length for a,b in zip(q,r))/n)
    uv=obj.data.uv_layers.new(name='Follicles')
    seam_at=n//4 if name.startswith(('Upper limb','Haunch')) else 0
    for poly in obj.data.polygons:
        seam=poly.index < (m-1)*n and poly.index%n==(seam_at-1)%n
        for h in poly.loop_indices:
            v=obj.data.loops[h].vertex_index
            j=(v-seam_at)%n
            u=1 if seam and j==0 else j/n
            uv.data[h].uv=(s*u+.17,distances[v//n]+.31)
    return obj
def interp(vals,steps):
    for j in range(len(vals)-1):
        for q in range(steps):
            t=q/steps
            yield tuple(b+.5*t*((c-a)+t*((2*a-5*b+4*c-d)+t*(3*b-3*c+d-a))) for a,b,c,d in zip(vals[max(0,j-1)],vals[j],vals[j+1],vals[min(len(vals)-1,j+2)]))
    yield vals[-1]
def orb(name,pos,scale,mat,bone,n=12,m=7,rot=(0,0,0),paint=False):
    p=V(pos);r=V(scale);M=Euler(rot).to_matrix();rs=[];t=[]
    for i in range(m):
        z=(i+.12)/(m-1+.24)*pi-pi/2
        row=[p+M@V((r.x*cos(z)*cos(a*tau/n),r.y*cos(z)*sin(a*tau/n),r.z*sin(z))) for a in range(n)]
        rs.append(row)
        if paint:t.extend(shade(pt,.93+.07*sin(z)) for pt in row)
    return ringmesh(name,rs,mat,bone,t or None)

def path(name,pts,radii,mat,bone,n=8,steps=1,paint=False,depth=1.):
    rows=[];weights=[];tint=[];prev=None
    seq=list(interp([(*v,rad) for v,rad in zip(pts,radii)],steps))
    for i,v in enumerate(seq):
        p=V(v[:3]);axis=(V(seq[min(i+1,len(seq)-1)][:3])-V(seq[max(i-1,0)][:3])).normalized()
        if prev is None:prev=V((1,0,0)) if abs(axis.x)<.75 else V((0,1,0))
        right=(prev-axis*axis.dot(prev)).normalized()
        up=axis.cross(right).normalized();prev=right
        row=[]
        for j in range(n):
            a=tau*j/n;r=max(.0005,v[3])
            coord=p+r*(right*cos(a)+depth*up*sin(a))
            if name.startswith('Haunch'):
                front=max(0,(coord.y-p.y)/r)
                coord.y+=.024*front*exp(-((coord.z-.618)/.053)**2-((abs(coord.x)-.365)/.064)**2)
                coord.y+=.012*front*exp(-((coord.z-.343)/.141)**2-((abs(coord.x)-.342)/.028)**2)
                coord.x+=.0041*sin(coord.z*46+3*a)*exp(-((coord.z-.546)/.32)**2)
                coord.z+=.005*sin(6*a+39*coord.y)*exp(-((coord.z-.132)/.052)**2)
            if name.startswith('Upper limb'):
                # A flattened posterior deltoid blends into the trapezius.
                f=exp(-((coord.z-1.807)/.141)**2-((abs(coord.x)-.498)/.15)**2)
                coord.x+=math.copysign(.012*f,coord.x)
                coord.y+=.016*f
                coord.z+=.024*f
                coord.y+=.0044*sin(a*4+16.1*coord.z)*exp(-((coord.z-.914)/.35)**2)
                fore=exp(-((coord.z-.921)/.267)**2)
                coord.x+=math.copysign(.0072,coord.x)*fore*sin(3*a+.676+4.6*coord.z)
                coord.y+=.0049*fore*cos(5*a+.27+4.1*coord.z)
                # The back of the hand broadens into the four metacarpals.
                hand=exp(-((coord.z-.533)/.072)**2)
                coord.x+=(coord.x-p.x)*.197*hand
                coord.y+=(coord.y-p.y)*.083*hand
                coord.y+=.0039*hand*cos(139*coord.x+42*coord.y)
                coord.x+=.005*sin(a*3+38*coord.z)*exp(-((coord.z-1.156)/.164)**2)
            row.append(coord)
            weights.append(bone(i/(len(seq)-1),coord) if callable(bone) else bone)
            if paint:
                factor=.82+.15*(coord.z-p.z)/max(.01,r)
                if name.startswith(('Toe','Digit','Thumb')):
                    factor*=.97-.44*smooth(.536,.973,i/(len(seq)-1))
                if name.startswith('Upper limb'):factor*=.843+.157*smooth(0,.276,i/(len(seq)-1))
                tint.append(shade(coord,factor))
        rows.append(row)
    return ringmesh(name,rows,mat,weights,tint or None)
def body_weights(z,y,x):
    w='Hips'
    for a,b,key in [(1.07,1.56,'Spine'),(1.48,1.93,'Chest'),(1.996,2.156,'Throat'),(2.14,2.37,'Nape'),(2.40,2.545,'Head')]:
        w=blend(w,key,smooth(a,b,z))
    w=blend(w,'Gullet',smooth(.135,.6,y)*smooth(.72,1.0,z)*(1-smooth(1.51,1.8,z))*.78)
    if z<1.2:w=blend(w,'Femur'+group(x),smooth(.21,.45,abs(x))*(1-smooth(.76,1.15,z))*.39)
    for n,h,wd in [(0,1.541,.202),(1,1.875,.148),(2,2.232,.124)]:
        if h-.31<z<h+.31:
            fraction=exp(-((z-h)/(.207 if n<2 else .152))**2-(x/wd)**2)*smooth(.109,.217,y)
            w=blend(w,'Crop'+str(n),fraction*.833)
    return w
def loft(name,levels,n,mat,mode='body',steps=2):
    rows=[];weights=[];tints=[]
    for z,w,d,cy,cx in interp(levels,steps):
        row=[]
        for i in range(n):
            a=i*tau/n-pi/2
            x=cx+cos(a)*w
            y=cy+sin(a)*d
            front=max(0,sin(a));u=z
            fac=1
            if mode=='body':
                collar=exp(-((z-1.913+abs(x)*.14)/.043)**2)
                y+=.038*collar*front-.015*exp(-((z-1.88+abs(x)*.13)/.028)**2)*front
                y+=.00365*sin((z+x*.16)*83.1)*front*exp(-((z-2.25)/.29)**2)
                y+=.014*cos(8*a+.7)*front*exp(-((z-1.18)/.45)**2)
                y-=.033*exp(-(x/.035)**2-((z-1.116)/.046)**2)*front
                u-=.036*exp(-(x/.17)**2)*front*exp(-((z-.88)/.28)**2)
                u+=.024*sin(3*a+.65)*exp(-((z-1.12)/.6)**2)
                x+=.009*sin(5*a+z*7)+.014*sin(z*4.4)
                y+=.006*sin(a*4+z*16)+.003*cos(7*a+z*32)
                fac=(.43+.57*smooth(.82,1.31,z))*(1-.37*exp(-((z-1.91+abs(x)*.15)/.035)**2)*front)
                fac*=1-.335*exp(-((z-2.14)/.08)**2)
                # Fold beneath the main abdominal shelf and two shallow inguinal creases.
                crease1=exp(-((z-.867-.126*(x/.48)**2+.026*sin(9*x))/.0356)**2)*front
                crease2=exp(-((abs(x)-.354+.225*(z-.88)+.015*sin(11*z))/.026)**2-((z-.831)/.121)**2)*front
                inset=exp(-((z-.751)/.096)**2-(x/.164)**2)*front
                fac*=1-.455*crease1-.32*crease2-.256*inset
                y-=.026*crease1+.024*crease2+.034*inset
                u-=.045*exp(-((z-.753)/.187)**2)*front
                x+=.017*sin(16*a+.3)*exp(-((z-.818)/.13)**2)
                fac*=1-.26*(1-front)*exp(-((z-1.48)/.48)**2)-.22*exp(-((abs(x)-.482)/.066)**2-((z-1.672)/.197)**2)
                fac*=1-.19*front*exp(-((z-2.253)/.256)**2)*(.5+.5*sin((z+x*.16)*83.1-1.13))
                droop=exp(-((z-.87)/.176)**2)*front
                x+=.017*math.cos(11*a+.4)*droop
                u+=.0305*math.sin(8*a+.84)*droop
                y+=.019*math.cos(9*a+z*5)*droop
                fac*=1-.26*droop*(1+math.sin(8*a+.84))
                # Cervical cords rise out of the actual shoulder surface instead of
                # isolated hoses that can separate when the nape bends.
                neck=exp(-((z-2.251)/.291)**2)*front
                cord=exp(-((abs(x)-.076-.42*max(0,2.285-z)+.009*sin(z*29))/.024)**2)
                notch2=exp(-((abs(x)-.054-.34*max(0,2.285-z)+.009*sin(z*29))/.017)**2)
                y+=neck*(.018*cord-.014*notch2+.0018*sin(z*109.35+13.4*x))
                y-=.072*smooth(2.265,2.426,z)*front
                fac*=1-.193*notch2*neck-.172*neck
                fac*=1-.403*smooth(2.243,2.54,z)
                # Slender ribs and the sternum almost disappear into the distended crop.
                rib=exp(-((z-1.719)/.204)**2-((abs(x)-.299)/.164)**2)*front
                arch=sin(83*(z+.33*abs(x)+.041*sin(4.6*x+1.821)))
                y+=.0162*arch*rib
                y-=.019*exp(-((z-1.844)/.141)**2-(x/.066)**2)*front
                fac*=1-.269*rib*(1-arch)*.5
                # Asymmetric folds of skin hanging beneath the heavy lower abdomen.
                pleat=exp(-((z-.842-.102*sin(a*3.5))/.161)**2)*front
                wave=sin(12*a+1.84*sin(7.44*z)+1.113)
                u-=.038*(1+wave)*pleat
                y+=.027*wave*pleat
                fac*=1-.475*pleat*(.49-.49*wave)
                x+=.039*front*exp(-((z-.983)/.272)**2)
                y-=.017*front*exp(-((z-.985-.37*abs(x))/.043)**2)
                # Great mass of the crop falls diagonally toward the animal's left hip.
                # The high side is pulled tight by the costal arch while the lower lip
                # breaks into three unequal lobes. Leave a broad quiet area on top.
                weight=front*exp(-((z-1.018)/.39)**2-((x-.219)/.389)**2)
                pitch=(z-1.093-.176*x-.183*x*x)
                arcuate=front*exp(-((x+.25)/.356)**2)
                chestline=arcuate*exp(-((pitch+.109)/.047)**2)
                swale=front*exp(-((x-.163+.13*(z-.894))/.165)**2-((z-1.11)/.216)**2)
                bag=front*exp(-((x+.27)/.315)**2-((z-.811+.081*x)/.143)**2)
                x+=.048*weight-.021*chestline-.033*bag
                y+=.046*weight+.026*swale-.044*chestline+.029*bag
                u+=-.094*weight+.011*chestline-.038*bag
                fac*=1-.39*chestline-.144*bag+.034*weight
                # Faint parallel stretch lines drift apart across the lower flank.
                stria=front*exp(-((x+.347)/.186)**2-((z-1.153)/.221)**2)
                tracks=sin(113*(x-.341*(z-1.077)+.087*sin(6.095*z))+1.467*sin(16*x))
                y+=.006*tracks*stria
                fac*=1-.29*max(0,tracks)**3*stria
                # One shoulder sits higher. The taut neck shows a strong left cord
                # and a slight hollow where it enters the clavicle.
                sterno=front*exp(-((z-2.071)/.259)**2-((x+.134-.342*(z-2.104))/.048)**2)
                shoulder=exp(-((x-.372)/.178)**2-((z-1.869)/.261)**2)
                y+=.015*sterno-.012*shoulder
                u+=.032*shoulder-.007*sterno
                fac*=1-.192*sterno
                # The rear tapers to a spine. Most of the mass hangs in front.
                back=max(0,-sin(a))
                y+=.193*back*exp(-((z-1.101)/.49)**2)
                y+=.029*back*exp(-(x/.04)**2-((z-1.601)/.411)**2)
                x-=.021*exp(-((z-1.71)/.23)**2)*back
                furrow=exp(-((z-1.492-.136*abs(x)+.035*sin(8*x))/.034)**2)
                y-=.023*front*furrow
                fac*=1-.22*front*furrow-.35*back**4*exp(-(x/.121)**2)
                fac*=1-.182*front*exp(-((z-1.77)/.269)**2-(x/.274)**2)
                y+=.011*front*exp(-((z-1.979)/.41)**2-(x/.041)**2)
                weights.append(body_weights(z,y,x))
            else:
                def bump(x0,z0,wx,wz):return exp(-((abs(x)-x0)/wx)**2-((z-z0)/wz)**2)*front
                orbit=bump(.095,2.695,.063,.062)
                temporal=bump(.147,2.628,.033,.075)
                y+=.039*bump(.099,2.755,.078,.03)-.043*orbit+.031*bump(.108,2.61,.059,.035)
                y+=.022*bump(.0,2.681,.028,.074)-.019*temporal-.023*bump(.098,2.542,.032,.038)
                y+=.010*sin(31*x+z*3)*front+.0028*sin(a*12+z*29)
                u+=.006*cos(7*a+1.7)*front
                fac=1-.98*orbit-.39*temporal-.72*bump(.016,2.58,.061,.03)-.35*bump(.106,2.55,.055,.067)
                fac*=1-.52*bump(.097,2.619,.065,.025)-.27*bump(.117,2.558,.051,.035)
                fac*=1-.43*bump(.088,2.682,.098,.089)-.36*bump(.042,2.56,.114,.056)
                fac*=1-.32*bump(.081,2.783,.076,.023)*(.5+.5*cos(x*47.+z*417))
                y+=.003*exp(-((z-2.781)/.028)**2)*front*cos(x*47+z*417)
                streak=exp(-((abs(x)-.082-.043*front*(2.691-z)*2+sin(103*z)*.003)/.012)**2)*front*exp(-((z-2.596)/.066)**2)
                fac*=1-.62*streak-.63*bump(.095-(z-2.51)*.49,2.548,.011,.059)
                y-=.006*streak
                weights.append('Head')
            pt=V((x,y,u));row.append(pt)
            c=shade(pt,max(.124,fac))
            if mode=='body':
                pooled=sat(.55*crease1+.67*chestline+.56*bag+.45*inset+.39*sterno+.26*notch2*neck)
                taut=sat(.62*weight+.29*swale+.17*rib)
                c=(c[0]*(1+.054*taut+.12*pooled),c[1]*(1+.033*taut-.209*pooled),c[2]*(1-.061*taut+.108*pooled))
            tints.append(c)
        rows.append(row)
    return ringmesh(name,rows,mat,weights,tints)
loft('Brood | torso & mobile neck',[
(.647,.038,.059,.147,0),(.675,.224,.29,.132,.02),(.75,.421,.468,.113,.023),
(.863,.512,.567,.092,.021),(.977,.578,.642,.081,.013),
(1.133,.618,.654,.067,.008),(1.273,.619,.617,.038,.001),
(1.393,.592,.557,.015,-.005),(1.521,.542,.459,.002,-.011),
(1.663,.521,.391,-.014,-.012),(1.795,.51,.354,-.022,-.006),
(1.889,.459,.313,-.024,.001),(1.969,.367,.266,-.015,.021),
(2.031,.284,.241,.012,.031),(2.112,.207,.194,.039,.038),
(2.205,.164,.161,.074,.033),(2.288,.15,.155,.105,.021),
(2.37,.135,.14,.134,.008),(2.45,.118,.132,.158,-.006),
(2.514,.119,.124,.178,-.007),(2.578,.116,.118,.191,-.005),
(2.602,.037,.033,.197,0)],64,skin,steps=4)
# The face is a single deforming surface. Its two lips border an actual hole,
# with a second set of loops turning inward to form the palate and the cheek lining.
# Edge density follows the orbit and lip line. No separate nose or forehead pieces.
head_keys=[
(2.385,.019,.028,.281,-.006),(2.394,.055,.06,.271,-.005),
(2.413,.086,.094,.262,-.006),(2.441,.109,.126,.25,-.006),
(2.47,.126,.15,.238,-.004),(2.501,.137,.171,.227,-.003),
(2.541,.143,.176,.22,-.001),(2.59,.156,.177,.214,0),
(2.624,.171,.181,.208,0),(2.672,.178,.186,.202,.001),
(2.723,.175,.189,.196,.001),(2.774,.165,.185,.19,0),
(2.809,.147,.165,.188,-.001),(2.841,.113,.126,.186,-.004),
(2.861,.065,.071,.185,-.009),(2.869,.018,.023,.184,-.011)]
def profile(z):
    i=next((j for j in range(len(head_keys)-1) if head_keys[j+1][0]>=z),len(head_keys)-2)
    t=sat((z-head_keys[i][0])/(head_keys[i+1][0]-head_keys[i][0]))
    return tuple(b+.5*t*((c-a)+t*((2*a-5*b+4*c-d)+t*(3*b-3*c+d-a))) for a,b,c,d in zip(head_keys[max(0,i-1)],head_keys[i],head_keys[i+1],head_keys[min(len(head_keys)-1,i+2)]))
def gauss(q):return exp(-(q*q))
def skull_vertex(z0,j):
    k=j-56;ak=abs(k)
    theta=k*.028 if ak<=32 else math.copysign(.896+(pi-.896)*((ak-32)/24)**1.32,k)
    front=max(0,cos(theta))
    side=-1 if k>0 else 1
    z=z0
    # A slant, a shorter right corner and a torn upper edge keep the bite asymmetric.
    t=k/20
    aperture=math.sqrt(max(0,1-t*t))
    lip_z=2.51-.0042*t+.0065*t*t+.0021*sin(7.6*t-.6)+.0014*cos(18*t)
    low=z0<=2.506
    if ak<=28:
        border=lip_z+(-1 if low else 1)*(.0178*aperture+.0019)
        z+=gauss((z0-2.509)/.053)*(border-(2.506 if low else 2.512))*(1-smooth(20,28,ak))
    _,width,depth,yc,xc=profile(z)
    x=xc-sin(theta)*width;y=yc+cos(theta)*depth
    x-=.096*(x-xc)*gauss((z-2.51)/.066)*front**4
    a=abs(x);s=side
    def tissue(px,pz,wx,wz):return gauss((a-px)/wx)*gauss((z-pz)/wz)*front
    # Asymmetric calvarium, long temple, broad thin cheekbone, sunken masseter.
    temple=tissue(.155,2.693,.023,.055)
    arch=tissue(.122,2.62+(.028*(a-.1)),.056,.025)
    hunger=tissue(.113,2.568-(a-.101)*.43,.037,.043)
    y+=.018*arch-.024*hunger-.023*temple
    x+=side*(.008*arch-.008*hunger-.005*temple)
    # Thin and distended at the jaw joint, narrowing under the chin.
    swallow=tissue(.102,2.469,.028,.037)
    y-=.008*swallow
    cord=gauss((a-.069-.72*(z-2.445))/.012)*gauss((z-2.456)/.041)*front
    y+=.009*cord
    # The rim is sculpted into the cranium. Only the wet globe and reflector are separate.
    dx=a-(.101+.0017*s)
    dz=z-(2.686-.0027*s+dx*.035*s)
    eye_field=gauss(dx/.057)*gauss(dz/.049)*front
    cavity=(dx/.034)**2+(dz/(.021+.002*s))**2
    socket=exp(-cavity*.683)*front
    rim=gauss((sqrt(cavity)-1.13)/.27)*front
    bag=gauss((dz+.035-6.1*dx*dx)/.0063)*gauss(dx/.043)*front
    under=gauss((dz+.042-6.2*dx*dx)/.0048)*gauss(dx/.040)*front
    brow=tissue(.095,2.727-.108*(a-.082),.064,.020)
    y+=(.0272+.0037*s)*brow-.012*eye_field-.024*socket+.0108*rim+.0069*bag-.0053*under
    # Very thin skin bridges the orbit. The left tear sac is swollen.
    sac=tissue(.066,2.655+.067*a,.014,.016)*(.55-.45*s)
    fault=tissue(.124,2.596-.28*(a-.101),.041,.009)*(.62+.38*s)
    y+=.0044*sac-.0047*fault+.0038*s*hunger
    x+=.0032*tissue(.093,2.529,.059,.062)
    # Sagging tear troughs and creases that converge at the outer corner.
    tear=0
    for e in (-1,1):
        d=.095+.017*e+.125*(2.681-z)+.0036*sin(89*z+e*1.67+s)
        channel=gauss((a-d)/(.0027 if e<0 else .005))*gauss((z-2.622)/.063)*front
        tear+=channel
        y-=.0025*channel
    crows=sin(588*dz+dx*122-6*s)*gauss((dx-.056)/.023)*gauss(dz/.027)*front
    y+=.0016*crows
    # Collapsed nasal bridge, narrow paired nostril slits and a recessed philtrum.
    bridge=tissue(0,2.659,.033,.067)
    hollow=tissue(.035,2.625,.018,.054)
    notch=tissue(.011,2.579,.015,.024)
    naris=gauss((a-.019-.29*(2.59-z))/.0067)*gauss((z-(2.586+.002*s))/.015)*front
    wing=gauss((a-.030-.32*(2.59-z))/.0087)*gauss((z-2.59)/.022)*front
    tip=tissue(0,2.602,.023,.024)
    y+=.014*bridge-.013*hollow+.014*tip+.008*wing-.0172*naris-.007*notch
    # Nasolabial pleats, irregular torsion in cheek tissue and upper-lip contraction.
    smile=.039+.868*(2.594-z)+.004*sin(99*z+.7*s)
    crease=gauss((a-smile)/.0064)*gauss((z-2.561)/.046)*front
    flange=gauss((a-smile-.011)/.011)*gauss((z-2.566)/.041)*front
    y+=.0067*flange-.006*crease
    pout=tissue(.021,2.508,.077,.047)
    y+=.018*pout+.0048*tissue(.012,2.556,.008,.035)
    ridge=gauss((z-lip_z-(-1 if low else 1)*(.0208*aperture+.0057))/.0071)*gauss((k/21)**3)*front if ak<25 else 0
    y+=.0055*ridge
    cheek=gauss((a-.086)/.014)*gauss((z-2.509+.003*s)/.028)*front
    y-=.013*cheek
    # Irregular sagittal ridges and shallow skin furrows across the brow.
    wrinkle=gauss((z-2.761)/.033)*gauss((a-.062)/.101)*front
    wave=sin((z+.071*x-.006*sin(a*26.2))*476+1.9*sin(39*z+s*.14))
    y+=.0023*wrinkle*wave+.0017*sin(theta*11-21*z)*gauss((z-2.683)/.12)
    x+=.0023*sin(50*z+theta*3.+1.3)*gauss((z-2.566)/.22)
    # The pinna is little more than a scarred opening in the side of the skull.
    ear=gauss((y-.170-.31*(z-2.595))/.024)*gauss((z-2.592)/.045)*smooth(.12,.155,a)
    ear_pit=gauss((y-.172)/.011)*gauss((z-2.597)/.019)*smooth(.11,.15,a)
    x+=side*(.013*ear-.016*ear_pit)
    # Jaw weights remain continuous around both lip corners and along the side hinge.
    jaw_weight=(1-smooth(2.467,2.583,z))*smooth(.118,.271,y)
    if ak<25 and not low:jaw_weight*=smooth(15,25,ak)
    if ak<=26:
        jaw_weight=jaw_weight+(float(low)-jaw_weight)*(1-smooth(17,26,ak))*(1-smooth(.062,.141,abs(z-2.503)))
    w=blend('Head','Jaw',sat(jaw_weight))
    lig=.985-.19*temple-.203*hunger-.21*swallow+.073*cord+.09*arch
    lig*=max(.065,1-.608*eye_field-.716*socket-.472*under-.16*bag-.274*tear+.042*crows)
    lig*=max(.052,1-.97*naris-.306*hollow-.514*notch-.416*crease-.133*flange-.707*cheek)
    lig*=max(.04,1-.33*ear-.675*ear_pit-.37*ridge+.123*wave*wrinkle)
    muzzle=gauss((z-2.512)/.063)*gauss((a/.074)**2)*front
    lig*=.693+.307*smooth(2.51,2.69,z)
    lig*=1-.506*muzzle
    # Narrow pale tear in the brow, irregular discoloration around the nares.
    slit=gauss((x-.071-.326*(z-2.761)-.002*sin(128*z))/.0038)*gauss((z-2.761)/.053)*front
    pock=gauss((a-.049-.41*(2.572-z)-.006*sin(197*z))/.0083)*gauss((z-2.572)/.053)*front
    y-=.0027*slit+.0034*pock
    lig*=1-.39*slit-.49*pock
    # One eye waters. A second dark arc below each cheek follows the fold.
    leak=.081+.005*math.sin(107*z)+.056*(2.665-z)
    tears=gauss((x-leak)/.0034)*gauss((z-2.624)/.052)*front
    fissure=gauss((a-.061+(.054*sin(11.5*z+1.235)))/.004)*gauss((z-2.58)/.031)*front
    lig*=1-.59*tears-.285*fissure-.29*fault-.26*sac
    # Human remnants are clearest under the eye. A single bitten cheek draws
    # down into three short scars which end above the corner of the lip.
    healed=gauss((x+.118+.288*(z-2.601))/.031)*gauss((z-2.601)/.061)*front
    rip=gauss((x+.117+.34*(z-2.6)+.0032*sin(115*z))/.004)*healed
    puck=sin((z*.89+.31*x)*529.62)*healed
    x-=.0029*healed
    y+=.00233*puck-.0061*rip
    lig*=max(.21,1-.48*rip+.129*puck)
    # Bruised violet temples, desiccated brown lips and red orbital capillaries.
    blood=sat(.65*tears+.36*fissure+.62*ridge+.57*cheek+.43*tear+.34*bag+.45*naris+.72*rim+.46*muzzle+.22*pock)
    bruise=sat(.394*healed+.76*eye_field+.44*hunger+.24*temple+.37*under+.21*swallow+.49*fault+.33*sac)
    v=V((x,y,z));raw=shade(v,max(.014,lig))
    tint=(raw[0]*(1+.17*blood-.02*bruise),raw[1]*(1-.61*blood-.23*bruise),raw[2]*(1-.44*blood+.12*bruise))
    return v,w,tint
base_z=[2.385,2.393,2.403,2.414,2.427,2.439,2.45,2.461,2.47,2.479,2.487,2.495,2.501,2.506,
        2.512,2.517,2.523,2.53,2.537,2.544,2.551,2.558,2.565,2.571,2.577,2.583,2.589,2.595,2.602,
        2.61,2.619,2.627,2.635,2.642,2.648,2.654,2.660,2.665,2.670,2.675,2.68,2.685,2.69,
        2.695,2.7,2.705,2.71,2.715,2.721,2.728,2.735,2.743,2.75,2.757,2.765,2.772,
        2.779,2.787,2.796,2.807,2.817,2.827,2.836,2.845,2.853,2.861,2.867,2.869]
n=112;skull=[];sw=[];sc=[];sf=[];mapping=[]
for i,z in enumerate(base_z):
    for j in range(n):
        pt,w,c=skull_vertex(z,j)
        skull.append(pt);sw.append(w);sc.append(c)
        mapping.append((j/n,(z-2.385)/.484))
        if i+1==len(base_z) or z==2.506 and 36<=j<76:continue
        sf.append((i*n+j,i*n+(j+1)%n,(i+1)*n+(j+1)%n,(i+1)*n+j))
sf+=[tuple(reversed(range(n))),tuple(range((len(base_z)-1)*n,len(base_z)*n))]
# Folds attach directly to the perimeter. Weights interpolate into the jaw on the
# lateral walls so the two rows stay joined at maximum gape.
below=base_z.index(2.506);above=below+1
loop=[below*n+j for j in range(36,77)]+[above*n+j for j in range(76,35,-1)]
def rim_point(t,low=False):
    q=56-20*t;i=max(36,min(75,int(q)))
    row=(below if low else above)*n
    return skull[row+i].lerp(skull[row+i+1],q-i)
src_loop=loop[:]
for row,(sx,sy,sz,color) in enumerate([
    (.982,.0014,.993,(.54,.189,.15)),(.965,-.003,.939,(.45,.125,.105)),
    (.941,-.012,1.018,(.603,.116,.089)),(.914,-.024,1.05,(.421,.092,.082)),
    (.826,-.049,1.194,(.152,.023,.022)),(.763,-.073,1.175,(.054,.007,.009)),
    (.601,-.093,1.06,(.013,.002,.003)),(.322,-.103,.33,(.005,.001,.002)),
    (.042,-.112,.079,(.003,.0004,.0009))]):
    nxt=[]
    for h,idx in enumerate(src_loop):
        p=skull[idx]
        # Let the lips turn smoothly inward. A deeper floor keeps the tongue
        # inside the arch when the mandible opens all the way.
        lower=h<=40
        t=1-(h if lower else 81-h)/20.
        depth=smooth(2,5,row)
        arch=math.sqrt(max(0,1-t*t))
        throat_z=2.51+(-.026 if lower else .021)*arch*sz
        height=2.51+(p.z-2.51)*sz
        height+=(throat_z-height)*depth
        depth_noise=.00065*sin(6*t+row*1.13)+.00034*cos(31*t-row)
        v=V((p.x*sx,p.y+sy-.016*(1-sx)+depth_noise,height))
        nxt.append(len(skull));skull.append(v)
        w=sw[idx];w=blend(w,{'Head':.5,'Jaw':.5},smooth(4,8,row)*.55)
        sw.append(w)
        dt=.84+.16*sin(h*2.72+row*1.43)
        sc.append(tuple(u*dt for u in color));mapping.append((h/len(src_loop),row/9))
    sf+=[(loop[h],loop[(h+1)%len(loop)],nxt[(h+1)%len(loop)],nxt[h]) for h in range(len(loop))]
    loop=nxt
sf.append(tuple(loop))
head_ob=mesh('Cranium | face, movable jaw and palate',skull,sf,face,sw,sc)
wet=material('Oral membrane','776760',.248)
head_ob.data.materials.append(wet)
for poly in head_ob.data.polygons:
    if any(idx>=n*len(base_z) for idx in poly.vertices):poly.material_index=1
uv=head_ob.data.uv_layers.new(name='Epidermis')
for poly in head_ob.data.polygons:
    indices=list(poly.loop_indices)
    ids=[head_ob.data.loops[h].vertex_index for h in indices]
    seam=max(mapping[x][0] for x in ids)-min(mapping[x][0] for x in ids)>.85
    for h,x in zip(indices,ids):
        tx,ty=mapping[x]
        if seam and tx<.05:tx+=1
        u=tx*.811+.113;v=ty*.477+.261
        # Blend to a planar cap to remove the spoke-shaped UV pinch at the crown.
        q=skull[x]
        blendcap=smooth(2.801,2.857,q.z)
        uv.data[h].uv=(u+(.515-.897*q.x-u)*blendcap,v+(.866-.786*(q.y-.188)-v)*blendcap)
# Embedded, individually driven eyes. The warm iris, milky reflective center
# and sclerotic hood all share one continuous surface per globe.
from mathutils.bvhtree import BVHTree
skin_tree=BVHTree.FromPolygons(skull,sf)
def skull_depth(x,z,fallback=.322):
    hit=skin_tree.ray_cast(V((x,.624,z)),V((0,-1,0)),.54)[0]
    return hit.y if hit is not None else fallback
warm=material('Hyaline cornea','ffffff',.076)
lidmat=face
eye_density=30
for s in (-1,1):
    tag=group(s)
    ex,ey,ez=pivot['Eye'+tag]
    radius=V((.0318,.0313,.0261))
    rings=[];tints=[]
    latitude=[.052,.432,.811,1.137,1.437,1.726,1.95,2.121,2.31,2.466,2.552,2.623,2.683,
              2.728,2.775,2.804,2.853,2.924,3.004,3.086,3.134]
    for k,phi in enumerate(latitude):
        row=[]
        for j in range(eye_density):
            t=j*tau/eye_density
            ridge=(.907+.043*sin(4*t+2.638*s)+.029*cos(7*t+3.5))
            ridge+=(.945-ridge)*smooth(2.855,3.052,phi)
            r=sin(phi)*(1+.032*sin(3*t+.53*s)+.019*cos(6*t+.14*s))
            rt=1+.013*sin(5*t)*smooth(2.54,2.73,phi)
            x=ex+radius.x*r*cos(t)*rt-.0014*s*smooth(2,2.92,phi)
            y=ey-radius.y*cos(phi)+.00135*smooth(2.31,2.803,phi)
            z=ez-radius.z*r*sin(t)*rt-.00081*s*smooth(2,2.92,phi)
            row.append(V((x,y,z)))
            if k<10:
                scl=.012+.009*(.5+.5*cos(t*3.+1.1))
                col=(scl,scl*.716,scl*.582)
            elif k<14:
                level=[.022,.063,.121,.187][k-10]*ridge
                col=(level*.91,level,level*.818)
            else:
                level=[.207,.412,.636,.831,.966,1.,1.][k-14]*ridge
                col=(level*.941,level,level*.885)
            tints.append(col)
        rings.append(row)
    globe=ringmesh('Iris and reflector'+tag,rings,warm,'Eye'+tag,tints)
    globe.data.materials.append(pupil)
    # The optical surface needs a regular projection at the pupil center.
    uv=globe.data.uv_layers.active
    for loop in globe.data.loops:
        point=globe.data.vertices[loop.vertex_index].co
        uv.data[loop.index].uv=(.632+(point.x-ex)*1.11,.118+(point.z-ez)*1.11)
    for poly in globe.data.polygons:
        if poly.index>=14*eye_density and poly.index!=(len(latitude)-1)*eye_density:
            poly.material_index=1
    # Lid margins wrap the sphere and taper into the actual cheek and brow.
    # The upper lid rotates in an arc around the center of the eyeball.
    for top in [False,True]:
        verts=[];colors=[];ws=[];faces=[]
        r=1 if top else -1
        count=28
        for j in range(count+1):
            t=2*j/count-1
            span=sqrt(max(0,1-t*t))
            arc=(.0157+.0022*s+.0018*sin(3*t)) if top else (.0149-.0009*s-.0026*sin(3*t))
            margin=ez+r*arc*span-.0023*s*t-.0015
            for k,(q,bank,wt) in enumerate([(0,.00051,1),(.079,.0015,.987),(.174,.0011,.859),(.33,.00064,.634),(.595,.00024,.304),(.811,.0001,.12),(1,-.0031,0)]):
                x=ex+t*(.0329+.004*q)
                z=margin+q*r*(.0194*span+.0033)
                px=skull_depth(x,z)
                shell=1-((x-ex)/radius.x)**2-((z-ez)/radius.z)**2
                orbital=ey+sqrt(max(0,shell))*(radius.y+.0025)
                if shell<0:orbital-=.023*min(1,-shell*3)
                y=max(px-.001,orbital)+bank
                bury=max(smooth(.374,.881,q),smooth(.783,.995,abs(t)))
                y+=(px-.0064-y)*bury
                v=V((x,y,z))
                verts.append(v)
                w=wt*(1-smooth(.648,.984,abs(t))) if top else 0
                ws.append(blend('Head','Blink'+tag,w))
                f=(.102+.282*q+.028*sin(10*t))*(.58+.42*span)
                colors.append((f*(1.14+.27*(1-q)),f*(.481+.261*q),f*(.439+.318*q)))
        for j in range(count):
            for k in range(6):
                h=j*7+k; ids=(h,h+7,h+8,h+1)
                faces.append(ids[::-1] if top else ids)
        lid=mesh(('Upper lid' if top else 'Under-eye crease')+tag,verts,faces,lidmat,ws,colors)
        uv=lid.data.uv_layers.new(name='Epidermis')
        for poly in lid.data.polygons:
            for i in poly.loop_indices:
                v=verts[lid.data.loops[i].vertex_index]
                uv.data[i].uv=(.518-.811*v.x/.553,.261+.477*(v.z-2.385)/.484)

# Each tooth is an irregular flattened crown grown into a separate socket. The
# lower set is narrower and set farther back. Shape follows the actual lip path.
for lower in [0,1]:
    b='Jaw' if lower else 'Head'
    sign=-1 if lower else 1
    tissue=[]
    for j in range(21):
        t=j/10-1
        pt=rim_point(t*.968,lower)
        pt.y-=.0201+.0068*t*t
        pt.z+=.0037*sign
        tissue.append(pt)
    path('Receding gum',tissue,[.0076+.0033*sin(j*pi/20) for j in range(21)],gum,b,8,1,True)
    count=12 if lower else 13
    for i in range(count):
        t=(i/(count-1)*2-1)*.877
        if (lower,i) in [(0,10),(1,3)]:continue
        p=rim_point(t,lower)
        p.y-=.0202+.0035*lower+.0054*t*t
        p.z+=sign*.0021
        length=(.0155+.0059*rng.random())*(1-.46*t*t)
        if i in (1,7,11):length*=.713
        if i==4 and not lower:length*=1.245
        if lower and i in (7,9):length*=1.115
        lean=rng.uniform(-.004,.004)
        radius=(.00542+rng.uniform(-.0015,.0011))*(1-.33*t*t)
        dirs=V((lean,.0031+rng.uniform(-.002,.002),-sign*length))
        rs=[];tints=[]
        fracture=(i*7+lower)%4
        taper=(.51,.721,.406,.646)[fracture]
        for line,(k,width) in enumerate([(-.29,.57),(.094,.93),(.41,1.04),(.73,.932),(.912,.864),(1,taper)]):
            center=p+dirs*k;center.y-=.003*max(0,1-2.7*k)
            row=[]
            for j in range(8):
                a=2*pi*j/8
                jagged=rng.uniform(-.00099,.00083) if line>=4 else 0
                if line>=4:jagged+=sign*.0026*gauss((j-(2+fracture))/.73)*float(fracture!=3)
                x=math.copysign(abs(cos(a))**.6,cos(a))
                y=math.copysign(abs(sin(a))**.77,sin(a))
                point=center+V((radius*x*width,radius*y*width*.716-.22*t*radius*x,jagged))
                row.append(point)
                w=.196+.463*sat(k)+.087*rng.random()
                stain=.41*gauss((i-2.6)/1.1)+.313*gauss((i-8.9)/.77)+.241*gauss((j-1)/.81)*gauss((k-.34)/.31)
                w*=1-stain*(1.0-.53*sat(k))
                tints.append((w,w*(.692+.224*sat(k)-.15*stain),w*(.537+.31*sat(k)-.222*stain)))
            if not lower:
                row.reverse();tints[-8:]=reversed(tints[-8:])
            rs.append(row)
        ringmesh('Crooked enamel',rs,ivory,b,tints)
for s in [-1,1]:
    for loc in [.688,.816] if s<0 else [.764]:
        t=loc*s
        a=rim_point(t);b=rim_point(t,True)
        a.y-=.006;b.y-=.008
        if loc>.79:
            # A torn strand stays with the moving jaw.
            path('Saliva bead',[b,b+V((.0003,-.001,-.004)),b+V((.0001,-.002,-.009)),b+V((.00014,-.0022,-.011))],[.00119,.00051,.00136,.0007],saliva,'Jaw',6,2)
        else:
            path('Saliva thread',[a,a.lerp(b,.3)+V((-.0011*s,-.005,-.002)),a.lerp(b,.74)+V((.0012,-.003,-.0017)),b],[.00129,.00032,.00028,.00131],saliva,lambda t,p:blend('Head','Jaw',t),6,2)
# The tongue rests well inside the lower dental arch.
tongue_verts=[];tongue_color=[]
for j in range(16):
    t=j/15; phi=.048+(pi-.093)*t
    row=[]
    for i in range(24):
        theta=i*tau/24
        width=sin(phi)**.61
        x=.0007+.044*cos(theta)*width+.0021*sin(2.8*phi+.74)
        y=.34-.0499*cos(phi)+.0006*cos(7*theta)*width-.041*(x+.005)
        z=2.464+.027*smooth(.316,.931,t)-.0147*sin(theta)*width-.00235*gauss((x+.003)/.0031)
        z+=.00081*sin(t*46.2+x*61)*sin(phi)-.0017*cos(232*x)*sin(4.38*phi)
        row.append(V((x,y,z)))
        f=(.132+.32*sin(phi)+.055*sin(8*theta+phi))*(.048+.952*smooth(.42,.89,t))
        tongue_color.append((f,f*(.731+.1*sin(4*theta)),f*.763))
    tongue_verts.append(row)
ringmesh('Tethered tongue',tongue_verts,tongue,'Jaw',tongue_color)

for s in [-1,1]:
    side=group(s)
    def curve(keys):
        def weights(t,p):
            w=keys[0][0]+side
            for bone,a,b in keys[1:]:
                w=blend(w,bone+side,smooth(a,b,t))
            return w
        return weights
    armjoint=curve([('Arm',0,0),('Elbow',.372,.516),('Wrist',.755,.881),('Digits',.947,1)])
    def armw(t,p):return blend('Chest',armjoint(t,p),smooth(.041,.213,t))
    ar=[(.264,-.043,1.865,.091),(.421,-.005,1.798,.127),(.539,-.02,1.725,.117),(.628,-.068,1.553,.092),(.693,-.083,1.382,.081),(.737,-.086,1.242,.078),(.766,-.064,1.163,.091),(.804,.006,1.008,.073),(.835,.075,.812,.057),(.859,.119,.667,.046),(.87,.165,.571,.065),(.867,.204,.485,.066),(.868,.221,.448,.038)]
    path('Upper limb'+side,[(s*x,y,z) for x,y,z,r in ar],[r for x,y,z,r in ar],skin,armw,18,3,True,1.024)
    for j in range(4):
        f=(j-1.5);x=.871+f*.033;z=.49+abs(f)*.008;y=.209+f*.024
        length=[.237,.275,.251,.199][j]
        # Unequal metacarpal heads branch from beneath the palm. Each thin
        # shaft flares at its own set of joints, then curls into dark horn.
        shift=(j-1.15)*.0029+.0021*s
        pts=[(s*(.87+.69*(x-.87)),y-.008,z+.065),(s*x,y+.006,z+.011),
            (s*(x+.007*f),y+.021,z-.032),
            (s*(x+.012*f+.002),y+.026+shift,z-length*.361),
            (s*(x+.014*f+.003),y+.037+shift,z-length*.452),
            (s*(x+.022*f-.006),y+.057,z-length*.663),
            (s*(x+.027*f-.016),y+.074+shift,z-length*.781),
            (s*(x+.028*f-.024),y+.087,z-length*.874),
            (s*(x+.031*f-.038),y+.115,z-length)]
        finger=('Hook' if j==0 else 'Spur' if j==3 else 'Digits')+side
        def finger_w(t,p):
            palm=blend('Wrist'+side,'Digits'+side,smooth(0,.203,t))
            if j==1:return blend(palm,'Hook'+side,.214*smooth(.13,.62,t))
            if j==2:return blend(palm,'Spur'+side,.187*smooth(.11,.57,t))
            return blend(palm,finger,smooth(.099,.486,t))
        path('Digit'+side,pts,[.016,.024,.022,.0159,.0192,.0126,.0146,.0106,.0087],face,finger_w,8,1,True)
        p=V(pts[-1]);path('Claw'+side,[V(pts[-2]).lerp(p,.317),p,p+V((-.012*s,.031,-.015))],[.0102,.0091,.0005],nail,lambda t,p:finger_w(1,p),7,2)
    path('Thumb'+side,[(s*.854,.143,.581),(s*.81,.167,.549),(s*.778,.198,.511),(s*.767,.23,.484),(s*.747,.273,.448),(s*.741,.285,.421)],[.036,.033,.024,.018,.011,.004],face,'Wrist'+side,9,3,True)
    legw=curve([('Femur',0,0),('Knee',.345,.53),('Ankle',.77,.91),('Toes',.975,1)])
    ar=[(.282,-.063,1.193,.225),(.282,-.08,1.048,.227),(.321,-.004,.893,.198),(.346,.049,.738,.13),(.365,.068,.604,.095),(.365,.05,.545,.076),(.352,-.03,.455,.081),(.348,-.094,.309,.057),(.35,-.122,.151,.052),(.36,-.060,.091,.068),(.37,.098,.067,.064)]
    path('Haunch'+side,[(s*x,y,z) for x,y,z,r in ar],[r for x,y,z,r in ar],skin,legw,18,3,True,1.02)

    for j in (-1,0,1):
        tip=.289-.051*abs(j)
        pts=[(s*.36,.004,.072),(s*(.366+j*.045),.088,.058),(s*(.379+j*.081),.19,.047),(s*(.381+j*.093),tip,.032)]
        path('Toe'+side,pts,[.042,.039,.032,.014],face,'Toes'+side,9,3,True)
        p=V(pts[-1]);path('Spur'+side,[V(pts[-2]).lerp(p,.65),p,p+V((j*.016*s,.051,-.02))],[.02,.014,.001],nail,'Toes'+side,8,2)
out=pathlib.Path(lab) if lab else root.parent/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Art'
# Bake short-range geometric occlusion into the existing vertex channel.
# Radial kernel only, with a shorter radius around moving teeth and joints so
# shadow shapes stay attached under the procedural animation on Quest.
from mathutils.bvhtree import BVHTree
def shade_cavities():
    objects=[a for a in bpy.context.scene.objects if a.type=='MESH' and not a.get('noexport')]
    points=[];faces=[]
    for o in objects:
        data=o.data;offset=len(points)
        data.calc_loop_triangles()
        points.extend([v.co.copy() for v in data.vertices])
        faces.extend([tuple(j+offset for j in tri.vertices) for tri in data.loop_triangles])
    tree=BVHTree.FromPolygons(points,faces,all_triangles=True)
    rays=[]
    for i in range(19):
        phi=i*2.39996323
        z=(i+.51)/19
        r=sqrt(1-z*z)
        rays.append(V((cos(phi)*r,sin(phi)*r,z)))
    zenith=V((0,0,1))
    for o in objects:
        if o.name.startswith(('Tapetum','Iris','Catchlight','Saliva','Black sclera')):continue
        data=o.data
        layer=data.color_attributes.get('Tint')
        if layer is None:
            layer=data.color_attributes.new(name='Tint',type='FLOAT_COLOR',domain='POINT')
            for shade_data in layer.data:shade_data.color=(1,1,1,1)
        head=o.name.startswith('Cranium')
        hard=o.name.startswith(('Crooked','Tethered'))
        radius=.024 if hard else .054 if head else .139
        strength=.57 if hard else .772 if head else .671
        for i,v in enumerate(data.vertices):
            n=v.normal
            if n.length<.1:continue
            q=zenith.rotation_difference(n)
            offset=v.co+n*.00058
            total=0
            for source in rays:
                hit=tree.ray_cast(offset,q@source,radius)[3]
                if hit is not None:
                    total+=(1-hit/radius)**.77
            occlusion=min(1,1.26*total/len(rays))
            if o.name.startswith(('Upper limb','Brood |')):
                shoulder=smooth(1.614,1.802,v.co.z)*smooth(.31,.467,abs(v.co.x))
                occlusion*=1-.52*shoulder
            a=max(.158,1-strength*occlusion)
            prev=layer.data[i].color
            layer.data[i].color=(prev[0]*a,prev[1]*a**1.055,prev[2]*a**1.014,1)
shade_cavities()

def blend_shoulders():
    # Relax the shading discontinuity at the sliding deltoid. The nape's
    # normals stay untouched and the axillary hollow retains its dark fold.
    items=[bpy.data.objects[k].data for k in ('Brood | torso & mobile neck','Upper limb.L','Upper limb.R')]
    trees=[BVHTree.FromPolygons([v.co for v in data.vertices],[tuple(f.vertices) for f in data.polygons]) for data in items]
    for slot,data in enumerate(items):
        normals=[]
        for v in data.vertices:
            n=v.normal
            if v.co.z>1.61 and abs(v.co.x)>.285:
                other=0 if slot else (1 if v.co.x<0 else 2)
                p,m,_,d=trees[other].find_nearest(v.co)
                strength=.482*(1-smooth(.011,.087,d))*smooth(1.604,1.803,v.co.z)*smooth(-.62,.155,n.dot(m))
                n=n.lerp(m,strength).normalized()
            normals.append(n)
        data.normals_split_custom_set_from_vertices(normals)
blend_shoulders()

export(out/'Specimen.bytes',pivot,bones)
arm=bpy.data.armatures.new('3199 | deformation')
rig=bpy.data.objects.new('3199 reference rig',arm);bpy.context.collection.objects.link(rig)
bpy.context.view_layer.objects.active=rig;rig.select_set(True);bpy.ops.object.mode_set(mode='EDIT')
for b in bones:
    eb=arm.edit_bones.new(b);eb.head=bp[b]
    child=next((k for k in bones if parents.get(k)==b),None)
    eb.tail=bp[child] if child else bp[b]+V((0,.1,0))
    if b in parents:eb.parent=arm.edit_bones[parents[b]]
bpy.ops.object.mode_set(mode='OBJECT')
for item in list(scene.objects):
    if item.type=='MESH':
        mod=item.modifiers.new('Deform','ARMATURE');mod.object=rig
bpy.ops.wm.save_as_mainfile(filepath=str((out if lab else root)/'Specimen3199.blend'),compress=True)


# Emit a matching low-detail skin after saving, leaving all source relief intact.
for ob in scene.objects:
    if ob.type!='MESH':continue
    if ob.name.startswith(('Saliva thread','Catchlight','Patella','Tethered tongue')):
        ob['noexport']=True;continue
    if len(ob.data.polygons)<18:continue
    red=ob.modifiers.new("Distance skin",'DECIMATE')
    red.ratio=.49 if ob.name.startswith(('Tapetum','Iris')) else .138 if ob.name.startswith('Cranium') else .256 if ob.name.startswith(('Upper limb','Haunch','Digit')) else .194
bpy.context.view_layer.update()
export(out/'WorldSpecimen.bytes',pivot,bones)
