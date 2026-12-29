"""Build the original, editable farm-operation game props in Blender's background mode."""
from pathlib import Path
import os, bpy, sys, json, argparse, math, time, collections
from mathutils import Matrix, Vector
ROOT=Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT))
sys.path.insert(0,str(ROOT.parent/'Authoring'))
import surface as s
from acre_mesh import export

STUDIO=ROOT/'renders'
DEST=ROOT.parent/'HollowAcre'/'Assets'/'HollowAcre'/'Resources'/'Arms'
STUDIO.mkdir(exist_ok=True);DEST.mkdir(exist_ok=True,parents=True);(ROOT/'checks').mkdir(exist_ok=True)

def aim(obj,target):
    obj.rotation_euler=(s.v3(target)-obj.location).to_track_quat('-Z','Y').to_euler()

def booth(name,device,samples):
    sc=bpy.context.scene; sc.render.engine='CYCLES'
    sc.cycles.samples=samples; sc.cycles.use_denoising=True
    sc.cycles.max_bounces=4; sc.cycles.diffuse_bounces=2;sc.cycles.glossy_bounces=2
    sc.cycles.transparent_max_bounces=2;sc.cycles.use_adaptive_sampling=True
    sc.cycles.adaptive_threshold=.09
    sc.render.threads_mode='FIXED';sc.render.threads=6
    sc.render.image_settings.file_format='PNG';sc.render.image_settings.color_mode='RGB'
    sc.render.resolution_percentage=100
    sc.render.use_persistent_data=True
    sc.view_settings.exposure=.1
    if device!='CPU':
        try:
            pref=bpy.context.preferences.addons['cycles'].preferences
            pref.compute_device_type=device
            gpu=pref.get_devices_for_type(device)
            for d in gpu:d.use=d.type==device
            if any(d.use for d in gpu):sc.cycles.device='GPU'
        except Exception as e:
            print('DEVICE FALLBACK',repr(e));sc.cycles.device='CPU'
    factor=1 if name=='Pistol' else 2.8
    target=(0,35,10) if name=='Pistol' else (0,120,30)
    for tag,point,size,power,color in (
            ('Warm key',(-330,-120,480),(390,510),5.5,(1,.865,.73)),
            ('Cold edge',(180,320,380),(165,530),7.4,(.71,.835,1)),
            ('Broad fill',(420,-200,95),(360,620),3.3,(.77,.90,1)),
            ('Soft heel',(-60,-120,-310),(350,380),1.6,(1,.91,.76)),
            ('Rear kicker',(-240,285,-14),(210,220),1.75,(.7,.89,1))):
        data=bpy.data.lights.new(tag,'AREA');data.shape='RECTANGLE';data.color=color
        data.size=size[0]*s.MM*factor;data.size_y=size[1]*s.MM*factor
        data.energy=power*factor**2
        ob=s.link(bpy.data.objects.new(tag,data),'Studio');ob.location=s.v3([v*factor for v in point]);aim(ob,target)
    cd=bpy.data.cameras.new('Inspection');cam=s.link(bpy.data.objects.new('Inspection',cd),'Studio')
    cd.clip_start=.005; cd.clip_end=30;cd.sensor_width=36;sc.camera=cam
    return cam

VIEWS={
'Pistol':{
 'left':((-620,43,1),(0,43,1),230,.79),
 'right':((620,43,1),(0,43,1),230,.79),
 'hero':((365,-263,155),(0,34,0),279,.81),
 'reverse':((-360,335,164),(0,40,9),265,.77),
 'aim':((0,-390,95.8),(0,155,95.8),102,.69),
 'pov':((114,-296,148),(0,30,48),145,.72),
 'port':((200,27,230),(0,17,59),134,.76),
 'well':((189,-185,-215),(0,-8,-32),187,.82),
 'load':((-334,-95,88),(0,24,-61),370,.89),
 'slide':((233,138,115),(0,57,52),267,.72),
 'mag':((221,-148,22),(0,-47,-166),193,.76),
 'muzzle':((82,345,91),(0,106,55),103,.77),
 'top':((1,40,600),(0,40,0),225,.76),
},
'Carbine':{
 'left':((-1780,116,17),(0,116,17),909,.43),
 'right':((1780,116,17),(0,116,17),909,.43),
 'hero':((1325,-922,480),(0,86,26),915,.54),
 'reverse':((-1140,1088,355),(0,150,4),942,.54),
 'aim':((0,-419,152),(0,550,152),185,.735),
 'pov':((172,-475,233),(0,149,78),305,.72),
 'port':((500,-84,210),(0,62,62),320,.74),
 'well':((286,0,-306),(0,72,25),272,.75),
 'load':((678,271,183),(0,74,-76),575,.873),
 'slide':((-285,-220,215),(0,4,77),255,.78),
 'mag':((360,-182,83),(0,136,-198),316,.78),
 'muzzle':((217,771,291),(0,415,92),248,.71),
 'stock':((-511,-355,224),(0,-133,49),374,.68),
 'optic':((126,-161,182),(0,40,136),151,.77),
 'top':((1,125,1350),(0,125,0),912,.48)
}}

def set_view(name,key,camera,res):
    sc=bpy.context.scene
    eye,target,span,aspect=VIEWS[name][key];camera.location=s.v3(eye);aim(camera,target)
    orthographic=key in ('left','right','top')
    if orthographic:
        camera.data.type='ORTHO';camera.data.ortho_scale=span*.001
        if key=='top':
            camera.rotation_euler=(0,0,math.pi/2)
    else:
        camera.data.type='PERSP';camera.data.lens=(Vector(target)-Vector(eye)).length*36/span
    sc.render.resolution_x=res;sc.render.resolution_y=int(res*aspect)
    bpy.context.view_layer.update()

def inspect(name):
    graph=bpy.context.evaluated_depsgraph_get(); stats={};issues=[];heavy=[]
    for k,obs in s.ACTORS.items():
        part=collections.Counter(); stats[k]=part
        for ob in obs:
            ev=ob.evaluated_get(graph)
            me=ev.to_mesh(preserve_all_data_layers=True,depsgraph=graph)
            try:
                me.calc_loop_triangles()
                n=len(me.loop_triangles)
                part.update({'objects':1,'tris':n,'vertices':len(me.vertices)})
                heavy.append((n,ob.name))
                if not n:issues.append(('no triangles',ob.name))
                if ob.type=='MESH':
                    zero=sum(1 for tri in me.loop_triangles if tri.area<1e-15)
                    if zero:issues.append(('degenerate',ob.name,zero))
                    counts=[0]*len(me.edges)
                    for lp in me.loops:counts[lp.edge_index]+=1
                    if any(c!=2 for c in counts):issues.append(('boundary',ob.name,sum(c!=2 for c in counts)))
            finally:ev.to_mesh_clear()
    result={'name':name,'triangles':sum(v['tris'] for v in stats.values()),'parts':stats,'issues':issues,
            'heaviest':sorted(heavy,reverse=True)[:20]}
    print('MESH REPORT',json.dumps(result,separators=(',',':')))
    return result

def save(name,pivots,cam,mode,write):
    sc=bpy.context.scene;stage=mode if mode!='final' else ''
    base=name+('-'+stage if stage else '')
    target=DEST if write else ROOT/'checks'
    target.mkdir(exist_ok=True)
    coords={key:tuple(n*s.MM for n in anchor) for key,anchor in pivots.items()}
    check=inspect(name)
    (ROOT/'checks'/(base+'.json')).write_text(json.dumps(dict(check,anchors=coords),indent=2))
    if any(issue[0]=='no triangles' for issue in check['issues']):raise RuntimeError('Invalid evaluated mesh')
    export(str(target/(base+'.bytes')),coords)
    set_view(name,'hero',cam,1180)
    sc.render.filepath='//renders/'+base+'-hero.png'
    sc['role']='Hollow Acre / interactive cosmetic prop'
    sc['coordinates']='Meters. X right, Y forward, Z up. Controller center at origin.'
    sc['anchors']=json.dumps(coords)
    # Frame the source at prop scale and keep render cameras out of the editing viewport.
    for ob in s.GROUPS['Studio'].objects:ob.hide_set(True)
    for ob in s.GROUPS['Sockets'].objects:ob.hide_set(True)
    for screen in bpy.data.screens:
        for area in screen.areas:
            if area.type!='VIEW_3D':continue
            space=area.spaces.active;space.overlay.show_overlays=False
            space.clip_start=.002;space.clip_end=25
            space.shading.color_type='MATERIAL';space.shading.type='SOLID'
            space.shading.show_cavity=True;space.shading.cavity_type='BOTH'
            space.region_3d.view_location=s.v3(VIEWS[name]['hero'][1])
            space.region_3d.view_distance=.40 if name=='Pistol' else 1.22
            space.region_3d.view_rotation=cam.rotation_euler.to_quaternion()
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(ROOT/(base+'.blend')),compress=True)
    return base

def movement(name,key,roots,rest):
    for k,o in roots.items():o.matrix_basis=rest[k].copy()
    if key in ('load','mag','well'):
        offset=(0,-31.1,-146) if name=='Pistol' else (0,19,-181)
        roots['Magazine'].location+=s.v3(offset)
    if key in ('slide','port','load','mag','well'):
        if name=='Pistol':roots['Slide'].location+=s.v3((0,-38,0))
        else:
            roots['ChargingHandle'].location+=s.v3((0,-85,0))
            roots['Bolt'].location+=s.v3((0,-74,0))
        roots['Trigger'].rotation_euler.x=math.radians(-15)
    bpy.context.view_layer.update()

def main():
    p=argparse.ArgumentParser()
    p.add_argument('name',choices=['Pistol','Carbine'])
    p.add_argument('--stage',choices=['block','detail','final'],default='detail')
    p.add_argument('--views',default='hero,left,right,pov')
    p.add_argument('--write',action='store_true')
    p.add_argument('--device',default='CPU')
    p.add_argument('--samples',type=int,default=8)
    p.add_argument('--size',type=int,default=920)
    p.add_argument('--reopen',action='store_true')
    p.add_argument('--neutral',action='store_true')
    a=p.parse_args(sys.argv[sys.argv.index('--')+1:])
    if a.write and a.stage!='final':raise ValueError('Only final assets may be published')
    if a.reopen:
        base=a.name+('' if a.stage=='final' else '-'+a.stage)
        bpy.ops.wm.open_mainfile(filepath=str(ROOT/(base+'.blend')))
        cam=bpy.context.scene.camera
        for ob in bpy.context.scene.objects:
            if ob.name.startswith('PIVOT  '):s.ROOTS[ob['anchor']]=ob
            if ob.get('part'):s.ACTORS.setdefault(ob.get('part'),[]).append(ob)
        report=inspect(a.name)
        if a.write:
            # Re-export an artist-edited .blend from its visible meshes and source pivots.
            # Keep hidden presentation helpers out of the Unity mesh, even if renamed.
            coords={ob.get('anchor'):tuple(ob.matrix_world.translation) for ob in bpy.context.scene.objects
                    if ob.type=='EMPTY' and ob.get('anchor')}
            if not coords or set(s.ACTORS)-set(coords):raise RuntimeError('Missing part pivots')
            if report['issues']:raise RuntimeError('Resolve mesh issues before re-exporting')
            # World-space float32 round-off on reopening a .blend can move untouched
            # sockets by a fraction of a micrometre. Preserve the original reference values.
            original=json.loads(bpy.context.scene.get('anchors','{}'))
            for key,value in coords.items():
                if key in original and math.dist(original[key],value)<1e-7:coords[key]=original[key]
            (ROOT/'checks'/(base+'.json')).write_text(json.dumps(dict(report,anchors=coords),indent=2))
            export(str(DEST/(base+'.bytes')),coords)
    else:
        s.init(a.stage)
        builder=__import__(a.name.lower())
        pivots=builder.build(a.stage!='block')
        s.finish_edges();s.sockets(pivots)
        cam=booth(a.name,a.device,a.samples)
        base=save(a.name,pivots,cam,a.stage,a.write)
    sc=bpy.context.scene
    if a.neutral:
        sc.view_layers[0].material_override=bpy.data.materials['Inspection | neutral clay']
    sc.cycles.samples=a.samples
    sc.render.threads_mode='FIXED';sc.render.threads=6
    if a.device=='CPU':sc.cycles.device='CPU'
    roots=s.ROOTS;rest={k:o.matrix_basis.copy() for k,o in roots.items()}
    for key in a.views.split(','):
        if not key:continue
        view='mag' if key=='empty' else key
        for ob in s.ACTORS['Round']:ob.hide_render=key=='empty'
        movement(a.name,view,roots,rest)
        set_view(a.name,view,cam,a.size)
        path=STUDIO/(base+'-'+key+('-clay' if a.neutral else '')+'.png')
        sc.render.filepath=str(path)
        bpy.ops.render.render(write_still=True)
        print('PROOF',path.name,flush=True)
    print('FINISHED',base,flush=True)

if __name__=='__main__':main()
