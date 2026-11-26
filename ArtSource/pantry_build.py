import bpy, bmesh, math, os, random
from mathutils import Vector, Matrix

# Food storage: pallets with sacks, canned goods and vegetable crates, half-covered by a canvas tarp.
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].update({"wood": (214, 138, 64), "woodDark": (158, 94, 42), "sack": (232, 210, 172), "sackDark": (204, 176, 134),
                 "wheat": (232, 128, 40), "jar": (234, 150, 48), "potato": (198, 150, 92), "carrot": (238, 120, 36),
                 "apple": (206, 38, 36), "tarp": (86, 116, 108), "tarpDark": (62, 88, 82), "rope": (196, 168, 118)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material, lathe, build_can = T["Part"], T["material"], M["lathe"], M["build_can"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Buildings")
os.makedirs(OUT_DIR, exist_ok=True)
random.seed(11)

def pallet(p, cx, cy, w=1.2, d=1.1):
    for sx in (-1, 0, 1):                                   # blocks
        for sy in (-1, 1):
            p.box((cx + sx * (w / 2 - 0.08), cy + sy * (d / 2 - 0.1), 0.05), (0.16, 0.18, 0.10), "woodDark", bevel=0.015)
    for sy in (-1, 1):                                      # stringers
        p.box((cx, cy + sy * (d / 2 - 0.1), 0.12), (w, 0.16, 0.05), "wood", bevel=0.012)
    for i in range(5):                                      # top planks
        p.box((cx - w / 2 + 0.12 + i * (w - 0.24) / 4, cy, 0.17), (0.2, d, 0.04), "wood", bevel=0.012)
    return 0.19

def sack(p, x, y, z, s=1.0, rz=0.0):
    q = Part()
    lathe(q, [(0.05, 0.0), (0.21, 0.02), (0.25, 0.14), (0.23, 0.30), (0.13, 0.40), (0.11, 0.43), (0.17, 0.50), (0.12, 0.52)], 8, "sack")
    q.box((0, -0.235, 0.18), (0.11, 0.02, 0.15), "wheat")                     # wheat emblem
    q.box((0, -0.235, 0.12), (0.02, 0.025, 0.1), "wheat")
    q.box((0, 0, 0.43), (0.25, 0.25, 0.03), "rope")
    p.add(q, Matrix.Translation((x, y, z)) @ Matrix.Rotation(math.radians(rz), 4, 'Z') @ Matrix.Scale(s, 4))

def crate(p, x, y, z, w, d, h, rz=0.0):
    q = Part()
    q.box((0, 0, 0.02), (w, d, 0.04), "woodDark")
    for sx in (-1, 1):
        q.box((sx * (w / 2 - 0.02), 0, h / 2), (0.04, d, h), "wood", bevel=0.01)
        q.box((0, sx * (d / 2 - 0.02), h / 2), (w, 0.04, h), "wood", bevel=0.01)
        q.box((0, sx * (d / 2 + 0.005), h * 0.55), (w * 0.96, 0.02, 0.03), "woodDark")
    p.add(q, Matrix.Translation((x, y, z)) @ Matrix.Rotation(math.radians(rz), 4, 'Z'))

def blob(p, c, r, key, n=6, sz=1.0):
    lathe(p, [(0.0001, -r * sz), (r * 0.7, -r * 0.7 * sz), (r, 0), (r * 0.7, r * 0.7 * sz), (0.0001, r * sz)], n, key, False, False, c[0], c[1])
    # shift in z: lathe builds around z=0 -> move
def ball(p, x, y, z, r, key, n=6, sz=1.0):
    q = Part(); blob(q, (0, 0), r, key, n, sz); p.add(q, Matrix.Translation((x, y, z)))

def carrot(p, x, y, z):
    q = Part()
    q.cyl((0, 0, -0.06), 0.035, 0.005, 0.18, 6, "carrot")
    q.box((0, 0, 0.06), (0.03, 0.03, 0.08), "leaf", rot=Matrix.Rotation(math.radians(random.uniform(-25, 25)), 3, 'X'))
    q.box((0.02, 0, 0.05), (0.025, 0.025, 0.07), "leaf", rot=Matrix.Rotation(math.radians(30), 3, 'Y'))
    p.add(q, Matrix.Translation((x, y, z)))

def jar(p, x, y, z):
    q = Part(); lathe(q, [(0.08, 0.0), (0.085, 0.14), (0.07, 0.16)], 8, "jar")
    q.cyl((0, 0, 0.175), 0.085, 0.09, 0.04, 8, "cream")
    p.add(q, Matrix.Translation((x, y, z)))

def build_goods(p):
    # front-left pallet: sacks
    sack(p, -0.62, -0.35, 0.19, 1.25, 10); sack(p, -0.92, -0.62, 0.19, 0.85, -20); sack(p, -0.32, -0.66, 0.19, 0.8, 25)
    # front-right pallet: crate with cans and jars
    crate(p, 0.62, -0.45, 0.19, 0.95, 0.7, 0.24)
    for x, y in ((0.36, -0.5), (0.58, -0.5)):
        build_can(p, x, y, 0.38, Matrix.Scale(0.8, 4))
    build_can(p, 0.47, -0.5, 0.63, Matrix.Scale(0.8, 4))
    jar(p, 0.78, -0.5, 0.23); jar(p, 0.95, -0.5, 0.23)
    # back pallets (under the tarp edge): vegetable crates
    for i, (x, kind) in enumerate(((-0.85, "potato"), (-0.42, "carrot"), (0.02, "apple"))):
        crate(p, x, 0.45, 0.19, 0.42, 0.6, 0.26)
        for k in range(6):
            px = x + (k % 2 - 0.5) * 0.17 + random.uniform(-0.02, 0.02); py = 0.45 + (k // 2 - 1) * 0.17
            if kind == "carrot": carrot(p, px, py, 0.44)
            elif kind == "potato": ball(p, px, py, 0.40, 0.08, "potato", 6, 0.75)
            else: ball(p, px, py, 0.41, 0.075, "apple", 6)
    # stacked boxes and a tall sack in the back-right, mostly under the tarp
    crate(p, 0.6, 0.45, 0.19, 0.8, 0.7, 0.32, 5)
    crate(p, 0.62, 0.48, 0.51, 0.7, 0.6, 0.3, -8)
    sack(p, 1.05, 0.15, 0.19, 1.1, 40)

def build_pallets(p):
    for cx, cy in ((-0.62, -0.5), (0.62, -0.5), (-0.62, 0.55), (0.62, 0.55)):
        pallet(p, cx, cy)

def build_tarp(p):
    # height field draped over the back half: soft maximum of the covered stacks
    stacks = [(0.25, 1.0, 0.1, 0.85, 0.9), (0.85, 1.3, -0.15, 0.5, 0.8), (-0.05, 0.2, 0.25, 0.7, 0.5)]
    def h(x, y):
        z = 0.2
        for x0, x1, y0, y1, top in stacks:
            dx = max(x0 - x, 0, x - x1); dy = max(y0 - y, 0, y - y1)
            d = math.hypot(dx, dy)
            z = max(z, top - d * 1.9)
        return z + 0.03 * math.sin(x * 9) * math.cos(y * 7)
    nx, ny = 10, 9; X0, X1, Y0, Y1 = -0.2, 1.42, -0.15, 1.2
    b = bmesh.new()
    grid = [[b.verts.new((X0 + (X1 - X0) * i / nx, Y0 + (Y1 - Y0) * j / ny, 0)) for i in range(nx + 1)] for j in range(ny + 1)]
    for row in grid:
        for v in row:
            v.co.z = h(v.co.x, v.co.y)
            if v.co.y < 0.05: v.co.z = max(0.2, v.co.z - 0.08)  # front edge hangs a bit lower
    for j in range(ny):
        for i in range(nx):
            b.faces.new((grid[j][i], grid[j][i + 1], grid[j + 1][i + 1], grid[j + 1][i]))
    bmesh.ops.solidify(b, geom=b.faces[:], thickness=0.025)
    p._merge(b, "tarp")
    for x in (0.35, 1.0):                                           # ropes over the tarp
        pts = [Vector((x, Y0 + (Y1 - Y0) * t / 8, 0)) for t in range(9)]
        for a, c in zip(pts, pts[1:]):
            a.z = h(a.x, a.y) + 0.03; c.z = h(c.x, c.y) + 0.03
            d = c - a
            p.cyl((a + c) / 2, 0.018, 0.018, d.length, 5, "rope", rot=d.to_track_quat('Z', 'Y').to_matrix())

def build():
    sc = bpy.context.scene; sc.name = "Pantry_Source"
    pal = os.path.join(OUT_DIR, "T_Pantry_Palette.png"); T["png"](pal, T["PAL"])
    mat = material("M_Pantry", pal)
    objs = {}
    p = Part(); build_pallets(p); objs["Pallets"] = p.obj("Pallets", mat)
    p = Part(); build_goods(p); objs["Goods"] = p.obj("Goods", mat)
    p = Part(); build_tarp(p); objs["Tarp"] = p.obj("Tarp", mat)
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.5; sun.rotation_euler = (math.radians(45), 0, math.radians(-35))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.7, 0.66, 0.64, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sc.render.resolution_x = 900; sc.render.resolution_y = 650; sc.render.engine = 'BLENDER_EEVEE'
    return objs

render = T["render"]

def export(objs):
    win = bpy.context.window_manager.windows[0]; sc = bpy.context.scene
    for o in sc.objects: o.select_set(False)
    for o in objs.values(): o.select_set(True)
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, "Pantry.fbx"), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
