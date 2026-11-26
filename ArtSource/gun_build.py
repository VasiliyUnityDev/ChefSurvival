import bpy, bmesh, math, os, zlib, struct
from mathutils import Vector, Matrix

ROOT = r"D:\Unity\Projects\DuckSurvival"
OUT_DIR = ROOT + r"\Assets\Content\Models\Weapons"
RENDERS = ROOT + r"\ArtSource\renders"
os.makedirs(OUT_DIR, exist_ok=True)

# sRGB palette by the concept: dark slate body, gold accents, rust plate, brown grip
PAL = {"body": (78, 82, 92), "bodyDark": (56, 58, 66), "gold": (236, 168, 64), "rust": (178, 82, 48),
       "grip": (92, 58, 46), "hole": (30, 28, 30), "stripe": (232, 120, 58), "bolt": (240, 180, 80)}
KEYS = list(PAL.keys()); CW = 8; NC = len(KEYS)

def write_palette(path):
    W, H = CW * NC, CW
    rows = [b"\x00" + b"".join(bytes(PAL[KEYS[x // CW]]) for x in range(W)) for _ in range(H)]
    def ch(t, d): return struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d) & 0xffffffff)
    open(path, "wb").write(b"\x89PNG\r\n\x1a\n" + ch(b"IHDR", struct.pack(">IIBBBBB", W, H, 8, 2, 0, 0, 0)) + ch(b"IDAT", zlib.compress(b"".join(rows), 9)) + ch(b"IEND", b""))

class Gun:
    """Front of the gun is -Y (becomes +Z in Unity), up is +Z."""
    def __init__(self):
        self.bm = bmesh.new()
        self.uv = self.bm.loops.layers.uv.new("UVMap")

    def _finish(self, part, key):
        u = ((KEYS.index(key) + 0.5) / NC, 0.5)
        bmesh.ops.recalc_face_normals(part, faces=part.faces[:])
        me = bpy.data.meshes.new("tmp"); part.to_mesh(me); part.free()
        offs = len(self.bm.verts)
        self.bm.verts.ensure_lookup_table()
        vmap = [self.bm.verts.new(v.co) for v in me.vertices]
        for p in me.polygons:
            f = self.bm.faces.new([vmap[i] for i in p.vertices])
            for l in f.loops: l[self.uv].uv = u
        bpy.data.meshes.remove(me)

    def box(self, center, size, key, bevel=0.0, rot=None):
        part = bmesh.new()
        bmesh.ops.create_cube(part, size=1.0)
        S = Matrix.Diagonal((*size, 1.0))
        R = (rot or Matrix.Identity(3)).to_4x4()
        bmesh.ops.transform(part, matrix=Matrix.Translation(center) @ R @ S, verts=part.verts)
        if bevel > 0: bmesh.ops.bevel(part, geom=part.edges[:], offset=bevel, segments=1, affect='EDGES', clamp_overlap=True)
        self._finish(part, key)

    def prism_y(self, y0, y1, cx, cz, r, n, key, bevel=0.0):
        part = bmesh.new()
        ring = lambda y: [part.verts.new((cx + r * math.cos(math.pi / n + 2 * math.pi * i / n), y, cz + r * math.sin(math.pi / n + 2 * math.pi * i / n))) for i in range(n)]
        a, b = ring(y0), ring(y1)
        for i in range(n): part.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
        part.faces.new(a[::-1]); part.faces.new(b)
        if bevel > 0:
            cap = [e for e in part.edges if abs(e.verts[0].co.y - e.verts[1].co.y) < 1e-6]
            bmesh.ops.bevel(part, geom=cap, offset=bevel, segments=1, affect='EDGES', clamp_overlap=True)
        self._finish(part, key)

    def prism_x(self, x0, x1, cy, cz, r, n, key):
        part = bmesh.new()
        ring = lambda x: [part.verts.new((x, cy + r * math.cos(math.pi / n + 2 * math.pi * i / n), cz + r * math.sin(math.pi / n + 2 * math.pi * i / n))) for i in range(n)]
        a, b = ring(x0), ring(x1)
        for i in range(n): part.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
        part.faces.new(a[::-1]); part.faces.new(b)
        self._finish(part, key)

def build_mesh():
    g = Gun()
    # slide / body
    g.box((0, 0.0, 0.17), (0.13, 0.40, 0.15), "body", bevel=0.018)
    g.box((0, -0.06, 0.255), (0.10, 0.22, 0.03), "body", bevel=0.01)          # raised front top
    g.box((0, 0.215, 0.17), (0.12, 0.05, 0.13), "grip", bevel=0.015)          # rear cap
    # muzzle: gold octagon with dark bore
    g.prism_y(-0.29, -0.19, 0, 0.17, 0.085, 8, "gold", bevel=0.012)
    g.prism_y(-0.295, -0.24, 0, 0.17, 0.048, 8, "hole")
    # top sight + gold stripes
    g.box((0, 0.10, 0.265), (0.07, 0.07, 0.04), "gold", bevel=0.01)
    for sx in (-1, 1):
        g.box((sx * 0.0655, -0.02, 0.222), (0.006, 0.26, 0.016), "gold")
        g.box((sx * 0.068, 0.0, 0.145), (0.012, 0.25, 0.075), "rust", bevel=0.01)   # side plate
        for by in (-0.085, 0.085):
            g.prism_x(sx * 0.072, sx * 0.082, by, 0.145, 0.016, 6, "bolt")
    # trigger guard (frame under the body)
    g.box((0, -0.075, 0.05), (0.05, 0.025, 0.11), "body", bevel=0.006)
    g.box((0, -0.01, 0.005), (0.05, 0.15, 0.022), "body", bevel=0.006)
    # trigger
    g.box((0, -0.025, 0.06), (0.03, 0.022, 0.07), "gold", bevel=0.005, rot=Matrix.Rotation(math.radians(-18), 3, 'X'))
    # grip: slanted back
    g.box((0, 0.13, 0.0), (0.11, 0.12, 0.25), "grip", bevel=0.018, rot=Matrix.Rotation(math.radians(-14), 3, 'X'))
    return g

def build():
    sc = bpy.context.scene; sc.name = "Gun_Source"
    pal = os.path.join(OUT_DIR, "T_Weapons_Palette.png"); write_palette(pal)
    g = build_mesh()
    me = bpy.data.meshes.new("Pistol"); g.bm.to_mesh(me); g.bm.free()
    for p in me.polygons: p.use_smooth = False
    ob = bpy.data.objects.new("Pistol", me); sc.collection.objects.link(ob)
    mat = bpy.data.materials.new("M_Weapons"); mat.use_nodes = True
    bs = next(n for n in mat.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); bs.inputs['Roughness'].default_value = 0.6
    tex = mat.node_tree.nodes.new("ShaderNodeTexImage"); tex.image = bpy.data.images.load(pal); tex.interpolation = 'Closest'
    mat.node_tree.links.new(tex.outputs['Color'], bs.inputs['Base Color'])
    me.materials.append(mat)
    muzzle = bpy.data.objects.new("Muzzle", None); sc.collection.objects.link(muzzle)
    muzzle.parent = ob; muzzle.location = (0, -0.30, 0.17); muzzle.empty_display_size = 0.05
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.5; sun.rotation_euler = (math.radians(45), 0, math.radians(-40))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.85, 0.84, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sc.render.resolution_x = 800; sc.render.resolution_y = 500; sc.render.engine = 'BLENDER_EEVEE'
    return sc, ob, muzzle

def render(sc, name, loc, target=(0, 0, 0.12)):
    cam = sc.camera; cam.location = loc
    cam.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler(); cam.data.lens = 60
    sc.render.filepath = os.path.join(RENDERS, name + ".png")
    with bpy.context.temp_override(window=bpy.context.window_manager.windows[0], scene=sc): bpy.ops.render.render(write_still=True)

def export(sc, ob, muzzle):
    win = bpy.context.window_manager.windows[0]
    for o in sc.objects: o.select_set(False)
    ob.select_set(True); muzzle.select_set(True); win.view_layer.objects.active = ob
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, "Pistol.fbx"), use_selection=True, object_types={'MESH', 'EMPTY'},
            apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
