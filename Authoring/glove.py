"""Five digit field glove. Distances in mm in the sketch and metres in Blender.
Rig rest axes in the export are absolute. Unity supplies swing and flex for each
of the fifteen joints. Left and right have independent mirrored armatures."""
from pathlib import Path
import sys,math,random,bpy
from math import cos,sin,pi,exp,sqrt
from mathutils import Vector as V,Matrix
HERE=Path(__file__).resolve().parent
sys.path.insert(0,str(HERE))
from acre_mesh import export
from cloth_finish import finish
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
dest=HERE.parent/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Art'
rng=random.Random(41)
def metres(q): return tuple(v*.001 for v in q)
def paint(n,col,rough):
    m=bpy.data.materials.new(n)
    m.diffuse_color=(*[((int(col[i:i+2],16)/255+.055)/1.055)**2.4 for i in (0,2,4)],1)
    m.roughness=rough
    return m
back=paint('Field grey | stretch twill','474b48',.91)
leather=paint('Oiled goatskin','343735',.62)
piping=paint('Worn binding','666757',.74)
lining=paint('Stretch gussets','202729',.85)
kevlar=paint('Knitted cuff','353e40',.92)
pu=paint('Moulded pads','23292b',.59)
tread=paint('Scuffed outer pad','404341',.6)
strap=paint('Retention tape','53584c',.83)
thread=paint('Lock stitch','828273',.75)
gold=paint('Thread | ochre','c9a05a',.78)
carbon=paint('Hook and loop','181e20',.92)
cord=paint('Glazing | wax','504f45',.47)
fields=[
 ('Index',(33.5,7.4,17.2),(39.,25.5,19.5),10.55),
 ('Middle',(34.0,2.4,-5.3),(39.2,27.8,21.6),11.4),
 ('Ring',(33.,-3,-28.1),(37.6,25.7,20.6),11.05),
 ('Little',(31.,-10.6,-48.8),(31.5,21.7,17.6),9.7),
 ('Thumb',(15.0,-58.,8.),(35.,30.5,25.5),13.8)]
def point(t):return tuple(t)
def mesh(n,rows,m,bind,tones=None,closed=True,caps=True):
    count=len(rows[0]);size=len(rows)
    pts=[V(p) for row in rows for p in row]
    verts=[metres(p) for p in pts]
    f=[]
    for i in range(size-1):
        for j in range(count if closed else count-1):
            v=i*count+j;w=i*count+(j+1)%count
            f.append((v,w,w+count,v+count))
    if caps and closed:f.extend([tuple(range(count-1,-1,-1)),tuple(range((size-1)*count,size*count))])
    data=bpy.data.meshes.new(n);data.from_pydata(verts,[],f);data.materials.append(m);data.update()
    col=data.color_attributes.new(name='Tint',type='FLOAT_COLOR',domain='POINT')
    obj=bpy.data.objects.new(n,data);collection.objects.link(obj)
    obj['part']='Shell';draw.append(obj)
    groups={}
    for i,p in enumerate(pts):
        base=tones[i] if tones else 1.
        c=base*(.959+.079*rng.random())
        col.data[i].color=(c,c,c,1)
        ws=bind(p) if callable(bind) else [(bind,1)]
        for b,w in ws:
            if w<=.00001:continue
            g=groups.get(b)
            if g is None:g=groups[b]=obj.vertex_groups.new(name=b)
            g.add([i],w,'REPLACE')
    for f in data.polygons:f.use_smooth=len(f.vertices)==4
    return obj
def path(n,points,r,m,bind='Palm',sides=6):
    xyz=[V(q) for q in points]
    if isinstance(r,(int,float)):r=[r]*len(xyz)
    rows=[];v=None
    for i,p in enumerate(xyz):
        d=xyz[min(i+1,len(xyz)-1)]-xyz[max(0,i-1)]
        if d.length<.0001:d=V((0,1,0))
        d.normalize()
        if v is None:v=V((1,0,0)) if abs(d.x)<.86 else V((0,0,1))
        v=(v-d*v.dot(d)).normalized()
        if v.length<.01:v=d.orthogonal().normalized()
        w=d.cross(v)
        rows.append([p+r[i]*(cos(a*2*pi/sides)*v+sin(a*2*pi/sides)*w) for a in range(sides)])
    return mesh(n,rows,m,bind)
def power(a,t):return (1 if a>=0 else -1)*abs(a)**t
def course(n,levels,m,bind='Palm',count=16,shape=.86,wrinkle=0,tilt=0):
    rows=[];shade=[]
    for iy,(y,x,z,w,h) in enumerate(levels):
        ring=[]
        for j in range(count):
            a=2*pi*j/count;u=power(cos(a),shape);v=-power(sin(a),shape)
            billow=wrinkle*(sin(4*a+y*.32)+.4*sin(7*a-y*.14))
            ring.append((x+u*(w+billow)+tilt*v,y,z+v*(h+billow*.65)))
            shade.append((.67 if iy==0 else .99)*(.922+.08*cos(2*a)))
        rows.append(ring)
    return mesh(n,rows,m,bind,shade)
def pad(n,center,radii,m,bone,quality=9,shape=.64):
    x,y,z=center;w,d,h=radii
    pts=[]
    for a in (0,.23,.72,1.47,2.27,2.91,pi):
        t=max(.09,sin(a)**shape)
        pts.append((y-power(cos(a),shape)*d,x,z,t*w,t*h))
    return course(n,pts,m,bone,quality,shape)
def t01(x):
    x=max(0,min(1,x));return x*x*(3-2*x)
def glove():
    P='Palm'
    # Continuous palm and knitted wrist. The heel of the hand is fuller than the thumb web.
    course('Cuff / extension',[(-111,25,-17,23,27),(-104,25,-17,30,33),(-95,26,-18,33,36),(-78,27,-16,33,37),(-65,27,-17,32,39),(-58,28,-17,29,39)],kevlar,wrinkle=.69)
    course('Hand / thenar saddle',[(-85,26,-17,29,35),(-73,27,-17,31,37),(-62,26,-16,32,40),(-55,27,-16,30,43),(-47,28,-17,25,45),(-39,31,-16,21,46),(-28,34,-16,17.7,46.7),(-18,34.5,-16,17.6,46),(-9,35,-14,16.8,43),(1,35,-10,14.2,37),(7,34,1,11.4,26),(10,33,12,9,14)],leather,count=20,shape=.77,wrinkle=.34,tilt=1.8)
    course('Cuff / keeper',[(-96,26,-17,34,36),(-94,26,-17,35,37),(-90,26,-17,35,37.5),(-78,26,-17,35.5,39),(-73,26,-17,35.5,39),(-71,26,-17,33,38)],pu,shape=.84)
    course('Cuff / hook and loop',[(-91,26,-17,35,37),(-89,26,-17,36,38.5),(-76,26,-17,36,39.5),(-74,26,-17,35,38)],strap,shape=.83)
    pad('Closure / tab',(61.5,-81,-15),(3.9,11,22),carbon,P,10)
    pad('Closure / pull',(64,-81,-2),(3.9,8,9),tread,P,10)
    for j in range(3):
        path('Closure / ridges',[(67.7,-85+4*j,-9),(68,-85+4*j,3)],.81,cord)
    for i in (-1,1):path('Bar tack',[(65.4,-86,-27+3*i),(65.4,-77,-27+3*i)],.72,gold)
    pad('Ventilated stretch back',(47.5,-34,-15),(6.6,30.5,36),back,P,13,.65)
    path('Dorsal / binding',[(51,-56,6),(53,-44,15),(51.6,-17,19),(49,0,20)],1.01,piping)
    path('Dorsal / binding',[(50,-55,-39),(51.6,-34,-48),(48,-21,-52),(46,-13,-53)],1,piping)
    for j in range(3):
        z=-9-j*13.1
        path('Dorsal / stretch pleat',[(53.1,-54,z-2),(54.15,-44,z-1),(54,-24,z),(53,-15,z+.5)],[.44,.883,.86,.44],tread)
    for i in range(7):
        y=-52+i*4.5
        path('Stitch',[(53.88,y,5.8),(53.88,y+2.6,6.0)],.44,thread,sides=4)
    pad('Hypothenar / pad',(13,-47,-38),(9.6,20,16),lining,P)
    pad('Palm / thumb heel',(8.5,-56,2),(12,19,23),leather,P)
    path('Palm / diagonal crease',[(14,-44,-20),(17,-32,-12),(18,-24,2),(19,-23,14)],.75,cord)
    path('Palm / facing',[(16,-29,-43),(15.7,-25,-32),(16.6,-17,-18),(18.3,-10,-6),(19.4,-8,12)],.59,piping)
    for j in range(3):
        path('Inner / grip',[(5.01+.77*j,-54+j*5,-42),(3.24+.85*j,-52+j*5,-36),(5.42+1*j,-47+j*5,-30)],.761,pu)
    path('Thumb / binding',[(3,-70,13),(-2,-59,17),(1,-44,14),(11,-39,11)],[1.,1.1,1.,.63],cord)
    for i,(name,at,lens,radius) in enumerate(fields):
        x,y,z=at;d1,d2,d3=lens
        chain=[name+str(k) for k in range(3)]
        starts=[0,d1,d1+d2];total=sum(lens)
        for k,key in enumerate(chain):pivots[key]=metres((x,y+starts[k],z))
        def weight(p):
            along=p[1]-y
            if along<10:
                f=t01((along+12)/20)
                return [(P,1-f),(chain[0],f)]
            if along<d1+13:
                f=t01((along-d1+8.5)/16)
                return [(chain[0],1-f),(chain[1],f)]
            f=t01((along-d1-d2+7.2)/14.4)
            return [(chain[1],1-f),(chain[2],f)]
        # Nonuniform sections hold the joint silhouette when bent.
        sections=[(-16,.80),(-11,1.09),(-4,1.09),(0,1.075),(4,1.036),(10,.99),(d1-10,.944),(d1-6,.986),(d1-3,1.017),(d1,.992),(d1+3,.955),(d1+7,.919),(d1+d2-8,.877),(d1+d2-4,.905),(d1+d2,.933),(d1+d2+3,.898),(d1+d2+7,.868),(total-7,.871),(total-4,.76),(total-1,.45),(total,.11)]
        levels=[]
        for d,r in sections:
            # A fuller thumb saddle and flattened nail bed, with a soft distal taper.
            tip=t01((d-d1-d2)/d3)
            thumb=1 if i==4 else 0
            w=radius*r*(1+.088*thumb*exp(-((d-3)/18)**2)-.047*tip)
            levels.append((y+d,x-.59*tip,z+.76*tip*(1 if i!=3 else -1),w,radius*r*(.996-.043*thumb+.031*tip)))
        digit=course(name+' / leather',levels,leather if i!=4 else back,weight,12,.864,.115)
        # Sew the contact surface into the same vertex loops. The palm patch
        # cannot poke through the fingertip as the knuckles flex.
        digit.data.materials.append(lining)
        digit.data.materials.append(tread)
        for poly in digit.data.polygons:
            if len(poly.vertices)!=4:continue
            j=poly.index%12;k=poly.index//12
            if 3<=j<9 and k>=14:poly.material_index=1
            elif 4<=j<8 and k>3:poly.material_index=2
        path(name+' / seam',[(cx+width*.247,py,cz+h*.977) for py,cx,cz,width,h in levels[2:-2]],.454,piping,weight,5)
        if i in (0,4):
            for band in (d1+2.5,d1+d2+2):
                path(name+' / inner fold',[(x-radius*.71,y+band-.86,z-radius*.64),(x-radius*.96,y+band,z),(x-radius*.7,y+band+.34,z+radius*.65)],.551,lining,weight,5)
        if i<4:
            pad(name+' / flex knuckle',(x+12.5,y-6.2,z),(6.54,13.6,radius*.925),pu,weight,11,.765)
            pad(name+' / pad',(x+17,y-6,z+.2),(3.94,9.6,radius*.766),tread,weight,10,.677)
            for a in (-1,1):
                path('Dorsal / slit',[(x+20.6,y-6+a*3.1,z-5.3),(x+21.2,y-5+a*3.1,z),(x+20.5,y-6+a*3.1,z+5.3)],.796,pu,weight,6)
        for k,(start,length) in enumerate(zip(starts,lens)):
            if k==0:
                py=start+length*.559;size=length*.299
            else:py=start+length*.49;size=length*.298
            w=radius*(.968-.053*k)
            pad(name+' / phalanx guard '+str(k),(x+w*.912,y+py,z),(1.95,size,w*.65),back if k<2 else tread,weight,9,.75)
            if k<2:
                for j in range(2):
                    v=y+py+(j-.5)*3.2
                    path(name+' / guard rib',[(x+w+.518,v,z-w*.46),(x+w+1.47,v,z),(x+w+.518,v,z+w*.46)],.585,pu,weight,5)
        for jo in starts[1:]:
            for j in (-1,1):
                v=y+jo+j*2.2
                path(name+' / stitched gusset',[(x+.71*radius,v,z-.59*radius),(x+.991*radius,v+.6,z),(x+.71*radius,v,z+.59*radius)],.859,lining,weight,5)
for hand in ('R','L'):
    draw=[];pivots={'Palm':(0,0,0),'Cuff':(.026,-.081,-.017),'Shell':(0,0,0)}
    collection=bpy.data.collections.new('Field glove.'+hand);scene.collection.children.link(collection)
    glove()
    if hand=='L':
        for o in draw:o.scale.x=-1
        pivots={n:(-x,y,z) for n,(x,y,z) in pivots.items()}
    bones=['Palm']+[name+str(i) for name,*_ in fields for i in range(3)]
    bpy.context.view_layer.update()
    finish(draw,.023,20)
    export(dest/('Glove'+hand+'.bytes'),pivots,bones,draw)
    # Distant teammates need finger silhouettes but not stitches or rubber ridges.
    broad=[o for o in draw if any(k in o.name for k in ('Hand /','Cuff / extension',' / leather','thumb heel'))]
    for o in broad:
        reduction=o.modifiers.new("Distance silhouette",'DECIMATE')
        reduction.ratio=.32
    bpy.context.view_layer.update()
    export(dest/('WorldGlove'+hand+'.bytes'),pivots,bones,broad)
    for o in broad:o.modifiers.remove(o.modifiers[-1])
    # Editable armature in the .blend, with the same joint pivots and vertex groups.
    arm=bpy.data.armatures.new('Bend chains.'+hand);skeleton=bpy.data.objects.new('Field glove rig.'+hand,arm)
    collection.objects.link(skeleton);bpy.context.view_layer.objects.active=skeleton
    bpy.ops.object.mode_set(mode='EDIT')
    palm=arm.edit_bones.new('Palm');palm.head=pivots['Cuff'];palm.tail=(pivots['Cuff'][0],-.008,-.012)
    for name,at,lens,r in fields:
        prev=palm
        for k in range(3):
            n=name+str(k);b=arm.edit_bones.new(n);b.head=pivots[n];b.tail=V(pivots[n])+V((0,lens[k]*.001,0));b.parent=prev;b.use_connect=k>0;prev=b
    bpy.ops.object.mode_set(mode='OBJECT')
    skeleton.show_in_front=False;skeleton.display_type='WIRE'
    for obj in draw:
        mod=obj.modifiers.new('Grip','ARMATURE');mod.object=skeleton;obj.parent=skeleton
    # Rest view separates hands in the authoring scene. Export always uses grip-local coordinates.
    skeleton.location.x=.113 if hand=='R' else -.113
    sign=1 if hand=='R' else -1
    for name,at,lens,r in fields:
        for i in range(3):
            b=skeleton.pose.bones[name+str(i)];b.rotation_mode='XYZ'
            b.rotation_euler.z=sign*math.radians(([66,-36,-29] if name=='Thumb' else [9,19,11])[i])
            if name=='Thumb' and i==0:b.rotation_euler.x=.536
bpy.context.view_layer.update()
bpy.ops.wm.save_as_mainfile(filepath=str(HERE/'Gloves.blend'),compress=True)
