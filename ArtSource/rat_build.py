import bpy, bmesh, math, os, zlib, struct
from mathutils import Vector, Matrix, Quaternion

ROOT = r"D:\Unity\Projects\DuckSurvival"
OUT_DIR = ROOT + r"\Assets\Content\Models\Rat"
RENDERS = ROOT + r"\ArtSource\renders"
os.makedirs(OUT_DIR, exist_ok=True)

# ---------------- palette ----------------
PAL = {  # sRGB, per the concept: dark grey fur, purple crest, mauve paws/tail, yellow eyes
    "fur": (74, 70, 82), "back": (60, 56, 68), "belly": (96, 90, 100), "pink": (172, 102, 112),
    "eye": (255, 196, 48), "teeth": (240, 232, 214), "nose": (150, 80, 92), "spike": (110, 84, 150),
}
KEYS = list(PAL.keys()); CW, NC = 8, 8
PW, PH = CW * NC, CW

def write_palette(path):
    rows = []
    for y in range(PH):
        row = bytearray(b"\x00")
        for x in range(PW):
            k = KEYS[min(x // CW, len(KEYS) - 1)]
            row += bytes(PAL[k])
        rows.append(bytes(row))
    def chunk(t, d): return struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d) & 0xffffffff)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", PW, PH, 8, 2, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(b"".join(rows), 9)) + chunk(b"IEND", b"")
    open(path, "wb").write(png)

def write_emission(path):
    rows = []
    for y in range(PH):
        row = bytearray(b"\x00")
        for x in range(PW):
            row += bytes(PAL["eye"]) if KEYS[min(x // CW, len(KEYS) - 1)] == "eye" else b"\x00\x00\x00"
        rows.append(bytes(row))
    def chunk(t, d): return struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d) & 0xffffffff)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", PW, PH, 8, 2, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(b"".join(rows), 9)) + chunk(b"IEND", b"")
    open(path, "wb").write(png)

def uv_of(key):
    i = KEYS.index(key); return ((i + 0.5) / NC, 0.5)

# ---------------- mesh helpers ----------------
class Builder:
    def __init__(self):
        self.bm = bmesh.new(); self.uv = self.bm.loops.layers.uv.new("UVMap")
        self.part = self.bm.verts.layers.int.new("part")   # bone id per vertex
        self.bones = []
    def bone_id(self, name):
        if name not in self.bones: self.bones.append(name)
        return self.bones.index(name)
    def face(self, verts, key):
        f = self.bm.faces.new(verts); u = uv_of(key)
        for l in f.loops: l[self.uv].uv = u
        return f
    def vert(self, co, bone):
        v = self.bm.verts.new(co); v[self.part] = self.bone_id(bone); return v
    def ring_y(self, y, cz, rx, rz, n, bone, cx=0.0, phase=0.0):
        return [self.vert((cx + rx * math.cos(phase + 2 * math.pi * i / n), y, cz + rz * math.sin(phase + 2 * math.pi * i / n)), bone) for i in range(n)]
    def loft(self, rings, key, cap0=None, cap1=None):
        n = len(rings[0])
        for a, b in zip(rings, rings[1:]):
            for i in range(n):
                self.face((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]), key)
        for ring, tip, rev in ((rings[0], cap0, True), (rings[-1], cap1, False)):
            if tip is None: continue
            t = self.vert(tip[0], tip[1])
            for i in range(n):
                vs = (ring[i], ring[(i + 1) % n], t)
                self.face(vs[::-1] if rev else vs, key)
    def box(self, c, s, key, bone, rot=None):
        c = Vector(c); hs = Vector(s) / 2; R = rot or Matrix.Identity(3)
        corners = [c + R @ Vector((sx * hs.x, sy * hs.y, sz * hs.z)) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)]
        v = [self.vert(p, bone) for p in corners]
        for q in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)):
            self.face([v[i] for i in q], key)

def build_mesh():
    B = Builder()
    # body (front = -Y), hunched: high back, low chest
    body = [(0.62, 0.36, 0.10, 0.10), (0.50, 0.42, 0.32, 0.34), (0.22, 0.47, 0.39, 0.40), (-0.10, 0.43, 0.36, 0.35), (-0.34, 0.39, 0.26, 0.25)]
    rings = [B.ring_y(y, z, rx, rz, 8, "hips" if y > 0.05 else "chest", phase=math.pi / 8) for y, z, rx, rz in body]
    B.loft(rings, "fur", cap0=((0, 0.66, 0.40), "hips"), cap1=((0, -0.38, 0.42), "chest"))
    # head: long low snout
    head = [(-0.30, 0.46, 0.24, 0.23), (-0.50, 0.42, 0.24, 0.20), (-0.72, 0.32, 0.15, 0.13), (-0.92, 0.22, 0.07, 0.06)]
    rings = [B.ring_y(y, z, rx, rz, 8, "head", phase=math.pi / 8) for y, z, rx, rz in head]
    B.loft(rings, "fur", cap0=((0, -0.26, 0.47), "head"), cap1=((0, -1.00, 0.19), "head"))
    B.box((0, -0.99, 0.20), (0.09, 0.07, 0.07), "nose", "head")
    for sx in (-1, 1):
        eye = Matrix.Rotation(sx * math.radians(25), 3, 'Z') @ Matrix.Rotation(math.radians(-25), 3, 'X')
        B.box((sx * 0.13, -0.60, 0.46), (0.13, 0.05, 0.07), "eye", "head", eye)
        ear = Matrix.Rotation(sx * math.radians(-35), 3, 'Y') @ Matrix.Rotation(math.radians(25), 3, 'X') @ Matrix.Rotation(sx * math.radians(-25), 3, 'Z')
        c = Vector((sx * 0.23, -0.34, 0.68)); front, back = [], []
        for i in range(6):
            a = 2 * math.pi * i / 6
            p = Vector((0.13 * math.cos(a), 0, 0.15 * math.sin(a)))
            front.append(B.vert(c + ear @ (p + Vector((0, -0.02, 0))), "head")); back.append(B.vert(c + ear @ (p + Vector((0, 0.02, 0))), "head"))
        B.face(front[::-1], "pink"); B.face(back, "nose")
        for i in range(6): B.face((front[i], front[(i + 1) % 6], back[(i + 1) % 6], back[i]), "nose")
    B.box((0, -0.92, 0.155), (0.07, 0.03, 0.05), "teeth", "head")
    # purple spiky mane along the spine
    def spike(y, z, h, w, tilt, bone):
        base = [B.vert((sx * w, y + sy * w * 1.3, z), bone) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        tip = B.vert((0, y + h * math.sin(math.radians(tilt)), z + h * math.cos(math.radians(tilt))), bone)
        for i in range(4): B.face((base[i], base[(i + 1) % 4], tip), "spike")
    for y, z, h, w, tilt, bone in ((-0.48, 0.60, 0.20, 0.06, 40, "head"), (-0.30, 0.62, 0.26, 0.08, 45, "chest"), (-0.08, 0.74, 0.32, 0.10, 50, "chest"),
                                   (0.16, 0.83, 0.34, 0.11, 55, "hips"), (0.38, 0.76, 0.30, 0.10, 60, "hips"), (0.56, 0.62, 0.22, 0.07, 65, "hips")):
        spike(y, z, h, w, tilt, bone)
    for sx in (-1, 1):
        for y, z, bone in ((-0.15, 0.72, "chest"), (0.24, 0.80, "hips")):
            base = [B.vert((sx * 0.20 + dx, y + dy, z - 0.03), bone) for dx, dy in ((-0.06, -0.08), (0.06, -0.08), (0.06, 0.08), (-0.06, 0.08))]
            tip = B.vert((sx * 0.30, y + 0.16, z + 0.14), bone)
            for i in range(4): B.face((base[i], base[(i + 1) % 4], tip), "spike")
    # legs: short, big mauve paws
    for name, x, y, ztop in (("leg_fl", 0.24, -0.22, 0.30), ("leg_fr", -0.24, -0.22, 0.30), ("leg_bl", 0.30, 0.32, 0.36), ("leg_br", -0.30, 0.32, 0.36)):
        top = [B.vert((x + 0.08 * cx, y + 0.09 * cy, ztop), name) for cx, cy in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        bot = [B.vert((x + 0.055 * cx, y + 0.055 * cy, 0.07), name) for cx, cy in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        for i in range(4): B.face((top[i], bot[i], bot[(i + 1) % 4], top[(i + 1) % 4]), "fur")
        B.box((x, y - 0.05, 0.035), (0.15, 0.20, 0.07), "pink", name)
    # long tapered tail, low to the ground
    pts = [(0.62, 0.40, 0.075), (0.85, 0.30, 0.062), (1.10, 0.23, 0.050), (1.35, 0.19, 0.038), (1.60, 0.17, 0.026), (1.82, 0.17, 0.015)]
    tb = ["tail1", "tail1", "tail2", "tail2", "tail3", "tail3"]
    rings = [B.ring_y(y, z, r, r, 4, b, phase=math.pi / 4) for (y, z, r), b in zip(pts, tb)]
    B.loft(rings, "pink", cap1=((0, 1.98, 0.18), "tail3"))
    for f in B.bm.faces:
        f.normal_update()
        if f.verts[0][B.part] in (B.bone_id("hips"), B.bone_id("chest")) and f.loops[0][B.uv].uv[0] == uv_of("fur")[0]:
            u = uv_of("back") if f.normal.z > 0.6 else uv_of("belly") if f.normal.z < -0.45 else None
            if u:
                for l in f.loops: l[B.uv].uv = u
    bmesh.ops.recalc_face_normals(B.bm, faces=B.bm.faces[:])
    return B

BONES = [  # name, head, tail, parent
    ("root", (0, 0, 0), (0, 0, 0.25), None),
    ("hips", (0, 0.40, 0.48), (0, 0.04, 0.50), "root"),
    ("chest", (0, 0.04, 0.50), (0, -0.28, 0.44), "hips"),
    ("head", (0, -0.28, 0.46), (0, -0.90, 0.22), "chest"),
    ("tail1", (0, 0.62, 0.40), (0, 0.98, 0.27), "hips"),
    ("tail2", (0, 0.98, 0.27), (0, 1.40, 0.19), "tail1"),
    ("tail3", (0, 1.40, 0.19), (0, 1.98, 0.18), "tail2"),
    ("leg_fl", (0.24, -0.22, 0.32), (0.24, -0.22, 0.03), "chest"),
    ("leg_fr", (-0.24, -0.22, 0.32), (-0.24, -0.22, 0.03), "chest"),
    ("leg_bl", (0.30, 0.32, 0.38), (0.30, 0.32, 0.03), "hips"),
    ("leg_br", (-0.30, 0.32, 0.38), (-0.30, 0.32, 0.03), "hips"),
]

def build():
    sc = bpy.context.scene; sc.name = "Rat_Source"; sc.render.fps = 30
    pal = os.path.join(OUT_DIR, "T_Rat_Palette.png"); write_palette(pal); write_emission(os.path.join(OUT_DIR, "T_Rat_Emission.png"))
    # armature
    ad = bpy.data.armatures.new("Rat_Rig"); arm = bpy.data.objects.new("Rat_Rig", ad); sc.collection.objects.link(arm)
    win = bpy.context.window_manager.windows[0]; vl = win.view_layer
    vl.objects.active = arm; arm.select_set(True)
    with bpy.context.temp_override(window=win, view_layer=vl, active_object=arm, object=arm):
        bpy.ops.object.mode_set(mode='EDIT')
        for name, h, t, p in BONES:
            e = ad.edit_bones.new(name); e.head = h; e.tail = t; e.roll = 0
            if p: e.parent = ad.edit_bones[p]; e.use_connect = False
        bpy.ops.object.mode_set(mode='OBJECT')
    # mesh
    B = build_mesh()
    me = bpy.data.meshes.new("Rat_Mesh"); part = [v[B.part] for v in B.bm.verts]
    B.bm.to_mesh(me); B.bm.free()
    ob = bpy.data.objects.new("Rat_Mesh", me); sc.collection.objects.link(ob); ob.parent = arm
    for p in me.polygons: p.use_smooth = False
    groups = {n: ob.vertex_groups.new(name=n) for n, *_ in BONES if n != "root"}
    for v, pid in zip(me.vertices, part):
        name = B.bones[pid]
        if name in ("hips", "chest"):  # soft spine
            t = min(1, max(0, (v.co.y + 0.05) / 0.20))
            groups["hips"].add([v.index], t, 'REPLACE'); groups["chest"].add([v.index], 1 - t, 'REPLACE')
        else:
            groups[name].add([v.index], 1.0, 'REPLACE')
    ob.modifiers.new("Armature", 'ARMATURE').object = arm
    mat = bpy.data.materials.new("M_Rat"); mat.use_nodes = True
    bs = next(n for n in mat.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); bs.inputs['Roughness'].default_value = 0.85
    tex = mat.node_tree.nodes.new("ShaderNodeTexImage"); tex.image = bpy.data.images.load(pal); tex.interpolation = 'Closest'
    mat.node_tree.links.new(tex.outputs['Color'], bs.inputs['Base Color'])
    me.materials.append(mat)
    # preview rig: camera + sun
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.5; sun.rotation_euler = (math.radians(50), 0, math.radians(30))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.55, 0.55, 0.55, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sc.render.resolution_x = 640; sc.render.resolution_y = 480; sc.render.engine = 'BLENDER_EEVEE'
    return sc, arm, ob

# ---------------- animation ----------------
def rest3(arm, name): return arm.data.bones[name].matrix_local.to_3x3()

def key(arm, frame, name, rot=(), loc=None):
    pb = arm.pose.bones[name]; pb.rotation_mode = 'QUATERNION'
    B = rest3(arm, name); Binv = B.inverted()
    q = Quaternion()
    for axis, deg in rot:
        q = Quaternion(Binv @ Vector(axis), math.radians(deg)) @ q
    pb.rotation_quaternion = q
    pb.location = Binv @ Vector(loc) if loc else Vector()
    pb.keyframe_insert("rotation_quaternion", frame=frame); pb.keyframe_insert("location", frame=frame)

X, Y, Z = (1, 0, 0), (0, 1, 0), (0, 0, 1)
ALL = [b[0] for b in BONES]

def new_action(arm, name, frames):
    act = bpy.data.actions.new(name); act.use_fake_user = True
    arm.animation_data_create(); arm.animation_data.action = act
    for f in frames:
        for n in ALL: key(arm, f, n)
    return act

def make_idle(arm):
    act = new_action(arm, "Idle", (1, 41))
    for f, z in ((1, 0), (21, 0.018), (41, 0)):
        key(arm, f, "hips", loc=(0, 0, z))
    for f, p in ((1, 0), (8, -10), (11, 2), (14, -10), (20, 0), (41, 0)):
        key(arm, f, "head", rot=[(X, p)])
    for f, s in ((1, 0), (11, 1), (21, 0), (31, -1), (41, 0)):
        key(arm, f, "tail1", rot=[(Z, 10 * s)]); key(arm, f, "tail2", rot=[(Z, 14 * s)]); key(arm, f, "tail3", rot=[(Z, 16 * s)])
    return act

def make_run(arm):
    act = new_action(arm, "Run", (1, 17))
    for f, s in ((1, 1), (5, 0), (9, -1), (13, 0), (17, 1)):
        a = 42 * s
        key(arm, f, "leg_fl", rot=[(X, a)]); key(arm, f, "leg_br", rot=[(X, a)])
        key(arm, f, "leg_fr", rot=[(X, -a)]); key(arm, f, "leg_bl", rot=[(X, -a)])
    for f, z, p in ((1, 0, 0), (5, 0.07, -6), (9, 0, 0), (13, 0.07, -6), (17, 0, 0)):
        key(arm, f, "hips", loc=(0, 0, z), rot=[(X, p)])
        key(arm, f, "head", rot=[(X, -p * 1.2)])
    for f, s in ((1, 1), (9, -1), (17, 1)):
        key(arm, f, "tail1", rot=[(Z, 14 * s), (X, -8)]); key(arm, f, "tail2", rot=[(Z, -18 * s)]); key(arm, f, "tail3", rot=[(Z, 20 * s)])
    return act

def make_attack(arm):
    act = new_action(arm, "Attack", (1, 21))
    poses = {  # frame: hips loc y, chest pitch, head pitch, front legs
        6: (0.10, -14, -28, -30),
        10: (-0.24, 12, 26, 25),
        13: (-0.24, 10, 18, 25),
        21: (0, 0, 0, 0)}
    for f, (ly, cp, hp, fl) in poses.items():
        key(arm, f, "hips", loc=(0, ly, 0.04 if f == 6 else 0))
        key(arm, f, "chest", rot=[(X, cp)]); key(arm, f, "head", rot=[(X, hp)])
        key(arm, f, "leg_fl", rot=[(X, fl)]); key(arm, f, "leg_fr", rot=[(X, fl)])
        key(arm, f, "tail1", rot=[(X, -15 if f in (6, 10, 13) else 0)])
    return act

def make_spit(arm):
    """Boss: rears up and spits three acid blobs with head jerks (frames 16, 23, 30 = 0.5 / 0.73 / 0.97 s)."""
    act = new_action(arm, "Spit", (1, 46))
    up = (0.12, -22, -30, -35)  # hips loc y, chest pitch, head pitch, front legs
    poses = {12: up, 16: (0.06, -14, 12, -30), 19: up, 23: (0.06, -14, 14, -30), 26: up, 30: (0.06, -14, 16, -30),
             36: (0.08, -16, -8, -20), 46: (0, 0, 0, 0)}
    for f, (ly, cp, hp, fl) in poses.items():
        key(arm, f, "hips", loc=(0, ly, 0.05 if ly > 0 else 0))
        key(arm, f, "chest", rot=[(X, cp)]); key(arm, f, "head", rot=[(X, hp)])
        key(arm, f, "leg_fl", rot=[(X, fl)]); key(arm, f, "leg_fr", rot=[(X, fl)])
        key(arm, f, "tail1", rot=[(X, -18 if ly > 0 else 0)])
    return act

def make_death(arm):
    act = new_action(arm, "Death", (1, 26))
    for f, roll, z in ((1, 0, 0), (6, 60, 0.45), (12, 180, 0.98), (16, 180, 0.94), (26, 180, 0.96)):
        key(arm, f, "root", rot=[(Y, roll)], loc=(0, 0, z))
    for f, a in ((1, 0), (12, 35), (16, 55), (20, 40), (26, 50)):
        key(arm, f, "leg_fl", rot=[(X, a)]); key(arm, f, "leg_fr", rot=[(X, a * 0.8)])
        key(arm, f, "leg_bl", rot=[(X, -a)]); key(arm, f, "leg_br", rot=[(X, -a * 0.8)])
    for f, a in ((1, 0), (12, -20), (26, -25)):
        key(arm, f, "head", rot=[(X, a)]); key(arm, f, "tail2", rot=[(X, 25 if f > 1 else 0)])
    return act

def render(sc, name, loc, target):
    cam = sc.camera; cam.location = loc
    cam.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler()
    sc.render.filepath = os.path.join(RENDERS, name + ".png")
    with bpy.context.temp_override(window=bpy.context.window_manager.windows[0], scene=sc): bpy.ops.render.render(write_still=True)

def export(sc, arm, ob):
    arm.animation_data.action = None
    for pb in arm.pose.bones: pb.rotation_quaternion = Quaternion(); pb.location = Vector()
    for o in sc.objects: o.select_set(False)
    win = bpy.context.window_manager.windows[0]
    arm.select_set(True); ob.select_set(True); win.view_layer.objects.active = arm
    with bpy.context.temp_override(window=win):
      bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, "Rat.fbx"), use_selection=True, object_types={'ARMATURE', 'MESH'},
        add_leaf_bones=False, bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False,
        bake_anim_force_startend_keying=True, bake_anim_simplify_factor=0.0, apply_scale_options='FBX_SCALE_ALL',
        mesh_smooth_type='FACE', path_mode='STRIP', primary_bone_axis='Y', secondary_bone_axis='X')
