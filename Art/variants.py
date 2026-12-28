"""Generate two additional takes against the same striker hierarchy."""

import sys
from pathlib import Path
import bpy
from mathutils import Vector as V

root = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(root / "Art"))
from poses import player
from bake import animate
from strokes import axes

bpy.ops.wm.open_mainfile(filepath=str(root / "Art/Drive.blend"))
scene = bpy.context.scene
rig = bpy.data.objects["Striker"]
for name in ("Cover", "Pull"):
    rig.animation_data_clear()
    poses = [player(frame, True, name) for frame in range(1, 169)]
    animate(rig, poses, name)
    # Contact is on the centre line of the blade, along the local face normal.
    pose = poses[83]
    sweet = 0.56 if name == "Cover" else 0.50
    a, b = pose["Blade"][:2]
    ref = axes(84, name)[1]
    normal = ref.cross((b - a).normalized())
    point = a + (b - a).normalized() * (sweet - 0.14) + normal * 0.061
    print(name, "centre", tuple(point), "normal", tuple(normal))
    for side in ("L", "R"):
        for limb in ("Sleeve", "Thigh"):
            print(
                name,
                side,
                limb,
                max(
                    ((p[side + limb][0] - p[side + limb][1]).length, f)
                    for f, p in enumerate(poses, 1)
                ),
            )
    scene.frame_set(84)
    bpy.ops.export_scene.fbx(
        filepath=str(root / f"Unity/Assets/Models/{name}.fbx"),
        add_leaf_bones=False,
        bake_anim_use_all_actions=False,
        bake_anim_use_nla_strips=False,
        bake_anim_simplify_factor=0,
        object_types={"ARMATURE"},
    )
    scene.camera = bpy.data.objects["Front"]
    # Hide the reference delivery so only the variant's contact ball is visible.
    bpy.data.objects["SeamerBall"].hide_render = True
    bpy.ops.mesh.primitive_uv_sphere_add(radius=0.036, location=point)
    ball = bpy.context.object
    ball.data.materials.append(bpy.data.materials["ball"])
    for frame in (74, 80, 84, 90, 100):
        ball.hide_render = frame != 84
        scene.frame_set(frame)
        scene.render.filepath = str(root / f"Review/{name}{frame}.png")
        bpy.ops.render.render(write_still=True)
    bpy.data.objects.remove(ball, do_unlink=True)
