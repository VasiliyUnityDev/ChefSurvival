import bpy, bmesh, math, os, random
from mathutils import Vector, Matrix

# Food table (income building): a sturdy wooden table with a red checked runner and food that grows with the level.
# Objects: Table, Food1 (level 1), Food2 (added at level 2), Food3 (added at level 3). Front = -Y, pivot bottom centre.
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].clear()
T["PAL"].update({"wood": (156, 96, 54), "woodDark": (108, 64, 36), "woodLight": (196, 132, 76), "cloth": (204, 56, 50), "clothLight": (246, 236, 222),
                 "plate": (244, 240, 232), "chicken": (214, 132, 54), "chickenDark": (170, 92, 36), "bread": (222, 164, 86), "breadDark": (176, 114, 52),
                 "cheese": (252, 204, 64), "cheeseRind": (236, 146, 38), "pot": (70, 70, 78), "soup": (226, 120, 50), "bowl": (186, 120, 70),
                 "apple": (214, 46, 40), "orange": (246, 150, 40), "pear": (176, 206, 70), "leaf": (88, 150, 60), "cake": (250, 222, 200),
                 "cream": (255, 248, 240), "berry": (200, 30, 60), "sausage": (178, 76, 54), "bottle": (60, 110, 64), "cork": (196, 160, 110),
                 "tomato": (226, 52, 40), "carrot": (240, 130, 40), "grape": (120, 60, 140), "mug": (236, 230, 214), "beer": (240, 180, 60),
                 "foam": (255, 252, 240), "fish": (150, 170, 186), "fishDark": (100, 118, 136), "pie": (214, 150, 76), "ham": (200, 96, 86), "bone": (244, 236, 220)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material, lathe = T["Part"], T["material"], M["lathe"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Buildings")
W, D, H = 1.9, 1.15, 0.82   # table size and top height
random.seed(3)

def blob(p, c, r, key, sx=1.0, sy=1.0, sz=1.0, sub=1):
    b = bmesh.new(); bmesh.ops.create_icosphere(b, subdivisions=sub, radius=r)
    p._merge(b, key, Matrix.Translation(c) @ Matrix.Diagonal((sx, sy, sz, 1.0)))

def table(p):
    p.box((0, 0, H - 0.04), (W, D, 0.08), "wood", bevel=0.02)
    for k in range(1, 5): p.box((-W / 2 + k * W / 5, 0, H + 0.001), (0.012, D - 0.02, 0.004), "woodDark")
    for sx in (-1, 1):
        for sy in (-1, 1): p.box((sx * (W / 2 - 0.12), sy * (D / 2 - 0.12), (H - 0.08) / 2), (0.1, 0.1, H - 0.08), "woodDark", bevel=0.015)
        p.box((sx * (W / 2 - 0.12), 0, 0.18), (0.06, D - 0.3, 0.07), "woodDark")
    p.box((0, 0, 0.18), (W - 0.3, 0.07, 0.07), "woodDark")
    for sy in (-1, 1): p.box((0, sy * (D / 2 - 0.06), H - 0.13), (W - 0.28, 0.04, 0.1), "wood")
    # checked runner across the table, hanging over the front and back
    n = 6; cw = 0.62 / n
    for i in range(n):
        for j in range(int(D / cw) + 1):
            y = -D / 2 + (j + 0.5) * cw
            if y > D / 2: continue
            p.box((-0.31 + (i + 0.5) * cw, y, H + 0.006), (cw, cw, 0.008), "cloth" if (i + j) % 2 == 0 else "clothLight")
    for sy in (-1, 1):
        for i in range(n):
            for j in range(3):
                p.box((-0.31 + (i + 0.5) * cw, sy * (D / 2 + 0.006), H - (j + 0.5) * cw), (cw, 0.008, cw), "cloth" if (i + j) % 2 == 0 else "clothLight")

def plate(p, x, y, r=0.24):
    p.cyl((x, y, H + 0.03), r, r * 0.8, 0.03, 14, "plate")

def food1(p):
    # roast chicken on a plate, bread loaf, cheese wedge
    plate(p, -0.15, 0.0, 0.3)
    blob(p, (-0.15, 0.0, H + 0.15), 0.17, "chicken", 1.25, 1.0, 0.8, 2)
    for sx in (-1, 1):
        blob(p, (-0.15 + sx * 0.12, -0.15, H + 0.1), 0.07, "chickenDark", 0.8, 1.3, 0.8)
        p.cyl((-0.15 + sx * 0.14, -0.24, H + 0.1), 0.02, 0.02, 0.08, 6, "plate", axis='Y')
    blob(p, (0.5, 0.12, H + 0.09), 0.13, "bread", 1.7, 0.95, 0.7, 2)
    for k in range(3): p.box((0.38 + k * 0.12, 0.12, H + 0.17), (0.02, 0.15, 0.015), "breadDark", rot=Matrix.Rotation(0.3, 3, 'Z'))
    q = Part(); q.box((0, 0, 0.07), (0.26, 0.2, 0.14), "cheese"); q.box((0, 0.1, 0.07), (0.27, 0.02, 0.15), "cheeseRind")
    for c in ((-0.05, -0.101, 0.08), (0.06, -0.101, 0.04)): q.cyl(c, 0.025, 0.025, 0.01, 8, "cheeseRind", axis='Y')
    p.add(q, Matrix.Translation((-0.68, -0.25, H + 0.01)) @ Matrix.Rotation(0.4, 4, 'Z'))

    # extra: tomatoes, a plate of buns, a bunch of carrots
    for dx, dy in ((0, 0), (0.1, 0.04), (0.04, -0.09), (-0.08, -0.04)):
        blob(p, (0.12 + dx, -0.38 + dy, H + 0.06), 0.06, "tomato", sub=1)
        p.box((0.12 + dx, -0.38 + dy, H + 0.12), (0.03, 0.03, 0.02), "leaf")
    plate(p, -0.42, 0.34, 0.22)
    for dx, dy in ((-0.07, -0.04), (0.07, -0.03), (0.0, 0.07)):
        blob(p, (-0.42 + dx, 0.34 + dy, H + 0.09), 0.075, "bread", 1.1, 1.1, 0.75, 2)
    for k in range(4):
        a = -0.4 + k * 0.25
        c = Vector((0.78 + 0.03 * k, 0.38, H + 0.04)); d = Vector((math.cos(a), math.sin(a) * 0.3, 0.05)).normalized()
        b = bmesh.new(); bmesh.ops.create_cone(b, cap_ends=True, segments=6, radius1=0.035, radius2=0.004, depth=0.26)
        p._merge(b, "carrot", Matrix.Translation(c) @ d.to_track_quat('Z', 'Y').to_matrix().to_4x4())
        p.box((c.x - d.x * 0.15, c.y - d.y * 0.15, c.z), (0.05, 0.03, 0.03), "leaf")

def food2(p):
    # soup pot
    lathe(p, [(0.17, H + 0.01), (0.2, H + 0.05), (0.2, H + 0.26), (0.21, H + 0.28)], 14, "pot", cap_top=False, cx=0.62, cy=-0.22)
    p.cyl((0.62, -0.22, H + 0.24), 0.19, 0.19, 0.02, 14, "soup")
    for sx in (-1, 1): p.box((0.62 + sx * 0.23, -0.22, H + 0.22), (0.06, 0.04, 0.03), "pot")

    # extra: grapes, two beer mugs, a baguette
    for i in range(10):
        a = i * 2.4; r = 0.03 + 0.012 * (i % 3)
        blob(p, (-0.38 + r * math.cos(a), -0.4 + r * math.sin(a) - i * 0.006, H + 0.05 + (0.035 if i % 3 == 0 else 0)), 0.035, "grape", sub=1)
    for x, y in ((0.12, 0.44), (0.27, 0.4)):
        lathe(p, [(0.055, H), (0.06, H + 0.14)], 10, "mug", cap_top=False, cx=x, cy=y)
        p.cyl((x, y, H + 0.135), 0.056, 0.056, 0.01, 10, "beer"); blob(p, (x, y, H + 0.15), 0.05, "foam", 1, 1, 0.5)
        p.box((x + 0.07, y, H + 0.07), (0.025, 0.02, 0.08), "mug")
    p.box((-0.02, 0.3, H + 0.05), (0.42, 0.07, 0.07), "bread", bevel=0.03, rot=Matrix.Rotation(0.5, 3, 'Z'))

def food3(p):
    # layered cake, sausages on a board, bottle
    lathe(p, [(0.2, H + 0.04), (0.2, H + 0.16), (0.15, H + 0.17), (0.15, H + 0.27), (0.0001, H + 0.28)], 16, "cake", cap_top=False, cx=0.2, cy=0.3)
    p.cyl((0.2, 0.3, H + 0.02), 0.24, 0.24, 0.03, 16, "plate")
    lathe(p, [(0.205, H + 0.155), (0.205, H + 0.17)], 16, "cream", cap_top=False, cap_bottom=False, cx=0.2, cy=0.3)
    for k in range(6):
        a = k * math.pi / 3; blob(p, (0.2 + 0.1 * math.cos(a), 0.3 + 0.1 * math.sin(a), H + 0.29), 0.03, "berry", sub=1)
    p.box((-0.32, -0.3, H + 0.02), (0.46, 0.26, 0.04), "woodLight", bevel=0.01)
    for k in range(4): p.cyl((-0.32, -0.38 + k * 0.055, H + 0.07), 0.025, 0.025, 0.36, 8, "sausage", axis='X')
    lathe(p, [(0.06, H), (0.07, H + 0.04), (0.07, H + 0.25), (0.025, H + 0.33), (0.025, H + 0.4)], 10, "bottle", cx=-0.78, cy=0.32)
    p.cyl((-0.78, 0.32, H + 0.42), 0.028, 0.028, 0.04, 6, "cork")

    # extra: a fish on a platter, a pie, a ham leg
    p.cyl((0.36, -0.44, H + 0.02), 0.2, 0.18, 0.025, 12, "plate")
    blob(p, (0.36, -0.44, H + 0.07), 0.09, "fish", 1.9, 0.75, 0.5)
    p.box((0.56, -0.44, H + 0.07), (0.07, 0.01, 0.08), "fishDark", rot=Matrix.Rotation(0.6, 3, 'X'))
    lathe(p, [(0.13, H), (0.14, H + 0.06), (0.1, H + 0.09), (0.0001, H + 0.1)], 12, "pie", cap_top=False, cx=-0.88, cy=-0.02)
    blob(p, (-0.15, 0.36, H + 0.1), 0.1, "ham", 1.5, 1.0, 0.85)
    p.cyl((-0.33, 0.36, H + 0.1), 0.02, 0.02, 0.14, 6, "bone", axis='X')

def build():
    sc = bpy.context.scene; sc.name = "FoodTable_Source"
    pal = os.path.join(OUT_DIR, "T_FoodTable_Palette.png"); T["png"](pal, T["PAL"])
    mat = material("M_FoodTable", pal)
    objs = {}
    for name, fn in (("Table", table), ("Food1", food1), ("Food2", food2), ("Food3", food3)):
        p = Part(); fn(p); objs[name] = p.obj(name, mat)
    return objs

def export(objs):
    win = bpy.context.window_manager.windows[0]
    for o in bpy.context.scene.objects: o.select_set(False)
    for o in objs.values(): o.select_set(True)
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, "FoodTable.fbx"), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
