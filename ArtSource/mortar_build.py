import bpy, bmesh, math, os
from mathutils import Vector, Matrix

# Reuses helpers from turret_build.py (palette, Part, base, preview), adds tomato-can mortar.
T = {"__name__": "turret"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\turret_build.py", encoding="utf-8").read(), T)
T["PAL"].update({"leaf": (88, 150, 60), "tomato": (226, 52, 40)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material, empty = T["Part"], T["material"], T["empty"]
OUT_DIR = T["OUT_DIR"]

def lathe(p, prof, n, key, cap_bottom=True, cap_top=True, cx=0.0, cy=0.0):
    b = bmesh.new(); rings = []
    for r, z in prof:
        rings.append([b.verts.new((cx + r * math.cos(2 * math.pi * i / n), cy + r * math.sin(2 * math.pi * i / n), z)) for i in range(n)])
    for a, c in zip(rings, rings[1:]):
        for i in range(n): b.faces.new((a[i], a[(i + 1) % n], c[(i + 1) % n], c[i]))
    if cap_bottom: b.faces.new(rings[0][::-1])
    if cap_top: b.faces.new(rings[-1])
    p._merge(b, key)

def build_body(p):
    lathe(p, [(0.58, 0.0), (0.60, 0.04)], 20, "cream")
    lathe(p, [(0.57, 0.04), (0.57, 0.12)], 20, "red")
    lathe(p, [(0.62, 0.12), (0.63, 0.18)], 20, "cream")
    lathe(p, [(0.60, 0.18), (0.62, 0.32), (0.58, 0.45), (0.48, 0.56), (0.30, 0.64)], 20, "red")
    lathe(p, [(0.53, 0.50), (0.535, 0.55)], 20, "cream")                         # cream band on the dome
    p.box((0, -0.60, 0.33), (0.30, 0.06, 0.13), "knob", bevel=0.03)               # glow slot frame
    p.box((0, -0.625, 0.33), (0.22, 0.04, 0.07), "glow", bevel=0.02)
    for sx in (-1, 1):
        p.cyl((sx * 0.62, 0, 0.36), 0.09, 0.09, 0.12, 10, "cream", axis='X', bevel=0.02)   # handle mount
        p.box((sx * 0.70, 0, 0.47), (0.14, 0.10, 0.08), "copper", bevel=0.03)
        p.box((sx * 0.80, 0, 0.36), (0.09, 0.10, 0.30), "copper", bevel=0.035)
        p.box((sx * 0.72, 0, 0.23), (0.17, 0.10, 0.08), "copper", bevel=0.03)

def build_neck(p):
    lathe(p, [(0.30, 0.0), (0.24, 0.10), (0.18, 0.28), (0.19, 0.40), (0.24, 0.50)], 16, "red", cap_bottom=False, cap_top=False)
    lathe(p, [(0.24, 0.50), (0.29, 0.50), (0.29, 0.60), (0.20, 0.60), (0.17, 0.45)], 16, "cream", cap_bottom=False, cap_top=True)
    lathe(p, [(0.16, 0.45), (0.16, 0.452)], 12, "slot", cap_bottom=False, cap_top=True)  # dark inside

def build_can(p, cx=0.0, cy=0.0, cz=0.0, rot=None):
    q = Part()
    lathe(q, [(0.12, -0.15), (0.12, 0.15)], 12, "red")
    for z in (-0.15, 0.15):
        q.cyl((0, 0, z), 0.13, 0.13, 0.035, 12, "steel")
    q.cyl((0, 0, 0.17), 0.09, 0.09, 0.01, 12, "steel")
    for sy in (-1, 1):
        q.cyl((0, sy * 0.122, 0), 0.085, 0.085, 0.012, 10, "cream", axis='Y')      # label
        q.cyl((0, sy * 0.13, -0.005), 0.045, 0.045, 0.01, 8, "tomato", axis='Y')
        q.box((0.0, sy * 0.135, 0.045), (0.05, 0.01, 0.02), "leaf")
    m = Matrix.Translation((cx, cy, cz)) @ (rot or Matrix.Identity(4))
    p.add(q, m)

def build():
    sc = bpy.context.scene; sc.name = "Mortar_Source"
    pal = os.path.join(OUT_DIR, "T_Mortar_Palette.png"); T["png"](pal, T["PAL"])
    emi = {k: (T["PAL"][k] if k == "glow" else (0, 0, 0)) for k in T["KEYS"]}; T["png"](os.path.join(OUT_DIR, "T_Mortar_Emission.png"), emi)
    mat = material("M_Mortar", pal)
    objs = {}
    p = Part(); T["build_base"](p); objs["Base"] = p.obj("Base", mat)
    objs["Yaw"] = empty("Yaw", None, (0, 0, 0.31))
    p = Part(); build_body(p); objs["Body"] = p.obj("Body", mat, None, (0, 0, 0.31))
    p = Part(); build_neck(p); objs["Neck"] = p.obj("Neck", mat, None, (0, 0, 0.93))
    objs["Muzzle"] = empty("Muzzle", None, (0, 0, 1.5))
    p = Part(); build_can(p); objs["Can"] = p.obj("TomatoCan", mat, None, (3, 0, 0.5))
    # ruined
    rmat = material("M_MortarRuined", pal, 0.55)
    p = Part(); T["build_base"](p)
    lathe(p, [(0.58, 0.31), (0.60, 0.35), (0.57, 0.43), (0.63, 0.49), (0.60, 0.58)], 20, "red")  # broken lower dome
    lathe(p, [(0.52, 0.58), (0.30, 0.60)], 20, "slot", cap_bottom=False)
    nq = Part(); build_neck(nq)
    p.add(nq, Matrix.Translation((-0.55, 0.55, 0.22)) @ Matrix.Rotation(math.radians(95), 4, 'Y') @ Matrix.Rotation(math.radians(30), 4, 'Z'))
    hq = Part(); hq.box((0.0, 0, 0.0), (0.09, 0.10, 0.30), "copper", bevel=0.035); hq.box((-0.08, 0, 0.13), (0.17, 0.10, 0.08), "copper", bevel=0.03)
    p.add(hq, Matrix.Translation((0.72, -0.45, 0.06)) @ Matrix.Rotation(math.radians(90), 4, 'X') @ Matrix.Rotation(math.radians(40), 4, 'Z'))
    build_can(p, 0.55, 0.6, 0.13, Matrix.Rotation(math.radians(90), 4, 'X') @ Matrix.Rotation(math.radians(20), 4, 'Y'))
    build_can(p, -0.7, -0.5, 0.15)
    for i, (x, y) in enumerate(((0.3, -0.75), (-0.2, 0.8), (0.8, 0.1))):
        p.box((x, y, 0.05), (0.14, 0.1, 0.08), ("red", "cream", "copper")[i], rot=Matrix.Rotation(math.radians(35 * i), 3, 'Z'))
    objs["Ruined"] = p.obj("Mortar_Ruined", rmat, None, (-3, 0, 0))
    # preview rig
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.5; sun.rotation_euler = (math.radians(45), 0, math.radians(-35))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.86, 0.85, 0.84, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sc.render.resolution_x = 800; sc.render.resolution_y = 600; sc.render.engine = 'BLENDER_EEVEE'
    return objs

render = T["render"]

def export(objs):
    win = bpy.context.window_manager.windows[0]; sc = bpy.context.scene
    def go(names, file, at_origin=None):
        saved = None
        for o in sc.objects: o.select_set(False)
        if at_origin: saved = objs[at_origin].location.copy(); objs[at_origin].location = (0, 0, 0)
        for n in names: objs[n].select_set(True)
        with bpy.context.temp_override(window=win):
            bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, file), use_selection=True, object_types={'MESH', 'EMPTY'},
                apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
        if saved is not None: objs[at_origin].location = saved
    go(["Base", "Yaw", "Body", "Neck", "Muzzle"], "Mortar.fbx")
    go(["Ruined"], "Mortar_Ruined.fbx", "Ruined")
    go(["Can"], "TomatoCan.fbx", "Can")
