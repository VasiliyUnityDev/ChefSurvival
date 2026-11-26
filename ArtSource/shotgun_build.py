import bpy, bmesh, math, os
from mathutils import Vector, Matrix

# Sawed-off double-barrel shotgun, one-handed. Same frame as the pistol: front = -Y (Unity +Z), up = +Z,
# grip at the same spot so it sits in the hand slot like the pistol.
G = {"__name__": "gun"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\gun_build.py", encoding="utf-8").read(), G)
G["PAL"].clear()
G["PAL"].update({"steel": (128, 134, 146), "steelDark": (66, 68, 78), "wood": (156, 92, 50), "woodDark": (112, 64, 36),
                 "gold": (236, 168, 64), "hole": (26, 24, 26), "shell": (206, 52, 40)})
G["KEYS"][:] = list(G["PAL"].keys()); G["NC"] = len(G["KEYS"])
Gun, OUT_DIR, RENDERS = G["Gun"], G["OUT_DIR"], G["RENDERS"]

def build_mesh():
    g = Gun()
    # receiver
    g.box((0, 0.03, 0.18), (0.16, 0.22, 0.15), "steelDark", bevel=0.02)
    for sx in (-1, 1):
        g.box((sx * 0.081, 0.03, 0.17), (0.012, 0.16, 0.09), "gold", bevel=0.006)          # side plates
        g.box((sx * 0.035, 0.13, 0.275), (0.035, 0.05, 0.06), "gold", bevel=0.008,           # hammers
              rot=Matrix.Rotation(math.radians(20), 3, 'X'))
    # side-by-side barrels with a top rib and a gold band
    for sx in (-1, 1):
        g.prism_y(-0.58, -0.06, sx * 0.045, 0.205, 0.046, 10, "steel", bevel=0.008)
        g.prism_y(-0.585, -0.54, sx * 0.045, 0.205, 0.03, 8, "hole")
    g.box((0, -0.32, 0.252), (0.03, 0.5, 0.016), "steelDark")
    g.box((0, -0.5, 0.205), (0.2, 0.04, 0.1), "gold", bevel=0.01)
    # wooden forend under the barrels
    g.box((0, -0.27, 0.13), (0.13, 0.26, 0.07), "wood", bevel=0.02)
    # trigger guard + trigger (same place as on the pistol)
    g.box((0, -0.06, 0.06), (0.05, 0.025, 0.11), "steelDark", bevel=0.006)
    g.box((0, 0.0, 0.01), (0.05, 0.14, 0.022), "steelDark", bevel=0.006)
    g.box((0, -0.015, 0.065), (0.03, 0.022, 0.07), "gold", bevel=0.005, rot=Matrix.Rotation(math.radians(-18), 3, 'X'))
    # pistol grip with a cut-down stock nub
    g.box((0, 0.15, 0.0), (0.11, 0.13, 0.27), "wood", bevel=0.02, rot=Matrix.Rotation(math.radians(-16), 3, 'X'))
    g.box((0, 0.2, -0.12), (0.12, 0.08, 0.04), "woodDark", bevel=0.012, rot=Matrix.Rotation(math.radians(-16), 3, 'X'))
    # spare shells on the stock side
    for i, y in enumerate((0.1, 0.16)):
        g.prism_x(0.055, 0.08, y, 0.09 - i * 0.015, 0.022, 8, "shell")
    return g

def build():
    sc = bpy.context.scene; sc.name = "Shotgun_Source"
    pal = os.path.join(OUT_DIR, "T_Shotgun_Palette.png"); G["write_palette"](pal)
    g = build_mesh()
    me = bpy.data.meshes.new("Shotgun"); g.bm.to_mesh(me); g.bm.free()
    for p in me.polygons: p.use_smooth = False
    ob = bpy.data.objects.new("Shotgun", me); sc.collection.objects.link(ob)
    mat = bpy.data.materials.new("M_Shotgun"); mat.use_nodes = True
    bs = next(n for n in mat.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); bs.inputs['Roughness'].default_value = 0.6
    tex = mat.node_tree.nodes.new("ShaderNodeTexImage"); tex.image = bpy.data.images.load(pal); tex.interpolation = 'Closest'
    mat.node_tree.links.new(tex.outputs['Color'], bs.inputs['Base Color'])
    me.materials.append(mat)
    muzzle = bpy.data.objects.new("Muzzle", None); sc.collection.objects.link(muzzle)
    muzzle.parent = ob; muzzle.location = (0, -0.6, 0.205); muzzle.empty_display_size = 0.05
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.5; sun.rotation_euler = (math.radians(45), 0, math.radians(-40))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.85, 0.84, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sc.render.resolution_x = 800; sc.render.resolution_y = 500; sc.render.engine = 'BLENDER_EEVEE'
    return sc, ob, muzzle

def render(sc, name, loc, target=(0, -0.15, 0.12)):
    G["render"](sc, name, loc, target)

def export(sc, ob, muzzle):
    win = bpy.context.window_manager.windows[0]
    for o in sc.objects: o.select_set(False)
    ob.select_set(True); muzzle.select_set(True)
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, "Shotgun.fbx"), use_selection=True, object_types={'MESH', 'EMPTY'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
