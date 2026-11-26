import bpy, bmesh, math, os
from mathutils import Vector, Matrix

# Skill icons for the HUD slots: renders of the skill objects on a transparent background.
# run_icon(key) builds one icon in an empty scene and writes ArtSource/renders/icons/<key>.png
ART = r"D:\Unity\Projects\DuckSurvival\ArtSource"
OUT = os.path.join(ART, "renders", "icons")
os.makedirs(OUT, exist_ok=True)

def load(script):
    G = {"__name__": script}
    exec(open(os.path.join(ART, script + "_build.py"), encoding="utf-8").read(), G)
    return G

def meshes(): return [o for o in bpy.context.scene.objects if o.type == 'MESH']

def setup_render(size=256):
    sc = bpy.context.scene
    sc.render.engine = 'BLENDER_EEVEE'; sc.render.film_transparent = True
    sc.render.resolution_x = sc.render.resolution_y = size
    sc.view_settings.view_transform = 'Standard'
    for o in list(sc.objects):
        if o.type in ('CAMERA', 'LIGHT'): bpy.data.objects.remove(o)
    w = bpy.data.worlds.new("IconWorld"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.75, 0.72, 0.7, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 1.1
    sun = bpy.data.objects.new("Key", bpy.data.lights.new("Key", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.2; sun.rotation_euler = (math.radians(40), math.radians(-10), math.radians(-35))
    rim = bpy.data.objects.new("Rim", bpy.data.lights.new("Rim", 'SUN')); sc.collection.objects.link(rim)
    rim.data.energy = 1.4; rim.rotation_euler = (math.radians(-55), 0, math.radians(150))
    cam = bpy.data.objects.new("IconCam", bpy.data.cameras.new("IconCam")); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.type = 'ORTHO'
    return sc, cam

def frame(cam, objs, yaw=-35, pitch=30, pad=1.12):
    d = Matrix.Rotation(math.radians(yaw), 3, 'Z') @ Matrix.Rotation(math.radians(-pitch), 3, 'X') @ Vector((0, -1, 0))
    rot = (-d).to_track_quat('-Z', 'Y')
    cam.rotation_euler = rot.to_euler()
    R = rot.to_matrix().inverted()
    pts = []
    for o in objs:
        for c in o.bound_box: pts.append(o.matrix_world @ Vector(c))
    loc = [R @ p for p in pts]
    xs = [p.x for p in loc]; ys = [p.y for p in loc]; zs = [p.z for p in loc]
    cx, cy = (min(xs) + max(xs)) / 2, (min(ys) + max(ys)) / 2
    cam.data.ortho_scale = max(max(xs) - min(xs), max(ys) - min(ys)) * pad
    centre = R.inverted() @ Vector((cx, cy, max(zs) + 5))
    cam.location = centre; cam.data.clip_end = 100

def render(key):
    sc = bpy.context.scene; sc.render.filepath = os.path.join(OUT, key + ".png")
    with bpy.context.temp_override(window=bpy.context.window_manager.windows[0], scene=sc): bpy.ops.render.render(write_still=True)

def dup(ob, mat4):
    o2 = ob.copy(); o2.data = ob.data; bpy.context.scene.collection.objects.link(o2); o2.matrix_world = mat4 @ ob.matrix_world; return o2

# ---------- small new props (own palette) ----------
def props_part():
    M = load("mortar"); T = M["T"]
    T["PAL"].update({"glass": (196, 226, 200), "oil": (236, 186, 52), "oilDark": (196, 140, 30), "cork": (196, 150, 100),
                     "salt": (246, 244, 240), "cap": (190, 196, 206), "capDark": (140, 146, 160), "chili": (222, 48, 40),
                     "chiliDark": (170, 30, 30), "stem": (80, 150, 56), "pot": (150, 156, 168), "potDark": (100, 104, 116),
                     "steam": (240, 244, 248), "hat": (250, 248, 244), "hatShade": (220, 216, 210), "star": (255, 196, 40), "band": (200, 60, 50)})
    T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
    pal = os.path.join(OUT, "T_Icons_Palette.png"); T["png"](pal, T["PAL"])
    return M, T, T["Part"], T["material"](M_NAME, pal), M["lathe"]
M_NAME = "M_IconProps"

def oil(Part, mat, lathe):
    p = Part()
    lathe(p, [(0.22, 0.0), (0.26, 0.05), (0.26, 0.55), (0.12, 0.8), (0.08, 0.95), (0.09, 1.02)], 14, "glass")
    lathe(p, [(0.235, 0.02), (0.245, 0.05), (0.245, 0.45)], 14, "oil", cap_top=True)
    p.cyl((0, 0, 1.06), 0.075, 0.07, 0.12, 10, "cork")
    p.box((0, -0.255, 0.3), (0.28, 0.02, 0.2), "salt")
    lathe(p, [(0.0001, 0.005), (0.55, 0.005), (0.6, 0.02), (0.0001, 0.03)], 16, "oilDark", cx=0.45, cy=0.1)
    return [p.obj("Oil", mat)]

def salt(Part, mat, lathe):
    p = Part()
    lathe(p, [(0.2, 0.0), (0.22, 0.05), (0.2, 0.5), (0.22, 0.6)], 14, "salt")
    lathe(p, [(0.225, 0.58), (0.23, 0.68), (0.17, 0.8), (0.0001, 0.84)], 14, "cap", cap_top=False)
    for k in range(5):
        a = k * 2 * math.pi / 5
        p.cyl((0.08 * math.cos(a), 0.08 * math.sin(a), 0.8), 0.018, 0.018, 0.03, 6, "capDark")
    for k in range(9):
        a = k * 0.7; r = 0.35 + 0.06 * (k % 3)
        p.box((r * math.cos(a) + 0.15, r * math.sin(a) - 0.1, 0.02), (0.05, 0.05, 0.05), "salt", rot=Matrix.Rotation(a, 3, 'Z'))
    return [p.obj("Salt", mat)]

def chili(Part, mat, lathe):
    objs = []
    for i, (x, yaw, s) in enumerate(((-0.2, 20, 1.0), (0.15, -15, 0.9), (0.0, 60, 0.8))):
        p = Part()
        pts = [(0.11, 0.0), (0.13, 0.12), (0.11, 0.35), (0.07, 0.6), (0.02, 0.8), (0.0001, 0.84)]
        lathe(p, pts, 10, "chili" if i != 1 else "chiliDark", cap_bottom=True, cap_top=False)
        p.cyl((0, 0, -0.03), 0.09, 0.07, 0.06, 8, "stem"); p.cyl((0, 0, -0.12), 0.02, 0.02, 0.14, 6, "stem")
        o = p.obj("Chili%d" % i, mat)
        o.rotation_euler = (math.radians(80), math.radians(15 * (i - 1)), math.radians(yaw)); o.location = (x, i * 0.18, 0.12); o.scale = (s, s, s)
        objs.append(o)
    return objs

def steam(Part, mat, lathe):
    p = Part()
    lathe(p, [(0.42, 0.0), (0.45, 0.05), (0.45, 0.48), (0.48, 0.5)], 16, "pot", cap_top=False)
    lathe(p, [(0.4, 0.47), (0.4, 0.05)], 16, "potDark", cap_bottom=False, cap_top=False)
    for sx in (-1, 1): p.box((sx * 0.52, 0, 0.38), (0.14, 0.08, 0.05), "potDark")
    for (x, y, z, r) in ((0.0, 0, 0.7, 0.18), (0.12, 0, 0.92, 0.15), (-0.1, 0.05, 1.08, 0.13), (0.05, 0, 1.25, 0.1), (-0.18, 0, 0.78, 0.13)):
        b = bmesh.new(); bmesh.ops.create_icosphere(b, subdivisions=1, radius=r); p._merge(b, "steam", Matrix.Translation((x, y, z)))
    return [p.obj("Steam", mat)]

def hat(Part, mat, lathe):
    p = Part()
    lathe(p, [(0.3, 0.0), (0.31, 0.22)], 16, "hatShade")
    p.cyl((0, 0, 0.12), 0.312, 0.312, 0.08, 16, "band")
    for k in range(6):  # puffy top
        a = k * math.pi / 3
        b = bmesh.new(); bmesh.ops.create_icosphere(b, subdivisions=2, radius=0.22); p._merge(b, "hat", Matrix.Translation((0.2 * math.cos(a), 0.2 * math.sin(a), 0.42)))
    b = bmesh.new(); bmesh.ops.create_icosphere(b, subdivisions=2, radius=0.26); p._merge(b, "hat", Matrix.Translation((0, 0, 0.5)))
    star = [(0.0, 0.11)]; pts = []
    for k in range(10):
        a = math.pi / 2 + k * math.pi / 5; r = 0.11 if k % 2 == 0 else 0.045
        pts.append((r * math.cos(a), r * math.sin(a)))
    b = bmesh.new(); vs = [b.verts.new((x, 0, z)) for x, z in pts]; b.faces.new(vs)
    bmesh.ops.extrude_face_region(b, geom=b.faces[:]); 
    for v in b.verts[len(vs):]: v.co.y -= 0.03
    p._merge(b, "star", Matrix.Translation((0, -0.3, 0.13)))
    return [p.obj("Hat", mat)]

def run_icon(key):
    bpy.ops.wm.read_homefile(use_empty=True)
    if key == "CheeseBait":
        objs = [load("cheese")["build"]()]
    elif key == "KnifeOrbit":
        k = load("knife")["build"](); k.rotation_euler = (0, 0, math.radians(40))
        k2 = dup(k, Matrix.Translation((0.05, 0.25, 0.05)) @ Matrix.Rotation(math.radians(-80), 4, 'Z'))
        objs = [k, k2]
    elif key == "FryingPan":
        objs = [load("pan")["build"]()]
    elif key == "SecondPistol":
        sc, g, mz = load("gun")["build"](); g.rotation_euler = (0, 0, math.radians(15))
        g2 = dup(g, Matrix.Translation((0.25, 0.35, 0.02)) @ Matrix.Rotation(math.radians(-30), 4, 'Z'))
        objs = [g, g2]
    elif key == "FlamingSpatula":
        S = load("spatula"); sp = S["build"]()
        fp = S["Part"]()
        for (x, y, h, r, key) in ((-0.12, -0.3, 0.42, 0.09, "hot"), (0.1, -0.22, 0.55, 0.11, "hot"), (0.0, -0.05, 0.36, 0.08, "hot"),
                                  (-0.02, -0.24, 0.32, 0.07, "hotCore"), (0.12, -0.36, 0.28, 0.06, "hotCore")):
            S["M"]["lathe"](fp, [(0.0001, 0), (r, h * 0.18), (r * 0.8, h * 0.45), (r * 0.35, h * 0.75), (0.0001, h)], 8, key, cx=x, cy=y + 0.02)
        fl = fp.obj("Flames", sp.data.materials[0])
        for o in (sp, fl): o.rotation_euler = (math.radians(20), 0, math.radians(-40))
        objs = [sp, fl]
    elif key == "IceCubes":
        I = load("ice"); P = I["Part"](); 
        for c, rz, rx in (((0, 0, 0.15), 15, 0), ((0.34, 0.12, 0.12), -25, 12), ((0.12, 0.36, 0.42), 40, 25)):
            I["cube"](P, c, 0.3, Matrix.Rotation(math.radians(rz), 3, 'Z') @ Matrix.Rotation(math.radians(rx), 3, 'X'))
        objs = [P.obj("IceIcon", I["material"]("M_IceIcon", os.path.join(I["OUT_DIR"], "T_Ice_Palette.png")))]
    elif key == "Shotgun":
        sc, g, mz = load("shotgun")["build"](); objs = [g]
    else:
        M, T, Part, mat, lathe = props_part()
        objs = {"OilTrail": oil, "SaltMark": salt, "SpiceVolley": chili, "SteamBurst": steam, "ChefCommand": hat}[key](Part, mat, lathe)
    for o in meshes():
        if o not in objs: o.hide_render = True
    sc, cam = setup_render()
    bpy.context.view_layer.update()
    frame(cam, objs)
    render(key)
    return key
