import bpy, bmesh, math, os
from mathutils import Vector, Matrix

# Flaming spatula skill projectile: slotted metal spatula with a wooden handle, the head red-hot (emissive).
# Lies flat (thin along Z) so it spins like a disc around the vertical axis. Pivot at the balance point.
M = {"__name__": "mortar"}
exec(open(r"D:\Unity\Projects\DuckSurvival\ArtSource\mortar_build.py", encoding="utf-8").read(), M)
T = M["T"]
T["PAL"].clear()
T["PAL"].update({"wood": (150, 88, 48), "woodDark": (102, 56, 30), "steel": (176, 182, 192), "steelDark": (110, 114, 124),
                 "hot": (255, 150, 40), "hotCore": (255, 226, 120), "char": (60, 40, 36), "rivet": (220, 200, 160), "glow": (255, 170, 60)})
T["KEYS"][:] = list(T["PAL"].keys()); T["NC"] = len(T["KEYS"])
Part, material = T["Part"], T["material"]
OUT_DIR = T["OUT_DIR"].replace("Turrets", "Skills")

def spatula(p):
    # handle (towards +Y), metal neck, flat head (towards -Y)
    p.box((0, 0.42, 0), (0.09, 0.42, 0.06), "wood", bevel=0.02)
    p.box((0, 0.63, 0), (0.1, 0.06, 0.065), "woodDark", bevel=0.015)
    for y in (0.3, 0.52): p.cyl((0, y, 0.031), 0.014, 0.014, 0.01, 6, "rivet")
    p.box((0, 0.13, 0), (0.05, 0.22, 0.03), "steelDark")
    # head: hot steel, slots cut as dark bars, red-hot glowing edge
    p.box((0, -0.18, 0), (0.34, 0.42, 0.024), "hot", bevel=0.012)
    p.box((0, -0.18, 0), (0.26, 0.34, 0.026), "hotCore")
    for x in (-0.08, 0.0, 0.08): p.box((x, -0.16, 0), (0.028, 0.26, 0.03), "char")
    p.box((0, 0.03, 0), (0.18, 0.05, 0.028), "steel")

def build():
    sc = bpy.context.scene; sc.name = "Spatula_Source"
    pal = os.path.join(OUT_DIR, "T_Spatula_Palette.png"); T["png"](pal, T["PAL"])
    emi = {k: (T["PAL"][k] if k in ("hot", "hotCore", "glow") else (0, 0, 0)) for k in T["KEYS"]}
    T["png"](os.path.join(OUT_DIR, "T_Spatula_Emission.png"), emi)
    p = Part(); spatula(p)
    ob = p.obj("FlamingSpatula", material("M_FlamingSpatula", pal))
    return ob

def export(ob):
    win = bpy.context.window_manager.windows[0]
    for o in bpy.context.scene.objects: o.select_set(False)
    ob.select_set(True)
    with bpy.context.temp_override(window=win):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, "FlamingSpatula.fbx"), use_selection=True, object_types={'MESH'},
            apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
