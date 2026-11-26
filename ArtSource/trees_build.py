import bpy, bmesh, math, os, random
from mathutils import Vector, Matrix

# Low-poly trees around the restaurant. One palette material for all variants, flat shading, pivot at the trunk base.
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].clear()
T["PAL"].update({"trunk": (104, 70, 52), "trunkDark": (78, 52, 40),
                 "pine0": (30, 70, 60), "pine1": (40, 88, 70), "pine2": (54, 108, 80), "pine3": (70, 128, 88),
                 "leaf0": (52, 96, 56), "leaf1": (70, 118, 62), "leaf2": (92, 140, 70),
                 "bush0": (46, 88, 58), "bush1": (64, 110, 66),
                 "rock0": (96, 100, 104), "rock1": (122, 126, 128), "rock2": (148, 150, 150),
                 "moss": (84, 118, 60), "woodCap": (196, 160, 112), "woodRing": (150, 112, 74), "bark": (92, 64, 48)})
BASE = dict(T["PAL"])

# colour variants: same keys, different tones / tier patterns
VARIANTS = {
    "": {},
    "_Dark": {"pine0": (20, 52, 50), "pine1": (28, 66, 60), "pine2": (36, 80, 66), "pine3": (46, 94, 72),
              "leaf0": (40, 74, 50), "leaf1": (52, 90, 56), "bush0": (34, 68, 50), "bush1": (46, 84, 56),
              "trunk": (84, 58, 46), "rock0": (74, 78, 84), "rock1": (94, 98, 104), "rock2": (114, 118, 122), "moss": (60, 92, 54)},
    "_Light": {"pine0": (56, 104, 66), "pine1": (74, 124, 72), "pine2": (96, 144, 78), "pine3": (122, 162, 86),
               "leaf0": (84, 128, 64), "leaf1": (108, 150, 72), "bush0": (76, 120, 66), "bush1": (100, 142, 72),
               "trunk": (124, 86, 60), "rock0": (118, 120, 120), "rock1": (146, 146, 144), "rock2": (172, 170, 166), "moss": (108, 142, 70)},
    "_Striped": {"pine0": (70, 122, 84), "pine1": (30, 70, 60), "pine2": (76, 128, 86), "pine3": (34, 76, 62),
                 "bush0": (40, 80, 60), "bush1": (82, 130, 82), "trunk": (96, 66, 52),
                 "rock0": (90, 92, 98), "rock1": (130, 132, 134), "rock2": (96, 98, 102), "moss": (70, 110, 66)},
    "_Olive": {"pine0": (60, 74, 44), "pine1": (78, 92, 50), "pine2": (98, 108, 56), "pine3": (120, 124, 64),
               "leaf0": (90, 96, 52), "leaf1": (114, 112, 60), "bush0": (78, 86, 48), "bush1": (100, 104, 56),
               "trunk": (110, 88, 70), "trunkDark": (90, 70, 56), "rock0": (104, 98, 90), "rock1": (128, 120, 108), "rock2": (152, 142, 126),
               "moss": (102, 110, 56)},
}
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material = T["Part"], T["material"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Environment")


def cone(p, z0, h, r, n, key, rnd, tilt=0.0):
    b = bmesh.new()
    bmesh.ops.create_cone(b, cap_ends=True, cap_tris=True, segments=n, radius1=r, radius2=0.0, depth=h)
    for v in b.verts:
        if v.co.z < h * 0.4:   # jitter the skirt so tiers aren't perfect
            v.co.x += rnd.uniform(-0.06, 0.06) * r; v.co.y += rnd.uniform(-0.06, 0.06) * r
            v.co.z += rnd.uniform(-0.05, 0.08) * h
    rot = Matrix.Rotation(rnd.uniform(0, math.pi), 4, 'Z') @ Matrix.Rotation(tilt, 4, 'X')
    p._merge(b, key, Matrix.Translation((0, 0, z0 + h / 2)) @ rot)


def blob(p, c, r, key, rnd, squash=0.85):
    b = bmesh.new()
    bmesh.ops.create_icosphere(b, subdivisions=1, radius=r)
    for v in b.verts:
        v.co *= 1 + rnd.uniform(-0.12, 0.12)
        v.co.z *= squash
    p._merge(b, key, Matrix.Translation(c) @ Matrix.Rotation(rnd.uniform(0, math.pi), 4, 'Z'))


def trunk(p, h, r, rnd):
    p.cyl((0, 0, h / 2), r, r * 0.7, h, 6, "trunk")
    p.cyl((0, 0, 0.06), r * 1.35, r * 1.1, 0.12, 6, "trunkDark")


def pine(seed, tiers, height, width=1.0):
    rnd = random.Random(seed); p = Part()
    trunk(p, height * 0.3, 0.16, rnd)
    keys = ["pine0", "pine1", "pine2", "pine3"]
    z = height * 0.18
    for i in range(tiers):
        f = 1 - i / tiers
        h = height * (0.42 - 0.05 * i)
        r = (1.25 * f + 0.35) * width
        cone(p, z, h, r, 7, keys[min(i, 3)], rnd, tilt=rnd.uniform(-0.05, 0.05))
        z += h * 0.52
    return p


def leafy(seed):
    rnd = random.Random(seed); p = Part()
    trunk(p, 1.5, 0.17, rnd)
    p.cyl((0.25, 0, 1.35), 0.07, 0.05, 0.6, 5, "trunk", rot=Matrix.Rotation(0.7, 3, 'Y'))
    blob(p, (0, 0, 2.2), 1.15, "leaf0", rnd)
    blob(p, (0.55, 0.3, 2.65), 0.85, "leaf1", rnd)
    blob(p, (-0.45, -0.2, 2.8), 0.8, "leaf1", rnd)
    blob(p, (0.05, 0.05, 3.25), 0.62, "leaf2", rnd)
    return p


def branch(p, start, direction, length, r0, r1, key, sides=5):
    """Tapered limb from start along direction."""
    d = Vector(direction).normalized()
    mid = Vector(start) + d * (length / 2)
    rot = d.to_track_quat('Z', 'Y').to_matrix()
    p.cyl(tuple(mid), r0, r1, length, sides, key, rot=rot)
    return Vector(start) + d * length


def dead(seed):
    """Dry leafless tree: bent trunk, a few forks and twigs."""
    rnd = random.Random(seed); p = Part()
    p.cyl((0, 0, 0.06), 0.26, 0.2, 0.12, 6, "trunkDark")
    top = branch(p, (0, 0, 0), (0.05, 0.02, 1), 1.6, 0.2, 0.14, "trunk", 6)
    top = branch(p, top - Vector((0, 0, 0.04)), (-0.12, 0.05, 1), 1.0, 0.14, 0.09, "trunk", 6)
    limbs = [((0.75, 0.2, 0.7), 1.3, top), ((-0.8, -0.3, 0.6), 1.1, top), ((0.2, -0.8, 0.75), 1.0, Vector((0.06, 0.03, 1.45))),
             ((-0.5, 0.75, 0.6), 1.0, Vector((0.06, 0.03, 1.2))), ((0.1, 0.25, 1), 0.8, top)]
    for direction, length, start in limbs:
        end = branch(p, start, direction, length, 0.09, 0.05, "trunk")
        d = Vector(direction).normalized()
        for k in range(2):
            twig = (d + Vector((rnd.uniform(-0.8, 0.8), rnd.uniform(-0.8, 0.8), rnd.uniform(0.2, 0.9)))).normalized()
            branch(p, end - d * 0.03, twig, rnd.uniform(0.4, 0.65), 0.045, 0.015, "trunkDark", 4)
        side = (d + Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), 0.6))).normalized()
        branch(p, Vector(start) + d * length * 0.5, side, rnd.uniform(0.45, 0.7), 0.05, 0.02, "trunk", 4)
    return p


def rock(p, c, r, key, rnd, squash=0.6, subdiv=2):
    """Rounded boulder: smooth low-frequency deformation instead of spiky per-vertex noise."""
    b = bmesh.new()
    bmesh.ops.create_icosphere(b, subdivisions=subdiv, radius=r)
    ph = [rnd.uniform(0, 6.28) for _ in range(6)]
    for v in b.verts:
        n = v.co.normalized()
        k = 1 + 0.10 * math.sin(n.x * 2.3 + ph[0]) * math.cos(n.y * 2.1 + ph[1]) + 0.06 * math.sin(n.z * 3.1 + ph[2]) \
              + 0.04 * math.sin((n.x + n.y) * 4.0 + ph[3])
        v.co *= k
        v.co.x *= 1 + 0.15 * math.sin(ph[4]); v.co.y *= 1 + 0.15 * math.cos(ph[5])
        v.co.z *= squash
        if v.co.z < 0: v.co.z *= 0.35              # flattened underside sits on the ground
    p._merge(b, key, Matrix.Translation(c) @ Matrix.Rotation(rnd.uniform(0, math.pi), 4, 'Z'))


def rock_big(seed):
    """Stacked cairn of three rounded stones, like the reference."""
    rnd = random.Random(seed); p = Part()
    rock(p, (0, 0, 0.32), 0.95, "rock0", rnd, 0.55)
    rock(p, (0.06, -0.04, 0.88), 0.62, "rock1", rnd, 0.6)
    rock(p, (0.02, 0.03, 1.3), 0.36, "rock2", rnd, 0.7)
    return p


def rock_cluster(seed):
    rnd = random.Random(seed); p = Part()
    rock(p, (0, 0, 0.26), 0.6, "rock1", rnd, 0.7)
    rock(p, (0.72, 0.28, 0.16), 0.4, "rock0", rnd, 0.7)
    rock(p, (-0.55, 0.42, 0.13), 0.33, "rock2", rnd, 0.7)
    rock(p, (0.25, -0.6, 0.1), 0.25, "rock0", rnd, 0.7, subdiv=1)
    return p


def rock_flat(seed):
    rnd = random.Random(seed); p = Part()
    rock(p, (0, 0, 0.18), 1.15, "rock0", rnd, 0.32)
    rock(p, (0.3, 0.15, 0.48), 0.5, "rock1", rnd, 0.6)
    return p


def log_piece(p, c, length, r, rnd, yaw=0.0, cap_dir=(1, 1)):
    """Lying log along X with sawn/broken ends showing rings."""
    rot = Matrix.Rotation(yaw, 3, 'Z')
    p.cyl(tuple(Vector(c)), r, r * 0.92, length, 8, "bark", axis='X', rot=rot)
    for sx, show in zip((-1, 1), cap_dir):
        if not show: continue
        end = Vector(c) + rot @ Vector((sx * length / 2, 0, 0))
        p.cyl(tuple(end + rot @ Vector((sx * 0.012, 0, 0))), r * 0.86, r * 0.86, 0.02, 8, "woodCap", axis='X', rot=rot)
        p.cyl(tuple(end + rot @ Vector((sx * 0.024, 0, 0))), r * 0.45, r * 0.45, 0.01, 8, "woodRing", axis='X', rot=rot)


def log_long(seed):
    rnd = random.Random(seed); p = Part()
    log_piece(p, (0, 0, 0.3), 3.2, 0.32, rnd)
    p.cyl((0.6, 0.3, 0.55), 0.07, 0.04, 0.6, 5, "bark", rot=Matrix.Rotation(-0.7, 3, 'X'))   # branch stub
    p.cyl((-0.9, -0.28, 0.5), 0.06, 0.03, 0.45, 5, "bark", rot=Matrix.Rotation(0.8, 3, 'X'))
    return p


def log_broken(seed):
    rnd = random.Random(seed); p = Part()
    log_piece(p, (-0.75, 0, 0.26), 1.6, 0.27, rnd, 0.0, (1, 0))
    log_piece(p, (0.8, 0.35, 0.24), 1.3, 0.25, rnd, 0.45, (0, 1))
    # jagged broken tips
    for c, yaw in (((0.06, 0, 0.26), 0.0), ((0.2, 0.08, 0.24), 0.45)):
        b = bmesh.new()
        bmesh.ops.create_cone(b, cap_ends=True, cap_tris=True, segments=6, radius1=0.24, radius2=0.04, depth=0.32)
        for v in b.verts: v.co.z += rnd.uniform(-0.05, 0.05)
        p._merge(b, "woodRing", Matrix.Translation(c) @ Matrix.Rotation(yaw, 4, 'Z') @ Matrix.Rotation(math.radians(90), 4, 'Y'))
    return p


def stump(seed):
    rnd = random.Random(seed); p = Part()
    p.cyl((0, 0, 0.25), 0.42, 0.36, 0.5, 8, "bark")
    p.cyl((0, 0, 0.505), 0.33, 0.33, 0.02, 8, "woodCap")
    p.cyl((0, 0, 0.52), 0.16, 0.16, 0.01, 8, "woodRing")
    for a in range(4):
        ang = a * math.pi / 2 + rnd.uniform(-0.3, 0.3)
        d = Vector((math.cos(ang), math.sin(ang), -0.35)).normalized()
        branch(p, Vector((math.cos(ang) * 0.3, math.sin(ang) * 0.3, 0.12)), d, 0.4, 0.12, 0.04, "bark")
    return p


def bush(seed):
    rnd = random.Random(seed); p = Part()
    blob(p, (0, 0, 0.35), 0.62, "bush0", rnd, 0.7)
    blob(p, (0.45, 0.2, 0.3), 0.45, "bush1", rnd, 0.7)
    blob(p, (-0.38, 0.25, 0.28), 0.42, "bush1", rnd, 0.7)
    return p


def smooth(o):
    """Smooth shading + drop the mesh so its lowest point is slightly below the ground (no floating)."""
    for poly in o.data.polygons: poly.use_smooth = True
    low = min(v.co.z for v in o.data.vertices)
    for v in o.data.vertices: v.co.z -= low + 0.08
    return o


def build():
    sc = bpy.context.scene; sc.name = "Trees_Source"
    for suffix, over in VARIANTS.items():
        T["PAL"].clear(); T["PAL"].update(BASE); T["PAL"].update(over)
        T["png"](os.path.join(OUT_DIR, "T_Trees_Palette%s.png" % suffix), T["PAL"])
    T["PAL"].clear(); T["PAL"].update(BASE)
    pal = os.path.join(OUT_DIR, "T_Trees_Palette.png")
    mat = material("M_Trees", pal)
    objs = {"Tree_PineA": pine(1, 3, 4.2).obj("Tree_PineA", mat),
            "Tree_PineB": pine(7, 4, 5.4).obj("Tree_PineB", mat),
            "Tree_PineC": pine(21, 3, 3.9, 1.18).obj("Tree_PineC", mat),
            "Tree_PineD": pine(33, 5, 6.4, 0.72).obj("Tree_PineD", mat),
            "Tree_Dead": dead(3).obj("Tree_Dead", mat),
            "Bush": bush(5).obj("Bush", mat),
            "Rock_Big": smooth(rock_big(11).obj("Rock_Big", mat)),
            "Rock_Cluster": smooth(rock_cluster(12).obj("Rock_Cluster", mat)),
            "Rock_Flat": smooth(rock_flat(13).obj("Rock_Flat", mat)),
            "Log_Long": log_long(14).obj("Log_Long", mat),
            "Log_Broken": log_broken(15).obj("Log_Broken", mat),
            "Stump": stump(16).obj("Stump", mat)}
    for i, o in enumerate(objs.values()): o.location = ((i % 5) * 3.4, (i // 5) * 4.0, 0)
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.5; sun.rotation_euler = (math.radians(45), 0, math.radians(-30))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.8, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sc.render.resolution_x = 1000; sc.render.resolution_y = 560; sc.render.engine = 'BLENDER_EEVEE'
    return objs

render = T["render"]


def export(objs):
    win = bpy.context.window_manager.windows[0]; sc = bpy.context.scene
    for name, ob in objs.items():
        saved = ob.location.copy(); ob.location = (0, 0, 0)
        for o in sc.objects: o.select_set(False)
        ob.select_set(True)
        with bpy.context.temp_override(window=win):
            bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, name + ".fbx"), use_selection=True, object_types={'MESH'},
                apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
        ob.location = saved
