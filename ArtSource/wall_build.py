import bpy, math, os
from mathutils import Vector
from mathutils.geometry import tessellate_polygon

# Modular kitchen wall: plaster with a cap and a two-row brick band at the bottom.
# Length along X (centred), front = -Y (Unity +Z), up = +Z, pivot at the bottom centre.
# UVs are in metres: plaster tile = 2 m, brick tile = 1 m x 0.5 m, so segments join seamlessly.
ROOT = r"D:\Unity\Projects\DuckSurvival"
OUT_DIR = ROOT + r"\Assets\Content\Models\Environment"
RENDERS = ROOT + r"\ArtSource\renders"

L, H, T = 6.0, 1.8, 0.7          # segment length, full height, core thickness
B = 0.5                          # brick band height (2 rows)
CAP = 0.16                       # cap height
HC = H - CAP                     # top of the wall body
S = 0.04                         # plaster/band thickness over the brick core
T2 = T / 2 + S                   # outer face distance
CAP_OUT = 0.08                   # cap overhang to the sides
PLASTER, CAPMAT, BRICK, DARK = 0, 1, 2, 3

# rat hole: arch + torn plaster outline (dx from the hole centre, z)
ARCH_W, ARCH_SIDE = 1.0, 0.45
TORN = [(-1.25, B), (-1.12, 0.62), (-1.0, 0.68), (-0.92, 0.82), (-0.78, 0.86), (-0.7, 1.02), (-0.52, 1.08), (-0.42, 1.22),
        (-0.22, 1.26), (-0.1, 1.36), (0.12, 1.33), (0.25, 1.24), (0.42, 1.2), (0.55, 1.05), (0.72, 1.0), (0.8, 0.86),
        (0.95, 0.8), (1.02, 0.66), (1.15, 0.6), (1.22, B)]
CRACKS = [[(-0.42, 1.22), (-0.55, 1.4), (-0.72, 1.46), (-0.8, 1.56)],
          [(0.12, 1.33), (0.2, 1.48), (0.35, 1.52)],
          [(0.72, 1.0), (0.92, 1.12), (1.05, 1.1), (1.2, 1.25), (1.42, 1.3)],
          [(-0.92, 0.82), (-1.15, 0.92), (-1.32, 0.9)]]


class Mesh:
    def __init__(self):
        self.v, self.f, self.uv, self.mat = [], [], [], []

    def face(self, pts, uvs, mat, normal):
        """Adds a polygon; flips it so it faces along `normal`."""
        pts = [Vector(p) for p in pts]
        n = (pts[1] - pts[0]).cross(pts[2] - pts[0])
        if n.length > 1e-9 and n.dot(Vector(normal)) < 0:
            pts, uvs = pts[::-1], uvs[::-1]
        base = len(self.v)
        self.v.extend(pts)
        self.f.append(list(range(base, base + len(pts))))
        self.uv.append(list(uvs))
        self.mat.append(mat)

    def quad(self, a, b, c, d, mat, normal, uvf):
        self.face([a, b, c, d], [uvf(p) for p in (a, b, c, d)], mat, normal)

    def polygon_xz(self, contour, y, mat, normal, uvf):
        """Flat (possibly concave) polygon in the XZ plane at depth y."""
        tris = tessellate_polygon([[Vector((x, z, 0)) for x, z in contour]])
        for t in tris:
            pts = [(contour[i][0], y, contour[i][1]) for i in t]
            self.face(pts, [uvf(p) for p in pts], mat, normal)

    def build(self, name, mats):
        me = bpy.data.meshes.new(name)
        me.from_pydata([tuple(p) for p in self.v], [], self.f)
        uvl = me.uv_layers.new(name="UVMap")
        i = 0
        for poly, uvs in zip(me.polygons, self.uv):
            for li, uv in zip(poly.loop_indices, uvs):
                uvl.data[li].uv = uv
        for m in mats: me.materials.append(m)
        for poly, m in zip(me.polygons, self.mat):
            poly.material_index = m
            poly.use_smooth = False
        me.validate(); me.update()
        o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
        return o


# UV helpers (metres)
def uv_front_plaster(p): return (p[0] / 2.0, p[2] / 2.0)
def uv_front_brick(p): return (p[0] / 1.0, p[2] / 0.5)
def uv_depth_brick(p): return (p[1] / 1.0, p[2] / 0.5)
def uv_depth_plaster(p): return (p[1] / 2.0, p[2] / 2.0)
def uv_top_plaster(p): return (p[0] / 2.0, p[1] / 2.0)


def arch_points(cx, n=8):
    r = ARCH_W / 2
    pts = [(cx - r, 0.0), (cx - r, ARCH_SIDE)]
    for i in range(1, n):
        a = math.pi - math.pi * i / n
        pts.append((cx + r * math.cos(a), ARCH_SIDE + r * math.sin(a)))
    pts += [(cx + r, ARCH_SIDE), (cx + r, 0.0)]
    return pts


def side(m, sign, holes, length):
    """One long side of the wall. sign=-1 front (-Y), +1 back (+Y)."""
    hl = length / 2
    yo, yc = sign * T2, sign * (T / 2)
    out = (0, sign, 0)
    # plaster skin above the band, with torn openings around the holes
    contour = [(-hl, B)]
    for cx in holes:
        contour += [(cx + dx, z) for dx, z in TORN]
    contour += [(hl, B), (hl, HC), (-hl, HC)]
    m.polygon_xz(contour, yo, PLASTER, out, uv_front_plaster)
    for cx in holes:
        torn = [(cx + dx, z) for dx, z in TORN]
        for (x0, z0), (x1, z1) in zip(torn, torn[1:]):
            # torn edge of the plaster, facing into the opening
            mid = Vector(((x0 + x1) / 2, 0, (z0 + z1) / 2))
            centre = Vector((cx, 0, 0.6))
            m.quad((x0, yo, z0), (x1, yo, z1), (x1, yc, z1), (x0, yc, z0), PLASTER, tuple(centre - mid), uv_depth_plaster)
        # cracks drawn on the plaster
        for crack in CRACKS:
            pts = [(cx + dx, z) for dx, z in crack]
            for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
                d = Vector((x1 - x0, z1 - z0)).normalized(); nrm = Vector((-d.y, d.x)) * 0.012
                yy = yo + sign * 0.003
                m.quad((x0 - nrm.x, yy, z0 - nrm.y), (x1 - nrm.x, yy, z1 - nrm.y), (x1 + nrm.x, yy, z1 + nrm.y), (x0 + nrm.x, yy, z0 + nrm.y),
                       DARK, out, lambda p: (0.5, 0.5))
    # brick band, split by the arches
    cuts = [-hl]
    for cx in holes: cuts += [cx - ARCH_W / 2, cx + ARCH_W / 2]
    cuts.append(hl)
    for x0, x1 in zip(cuts[0::2], cuts[1::2]):
        m.quad((x0, yo, 0), (x1, yo, 0), (x1, yo, B), (x0, yo, B), BRICK, out, uv_front_brick)
    for cx in holes:
        for x, nx in ((cx - ARCH_W / 2, 1), (cx + ARCH_W / 2, -1)):
            m.quad((x, yo, 0), (x, yc, 0), (x, yc, B), (x, yo, B), BRICK, (nx, 0, 0), uv_depth_brick)
        # band ledge visible inside the torn area
        tl, tr = cx + TORN[0][0], cx + TORN[-1][0]
        for x0, x1 in ((tl, cx - ARCH_W / 2), (cx + ARCH_W / 2, tr)):
            m.quad((x0, yo, B), (x1, yo, B), (x1, yc, B), (x0, yc, B), BRICK, (0, 0, 1), lambda p: (p[0], p[1]))
    # brick core face (shows through the torn plaster), with arch openings
    core = [(-hl, 0.0)]
    for cx in holes: core += arch_points(cx)
    core += [(hl, 0.0), (hl, HC), (-hl, HC)]
    m.polygon_xz(core, yc, BRICK, out, uv_front_brick)


def wall(name, holes, length=L):
    m = Mesh(); hl = length / 2
    side(m, -1, holes, length)
    side(m, 1, holes, length)
    # tunnels through the core + dark floor
    for cx in holes:
        pts = arch_points(cx)
        for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
            mid = Vector(((x0 + x1) / 2, 0, (z0 + z1) / 2))
            m.quad((x0, -T / 2, z0), (x1, -T / 2, z1), (x1, T / 2, z1), (x0, T / 2, z0), BRICK, tuple(Vector((cx, 0, 0.3)) - mid), uv_depth_brick)
        r = ARCH_W / 2
        m.quad((cx - r, -T2, 0.004), (cx + r, -T2, 0.004), (cx + r, T2, 0.004), (cx - r, T2, 0.004), DARK, (0, 0, 1), lambda p: (0.5, 0.5))
    # ends
    for sx in (-1, 1):
        x = sx * hl
        m.quad((x, -T2, B), (x, T2, B), (x, T2, HC), (x, -T2, HC), PLASTER, (sx, 0, 0), uv_depth_plaster)
        m.quad((x, -T2, 0), (x, T2, 0), (x, T2, B), (x, -T2, B), BRICK, (sx, 0, 0), uv_depth_brick)
    cap(m, hl, T2 + CAP_OUT, HC, H)
    return m


def cap(m, hx, hy, z0, z1, ex=0.0):
    """Cap slab with a small chamfer on the top edge."""
    c = 0.035
    m.quad((-hx - ex, -hy, z1 - c), (hx + ex, -hy, z1 - c), (hx + ex, hy, z1 - c), (-hx - ex, hy, z1 - c), CAPMAT, (0, 0, -1), uv_top_plaster) if False else None
    # top
    m.quad((-hx - ex + c, -hy + c, z1), (hx + ex - c, -hy + c, z1), (hx + ex - c, hy - c, z1), (-hx - ex + c, hy - c, z1), CAPMAT, (0, 0, 1), uv_top_plaster)
    # bottom
    m.quad((-hx - ex, -hy, z0), (hx + ex, -hy, z0), (hx + ex, hy, z0), (-hx - ex, hy, z0), CAPMAT, (0, 0, -1), uv_top_plaster)
    for sy in (-1, 1):
        y = sy * hy
        m.quad((-hx - ex, y, z0), (hx + ex, y, z0), (hx + ex, y, z1 - c), (-hx - ex, y, z1 - c), CAPMAT, (0, sy, 0), uv_front_plaster)
        m.quad((-hx - ex, y, z1 - c), (hx + ex, y, z1 - c), (hx + ex - c, y - sy * c, z1), (-hx - ex + c, y - sy * c, z1), CAPMAT, (0, sy, 1), uv_front_plaster)
    for sx in (-1, 1):
        x = sx * (hx + ex)
        m.quad((x, -hy, z0), (x, hy, z0), (x, hy, z1 - c), (x, -hy, z1 - c), CAPMAT, (sx, 0, 0), uv_depth_plaster)
        m.quad((x, -hy, z1 - c), (x, hy, z1 - c), (x - sx * c, hy - c, z1), (x - sx * c, -hy + c, z1), CAPMAT, (sx, 0, 1), uv_depth_plaster)


def pillar(name):
    m = Mesh(); h = 0.5          # half width of the column
    for sy in (-1, 1):
        y = sy * h
        m.quad((-h, y, B), (h, y, B), (h, y, HC), (-h, y, HC), PLASTER, (0, sy, 0), uv_front_plaster)
        m.quad((-h, y, 0), (h, y, 0), (h, y, B), (-h, y, B), BRICK, (0, sy, 0), uv_front_brick)
    for sx in (-1, 1):
        x = sx * h
        m.quad((x, -h, B), (x, h, B), (x, h, HC), (x, -h, HC), PLASTER, (sx, 0, 0), uv_depth_plaster)
        m.quad((x, -h, 0), (x, h, 0), (x, h, B), (x, -h, B), BRICK, (sx, 0, 0), uv_depth_brick)
    cap(m, h + 0.08, h + 0.08, HC, H + 0.08)
    return m


def material(name, tex, tint=1.0, color=None):
    mt = bpy.data.materials.new(name); mt.use_nodes = True
    bs = next(n for n in mt.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); bs.inputs['Roughness'].default_value = 0.85
    if color:
        bs.inputs['Base Color'].default_value = color
        return mt
    t = mt.node_tree.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(tex)
    if tint != 1.0:
        mix = mt.node_tree.nodes.new("ShaderNodeMixRGB"); mix.blend_type = 'MULTIPLY'; mix.inputs[0].default_value = 1.0
        mix.inputs[2].default_value = (tint, tint, tint, 1)
        mt.node_tree.links.new(t.outputs['Color'], mix.inputs[1]); mt.node_tree.links.new(mix.outputs[0], bs.inputs['Base Color'])
    else:
        mt.node_tree.links.new(t.outputs['Color'], bs.inputs['Base Color'])
    return mt


def build():
    sc = bpy.context.scene; sc.name = "Wall_Source"
    mats = [material("M_WallPlaster", os.path.join(OUT_DIR, "T_Plaster.png"), 0.93),
            material("M_WallCap", os.path.join(OUT_DIR, "T_Plaster.png")),
            material("M_WallBrick", os.path.join(OUT_DIR, "T_Brick.png")),
            material("M_WallDark", None, color=(0.09, 0.04, 0.035, 1))]
    objs = {"Wall": wall("Wall", []).build("Wall", mats),
            "Wall_Holes": wall("Wall_Holes", [-1.4, 1.5]).build("Wall_Holes", mats),
            "Wall_Pillar": pillar("Wall_Pillar").build("Wall_Pillar", mats)}
    objs["Wall_Holes"].location.y = 2.5
    objs["Wall_Pillar"].location = (4.2, 0, 0)
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", 'SUN')); sc.collection.objects.link(sun)
    sun.data.energy = 3.2; sun.rotation_euler = (math.radians(50), 0, math.radians(-25))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.86, 0.84, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sc.render.resolution_x = 1000; sc.render.resolution_y = 600; sc.render.engine = 'BLENDER_EEVEE'
    return objs


def render(name, loc, target, lens=40):
    sc = bpy.context.scene; cam = sc.camera; cam.location = loc; cam.data.lens = lens
    cam.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler()
    sc.render.filepath = os.path.join(RENDERS, name + ".png")
    with bpy.context.temp_override(window=bpy.context.window_manager.windows[0], scene=sc): bpy.ops.render.render(write_still=True)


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
