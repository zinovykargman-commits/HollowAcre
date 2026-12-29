"""Field operator, weatherproof load bearing kit. Z up, Y facing forward."""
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
lens=color('Visor | HAZ','a36c32',.06)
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
# Flexible waist and a rigid carrier whose orientation is independent of pitch.
tag('Hips',0,0,.947)
loft('Gusset',[(.805,0,0,.092,.072),(.849,0,0,.161,.115),(.89,0,-.006,.18,.132),(.955,0,0,.175,.135),(1.045,0,0,.157,.118),(1.094,0,0,.146,.111)],cloth,18,.007)
loop('Inner belt',1.003,0,0,.186,.148,.079,dark)
loop('Load belt',1.009,0,0,.19,.153,.049,green)
box('Belt buckle',(0,.153,1.01),(.095,.032,.067),flex,.009)
box('Bridge',(0,.172,1.01),(.069,.014,.041),metal,.004)
for s in (-1,1):
    box('Belt tab',(s*.103,.121,1.006),(.029,.024,.083),web,.003,(0,0,-s*.433))
    box('IFAK' if s<0 else 'Radio battery',(s*.201,.014,.964),(.094,.146,.152),green,.019)
    box('Flap',(s*.242,.013,1.001),(.02,.14,.062),web,.007)
    box('Closure',(s*.256,.011,.971),(.013,.033,.068),dark,.002)
    if s<0:
        box('Aid',(s*.256,.013,.925),(.012,.047,.014),med)
        box('Aid',(s*.257,.013,.925),(.012,.014,.047),med)
# Right belt retaining clamp, indexed to the grip of either assigned weapon.
box('Belt loop',(.233,.094,.986),(.059,.077,.109),dark,.009)
box('Clip base',(.26,.12,.968),(.028,.122,.143),flex,.006)
box('Socket',(.273,.138,.943),(.017,.083,.063),rubber,.006)
for i in (-1,1):
    box('Clip rail',(.29,.14+i*.034,.93),(.039,.018,.074),plate,.005)
    oval('Pin',(.286,.114+i*.04,.997),(.008,.007,.008),metal,8,5)
curve('Lanyard',[(.20,.126,.966),(.227,.151,.864),(.265,.146,.874),(.28,.142,.94)],.0045,rubber,8)
tag('Core',0,0,1.019)
loft('Field jacket',[(.99,0,0,.161,.122),(1.047,0,.003,.161,.128),(1.074,0,.006,.165,.125),(1.11,0,-.01,.154,.109),(1.175,0,-.006,.161,.12),(1.31,0,0,.188,.139),(1.382,0,-.007,.214,.133),(1.43,0,-.013,.238,.114),(1.466,0,-.01,.226,.087),(1.511,0,-.009,.078,.079)],cloth,20,.008)
loft('High collar',[(1.448,0,-.008,.124,.119),(1.494,0,-.01,.102,.11),(1.53,0,-.022,.096,.093),(1.564,0,-.024,.091,.088)],dark)
loop('Collar hem',1.514,0,-.009,.105,.109,.022,pleat)
# Pre-curved plate with relieved shoulder corners, bound seam and soft insert.
def carrier(n,levels,material):
    rows=[];tones=[]
    for z,width,depth,thick in levels:
        row=[]
        for i in range(28):
            a=i*2*pi/28
            x=width*math.copysign(abs(cos(a))**.57,cos(a))
            f=math.copysign(abs(sin(a))**.48,sin(a))
            sweep=.029*(x/max(.118,width))**2
            row.append((x,depth+f*thick-sweep,z))
            tones.append(.8+.17*max(0,f)-.07*abs(x)/width)
        rows.append(row)
    rings(n,rows,material,tones)
carrier('Carrier / padded front',[(1.067,.136,.119,.018),(1.081,.161,.116,.039),(1.112,.175,.116,.049),
    (1.263,.17,.122,.049),(1.324,.16,.122,.048),(1.391,.123,.118,.046),(1.42,.104,.11,.035),
    (1.426,.099,.111,.023)],green)
carrier('Plate / outer panel',[(1.105,.13,.159,.012),(1.122,.158,.156,.02),(1.254,.16,.16,.023),
    (1.30,.148,.158,.024),(1.343,.129,.154,.022),(1.383,.096,.151,.019),
    (1.391,.088,.149,.014)],plate)
for s in (-1,1):
    curve('Piped seam',[(s*.14,.147,1.154),(s*.155,.149,1.233),(s*.145,.151,1.296),
        (s*.128,.152,1.329),(s*.101,.154,1.366),(s*.086,.153,1.382),(s*.034,.164,1.388),(0,.165,1.388)],.004,web,7)
    curve('Shoulder loop',[(s*.095,.126,1.403),(s*.082,.13,1.429),(s*.06,.145,1.437),
        (s*.029,.146,1.436),(s*.023,.13,1.416)],.0044,flex,7)
    for j in range(2):
        y=.124+j*.011
        curve('Bound collar',[(0,y,1.419),(s*.037,y-.001,1.421),(s*.063,y-.009,1.426),
            (s*.083,y-.017,1.424),(s*.103,y-.034,1.415)],.0046,web if j else green,7)
    for k in range(6):
        u=(k+.5)/6
        z=1.303+.075*u
        x=.128-.051*u
        tube('Edge stitch',(s*x,.154,z),(s*(x-.006),.155,z+.008),.00083,buckle,4)
box('Foam back',(0,-.106,1.285),(.33,.128,.396),green,.037)
box('Field pack',(0,-.197,1.258),(.31,.145,.363),dark,.046)
box('Pack flap',(0,-.26,1.306),(.265,.053,.197),green,.025)
for z in (1.18,1.236,1.293,1.35):
    box('Webbing',(0,-.288,z),(.23,.017,.025),web,.002)
    for i in (-1,0,1):box('Pack tack',(i*.073,-.298,z),(.014,.004,.023),dark)

for s in (-1,1):
    if s==-1:loop('Cummerbund',1.194,0,-.004,.193,.154,.163,green,1.062)
    for j in range(3):
        a=V((s*.191,-.011,1.142+j*.048))
        strap('Side band',a-V((0,.082,0)),a+V((0,.082,0)),.027,.012,web,front=(1,0,0))
    box('Pack stay',(s*.099,-.29,1.26),(.034,.018,.299),flex,.003)
    belt=[(s*.112,.182,1.335),(s*.129,.124,1.453),(s*.149,.038,1.497),(s*.151,-.065,1.493),(s*.119,-.17,1.423),(s*.118,-.195,1.319)]
    for i in range(len(belt)-1):
        a=V(belt[i]);b=V(belt[i+1]);d=(b-a).normalized()
        strap('Shoulder pad',a-d*.006,b+d*.006,.069,.031,green,front=(0,d.z,-d.y),bev=.006)
        strap('Sling',a+V((0,d.z,-d.y))*.016,b+V((0,d.z,-d.y))*.016,.036,.007,web,front=(0,d.z,-d.y))
    box('Quick release',(s*.121,.172,1.392),(.065,.032,.061),flex,.009,(-.419,0,-s*.107))
    box('Lock bar',(s*.121,.191,1.397),(.044,.011,.013),buckle,.002,(-.42,0,0))
    box('Trim',(s*.116,.189,1.36),(.032,.013,.012),yellow)
    for loc in (.25,.54,.8):
        v=V(belt[1]).lerp(V(belt[2]),loc)
        for side in (-1,1):
            a=v+V((.015*side,.006,.018))
            tube('Harness stitching',a,a+V((.001,-.011,.004)),.00129,buckle,5)
    for k in range(3):
        box('Plate weave',(s*.066,.187,1.095+k*.049),(.133,.014,.026),web,.002)
    box('Rescue strap',(s*.139,-.201,1.356),(.048,.113,.167),web,.007)
    box('Pull tab',(s*.134,-.266,1.371),(.03,.021,.076),yellow,.005)
    box('Strobe',(s*.122,-.232,1.448),(.038,.069,.018),glow,.003)
box('Patch',(0,.172,1.346),(.142,.012,.046),dark,.005)
for j in range(4):box('IR',(j*.019-.03,.179,1.346),(.011,.004,.018),web if j!=3 else yellow,.001,(0,-.41,0))
for z in (1.255,1.304):
    for s in (-1,1):
        box('Anchor tape',(s*.072,.182,z),(.136,.012,.023),green,.003)
        for i in range(4):
            box('Loop stitch',(s*(.016+.029*i),.19,z),(.003,.0026,.023),web,.0008)
box('Transceiver',(-.207,-.088,1.376),(.063,.084,.146),flex,.009)
curve('Antenna',[(-.208,-.108,1.41),(-.216,-.122,1.534),(-.243,-.151,1.676)],[.008,.005,.004],rubber)
curve('Comm lead',[(-.215,-.074,1.412),(-.221,.05,1.46),(-.157,.108,1.496),(-.115,.112,1.506),(-.072,.07,1.527)],.006,flex,7)
# Three distinct open pouches, and only three
for j in range(3):
    s=j-1;x=s*.106;y=.245-.014*abs(s);z=1.155-.006*abs(s)
    pivots['Slot'+str(j)]=(x,y,z+.043)
    box('Mount',(x,y-.059,z),(.094,.042,.126),dark,.009)
    # Folded gussets and seam binding on the Cordura pockets.
    for k in (-1,1):
        curve('Pocket seam',[(x+k*.042,y+.051,z+.061),(x+k*.043,y+.052,z+.015),
             (x+k*.041,y+.051,z-.029),(x+k*.038,y+.05,z-.057)],.0017,web,6)
        for u in range(6):
            n=z+.044-u*.017
            tube('Pocket tack',(x+k*.039,y+.052,n),(x+k*.039,y+.052,n+.008),.00071,buckle,5)
    curve('Retention cord',[(x-.03,y+.05,z+.043),(x-.038,y+.045,z+.068),(x-.035,y-.026,z+.075),(x-.026,y-.057,z+.052)],.0027,dark,7)
    for i in (-1,1):
        box('Side seam',(x+.047*i,y,z),(.014,.093,.143),green,.005)
        box('Front lip',(x,y+.043*i,z),(.094,.015,.139),green,.006)
        box('Rim',(x,y+.044*i,z+.063),(.103,.017,.013),web,.002)
        box('Edge',(x+.047*i,y,z+.062),(.015,.093,.013),web,.002)
    box('Base',(x,y,z-.063),(.105,.092,.027),dark,.006)
    box('Elastic',(x,y+.053,z),(.102,.009,.029),dark,.002)
    for side in (-1,1):
        curve('Upper stitch',[(x+side*.041,y+.05,z+.058),(x+side*.017,y+.054,z+.057),(x,y+.055,z+.057)],.00104,web,6)
    box('Retainer',(x,y+.062,z),(.022,.009,.115),web,.002)
    box('Clasp',(x,y+.067,z-.015),(.027,.01,.028),flex,.004)
    for i in range(j+1):box('Slot chevron',(x+(i-j/2)*.012,y+.069,z+.039),(.006,.007,.017),yellow)
tag('Helmet',0,0,1.659)
oval('Balaclava',(0,-.006,1.651),(.105,.121,.135),flex,18,11)
loft('Shell',[(1.654,0,-.034,.116,.12),(1.681,0,-.024,.137,.147),(1.715,0,-.015,.141,.161),(1.758,0,-.013,.132,.151),(1.79,0,-.019,.111,.132),(1.816,0,-.019,.072,.088),(1.823,0,-.023,.04,.042)],plate,23,.001)
loop('Headband',1.718,0,-.015,.143,.165,.029,rubber)
loop('Front rim',1.701,0,-.013,.143,.162,.013,dark)
# Wraparound respirator lenses, gasketing and bridge
for s in (-1,1):
    for i in range(3):
        pts=[];faces=[];cols=[]
        for j in range(11):
            u=j/10;x=.007+u*.115
            f=.865+.224*math.sin(u*pi)-.37*u**4
            for k in range(5):
                t=k*.5-1
                z=1.663+t*(.0512-i*.0066)*f-.012*u+.008*(1-u)**4
                y=.141+.0054*i-.093*u**2.48-.012*t*t
                pts.append((s*x,y,z));cols.append(.42+.58*(.5+.5*t))
                if j<10 and k<4:
                    a=j*5+k;q=(a,a+1,a+6,a+5)
                    faces.append(q if s>0 else q[::-1])
        obj('Amber lens' if i==2 else 'Gasket',pts,faces,[black,rubber,lens][i],True,tints=cols)
    curve('Lens catchlight',[(s*.019,.145,1.69),(s*.051,.142,1.687),(s*.083,.117,1.679)],[.0015,.0028,.0004],sheen,6)
    box('Helmet rail',(s*.131,-.012,1.719),(.026,.144,.038),flex,.009)
    for j in range(3):box('Lug',(s*.145,-.06+.045*j,1.722),(.012,.023,.019),metal,.004)
    oval('Ear seal',(s*.12,-.026,1.631),(.036,.065,.080),rubber)
    box('Comms',(s*.145,-.034,1.637),(.043,.097,.119),green,.019)
    box('Service cover',(s*.168,-.031,1.639),(.01,.069,.068),plate,.006)
    box('Earmuff ID',(s*.174,-.046,1.657),(.004,.018,.013),yellow)
    curve('Band',[(s*.153,-.057,1.638),(s*.163,-.048,1.694),(s*.134,-.056,1.741),(s*.106,-.037,1.778)],.006,metal,7)
    strap('Face seal',(s*.055,.108,1.553),(s*.124,-.012,1.63),.029,.016,dark,(1,0,0),.002)
    strap('Clip',(s*.104,.075,1.626),(s*.129,.004,1.682),.03,.015,flex,(1,0,0),.003)
loft('Breather',[(1.509,0,.082,.052,.039),(1.529,0,.088,.077,.062),(1.574,0,.09,.091,.074),(1.612,0,.096,.078,.067),(1.636,0,.102,.047,.059),(1.667,0,.118,.024,.039)],visor,14)
for s in (-1,1):
    v=V((s*.715,.685,-.116)).normalized();p=V((s*.056,.105,1.559))
    tube('Connection',p,p+v*.044,.046,black,14)
    tube('P100',p+v*.036,p+v*.081,.053,green,17)
    tube('Stripe',p+v*.065,p+v*.075,.054,yellow,17)
    tube('Rim',p+v*.079,p+v*.091,.055,flex,17)
    tube('Inlet',p+v*.091,p+v*.093,.041,black,18)
    h=V((v.y,-v.x,0));k=V((0,0,1))
    for j in range(-2,3):
        w=sqrt(.04**2-(j*.013)**2)
        q=p+v*.094+k*j*.013
        tube('Damper',q-h*w,q+h*w,.0032,plate,6)
tube('Outlet',(0,.136,1.565),(0,.183,1.565),.048,flex,17)
tube('Outlet face',(0,.182,1.565),(0,.187,1.565),.039,black,17)
for i in range(-3,4):
    w=sqrt(.038**2-(i*.01)**2)
    box('Grille',(0,.187,1.565+i*.01),(2*w,.009,.005),metal,.001)
box('Mount',(0,.142,1.747),(.081,.028,.075),flex,.01,(-.28,0,0))
box('Rail',(0,.159,1.747),(.052,.019,.04),metal,.004)
tube('Lamp barrel',(0,.131,1.75),(0,.208,1.75),.026,black,13)
tube('Lamp bevel',(0,.195,1.75),(0,.213,1.75),.03,metal,17)
tube('Lamp face',(0,.213,1.75),(0,.214,1.75),.024,glass,16)
tag('Light',0,.215,1.75)
tube('Light',(0,.215,1.75),(0,.217,1.75),.021,glow,16)


for s,suf in ((-1,'.L'),(1,'.R')):
    x=s*.103
    tag('Thigh'+suf,x,0,.947)
    loft('Ripstop trousers',[(.496,x,.008,.076,.084),(.547,x,0,.092,.082),(.57,x,0,.091,.095),(.608,x,-.005,.089,.103),(.666,x,.006,.095,.112),(.696,x,.002,.101,.108),(.726,x,0,.097,.116),(.794,x,-.015,.107,.121),(.852,x,0,.113,.125),(.91,x,0,.105,.124),(.955,x,0,.078,.089)],cloth,15,.009)
    for h in (.603,.792):
        loop('Gaiter',h,x,0,.104 if h>.7 else .099,.124 if h>.7 else .109,.033,flex)
    box('Cargo',(x+s*.089,.002,.701),(.086,.158,.193),dark,.019)
    box('Cargo flap',(x+s*.135,.002,.751),(.018,.153,.065),pleat,.008)
    for k in (-1,1):box('Fastener',(x+s*.146,k*.043,.721),(.011,.016,.059),flex,.004)
    box('Thigh tab',(x,.112,.662),(.076,.013,.013),pleat)
    tag('Shin'+suf,x,.005,.517)
    loft('Trouser cuff',[(.14,x,0,.073,.071),(.18,x,0,.068,.074),(.21,x,0,.087,.087),(.247,x,0,.076,.076),(.267,x,-.006,.082,.087),(.318,x,-.012,.085,.091),(.362,x,-.014,.088,.097),(.409,x,-.007,.086,.088),(.449,x,0,.079,.088),(.481,x,-.002,.082,.078),(.526,x,0,.085,.088),(.559,x,0,.065,.069)],cloth,14,.011)
    loop('Pad webbing',.435,x,0,.09,.092,.036,flex)
    oval('Knee sleeve',(x,.07,.511),(.092,.054,.107),flex)
    box('Knee shell',(x,.101,.51),(.146,.056,.148),plate,.022)
    for j in range(3):box('Skid',(x,.132,.482+j*.031),(.108,.015,.017),rubber,.005)
    loop('Gaiter cuff',.194,x,0,.083,.085,.03,dark)
    tag('Boot'+suf,x,0,.105)
    loft('Patrol boot',[(.014,x,.059,.078,.154),(.04,x,.064,.079,.157),(.062,x,.06,.076,.154),(.091,x,.057,.074,.148),(.102,x,.041,.069,.137),(.138,x,.012,.066,.104),(.202,x,-.007,.071,.082),(.231,x,-.007,.069,.069)],rubber,16)
    loop('Welt',.046,x,.064,.083,.162,.024,flex)
    loop('Cushion',.197,x,-.014,.076,.085,.037,flex)
    for i in range(7):box('Tread',(x,-.067+i*.042,.015),(.112 if i in (0,6) else .142,.036,.026),black,.005)
    for i in range(5):box('Cord',(x,.137-i*.015,.117+i*.015),(.088,.011,.012),dark,.003,(0,0,s*.213*(1 if i%2 else -1)))
    # Arms are built vertically for analytical two-link posing
    x=s*.225
    tag('Upper'+suf,x,0,1.425)
    loft('Field blouse',[(1.074,x,0,.061,.061),(1.1,x,0,.077,.074),(1.123,x,.002,.08,.083),(1.172,x,0,.077,.081),(1.2,x,0,.086,.083),(1.225,x,0,.076,.085),(1.266,x,0,.087,.091),(1.309,x,0,.089,.092),(1.372,x,0,.092,.092),(1.405,x,0,.1,.112),(1.444,x,0,.097,.097),(1.472,x,0,.078,.074),(1.489,x,0,.038,.042)],cloth,15,.008)
    loop('Arm band',1.356,x,0,.097,.099,.049,green)
    box('Shoulder reinforcement',(x+s*.081,0,1.327),(.049,.147,.169),dark,.02)
    box('Badge',(x+s*.108,0,1.321),(.01,.114,.11),plate,.007)
    for i in (-1,1):
        strap('Chevron',(x+s*.115,i*.041,1.326),(x+s*.115,0,1.351),.012,.004,white,(1,0,0))
        strap('Chevron',(x+s*.115,i*.041,1.294),(x+s*.115,0,1.319),.012,.004,yellow,(1,0,0))
    tag('Fore'+suf,x,0,1.103)
    # Gathered sleeves with tension seams that travel into each elbow crease.
    levels=[(.805,.044),(.823,.047),(.841,.046),(.858,.052),(.878,.051),(.892,.061),(.907,.06),
        (.92,.056),(.931,.062),(.949,.061),(.966,.063),(.979,.068),(.989,.063),(1.005,.072),
        (1.026,.07),(1.037,.074),(1.048,.067),(1.062,.073),(1.076,.067),(1.09,.076),(1.112,.065),(1.139,.049)]
    def sleeve(i,j,raised=0):
        a=j*2*pi/18.
        z,r=levels[i]
        amplitude=min(1,max(0,(z-.86)*13))*(.9+.17*cos(4*a+1))
        press=(.0021*sin(5*a+7*z)+.0018*sin(7*a-19*z)+.0036*cos(a*3+z*26))
        bias=amplitude*(.012*sin(2*a+8*z)+.008*cos(a*3-15*z))
        rw=r+press+raised
        return (x+cos(a)*rw,sin(a)*(rw*1.02),z+bias)
    rows=[];shades=[]
    for i,(z,r) in enumerate(levels):
        rows.append([sleeve(i,j) for j in range(18)])
        occlude=.58 if i in (2,7,9,12,16,18) else .93
        shades.extend(occlude*(1+.16*sin(i*.63+j*2.01)) for j in range(18))
    rings('Sleeve / compression creases',rows,cloth,shades)
    for j in (1 if s>0 else 8,13):
        curve('Rolled seam',[sleeve(i,j,.0014) for i in range(3,20)],.00265,dark,6)
        for k in range(4,18,2):
            a=V(sleeve(k,j+.15,.002));b=V(sleeve(k+1,j+.15,.002))
            tube('Lock stitch',a.lerp(b,.15),a.lerp(b,.76),.00077,pleat,4)
    for j in range(2):
        a=1.11-j*.033
        p=(x+s*.068,-.021,a)
        box('Elbow / fastener',p,(.011,.041,.012),flex,.003,(.13,0,-s*.26))
    oval('Elbow',(x,-.047,1.096),(.074,.048,.081),rubber)
    loop('Cuff',.84,x,0,.053,.054,.043,dark,.99)
    loop('Cord',.858,x,0,.054,.055,.006,pleat)
    loop('Closed edge',.82,x,0,.054,.055,.006,green)
    for i in range(5):
        p=(x+s*.054,-.018+i*.009,.842)
        box('Tab / rib',p,(.004,.0045,.023),flex,.001)
    box('Tab',(x+s*.054,0,.848),(.019,.057,.026),green,.003)
    if s==-1:
        loop('Watch band',.906,x,0,.067,.069,.045,rubber)
        box('Comms face',(x-.063,0,.906),(.029,.079,.071),flex,.008)
        box('Readout',(x-.079,0,.906),(.007,.065,.055),glass,.003)
        # Recesses carry a live chamber indicator and three independently lit pips.
        for j in range(4):box('Meter',(x-.083,.016-.01*j,.896),(.002,.007,.022),rubber)
        box('Charge slot',(x-.083,.001,.922),(.002,.04,.005),rubber)
        for sgn in [-1,1]:
            box('Switch guard',(x-.078,sgn*.036,.911),(.009,.004,.023),dark,.0014)
    # The skinned hand assets have their own real phalanx chains in glove.py.
    tag('Glove'+suf,0,0,0)
    pivots['Cuff'+suf]=(s*.026,-.081,-.017)
    pivots['Index'+suf]=pivots['Grip'+suf]=(0,0,0)
# All grip and vest sockets are metric.
out=root.parent/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Art'
finish(scene.objects,.092,19)
export(out/'Operator.bytes',pivots)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Officer.blend'),compress=True)
# Fade small bright detail at distance. Keep the three slot sockets, stance and
# remote body dimensions identical. Distance modifiers never enter the .blend.
world=[]
for ob in scene.objects:
    if ob.type!='MESH' or ob.hide_render:continue
    importance=ob.get('part')=='Light' or ob.name.startswith(('Lens','Outlet face','Lamp bevel','Readout'))
    if not importance and max(ob.dimensions)<.046:continue
    if not importance and min(ob.dimensions)<.0029:continue
    for modifier in ob.modifiers:
        if modifier.type=='BEVEL':modifier.show_viewport=False
    if len(ob.data.polygons)>19:
        mod=ob.modifiers.new('Distance','DECIMATE')
        mod.ratio=.49 if importance else .285
    world.append(ob)
bpy.context.view_layer.update()
export(out/'WorldOperator.bytes',pivots,objects=world)

