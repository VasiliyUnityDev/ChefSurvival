import bpy, bmesh, math, os, random
from mathutils import Vector, Matrix

# One-piece bar counter for the restaurant hall (between the hall walls, 14.8 m). Night after closing:
# empty plates and glasses, a flower jug, table lanterns, stools pulled out and turned.
# Customer side faces -Y (becomes +Z in Unity; the object is rotated 180 in the scene so it faces the hall).
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].update({"wood": (150, 90, 50), "woodDark": (100, 58, 34), "woodLight": (190, 124, 70), "top": (214, 148, 82),
                 "topDark": (170, 108, 58), "brass": (226, 170, 70), "plate": (244, 240, 232), "plateRim": (206, 200, 190),
                 "glass": (186, 222, 232), "glassDark": (130, 178, 196), "towel": (240, 234, 224), "stripe": (200, 58, 52),
                 "jug": (234, 228, 216), "petal": (252, 246, 226), "pollen": (246, 196, 52), "leaf": (88, 150, 60),
                 "stool": (186, 64, 56), "bottle": (60, 110, 64), "cork": (196, 160, 110)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material, lathe = T["Part"], T["material"], M["lathe"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Environment")
L = 14.8
H = 1.1     # counter top height
random.seed(11)

def rotz(a): return Matrix.Rotation(math.radians(a), 3, 'Z')

def counter(p):
    p.box((0, 0.05, 0.06), (L, 1.0, 0.12), "woodDark", bevel=0.02)                          # plinth
    p.box((0, 0.05, 0.58), (L - 0.1, 0.9, 0.95), "wood")                                    # body
    n = 8; w = (L - 0.3) / n
    for i in range(n + 1):                                                                  # posts between panels
        x = -L / 2 + 0.15 + i * w
        p.box((x, -0.43, 0.58), (0.16, 0.08, 0.95), "woodDark", bevel=0.02)
    for i in range(n):                                                                      # framed panels
        x = -L / 2 + 0.15 + (i + 0.5) * w
        p.box((x, -0.405, 0.58), (w - 0.3, 0.03, 0.66), "woodLight", bevel=0.02)
        p.box((x, -0.42, 0.58), (w - 0.5, 0.03, 0.48), "wood", bevel=0.02)
        for k in range(3): p.box((x - (w - 0.6) / 2 + (k + 0.5) * (w - 0.6) / 3, -0.437, 0.58), (0.015, 0.01, 0.44), "woodDark")
    p.box((0, -0.43, 1.0), (L, 0.1, 0.08), "woodDark")                                      # top trim
    p.box((0, -0.02, H), (L + 0.12, 1.22, 0.1), "top", bevel=0.035)                         # counter top
    for k in range(1, 6): p.box((0, -0.62 + k * 0.2, H + 0.051), (L, 0.012, 0.004), "topDark")  # plank seams
    p.cyl((0, -0.66, 0.22), 0.035, 0.035, L - 0.2, 8, "brass", axis='X')                   # foot rail
    for x in (-L / 2 + 0.4, -L / 6, L / 6, L / 2 - 0.4):
        p.box((x, -0.57, 0.22), (0.05, 0.16, 0.05), "brass")
    # low back shelf on the kitchen side
    p.box((0, 0.85, 0.7), (L, 0.5, 1.3), "woodDark", bevel=0.02)
    p.box((0, 0.85, 1.38), (L + 0.06, 0.58, 0.06), "top")

def gantry(p):
    for x in (-L / 2 + 0.25, 0, L / 2 - 0.25):
        p.box((x, 0.85, 2.15), (0.16, 0.16, 1.5), "woodDark", bevel=0.02)
        p.box((x, 0.85, 1.45), (0.22, 0.22, 0.06), "brass")
    p.box((0, 0.85, 2.95), (L - 0.2, 0.2, 0.16), "woodDark", bevel=0.02)
    for x in (-5.4, -1.8, 1.8, 5.4):                                                         # pendant lamps
        p.cyl((x, 0.6, 2.88), 0.08, 0.08, 0.03, 8, "brass")
        p.box((x, 0.72, 2.92), (0.04, 0.26, 0.03), "brass")
        p.cyl((x, 0.6, 2.62), 0.012, 0.012, 0.5, 6, "brass")
        lathe(p, [(0.05, 2.38), (0.09, 2.34), (0.28, 2.16), (0.3, 2.12)], 12, "brass", cap_top=False, cx=x, cy=0.6)
        p.cyl((x, 0.6, 2.13), 0.2, 0.2, 0.02, 12, "glow")

def plate(p, x, y, stack=1):
    for k in range(stack):
        z = H + 0.065 + k * 0.032
        p.cyl((x, y, z), 0.25, 0.2, 0.028, 14, "plate")
        p.cyl((x, y, z + 0.016), 0.17, 0.17, 0.004, 14, "plateRim")

def glass(p, x, y, kind):
    z = H + 0.05
    if kind == "tumbler":
        lathe(p, [(0.055, z), (0.06, z + 0.02), (0.068, z + 0.17)], 8, "glass", cap_top=False, cx=x, cy=y)
        p.cyl((x, y, z + 0.012), 0.056, 0.056, 0.022, 8, "glassDark")
    elif kind == "wine":
        p.cyl((x, y, z + 0.008), 0.06, 0.06, 0.012, 8, "glass")
        p.cyl((x, y, z + 0.08), 0.012, 0.012, 0.14, 6, "glass")
        lathe(p, [(0.012, z + 0.15), (0.06, z + 0.19), (0.07, z + 0.25), (0.06, z + 0.3)], 8, "glass", cap_top=False, cx=x, cy=y)
    else:  # mug lying on its side
        b = bmesh.new(); bmesh.ops.create_cone(b, cap_ends=True, segments=8, radius1=0.07, radius2=0.075, depth=0.16)
        p._merge(b, "glass", Matrix.Translation((x, y, z + 0.07)) @ (rotz(random.uniform(0, 180)) @ Matrix.Rotation(math.radians(90), 3, 'X')).to_4x4())

def lantern(p, x, y):
    z = H + 0.05
    lathe(p, [(0.14, z), (0.14, z + 0.04), (0.06, z + 0.07), (0.05, z + 0.14)], 10, "brass", cx=x, cy=y)
    p.cyl((x, y, z + 0.29), 0.1, 0.1, 0.3, 10, "glow")
    for k in range(4):
        a = k * math.pi / 2 + math.pi / 4
        p.box((x + 0.105 * math.cos(a), y + 0.105 * math.sin(a), z + 0.29), (0.03, 0.03, 0.32), "brass")
    lathe(p, [(0.15, z + 0.44), (0.13, z + 0.48), (0.04, z + 0.58), (0.0001, z + 0.6)], 10, "brass", cap_bottom=True, cap_top=False, cx=x, cy=y)
    p.cyl((x, y, z + 0.65), 0.05, 0.05, 0.02, 8, "brass", axis='X')

def jug(p, x, y):
    z = H + 0.05
    lathe(p, [(0.09, z), (0.13, z + 0.08), (0.13, z + 0.2), (0.08, z + 0.3), (0.09, z + 0.34)], 12, "jug", cap_top=False, cx=x, cy=y)
    p.box((x + 0.14, y, z + 0.2), (0.04, 0.03, 0.14), "jug")
    for k in range(6):  # daisies
        a = k * 1.05 + 0.3; r = 0.08 + 0.05 * (k % 2)
        tip = Vector((x + r * math.cos(a), y + r * math.sin(a), z + 0.5 + 0.06 * (k % 3)))
        base = Vector((x, y, z + 0.28)); d = tip - base
        p.cyl((base + tip) / 2, 0.008, 0.008, d.length, 4, "leaf", rot=d.to_track_quat('Z', 'Y').to_matrix())
        p.cyl(tip, 0.06, 0.06, 0.012, 8, "petal"); p.cyl(tip + Vector((0, 0, 0.01)), 0.022, 0.022, 0.012, 6, "pollen")

def towel(p, x):
    # draped over the front edge, red stripes
    p.box((x, -0.25, H + 0.056), (0.45, 0.7, 0.012), "towel")
    p.box((x, -0.63, H - 0.12), (0.45, 0.012, 0.36), "towel")
    for dx in (-0.12, 0.12):
        p.box((x + dx, -0.25, H + 0.063), (0.03, 0.7, 0.004), "stripe"); p.box((x + dx, -0.637, H - 0.12), (0.03, 0.004, 0.36), "stripe")

def tableware(p):
    plate(p, -6.4, -0.1, 6); plate(p, -5.8, 0.15, 4); jug(p, -6.6, 0.3 + 0.05)
    lantern(p, -4.4, 0.2)
    plate(p, -3.4, -0.18); glass(p, -3.0, 0.1, "tumbler"); glass(p, -2.8, -0.15, "wine")
    towel(p, -1.6)
    plate(p, -0.6, -0.15); plate(p, 0.0, 0.2, 3); glass(p, 0.45, -0.05, "mug")
    lantern(p, 1.4, 0.2)
    plate(p, 2.4, -0.12); glass(p, 2.8, 0.15, "wine"); glass(p, 3.05, 0.02, "tumbler"); glass(p, 3.25, 0.2, "tumbler")
    plate(p, 4.2, 0.05, 5)
    lantern(p, 5.3, 0.2)
    plate(p, 6.2, -0.15); glass(p, 6.6, 0.1, "wine")
    # bell + bottles on the back shelf
    lathe(p, [(0.08, H + 0.05), (0.12, H + 0.08), (0.12, H + 0.1)], 10, "brass", cx=-2.2, cy=-0.3)
    lathe(p, [(0.0001, H + 0.2), (0.07, H + 0.15), (0.1, H + 0.1)], 10, "brass", cap_bottom=False, cx=-2.2, cy=-0.3)
    for i, x in enumerate((-5.0, -4.85, 3.6, 3.75, 3.9)):
        lathe(p, [(0.07, 1.41), (0.08, 1.45), (0.08, 1.7), (0.03, 1.8), (0.03, 1.9)], 8, "bottle", cx=x, cy=0.85)
        p.cyl((x, 0.85, 1.92), 0.032, 0.032, 0.04, 6, "cork")
    for x in (-1.2, -0.9, 0.9, 1.2):
        plate(p, x, 0.85, 1) if False else None
        lathe(p, [(0.055, 1.41), (0.068, 1.58)], 8, "glass", cap_top=False, cx=x, cy=0.85)

def stool(p, x, y, yaw, tipped=False):
    q = Part()
    for sx in (-1, 1):
        for sy in (-1, 1):
            a = Vector((sx * 0.12, sy * 0.12, 0.7)); b = Vector((sx * 0.2, sy * 0.2, 0.0)); d = b - a
            q.cyl((a + b) / 2, 0.03, 0.03, d.length, 6, "woodDark", rot=d.to_track_quat('Z', 'Y').to_matrix())
    lathe(q, [(0.16, 0.3), (0.17, 0.33)], 10, "brass")
    q.cyl((0, 0, 0.72), 0.24, 0.24, 0.06, 12, "woodDark")
    lathe(q, [(0.25, 0.75), (0.25, 0.82), (0.2, 0.88), (0.0001, 0.89)], 12, "stool", cap_top=False)
    # low backrest so the turn is readable from above
    for sx in (-1, 1): q.box((sx * 0.16, 0.2, 0.98), (0.04, 0.04, 0.26), "woodDark")
    q.box((0, 0.2, 1.1), (0.42, 0.06, 0.12), "stool", bevel=0.02)
    Mx = Matrix.Translation((x, y, 0)) @ rotz(yaw).to_4x4()
    if tipped: Mx = Matrix.Translation((x, y, 0.24)) @ rotz(yaw).to_4x4() @ Matrix.Rotation(math.radians(-90), 4, 'X') @ Matrix.Translation((0, 0, -0.24))
    p.add(q, Mx)

def stools(p):
    # (x, pulled-out distance, yaw) -- facing the bar is yaw 180 (back toward the hall)
    for x, y, yaw in ((-6.0, -1.05, 180), (-4.2, -1.5, 145), (-2.3, -1.1, 200), (-0.3, -1.75, 120),
                      (1.8, -1.08, 175), (3.7, -1.55, 215), (5.9, -1.15, 160)):
        stool(p, x, y, yaw)

def build():
    sc = bpy.context.scene; sc.name = "BarLong_Source"
    pal = os.path.join(OUT_DIR, "T_BarLong_Palette.png"); T["png"](pal, T["PAL"])
    emi = {k: (T["PAL"][k] if k == "glow" else (0, 0, 0)) for k in T["KEYS"]}; T["png"](os.path.join(OUT_DIR, "T_BarLong_Emission.png"), emi)
    mat = material("M_BarLong", pal)
    p = Part(); counter(p); gantry(p); tableware(p); stools(p)
    ob = p.obj("BarCounter", mat)
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.0; sun.rotation_euler = (math.radians(45), 0, math.radians(-30))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.3, 0.3, 0.4, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 1.0
    sc.render.resolution_x = 1200; sc.render.resolution_y = 600; sc.render.engine = 'BLENDER_EEVEE'
    return ob

render = T["render"]

def export(ob):
    win = bpy.context.window_manager.windows[0]
    for o in bpy.context.scene.objects: o.select_set(False)
    ob.select_set(True)
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, "BarCounter.fbx"), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
