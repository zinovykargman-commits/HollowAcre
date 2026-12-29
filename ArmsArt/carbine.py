"""Harrier C4. Compact fictional patrol carbine with an open reflex frame."""
import math
import bpy
from surface import *

F='Frame';M='Magazine';R='Round';T='Trigger';B='Bolt';H='ChargingHandle'
PIVOTS={
    F:(0,0,0), B:(0,51,90), H:(0,-55,109.5), T:(0,38,38), M:(0,110,-20), R:(0,104,66.1),
    'Grip':(0,0,0),'Offhand':(0,311,67),'Muzzle':(0,535.5,90),'MagWell':(0,110,-20),
    'Ejection':(19.2,68.6,91.3),'BoltRelease':(-23.5,63.8,68),'MagRelease':(20.6,65.8,54.6),
    'SlidePull':(0,-54.8,109.5),'TriggerTip':(0,37,10.5),'MagBase':(0,129,-112.4),
    'Sight':(0,53,152),'RearSight':(0,31.8,152)
}

def grip(detail):
    rows=[]
    for z,w,d,y,r in [(-83.6,31.9,53,-24.7,7.4),(-80.5,34.9,55.6,-24.1,7.55),
            (-77.9,34,54,-23.8,7.6),(-58,32.8,52.3,-18.6,8.3),(-30,32.8,51.3,-10.0,8.3),
            (-9,31.9,48.6,-3.1,7.1),(6,31.8,45.5,1.6,7.15),(18,31.8,47.6,3.4,7.42),
            (31,30.1,57.3,2.55,6.7),(43.2,27.8,56.9,2,5.8)]:
        rows.append(profile('z',z,rounded(0,y,w,d,r,2)))
    loft('Grip | contoured wrap',rows,'green',F,.61)
    extrude('Grip | heel plate','z',-84.61,-83.12,rounded(0,-24.7,25,44.3,5.2,2),'grip',F,.33)
    slab('Grip | rear web',26,[(-34.11,54.32),(-30.9,39.4),(-26.8,30.6),(-23.1,19.56),
         (-20.3,7.6),(-11,8),(-7,46.8),(-21,51.6)],'green',F,1.5,2)
    for sign in (-1,1):
        panel=[(-41,-75.5),(-8.6,-75.5),(13.1,-7.2),(9.7,4.3),(-7.6,12),(-15.6,8.6),(-24.7,-14.1)]
        slab('Grip | wrap border',2.85,panel,'grip',F,.69,1,x=sign*15.47)
        inset=[(-38.9,-72.5),(-10.6,-72.5),(10.3,-7.8),(7.4,1),(-7.6,8.44),(-13.4,5.6),(-22.05,-15.41)]
        slab('Grip | recess',.91,inset,'panel',F,.31,1,x=sign*16.83)
        if detail:
            relief=[]
            for i in range(16):
                z=-69+i*4.46
                for j in range(6):
                    y=.313*z-13.86+j*4.04+(i%2)*1.9
                    if z>-20 and (y>5.4 or y<-16.5):continue
                    base=[(17.23*sign,y+dy,z+dz) for dy,dz in ((-1.73,0),(-.18,-1.86),(1.73,0),(.3,1.86))]
                    relief.append((base,(17.94*sign,y,z)))
            panel_scale('Grip | raised facets',relief,'dots',F)
    if detail:
        for i in range(10):
            z=-70+i*6
            block('Grip | backstrap ribs',(0,.308*z-25.1,z),(19.3,4.85,1.92),'grip',F,.5)
            block('Grip | finger ribs',(0,.279*z+24.8,z),(17.7,4.1,1.96),'pads',F,.44)
        cyl('Grip | plate lock','z',(0,-14.65,-84.6),4.3,.45,'steel',F,14,.12)
        bar('Grip | heel recess','z',-85,-84.81,(0,-14.65),6.73,1.11,30,'inner')

def stock(detail):
    # Overlapping cheek shell and an open shaped stock web give a distinct negative space.
    cyl('Stock | bridge tube','y',(0,-90,90),14.43,133,'barrel',F,20,1.25)
    block('Stock | tube shoe',(0,-92,74.49),(15.64,115,7.56),'rail',F,1)
    collar=cyl('Stock | ring lock','y',(0,-50,90),18.35,15,'steel',F,20,.66)
    stop=cyl('Stock | stop collar','y',(0,-40,90),19.5,5.5,'shadow',F,20,.72)
    for item in (collar,stop):
        cut(item,block('Reveal / handle passage',(0,-49.2,109.4),(27.2,34.8,10.2),'inner','Tools'),'Handle passage')
    if detail:
        for n in range(3):
            cyl('Stock | clamp annulus','y',(0,-59.5-n*3.41,90),14.77,1.4,'steel',F,18)
        for n in (0,1,3,4,5,6,7):
            theta=n*math.pi/4
            cyl('Stock | castellations','y',(16.93*math.cos(theta),-56,90+16.93*math.sin(theta)),1.98,4.6,'shadow',F,7)
    outer=[(-279,-6),(-249,2.5),(-194,28.9),(-150,54.9),(-131,70.7),(-129,86),
           (-209,93.6),(-263,91),(-278,75),(-280,6)]
    inner=[(-260,9),(-246,15),(-209,35),(-169,58.5),(-164,62.75),(-165,65.2),
           (-205,65.2),(-254,65.2),(-259.2,60),(-261,13.5)]
    web=ring('Stock | tension web','x',-12.4,12.4,outer,inner,'green',F,1.16,1)
    cut(web,extrude('Reveal / sling slot','x',-17.5,17.5,oblong(-266.9,40.25,6.1,31.7,6),'inner','Tools'),'Sling slot')
    web.modifiers.new('Clean slot intersections','WELD').merge_threshold=.000001
    web['join_bevel']=True
    shoulder=[]
    for y,w,h,cz in [(-280,38,37,89),(-269,45.8,41.67,89),(-223,47.1,43.3,88.4),
                     (-177,46.4,41.76,88.6),(-151,45.5,34.55,87.67),(-128,42.4,34.26,87.85),(-114,37.4,33.16,88.36)]:
        shoulder.append(profile('y',y,rounded(0,cz,w,h,11.6,3)))
    loft('Stock | raised cheek comb',shoulder,'olive',F,.84,1)
    pad=[(-290.7,-6.9),(-287.6,19),(-288.1,66.6),(-290.7,98.4),(-288.4,108.1),(-282.1,111.8),
         (-273,109.5),(-271.4,101.1),(-271.7,6.8),(-278.3,-10.7),(-285.5,-11.54)]
    slab('Stock | curved buttpad',38.71,pad,'grip',F,2.7,2)
    for side in (-1,1):
        slab('Stock | cheek joint',2.31,[(-266.1,76.2),(-258.3,72.5),(-139.6,73.8),(-148.5,80.3),(-258.4,81.3)],
              'green',F,.7,x=side*21.6)
        cyl('Stock | QD relief','x',(side*22.39,-239.6,87.72),7.21,2.21,'rail',F,16,.65)
        cyl('Stock | QD cavity','x',(side*23.67,-239.6,87.72),4.95,.64,'inner',F,12)
        if detail:
            for n in range(4):
                bar('Stock | checkered cheek','x',side*19.6,side*23.7,(-215+n*12.5,90.4),
                    14.1,2.9,63,'green',F,.37)
            bar('Stock | lower brace','x',side*12.14,side*13.34,(-210.1,28.8),
                98.6,4.64,28,'olive',F,.49)
            for y,z in ((-278.2,4),(-278.2,92.5)):
                socket_screw('Stock | cheek screw','x',(19.4*side,y,z),3.74,1.56,'steel',F,12)
    slab('Stock | adjustment lever',25.2,[(-196,47.2),(-186,44.8),(-139.5,50.7),
          (-130.4,61.4),(-136.4,67.7),(-193,54.1)],'panel',F,1.31,1)
    cyl('Stock | adjustment pivot','x',(0,-145.35,59.4),4.55,28.14,'steel',F,14,.7)
    if detail:
        for n in range(10):
            z=1.9+n*10.17
            y=-287.33-(max(0,abs(z-47)-18)/26)**1.8*2.7
            block('Stock | pad tread',(0,y,z),(32.24,4.73,3.16),'pads',F,.83)
        for n in range(5):
            block('Stock | lever tread',(0,-185.23+n*6.5,45.77+n*.84),(24.5,3.3,2.41),'grip',F,.44)

def receiver(detail):
    low=[(-38,92),(-34,94),(-19,88),(-11.5,75.8),(36.7,74.3),(94.2,73.4),
         (154.8,72.4),(155.4,55.5),(149.3,45.5),(145,28.8),(71.1,19.8),(63.3,34.5),
         (31,34.5),(25.5,29.4),(-19.3,31.6),(-20.6,45.4),(-31.2,54.2),(-40,55.5)]
    body=slab('Receiver | lower forging',32.3,low,'rail',F,1.39,2,edge='edge2')
    well=[(65.3,20.8),(68.6,55.8),(78,64),(149,65.8),(151.4,37.5),(149.1,26.9),(147,24.1),(69.4,16.56)]
    skirt=slab('Receiver | flared magazine well',39.3,well,'steel',F,1.08,2)
    flare=slab('Receiver | loading bevel',42.7,[(65,20.78),(65.4,14.2),(69.5,11.4),(147.54,19.8),(150.2,22.6),
               (150.5,30.8),(146,31.9),(69.5,23.2)],'rail',F,1.01,2,edge='edge2')
    for i,obj in enumerate([body,skirt,flare]):
        hole=slab('Reveal / magazine well',29.1,[(72,0),(144.3,0),(137.2,89.4),(65.1,89.4)],'inner','Tools')
        cut(obj,hole,'Open lower receiver')
    guardout=[(10,3.7),(17.35,-3.8),(57.9,-4.95),(65.5,-3.5),(73.8,2.81),(74.1,25.1),
              (71,40.6),(22.7,44.4),(16.4,32.4)]
    guardin=[(20.5,8.7),(24,4.2),(55.1,2.62),(60,3.44),(65.4,7.88),(66,22.4),
             (60,33.82),(29,33.7),(23,29.3)]
    ring('Receiver | open winter trigger guard','x',-6.44,6.44,guardout,guardin,'rail',F,1.44,2,edge='edge2')
    slab('Trigger | tapered bow',7.63,[(31.2,38.82),(41.7,39.4),(42,31.7),(38,22.9),(38.6,16.4),
         (43.5,10.88),(42.74,8.3),(36.9,9.1),(32.3,12.34),(30.1,21.82),(32.6,31.12)],'barrel',T,.81,2)
    # Distinct receiver halves with a true right-hand window and shadowed channel.
    section=[(-14.54,69.7),(14.54,69.7),(17.21,72.5),(17.21,97.63),(12.9,104.21),
             (8.85,107.59),(-8.85,107.59),(-12.9,104.21),(-17.21,97.63),(-17.21,72.5)]
    upper=extrude('Receiver | upper forging','y',-38.5,157,section,'slide',F,.68,2,edge='edge2')
    channel=extrude('Reveal / covered bolt channel','y',-32,146,rounded(0,89.1,27.37,28.2,5.2,2),'inner','Tools')
    cut(upper,channel,'Inner channel')
    port=extrude('Reveal / ejection port','x',11.2,24,rounded(68.17,89.25,82.5,19.15,3.8,2),'inner','Tools')
    cut(upper,port,'Open ejection port')
    socket=block('Reveal / charging handle',(0,22,104.67),(13.68,125,7.12),'inner','Tools')
    cut(upper,socket,'Handle clearance')
    slab('Receiver | forward shoulder',36.3,[(133,71.1),(146,67.9),(159,67.7),(164,79.3),(163.4,100.1),(153,104.1),
         (136,100.3)],'rail',F,1.2,1)
    # Cartridge-port lip, hinge lugs and side controls.
    ring('Receiver | port rim','x',16.52,18.5,rounded(68.17,89.25,88.2,23.53,5.21,2),
         rounded(68.17,89.25,82.9,19.52,3.95,2),'rail',F,.32,1)
    slab('Receiver | deflector',11.55,[(8.3,78.5),(18.82,75.3),(24.51,78.1),(24,99.5),(12.49,99.8),
         (6.22,96.23)],'rail',F,1.5,2,x=21.55)
    cyl('Receiver | cover hinge','y',(19,68,76.7),2.5,88.1,'steel',F,12,.41)
    for y in (30,107):
        cyl('Receiver | hinge boss','y',(18.55,y,76.7),3.66,9,'rail',F,12,.35)
    slab('Receiver | port cover',2.72,[(29.21,72.6),(31.9,75.4),(105.1,75.4),(107.45,72.4),(107.36,60.18),
         (104.5,57.9),(32,57.9),(29.21,60.7)],'slide',F,.63,1,x=21.3)
    slab('Receiver | cover impression',.82,[(35.3,62),(35.3,71.9),(101,71.9),(101,62)],'shadow',F,.28,x=22.65)
    block('Receiver | cover latch',(23.42,69.3,64.49),(2.41,23.62,8.5),'steel',F,.67)
    # Carriage is purely cosmetic and moves as one piece behind the port.
    lathe('Bolt | cylindrical carriage','y',(0,89.4),[(-8,10),(-5,11.45),(34,11.45),(38,12.15),(109,12.15),
          (112.21,9.63)],'chamber',B,20)
    block('Bolt | visible slide face',(11.66,75.4,89.6),(3.02,64.58,13.44),'steel',B,.83,2)
    for i in range(3):
        cyl('Bolt | index marks','x',(13.4,55.8+i*7.8,90.2),1.87,.55,'inner',B,12,.13)
    if detail:
        for n in range(6):
            bar('Bolt | milled end ribs','x',12.95,13.39,(88+n*2.84,89.8),9.6,.92,68,'edge',B,.11)
        block('Bolt | accent',(13.28,70.61,85.47),(.38,36.12,1.11),'chamber',B,.12)
        cyl('Bolt | face','y',(0,112.3,89.41),7.95,.78,'shadow',B,16,.23)
    # Handle sits above the bolt and can be pulled without moving the casing.
    block('Charging handle | guide',(0,3,106.14),(12.4,111.8,3.06),'steel',H,.55)
    gripxy=[(-39.2,-62.6),(-29.9,-62.6),(-18.4,-57.2),(-5.2,-56.4),(5.2,-56.4),(18.4,-57.2),(29.9,-62.6),
            (39.2,-62.6),(41.7,-58.4),(40.9,-49.5),(34.1,-46.2),(14.5,-45.7),(10.2,-41.2),(-10.2,-41.2),
            (-14.5,-45.7),(-34.1,-46.2),(-40.9,-49.5),(-41.7,-58.4)]
    extrude('Charging handle | ambidextrous yoke','z',105.64,114.74,gripxy,'rail',H,1.06,2)
    for side in (-1,1):
        cyl('Charging handle | captive pin','z',(side*25.9,-52.82,114.77),2.56,.67,'steel',H,12,.2)
        if detail:
            for i in range(4):
                block('Charging handle | traction',(side*35.26,-62.4,106.85+i*2.12),(10.66,1.51,.94),'edge2',H,.23)
    if detail: controls()

def controls():
    for side in (-1,1):
        for y,z,r in [(-18,58,4.3),(20.4,43.2,2.37),(39.8,49.5,2.51),(144,55.3,4.4)]:
            x=19.66 if y>130 else 16.3
            cyl('Receiver | pin shadow','x',(side*x,y,z),r+1.15,.86,'shadow',F,14)
            cyl('Receiver | press pin','x',(side*(x+.72),y,z),r,1.32,'steel',F,14,.27)
        cyl('Receiver | selector disc','x',(side*17.41,3.24,56.14),6.25,3.87,'barrel',F,14,.56)
        bar('Receiver | thumb selector','x',side*18.61,side*22.34,(-4.74,51.42),23.2,6.91,30,'steel',F,.85)
        for i in range(4):
            bar('Receiver | selector traction','x',side*22.06,side*22.95,(-11.8+i*2,-.0+47.3+i*1.17),4.93,.93,119,'edge2',F,.22)
        side_name='right' if side==1 else 'left'
        glyph('Receiver | safety legend','S',(16.37*side,-9.4,62.88),5.49,side_name,'white')
        glyph('Receiver | fire legend','F',(16.37*side,11.5,65.3),5.49,side_name,'warn')
        cyl('Receiver | mode index','x',(side*22.81,3.1,56.6),1.12,.87,'white',F,10)
    # Per-side details break symmetry around the forged core.
    cyl('Catch | magazine release collar','x',(17.45,61.7,50.13),7.32,4.25,'shadow',F,14,.49)
    extrude('Catch | magazine release pad','x',18.76,21.32,oblong(61.7,50.13,10.84,14.04,5),'steel',F,.51)
    for i in range(4):
        bar('Catch | release serration','x',21.18,21.81,(57.97+i*2.48,50.1),8.84,.98,89,'edge2',F,.17)
    slab('Catch | bolt release lever',5.2,[(56.1,42.8),(66.51,45.7),(70.8,74.8),(66.41,84.1),(56.1,81.9),
           (59.2,58.6)],'slide',F,1.11,x=-19.66)
    extrude('Catch | release paddle','x',-25.63,-20.3,rounded(62.66,76.91,18.74,14.03,3.15,2),'steel',F,.69)
    for i in range(5):
        block('Catch | bolt paddle teeth',(-25.7,62.78,71.94+i*2.46),(.9,14.1,1.21),'edge2',F,.18)
    socket_screw('Catch | lever pivot','x',(-22.15,62.1,55),3.4,1.8,'rail',F,12,'flat')
    block('Receiver | mag catch arm',(-20.16,92.3,47.8),(2.11,42.1,8.9),'slide',F,.57)
    socket_screw('Catch | arm pin','x',(-21.6,107.2,47.9),2.86,1.45,'steel',F,12,'flat')
    glyph('Receiver | service identification','HARRIER   C4',(-17.4,91.2,90.28),8.8,'left','mark')
    glyph('Receiver | armory identifier','FIELD  DIVISION    /    07',(-17.42,91.0,81.97),3.56,'left','submark')
    glyph('Receiver | serial mark','HA - 0147',(19.84,110.1,42.3),5.6,'right','submark')
    glyph('Receiver | inspection','INSPECTED  04',(-19.84,108.55,34.6),4.26,'left','submark')
    for i in range(3):
        bar('Receiver | diagonal service marks','x',-17.5,-17.12,(17+i*5.77,89.44),13,2.51,69,'submark',F)
    for i in range(4):
        block('Receiver | front grip lip',(0,149.2,34.7+i*5.76),(31.17,4.52,2.4),'rail',F,.52)

def handguard(detail):
    # Barrel is continuous under the vented octagonal shroud.
    lathe('Barrel | sleeved front','y',(0,90),[(151,13),(183,13),(190,9.86),(407,9.86),(418,8.7),(491.6,8.7)],
        'barrel',F,18)
    cyl('Barrel | forward clamp','y',(0,385.4,90),11.7,28,'steel',F,16,.73)
    cyl('Barrel | upper shadow rod','y',(0,284.1,101.2),2.4,199,'steel',F,10)
    outside=[(-12,64.2),(12,64.2),(23.6,75.9),(23.6,99.8),(14.62,108.48),(-14.62,108.48),
             (-23.6,99.8),(-23.6,75.9)]
    inside=[(-10.67,67.42),(10.67,67.42),(20.24,77.26),(20.24,98.4),(13.11,105.27),(-13.11,105.27),
            (-20.24,98.4),(-20.24,77.26)]
    guard=ring('Forend | octagonal ventilated housing','y',165.22,452.9,outside,inside,'rail',F,.33,1)
    flank=[]
    for i in range(7):
        y=206.42+i*37.2
        flank.append(oblong(y,87.4,30.55,8.02,4))
        if detail:
            flank.append(oblong(y,79.68,27.5,3.82,3))
            flank.append(oblong(y+2.12,95.5,27.21,3.82,3))
    cut(guard,pills('Reveal / slotted flanks','x',-27,27,flank,'inner','Tools'),'Through slots')
    if detail:
        unders=[oblong(0,208.8+i*37.2,8.08,28.3,3) for i in (0,1,5,6)]
        cut(guard,pills('Reveal / under slots','z',61.5,70.5,unders,'inner','Tools'),'Under rail slots')
    # Collared join, aft rail and machined top teeth.
    ring('Forend | seam ferrule','y',161.44,181.4,
         [(-13.9,61.5),(13.9,61.5),(25.4,73.2),(25.4,101.18),(16,109.77),(-16,109.77),(-25.4,101.18),(-25.4,73.2)],
         inside,'steel',F,.78,1)
    block('Forend | underside mounting foot',(0,177.4,60.7),(29.84,37.7,13.3),'slide',F,1.41,1)
    for side in (-1,1):
        socket_screw('Forend | cross pin','x',(side*15.02,168.93,59.6),4.21,2.12,'steel',F,12)
        socket_screw('Forend | cross pin','x',(side*15.02,186.38,59.6),4.21,2.12,'steel',F,12)
    block('Top rail | receiver spine',(0,59.66,108.89),(16.68,190.78,5.55),'barrel',F,.63)
    block('Top rail | forend spine',(0,307.7,109.68),(16.68,289.67,4.11),'barrel',F,.56)
    rail=[(-7.65,110.07),(7.65,110.07),(10.6,112.59),(10.6,114.54),(8.56,116.63),
           (-8.56,116.63),(-10.6,114.54),(-10.6,112.59)]
    for i in range(48):
        y=-35+i*10.26
        if 151<y<162:continue
        extrude('Top rail | index %02d'%(i+1),'y',y,y+5.52,rail,'steel' if i%9==0 else 'rail',F)
    if detail:
        for i in (0,7,15,24,32,40,46):
            glyph('Rail | engraved station','T%02d'%(i+1),(0,-32.47+i*10.26,116.71),3.7,'top','submark')
        for side in (-1,1):
            cyl('Forend | sling bezel','x',(side*23.69,439.0,87.42),7.42,2.18,'steel',F,16,.41)
            cyl('Forend | sling socket','x',(side*24.92,439.0,87.42),4.88,.7,'inner',F,14)
            for y in (185.39,227.1,264.05,301.21,338.4,375.6,412.71):
                cyl('Forend | chamfered pilot','x',(side*23.65,y,87.42),1.86,.46,'shadow',F,10)
    # A compact hand stop is integrated into the fixed guard under the support palm.
    block('Forend | hand stop base',(0,314,61.94),(26.5,81.5,7.32),'green',F,1.35,2)
    slab('Forend | indexed hand stop',22.94,[(276,60),(277.85,37.5),(282.8,35.2),(287.9,36.4),
         (292.7,47.8),(299.5,54.56),(347.5,57.47),(349.14,61)],'green',F,1.36,2)
    if detail:
        for n in range(9):
            block('Forend | hand stop ribs',(0,301.6+n*5.6,54.46+n*.36),(19,2.35,2.14),'panel',F)
        socket_screw('Forend | stop bolt','z',(0,346,58.33),3.41,1.12,'rail',F,12)

def muzzle(detail):
    cyl('Muzzle | washer','y',(0,483.3,90),10.41,4.5,'chamber',F,18,.47)
    cyl('Muzzle | faceted collar','y',(0,491.1,90),12.12,13.4,'rail',F,8,.77,math.pi/8,smooth=False)
    body=tube('Muzzle | slotted crown','y',(0,90),496.21,535.1,8.55,11.81,'barrel',F,20,.48)
    if detail:
        cut(body,extrude('Reveal / transverse openings','x',-13.58,13.58,oblong(519.37,90,21.89,5.83,5),'inner','Tools'),
                 'Crown side ports')
        cut(body,extrude('Reveal / vertical openings','z',75,105,oblong(0,519.39,5.45,21.1,5),'inner','Tools'),
                 'Crown upper ports')
    for y in (498.6,503.6,532.9):
        tube('Muzzle | relief ring','y',(0,90),y-1.1,y+1.1,11.53,12.2,'steel',F,20)
    cyl('Muzzle | shadow stop','y',(0,499,90),8.71,2.9,'inner',F,18)
    tube('Muzzle | inner shoulder','y',(0,90),503.39,505.39,4.22,8.65,'rail',F,16,.51)

def optic(detail):
    foot=[(-20.59,111.3),(-10.84,111.3),(-10.84,117.2),(10.84,117.2),(10.84,111.3),(19.7,111.3),
          (19.7,123.9),(-20.59,123.9)]
    extrude('Reflex | low rail saddle','y',-7.47,88.97,foot,'shadow',F,.71)
    slab('Reflex | electronic housing',43.51,[(-8,121.7),(-5.6,130.1),(3.5,134.7),(29.75,135.26),
         (40.51,137.87),(76.49,137.87),(86.04,130.9),(87.6,121.6)],'rail',F,1.43,2)
    outer=[(-24.95,130.48),(24.95,130.48),(26.83,137.9),(26.83,162.81),(23.1,169.17),
           (16.5,173.32),(-16.5,173.32),(-23.1,169.17),(-26.83,162.81),(-26.83,137.9)]
    inner=[(-18.9,138.04),(18.9,138.04),(21.28,140.81),(21.28,160.26),(18.27,165.03),
           (13.96,167.93),(-13.96,167.93),(-18.27,165.03),(-21.28,160.26),(-21.28,140.81)]
    ring('Reflex | open hood','y',32,74.42,outer,inner,'slide',F,.86,2,edge='edge2')
    # Thin anti-reflection rim leaves a real opening for the game-space reticle.
    clearance=[(x*.96,152+(z-152)*.958) for x,z in inner]
    ring('Reflex | inner optical rebate','y',43.82,48.41,inner,clearance,'optical',F,.18)
    for side in (-1,1):
        for y in (8.2,73.1):
            socket_screw('Reflex | saddle clamp','x',(side*20.81,y,117.38),4.83,2.56,'steel',F,12)
        if detail:
            slab('Reflex | scuff panel',1.12,[(34.6,140.2),(67.2,140.2),(72.3,147.3),(72.3,157.2),
                   (43.32,157.2),(34.6,152.7)],'barrel',F,.41,x=side*26.82)
            glyph('Reflex | model stamp','R  /  04',(side*27.6,54.8,148.95),5.62,'right' if side==1 else 'left','mark')
    if detail:
        for side in (-1,1):
            cyl('Reflex | rear switch ring','y',(side*10.9,-7.01,126.7),4.85,4.8,'shadow',F,14,.3)
            cyl('Reflex | elastomer button','y',(side*10.9,-9.83,126.7),3.56,1.18,'panel',F,14,.34)
            block('Reflex | brightness mark',(side*10.9,-10.54,126.7),(4.28,.32,.67),'mark',F)
        block('Reflex | plus mark',(10.9,-10.56,126.7),(.67,.32,4.27),'mark',F)
        cyl('Reflex | battery collar','x',(22.67,14.1,127.4),9.45,5.11,'rail',F,16,.69)
        socket_screw('Reflex | battery door','x',(25.72,14.1,127.4),7.44,2.68,'steel',F,16,'flat')
        socket_screw('Reflex | windage','x',(-22.61,12.12,126.84),5.4,3.52,'steel',F,12,'flat')
        socket_screw('Reflex | elevation','z',(0,15.31,135.39),6.48,1.82,'steel',F,14,'flat')
        for i in range(5):
            block('Reflex | tactile rib',(0,37.48+i*8.04,173.44),(30.74,1.51,.74),'rail',F,.21)
        glyph('Reflex | windage legend','UP',(0,26.18,135.53),3.4,'top','submark')
        for x in (-22.84,22.84):
            cyl('Reflex | captive hood recess','y',(x,31.72,156.89),1.7,.88,'barrel',F,10)

def mag_y(z):
    return 107.67-z*.086+max(0,-z-22)**2*.00137

def magazine(detail):
    profile_z=(-109.6,-106.21,-90,-68,-47,-26,-1,13,24.55,51.87,58.6,62.8)
    bands=[]
    for z in profile_z:
        w=25.75 if z<0 else 24.47
        if z>53:w=20.23 if z<62 else 17.7
        bands.append(profile('z',z,rounded(0,mag_y(z),w,64.12 if z<50 else 61.3,4.65,2)))
    loft('Magazine | curved polymer box',bands,'poly',M,.46)
    base=[]
    for z,w,d in [(-118.44,29.2,68.04),(-116.2,32.31,71.7),(-109.92,32.4,71.8),(-107.94,30.12,69.52)]:
        base.append(profile('z',z,rounded(0,129.74,w,d,5.3,2)))
    loft('Magazine | reinforced base',base,'grip',M,.5)
    extrude('Magazine | floor plate','z',-118.99,-118.21,rounded(0,129.93,22.46,56.9,3.7,2),'panel',M,.24)
    for side in (-1,1):
        slab('Magazine | top lip',1.67,[(78,59.12),(99.3,60.1),(100.54,68.6),(81.11,69.7)],
             'steel',M,.45,x=side*7.12)
        if detail:
            # Curved longitudinal spines follow the bow in the exposed lower third.
            for y in (-27.4,-10.3,12.7,27.5):
                spine=[]
                for z in (-106,-100,-82,-64,-47,-30,-9,5):
                    spine.append(profile('z',z,rounded(13.03*side,mag_y(z)+y,2.45,3.66,.71,1)))
                loft('Magazine | reinforcing rail',spine,'green',M)
            for z in (4,-11,-36,-62,-88,-103):
                block('Magazine | molded cross rib',(side*12.83,mag_y(z),z),(2.6,57.72,3.48),'green',M,.57)
            port=[]
            for dy,z in [(-8,-16),(9,-16),(9,-91),(5,-100),(-2,-100),(-8,-94),(-8,-64),(-8,-43)]:
                port.append((mag_y(z)+dy,z))
            slab('Magazine | translucent index panel',.8,port,'shadow',M,.32,x=side*13.01)
            for i in range(8):
                z=-20.83-9.33*i; y=mag_y(z)+.64
                bar('Round | follower brass' if i<4 else 'Magazine | follower index','x',side*13.41,side*13.83,
                    (y,z),12.8,3.46,4.6,'brass' if i<4 else 'mag',R if i<4 else M,.15)
            for n,z in enumerate((-21,-49,-75,-98)):
                x=13.11*side; y=mag_y(z)-18.61
                glyph('Magazine | count',str(5*(n+1)),(x,y,z),5.72,'right' if side==1 else 'left','mark',M)
            for n in range(3):
                bar('Magazine | top stamping','x',11.89*side,12.54*side,(mag_y(27)-20.41+20.47*n,29.9),
                    36.1,3.4,95,'panel',M,.24)
    if detail:
        glyph('Magazine | base stenciling','04',(0,130,-119.13),11.2,'bottom','mark',M)
        for n in range(4):
            z=-107.23-n*2.57
            block('Magazine | base casing ridges',(0,162.84,z),(21.37,4.69,1.48),'panel',M,.33)
    shell('Round | top case','y',(0,66.1),[(76.29,4.3),(76.91,4.83),(77.92,4.83),(78.44,4.11),(79.46,4.11),
        (80.01,4.7),(109.41,4.34),(112.84,3.12),(117,3.1)],'brass',R,14)
    shell('Round | copper cap','y',(0,66.1),[(116.87,2.83),(121.63,2.78),(125.71,2.39),(129.37,1.62),
        (132.74,.35)],'copper',R,14)
    cyl('Round | case head','y',(0,76.21,66.1),1.62,.4,'submark',R,12,.13)

def build(detail=True):
    grip(detail);stock(detail);receiver(detail);handguard(detail);muzzle(detail);optic(detail);magazine(detail)
    return dict(PIVOTS)
