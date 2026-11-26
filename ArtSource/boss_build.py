import bpy, bmesh, math, os, random
from mathutils import Vector, Matrix

# Boss rat extras: steel army helmet (modelled in rat space, pivot = helmet centre on the head) and an acid blob.
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]; lathe = M["lathe"]
T["PAL"].clear()
T["PAL"].update({"steel": (92, 104, 62), "steelLight": (124, 138, 84), "steelDark": (58, 66, 40), "rivet": (176, 170, 140),
                 "strap": (96, 64, 40), "buckle": (196, 180, 120), "acid": (126, 232, 58), "acidDark": (64, 170, 36), "acidLight": (214, 255, 150)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material = T["Part"], T["material"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Boss")
os.makedirs(OUT_DIR, exist_ok=True)

# Where the helmet sits on the rat (rat_build.py space: front = -Y, up = +Z); tilted forward like the head bone.
HELMET_CENTER = Vector((0, -0.40, 0.60))
HELMET_TILT = 12

def helmet(p):
    n = 14
    q = Part()
    # dome with the flared skirt of an old steel helmet
    lathe(q, [(0.335, -0.035), (0.322, 0.0), (0.296, 0.035), (0.286, 0.10), (0.262, 0.175), (0.205, 0.238), (0.12, 0.276), (0.0, 0.288)], n, "steel", cap_top=False)
    lathe(q, [(0.34, -0.05), (0.335, -0.035)], n, "steelDark", cap_top=False, cap_bottom=False)
    # crown highlight + ridge band
    lathe(q, [(0.13, 0.274), (0.10, 0.281), (0.0, 0.29)], n, "steelLight", cap_bottom=False, cap_top=False)
    lathe(q, [(0.289, 0.072), (0.289, 0.098)], n, "steelDark", cap_bottom=False, cap_top=False)
    for sx in (-1, 1):  # rivets on the sides and the back
        q.box((sx * 0.29, 0.0, 0.085), (0.03, 0.05, 0.05), "rivet", bevel=0.01)
    q.box((0, 0.29, 0.085), (0.05, 0.03, 0.05), "rivet", bevel=0.01)
    # chin straps hanging down the cheeks
    for sx in (-1, 1):
        rot = Matrix.Rotation(math.radians(sx * -14), 3, 'Y')
        q.box((sx * 0.27, -0.03, -0.10), (0.025, 0.06, 0.16), "strap", rot=rot)
        q.box((sx * 0.255, -0.03, -0.19), (0.035, 0.07, 0.04), "buckle", rot=rot)
    # oval to fit the long head, then tilt with the head
    S = Matrix.Diagonal((0.9, 1.0, 0.9, 1.0))
    R = Matrix.Rotation(math.radians(HELMET_TILT), 4, 'X')
    for v in q.bm.verts: v.co = R @ (S @ v.co)
    p.add(q, Matrix.Identity(4))

def acid(p):
    random.seed(7)
    def blob(c, r, key, sub=1):
        b = bmesh.new(); bmesh.ops.create_icosphere(b, subdivisions=sub, radius=r)
        for v in b.verts: v.co *= 1.0 + random.uniform(-0.12, 0.12)
        p._merge(b, key, Matrix.Translation(c))
    blob(Vector((0, 0, 0)), 0.22, "acid")
    blob(Vector((0.05, -0.07, 0.11)), 0.08, "acidLight", 1)
    for c, r in (((0.2, 0.12, -0.05), 0.09), ((-0.18, 0.1, 0.08), 0.07), ((0.02, 0.22, 0.12), 0.06)):
        blob(Vector(c), r, "acidDark", 1)

def build():
    sc = bpy.context.scene; sc.name = "Boss_Source"
    pal = os.path.join(OUT_DIR, "T_Boss_Palette.png"); T["png"](pal, T["PAL"])
    mat = material("M_BossHelmet", pal)
    p = Part(); helmet(p); hel = p.obj("BossHelmet", mat)
    p = Part(); acid(p); ac = p.obj("AcidBlob", mat, loc=(1.2, 0, 0.3))
    for o in (hel, ac):
        for poly in o.data.polygons: poly.use_smooth = False
    return hel, ac

def export(ob, file):
    win = bpy.context.window_manager.windows[0]; sc = bpy.context.scene
    for o in sc.objects: o.select_set(False)
    ob.select_set(True); keep = ob.location.copy(); ob.location = (0, 0, 0)
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, file), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
    ob.location = keep
