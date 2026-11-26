import bpy, bmesh, math, os, zlib, struct
from mathutils import Vector, Matrix

ROOT = r"D:\Unity\Projects\DuckSurvival"
OUT_DIR = ROOT + r"\Assets\Content\Models\Turrets"
RENDERS = ROOT + r"\ArtSource\renders"
os.makedirs(OUT_DIR, exist_ok=True)

# Kitchen crossbow turret: mixer-like red head, spatula bow, cast-iron base. Front = -Y, up = +Z.
PAL = {"red": (200, 74, 50), "redDark": (150, 50, 36), "cream": (242, 228, 198), "iron": (58, 56, 58),
       "copper": (222, 116, 74), "gold": (238, 188, 74), "steel": (196, 202, 210), "glow": (255, 170, 40),
       "slot": (88, 36, 26), "knob": (120, 92, 72), "check": (214, 40, 44), "white": (250, 246, 240)}
KEYS = list(PAL.keys()); CW = 8; NC = len(KEYS)

def png(path, colors):
    W, H = CW * NC, CW
    rows = [b"\x00" + b"".join(bytes(colors[KEYS[x // CW]]) for x in range(W)) for _ in range(H)]
    def ch(t, d): return struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d) & 0xffffffff)
    open(path, "wb").write(b"\x89PNG\r\n\x1a\n" + ch(b"IHDR", struct.pack(">IIBBBBB", W, H, 8, 2, 0, 0, 0)) + ch(b"IDAT", zlib.compress(b"".join(rows), 9)) + ch(b"IEND", b""))

def uv_of(key): return ((KEYS.index(key) + 0.5) / NC, 0.5)

class Part:
    def __init__(self): self.bm = bmesh.new(); self.uv = self.bm.loops.layers.uv.new("UVMap")
    def _merge(self, b, key, mat=None):
        if mat is not None: bmesh.ops.transform(b, matrix=mat, verts=b.verts)
        bmesh.ops.recalc_face_normals(b, faces=b.faces[:])
        me = bpy.data.meshes.new("tmp"); b.to_mesh(me); b.free()
        vm = [self.bm.verts.new(v.co) for v in me.vertices]
        u = uv_of(key)
        for p in me.polygons:
            f = self.bm.faces.new([vm[i] for i in p.vertices])
            for l in f.loops: l[self.uv].uv = u
        bpy.data.meshes.remove(me)
    def add(self, other, mat):
        """Copies another part (with its colours) transformed by mat."""
        ob = other.bm; ouv = other.uv; vm = {}
        for v in ob.verts: vm[v] = self.bm.verts.new(mat @ v.co)
        for f in ob.faces:
            nf = self.bm.faces.new([vm[v] for v in f.verts])
            for l, ol in zip(nf.loops, f.loops): l[self.uv].uv = ol[ouv].uv
        ob.free()

    def box(self, c, s, key, bevel=0.0, seg=1, rot=None):
        b = bmesh.new(); bmesh.ops.create_cube(b, size=1.0)
        bmesh.ops.transform(b, matrix=Matrix.Diagonal((*s, 1.0)), verts=b.verts)
        if bevel > 0: bmesh.ops.bevel(b, geom=b.edges[:], offset=bevel, segments=seg, affect='EDGES', clamp_overlap=True)
        self._merge(b, key, Matrix.Translation(c) @ (rot or Matrix.Identity(3)).to_4x4())
    def cyl(self, c, r0, r1, h, n, key, axis='Z', bevel=0.0, rot=None):
        b = bmesh.new()
        bmesh.ops.create_cone(b, cap_ends=True, cap_tris=False, segments=n, radius1=r0, radius2=r1, depth=h)
        if bevel > 0:
            caps = [e for e in b.edges if abs(e.verts[0].co.z - e.verts[1].co.z) < 1e-6]
            bmesh.ops.bevel(b, geom=caps, offset=bevel, segments=1, affect='EDGES', clamp_overlap=True)
        R = {'Z': Matrix.Identity(3), 'Y': Matrix.Rotation(math.radians(90), 3, 'X'), 'X': Matrix.Rotation(math.radians(90), 3, 'Y')}[axis]
        if rot is not None: R = rot @ R
        self._merge(b, key, Matrix.Translation(c) @ R.to_4x4())
    def cone_tip(self, c, r, h, n, key):  # pointing -Y
        b = bmesh.new(); bmesh.ops.create_cone(b, cap_ends=True, cap_tris=True, segments=n, radius1=r, radius2=0.0, depth=h)
        self._merge(b, key, Matrix.Translation(c) @ Matrix.Rotation(math.radians(90), 4, 'X'))
    def obj(self, name, mat, parent=None, loc=(0, 0, 0)):
        me = bpy.data.meshes.new(name); self.bm.to_mesh(me); self.bm.free()
        for p in me.polygons: p.use_smooth = False
        o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
        me.materials.append(mat); o.parent = parent; o.location = loc
        return o

def empty(name, parent, loc):
    e = bpy.data.objects.new(name, None); bpy.context.scene.collection.objects.link(e)
    e.parent = parent; e.location = loc; e.empty_display_size = 0.15; return e

def material(name, tex_path, tint=1.0):
    m = bpy.data.materials.new(name); m.use_nodes = True
    bs = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); bs.inputs['Roughness'].default_value = 0.55
    t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(tex_path); t.interpolation = 'Closest'
    if tint != 1.0:
        mix = m.node_tree.nodes.new("ShaderNodeMixRGB"); mix.blend_type = 'MULTIPLY'; mix.inputs[0].default_value = 1.0
        mix.inputs[2].default_value = (tint, tint, tint, 1)
        m.node_tree.links.new(t.outputs['Color'], mix.inputs[1]); m.node_tree.links.new(mix.outputs[0], bs.inputs['Base Color'])
    else:
        m.node_tree.links.new(t.outputs['Color'], bs.inputs['Base Color'])
    return m

# ---------- parts ----------
def build_base(p):
    p.box((0, 0, 0.17), (1.08, 1.08, 0.12), "iron", bevel=0.04)
    for sx in (-1, 1):
        for sy in (-1, 1):
            p.box((sx * 0.52, sy * 0.52, 0.08), (0.30, 0.30, 0.16), "iron", bevel=0.05)
            p.box((sx * 0.30, sy * 0.30, 0.22), (0.12, 0.62, 0.06), "iron", rot=Matrix.Rotation(math.radians(45 * sx * sy), 3, 'Z'))
    p.cyl((0, 0, 0.27), 0.62, 0.62, 0.08, 20, "cream", bevel=0.02)
    # napkin draped on a corner
    p.box((0.46, -0.50, 0.25), (0.26, 0.04, 0.22), "check", rot=Matrix.Rotation(math.radians(-20), 3, 'X') @ Matrix.Rotation(math.radians(10), 3, 'Z'))
    p.box((0.46, -0.42, 0.33), (0.26, 0.18, 0.03), "check")

def build_pedestal(p, h=0.5):
    p.cyl((0, 0, h / 2), 0.55, 0.32, h, 16, "red")
    p.cyl((0, 0, h - 0.01), 0.34, 0.34, 0.04, 16, "redDark")
    p.box((0, -0.47, 0.2), (0.24, 0.1, 0.1), "glow", bevel=0.03)

def build_head(p):
    p.cyl((0, 0, 0.06), 0.24, 0.24, 0.12, 12, "redDark")                         # neck
    p.box((0, 0.02, 0.42), (0.66, 0.86, 0.6), "red", bevel=0.17, seg=3)            # mixer body
    p.box((0, 0.02, 0.31), (0.68, 0.88, 0.06), "cream", bevel=0.02)                # cream band
    p.box((0, 0.10, 0.74), (0.24, 0.18, 0.08), "cream", bevel=0.03)                # top button
    for sx in (-0.08, 0.02):
        p.box((sx - 0.05, -0.38, 0.62), (0.07, 0.04, 0.05), "white")               # shine
    p.cyl((0, -0.42, 0.36), 0.18, 0.18, 0.1, 12, "cream", axis='Y', bevel=0.02)   # muzzle ring
    p.cyl((0, -0.45, 0.36), 0.11, 0.11, 0.06, 12, "redDark", axis='Y')
    p.box((0, -0.48, 0.36), (0.14, 0.12, 0.08), "cream", bevel=0.02)               # bolt carriage
    p.cyl((0.35, 0.12, 0.48), 0.13, 0.13, 0.08, 12, "cream", axis='X', bevel=0.015)  # dial
    p.box((0.395, 0.12, 0.48), (0.01, 0.03, 0.12), "knob")
    p.cyl((0.34, -0.18, 0.46), 0.05, 0.05, 0.04, 8, "glow", axis='X')             # light
    for sx in (-1, 1):
        p.cyl((sx * 0.35, 0.0, 0.33), 0.05, 0.05, 0.06, 8, "cream", axis='X')     # string anchors

def build_bow(p, half=None):
    # curved spatula wings: plate following an arc, tips swept back
    segs = 8
    for side in (-1, 1):
        if half is not None and side != half: continue
        prev = None
        for i in range(segs + 1):
            t = i / segs; x = side * (0.12 + 0.82 * t); y = -0.38 + 0.30 * t * t
            w = 0.30 - 0.06 * t
            ring = [Vector((x, y - w / 2, 0.255)), Vector((x, y + w / 2, 0.255)), Vector((x, y + w / 2, 0.305)), Vector((x, y - w / 2, 0.305))]
            if prev is not None:
                b = bmesh.new(); a = [b.verts.new(v) for v in prev]; c = [b.verts.new(v) for v in ring]
                for k in range(4): b.faces.new((a[k], a[(k + 1) % 4], c[(k + 1) % 4], c[k]))
                if i == 1: b.faces.new(a[::-1])
                if i == segs: b.faces.new(c)
                p._merge(b, "copper")
            prev = ring
        for k, t in enumerate((0.32, 0.5, 0.68)):                                  # slots
            x = side * (0.12 + 0.82 * t); y = -0.38 + 0.30 * t * t
            p.box((x, y, 0.307), (0.30, 0.035, 0.012), "slot", rot=Matrix.Rotation(math.radians(side * 55), 3, 'Z'))
        tx, ty = side * 0.96, -0.08
        p.box((tx, ty, 0.30), (0.12, 0.22, 0.16), "gold", bevel=0.03)              # gold tip
        a, b2 = Vector((tx - side * 0.04, ty + 0.06, 0.33)), Vector((side * 0.35, 0.0, 0.33))
        d = b2 - a; L = d.length
        p.cyl((a + b2) / 2, 0.018, 0.018, L, 6, "gold", axis='Z', rot=d.to_track_quat('Z', 'Y').to_matrix())  # string rod
    if half is None:
        p.box((0, -0.38, 0.28), (0.26, 0.32, 0.06), "copper", bevel=0.02)          # center mount

def build_loaded_bolt(p):
    p.cyl((0, -0.68, 0.36), 0.022, 0.022, 0.5, 6, "gold", axis='Y')
    p.cone_tip((0, -0.97, 0.36), 0.06, 0.12, 4, "steel")

def build_projectile(p):
    p.cyl((0, 0.05, 0), 0.03, 0.03, 0.8, 6, "gold", axis='Y')
    p.cone_tip((0, -0.42, 0), 0.075, 0.16, 4, "steel")
    for a in (0, 90):
        p.box((0, 0.38, 0), (0.012, 0.16, 0.12), "cream", rot=Matrix.Rotation(math.radians(a), 3, 'Y'))

# ---------- scenes ----------
def build():
    sc = bpy.context.scene; sc.name = "Turret_Source"
    pal = os.path.join(OUT_DIR, "T_Turret_Palette.png"); png(pal, PAL)
    emi = {k: (PAL[k] if k == "glow" else (0, 0, 0)) for k in KEYS}; png(os.path.join(OUT_DIR, "T_Turret_Emission.png"), emi)
    mat = material("M_Turret", pal)
    objs = {}
    p = Part(); build_base(p); root = p.obj("Base", mat); objs["Base"] = root
    p = Part(); build_pedestal(p); objs["Pedestal"] = p.obj("Pedestal", mat, None, (0, 0, 0.31))
    yaw = empty("Yaw", None, (0, 0, 0.81)); objs["Yaw"] = yaw
    p = Part(); build_head(p); head = p.obj("Head", mat, yaw); objs["Head"] = head
    p = Part(); build_bow(p); objs["Bow"] = p.obj("Bow", mat, head)
    p = Part(); build_loaded_bolt(p); objs["LoadedBolt"] = p.obj("LoadedBolt", mat, head)
    objs["Muzzle"] = empty("Muzzle", head, (0, -1.0, 0.36))
    # projectile (separate, moved aside)
    p = Part(); build_projectile(p); objs["Bolt"] = p.obj("Bolt", mat, None, (3, 0, 0.5))
    # ruined: same palette, darker material
    rmat = material("M_TurretRuined", pal, 0.55)
    p = Part(); build_base(p)
    # broken stump of the pedestal, tilted
    p.cyl((0.05, 0.02, 0.45), 0.55, 0.45, 0.28, 16, "red", rot=Matrix.Rotation(math.radians(8), 3, 'X'))
    # fallen head on its side
    hp = Part(); build_head(hp); build_loaded_bolt(hp)
    p.add(hp, Matrix.Translation((-0.35, 0.55, 0.38)) @ Matrix.Rotation(math.radians(70), 4, 'Y') @ Matrix.Rotation(math.radians(25), 4, 'Z'))
    # bow snapped in two, lying on the ground
    for side, at, rz in ((-1, (0.35, -0.6, -0.02), 15), (1, (-0.55, -0.25, -0.02), -35)):
        bp = Part(); build_bow(bp, half=side)
        p.add(bp, Matrix.Translation(at) @ Matrix.Rotation(math.radians(rz), 4, 'Z') @ Matrix.Rotation(math.radians(side * 12), 4, 'Y') @ Matrix.Translation((0, 0.3, -0.26)))
    for i, (x, y) in enumerate(((0.7, 0.3), (-0.6, -0.4), (0.2, 0.75), (-0.75, 0.6))):          # debris
        p.box((x, y, 0.05), (0.14, 0.1, 0.08), ("red", "cream", "gold", "redDark")[i], rot=Matrix.Rotation(math.radians(30 * i), 3, 'Z'))
    objs["Ruined"] = p.obj("Turret_Ruined", rmat, None, (-3, 0, 0))
    # uv check: merged parts kept their own palette keys except the first (overridden) -> rebuild keys: _merge sets all to 'key'
    # preview
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.5; sun.rotation_euler = (math.radians(45), 0, math.radians(-35))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.86, 0.85, 0.84, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sc.render.resolution_x = 800; sc.render.resolution_y = 600; sc.render.engine = 'BLENDER_EEVEE'
    return objs

def render(name, loc, target=(0, 0, 0.8), lens=50):
    sc = bpy.context.scene; cam = sc.camera; cam.location = loc; cam.data.lens = lens
    cam.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler()
    sc.render.filepath = os.path.join(RENDERS, name + ".png")
    with bpy.context.temp_override(window=bpy.context.window_manager.windows[0], scene=sc): bpy.ops.render.render(write_still=True)

def export(objs):
    win = bpy.context.window_manager.windows[0]; sc = bpy.context.scene
    def go(names, file, loc_override=None):
        saved = {}
        for o in sc.objects: o.select_set(False)
        for n in names:
            o = objs[n]
            if loc_override and n in loc_override: saved[n] = o.location.copy(); o.location = loc_override[n]
            o.select_set(True)
            for c in o.children_recursive: c.select_set(True)
        with bpy.context.temp_override(window=win):
            bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, file), use_selection=True, object_types={'MESH', 'EMPTY'},
                apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
        for n, l in saved.items(): objs[n].location = l
    go(["Base", "Pedestal", "Yaw"], "Turret_Crossbow.fbx")
    go(["Ruined"], "Turret_Crossbow_Ruined.fbx", {"Ruined": Vector((0, 0, 0))})
    go(["Bolt"], "Bolt.fbx", {"Bolt": Vector((0, 0, 0))})
