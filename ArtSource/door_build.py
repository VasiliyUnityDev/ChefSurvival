import bpy, bmesh, math, os
from mathutils import Vector, Matrix

# Back door of the restaurant hall: wall segment with a doorway (same modular wall as wall_build.py)
# and a separate door model (frame, two plank leaves - the outer one ajar, lamp, threshold, doormat).
# Wall_Door is used like Wall: length 6 along X, placed with scale (len/6, 1.8, 1) in Unity.
# The Door model is in real metres, unscaled. Front (-Y, Unity +Z) faces the hall; outside is +Y.
W = {"__name__": "wall"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\wall_build.py", encoding="utf-8").read(), W)
WALL_SX = 16.0 / 3.0 / 6.0          # scale of the middle back-wall segment in the scene
OPEN_W = 1.78                       # doorway width in metres
OPEN_H = 2.34                       # doorway height in metres
OW = OPEN_W / WALL_SX               # in wall-model units (X is scaled in Unity)
OH = OPEN_H / 1.8                   # in wall-model units (height is scaled 1.8)

def wall_door():
    m = W["Mesh"](); L, B, HC, H, T, T2 = W["L"], W["B"], W["HC"], W["H"], W["T"], W["T2"]
    P, CAPM, BR = W["PLASTER"], W["CAPMAT"], W["BRICK"]
    hl = L / 2; hw = OW / 2
    for sign in (-1, 1):
        yo = sign * T2; out = (0, sign, 0)
        contour = [(-hl, B), (-hw, B), (-hw, OH), (hw, OH), (hw, B), (hl, B), (hl, HC), (-hl, HC)]
        m.polygon_xz(contour, yo, P, out, W["uv_front_plaster"])
        for x0, x1 in ((-hl, -hw), (hw, hl)):
            m.quad((x0, yo, 0), (x1, yo, 0), (x1, yo, B), (x0, yo, B), BR, out, W["uv_front_brick"])
    for x, nx in ((-hw, 1), (hw, -1)):  # jambs
        m.quad((x, -T2, B), (x, T2, B), (x, T2, OH), (x, -T2, OH), P, (nx, 0, 0), W["uv_depth_plaster"])
        m.quad((x, -T2, 0), (x, T2, 0), (x, T2, B), (x, -T2, B), BR, (nx, 0, 0), W["uv_depth_brick"])
    m.quad((-hw, -T2, OH), (hw, -T2, OH), (hw, T2, OH), (-hw, T2, OH), P, (0, 0, -1), W["uv_top_plaster"])  # lintel
    for sx in (-1, 1):  # ends
        x = sx * hl
        m.quad((x, -T2, B), (x, T2, B), (x, T2, HC), (x, -T2, HC), P, (sx, 0, 0), W["uv_depth_plaster"])
        m.quad((x, -T2, 0), (x, T2, 0), (x, T2, B), (x, -T2, B), BR, (sx, 0, 0), W["uv_depth_brick"])
    W["cap"](m, hl, T2 + W["CAP_OUT"], HC, H)
    return m

# ---------- door model ----------
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].update({"frame": (92, 54, 32), "plank": (150, 92, 52), "plankDark": (118, 70, 40), "iron": (58, 56, 58),
                 "stone": (150, 146, 140), "stoneDark": (112, 108, 104), "mat": (150, 60, 48), "matDark": (110, 40, 34),
                 "brass": (226, 170, 70), "glow": (255, 190, 80)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material, lathe = T["Part"], T["material"], M["lathe"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Environment")
DEPTH = 2 * W["T2"]

def leaf(p, w, h, mat):
    """Door leaf with hinge at local x=0, extends to +x. Planks on both faces, iron bands, ring handle."""
    q = Part()
    n = 4; pw = w / n
    for i in range(n):
        q.box((pw * (i + 0.5), 0, h / 2), (pw - 0.012, 0.06, h - 0.01), "plank" if i % 2 else "plankDark", bevel=0.008)
    for z in (0.35, h - 0.35):
        for sy in (-1, 1): q.box((w * 0.45, sy * 0.034, z), (w * 0.82, 0.008, 0.07), "iron")
    q.box((w * 0.5, 0, h / 2), (w * 0.9, 0.07, 0.06), "plankDark")       # cross brace
    for sy in (-1, 1):
        q.cyl((w - 0.14, sy * 0.05, 1.05), 0.03, 0.03, 0.03, 8, "iron", axis='Y')
        q.cyl((w - 0.14, sy * 0.07, 0.98), 0.06, 0.06, 0.012, 10, "brass", axis='Y')
    p.add(q, mat)

def door(p):
    hw = OPEN_W / 2; d = DEPTH
    # frame: two posts + lintel, sits in the reveal, slightly proud of both faces
    for sx in (-1, 1): p.box((sx * (hw - 0.06), 0, OPEN_H / 2), (0.14, d + 0.06, OPEN_H), "frame", bevel=0.015)
    p.box((0, 0, OPEN_H - 0.07), (OPEN_W, d + 0.06, 0.16), "frame", bevel=0.015)
    # stone threshold, steps out on the outside
    p.box((0, 0.1, 0.04), (OPEN_W + 0.3, d + 0.3, 0.08), "stone", bevel=0.02)
    p.box((0, d / 2 + 0.45, 0.025), (OPEN_W + 0.1, 0.5, 0.05), "stoneDark", bevel=0.015)
    lw = OPEN_W / 2 - 0.08; lh = OPEN_H - 0.2
    # left leaf closed (hinge at left post), right leaf ajar outwards (+Y)
    leaf(p, lw, lh, Matrix.Translation((-hw + 0.13, 0.08, 0.1)))
    leaf(p, lw, lh, Matrix.Translation((hw - 0.13, 0.08, 0.1)) @ Matrix.Rotation(math.radians(180 + 35), 4, 'Z'))
    # lamp above the door outside
    y = d / 2 + 0.05; z = OPEN_H + 0.35
    p.box((0, y + 0.02, z), (0.16, 0.04, 0.2), "iron")
    p.box((0, y + 0.18, z + 0.04), (0.04, 0.32, 0.04), "iron")
    p.cyl((0, y + 0.32, z - 0.02), 0.012, 0.012, 0.1, 6, "iron")
    lathe(p, [(0.05, z - 0.08), (0.08, z - 0.1), (0.17, z - 0.2), (0.18, z - 0.23)], 10, "iron", cap_top=False, cx=0, cy=y + 0.32)
    p.cyl((0, y + 0.32, z - 0.22), 0.12, 0.12, 0.02, 10, "glow")
    # doormat inside the hall
    p.box((0, -d / 2 - 0.45, 0.012), (1.3, 0.75, 0.024), "mat", bevel=0.01)
    p.box((0, -d / 2 - 0.45, 0.026), (1.1, 0.55, 0.004), "matDark")

def build():
    sc = bpy.context.scene; sc.name = "Door_Source"
    mats = [W["material"]("M_WallPlaster", os.path.join(W["OUT_DIR"], "T_Plaster.png"), 0.93),
            W["material"]("M_WallCap", os.path.join(W["OUT_DIR"], "T_Plaster.png")),
            W["material"]("M_WallBrick", os.path.join(W["OUT_DIR"], "T_Brick.png")),
            W["material"]("M_WallDark", None, color=(0.09, 0.04, 0.035, 1))]
    wd = wall_door().build("Wall_Door", mats)
    pal = os.path.join(OUT_DIR, "T_Door_Palette.png"); T["png"](pal, T["PAL"])
    emi = {k: (T["PAL"][k] if k == "glow" else (0, 0, 0)) for k in T["KEYS"]}; T["png"](os.path.join(OUT_DIR, "T_Door_Emission.png"), emi)
    p = Part(); door(p); dm = p.obj("Door", material("M_Door", pal))
    return wd, dm

def export(ob, file):
    win = bpy.context.window_manager.windows[0]
    for o in bpy.context.scene.objects: o.select_set(False)
    ob.select_set(True); keep = ob.location.copy(); keep_s = ob.scale.copy(); ob.location = (0, 0, 0); ob.scale = (1, 1, 1)
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, file), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
    ob.location = keep; ob.scale = keep_s
