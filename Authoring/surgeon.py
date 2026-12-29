"""Low Water / SCP-098. Authoring uses metres and +Y forward. Hollow Acre exports +Z forward.
Run this in Blender with --background --factory-startup --python surgeon.py.
The high-detail editable mesh keeps each shell plate separate and exposes the leg,
jaw, eye and chela pivots used by the sampled procedural performance in the game.
"""
import bpy,os,sys,math,pathlib,random
from math import sin,cos,sqrt,pi,exp
from mathutils import Vector as V, Matrix, Euler
src=pathlib.Path(os.environ.get('ACRE_SURGEON_AUTHOR',pathlib.Path(__file__).resolve().parent))
out=pathlib.Path(os.environ.get('ACRE_SURGEON_OUT',src.parent/'HollowAcre/Assets/HollowAcre/Resources/Art'))
out.mkdir(exist_ok=True,parents=True)
sys.path.insert(0,str(src))
from acre_mesh import export
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
scene.render.fps=60
scene.frame_end=150
scene.frame_set(1)
bpy.context.preferences.filepaths.save_version=0
bpy.context.preferences.filepaths.use_file_compression=True
TAU=2*pi
rng=random.Random(98098)
up=V((0,0,1))
X=V((1,0,0))
Y=V((0,1,0))
pivot={'Skin':(0,0,0),'Shell':(0,0,.323)}
parent={}
def bone(key,p,par='Shell'):
    assert key not in pivot
    pivot[key]=tuple(p)
    parent[key]=par
    return key

def m(name,c,rough,reflex=False):
    col=[((int(c[i:i+2],16)/255+.055)/1.055)**2.4 for i in (0,2,4)]
    mat=bpy.data.materials.new(name)
    mat.diffuse_color=(*col,1)
    mat.roughness=rough
    if reflex:mat['glow']=1
    mat.use_nodes=True
    bs=mat.node_tree.nodes.get('Principled BSDF')
    bs.inputs['Base Color'].default_value=mat.diffuse_color
    bs.inputs['Roughness'].default_value=rough
    a=mat.node_tree.nodes.new('ShaderNodeVertexColor')
    a.layer_name='Tint';a.location=(-490,48)
    blend=mat.node_tree.nodes.new('ShaderNodeMixRGB')
    blend.blend_type='MULTIPLY';blend.inputs[0].default_value=1;blend.inputs[1].default_value=mat.diffuse_color;blend.location=(-276,112)
    mat.node_tree.links.new(a.outputs[0],blend.inputs[2])
    mat.node_tree.links.new(blend.outputs[0],bs.inputs['Base Color'])
    return mat
shell=m('Dorsal shield • umber','714736',.30)
margin=m('Russet rim','8c5939',.28)
dark=m('Burnished scutes','462c28',.275)
ridge=m('Plate ridge','b78150',.345)
sut=m('Folded joint membrane','452d2e',.56)
fleck=m('Encrustation','dfbd85',.616)
wet=m('Operculum','97745d',.425)
under=m('Sternal plate','ba8363',.402)
mouth=m('Palps','95372d',.336)
red=m('Mouth recess','421c1f',.28)
black=m('Carbonized tip','201819',.168)
bone_white=m('Cutter • worn bone','d8c2a0',.278)
shard=m('Edge • polished','e0bea1',.221)
darkedge=m('Blade • ferric stain','7a493a',.224)
eye=m('Eye • vitreous','191317',.078)
reflector=m('Eye • pinlight','fbb967',.1,True)
teal=m('Mineral deposits','708376',.447)
def obj(name,verts,faces,material,bind,values=None,indices=None,flat=False):
    me=bpy.data.meshes.new(name)
    me.from_pydata(verts,[],faces)
    me.update(calc_edges=True)
    ob=bpy.data.objects.new(name,me)
    scene.collection.objects.link(ob)
    ob['part']='Skin'
    g=ob.vertex_groups.new(name=bind)
    g.add(list(range(len(verts))),1,'REPLACE')
    for ma in (material if type(material)==list else [material]):me.materials.append(ma)
    for f in me.polygons:
        f.use_smooth=not flat
        if indices is not None:f.material_index=indices[f.index]
    paint=me.color_attributes.new(name='Tint',type='FLOAT_COLOR',domain='POINT')
    for i,co in enumerate(verts):
        v=values[i] if values is not None else 1.
        if type(v) in [int,float]:v=(v,v,v)
        paint.data[i].color=tuple(v)+(1.,)
    return ob

def modulate(co,mag=1.,salt=0.):
    x,y,z=co
    br=.81+.155*sin(37*x+11*z+6*sin(14*y))+ .09*cos(53*y+8*x-13*z)+.12*sin(68*x-23*z+114*y)
    speck=.132*sin(286*x+29*z)*cos(351*y+x*347)+.09*cos(273*z+x*915)
    b=mag*max(.185,br+speck)
    return b,b*(.921+.12*sin(15*x+74*y)+salt*.04),b*(.947+.17*sin(34*x-21*y+14*z)+salt*.13)

def rings(name,rows,colors,mat,bind,ids=None,caps=True,flat=False):
    n=len(rows[0]);faces=[];idx=[];N=len(rows)
    for i in range(N-1):
        for j in range(n):
            a=i*n+j;b=i*n+((j+1)%n)
            faces.append((a,b,b+n,a+n))
            idx.append(ids(i,j) if ids else 0)
    if caps:
        faces.append(tuple(reversed(range(n))))
        faces.append(tuple(range(n*(N-1),n*N)))
        idx += [0,0]
    part=obj(name,[p for row in rows for p in row],faces,mat,bind,[p for row in colors for p in row],idx,flat)
    # Unwrap each rigid plate along its own cross-sections so shell color
    # does not streak down leg and blade sidewalls at a grazing angle.
    uv=part.data.uv_layers.new(name='Cuticle')
    row_length=[sum((ring[i]-ring[(i+1)%n]).length for i in range(n)) for ring in rows]
    width=sum(row_length)/N
    base=.103*((sum(ord(v) for v in part.name)*809)%61)
    dist=[0.]
    for i in range(1,N):
        dist.append(dist[-1]+sum((rows[i][j]-rows[i-1][j]).length for j in range(n))/n)
    for f in part.data.polygons:
        for u,k in enumerate(f.loop_indices):
            v=part.data.loops[k].vertex_index
            i,j=divmod(v,n)
            if name.startswith('Carapace') and f.index//n>=6:
                q=rows[i][j]
                st=(q.x*1.225,q.y*1.225+.19*q.z)
            elif name.startswith('Carapace'):
                if j==0 and f.index%n==n-1:j=n
                st=(j*2.081/n+.031,dist[i]*1.328+.292)
            elif f.index>=(N-1)*n:
                a=TAU*j/n;d=row_length[i]/TAU
                st=(d*cos(a)+base,d*sin(a)+dist[i])
            else:
                if j==0 and f.index%n==n-1:j=n
                st=(j/n*width*1.04+base,dist[i]*1.11+.274*base)
            uv.data[k].uv=st
    return part

def tube(name,points,radii,mat,bind='Shell',n=8,across=up,paint=1.,ids=None,flat=False):
    pts=[V(p) for p in points];rows=[];colors=[];a=V(across)
    for i,(p,r) in enumerate(zip(pts,radii)):
        axis=(pts[min(len(pts)-1,i+1)]-pts[max(0,i-1)]).normalized()
        a=a-axis*axis.dot(a)
        if a.length<.00001:a=axis.orthogonal()
        a.normalize();b=axis.cross(a)
        if not isinstance(r,tuple):r=(r,r)
        ring=[];color=[]
        for j in range(n):
            t=TAU*j/n
            co=p+a*(r[0]*cos(t))+b*(r[1]*sin(t))
            ring.append(co)
            bright=paint if isinstance(paint,(float,int)) else paint[i]
            color.append(modulate(co,bright*(.85+.13*cos(t))))
        rows.append(ring);colors.append(color)
    return rings(name,rows,colors,mat,bind,ids,flat=flat)
def orb(name,p,size,mat,bind='Shell',n=10,steps=6,rot=(0,0,0),paint=1,clean=False):
    rows=[];colors=[];p=V(p);R=Euler(rot).to_matrix()
    for i in range(steps+1):
        u=(i/steps-.5)*3.044
        ring=[];tint=[]
        for j in range(n):
            t=TAU*j/n
            co=p+R@V((size[0]*cos(u)*cos(t),size[1]*cos(u)*sin(t),size[2]*sin(u)))
            ring.append(co)
            tint.append(1. if clean else modulate(co,paint*(.77+.23*sin(u))))
        rows.append(ring);colors.append(tint)
    return rings(name,rows,colors,mat,bind)

def tip(name,origin,finish,r,mat=bone_white,bind='Shell',n=5):
    a=V(origin);b=V(finish)
    return tube(name,[a,a.lerp(b,.55),b],[r,.62*r,.00059],mat,bind,n)

def edge(t):
    # A medial notch, paired orbital ridges and serrated lateral margins.
    front=max(0,sin(t))
    radial=1-.112*front**12+.06*front**3*abs(cos(6*t))+.019*sin(12*t)-.012*sin(17*t)
    return V((.372*cos(t)*radial*(1+.14*sin(t)),.31*sin(t)*radial-.019,.343+.026*front+.009*cos(4*t)-.025*max(0,-sin(t))))
rows=[];cols=[];n=62
for i,(width,height,brightness) in enumerate([(.66,-.112,.41),(.89,-.062,.77),(.954,-.039,.30),(.988,-.027,.62),(1.022,-.019,1.13),(1.02,-.006,1.32),(.996,.002,.92),(.935,.029,.92),(.86,.054,1.05),(.744,.078,.92),(.615,.094,1.16),(.50,.112,1),(.351,.127,1.17),(.181,.135,.91),(.044,.135,.87)]):
    ring=[];color=[]
    for j in range(n):
        a=TAU*j/n;q=edge(a)
        x=q.x*width;y=q.y*width
        z=.34+(q.z-.34)*width+height
        vein=min(1,exp(-((abs(x)-(.094+.043*cos(y*17)))/.018)**2)+.58*exp(-((abs(x)-.019)/.014)**2))
        relief=sin(13*a+cos(25*y))*cos(5*a+sin(18*x))*.006+sin(37*y+2.2)*.004
        z+=(relief-.018*vein)*min(1,width*6)*max(0,.014+height)*7
        # A healed diagonal split on one branchial plate. Wear is local
        # to the plate, with a paler bead beside the recessed seam.
        furrow=y-.52*x-.096-.008*sin(x*38)
        gate=min(1,max(0,(height-.017)*24))*exp(-((x+.16)/.102)**6)
        cut=exp(-(furrow/.016)**2)*gate
        bead=exp(-((furrow-.019)/.012)**2)*gate
        co=V((x,y,z+.0032*bead-.009*cut))
        ring.append(co);color.append(modulate(co,brightness*(1-.63*vein*min(1,max(0,height)*14))*(1-.596*cut+.412*bead)))
    rows.append(ring);cols.append(color)
rings('Carapace / sculpted shield',rows,cols,[shell,margin,dark,ridge],'Shell',lambda i,j: (2 if i in [0,1,2] else 3 if i==4 else 1 if i in (3,5) else 0))
orb('Branchial cushion',(0,-.003,.29),(.331,.296,.108),sut,n=24,steps=9)
for i in range(6):
    y=-.226+.076*i
    width=.138-.014*abs(i-3)
    orb('Pleon %02d'%i,(0,y,.197+.003*abs(i-3)),(width,.062,.037),wet if i in [0,5] else under,n=12,steps=5)
for s in (-1,1):
    side='.L' if s<0 else '.R'
    for j in range(6):
        a=(.652-j*.26)
        a=a if s>0 else pi-a
        q=edge(a);d=V((s*.049,-.056,.021))
        tube('Branchial tooth'+side,[q-up*.013,q+d*.52-up*.005,q+d],[.027,.019,.00092], [margin,bone_white],'Shell',6,ids=lambda i,j:1 if i==1 else 0)
    for j in range(4):
        pts=[]
        for k in range(6):
            f=k/5
            r=.53+.36*f
            a=.29+j*.454+.141*sin(f*pi)
            a=a if s>0 else pi-a
            q=edge(a);pts.append(V((q.x*r,q.y*r,.345+(q.z-.34)*r+.174*(1-r*r)**.8-.021)))
        # Narrow raised folds follow the direction of abrasion on the plate.
        tube('Dorsal ridge'+side,pts,[.0008,.008,.011,.009,.006,.0008],dark if j in [2] else margin,n=6)
    for j in range(8):
        a=-.3+rng.random()*2.2
        a=a if s>0 else pi-a
        r=.47+.29*rng.random()
        q=edge(a)
        center=V((r*q.x,r*q.y,.34+(q.z-.34)*r+.141*(1-r*r)**.63))
        radius=rng.uniform(.005,.015)
        orb('Flake'+side,center,(radius*.68,radius,radius*.33),fleck if j in [0,1] else ridge,n=6,steps=3,rot=(0,s*.33,-.512),paint=.85)
    # Eye assembly, opposing paired maxillipeds, vibrating lateral sensory feelers.
    hinge=V((s*.155,.19,.356))
    eyeName=bone('Eye'+side,hinge)
    pupil=V((s*.196,.25,.438))
    tube('Peduncle'+side,[hinge,hinge.lerp(pupil,.42),hinge.lerp(pupil,.74),pupil],[.041,.034,.026,.039], [dark,margin,wet],eyeName,9,ids=lambda i,j:i)
    orb('Lens'+side,pupil,(.039,.042,.035),eye,eyeName,n=15,steps=9,clean=True)
    orb('Amber ring'+side,pupil+V((s*.004,.037,.008)),(.0077,.0052,.0071),reflector,eyeName,n=10,steps=4,clean=True)
    orb('Core'+side,pupil+V((s*.003,.041,.008)),(.0034,.003,.0057),black,eyeName,n=8,steps=4,clean=True)
    orb('Corneal glint'+side,pupil+V((.009,.041,.012)),(.0023,.0019,.0026),reflector,eyeName,n=6,steps=4,clean=True)
    # Paired spined orbital canopies aim light away from the vitreous.
    tube('Orbital brow'+side,[(s*.132,.223,.388),(s*.157,.221,.462),(s*.181,.225,.477),(s*.209,.224,.482),(s*.239,.234,.461),(s*.258,.181,.392)],[(.014,.028),(.012,.039),(.010,.033),(.012,.032),(.014,.027),(.009,.023)],[dark,margin],eyeName,8,Y,ids=lambda i,j:1 if j in [0,7] else 0)
    for j in range(3):
        q=V((s*(.164+.029*j),.195,.46+.011*j))
        tip('Orbital barb'+side,q-up*.023,q+V((s*.021,-.043,.038-.007*j)),.013,margin,eyeName,6)
    a0=V((s*.107,.237,.354));feel=bone('Ant'+side,a0)
    tube('Antenna'+side,[a0,(s*.114,.289,.375),(s*.139,.336,.412),(s*.241,.476,.446),(s*.249,.544,.413)],[.015,.011,.006,.0027,.0008],margin,feel,6)
    a1=V((s*.072,.231,.304));mandible=bone('Mouth'+side,a1)
    for k in range(3):
        q=V((s*(.083-.022*k),.261-.007*k,.312-.018*k))
        path=[q,V((s*(.083-.018*k),.326-.009*k,.294+.013*k)),V((s*(.066-.018*k),.36-.009*k,.281+.013*k)),V((s*(.014+.009*k),.356-.009*k,.259+.01*k))]
        tube('Maxilliped'+side,path,[.026,.022,.016,.003],[mouth,shard],mandible,7,ids=lambda i,j:1 if i==2 else 0)
    for j in range(5):
        xx=.078-.017*j
        tip('Jaw spur'+side,(s*xx,.297,.355),(s*(xx-.013),.329+rng.uniform(-.01,.009),.323+rng.uniform(-.016,.018)),.011,wet if j%2 else bone_white,mandible,6)
    for j in range(4):
        xx=.079-.017*j
        tip('Recurved spur'+side,(s*xx,.301,.249),(s*(xx-.009),.34-rng.uniform(0,.009),.286+rng.uniform(-.01,.01)),.009,darkedge,mandible,5)
    tube('Feeding palp'+side,[(s*.101,.213,.292),(s*.12,.274,.269),(s*.109,.324,.259),(s*.084,.38,.219),(s*.044,.384,.182),(s*.027,.374,.206)],[(.018,.031),(.028,.031),(.019,.019),(.012,.013),(.011,.01),(.001,.002)],[darkedge,black,ridge],mandible,8,ids=lambda i,j:1 if i>2 else 2 if i==2 else 0)
    for j in range(5):
        q=V((s*.104,.269,.27)).lerp(V((s*.05,.383,.193)),j/5)
        tip('Bristle'+side,q,q+V((-s*.018,.046,-.009)),.0039,wet,mandible,4)
orb('Mouth recess',(0,.267,.304),(.121,.050,.083),red,n=14,steps=8)
for s in (-1,1):
    side='.L' if s<0 else '.R'
    # Four gaits on each side share the same angled knee chain.
    for i,(hinge,apex,end) in enumerate([
        ((.227,.12,.282),(.508,.368,.471),(.669,.489,.003)),
        ((.262,.032,.269),(.58,.11,.449),(.741,.16,.003)),
        ((.247,-.079,.267),(.57,-.163,.438),(.721,-.235,.003)),
        ((.205,-.161,.29),(.442,-.41,.428),(.53,-.541,.003))
    ]):
        def flip(v):return V((v[0]*s,v[1],v[2]))
        hip,knee,tipPos=[flip(e) for e in (hinge,apex,end)]
        suffix=str(i)+side
        thigh=bone('Leg'+suffix,hip)
        shin=bone('Shin'+suffix,knee,thigh)
        pivot['Toe'+suffix]=tuple(tipPos)
        orb('Coxa'+suffix,hip,(.076,.061,.072),sut,thigh,n=9,steps=5)
        p=[hip.lerp(knee,u)+up*(sin(u*pi)*.023) for u in [.01,.14,.263,.47,.792,.925,.978]]
        tube('Merus'+suffix,p,[(.041,.047),(.049,.043),(.062,.041),(.058,.042),(.045,.031),(.044,.03),(.029,.026)],
            [shell,margin,dark,ridge],thigh,8,ids=lambda i,j:(2 if i==0 else 3 if i==4 else 1 if j in [0,7] else 0))
        for n in range(3):
            q=hip.lerp(knee,.426+n*.127)+up*.065
            tip('Merus tubercle'+suffix,q-up*.015,q+V((s*.021,-.014,.028-.006*n)),.011,dark if n==2 else margin,thigh,6)
        q=hip.lerp(knee,.72)+up*.057
        tip('Carpal hook'+suffix,q-up*.018,q+V((s*.041,-.008,.043)),.018,margin,thigh)
        orb('Knee'+suffix,knee,(.034,.032,.035),sut,shin,n=8,steps=5)
        # Overlapping lamina over the exposed hinge, with a worn mineral band.
        direction=(knee-hip).normalized()
        knots=[knee-direction*.083+up*.017,knee-direction*.041+up*.018,knee+up*.016,
               knee+direction*.027+up*.012,knee+direction*.052-up*.003]
        tube('Joint plate'+suffix,knots,[(.009,.024),(.025,.04),(.029,.038),(.022,.028),(.002,.006)],
             [shell,margin,ridge],thigh,8,ids=lambda a,b: 2 if a==3 else 1 if b in [0,7] else 0)
        p=[knee.lerp(tipPos,u)+V((s*.063,0,.009))*sin(u*pi) for u in [.024,.09,.17,.44,.561,.63,.737,.904,1]]
        tube('Dactyl'+suffix,p,[(.031,.029),(.043,.041),(.048,.035),(.035,.023),(.024,.017),(.028,.021),(.019,.014),(.011,.008),(.0017,.0015)],
            [dark,margin,shell,ridge,bone_white,black],shin,8,X,ids=lambda i,j: (1 if i==0 else 3 if i==4 else 2 if i<3 else 0 if i<=5 else 4 if i==6 else 5))
        for j in range(3):
            m=knee.lerp(tipPos,.11+.103*j)+V((s*.048,0,.007))
            tip('Leg flange'+suffix,m+V((-s*.014,0,.009)),m+V((s*.045,-.019,.054)),.015,margin,shin,6)
        for b in [1,2]:
            q=p[b+1]+V((s*.01,0,0));tip('Rasp'+suffix,q,q+V((s*.049,-.012,.012)),.013,ridge,shin)
    # Left pincer is lighter and narrower. The right has a crushing process.
    major=s>0
    coeff=1 if major else .837
    a=V((s*.19,.141,.275))
    b=V((s*.409,.305,.196 if major else .234))
    c=V((s*.461,.464,.25 if major else .27))
    arm=bone('Reach'+side,a)
    elbow=bone('Fold'+side,b,arm)
    palm=bone('Palm'+side,c,elbow)
    orb('Humeral cuff'+side,a,(.091,.074,.082),sut,arm)
    pts=[a.lerp(b,u)-up*(sin(u*pi)*.014) for u in (0,.19,.63,.87,.99)]
    tube('Brachium'+side,pts,[.059,.084,.073,.067,.049],[dark,shell,margin],arm,11,ids=lambda i,j: 0 if i==0 else 2 if i==2 else 1)
    orb('Outer joint'+side,b,(.067,.06,.065),sut,elbow)
    pts=[b.lerp(c,u)+V((s*.02*sin(u*pi),0,.003)) for u in (.02,.16,.34,.71,.95,1)]
    tube('Ulna'+side,pts,[.05,.078,.088,.073,.052,.049],[shell,dark,ridge],elbow,12,ids=lambda i,j:1 if i in [0,4] else 2 if j in [1,11] else 0)
    for j in range(3):
        p=b.lerp(c,.23+j*.19)+X*s*.08
        tip('Forearm thorn'+side,p-X*s*.025,p+V((s*.064,-.025,.014)),.019,margin,elbow)
    orb('Wrist'+side,c,(.056,.064,.055),wet,palm)
    base=V((s*.351,.615,.293 if major else .321))
    pts=[c.lerp(base,t)+V((s*.022*sin(t*pi),0,.022*sin(t*pi))) for t in [0,.095,.286,.551,.776,.931,1.09]]
    radii=[(h*coeff,w*coeff) for h,w in [(.042,.034),(.077,.06),(.11,.076),(.112,.082),(.101,.071),(.091,.06),(.057,.045)]]
    tube('Manus'+side,pts,radii,[dark,margin,shell,ridge],palm,13,ids=lambda i,j:1 if i in [0,5] else 0 if j in [5,6,7] else 3 if j==0 else 2)
    # Worn recurved cutting rim, ivory seam following the inside radius.
    anvil=base+V((0,-.036,-.045*coeff))
    fixed=[anvil,anvil+V((-s*.062,.073,-.038*coeff)),anvil+V((-s*.158,.126,-.044*coeff)),anvil+V((-s*.232,.139,-.029*coeff)),anvil+V((-s*.283,.125,.018*coeff))]
    tube('Anvil'+side,fixed,[(.064*coeff,.057),(.051*coeff,.041),(.033*coeff,.024),(.018,.011),(.0019,.0014)],
         [darkedge,bone_white,shard,black],palm,9,ids=lambda i,j: 1 if i>0 and j in [0,8] else 3 if i==3 else 2 if i==2 else 0)
    for j in range(4):
        q=fixed[1].lerp(fixed[2],j/4)
        tip('Grip serration'+side,q+up*.018,q+up*(.057+.006*cos(j*11+s)-.005*j)-X*s*.006,.014-j*.0018,bone_white,palm)
    pivot['Point'+side]=tuple(fixed[-1])
    hinge=base+V((s*.026,-.026,.044*coeff))
    scythe=bone('Scythe'+side,hinge,palm)
    orb('Dactyl socket'+side,hinge,(.055,.051,.053),dark,scythe,n=10,steps=6)
    blade=[hinge,hinge+V((-s*.033,.041,.043)),hinge+V((-s*.073,.085,.065)),hinge+V((-s*.143,.134,.071)),hinge+V((-s*.232,.168,.063)),hinge+V((-s*.311,.178,.032)),hinge+V((-s*.382,.169,-.03))]
    blade=[(p-hinge)*(1 if major else .88)+hinge for p in blade]
    # Offset the long tips of the two claws so they can close without crossing.
    blade[-1].x+=s*.052;blade[-2].x+=s*.014
    blade[-1].y-=.021
    tube('Scalpel'+side,blade,[(.049,.038),(.052,.037),(.044,.031),(.034,.023),(.027,.014),(.014,.009),(.001,.001)],
        [bone_white,shard,darkedge,black,margin],scythe,10,ids=lambda i,j: (4 if i==0 else 1 if j in (4,5) else 2 if j in (0,9) and i<4 else 3 if i==5 else 0))
    for j in range(4):
        q=blade[1].lerp(blade[2],j/4)
        tip('Sickle edge'+side,q-up*.028,q-up*(.069+.007*sin(j*12.3+s)-.004*j)+X*s*.014,.0118,shard,scythe)
    for i in range(3):
        q=pts[2+i]+up*(radii[2+i][0]*.823)
        tip('Chela ridge'+side,q,q+V((s*.015,.017,.041)),.016,margin,palm)
    pivot['Cut'+side]=tuple(blade[-1])
# The authoring scene keeps an editable rig. Engine bind poses use the same pivots.
bones=['Shell']+list(parent)
draw=[o for o in scene.objects if o.type=='MESH']
bpy.context.view_layer.update()
export(out/'Surgeon.bytes',pivot,bones)
for ob in draw:
    if ob.name.startswith(('Flake','Rasp','Knee','Joint plate','Antenna','Carpal hook','Chela ridge','Grip serration','Jaw spur','Sickle edge','Dorsal ridge','Pleon','Merus tubercle','Bristle','Orbital barb','Leg flange','Forearm thorn','Corneal glint')):ob['noexport']=True
    elif len(ob.data.polygons)>12:
        dec=ob.modifiers.new('Silhouette','DECIMATE')
        dec.ratio=.34 if ob.name.startswith(('Carapace','Merus','Dactyl','Maxilliped','Lens','Scalpel','Anvil')) else .28
bpy.context.view_layer.update()
export(out/'SurgeonFar.bytes',pivot,bones)
for ob in draw:
    if 'noexport' in ob:del ob['noexport']
    ob.modifiers.clear()
rig=bpy.data.armatures.new('098 • surgeon')
actor=bpy.data.objects.new('Surgeon • rig',rig)
scene.collection.objects.link(actor)
bpy.context.view_layer.objects.active=actor
actor.select_set(True)
bpy.ops.object.mode_set(mode='EDIT')
for name in bones:
    eb=rig.edit_bones.new(name)
    eb.head=V(pivot[name]);eb.tail=eb.head+Y*.085
    if name in parent:eb.parent=rig.edit_bones[parent[name]]
bpy.ops.object.mode_set(mode='OBJECT')
for ob in draw:
    mod=ob.modifiers.new('Hinge','ARMATURE');mod.object=actor
actor.show_in_front=True;rig.display_type='STICK'
actor.animation_data_create()
def key(name,frame,angles=(0,0,0),movement=(0,0,0)):
    p=actor.pose.bones[name]
    p.rotation_mode='XYZ';p.rotation_euler=tuple(math.radians(v) for v in angles);p.location=movement
    p.keyframe_insert(data_path='rotation_euler',frame=frame,group=name)
    p.keyframe_insert(data_path='location',frame=frame,group=name)
for act in ('Signal','Cut','Recover'):
    clip=bpy.data.actions.new('098 / '+act)
    clip.use_fake_user=True;actor.animation_data.action=clip
    for f,fac in [(1,0.),(13,.47),(26,1.),(31,1.),(39,-.15),(53,0.)]:
        windup=fac if act=='Cut' else 0
        surrender=fac if act=='Recover' else 0
        sound=fac if act=='Signal' else 0
        key('Shell',f,(8*windup-6*surrender,2*sound,-4*windup),(0,-.06*windup,.037*windup-.068*surrender))
        for s in (-1,1):
            side='.L' if s<0 else '.R'
            key('Reach'+side,f,(39*windup,-35*s*windup,-32*s*windup))
            key('Fold'+side,f,(8*windup+13*sound,8*s*windup,9*s*windup))
            key('Palm'+side,f,(11*windup,-24*s*windup,11*s*windup+7*s*sound))
            key('Scythe'+side,f,(17*windup-12*sound,18*s*windup-18*s*sound,0))
            key('Ant'+side,f,(22*sound,6*windup,s*19*sound))
            key('Mouth'+side,f,(-11*sound,0,s*14*sound))
            for i in range(4):
                key('Leg'+str(i)+side,f,(0,9*s*surrender,-4*s*windup))
                key('Shin'+str(i)+side,f,(6*windup,12*s*surrender,-4*s*windup))
actor.animation_data.action=None
for p in actor.pose.bones:p.matrix_basis=Matrix.Identity(4)
scene.frame_set(1)
scene.render.fps=60
scene.frame_end=53
bpy.context.view_layer.update()
filesave=(out if 'ACRE_SURGEON_OUT' in os.environ else src)/'Surgeon.blend'
bpy.ops.wm.save_as_mainfile(filepath=str(filesave),compress=True)
print('SURGEON',bpy.app.version_string,len(draw),'sources',len(bones),'pivots',len(bpy.data.actions),'actions')
