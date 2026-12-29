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
skin=material('Dermis | cold','aca698',.48)
face=material('Dermis | cyanosis','827967',.46)
plum=material('Subdermal fold','7b5350',.46)
tendon=material('Tendon','c4ae9d',.39)
crease=material('Dark crease','614546',.42)
sore=material('Orbital rim','583537',.36)
black=material('Recess','1c1114',.44)
lip=material('Lip','433134',.40)
gum=material('Gum','63272a',.27)
tongue=material('Glossa','884340',.28)
ivory=material('Enamel','908269',.38)
nail=material('Keratin','594843',.39)
sclera=material('Exposed vitreous','403839',.25)
pupil=material('Reflector','f5ffff',.12,True)
eye=material('Black vitreous','171619',.13)
pivot={'Skin':(0,0,0),'Hips':(0,-.082,1.06),'Spine':(0,-.075,1.37),'Chest':(0,-.046,1.74),'Throat':(0,.04,2.02),'Nape':(0,.132,2.295),'Head':(0,.188,2.475),'Jaw':(0,.264,2.54),'Gullet':(0,.403,1.294)}
parents={'Spine':'Hips','Chest':'Spine','Throat':'Chest','Nape':'Throat','Head':'Nape','Jaw':'Head','Gullet':'Spine'}
def group(s):return '.L' if s<0 else '.R'
for s in (-1,1):
    suffix=group(s)
    pivot['Eye'+suffix]=(s*.097,.36,2.691)
    parents['Eye'+suffix]='Head'
    defs=[('Arm','Chest',(.484,.031,1.86)),('Elbow','Arm',(.737,-.086,1.242)),('Wrist','Elbow',(.859,.119,.667)),('Digits','Wrist',(.87,.212,.473)),('Femur','Hips',(.298,-.058,1.095)),('Knee','Femur',(.365,.068,.604)),('Ankle','Knee',(.35,-.122,.151)),('Toes','Ankle',(.37,.086,.058))]
    for name,parent,(x,y,z) in defs:
        pivot[name+suffix]=(s*x,y,z);parents[name+suffix]=parent if parent in ['Chest','Hips'] else parent+suffix
bp={k:V(v) for k,v in pivot.items()};bones=list(pivot.keys())[1:]
def shade(p,f=1.):
    q=V(p);a=noise.noise(q*4.9,noise_basis='PERLIN_ORIGINAL')
    b=noise.noise(q*18.5,noise_basis='PERLIN_ORIGINAL')
    c=noise.noise(q*41.3,noise_basis='PERLIN_ORIGINAL')
    d=.724+.42*a+.55*b+.425*c
    return (max(.12,(d+.065*b)*f),max(.06,(d-.14*abs(a)-.18*abs(b))*f),max(.07,(d-.06*a-.12*abs(c))*f))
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
    for poly in obj.data.polygons:
        seam=poly.index < (m-1)*n and poly.index%n==n-1
        for h in poly.loop_indices:
            v=obj.data.loops[h].vertex_index
            j=v%n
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
            row.append(coord)
            weights.append(bone(i/(len(seq)-1),coord) if callable(bone) else bone)
            if paint:
                factor=.82+.15*(coord.z-p.z)/max(.01,r)
                if name.startswith('Upper limb'):factor*=.681+.319*smooth(0,.276,i/(len(seq)-1))
                tint.append(shade(coord,factor))
        rows.append(row)
    return ringmesh(name,rows,mat,weights,tint or None)
def body_weights(z,y,x):
    w='Hips'
    for a,b,key in [(1.07,1.56,'Spine'),(1.48,1.93,'Chest'),(1.996,2.156,'Throat'),(2.14,2.37,'Nape'),(2.40,2.545,'Head')]:
        w=blend(w,key,smooth(a,b,z))
    w=blend(w,'Gullet',smooth(.135,.6,y)*smooth(.72,1.0,z)*(1-smooth(1.51,1.8,z))*.78)
    if z<1.2:w=blend(w,'Femur'+group(x),smooth(.12,.32,abs(x))*(1-smooth(.76,1.15,z))*.68)
    return w
def loft(name,levels,n,mat,mode='body',steps=2):
    rows=[];weights=[];tints=[]
    for z,w,d,cy,cx in interp(levels,steps):
        row=[]
        for i in range(n):
            a=i*tau/n
            x=cx+cos(a)*w
            y=cy+sin(a)*d
            front=max(0,sin(a));u=z
            fac=1
            if mode=='body':
                collar=exp(-((z-1.913+abs(x)*.14)/.043)**2)
                y+=.038*collar*front-.015*exp(-((z-1.88+abs(x)*.13)/.028)**2)*front
                y+=.009*sin((z+x*.16)*131)*front*exp(-((z-2.25)/.29)**2)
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
                fac*=1-.19*front*exp(-((z-2.253)/.256)**2)*(.5+.5*sin((z+x*.16)*131-1.13))
                droop=exp(-((z-.87)/.176)**2)*front
                x+=.017*math.cos(11*a+.4)*droop
                u+=.063*math.sin(8*a+.84)*droop
                y+=.019*math.cos(9*a+z*5)*droop
                fac*=1-.26*droop*(1+math.sin(8*a+.84))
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
            pt=V((x,y,u));row.append(pt);tints.append(shade(pt,max(.15,fac)))
        rows.append(row)
    return ringmesh(name,rows,mat,weights,tints)
loft('Brood | torso & mobile neck',[
(.651,.039,.042,.12,0),(.674,.265,.296,.121,.01),(.777,.473,.495,.085,0),(.976,.574,.597,.054,.009),
(1.174,.632,.621,.058,.016),(1.351,.638,.575,.028,.006),(1.542,.588,.481,.012,-.007),(1.704,.577,.441,-.012,-.005),
(1.828,.54,.385,-.025,0),(1.93,.432,.331,-.023,.011),(2.017,.31,.277,.002,.026),(2.109,.212,.202,.033,.032),
(2.205,.178,.171,.068,.028),(2.288,.162,.17,.105,.016),(2.37,.158,.156,.147,0),(2.45,.145,.147,.17,-.009),
(2.525,.148,.139,.194,-.006),(2.585,.118,.104,.207,0),(2.61,.035,.03,.206,0)],56,skin,steps=4)
loft('Cranium | collapsed midface',[(2.455,.065,.065,.244,0),(2.481,.108,.093,.233,0),(2.53,.135,.131,.232,0),
(2.565,.156,.151,.232,0),(2.603,.178,.166,.228,0),(2.652,.184,.178,.22,0),(2.707,.184,.192,.21,0),(2.761,.176,.185,.206,0),
(2.804,.156,.161,.2,0),(2.837,.122,.127,.198,0),(2.858,.073,.078,.202,0),(2.866,.015,.017,.201,0)],58,face,'face',5)
for s in (-1,1):
    side=group(s)
    orb('Ear cartilage'+side,(s*.176,.205,2.594),(.03,.038,.05),plum,'Head',12,7,(.28,0,0))
    orb('Ear recess'+side,(s*.197,.215,2.6),(.011,.022,.031),black,'Head',10,6)
    orb('Eye fossa'+side,(s*.097,.336,2.69),(.056,.032,.047),sore,'Head',18,10)
    orb('Eye cavity'+side,(s*.097,.347,2.685),(.046,.034,.040),black,'Head',16,10)
    orb('Eye globe'+side,(s*.097,.366,2.691),(.030,.022,.032),eye,'Eye'+side,16,11)
    orb('Pearl'+side,(s*.097,.386,2.692),(.014,.006,.016),sclera,'Eye'+side,14,9)
    orb('Tapetum'+side,(s*.097,.391,2.692),(.0107,.0045,.0119),pupil,'Eye'+side,12,8)
    for j in range(3):
        pts=[]
        for i in range(9):
            a=.15+2.84*i/8
            pts.append((s*(.096+(.048+j*.003)*cos(a)),.368-.032*cos(a)-.003*j,2.69+(-1 if j!=1 else 1)*(.03+.0035*j)*sin(a)))
        path('Lid fold',pts,[.001,.004,.005,.007,.006,.006,.005,.003,.001],crease if j<2 else lip,'Head',7,1,True)
    orb('Nare'+side,(s*.022,.411,2.596),(.012,.008,.018),black,'Head',10,6,(0,-s*.3,0))
    path('Nose ridge',[(s*.031,.4,2.641),(s*.044,.405,2.591),(s*.032,.402,2.566)],[.006,.013,.005],face,'Head',8,3,True)
    # Short darkened lip folds, fused to the muzzle as it opens.
    path('Corner',[(s*.052,.398,2.541),(s*.082,.373,2.53),(s*.093,.351,2.514),(s*.093,.342,2.494)],[.003,.007,.008,.001],crease,lambda t,p:blend('Head','Jaw',smooth(.43,.775,t)),7,3,True)
    path('Lateral saliva filament',[(s*.068,.383,2.532),(s*.076,.391,2.517),(s*.077,.394,2.49),(s*.073,.383,2.477)],[.0024,.0013,.0014,.003],tendon,lambda t,p:blend('Head','Jaw',smooth(0.,1.,t)),5,2)
    path('Masseter',[(s*.128,.233,2.59),(s*.14,.285,2.521),(s*.1,.321,2.45),(s*.035,.35,2.414)],[.034,.035,.04,.021],face,lambda t,p:blend('Head','Jaw',smooth(.13,.7,t)),10,3,True)

orb('Lower jaw',(0,.303,2.447),(.108,.096,.074),face,'Jaw',20,11,paint=True)
orb('Mouth',(0,.365,2.513),(.09,.049,.048),black,'Head',22,12)
orb('Maw',(0,.344,2.505),(.093,.059,.069),black,'Jaw',16,10)
orb('Tongue',(0,.375,2.472),(.078,.04,.019),tongue,'Jaw',14,7)
for lower in [0,1]:
    b='Jaw' if lower else 'Head'
    sign=-1 if lower else 1
    for k in range(2):
        pts=[]
        for i in range(17):
            t=i/8-1
            pts.append((.089*t,.416-.057*(t**2)+k*.002,2.51+sign*(.033+.012*k)*(1-t*t)+.021*t*t+.003*sin(13*t)))
        path('Gingiva' if not k else 'Vermilion',pts,[.002+.007*sin(i*pi/16) for i in range(17)],gum if not k else lip,b,8)
    for i in range(13):
        t=i/6-1;x=.081*t
        top=2.51+sign*.031*(1-t*t)+.021*t*t+.003*sin(13*t)
        y=.421-.051*(t*t)+rng.uniform(-.002,.002)-.006*lower
        length=(.018+.014*rng.random())*(1-.52*t*t)
        w=.00624+rng.random()*.0015
        path('Broken incisor',[(x,y,top+sign*.007),(x+.001,y+.003,top-sign*.006),(x+rng.uniform(-.004,.004),y+.004,top-sign*length)],[w*.83,w,w*.64],ivory,b,7)
for s in [-1,1]:
    for j in range(3):
        pts=[(s*(.113+.014*j),.25+.018*j,2.497),(s*(.111+.009*j),.235-.012*j,2.372),(s*(.083+.019*j),.202-.008*j,2.237),(s*(.118+.026*j),.185-.025*j,2.112),(s*(.245+.033*j),.188-.028*j,1.974)]
        path('Neck cord',pts,[.006,.012,.014,.021,.003],tendon if j==0 else face,lambda t,p:body_weights(p.z,p.y,p.x),7,3,True)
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
    ar=[(.264,-.043,1.865,.091),(.453,.004,1.789,.151),(.557,-.028,1.708,.143),(.628,-.064,1.553,.108),(.693,-.083,1.382,.101),(.737,-.086,1.242,.091),(.766,-.064,1.163,.104),(.804,.006,1.008,.096),(.835,.075,.812,.068),(.859,.119,.667,.052),(.87,.165,.571,.077),(.867,.205,.485,.066),(.868,.218,.451,.027)]
    path('Upper limb'+side,[(s*x,y,z) for x,y,z,r in ar],[r for x,y,z,r in ar],skin,armw,20,3,True,1.18)
    for j in range(4):
        f=(j-1.5);x=.871+f*.033;z=.49+abs(f)*.008;y=.209+f*.024
        length=[.237,.275,.251,.199][j]
        pts=[(s*x,y,z+.046),(s*x,y+.02,z),(s*(x+.014*f),y+.037,z-length*.47),(s*(x+.027*f-.017),y+.071,z-length*.8),(s*(x+.031*f-.038),y+.115,z-length)]
        path('Digit'+side,pts,[.021,.026,.019,.015,.008],face,'Digits'+side,8,2,True)
        p=V(pts[-1]);path('Claw'+side,[V(pts[-2]).lerp(p,.63),p,p+V((-.012*s,.031,-.015))],[.012,.009,.0005],nail,'Digits'+side,7,2)
    path('Thumb'+side,[(s*.821,.153,.605),(s*.779,.177,.533),(s*.74,.242,.488),(s*.726,.30,.44)],[.036,.031,.021,.003],face,'Wrist'+side,9,3,True)
    legw=curve([('Femur',0,0),('Knee',.345,.53),('Ankle',.77,.91),('Toes',.975,1)])
    ar=[(.282,-.063,1.193,.225),(.282,-.08,1.048,.227),(.321,-.004,.893,.198),(.346,.049,.738,.144),(.365,.068,.604,.103),(.365,.05,.545,.096),(.352,-.03,.455,.108),(.348,-.094,.309,.074),(.35,-.122,.151,.063),(.36,-.071,.096,.079),(.37,.07,.069,.068)]
    path('Haunch'+side,[(s*x,y,z) for x,y,z,r in ar],[r for x,y,z,r in ar],skin,legw,18,3,True,1.02)
    orb('Patella'+side,(s*.365,.141,.61),(.076,.045,.092),face,'Knee'+side,14,7,paint=True)
    for j in (-1,0,1):
        tip=.321-.045*abs(j)
        pts=[(s*.36,.004,.072),(s*(.366+j*.045),.088,.058),(s*(.379+j*.081),.19,.048),(s*(.381+j*.121),tip,.033)]
        path('Toe'+side,pts,[.04,.046,.041,.02],face,'Toes'+side,9,3,True)
        p=V(pts[-1]);path('Spur'+side,[V(pts[-2]).lerp(p,.65),p,p+V((j*.016*s,.051,-.02))],[.029,.02,.002],nail,'Toes'+side,8,2)
out=root.parent/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Art'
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
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Specimen3199.blend'),compress=True)

