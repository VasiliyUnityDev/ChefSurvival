import bpy, bmesh, math, os
from mathutils import Vector, Matrix

# Frying pan for the boomerang skill. Pan lies flat (spins around Z in Blender = Y in Unity), pivot at pan centre.
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].update({"panOut": (52, 54, 62), "panIn": (88, 92, 102), "panRim": (150, 156, 168), "handle": (120, 66, 38), "handleDark": (86, 46, 26),
                 "egg": (250, 246, 236), "yolk": (255, 190, 40)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material, lathe = T["Part"], T["material"], M["lathe"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Skills")
os.makedirs(OUT_DIR, exist_ok=True)

def build_pan(p):
    lathe(p, [(0.0001, -0.06), (0.30, -0.06), (0.36, -0.03), (0.40, 0.06)], 16, "panOut", cap_bottom=False, cap_top=False)
    lathe(p, [(0.40, 0.06), (0.42, 0.075), (0.37, 0.075)], 16, "panRim", cap_bottom=False, cap_top=False)
    lathe(p, [(0.37, 0.075), (0.33, 0.0), (0.27, -0.035), (0.0001, -0.035)], 16, "panIn", cap_bottom=False, cap_top=False)
    # fried egg in the pan: white blob + yolk
    lathe(p, [(0.0001, -0.03), (0.17, -0.03), (0.18, -0.015), (0.0001, -0.012)], 10, "egg", cap_bottom=False, cap_top=False, cx=0.05, cy=0.03)
    lathe(p, [(0.0001, -0.012), (0.06, -0.012), (0.045, 0.02), (0.0001, 0.03)], 8, "yolk", cap_bottom=False, cap_top=False, cx=0.06, cy=0.04)
    # handle (+X), riveted to the side, slightly tilted up
    tilt = Matrix.Rotation(math.radians(-8), 3, 'Y')
    p.box((0.47, 0, 0.04), (0.14, 0.09, 0.05), "panOut", bevel=0.015, rot=tilt)
    p.box((0.78, 0, 0.08), (0.5, 0.1, 0.07), "handle", bevel=0.03, rot=tilt)
    p.box((0.58, 0, 0.055), (0.05, 0.11, 0.08), "gold", bevel=0.01, rot=tilt)
    p.cyl((0.98, 0, 0.11), 0.03, 0.03, 0.11, 8, "handleDark", axis='Y')

def build():
    sc = bpy.context.scene; sc.name = "Pan_Source"
    pal = os.path.join(OUT_DIR, "T_Skills_Palette.png"); T["png"](pal, T["PAL"])
    mat = material("M_Skills", pal)
    p = Part(); build_pan(p); ob = p.obj("FryingPan", mat)
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.5; sun.rotation_euler = (math.radians(40), 0, math.radians(-30))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.78, 0.76, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sc.render.resolution_x = 700; sc.render.resolution_y = 500; sc.render.engine = 'BLENDER_EEVEE'
    return ob

render = T["render"]

def export(ob):
    win = bpy.context.window_manager.windows[0]; sc = bpy.context.scene
    for o in sc.objects: o.select_set(False)
    ob.select_set(True)
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, "FryingPan.fbx"), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
