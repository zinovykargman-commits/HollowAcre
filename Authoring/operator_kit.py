"""Field operator, weatherproof load bearing kit. Z up, Y facing forward."""
import sys, pathlib
sys.path.insert(0,str(pathlib.Path(__file__).resolve().parent))
from kit_forms import *
# Stitch and pad modules use radiused cross-sections. Wrist and magazine
# pivots stay fixed in bind space when pieces gain extra detail.
def case(n,p,sz,mat,soft=.49,wrinkle=.0012):
    x,y,z=p;w,d,h=[v*.5 for v in sz];rows=[];tone=[]
    for k,(zz,e) in enumerate([(-1,.7),(-.928,.921),(-.714,1),(.29,.996),(.7,.992),(.93,.91),(1,.7)]):
        row=[]
        for j in range(16):
            a=2*pi*j/16;cb=cos(a);sb=sin(a)
            v=wrinkle*(sin(a*3+5*zz)+.57*cos(a*5-zz*2))
            row.append((x+math.copysign(abs(cb)**soft,cb)*(w*e+v),y+math.copysign(abs(sb)**soft,sb)*(d*e+v),z+h*zz+v))
            tone.append(.96+.037*cos(a*4+4*zz)-(.15 if k==0 else 0))
        rows.append(row)
    return rings(n,rows,mat,tone)
def panel(n,p,w,h,thickness,curve_y,m,side=0):
    # Convex panel following the knee or outer deltoid. Raised stitching
    # follows the same surface and the welt turns in behind it.
    x,y,z=p;rows=[]
    for j,(v,r) in enumerate([(-1,.48),(-.94,.78),(-.69,.954),(-.15,1),(.43,.992),(.76,.92),(.957,.77),(1,.47)]):
        row=[]
        for k in range(20):
            a=2*pi*k/20
            u=math.copysign(abs(cos(a))**.8,cos(a))*r
            t=math.copysign(abs(sin(a))**.66,sin(a))*thickness-curve_y*(u*u+.52*v*v)
            row.append((x+u*w,y+t,z+h*v) if not side else (x+side*t,y-side*u*w,z+h*v))
        rows.append(row)
    return rings(n,rows,m)
def folds(n,x,shape,mat,seed):
    rows=[];values=[];segments=20
    for k,(z,w,d,cy,v) in enumerate(shape):
        row=[]
        for j in range(segments):
            t=j*2*pi/segments
            q=.0026*sin(3*t+17*z+seed)+.0021*cos(7*t-8*z+seed)
            tuck=.008*sin(2*t+19*z+seed)+.004*sin(4*t-z*3)+.0075*cos(t+3*z)
            row.append((x+cos(t)*(w+q),cy+sin(t)*(d+q),z+tuck))
            values.append(v*(.927+.063*sin(t*3+17*z)+.048*cos(4*t-z*8)))
        rows.append(row)
    rings(n,rows,mat,values)
    for j in (0 if x>0 else 10,15):
        curve(n+' / double fell',[p[j] for p in rows[1:-1]],.0024,dark,5)
    return rows
piping=color('Faded binding','636b5c',.82)
placket=color('Padded polyester','384449',.8)
leather=color('Boot grain','353638',.51)
trim=color('Oxide alloy','777466',.38)
sealcloth=color('Hood | neoprene','1c2528',.8)
ash=color('Grey tape','868777',.81)
rivets=color('Phosphate','25292a',.41)

# Flexible waist and a rigid carrier whose orientation is independent of pitch.
tag('Hips',0,0,.947)
loft('Gusset',[(.805,0,0,.092,.072),(.849,0,0,.161,.115),(.89,0,-.006,.18,.132),(.955,0,0,.175,.135),(1.045,0,0,.157,.118),(1.094,0,0,.146,.111)],cloth,18,.007)
loop('Inner belt',1.003,0,0,.186,.148,.079,dark)
loop('Load belt',1.009,0,0,.19,.153,.049,green)
box('Belt buckle',(0,.153,1.01),(.095,.032,.067),flex,.009)
box('Bridge',(0,.172,1.01),(.069,.014,.041),metal,.004)
for s in (-1,1):
    box('Belt tab',(s*.103,.121,1.006),(.029,.024,.083),web,.003,(0,0,-s*.433))
    case('IFAK' if s<0 else 'Radio battery',(s*.201,.014,.964),(.094,.146,.152),green,.53)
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
case('Plate bag / rear',(0,-.11,1.288),(.333,.131,.397),green)
case('Hydration pack',(0,-.199,1.261),(.294,.134,.369),dark,.55,.004)
case('Pack / expandable pocket',(0,-.248,1.231),(.237,.066,.233),green,.43,.002)
case('Roll flap',(0,-.254,1.339),(.247,.057,.121),green,.43,.002)
curve('Flap trim',[(-.118,-.27,1.317),(-.106,-.283,1.287),(-.052,-.284,1.279),(0,-.284,1.273),(.06,-.284,1.279),(.104,-.282,1.291),(.119,-.267,1.314)],.0044,piping,6)
for z in (1.158,1.207,1.246):
    for i in (-2,-1,0,1,2):
        n=i*.041
        y=-.285+abs(i)**2*.0019
        box('Rear lash',(n,y,z),(.039,.009,.021),web,.002,(0,0,i*.054))
        box('Fold',(n-.017,y-.005,z),(.002,.003,.02),green)
for s in (-1,1):
    curve('Panel zip',[(s*.114,-.253,1.135),(s*.12,-.262,1.157),(s*.123,-.264,1.267),(s*.111,-.267,1.344)],.0056,dark,6)
    curve('Ear loop',[(s*.123,-.226,1.374),(s*.09,-.264,1.411),(s*.051,-.247,1.421),(s*.005,-.244,1.425)],.009,web,7)
    box('Roll top buckle',(s*.077,-.291,1.308),(.044,.021,.048),rubber,.006)
    box('Clasp bridge',(s*.077,-.303,1.313),(.033,.008,.011),trim,.002)
    box('Roll cinch',(s*.077,-.283,1.313),(.024,.01,.147),web,.002)
    for z in (1.163,1.248):
        strap('Compression wrap',(s*.143,-.126,z),(s*.145,-.218,z+.022),.026,.012,green,(1,0,0))
        box('Tension lock',(s*.146,-.226,z+.021),(.014,.036,.031),rubber,.003)

for s in (-1,1):
    if s==-1:loop('Cummerbund',1.194,0,-.004,.193,.154,.163,green,1.062)
    for j in range(3):
        a=V((s*.191,-.011,1.142+j*.048))
        for side in (-1,1):
            b=V((s*.155,side*.116,1.141+j*.048))
            u=V((s*.188,side*.058,1.143+j*.048))
            strap('Side band',a,u,.026,.01,web,front=(1,0,0))
            strap('Side band',u,b,.026,.01,web,front=(1,0,0))
        box('Lockstitch / outer',(s*.199,-.014,1.142+j*.048),(.005,.008,.026),green,.001)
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
    case('Drag loop sleeve',(s*.135,-.202,1.343),(.043,.097,.158),green,.52)
    curve('Drag loop edge',[(s*.147,-.248,1.291),(s*.155,-.247,1.346),(s*.148,-.238,1.4),(s*.141,-.188,1.419),(s*.148,-.156,1.39)],.004,piping,6)
    box('Drag slide',(s*.155,-.208,1.334),(.015,.078,.027),rubber,.003)
    box('Pull ribbon',(s*.162,-.213,1.335),(.007,.04,.018),web,.002)
    box('Pull tab',(s*.134,-.266,1.371),(.03,.021,.076),yellow,.005)
    box('Strobe housing',(s*.112,-.219,1.434),(.046,.073,.027),flex,.003)
    box('Strobe',(s*.112,-.235,1.445),(.022,.024,.013),glow,.003)
box('Patch',(0,.172,1.346),(.142,.012,.046),dark,.005)
for j in range(4):box('IR',(j*.019-.03,.179,1.346),(.011,.004,.018),web if j!=3 else yellow,.001,(0,-.41,0))
for z in (1.255,1.304):
    for s in (-1,1):
        box('Anchor tape',(s*.072,.182,z),(.136,.012,.023),green,.003)
        for i in range(4):
            box('Loop stitch',(s*(.016+.029*i),.19,z),(.003,.0026,.023),web,.0008)
case('Transceiver',(-.197,-.089,1.376),(.058,.083,.149),flex,.316,.0004)
case('Radio pocket',(-.198,-.091,1.353),(.067,.09,.112),green,.43,.001)
for z in (1.323,1.387):box('Radio wrap',(-.23,-.091,z),(.01,.085,.012),dark,.002)
box('Call key',(-.227,-.091,1.426),(.01,.03,.024),rubber,.003)
tube('Channel',(-.188,-.073,1.446),(-.188,-.073,1.463),.009,rivets,8)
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
# The scarf spans the live neck to shoulder joint. A stiff collar stays on
# the jacket and a flexible central insert rolls under the respirator.
tag('Seal',0,0,1.469)
loft('Neck seal',[(1.452,0,0,.088,.093),(1.47,0,0,.09,.088),(1.487,0,0,.081,.079),(1.504,0,0,.086,.085),(1.522,0,0,.08,.077),(1.54,0,0,.087,.079),(1.567,0,0,.087,.084),(1.586,0,0,.084,.079),(1.621,0,0,.088,.083),(1.637,0,0,.079,.074)],sealcloth,18,.0031)
tag('Helmet',0,0,1.659)
oval('Balaclava',(0,-.006,1.651),(.105,.121,.135),flex,18,11)
shellLevels=[(1.654,0,-.034,.116,.12),(1.681,0,-.024,.137,.147),(1.715,0,-.015,.141,.161),(1.758,0,-.013,.132,.151),(1.79,0,-.019,.111,.132),(1.816,0,-.019,.072,.088),(1.823,0,-.023,.04,.042)]
loft('Shell',shellLevels,plate,28,.0002)
loop('Headband',1.718,0,-.015,.143,.165,.029,rubber)
loop('Front rim',1.701,0,-.013,.143,.162,.013,dark)
for s in (-1,1):
    for dir in (1,-1):
        path=[]
        for k,(z,_,y,w,d) in enumerate(shellLevels[2:]):
            a=(.978 if dir==1 else 1.03)+k*.075
            path.append((s*(w+.0025)*cos(a),y+dir*(d+.002)*sin(a),z+.0008))
        curve('Cover / welt',path,.0028,dark,6)
    curve('Crown / tensioner',[(s*.048,.137,1.73),(s*.08,.113,1.743),(s*.107,.081,1.749),(s*.123,.047,1.751),(s*.132,.008,1.749),(s*.132,-.048,1.745)],.004,green,6)
    for j in range(3):
        y=-.068+j*.031
        tube('Accessory stud',(s*.131,y,1.747),(s*.137,y,1.748),.005,trim,7)
for k in (-1,1):
    strap('Counterweight strap',(k*.052,-.155,1.673),(k*.052,-.163,1.752),.023,.021,dark,(0,-1,0))
case('Counterweight case',(0,-.158,1.703),(.133,.047,.063),rubber)
box('Compat tab',(0,-.183,1.694),(.064,.006,.021),green,.001)
# Wraparound respirator lenses, gasketing and bridge
for s in (-1,1):
    for i in range(3):
        pts=[];faces=[];cols=[]
        columns=16 if i==2 else 10;rows=8 if i==2 else 4
        for j in range(columns+1):
            u=j/columns;x=.007+u*.115
            f=.865+.224*math.sin(u*pi)-.37*u**4
            for k in range(rows+1):
                t=k*2/rows-1
                z=1.663+t*(.0512-i*.0066)*f-.012*u+.008*(1-u)**4
                y=.141+.0054*i-.093*u**2.48-.012*t*t
                pts.append((s*x,y,z));cols.append(.42+.58*(.5+.5*t))
                if j<columns and k<rows:
                    a=j*(rows+1)+k;q=(a,a+1,a+rows+2,a+rows+1)
                    faces.append(q if s>0 else q[::-1])
        obj('Amber lens' if i==2 else 'Gasket',pts,faces,[black,rubber,lens][i],True,tints=cols)
    # Bent edge guard and the anchors for the chemical over-goggle.
    def pane(u,t,extra=.00084):
        z=1.663+t*.038*(.865+.224*math.sin(u*pi)-.37*u**4)-.012*u+.008*(1-u)**4
        return (s*(.007+u*.115),.1518-.093*u**2.48-.012*t*t+extra,z)
    for line in (-1,1):
        curve('Armoured lens rim',[pane(u/14,line,.00185) for u in range(15)],.00265,rubber,6)
    for u in (.09,.853):
        a=pane(u,-.874,.0003);b=pane(u,-.874,.0039)
        tube('Lens retainer',a,b,.0043,metal,8)
        tube('Retainer recess',b,(b[0],b[1]+.00082,b[2]),.00198,black,6)
    for u,t,du,dt in ((.814,.31,.086,-.209),(.786,.168,.043,-.081),(.18,-.748,.055,.109)) if s==1 else ((.662,-.726,.061,.144),(.719,-.7,.036,.154)):
        curve('Visor nick',[pane(u,t),pane(u+du*.57,t+.54*dt),pane(u+du,t+dt)],[.00017,.000434,.000118],metal,4)
    curve('Lens catchlight',[(s*.016,.147,1.692),(s*.04,.144,1.689),(s*.061,.132,1.685),(s*.084,.109,1.679)],[.0008,.0019,.0012,.0003],sheen,6)
    curve('Goggle seal',[(s*.019,.138,1.703),(s*.054,.13,1.702),(s*.083,.102,1.699),(s*.105,.071,1.689),(s*.119,.05,1.666)],.0045,flex,7)
    box('Helmet rail',(s*.131,-.012,1.719),(.026,.144,.038),flex,.009)
    for j in range(3):box('Lug',(s*.145,-.06+.045*j,1.722),(.012,.023,.019),metal,.004)
    oval('Ear seal',(s*.117,-.026,1.631),(.034,.065,.079),rubber)
    case('Comms',(s*.14,-.034,1.637),(.048,.106,.13),green,.65,.0003)
    box('Service cover',(s*.168,-.031,1.639),(.01,.069,.068),plate,.006)
    box('Earmuff ID',(s*.174,-.046,1.657),(.004,.018,.013),yellow)
    curve('Band',[(s*.153,-.057,1.638),(s*.163,-.048,1.694),(s*.134,-.056,1.741),(s*.106,-.037,1.778)],.006,metal,7)
    strap('Face seal',(s*.055,.108,1.553),(s*.124,-.012,1.63),.029,.016,dark,(1,0,0),.002)
    strap('Clip',(s*.104,.075,1.626),(s*.129,.004,1.682),.03,.015,flex,(1,0,0),.003)
# The coiled pickup runs from the left ear cup to a sealed mask contact.
curve('Radio line',[(-.162,-.002,1.608),(-.168,.013,1.572),(-.156,.054,1.527),(-.14,.093,1.493),(-.114,.151,1.493),(-.064,.162,1.54),(-.041,.158,1.561)],[.0054,.0049,.0043,.0043,.0043,.0043,.006],flex,8)
tube('Line coupling',(-.169,.006,1.582),(-.163,-.003,1.61),.0092,metal,9)
tube('Signal pickup',(-.051,.16,1.554),(-.037,.157,1.564),.0107,black,9)
tube('Amber seal',(-.049,.16,1.555),(-.046,.159,1.557),.0113,yellow,9)
loft('Breather',[(1.509,0,.082,.052,.039),(1.529,0,.088,.077,.062),(1.574,0,.09,.091,.074),(1.612,0,.096,.078,.067),(1.636,0,.102,.047,.059),(1.667,0,.118,.024,.039)],visor,14)
for s in (-1,1):
    v=V((s*.715,.685,-.116)).normalized();p=V((s*.056,.105,1.559))
    tube('Connection',p,p+v*.044,.046,black,14)
    tube('P100',p+v*.036,p+v*.081,.053,green,17)
    tube('Stripe',p+v*.065,p+v*.075,.054,yellow,17)
    tube('Rim',p+v*.079,p+v*.091,.055,flex,17)
    tube('Inlet',p+v*.091,p+v*.093,.041,black,18)
    tube('Joint gasket',p+v*.027,p+v*.033,.05,rubber,17)
    tube('Rolled lip',p+v*.078,p+v*.084,.055,plate,18)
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
    folds('Twill / thigh',x,[
        (.455,.067,.069,.003,.66),(.497,.083,.09,.004,.78),(.527,.091,.09,.007,.95),
        (.549,.091,.097,.012,.98),(.565,.086,.085,.005,.62),(.584,.097,.102,.004,.93),
        (.596,.089,.097,0,.75),(.614,.096,.106,0,1.02),(.638,.097,.103,-.003,.91),
        (.666,.099,.106,-.003,.95),(.694,.099,.112,-.002,.876),(.719,.102,.111,-.006,.97),
        (.759,.104,.119,-.01,.946),(.793,.106,.122,-.004,.88),(.812,.102,.116,-.001,.79),
        (.831,.11,.121,.002,1),(.85,.103,.119,.009,.83),(.882,.11,.127,.005,.908),
        (.919,.106,.115,0,.86),(.961,.09,.094,0,.66),(.99,.062,.067,0,.63)],cloth,s*.63)
    loop('Thigh sling',.76,x,-.01,.113,.129,.032,flex)
    loop('Pad retainer',.61,x,0,.099,.111,.026,dark)
    case('Cargo gusset',(x+s*.09,-.014,.706),(.081,.169,.202),dark,.52,.0024)
    case('Cargo pouch',(x+s*.106,-.017,.689),(.065,.155,.158),placket,.44,.0031)
    case('Cargo flap',(x+s*.124,-.017,.751),(.044,.163,.067),pleat,.48,.0013)
    for k in (-1,1):
        strap('Side pleat',(x+s*.138,k*.052-.012,.64),(x+s*.14,k*.056-.013,.72),.012,.009,green,(1,0,0))
        box('Press lock',(x+s*.148,k*.042-.014,.728),(.008,.021,.026),rubber,.003)
    strap('Thigh reinforcement',(x-s*.048,.083,.653),(x+s*.062,.084,.7),.013,.008,pleat,(0,1,0))
    tag('Shin'+suf,x,.005,.517)
    folds('Twill / shin',x,[
        (.134,.064,.074,0,.64),(.188,.075,.081,0,.8),(.205,.083,.084,0,.94),
        (.223,.086,.088,0,.88),(.238,.077,.081,-.001,.64),(.251,.085,.09,-.006,1),
        (.274,.078,.083,-.004,.73),(.301,.083,.091,-.012,.96),(.344,.085,.095,-.014,1),
        (.379,.082,.092,-.01,.94),(.407,.084,.091,-.007,.85),(.428,.08,.082,-.003,.61),
        (.452,.086,.086,0,.96),(.467,.078,.084,-.005,.65),(.489,.086,.088,.004,.88),
        (.515,.087,.087,.007,.9),(.549,.078,.077,.005,.83),(.573,.056,.052,0,.65)],cloth,s*.84)
    loop('Pad webbing',.433,x,-.001,.092,.094,.034,flex)
    oval('Knee sleeve',(x,.049,.511),(.091,.061,.117),placket,14,8)
    panel('Knee binding',(x,.105,.515),.09,.11,.025,.045,flex)
    panel('Contoured knee cap',(x,.115,.518),.078,.084,.024,.033,plate)
    for z,radius in [(.477,.044),(.509,.054),(.541,.047)]:
        curve('Knee wear strip',[(x+radius*u,.141-.033*(radius*u/.078)**2-.016*((z-.518)/.084)**2,z+.008*u*u) for u in (-1,-.55,0,.55,1)],[.002,.005,.006,.005,.002],rubber,5)
    for j in (-1,1):
        for k in (-1,1):
            tube('Cap rivet',(x+j*.056,.11,.515+k*.048),(x+j*.056,.121,.515+k*.048),.006,trim,7)
    loop('Gaiter cuff',.194,x,0,.081,.088,.033,dark)
    tag('Boot'+suf,x,0,.105)
    loft('Patrol boot',[(.021,x,.059,.077,.157),(.046,x,.062,.079,.16),(.062,x,.06,.079,.156),(.086,x,.06,.077,.15),(.102,x,.049,.074,.148),(.123,x,.033,.07,.128),(.155,x,.002,.067,.089),(.187,x,-.007,.07,.08),(.222,x,-.011,.068,.071)],leather,18)
    loop('Welt',.045,x,.062,.081,.163,.025,flex)
    loop('Heel stay',.077,x,-.046,.067,.064,.061,rubber,.964)
    loop('Cushion',.185,x,-.015,.075,.085,.033,flex)
    loft('Toe rand',[(.049,x,.135,.068,.088),(.067,x,.136,.07,.088),(.091,x,.138,.063,.077),(.105,x,.134,.054,.062)],rubber,15)
    for i in range(7):
        w=(.052,.066,.073,.063,.069,.069,.048)[i]
        box('Lug',(x,-.075+i*.045,.019),(w*2,.038,.03),black,.004,(0,0,.094*(i%2*2-1)))
    for k in (-1,1):
        curve('Quarter seam',[(x+k*.062,-.043,.087),(x+k*.069,.026,.096),(x+k*.051,.085,.153)],.0036,dark,6)
    for i in range(5):
        y=.156-i*.017;z=.116+i*.014
        a=.043 if i<3 else .041
        v=(1 if i%2==0 else -1)*a
        curve('Braid',[(x-v,y-.006,z-.009),(x,y+.006,z+.001),(x+v,y-.018,z+.011)],.004,flex,6)
        tube('Eyelet',(x+v,y-.026,z+.009),(x+v,y-.016,z+.012),.006,metal,7)
    # Arms are built vertically for analytical two-link posing
    x=s*.225
    tag('Upper'+suf,x,0,1.425)
    folds('Blouse / upper gathers',x,[
        (1.041,.039,.048,.003,.61),(1.071,.064,.064,.004,.77),(1.084,.076,.082,0,.96),
        (1.111,.078,.081,.002,.98),(1.128,.081,.084,.007,.92),(1.15,.072,.076,0,.697),
        (1.168,.081,.084,0,.98),(1.185,.077,.081,0,.721),(1.202,.085,.09,.004,1),
        (1.224,.078,.08,.005,.75),(1.249,.085,.091,-.003,.95),(1.287,.085,.087,0,.791),
        (1.304,.089,.094,0,.959),(1.362,.09,.097,0,.96),(1.392,.091,.099,-.005,.971),
        (1.421,.099,.106,-.004,.975),(1.445,.096,.104,0,.989),(1.471,.078,.086,.001,.93),
        (1.493,.052,.061,0,.83),(1.505,.019,.024,0,.68)],cloth,1.52*s)
    loop('Sleeve tape',1.34,x,-.002,.095,.101,.039,green)
    panel('Velcro / sleeve',(x+s*.086,0,1.32),.078,.083,.016,.026,dark,s)
    panel('Unit patch',(x+s*.1,.002,1.325),.055,.063,.008,.016,plate,s)
    for i in (-1,1):
        for z,m in ((1.335,white),(1.303,yellow)):
            a=(x+s*.101,i*.039,z-.011)
            b=(x+s*.111,0,z+.011)
            strap('Unit chevron',a,b,.011,.005,m,(1,0,0))
    for j in (-1,1):
        curve('Shoulder seam',[(x+s*.044,j*.075,1.438),(x+s*.076,j*.064,1.417),(x+s*.084,j*.057,1.384)],.0024,pleat,6)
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
    if ob.name.startswith(('Knee wear strip','Lug','Braid','Quarter seam','Trade','Side pleat','Knee binding','Latch stitch','Cap rivet','Rear lash','Shoulder seam','Goggle')):continue
    if not importance and max(ob.dimensions)<.046:continue
    if not importance and min(ob.dimensions)<.0029:continue
    for modifier in ob.modifiers:
        if modifier.type=='BEVEL':modifier.show_viewport=False
    if len(ob.data.polygons)>19:
        mod=ob.modifiers.new('Distance','DECIMATE')
        mod.ratio=.47 if importance else .241
    world.append(ob)
bpy.context.view_layer.update()
export(out/'WorldOperator.bytes',pivots,objects=world)
