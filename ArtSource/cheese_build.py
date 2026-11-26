import bpy, bmesh, math, os
from mathutils import Vector, Matrix

# Cheese bait skill: wedge of swiss cheese with three dynamite sticks taped on top. Pivot at the bottom centre, front = -Y.
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
# own palette (T_Skills_Palette is used by the pan UVs, so it must not change)
T["PAL"].clear()
T["PAL"].update({"cheese": (252, 204, 64), "cheeseTop": (255, 222, 104), "hole": (206, 150, 30), "rind": (236, 146, 38),
                 "dyn": (210, 48, 40), "dynDark": (150, 32, 28), "tape": (44, 42, 46), "cap": (242, 228, 200),
                 "fuse": (70, 58, 46), "spark": (255, 236, 150), "label": (250, 246, 236)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material = T["Part"], T["material"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Skills")
os.makedirs(OUT_DIR, exist_ok=True)

H = 0.34  # wedge height

def wedge(p):
    # sector of a cheese wheel: apex at front (-Y), arc at back
    b = bmesh.new()
    n = 6; R = 0.78; half = math.radians(28)
    apex = Vector((0, -0.42, 0))
    pts = [apex] + [apex + Vector((R * math.sin(a), R * math.cos(a), 0)) for a in [(-half + 2 * half * i / n) for i in range(n + 1)]]
    bot = [b.verts.new(v) for v in pts]
    top = [b.verts.new(v + Vector((0, 0, H))) for v in pts]
    b.faces.new(list(reversed(bot))); b.faces.new(top)
    m = len(pts)
    for i in range(m):
        j = (i + 1) % m
        b.faces.new([bot[i], bot[j], top[j], top[i]])
    me = bpy.data.meshes.new("tmp"); b.to_mesh(me); b.free()
    # colour by face: top lighter, arc faces = rind
    bb = bmesh.new(); bb.from_mesh(me); bpy.data.meshes.remove(me)
    bmesh.ops.recalc_face_normals(bb, faces=bb.faces[:])
    vm = [p.bm.verts.new(v.co) for v in bb.verts]
    for f in bb.faces:
        nf = p.bm.faces.new([vm[v.index] for v in f.verts])
        c = f.calc_center_median()
        if f.normal.z > 0.9: key = "cheeseTop"
        elif f.normal.z < -0.9: key = "hole"
        elif c.y > 0.05 and abs(f.normal.x) < 0.75 and f.normal.y > 0.2 and len(f.verts) == 4 and (c - apex).length > R * 0.9: key = "rind"
        else: key = "cheese"
        for l in nf.loops: l[p.uv].uv = T["uv_of"](key)
    bb.free()

def holes(p):
    # shallow dark discs on both side faces and on the top
    apex = Vector((0, -0.42, 0)); ang = math.radians(28)
    for s in (-1, 1):
        d = Vector((s * math.sin(ang), math.cos(ang), 0)); nrm = Vector((s * math.cos(ang), -math.sin(ang), 0))
        rot = nrm.to_track_quat('Z', 'Y').to_matrix()
        for t, z, r in [(0.28, 0.17, 0.06), (0.5, 0.1, 0.045), (0.62, 0.24, 0.035)]:
            p.cyl(apex + d * t + Vector((0, 0, z)), r, r, 0.02, 8, "hole", rot=rot)
    for x, y, r in [(0.08, 0.0, 0.045), (-0.12, 0.3, 0.04)]:
        p.cyl((x, y, H + 0.002), r, r, 0.012, 8, "hole")

def dynamite(p):
    zc = H + 0.075
    sticks = [Vector((-0.078, 0.12, zc)), Vector((0.078, 0.12, zc)), Vector((0.0, 0.12, zc + 0.13))]
    for pos in sticks:
        p.cyl(pos, 0.072, 0.072, 0.56, 10, "dyn", axis='Y')
        for sy in (-1, 1):
            p.cyl(pos + Vector((0, sy * 0.282, 0)), 0.064, 0.064, 0.012, 10, "cap", axis='Y')
        p.cyl(pos + Vector((0, 0.03, 0)), 0.0735, 0.0735, 0.1, 10, "label", axis='Y')
    # tape bands holding the bundle to the cheese
    for y in (-0.06, 0.3):
        p.box((0, y, zc + 0.06), (0.34, 0.045, 0.3), "tape", bevel=0.03)
    # fuses: from the back ends, twisted together and rising
    tip = Vector((0.0, 0.5, zc + 0.36))
    for pos in sticks:
        a = pos + Vector((0, 0.29, 0)); mid = Vector((pos.x * 0.5, 0.46, pos.z + 0.12))
        for s0, e in ((a, mid), (mid, tip)):
            dd = e - s0; rot = dd.normalized().to_track_quat('Z', 'Y').to_matrix()
            p.cyl((s0 + e) * 0.5, 0.014, 0.014, dd.length + 0.02, 6, "fuse", rot=rot)
    p.cyl(tip + Vector((0, 0, 0.03)), 0.04, 0.0, 0.08, 6, "spark")

def build():
    sc = bpy.context.scene; sc.name = "Cheese_Source"
    pal = os.path.join(OUT_DIR, "T_Cheese_Palette.png"); T["png"](pal, T["PAL"])
    mat = material("M_CheeseBait", pal)
    p = Part(); wedge(p); holes(p); dynamite(p)
    ob = p.obj("CheeseBait", mat)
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
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, "CheeseBait.fbx"), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
