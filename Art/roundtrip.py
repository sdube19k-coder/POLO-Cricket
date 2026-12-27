"""Check deformed geometry after FBX import, with no importer start offset."""

from pathlib import Path

import bpy
from mathutils import Vector

root = Path(__file__).resolve().parents[1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(
    filepath=str(root / "Unity/Assets/Models/Drive.fbx"), anim_offset=0
)
scene = bpy.context.scene
graph = bpy.context.evaluated_depsgraph_get()


def bounds(name):
    mesh = bpy.data.objects[name].evaluated_get(graph)
    coords = [mesh.matrix_world @ v.co for v in mesh.data.vertices]
    return [(min(axis), max(axis)) for axis in zip(*coords)]


def center(name):
    return Vector([(a + b) / 2 for a, b in bounds(name)])


for f in range(1, 169):
    scene.frame_set(f)
    shaft = center("StrikerHandle")
    hands = [center("Striker" + s + "Glove") for s in "LR"]
    assert ((hands[0] + hands[1]) / 2 - shaft).length < 0.001, f
    if f == 39:
        assert (center("SeamerBall") - center("SeamerRGlove")).length < 0.001
    if f == 84:
        ball, blade = bounds("SeamerBall"), bounds("StrikerBlade")
        print("Impact bounds", ball, blade)
        assert abs(ball[1][0] - blade[1][1]) < 0.001
        for axis in (0, 2):
            assert blade[axis][0] < ball[axis][0] < ball[axis][1] < blade[axis][1]
print("PASS: evaluated FBX grip midpoint, release and contact")
