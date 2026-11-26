import bpy, bmesh, math, os
from mathutils import Vector, Matrix

# Chef's knife for the orbiting-knives skill. Lies flat (blade in the XY plane), tip = -Y (Unity +Z), pivot at the blade centre.
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].clear()
T["PAL"].update({"steel": (196, 206, 218), "edge": (240, 246, 252), "steelDark": (128, 138, 152), "bolster": (170, 176, 186),
                 "handle": (46, 40, 40), "handleHi": (74, 64, 62), "rivet": (226, 196, 120)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material = T["Part"], T["material"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Skills")

def prism(p, pts, z0, z1, key):
    b = bmesh.new()
    bot = [b.verts.new((x, y, z0)) for x, y in pts]
    top = [b.verts.new((x, y, z1)) for x, y in pts]
    b.faces.new(list(reversed(bot))); b.faces.new(top)
    n = len(pts)
    for i in range(n):
        j = (i + 1) % n
        b.faces.new([bot[i], bot[j], top[j], top[i]])
    p._merge(b, key)

def build_knife(p):
    # blade: straight spine (+X), curved cutting edge (-X) rising to the tip
    L = 0.72; W = 0.19; y0 = 0.12
    edge = []
    for i in range(8):
        t = i / 7.0
        y = y0 - t * L
        x = -W * 0.5 + (W * 0.85) * (t ** 3)
        edge.append((x, y))
    spine = [(W * 0.5, y0 - L * 0.98), (W * 0.5, y0)]
    pts = edge + spine
    prism(p, pts, -0.012, 0.012, "steel")
    # bright cutting-edge strip along the curve
    strip = [(x - 0.012, y) for x, y in edge[:-1]] + [(x + 0.02, y) for x, y in reversed(edge[:-1])]
    prism(p, strip, -0.008, 0.016, "edge")
    # bolster + handle with rivets
    p.box((0.0, y0 + 0.03, 0), (W * 0.95, 0.06, 0.05), "bolster", bevel=0.01)
    p.box((0.01, y0 + 0.24, 0), (0.12, 0.36, 0.07), "handle", bevel=0.025)
    p.box((0.01, y0 + 0.24, 0.032), (0.07, 0.3, 0.012), "handleHi")
    for y in (y0 + 0.14, y0 + 0.24, y0 + 0.34):
        p.cyl((0.01, y, 0.036), 0.017, 0.017, 0.012, 8, "rivet")
    return p

def build():
    sc = bpy.context.scene; sc.name = "Knife_Source"
    pal = os.path.join(OUT_DIR, "T_Knife_Palette.png"); T["png"](pal, T["PAL"])
    mat = material("M_Knife", pal)
    p = Part(); build_knife(p); ob = p.obj("Knife", mat)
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
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, "Knife.fbx"), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
