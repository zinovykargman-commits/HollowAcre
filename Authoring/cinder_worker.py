"""Cinder Vale public works emergency gear. Metric, Z up, +Y forward.
Run in a clean Blender process. Short stance and gait are driven in Patients.cs.
"""
import pathlib, sys
from math import asin
sys.path.insert(0,str(pathlib.Path(__file__).resolve().parent))
from kit_forms import *

ochre=color("Polyurethane | drained ochre","966222",.69)
brick=color("Polyurethane | red oxide","963b21",.62)
rust=color("Aged vinyl | rust","763220",.66)
oil=color("Oilskin | saturated","542f21",.38)
navy=color("Work twill | ultramarine","293844",.88)
grey=color("Wellington | graphite","242827",.53)
heel=color("Lug rubber","121717",.86)
latex=color("Nitrile | slate","424f50",.52)
cord=color("Collar | moss","4b4a39",.87)
pearl=color("High viz | bead tape","aaa991",.29)
lime=color("Safety margin","b4a540",.9)
shell=color("Shell | amber","e1a733",.35)
bone=color("Shell | chalk","bcb89d",.4)
rim=color("Smoked rubber","232323",.68)
mask=color("Half mask | indigo","434851",.42)
screen=color("Curved polycarbonate | smoke","342d21",.06)
flash=color("Glass edge","b09c76",.23)
pad=color("Sterile dressing","a5987c",.89)
stain=color("Dried dressing","673126",.86)
crease=color("Cockle | sienna","713124",.75)

# Offset fabric ridges follow the cut of the seams. Finish bakes cloth cavity.
def coat(n,levels,m,k=18,tight=.005,skew=.0):
    rows=[];lights=[]
    for r,(z,x,y,w,d) in enumerate(levels):
        row=[]
        for i in range(k):
            a=2*pi*i/k
            q=.53*sin(a*3+z*15)+.33*cos(a*5-z*20.7)+.18*sin(8*a+z*31)
            f=tight*q
            zz=z+skew*cos(a+.47*z)+tight*.66*sin(2*a+z*12)
            row.append((x+(w+f)*cos(a),y+(d+f)*sin(a),zz))
            lights.append(max(.35,.89+q*.13+.095*cos(a*2+z*43)+rng.uniform(-.06,.06)))
        rows.append(row)
    return rings(n,rows,m,lights)

def tape(n,z,x,y,w,d,h,dye=lime,slant=.002):
    coat(n+' margin',[(z-h*.5,x,y,w,d),(z+h*.5,x,y,w+.002,d+.003)],dye,16,.0015,slant)
    coat(n+' return',[(z-h*.29,x,y,w+.003,d+.004),(z+h*.29,x,y,w+.004,d+.005)],pearl,16,.0014,slant)

tag('Waist',0,0,.928)
coat('Bib seat',[(.779,0,0,.092,.067),(.838,0,-.008,.154,.112),(.911,0,-.01,.18,.142),(.985,0,0,.174,.12),(1.051,0,0,.141,.094)],navy,18,.007)
for alt in range(2):
    tag('Coat'+str(alt),0,0,1)
    dye=ochre if alt else brick
    edge=oil if alt else rust
    coat('PVC foul weather jacket',[(.901,0,-.01,.204,.147),(.928,0,-.01,.205,.155),(.963,.004,-.013,.192,.137),
       (.988,0,-.01,.192,.147),(1.018,0,-.01,.172,.121),(1.043,0,-.01,.164,.12),(1.077,0,-.01,.182,.138),
       (1.107,-.004,0,.182,.133),(1.147,0,0,.175,.129),(1.178,.002,0,.182,.135),(1.229,0,0,.189,.142),
       (1.274,0,0,.207,.146),(1.325,0,0,.209,.15),(1.396,0,0,.211,.14),(1.449,0,0,.188,.118),
       (1.474,0,-.003,.122,.109),(1.493,0,-.008,.091,.084)],dye,22,.009,.006)
    coat('Folded hem',[(.899,0,-.01,.204,.155),(.924,0,-.01,.209,.157)],edge,20,.006,.006)
    loop('Black rubber belt',1.027,0,-.004,.192,.152,.055,grey)
    tape('Class II torso',1.178,0,0,.193,.148,.062,lime,-.007)
    box('Belt link',(.009,.15,1.027),(.078,.02,.055),metal,.007)
    for side in (-1,1):
        strap('Storm flap piping',(side*.014,.154,1.084),(side*.014,.16,1.434),.007,.009,edge)
        for a,b in zip([(side*.114,.127,1.195),(side*.123,.131,1.36),(side*.131,.103,1.44),(side*.127,.013,1.475),(side*.131,-.096,1.445)],
                       [(side*.123,.131,1.36),(side*.131,.103,1.44),(side*.127,.013,1.475),(side*.131,-.096,1.445),(side*.11,-.136,1.19)]):
            strap('Bound reflective brace',a,b,.052,.012,lime,(0,0,1) if abs(a[2]-b[2])<.05 else (0,1,0))
            strap('Retroreflective silver',a,b,.032,.014,pearl,(0,0,1) if abs(a[2]-b[2])<.05 else (0,1,0))
        box('Gusseted pocket',(side*.092,.124,1.092),(.11,.045,.094),edge,.013,(0,0,-side*.35))
        box('Pocket envelope',(side*.092,.143,1.117),(.11,.026,.045),dye,.009,(0,0,-side*.35))
    box('Storm placket',(0,.153,1.268),(.035,.022,.369),dye,.008)
    for j in range(5):tube('Press stud',(0,.163,1.121+j*.073),(0,.168,1.121+j*.073),.005,metal,6)
    box('Sewn badge',(-.058,.161,1.323),(.083,.01,.041),navy,.003,(0,0,.19))
    for j in range(2+alt):box('Trade',(-.072+.016*j,.168-.002*j,1.323),(.009,.004,.022),white,.001)
    coat('Rolled hood',[(1.388,0,-.04,.12,.128),(1.429,0,-.052,.155,.151),(1.47,0,-.045,.151,.14),(1.496,0,-.04,.128,.129),(1.525,0,-.032,.115,.115),(1.54,0,-.023,.091,.096)],edge,18,.007)
    loop('Padded stand collar',1.486,0,0,.116,.127,.076,cord,.92)
    curve('Drawcord',[(-.08,.105,1.485),(-.062,.138,1.465),(-.042,.168,1.425)],.004,dark,6)
    # A scuffed four-gas meter with steel belt bail and coiled lead.
    cx=.082 if alt else .09
    box('Monitor case',(cx,.151,1.334),(.077,.046,.116),grey,.009,(0,0,-.21))
    box('Monitor boot',(cx+.004,.17,1.329),(.073,.017,.088),ochre if alt else oil,.005,(0,0,-.21))
    box('Four gas LCD',(cx+.006,.18,1.341),(.051,.006,.035),glass,.003,(0,0,-.21))
    for k in range(3):
        box('Readout',(cx-.009+.016*k,.187-.004*k,1.341),(.008,.002,.017-.004*k),web,.001)
        tube('Button',(cx-.014+.021*k,.184-.004*k,1.308),(cx-.012+.021*k,.19-.004*k,1.308),.006,med if k==0 else flex,7)
    for k in range(5):
        box('Sensor port',(cx+.004,.177,1.368+.004*k),(.041,.007,.002),black)
    curve('Retention cord',[(cx-.036,.163,1.348),(.037,.174,1.298),(.067,.197,1.241),(.126,.169,1.269),(.139,.144,1.324)],.004,flex,6)
    for x in (-.128,.128):
        box('Belt keeper',(x,.113,1.025),(.031,.022,.078),flex,.003,(0,0,-.54 if x>0 else .54))
    box('Tool pouch',(-.183,-.03,1.023),(.064,.114,.152),navy,.012,(0,-.07,.18))
    box('Tool pouch flap',(-.211,-.038,1.056),(.032,.119,.064),grey,.007,(0,-.07,.18))
    for i in range(2):
        tube('Harness stud',(-.232,-.067+i*.057,1.045),(-.226,-.067+i*.057,1.045),.006,buckle,7)
    if not alt:
        # The fitter has a loop of braided retrieval cord on the hip.
        for k in range(3):
            curve('Retrieval cord',[(.151,.071,1.054),(.207,.072,.98+k*.002),(.228,.04,.861+k*.012),(.225,-.054,.81+k*.012),(.212,-.108,.858+k*.012),(.179,-.095,1.038)],.0068,cord,7)
        strap('Lifeline keeper',(.193,.002,.826),(.217,-.011,.89),.033,.035,rust,(1,0,0))
    else:
        box('Radio boot',(.123,-.106,1.041),(.098,.069,.172),dark,.01,(0,0,.693))
        tube('Rubber whip',(.134,-.126,1.103),(.175,-.152,1.324),.005,flex)
    # Masks are mandatory in a confined air space. Individual helmets, brow
    # ribs and filter fittings keep the two workers readable at a distance.
    tag('Head'+str(alt),0,0,1.604)
    cap=shell if alt else bone
    coat('Neoprene hood',[(1.455,0,-.009,.069,.059),(1.518,0,-.014,.091,.085),(1.57,0,-.011,.096,.109),(1.639,0,-.014,.106,.12),(1.714,0,-.021,.093,.093)],grey,18,.004)
    loft('Safety dome',[(1.676,0,-.011,.122,.146),(1.698,0,-.014,.123,.145),(1.746,0,-.017,.114,.13),(1.784,0,-.019,.08,.105),(1.804,0,-.022,.043,.061),(1.81,0,-.027,.012,.022)],cap,20)
    loft('Brim',[(1.67,0,.007,.132,.174),(1.68,0,.01,.133,.181),(1.689,0,.002,.125,.153)],cap,24)
    loop('Sweatband',1.666,0,-.009,.119,.144,.016,rim)
    for j in (-1,0,1):
        x=j*.043
        curve('Dome rib',[(x,-.136,1.715),(x,-.116,1.765),(x,-.068,1.799),(x,.031,1.799),(x,.08,1.773),(x,.111,1.728)],.011,cap,7)
    box('Service number plate',(0,.131,1.721),(.059,.006,.039),navy,.004,(-.26,0,0))
    for j in range(alt+1):box('Grade',(-.006*alt+j*.013,.135,1.721),(.007,.003,.026),pearl,.001,(-.26,0,0))
    for side in (-1,1):
        tube('Ear cup',(side*.095,-.025,1.611),(side*.137,-.024,1.611),.058,rim,12)
        tube('Defender shell',(side*.135,-.025,1.611),(side*.146,-.025,1.611),.047,cap,11)
        strap('Helmet bracket',(side*.145,-.025,1.619),(side*.121,-.045,1.705),.018,.007,metal,(1,0,0))
    if alt:
        loop('Inspection lamp strap',1.708,0,-.012,.123,.154,.029,grey,.978)
        box('Cell mount',(0,-.161,1.686),(.111,.034,.065),grey,.009)
        box('Lamp switch',(.118,.004,1.715),(.034,.061,.041),rust,.005)
        box('Lamp body',(0,.146,1.711),(.113,.038,.049),flex,.009)
        for j in (-1,1):
            for z,radius,m in [(.158,.023,metal),(.169,.021,flex),(.176,.017,glass),(.18,.012,sheen)]:
                tube('Inspection lamp',(j*.028,z-.008,1.711),(j*.028,z,1.711),radius,m,12)
        curve('Feed lead',[(.045,-.173,1.712),(.119,-.042,1.721),(.132,.009,1.724)],.005,rim)
    else:
        for i in (-1,1):
            strap('Visor check band',(i*.094,.085,1.701),(i*.122,.023,1.701),.017,.006,med,(0,0,1))
    # One curved wraparound shield with a tapered bridge and rubber bead.
    for count,dye2,v,u in [(15,rim,.137,.049),(15,screen,.145,.038)]:
        rows=[]
        for iz in (-1,-.33,.4,1):
            row=[]
            for j in range(count):
                a=(j/7-1)*1.33
                row.append((.119*sin(a),v*cos(a)-.005+.003*cos(iz*1.6),1.621+u*iz+.015*max(0,-iz)*exp(-a*a*24)))
            rows.append(row)
        obj('Goggles',[p for row in rows for p in row],[(k*count+j,(k+1)*count+j,(k+1)*count+j+1,k*count+j+1) for k in range(3) for j in range(count-1)],dye2)
    for side in (-1,1):
        curve('Goggle edging',[(side*.013,.141,1.654),(side*.058,.125,1.655),(side*.098,.078,1.654)],.0024,flash,5)
    for i in (-1,1):
        strap('Visor corner',(i*.107,.061,1.638),(i*.104,.073,1.604),.012,.009,rim,(i,0,0))
        curve('Mask tie',[(i*.061,.142,1.542),(i*.099,.081,1.556),(i*.116,.017,1.607)],.009,dark,7)
        # One scraped corner and different edge abrasions on the two masks.
        tracks=[(.075,1.632,-.014,.008),(.073,1.627,-.006,.005),(.059,1.641,-.004,.003)] if i==(-1 if alt else 1) else [(.085,1.636,.009,-.012)]
        for x,z,dx,dz in tracks:
            def scar(u):
                px=i*(x+u*dx)
                return (px,.145*cos(asin(px/.119))-.002,z+u*dz)
            strap('Visor wear',scar(0),scar(1),.00061,.00077,plate)
    loft('Moulded half mask',[(1.46,0,.082,.041,.041),(1.485,0,.088,.068,.071),(1.54,0,.101,.082,.084),(1.573,0,.106,.057,.068),(1.611,0,.113,.024,.041)],mask,15)
    tube('Exhale diaphragm',(0,.173,1.526),(0,.2,1.526),.032,rim,12)
    for j in range(-2,3):box('Vent',(0,.201,1.527+j*.009),(.048-.004*abs(j),.004,.0034),metal)
    for side in (-1,1):
        for start,end,rad,dye3 in [(.057,.08,.041,rim),(.077,.117,.043,pad),(.116,.122,.044,rim)]:
            tube('Dust cartridge',(side*start,.116+.48*(start-.057),1.523),(side*end,.116+.48*(end-.057),1.523),rad,dye3,12)

for side,suffix in ((-1,'.L'),(1,'.R')):
    x=side*.101
    tag('Leg'+suffix,x,0,.928)
    coat('Work breeches',[(.431,x,0,.061,.068),(.478,x,.009,.08,.095),(.523,x,.01,.091,.099),(.547,x,0,.095,.104),(.582,x,0,.085,.093),(.609,x,0,.094,.107),(.67,x,.002,.099,.105),(.74,x,-.006,.109,.118),(.837,x,-.014,.113,.136),(.91,x,-.011,.105,.113),(.958,x,-.01,.075,.073)],navy,14,.008,.007)
    strap('Pressed leg seam',(x+side*.098,0,.563),(x+side*.108,-.019,.845),.017,.009,grey,(1,0,0))
    box('Rivet pocket',(x+side*.098,-.004,.702),(.047,.117,.166),navy,.021)
    box('Shaped flap',(x+side*.119,.003,.741),(.027,.118,.061),dark,.012)
    tag('Calf'+suffix,x,0,.501)
    coat('Double knee',[(.294,x,0,.067,.065),(.376,x,0,.088,.088),(.421,x,-.01,.081,.091),(.443,x,-.017,.099,.093),(.471,x,-.01,.085,.088),(.512,x,.008,.092,.097),(.548,x,0,.062,.073)],navy,13,.007)
    loft('Welly shank',[(.078,x,0,.064,.083),(.132,x,0,.069,.09),(.172,x,.003,.072,.092),(.195,x,.003,.069,.079),(.257,x,-.012,.077,.092),(.36,x,-.013,.087,.104),(.407,x,-.003,.093,.099)],grey,15,.004)
    loop('Top roll',.399,x,-.003,.096,.105,.026,heel)
    tape('Boot tape',.339,x,-.007,.087,.103,.036)
    tag('Shoe'+suffix,x,0,.097)
    loft('Steel cap',[(.022,x,.054,.071,.147),(.048,x,.058,.076,.157),(.078,x,.06,.079,.15),(.105,x,.049,.077,.142),(.124,x,.024,.069,.119),(.168,x,-.009,.067,.086),(.187,x,-.01,.063,.071)],grey,18)
    loop('Sole',.037,x,.054,.079,.161,.039,heel)
    for j in range(7):box('Lug',(x,-.071+j*.04,.016),(.103 if j in (0,6) else .141,.031,.029),rim,.003,(0,0,side*.106))
    x=.216*side
    tag('Bicep'+suffix,x,0,1.394)
    coat('Waterproof sleeve',[(1.059,x,0,.053,.051),(1.082,x,0,.065,.075),(1.104,x,0,.077,.083),(1.148,x,0,.071,.083),(1.172,x,0,.078,.09),(1.201,x,0,.077,.081),(1.237,x,0,.073,.085),(1.279,x,0,.083,.081),(1.327,x,0,.083,.094),(1.364,x,0,.089,.104),(1.401,x,0,.086,.098),(1.439,x,0,.073,.079),(1.46,x,0,.046,.053),(1.467,x,0,.014,.019)],rust,14,.007,.011)
    tape('Sleeve tape',1.297,x,0,.089,.096,.053,lime,.009*side)
    tag('Arm'+suffix,x,0,1.088)
    coat('Rolled storm cuff',[(.858,x,0,.048,.059),(.886,x,0,.063,.071),(.928,x,0,.069,.065),(.969,x,0,.059,.069),(1.009,x,0,.079,.078),(1.047,x,0,.072,.079),(1.066,x,0,.08,.082),(1.095,x,0,.065,.072),(1.129,x,0,.039,.041)],rust,14,.007,.011)
    coat('Gauntlet',[(.783,x,0,.036,.041),(.813,x,0,.038,.044),(.853,x,0,.049,.056),(.884,x,0,.055,.059),(.935,x,0,.066,.073)],latex,13,.004)
    loop('Cuff seal',.932,x,0,.072,.075,.021,rim)
    if side<0:
        for j in range(5):
            coat('Dressing',[(.962+.018*j,x,0,.08,.085),(.991+.018*j,x,0,.084,.089)],stain if j==2 else pad,12,.005,.015*cos(j))
        for j in range(3):
            x1=x-.068+j*.014
            curve('Pressure stain',[(x1,.055,.979-.004*j),(x1+.015,.074,1.004),(x1+.027,.086,1.047-.006*j)],[.004,.012,.004],stain,6)
    tag('Hand'+suffix,x,0,.801)
    loft('Work glove',[(.677,x,.009,.022,.04),(.708,x,.002,.028,.051),(.742,x,0,.031,.05),(.771,x,0,.027,.041),(.821,x,0,.031,.035)],latex,11,.002)
    for j in range(4):
        yy=.041-j*.025;v=.608+.007*abs(1-j)+(.016 if j==3 else 0)
        curve('Fingertip',[(x,yy,.702),(x-side*.008,yy,.663),(x-side*.026,yy,v+.009),(x-side*.043,yy,v)], [.014,.014,.012,.009],grey,7)
    curve('Opposed thumb',[(x-side*.018,.028,.758),(x-side*.039,.051,.728),(x-side*.052,.056,.689),(x-side*.058,.048,.676)],[.019,.018,.014,.011],grey,8)
# The replacement dressing and locking tab are independent pieces. Their
# pivots sit at the distal edge so the cloth can advance up the forearm.
# Offset the clean kit on the layout board to avoid baking it into the cuff.
x=-.874
ivory=color("Pressure wrap | untreated","9e9984",.846)
weave=color("Pressure wrap | hem","827c68",.877)
tag('Wrap',x,0,.946)
coat('Absorbent pad',[(.946,x,0,.084,.088),(.963,x,0,.091,.098),(1.013,x,0,.094,.099),(1.058,x,0,.09,.096),(1.071,x,0,.086,.095)],weave,16,.0018,.002)
for k in range(6):
    h=.945+.019*k
    coat('Stretch gauze',[(h,x,0,.092,.098),(h+.006,x,0,.096,.101),(h+.023,x,0,.095,.101),(h+.027,x,0,.094,.1)],ivory,17,.00175,.0045*sin(k*.85))
    if k in [1,4]:
        loop('Medical selvedge',h+.013,x,0,.098,.103,.004,grey)
tag('Lock',x,0,1.012)
loop('Elastic pressure strap',1.012,x,0,.101,.106,.038,cord)
for s in [-1,1]:
    box('Buckle hinge',(x+.038*s,.105,1.012),(.018,.02,.048),rim,.004)
    box('Grip edge',(x,.111,1.012+.019*s),(.069,.01,.008),metal,.002)
box('Buckle tongue',(x,.113,1.012),(.043,.008,.029),ochre,.003)
for s in (-1,0,1):
    box('Release knurl',(x+.009*s,.118,1.012),(.004,.004,.021),rust)
out=root.parent/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Art'
finish(scene.objects,.074,16)
export(out/'Works.bytes',pivots)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Works.blend'),compress=True)
far=[]
for ob in scene.objects:
    if ob.type!='MESH' or ob.hide_render:continue
    if max(ob.dimensions)<.033 or ob.name.startswith(('Press stud','Grade','Vent','Lug','Drawcord','Trade','Dome rib')):continue
    for modifier in ob.modifiers:
        if modifier.type=='BEVEL':modifier.show_viewport=False
    if len(ob.data.polygons)>32:
        d=ob.modifiers.new('Shadow distance','DECIMATE')
        d.ratio=.437
    far.append(ob)
bpy.context.view_layer.update()
export(out/'WorldWorks.bytes',pivots,objects=far)
