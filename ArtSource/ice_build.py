import bpy, bmesh, math, os, random
from mathutils import Vector, Matrix

# Ice skill: IceCube projectile (bevelled cube with frosty facets) and IceBlock - a crystal shell
# that wraps a frozen enemy (unit size ~1 m wide, scaled to the enemy in Unity). Pivot at the bottom centre.
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].clear()
T["PAL"].update({"ice": (150, 214, 246), "iceLight": (214, 242, 255), "iceDark": (96, 168, 220), "frost": (246, 252, 255)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material = T["Part"], T["material"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Skills")

def cube(p, c=(0, 0, 0), s=0.3, rot=None):
    R = rot or Matrix.Identity(3)
    p.box(c, (s, s, s), "ice", bevel=s * 0.12, seg=1, rot=R)
    # frosty highlight on the top face and one edge
    p.box(Vector(c) + R @ Vector((0, 0, s / 2 + 0.002)), (s * 0.62, s * 0.62, 0.006), "iceLight", rot=R)
    p.box(Vector(c) + R @ Vector((-s * 0.18, -s / 2 - 0.002, s * 0.18)), (s * 0.2, 0.006, s * 0.4), "frost", rot=R)

def crystal(p, base, h, r, tilt, yaw, key):
    b = bmesh.new()
    bmesh.ops.create_cone(b, cap_ends=True, cap_tris=True, segments=5, radius1=r, radius2=r * 0.55, depth=h * 0.75)
    top = [v for v in b.verts if v.co.z > 0]
    c = Vector((0, 0, h * 0.375 + h * 0.25))
    for v in top: v.co.z += 0.0
    bmesh.ops.create_cone(b, cap_ends=True, cap_tris=True, segments=5, radius1=r * 0.55, radius2=0.0, depth=h * 0.25)
    for v in b.verts[-6:]: v.co.z += h * 0.5
    Mx = Matrix.Translation(base) @ Matrix.Rotation(math.radians(yaw), 4, 'Z') @ Matrix.Rotation(math.radians(tilt), 4, 'X') @ Matrix.Translation((0, 0, h * 0.375))
    p._merge(b, key, Mx)

def ice_block(p):
    """One solid faceted chunk of ice around the enemy: irregular boulder, flat bottom, big planar facets.
    Unit size: 1.0 wide (X), 1.45 long (Y, along the rat), 0.95 high. Facets coloured by their normal."""
    random.seed(7)
    b = bmesh.new()
    bmesh.ops.create_icosphere(b, subdivisions=2, radius=1.0)
    for v in b.verts:
        n = v.co.normalized()
        v.co = Vector((n.x * 0.5, n.y * 0.72, n.z * 0.82)) * random.uniform(0.9, 1.08)
        v.co.z = max(v.co.z, -0.12)          # flat bottom slightly sunk into the floor
        v.co.z += 0.12
        if v.co.z > 0.55: v.co.z += (v.co.z - 0.55) * 0.35  # a little peak on top
    bmesh.ops.dissolve_limit(b, angle_limit=math.radians(14), verts=b.verts[:], edges=b.edges[:])
    bmesh.ops.triangulate(b, faces=[f for f in b.faces if len(f.verts) > 4])
    bmesh.ops.recalc_face_normals(b, faces=b.faces[:])
    me = bpy.data.meshes.new("tmp"); b.to_mesh(me); b.free()
    vm = [p.bm.verts.new(v.co) for v in me.vertices]
    for poly in me.polygons:
        f = p.bm.faces.new([vm[i] for i in poly.vertices])
        nz = poly.normal.z
        key = "frost" if nz > 0.93 else "iceLight" if nz > 0.55 else "iceDark" if nz < -0.2 else ("ice" if random.random() < 0.6 else "iceDark" if random.random() < 0.5 else "iceLight")
        for l in f.loops: l[p.uv].uv = T["uv_of"](key)
    bpy.data.meshes.remove(me)

def build():
    sc = bpy.context.scene; sc.name = "Ice_Source"
    pal = os.path.join(OUT_DIR, "T_Ice_Palette.png"); T["png"](pal, T["PAL"])
    mat = material("M_Ice", pal)
    p = Part(); cube(p); cube_ob = p.obj("IceCube", mat)
    p = Part(); ice_block(p); block = p.obj("IceBlock", mat, loc=(1.5, 0, 0))
    return cube_ob, block

def export(ob, file):
    win = bpy.context.window_manager.windows[0]
    for o in bpy.context.scene.objects: o.select_set(False)
    ob.select_set(True); keep = ob.location.copy(); ob.location = (0, 0, 0)
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, file), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
    ob.location = keep
