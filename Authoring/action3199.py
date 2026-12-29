"""Attach eleven editable actions sampled from the running game at 36 fps.

After specimen.py has written both runtime meshes and the source rig, run
blender -b Specimen3199.blend --python-exit-code 1 --python action3199.py
from this directory. The checked-in Motion3199.bin contains no mesh data.
Refresh it with the desktop QA player's -horrorproof option and ACRE_MOTION=1.
All transforms are from Specimen.Tick, including the planted feet. The game
solves motion live from speed, gaze, tracking and hit state.
"""
import bpy
from mathutils import Matrix, Vector
from pathlib import Path
from struct import Struct, unpack
import os

root = Path(__file__).resolve().parent
rig = bpy.data.objects['3199 reference rig']
scene = bpy.context.scene
scene.render.fps_base = 1
basis = Matrix(((1, 0, 0, 0), (0, 0, 1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))
key = Struct('<12f')
prefix = '3199 | '
moments = {
    'Strike': ((8, 'Coil'), (33, 'Commit'), (38, 'Contact'), (44, 'Release')),
    'Retch': ((10, 'Heave'), (36, 'Swallow'), (60, 'Shell clears jaw'), (98, 'Straighten')),
    'Impact': ((15, 'Low left'), (28, 'Chest'), (40, 'Head'), (136, 'Recover')),
    'Containment': ((54, 'Gate drops'),),
    'Watch': ((16, 'Catches sight'), (37, 'Only the eyes move'), (111, 'Breaks for the dropped magazine')),
    'Withdraw': ((15, 'Veer'), (64, 'Round on the sound'), (82, 'Hold')),
    'Doorway': ((13, 'Locate'), (29, 'Lead with the ear'), (47, 'Heel settles'), (62, 'Commit to pursuit')),
    'Scent': ((13, 'Stop by sound'), (34, 'Draw air'), (43, 'Second breath'), (49, 'Test ground'), (93, 'Lose trail')),
}
rig.animation_data_clear()
rig.animation_data_create()
for record in list(bpy.data.actions):
    if record.name.startswith(prefix):
        bpy.data.actions.remove(record)


def read_text(source):
    # Names are short ASCII strings from BinaryWriter's UTF-8 encoding.
    size = source.read(1)[0]
    if size >= 128:
        raise ValueError('Unexpected name length')
    return source.read(size).decode('utf-8')


def make_action(source, title, count, bones):
    action = bpy.data.actions.new(prefix + title)
    action.use_fake_user = True
    slot = action.slots.new('OBJECT', rig.name)
    layer = action.layers.new('Performance')
    strip = layer.strips.new(type='KEYFRAME')
    curves = strip.channelbags.new(slot).fcurves
    values = {b.name: [] for b in bones}
    last_rot = {}
    for frame in range(1, count + 1):
        pose = {}
        for bone in bones:
            v = key.unpack(source.read(key.size))
            skin = Matrix((v[0:4], v[4:8], v[8:12], (0, 0, 0, 1)))
            pose[bone.name] = basis @ skin @ basis @ bone.matrix_local
        for bone in bones:
            opts = {}
            if bone.parent:
                opts['parent_matrix'] = pose[bone.parent.name]
                opts['parent_matrix_local'] = bone.parent.matrix_local
            local = bone.convert_local_to_pose(pose[bone.name], bone.matrix_local, invert=True, **opts)
            loc, rot, scale = local.decompose()
            # Keep adjacent quaternions in the same hemisphere on each channel.
            if bone.name in last_rot and rot.dot(last_rot[bone.name]) < 0:
                rot.negate()
            last_rot[bone.name] = rot
            values[bone.name].append((*loc, *rot, *scale))
    for bone in bones:
        track = values[bone.name]
        node = rig.pose.bones[bone.name]
        node.rotation_mode = 'QUATERNION'
        for path, start, size in [('location', 0, 3), ('rotation_quaternion', 3, 4), ('scale', 7, 3)]:
            for i in range(size):
                data = [item[start + i] for item in track]
                fc = curves.new(node.path_from_id(path), index=i, group_name=bone.name)
                fixed = max(data) - min(data) < .000002
                frames = (1, count) if fixed else range(1, count + 1)
                fc.keyframe_points.add(len(frames))
                fc.keyframe_points.foreach_set('co', [x for t in frames for x in (t, data[t - 1])])
                for point in fc.keyframe_points:
                    point.interpolation = 'LINEAR'
                fc.update()
    action.use_frame_range = True
    action.frame_start = 1
    action.frame_end = count
    for frame, text in moments.get(title, ()):
        marker = action.pose_markers.new(text)
        marker.frame = frame
    print('Animated', title, len(curves), 'channels', count, 'frames')
    return action, slot


with (root / 'Motion3199.bin').open('rb') as stream:
    magic, fps, clips, joints = unpack('<4i', stream.read(16))
    if magic != 0x41393133 or fps != 36 or joints != len(rig.data.bones):
        raise ValueError('Motion file and rig do not match')
    scene.render.fps = fps
    bones = [rig.data.bones[read_text(stream)] for _ in range(joints)]
    actions = {}
    for i in range(clips):
        title = read_text(stream)
        count, = unpack('<i', stream.read(4))
        actions[title] = make_action(stream, title, count, bones)
    if stream.read(1):
        raise ValueError('Unexpected additional motion records')

rig.animation_data.action, rig.animation_data.action_slot = actions['Listen']
scene.frame_start = 1
scene.frame_end = int(rig.animation_data.action.frame_end)
scene.frame_set(37)
rig['Performance'] = 'Select a 3199 action in the Action Editor. Travel is in world metres, forward on +Y.'
rig.data.display_type = 'WIRE'

# Show the sculpt's baked tint and cavity shading in Blender as well as the game.
# This is a neutral study light. Flashlight response and wet tissue in a mission
# are evaluated by Corium.shader.
for ob in scene.objects:
    if ob.type != 'MESH':
        continue
    colors = ob.data.color_attributes
    if 'Tint' not in colors:
        layer = colors.new(name='Tint', type='FLOAT_COLOR', domain='POINT')
        for v in layer.data:
            v.color = (1, 1, 1, 1)
# Reuse the red relief and alpha vessel masks from the game's dermis atlas.
# Pack a study texture so the .blend also works on its own.
atlas = root.parent / 'HollowAcre/Assets/HollowAcre/Resources/Art/Corium.bytes'
tissue = bpy.data.images.get('Dermis | mottling and capillaries')
if atlas.is_file() and tissue is None:
    import numpy as np
    data = np.fromfile(atlas, dtype=np.uint8).reshape(1024, 1024, 4).astype('f') / 255
    blood = np.clip((data[:, :, 3:4] - .609) * 2.65, 0, 1)
    vein = np.clip((.439 - data[:, :, 3:4]) * 2.53, 0, 1)
    tint = np.clip((1 + (data[:, :, :1] - .538) * 1.49) / 1.46, .173, 1)
    data[:, :, :3] = tint * (1 - (.09, .573, .443) * blood) * (1 - (.521, .364, .195) * vein)
    data[:, :, 3] = 1
    tissue = bpy.data.images.new('Dermis | mottling and capillaries', width=1024, height=1024)
    tissue.colorspace_settings.name = 'Non-Color'
    tissue.pixels.foreach_set(data.ravel())
    tissue.pack()
for mat in bpy.data.materials:
    if not mat.users or mat.get('study', False):
        continue
    mat.use_nodes = True
    tree = mat.node_tree
    bsdf = next(n for n in tree.nodes if n.type == 'BSDF_PRINCIPLED')
    bsdf.inputs['Roughness'].default_value = mat.roughness
    c = tree.nodes.new('ShaderNodeVertexColor')
    c.layer_name = 'Tint'
    c.location = (-740, 185)
    mult = tree.nodes.new('ShaderNodeMixRGB')
    mult.location = (-485, 243)
    mult.blend_type = 'MULTIPLY'
    mult.inputs[0].default_value = 1
    mult.inputs[1].default_value = mat.diffuse_color
    tree.links.new(c.outputs['Color'], mult.inputs[2])
    tree.links.new(mult.outputs[0], bsdf.inputs['Base Color'])
    if mat.name.startswith('Dermis') and tissue:
        st = tree.nodes.new('ShaderNodeTexCoord')
        st.location = (-1200, -75)
        shift = tree.nodes.new('ShaderNodeVectorMath')
        shift.location = (-998, -75)
        shift.operation = 'MULTIPLY_ADD'
        shift.inputs[1].default_value = (.729, .729, 1)
        shift.inputs[2].default_value = (.037, .628, 0)
        tree.links.new(st.outputs['UV'], shift.inputs[0])
        tone = tree.nodes.new('ShaderNodeTexImage')
        tone.location = (-774, -75)
        tone.image = tissue
        tree.links.new(shift.outputs['Vector'], tone.inputs[0])
        grade = tree.nodes.new('ShaderNodeMixRGB')
        grade.location = (-272, 254)
        grade.blend_type = 'MULTIPLY'
        grade.inputs[0].default_value = 1
        mult.inputs[1].default_value = tuple(v * 1.46 for v in mat.diffuse_color[:3]) + (1,)
        tree.links.new(mult.outputs[0], grade.inputs[1])
        tree.links.new(tone.outputs[0], grade.inputs[2])
        tree.links.new(grade.outputs[0], bsdf.inputs['Base Color'])
        bump = tree.nodes.new('ShaderNodeBump')
        bump.location = (-277, -74)
        bump.inputs['Strength'].default_value = .16
        bump.inputs['Distance'].default_value = .003
        tree.links.new(tone.outputs[0], bump.inputs['Height'])
        tree.links.new(bump.outputs[0], bsdf.inputs['Normal'])
    if mat.get('glow'):
        bsdf.inputs['Emission Color'].default_value = mat.diffuse_color
        bsdf.inputs['Emission Strength'].default_value = 2.5
    mat['study'] = True

# Keep the rendered reference view uncluttered and the rig easy to select.
if not bpy.data.collections.get('Study lights'):
    collection = bpy.data.collections.new('Study lights')
    scene.collection.children.link(collection)
    target = Vector((0, .19, 1.43))
    def place(name, link, at):
        ob = bpy.data.objects.new(name, link)
        collection.objects.link(ob)
        ob.location = at
        ob.rotation_euler = (target - ob.location).to_track_quat('-Z', 'Y').to_euler()
        follow = ob.constraints.new('COPY_LOCATION')
        follow.target = rig
        follow.subtarget = 'Hips'
        follow.use_offset = True
        follow.use_x = False
        follow.use_z = False
        ob.hide_set(True)
        return ob
    camera = bpy.data.cameras.new('Full silhouette')
    camera.lens = 47
    scene.camera = place(camera.name, camera, (.81, 5.86, 1.396))
    scene.camera.data.sensor_fit = 'HORIZONTAL'
    for title, loc, watts, radius, color in [
        ('Soft flash', (-1.4, 3.4, 3.97), 233, 1.81, (1, .93, .84)),
        ('Cool return', (2.6, 1.92, 2.35), 74, 2.32, (.62, .83, 1)),
        ('Back edge', (1.82, -2.4, 3.27), 154, 1.14, (.59, .74, .86)),
    ]:
        light = bpy.data.lights.new(title, 'AREA')
        light.shape = 'DISK'
        light.size = radius
        light.energy = watts
        light.color = color
        place(title, light, loc)
    if not scene.world:
        scene.world = bpy.data.worlds.new('Study')
    scene.world.color = (.006, .009, .013)
    if scene.world.node_tree:
        bg = next((n for n in scene.world.node_tree.nodes if n.type == 'BACKGROUND'), None)
        if bg:
            bg.inputs[0].default_value = (.006, .009, .013, 1)
            bg.inputs[1].default_value = .81
    scene.render.engine = 'CYCLES'
    scene.cycles.samples = 24
    scene.cycles.use_denoising = True
    scene.render.resolution_x = 920
    scene.render.resolution_y = 920
    scene.render.resolution_percentage = 100
for ob in bpy.context.selected_objects:
    ob.select_set(False)
rig.select_set(True)
bpy.context.view_layer.objects.active = rig
for area in bpy.context.screen.areas if bpy.context.screen else ():
    if area.type == 'VIEW_3D':
        view = area.spaces.active
        view.shading.color_type = 'MATERIAL'
        view.shading.show_cavity = True
        view.shading.cavity_type = 'WORLD'
        view.region_3d.view_location = (0, .11, 1.41)
        view.region_3d.view_distance = 4.7
        view.region_3d.view_rotation = Vector((.5, 5.5, .28)).to_track_quat('Z', 'Y')
        view.region_3d.view_perspective = 'PERSP'

# The optional directory is used only for a separate working copy.
out = Path(os.environ.get('ACRE_CREATURE_OUT', root))
bpy.ops.wm.save_as_mainfile(filepath=str(out / 'Specimen3199.blend'), compress=True)
