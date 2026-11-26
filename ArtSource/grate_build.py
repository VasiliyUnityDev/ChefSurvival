import bpy, bmesh, math, os
from mathutils import Vector, Matrix

# Sewer grate that fills the arched rat hole of Wall_Holes. Front = -Y (Unity +Z), up = +Z, pivot at the bottom centre.
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].clear()
T["PAL"].update({"iron": (58, 60, 64), "ironLight": (96, 100, 106), "rust": (132, 76, 44), "slime": (92, 150, 60), "pit": (14, 18, 12)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material = T["Part"], T["material"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Environment")

R, SIDE = 0.5, 0.45            # arch half width and straight side height (matches wall_build.py)
BAR = 0.05                     # bar thickness


def arch_y(x):
    """Top of the opening at horizontal offset x."""
    if abs(x) >= R: return SIDE
    return SIDE + math.sqrt(R * R - x * x)


def bar(p, a, b, key, t=BAR, depth=0.06):
    a, b = Vector(a), Vector(b); d = b - a
    rot = d.normalized().to_track_quat('Z', 'Y').to_matrix()
    p.box(tuple((a + b) / 2), (t, depth, d.length + t * 0.6), key, rot=rot)


def build_grate():
    p = Part()
    inset = 0.04
    # arched frame
    pts = [(-R + inset, 0.0), (-R + inset, SIDE)]
    n = 10
    for i in range(1, n):
        ang = math.pi - math.pi * i / n
        pts.append(((R - inset) * math.cos(ang), SIDE + (R - inset) * math.sin(ang)))
    pts += [(R - inset, SIDE), (R - inset, 0.0)]
    for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
        bar(p, (x0, 0, z0), (x1, 0, z1), "iron", t=0.08, depth=0.09)
    bar(p, (-R + inset, 0, 0.04), (R - inset, 0, 0.04), "iron", t=0.08, depth=0.09)
    # vertical bars up to the arch
    for i in range(-3, 4):
        x = i * 0.12
        top = arch_y(x) - inset - 0.02
        bar(p, (x, 0, 0.06), (x, 0, top), "rust" if i % 3 == 0 else "ironLight")
    # cross bars
    for z in (0.32, 0.62):
        half = math.sqrt(max(0.0, (R - inset) ** 2 - max(0.0, z - SIDE) ** 2)) if z > SIDE else R - inset
        bar(p, (-half, 0, z), (half, 0, z), "iron", t=0.05, depth=0.07)
    # bolts and a slime drip at the bottom
    for x in (-0.38, 0.38):
        p.cyl((x, -0.05, 0.62), 0.025, 0.025, 0.03, 6, "ironLight", axis='Y')
    p.box((0.05, -0.04, 0.035), (0.5, 0.03, 0.03), "slime", bevel=0.01)
    return p


def build_floor_grate():
    """Square sewer grate lying in the floor: frame, slots, dark pit under it. Top at z=0.04."""
    p = Part()
    H = 0.62; F = 0.1; z = 0.025
    p.box((0, 0, -0.01), (2 * H, 2 * H, 0.02), "pit")                       # dark hole beneath
    for s in (-1, 1):
        p.box((s * (H - F / 2), 0, z), (F, 2 * H, 0.05), "iron", bevel=0.015)
        p.box((0, s * (H - F / 2), z), (2 * H, F, 0.05), "iron", bevel=0.015)
    for i in range(-3, 4):
        p.box((i * 0.15, 0, z - 0.005), (0.05, 2 * H - F, 0.04), "rust" if i % 3 == 0 else "ironLight")
    p.box((0, 0, z), (2 * H - F, 0.06, 0.045), "iron")
    for sx in (-1, 1):
        for sy in (-1, 1):
            p.cyl((sx * (H - F / 2), sy * (H - F / 2), z + 0.03), 0.03, 0.03, 0.02, 6, "ironLight")
    p.box((0.2, -0.3, 0.0), (0.35, 0.18, 0.01), "slime")
    return p


def build():
    sc = bpy.context.scene; sc.name = "Grate_Source"
    pal = os.path.join(OUT_DIR, "T_Grate_Palette.png"); T["png"](pal, T["PAL"])
    mat = material("M_Grate", pal)
    ob = build_grate().obj("Grate", mat)
    fl = build_floor_grate().obj("FloorGrate", mat); fl.location.x = 2.0
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.5; sun.rotation_euler = (math.radians(45), 0, math.radians(-30))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.8, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sc.render.resolution_x = 600; sc.render.resolution_y = 600; sc.render.engine = 'BLENDER_EEVEE'
    return ob

render = T["render"]


def export(ob, name="Grate"):
    win = bpy.context.window_manager.windows[0]; sc = bpy.context.scene
    saved = ob.location.copy(); ob.location = (0, 0, 0)
    for o in sc.objects: o.select_set(False)
    ob.select_set(True)
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, name + ".fbx"), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
    ob.location = saved
