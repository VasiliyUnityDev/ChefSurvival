import bpy, bmesh, math, os
from mathutils import Vector, Matrix

# Bar counter segment (6 m) that tiles along the back wall: marks the restaurant edge / play-area border.
# Customer side faces -Y (becomes +Z in Unity, toward the arena).
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].update({"maroon": (128, 36, 44), "maroonDark": (92, 24, 32), "top": (222, 140, 62), "topDark": (180, 104, 44),
                 "beam": (120, 52, 44), "brass": (226, 170, 70), "shelf": (122, 104, 126), "plate": (244, 240, 232),
                 "pasta": (240, 184, 70), "steak": (110, 52, 36), "towel": (232, 222, 214), "stool": (186, 64, 56), "bowl": (180, 186, 196)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material, lathe = T["Part"], T["material"], M["lathe"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Environment")
os.makedirs(OUT_DIR, exist_ok=True)
L = 6.0  # segment length (X)

def counter(p):
    p.box((0, 0.05, 0.05), (L, 1.0, 0.1), "maroonDark")                         # plinth
    p.box((0, 0.05, 0.55), (L, 0.92, 0.9), "maroon")                            # body
    for i in range(4):                                                          # front panels
        x = -L / 2 + 0.75 + i * 1.5
        p.box((x, -0.42, 0.55), (1.2, 0.04, 0.62), "maroonDark", bevel=0.02)
        p.box((x, -0.445, 0.55), (1.04, 0.03, 0.48), "maroon", bevel=0.015)
    p.box((0, 0.0, 1.05), (L, 1.2, 0.1), "top", bevel=0.03)                     # wooden top
    p.box((0, -0.58, 1.0), (L, 0.06, 0.03), "topDark")
    p.cyl((0, -0.62, 0.22), 0.035, 0.035, L, 8, "brass", axis='X')              # foot rail
    for x in (-L / 2 + 0.4, 0, L / 2 - 0.4):
        p.box((x, -0.55, 0.22), (0.05, 0.14, 0.05), "brass")
    # back shelf (kitchen side)
    p.box((0, 0.85, 0.75), (L, 0.5, 1.4), "shelf", bevel=0.02)
    p.box((0, 0.85, 1.48), (L, 0.56, 0.06), "shelf")

def gantry(p):
    for sx in (-1, 1):
        x = sx * (L / 2 - 0.25)
        p.box((x, 0.25, 2.0), (0.18, 0.18, 1.9), "beam", bevel=0.02)
        p.box((x, 0.25, 1.2), (0.22, 0.22, 0.06), "brass")
        p.box((x, 0.25, 2.97), (0.26, 0.26, 0.22), "brass", bevel=0.02)
        b = Vector((x - sx * 0.5, 0.25, 2.88)); a = Vector((x, 0.25, 2.4)); d = b - a
        p.cyl((a + b) / 2, 0.035, 0.035, d.length, 6, "beam", rot=d.to_track_quat('Z', 'Y').to_matrix())
    p.box((0, 0.25, 2.97), (L - 0.3, 0.2, 0.18), "beam", bevel=0.02)
    for x in (-1.5, 1.5):                                                       # pendant lamps
        p.cyl((x, 0.25, 2.65), 0.015, 0.015, 0.45, 6, "brass")
        lathe(p, [(0.06, 2.42), (0.1, 2.38), (0.32, 2.2), (0.34, 2.16)], 10, "brass", cap_top=False, cx=x, cy=0.25)
        p.cyl((x, 0.25, 2.17), 0.24, 0.24, 0.02, 10, "glow")

def tableware(p):
    def plate(x, y, food):
        p.cyl((x, y, 1.115), 0.26, 0.22, 0.03, 12, "plate")
        if food == "pasta":
            lathe(p, [(0.15, 1.13), (0.13, 1.2), (0.05, 1.24)], 8, "pasta", cap_bottom=False, cx=x, cy=y)
            p.cyl((x, y, 1.25), 0.05, 0.03, 0.04, 6, "tomato")
        else:
            p.cyl((x, y, 1.16), 0.13, 0.12, 0.07, 8, "steak")
            for k in range(3):
                a = k * 2.1
                p.cyl((x + 0.17 * math.cos(a), y + 0.17 * math.sin(a), 1.15), 0.035, 0.03, 0.05, 6, "tomato" if k else "leaf")
    plate(-1.2, -0.15, "steak"); plate(0.0, -0.15, "pasta"); plate(1.9, 0.05, "steak")
    for k in range(5):                                                          # plate stack
        p.cyl((-2.3, 0.05, 1.12 + k * 0.035), 0.22, 0.2, 0.03, 12, "plate")
    lathe(p, [(0.08, 1.1), (0.12, 1.13), (0.12, 1.15)], 10, "brass", cx=-1.85, cy=-0.25)  # bell
    lathe(p, [(0.0001, 1.25), (0.07, 1.2), (0.1, 1.15)], 10, "brass", cap_bottom=False, cx=-1.85, cy=-0.25)
    # shelf items
    lathe(p, [(0.12, 1.51), (0.2, 1.6), (0.22, 1.7)], 10, "bowl", cap_top=False, cx=-1.6, cy=0.85)
    lathe(p, [(0.1, 1.51), (0.16, 1.58), (0.17, 1.64)], 10, "bowl", cap_top=False, cx=-1.0, cy=0.85)
    for k in range(4): p.cyl((-1.0 + 0.05 * (k - 1.5), 0.85, 1.63), 0.04, 0.04, 0.04, 6, "leaf")
    p.box((0.4, 0.62, 1.3), (0.4, 0.03, 0.5), "towel"); p.box((0.4, 0.61, 1.3), (0.4, 0.035, 0.05), "tomato")

def stools(p):
    for x in (-0.6, 0.8, 2.2):
        y = -1.05
        for sx in (-1, 1):
            for sy in (-1, 1):
                a = Vector((x + sx * 0.12, y + sy * 0.12, 0.7)); b = Vector((x + sx * 0.2, y + sy * 0.2, 0.0)); d = b - a
                p.cyl((a + b) / 2, 0.03, 0.03, d.length, 6, "topDark", rot=d.to_track_quat('Z', 'Y').to_matrix())
        lathe(p, [(0.16, 0.3), (0.17, 0.33)], 10, "brass", cx=x, cy=y)
        p.cyl((x, y, 0.72), 0.24, 0.24, 0.06, 12, "topDark")
        lathe(p, [(0.25, 0.75), (0.25, 0.82), (0.2, 0.88), (0.0001, 0.89)], 12, "stool", cap_top=False, cx=x, cy=y)

def build():
    sc = bpy.context.scene; sc.name = "Bar_Source"
    pal = os.path.join(OUT_DIR, "T_Bar_Palette.png"); T["png"](pal, T["PAL"])
    emi = {k: (T["PAL"][k] if k == "glow" else (0, 0, 0)) for k in T["KEYS"]}; T["png"](os.path.join(OUT_DIR, "T_Bar_Emission.png"), emi)
    mat = material("M_Bar", pal)
    p = Part(); counter(p); gantry(p); tableware(p); stools(p)
    ob = p.obj("BarSegment", mat)
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.0; sun.rotation_euler = (math.radians(45), 0, math.radians(-30))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.25, 0.24, 0.4, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 1.0
    sc.render.resolution_x = 1000; sc.render.resolution_y = 600; sc.render.engine = 'BLENDER_EEVEE'
    return ob

render = T["render"]

def export(ob):
    win = bpy.context.window_manager.windows[0]; sc = bpy.context.scene
    for o in sc.objects: o.select_set(False)
    ob.select_set(True)
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, "BarSegment.fbx"), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
