"""Kestrel A9. Original compact, service-style paired-VR prop."""
import math
import bpy
from surface import *

S='Slide'; F='Frame'; M='Magazine'; T='Trigger'; R='Round'
PIVOTS={
    F:(0,0,0), S:(0,-35,62), M:(0,-5.4,-17), R:(0,7.8,41.5), T:(0,39,29),
    'Muzzle':(0,144.1,65),'MagWell':(0,-5.4,-17),'Offhand':(0,21,0),
    'Ejection':(13.9,18,69),'Grip':(0,0,0),'Sight':(0,-10.75,95.8),'RearSight':(0,-26,95.8),
    'BoltRelease':(-16.4,2,37.2),'SlidePull':(0,-33.5,67),'MagRelease':(-17.6,16.2,15),
    'TriggerTip':(0,35.3,4.8),'MagBase':(0,-18.6,-78.9)
}
def mag_y(z): return -1.8+z*.21256

def upper(detail):
    # The slide is a real three-sided shell. Its undercut, port and front openings
    # remain open when the moving assembly recoils or is pulled rearward.
    section=[(-12.2,47.2),(12.2,47.2),(13.6,49),(13.6,69.2),(12.6,72.5),
             (9.4,77.1),(7.7,78.1),(-7.7,78.1),(-9.4,77.1),(-12.6,72.5),(-13.6,69.2),(-13.6,49)]
    slices=[]
    for y,w,h in [(-51.5,.895,.92),(-49.3,.986,.994),(-45.5,1,1),(125,1,1),(135.2,.965,.991),(140,.845,.927)]:
        slices.append([(x*w,y,62.5+(z-62.5)*h) for x,z in section])
    slide=loft('A9 | Rear serrated slide shell',slices,'slide',S,.45,2,edge='edge2')
    cavity=extrude('Reveal / recoil channel','y',-43,131.8,
          [(-10.7,37),(10.7,37),(10.7,71.8),(9.18,75.21),(-9.18,75.21),(-10.7,71.8)],'shadow','Tools')
    cut(slide,cavity,'Underside channel')
    port=slab('Reveal / oblique ejection port',29,[(-1.6,58.1),(32.3,58.1),(36.6,61.5),(36.6,88),
             (-1.6,88)],'shadow','Tools',x=7.9)
    cut(slide,port,'Ejection window')
    cut(slide,cyl('Reveal / barrel collar','y',(0,138,65),7.94,20,'inner','Tools',24),'Barrel collar')
    cut(slide,cyl('Reveal / guide relief','y',(0,138,52.5),4.03,20,'inner','Tools',18),'Guide relief')
    if detail:
        for sign in (-1,1):
            cuts=[]
            for k in range(8):
                y=-44.6+3.63*k
                cuts.append([(y,50.6),(y+1.74,50.6),(y+6.2,72.4),(y+4.35,72.4)])
            for k in range(6):
                y=94.2+3.92*k
                cuts.append([(y,50.7),(y+1.8,50.7),(y+5.24,68.4),(y+3.48,68.4)])
            tool=pills('Reveal / diagonal slide grips','x',12.75*sign,16*sign,cuts,'inner','Tools')
            cut(slide,tool,'Interrupted aft + fore serrations')
            dark=[]
            for outline in cuts:
                dark.append([(y+.12 if j in (0,3) else y-.12,z+1.2 if j<2 else min(69.5,z-1.2))
                             for j,(y,z) in enumerate(outline)])
            # Cool dark color on the inside of the engraved diagonals.
            pills('Slide | serration troughs','x',sign*12.71,sign*12.78,dark,'shadow',S)
    # Polygonal breech cover nests within the slide tunnel. Interior is solid décor.
    block('Breech | crown',(0,17.5,65),(19.65,34.2,19.5),'chamber',F,1.25,2)
    block('Breech | lateral silver locking face',(10.4,16.4,66.8),(.59,31.6,12.4),'steel',F,.24,1)
    barrel=lathe('Barrel | shadowed bore and crown','y',(0,65),
         [(33,7.0),(36.5,7.5),(45,7.5),(49,7.2),(140.9,7.2),(142.4,7.1),(143.4,6.6),
          (143.4,5.4),(142.4,4.72),(127,4.72),(126.7,1.6),(33,1.6)],'barrel',F,24,closed=True)
    cyl('Barrel | blind bore','y',(0,127.5,65),4.72,1,'inner',F,24)
    tube('Barrel | crown rim','y',(0,65),141.7,143.55,5.3,6.5,'edge',F,24,.28)
    cyl('Recoil | guide','y',(0,114,52.5),3.63,53,'steel',F,16,lip=.5)
    cyl('Recoil | blackened cap','y',(0,140.59,52.5),2.84,.55,'shadow',F,16,lip=.13)
    cyl('Recoil | central boss','y',(0,140.85,52.5),1.9,.32,'edge2',F,14,lip=.12)
    # Rear plate and recessed striker indicator.
    extrude('Slide | rear bridge','y',-52.28,-50.8,
       [(-9,51),(-9,67),(-6.2,72.1),(6.2,72.1),(9,67),(9,51)],'shadow',S,.5,2)
    extrude('Slide | striker cover','y',-52.74,-52.18,
       [(-7.4,53.7),(-7.4,67),(-5.7,70.4),(5.7,70.4),(7.4,67),(7.4,53.7)],'rail',S,.21,1)
    if detail:
        for i in range(5):
            block('Striker | back plate ribs',(0,-52.91,55+i*1.7),(12.9,.4,.60),'steel',S,.14)
        tube('Striker | telltale ring','y',(0,66.2),-53.24,-52.59,1.93,2.78,'barrel',S,14,.16)
        cyl('Striker | telltale','y',(0,-53.0,66.2),1.65,.8,'warn',S,14,.22)
        # Narrow stepped flats under the polished recoil shell and firing port trim.
        for side in (-1,1):
            block('Slide | running rail',(side*11.3,41.0,47.05),(1.48,168,.44),'steel',S,.16)
        slab('Slide | extractor leaf',.67,[(35,61),(57.4,61.4),(61.7,64.8),(58.4,67.7),(36.4,67.7)],
             'steel',S,.21,1,x=13.76)
        socket_screw('Extractor | pin','x',(14.14,52.0,64.66),1.95,.69,'shadow',S,12,'flat')
        glyph('Breech | proof mark','K 9  /  09',(0,17,74.88),3.9,'top','inner',F)
        glyph('Slide | left model','KESTREL   A9',(-13.724,10.6,60.8),6.75,'left','mark',S)
        glyph('Slide | line two','DUTY  SERIES',(-13.728,10.2,55.6),2.86,'left','submark',S)
        glyph('Slide | armory serial','HA - 0716',(13.71,74.8,58.2),3.4,'right','submark',S)
        for i in range(3):
            bar('Slide | service chevrons','x',-13.73,-13.59,(75.2+i*3.33,61),9.4,1.49,71,'submark',S)
        # Small service pins set in the deck behind the port.
        for x in (-4.3,4.3):
            socket_screw('Sight deck | captive pin','z',(x,-15.8,78.17),1.94,.64,'steel',S,12)

def sights(detail):
    # Open center notch. The two dull rear markers frame a single luminous front dot.
    extrude('Sights | rear dovetail','y',-48.4,-29.7,[(-10.1,76.4),(-12,79.6),(-11,80.6),(11,80.6),(12,79.6),(10.1,76.4)],
            'barrel',S,.46,1)
    for side in (-1,1):
        wing=[(side*x,z) for x,z in [(3.13,79.4),(11.71,79.4),(11.71,84.0),(9.64,86.1),(3.13,86.1)]]
        extrude('Sights | notch wing','y',-48.42,-33.6,wing,'rail',S,.33,2)
        cyl('Sights | rear ivory index','y',(side*6.84,-48.54,83.8),1.18,.3,'white',S,12)
        if detail:
            for n in range(3):
                block('Sights | anti-glare rib',(side*7.1,-48.55,80.85+n*.53),(6.82,.22,.13),'shadow',S)
    slab('Sights | front dovetail',8.5,[(112.2,77),(129.5,77),(128,79.36),(116.0,79.36)],'barrel',S,.28)
    slab('Sights | luminous front blade',3.92,[(116.0,78.6),(126.6,78.6),(125.5,85.7),(116,85.7)],'rail',S,.31,2)
    cyl('Sights | front inlay','y',(0,115.84,83.8),1.47,.42,'shadow',S,14)
    cyl('Sights | front phosphor','y',(0,115.58,83.8),1.1,.24,'lamp',S,14)

    # A compact enclosed emitter. Keep the glass and dot in the stereo shader.
    # The iron blade clears the bottom of the optic at an ordinary firing pose.
    slab('R2 | keyed mounting plate',28.4,[(-30.2,77.4),(-29,76.7),(-3.1,76.7),(-2.1,80.7),(-3.2,82.2),(-28.7,82.2)],'shadow',S,.49,2)
    slab('R2 | battery pod',30.4,[(-29.4,81.3),(-3.2,81.3),(-3.2,86.6),(-18.1,86.6),(-28.7,85.35)],'rail',S,.78,2,edge='edge2')
    outer=[(-14.7,84.32),(14.7,84.32),(16.25,87.65),(16.25,99.8),(15.24,103.65),(12.12,106.8),(6,107.93),(-6,107.93),(-12.12,106.8),(-15.24,103.65),(-16.25,99.8),(-16.25,87.65)]
    inner=[(-11.38,87.15),(11.38,87.15),(13.35,88.92),(13.35,99.44),(12.32,102.2),(10.34,103.95),(5.12,104.66),(-5.12,104.66),(-10.34,103.95),(-12.32,102.2),(-13.35,99.44),(-13.35,88.92)]
    ring('R2 | curved impact shroud','y',-24.45,-3.3,outer,inner,'slide',S,.56,2,edge='edge2')
    clear=[(x*.943,95.8+(z-95.8)*.930) for x,z in inner]
    ring('R2 | coated lens seat','y',-13.75,-9.58,inner,clear,'optical',S,.143,1)
    if detail:
        for n in (-1,1):
            block('R2 | ridged gasket',(n*15.22,-16.38,84.05),(.86,21.31,3.28),'shadow',S,.25)
            for j in range(5):
                block('R2 | grips',(n*15.61,-22.58+j*2.97,84.1),(.47,.93,2.49),'grip',S,.19)
            cyl('R2 | emitter control','y',(n*8.365,-29.28,83.39),2.03,.84,'rail',S,14,.15)
            block('R2 | dimmer mark',(n*8.365,-29.77,83.39),(2.18,.16,.4),'white',S)
        block('R2 | brighter mark',(8.365,-29.77,83.39),(.4,.16,2.18),'white',S)
        socket_screw('R2 | recessed trim','x',(16.35,-14.3,92.2),3.06,.79,'steel',S,14,'flat')
        socket_screw('R2 | elevation','z',(0,-16,107.96),3.21,.63,'shadow',S,14,'flat')
        glyph('R2 | series', 'R2',(-16.34,-13.7,93.31),5.44,'left','submark',S)

def lower(detail):
    # Hollow backstrap with taper and a flared heel. The magazine fits inside it.
    outer=[]
    for z,w,depth,shift,r in [(-76.5,33.5,54,-1.25,8.6),(-71.6,33.9,53.8,-1.15,8.7),
         (-67,31.2,49.7,-1.52,8.2),(-43,30.6,49.6,-1.4,8.1),(-24,30.2,50.2,-1.35,8.0),
         (-5,30.1,48.5,-1.7,7.93),(5,29.6,45.3,-2.3,7.8),(14,30.6,46.2,-2.2,7.9),
         (24,30.8,55,-4.1,8.9),(34.8,29.3,61.8,-6.7,8.78)]:
        outer.append(profile('z',z,rounded(0,mag_y(z)+shift,w,depth,r,3)))
    for z in (34.8,0,-72.55,-76.5):
        w,d=(23.5,34.4) if z<-75 else (21.75,31.3)
        outer.append(profile('z',z,rounded(0,mag_y(z),w,d,3,3)))
    loft('Grip | contoured frame with open well',outer,'poly',F,.50,1,edge='edge2',closed=True)
    contour=[(-53.6,43.3),(-52.5,46.65),(129.1,46.65),(132.2,42.9),(132.2,35.6),(129.5,32.3),
              (82.6,32.3),(74,26.0),(65.5,25.4),(60.7,28.2),(30.0,28.4),(24.5,24.7),
              (20.0,8.3),(9.3,5.6),(-9.6,7.4),(-28.6,15.5),(-29.8,25.5),(-36.6,32.8),(-48.3,35)]
    lower=slab('Frame | polymer chassis and dust cover',28.7,contour,'poly',F,1.64,2,edge='edge2')
    cut(lower,slab('Reveal / upper well',22.32,[(mag_y(-8)-16.6,-8),(mag_y(-8)+16.4,-8),
                  (mag_y(55)+16.4,55),(mag_y(55)-16.6,55)],'inner','Tools'),'Open magazine throat')
    # Support web remains outside the channel.
    guard_out=[(11.4,-2.7),(20.4,-10.6),(37.3,-11.4),(60.9,-10.9),(68.8,-8.8),(73.4,-3.9),
               (76.9,13.7),(79.7,29.7),(68.7,32.2),(38,32.3),(19,31.2),(15.7,19.6)]
    guard_in=[(22.3,1.5),(26.2,-3.5),(38,-4.6),(58.6,-4.1),(63.2,-2.3),(66.1,1.8),
              (69.35,14.5),(69.7,22.5),(65.3,26.3),(39.1,26.3),(28.1,24.1),(23.4,17.0)]
    ring('Frame | bowed trigger guard','x',-7.3,7.3,guard_out,guard_in,'poly',F,1.42,2,edge='edge2')
    # Trigger projects into the clear opening without meeting the front strap.
    slab('Trigger | curved blade',8.15,[(34.7,31.5),(43.7,31.5),(44.2,24),(40.1,16.7),(38.7,10.2),(40.4,6.4),
       (43,5.3),(42.3,3.0),(36.8,2.6),(33.8,5.3),(32.9,11.3),(33.3,18.6),(35.9,24.7)],'grip',T,.54,2)
    slab('Trigger | safety paddle',2.7,[(42.9,23.9),(46,24.2),(44.1,17.6),(43.0,10.1),(44.3,6.7),
         (40.1,5.1),(37.5,10.1),(38.8,15.2)],'steel',T,.45,1)
    if detail:
        cyl('Trigger | blade hinge','x',(0,38.6,20.2),1.15,8.6,'steel',T,12,.17)
        for n in range(4):
            z=-.03+n*3.1; y=74.28+n*.61
            slab('Guard | front strap traction',11.5,[(y-2.5,z),(y+.71,z),(y+.88,z+1.14),(y-2.35,z+1.14)],'panel',F,.22)
    # Accessory rail under the dust cover, with visual indexing slots.
    for start,end in ((79,90),(93.8,102.7),(106.55,115.4),(119.2,130.5)):
        extrude('Frame | accessory lug','y',start,end,[(-10.6,33.9),(-12,31.8),(-10,27.9),(10,27.9),
                   (12,31.8),(10.6,33.9)],'panel',F,.43,1)
    block('Frame | recessed rail bridge',(0,104.2,31.62),(17.4,51.2,4.1),'shadow',F,.47)
    # Faint exposed temper lines narrow the broad silhouette.
    for side in (-1,1):
        block('Frame | slide running clearance',(side*12.9,40.9,46.79),(1.3,171.3,.69),'inner',F,.13)
        if detail:
            slab('Frame | front steel bearing',.83,[(84.8,35.5),(127.3,35.5),(129,37.5),
               (129,39.5),(87.7,39.5)],'green',F,.31,x=14.52*side)
            slab('Frame | support-hand scallop',1.45,[(43,32.7),(63.3,32.7),(76.5,35.7),(74.6,39.2),
               (52,39.4),(44.6,37.7)],'panel',F,.45,x=14.6*side)
            for n in range(6):
                bar('Frame | thumb index traction','x',14.94*side,15.83*side,(50+n*3.6,36.3),4.5,.96,66,'poly',F,.15)
            for y,z,r in ((-27.3,39.2,1.86),(30.9,36.3,2.36),(38.6,31.7,1.55)):
                cyl('Frame | pin seat','x',(14.36*side,y,z),r+.36,.38,'shadow',F,14)
                cyl('Frame | captive pin','x',(14.62*side,y,z),r,.72,'steel',F,14,.21)
            slab('Frame | slide catch paddle',2.7,[(-8.12,36.4),(10.1,36.4),(13.6,40.1),(7.7,42.0),
                    (-6.3,42),(-9.7,40)],'slide',F,.38,1,x=side*15.4)
            for n in range(3):
                block('Slide catch | checkering',(side*16.82,.85,37.4+n*1.45),(.64,14.3,.56),'edge2',F,.16)
            cyl('Frame | takedown relief','x',(side*14.57,23.4,41.0),3.2,.71,'shadow',F,14,.22)
            cyl('Frame | takedown boss','x',(side*15.2,23.4,41.0),2.43,1.41,'rail',F,14,.25)
            bar('Frame | takedown line','x',side*15.91,side*16.06,(23.4,41),3.3,.71,21,'inner',F,.07)
    if detail:
        extrude('Frame | magazine catch bezel','x',-16.4,-12.7,oblong(14.7,15.2,12.5,9.4,6),'green',F,.7,1)
        extrude('Frame | magazine catch','x',-18.2,-16.2,oblong(14.7,15.2,10.1,7.0,6),'rail',F,.53,1)
        for j in range(4):
            bar('Magazine catch | serration','x',-18.47,-18.14,(12.4+j*1.52,15.3),4.4,.76,79,'edge2',F,.13)
        cyl('Frame | catch opposite face','x',(15.57,14.7,15.2),3.14,.8,'grip',F,16,.24)

def grip(detail):
    for side in (-1,1):
        contour=[]
        for y,z in [(-16.5,-68.5),(13.8,-68.5),(16.5,-63.9),(16.5,-8.8),(9.5,5.3),
                  (-5.8,12.5),(-13.9,9.5),(-17.5,1.6),(-18.2,-59)]:
            contour.append((mag_y(z)+y,z))
        slab('Grip | surround',2.3,contour,'grip',F,.65,2,x=side*14.76)
        # A shaped inset panel and fine pyramidal texture remain legible at close range.
        field=[]
        for y,z in [(-13.5,-66),(11.9,-66),(14.12,-62),(13.1,-14),(6,1.5),(-7.2,8.6),
                     (-13.0,5.5),(-15.4,-4.1),(-15.4,-60.9)]:
            field.append((mag_y(z)+y,z))
        slab('Grip | inset',.98,field,'panel',F,.36,x=side*15.97)
        if detail:
            stipple=[]
            for row in range(23):
                z=-62.8+row*2.94
                for col in range(9):
                    dy=-12.6+col*2.88+(row%2)*1.35
                    if z>-16.2 and dy>9.5-(z+15)*.60:continue
                    if z>-5.5 and dy<-11:continue
                    if -40.0<z<-21.1 and -10.1<dy<8.9:continue
                    y=mag_y(z)+dy
                    base=[(side*16.39,y+oy,z+oz) for oy,oz in ((-1.14,0),(-.22,-1.22),(1.14,0),(.22,1.22))]
                    stipple.append((base,(side*16.92,y,z)))
            panel_scale('Grip | individually faceted checkering',stipple,'dots',F)
            # Brand medallion is entirely geometric, with a black painted engraved K.
            cy=mag_y(-30.5)-.7
            cyl('Grip | medallion rim','x',(16.53*side,cy,-30.5),8.73,.62,'poly',F,18,.25)
            cyl('Grip | medallion field','x',(16.91*side,cy,-30.5),7.69,.42,'shadow',F,18,.15)
            for n,(a,b) in enumerate((((-3.5,4.4),(-3.5,-4.4)),((-3.5,-.9),(3.6,4.3)),((-1.5,.7),(3.4,-4.3)))):
                line_slab('Grip | kestrel emblem','x',(cy+side*a[0],-30.5+a[1]),(cy+side*b[0],-30.5+b[1]),
                          side*17.02,side*(17.29+n*.055),1.67,'submark',F,.055)
    strap=[]
    for z,dy,w in [(-69,-24.55,13.5),(-54,-25.13,17),(-35,-25.7,17.6),(-12,-25.0,17.4),(0,-23.2,16.3),
                    (10,-23.85,15.5),(20,-28,15.5),(32,-36,17.8)]:
        strap.append(profile('z',z,rounded(0,mag_y(z)+dy,w,5.3,2,2)))
    loft('Grip | replaceable curved backstrap',strap,'grip',F,.37,1)
    if detail:
        for i in range(15):
            z=-64+i*4.0; end=-25.1-.63*math.cos((z+36)*.071) + (max(0,z+14)*.14)
            block('Grip | backstrap ridge',(0,mag_y(z)+end-2.04,z),(13.8,2.25,1.24),'panel',F,.42)
            block('Grip | front strap ridge',(0,mag_y(z)+22.37,z),(14.9,2.89,1.51),'panel',F,.43)

def magazine(detail):
    body=[]
    for z,w,d,r in [(-77.7,19.3,28.3,2.8),(-74.4,19.6,28.5,2.8),(21.8,19.6,28.5,2.8),
                     (29.3,17.8,28,2.8),(35.5,14.4,27.5,2.4),(38.1,13.4,27.1,2.3)]:
        body.append(profile('z',z,rounded(0,mag_y(z),w,d,r,2)))
    loft('Magazine | tapered body',body,'mag',M,.38)
    floor=[]
    for z,w,d,r in [(-82.9,30.1,45,6.2),(-81.3,32.4,48.8,6.3),(-77.6,32.6,50.2,6.4),(-76.88,31.9,49.1,6)]:
        floor.append(profile('z',z,rounded(0,mag_y(z)-.8,w,d,r,3)))
    loft('Magazine | flared floorplate',floor,'grip',M,.25,1)
    extrude('Magazine | floorplate insert','z',-83.27,-82.85,rounded(0,-20.1,23.7,36,5.33,2),'panel',M,.17)
    cyl('Magazine | floorplate lock','z',(0,-30.1,-83.46),2.5,.53,'rail',M,14,.16)
    for side in (-1,1):
        lip=slab('Magazine | feed lip',1.26,[(-6.7,36.1),(4,36.7),(8.1,40.2),(7.18,43.95),
                (-4.9,43.91),(-6.7,42.7)],'steel',M,.29,x=side*5.32)
        if detail:
            y0,z0=mag_y(-63),-63;y1,z1=mag_y(17),17
            for shift in (-9.3,8.8):
                line_slab('Magazine | pressed flank','x',(y0+shift,z0),(y1+shift,z1),9.47*side,10.05*side,1.74,'magdark',M,.19)
            for i in range(8):
                z=14-10.04*i; y=mag_y(z)-1.6
                cyl('Magazine | witness shadow','x',(9.8*side,y,z),1.87,.25,'inner',M,10)
                cyl('Round | witness brass','x',(9.93*side,y,z),1.17,.13,'brass',R,10)
            for n in range(3):
                glyph('Magazine | index',str((n+1)*5),(10.1*side,mag_y(3-n*30)+4.6,3-n*30),3.3,
                     'right' if side==1 else 'left','shadow',M)
    if detail:
        glyph('Magazine | plate number','09',(0,-13.4,-83.45),8.5,'bottom','submark',M)
        for n in range(3):
            block('Magazine | plate bevel tape',(0,-35+n*2.3,-83.38),(14.2,1.07,.39),'grip',M,.12)
    # Cosmetic top cartridge is separate from the magazine for state-dependent visibility.
    shell('Round | brass shell','y',(0,41.5),[(-6.1,4.32),(-5.7,4.69),(-4.75,4.69),(-4.46,4.01),(-3.48,4.01),
               (-3.07,4.59),(12.76,4.53),(13.0,4.36)],'brass',R,16)
    shell('Round | copper cap','y',(0,41.5),[(12.82,4.24),(15.9,4.19),(18.15,3.76),(20.0,2.95),(21.54,1.54),
            (21.9,.6)],'copper',R,16)
    cyl('Round | rear button','y',(0,-6.13,41.5),1.62,.21,'submark',R,12)

def build(detail=True):
    upper(detail);sights(detail);lower(detail);grip(detail);magazine(detail)
    return dict(PIVOTS)
