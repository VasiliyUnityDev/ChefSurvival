import bpy, bmesh, math, os, random
from mathutils import Vector, Matrix

# Kitchen interior props along the walls: wall lantern, shelf with dishes, shelf with herb jars, crates, sacks on a pallet,
# cabinet with copper pans. Front = -Y (Unity +Z, faces into the room), up = +Z, pivot at floor level against the wall.
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].clear()
T["PAL"].update({
    "wood": (150, 98, 58), "woodDark": (104, 66, 40), "woodLight": (186, 134, 84), "iron": (52, 50, 54), "ironLight": (98, 96, 100),
    "glass": (255, 214, 120), "plate": (236, 232, 220), "plateRim": (170, 190, 205), "bowl": (210, 160, 110), "cup": (120, 150, 190),
    "jarGlass": (190, 205, 190), "lid": (150, 92, 50), "herbGreen": (96, 150, 64), "herbDark": (62, 108, 48), "pickle": (178, 156, 60),
    "jam": (176, 52, 48), "honey": (232, 162, 40), "sack": (214, 196, 160), "sackDark": (176, 156, 120), "rope": (160, 130, 90),
    "copper": (204, 112, 64), "copperDark": (150, 76, 44), "cloth": (210, 70, 60), "clothLight": (240, 220, 200), "crate": (176, 128, 76)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material = T["Part"], T["material"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Environment")


def lantern(p):
    """Wall lantern on a bracket; the glass cell is emissive in Unity (separate object Glow)."""
    p.box((0, 0.02, 1.9), (0.1, 0.04, 0.3), "iron")                       # wall plate
    p.box((0, -0.16, 2.0), (0.04, 0.32, 0.04), "iron")                    # arm
    p.box((0, -0.3, 1.88), (0.26, 0.26, 0.04), "iron")                    # bottom
    p.box((0, -0.3, 2.16), (0.3, 0.3, 0.05), "iron")                      # top
    p.cyl((0, -0.3, 2.24), 0.12, 0.02, 0.14, 6, "iron")                   # roof
    for sx in (-1, 1):
        for sy in (-1, 1):
            p.box((sx * 0.12, -0.3 + sy * 0.12, 2.02), (0.03, 0.03, 0.28), "iron")


def lantern_glass(p):
    p.box((0, -0.3, 2.02), (0.2, 0.2, 0.24), "glass")


def shelf_frame(p, w=1.6, levels=(0.45, 1.0, 1.55), depth=0.4):
    for sx in (-1, 1):
        p.box((sx * (w / 2 - 0.04), -depth / 2, 0.9), (0.07, depth, 1.8), "woodDark")
    for z in levels:
        p.box((0, -depth / 2, z), (w, depth, 0.05), "wood")
        p.box((0, -depth + 0.02, z - 0.06), (w, 0.03, 0.08), "woodDark")


def dish_shelf(rnd):
    p = Part(); shelf_frame(p)
    for z in (0.475, 1.025, 1.575):
        x = -0.6
        while x < 0.62:
            kind = rnd.random()
            if kind < 0.4:
                p.cyl((x, -0.2, z + 0.06), 0.15, 0.15, 0.12, 10, "plate"); p.cyl((x, -0.2, z + 0.125), 0.13, 0.13, 0.01, 10, "plateRim"); x += 0.34
            elif kind < 0.7:
                p.cyl((x, -0.2, z + 0.06), 0.09, 0.13, 0.12, 10, "bowl"); x += 0.3
            else:
                for k in range(2):
                    p.cyl((x + k * 0.12, -0.18, z + 0.06), 0.05, 0.05, 0.12, 8, "cup")
                x += 0.3
        # leaning plates at the back
        p.box((0.45, -0.06, z + 0.17), (0.3, 0.03, 0.3), "plate", rot=Matrix.Rotation(math.radians(-12), 3, 'X'))
    return p


def jar(p, x, z, h, key, r=0.09):
    p.cyl((x, -0.2, z + h * 0.4), r, r, h * 0.8, 8, key)                 # contents seen through glass
    p.cyl((x, -0.2, z + h * 0.88), r * 0.96, r * 0.8, h * 0.16, 8, "jarGlass")
    p.cyl((x, -0.2, z + h + 0.02), r * 0.8, r * 0.8, 0.05, 8, "lid")


def herb_shelf(rnd):
    p = Part(); shelf_frame(p)
    keys = ["pickle", "jam", "honey", "herbGreen", "pickle", "jam"]
    for z in (0.475, 1.025):
        x = -0.62
        while x < 0.6:
            h = rnd.uniform(0.18, 0.3)
            jar(p, x, z + 0.025, h, rnd.choice(keys))
            x += rnd.uniform(0.2, 0.26)
    # potted herbs on the top shelf
    for x in (-0.45, 0.0, 0.45):
        p.cyl((x, -0.2, 1.65), 0.1, 0.08, 0.16, 8, "bowl")
        b = bmesh.new(); bmesh.ops.create_icosphere(b, subdivisions=1, radius=0.17)
        for v in b.verts: v.co *= 1 + rnd.uniform(-0.15, 0.15)
        p._merge(b, rnd.choice(["herbGreen", "herbDark"]), Matrix.Translation((x, -0.2, 1.84)))
    # hanging herb bunches under the top shelf
    for x in (-0.5, -0.15, 0.2, 0.55):
        p.box((x, -0.05, 1.45), (0.01, 0.01, 0.1), "rope")
        p.cyl((x, -0.05, 1.33), 0.06, 0.02, 0.16, 6, "herbDark")
    return p


def crates(rnd):
    p = Part()
    def crate(c, s, rot=0.0):
        R = Matrix.Rotation(rot, 3, 'Z')
        p.box(c, (s, s, s), "crate", bevel=0.02, rot=R)
        for dz in (-s * 0.32, s * 0.32):
            p.box((c[0], c[1], c[2] + dz), (s + 0.02, s + 0.02, s * 0.12), "woodDark", rot=R)
    crate((0, -0.4, 0.3), 0.6, 0.1)
    crate((0.66, -0.42, 0.25), 0.5, -0.15)
    crate((0.15, -0.38, 0.85), 0.48, 0.35)
    return p


def sacks(rnd):
    p = Part()
    p.box((0, -0.55, 0.07), (1.2, 0.9, 0.06), "wood")                 # pallet
    for x in (-0.5, 0.0, 0.5):
        p.box((x, -0.55, 0.02), (0.1, 0.9, 0.05), "woodDark")
    for (x, y, z, s) in ((-0.28, -0.4, 0.42, 1.0), (0.3, -0.55, 0.4, 0.95), (0.0, -0.75, 0.78, 0.9)):
        b = bmesh.new(); bmesh.ops.create_icosphere(b, subdivisions=2, radius=0.32 * s)
        for v in b.verts:
            v.co.z *= 1.35
            v.co *= 1 + rnd.uniform(-0.05, 0.05)
            if v.co.z < -0.25 * s: v.co.z = -0.25 * s - (v.co.z + 0.25 * s) * 0.2
        p._merge(b, "sack", Matrix.Translation((x, y, z)))
        p.cyl((x, y, z + 0.42 * s), 0.1 * s, 0.13 * s, 0.1, 8, "rope")
        p.cyl((x, y, z + 0.52 * s), 0.13 * s, 0.05 * s, 0.12, 8, "sackDark")
    return p


def cabinet(rnd):
    p = Part()
    p.box((0, -0.3, 0.45), (1.3, 0.6, 0.9), "woodDark", bevel=0.02)          # body
    p.box((0, -0.33, 0.93), (1.38, 0.66, 0.06), "woodLight", bevel=0.01)     # top
    for sx in (-1, 1):
        p.box((sx * 0.32, -0.61, 0.42), (0.58, 0.02, 0.72), "wood")          # doors
        p.cyl((sx * 0.06, -0.63, 0.55), 0.025, 0.025, 0.04, 6, "ironLight", axis='Y')
    p.box((0.35, -0.64, 0.45), (0.22, 0.02, 0.5), "cloth")                    # towel on a door
    p.box((0.35, -0.65, 0.45), (0.22, 0.02, 0.06), "clothLight")
    # rail with hanging copper pans above
    p.box((0, -0.05, 1.75), (1.2, 0.05, 0.05), "iron")
    for i, x in enumerate((-0.42, 0.0, 0.42)):
        r = 0.13 + 0.03 * (i % 2)
        p.box((x, -0.08, 1.66), (0.02, 0.02, 0.18), "iron")
        p.cyl((x, -0.12, 1.5 - r * 0.2), r, r * 0.85, 0.09, 10, "copper", rot=Matrix.Rotation(math.radians(80), 3, 'X'))
        p.box((x, -0.1, 1.58), (0.04, 0.03, 0.14), "copperDark")
    # pot and ladle on top
    p.cyl((-0.35, -0.3, 1.06), 0.16, 0.14, 0.2, 10, "copper")
    p.cyl((-0.35, -0.3, 1.17), 0.15, 0.15, 0.02, 10, "copperDark")
    p.box((0.3, -0.3, 1.0), (0.4, 0.28, 0.08), "woodLight", bevel=0.01)       # cutting board
    return p


def build():
    sc = bpy.context.scene; sc.name = "Interior_Source"
    pal = os.path.join(OUT_DIR, "T_Interior_Palette.png"); T["png"](pal, T["PAL"])
    mat = material("M_Interior", pal)
    rnd = random.Random(5)
    objs = {}
    p = Part(); lantern(p); objs["Prop_Lantern"] = p.obj("Prop_Lantern", mat)
    g = Part(); lantern_glass(g); objs["Prop_LanternGlass"] = g.obj("Prop_LanternGlass", mat)
    objs["Prop_DishShelf"] = dish_shelf(rnd).obj("Prop_DishShelf", mat)
    objs["Prop_HerbShelf"] = herb_shelf(rnd).obj("Prop_HerbShelf", mat)
    objs["Prop_Crates"] = crates(rnd).obj("Prop_Crates", mat)
    objs["Prop_Sacks"] = sacks(rnd).obj("Prop_Sacks", mat)
    objs["Prop_Cabinet"] = cabinet(rnd).obj("Prop_Cabinet", mat)
    xs = {"Prop_Lantern": 0, "Prop_LanternGlass": 0, "Prop_DishShelf": 2.2, "Prop_HerbShelf": 4.4, "Prop_Crates": 6.6, "Prop_Sacks": 8.6, "Prop_Cabinet": 10.6}
    for n, o in objs.items(): o.location.x = xs[n]
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.5; sun.rotation_euler = (math.radians(50), 0, math.radians(-20))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.8, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sc.render.resolution_x = 1400; sc.render.resolution_y = 520; sc.render.engine = 'BLENDER_EEVEE'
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
