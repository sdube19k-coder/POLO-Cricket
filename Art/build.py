"""Run from Blender in background mode. Rebuilds only generated project files."""

import sys
from pathlib import Path

import bpy
from mathutils import Matrix

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "Art"))
from math import cos, pi, sin

from motion import END, HIT, V
from poses import player
from uniform import PROFILES, tailored

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.fps = 60
scene.frame_end = END
palette = {
    "blue": "1855db",
    "red": "ef572c",
    "ink": "10213e",
    "ivory": "fff5dd",
    "mint": "20dda8",
    "ash": "e7ad61",
    "skin": "a65c39",
    "ball": "e51132",
    "green": "368059",
    "lime": "448d60",
    "clay": "d4b17a",
    "stand": "304969",
}
materials = {}
for name, h in palette.items():
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = [pow(int(h[i : i + 2], 16) / 255, 2.2) for i in (0, 2, 4)] + [1]
    materials[name] = mat


def mesh(name, center, size, color, box=True):
    if box:
        bpy.ops.mesh.primitive_cube_add()
    else:
        bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=10)
    obj = bpy.context.object
    obj.name = name
    obj.data.transform(Matrix.Diagonal((*size, 1)))
    obj.location = center
    obj.data.materials.append(materials[color])
    if box:
        bevel = obj.modifiers.new("Edge", "BEVEL")
        bevel.width = min(0.024, min(size) * 0.32)
        bevel.segments = 3
        bpy.ops.object.modifier_apply(modifier=bevel.name)
    else:
        for face in obj.data.polygons:
            face.use_smooth = True
    return obj


def actor(name, batting):
    poses = [player(f, batting) for f in range(1, END + 1)]
    arm = bpy.data.armatures.new(name)
    rig = bpy.data.objects.new(name, arm)
    scene.collection.objects.link(rig)
    bpy.context.view_layer.objects.active = rig
    bpy.ops.object.mode_set(mode="EDIT")
    for key in poses[0]:
        bone = arm.edit_bones.new(key)
        bone.head, bone.tail = (0, 0, 0), (0, 1, 0)
    bpy.ops.object.mode_set(mode="OBJECT")
    # Bind rigid sections to independent bones. IK has already been solved in metres.
    for key, (_, _, width, color, shape) in poses[0].items():
        x, z = width if isinstance(width, tuple) else (width, width)
        profile = next((p for p in PROFILES if key.endswith(p)), None)
        if profile:
            obj = tailored(name + key, (x, z), profile, materials[color])
        else:
            obj = mesh(
                name + key,
                (0, 0, 0),
                (x, 0.5 if shape == "box" else (0.5 if key == "Ball" else 0.55), z),
                color,
                shape == "box",
            )
        obj.data.transform(Matrix.Translation((0, 0.5, 0)))
        group = obj.vertex_groups.new(name=key)
        group.add(list(range(len(obj.data.vertices))), 1, "REPLACE")
        obj.parent = rig
        obj.modifiers.new("Skin", "ARMATURE").object = rig
    previous = {}
    for f, pose in enumerate(poses, 1):
        for key, (a, b, *_) in pose.items():
            bone = rig.pose.bones[key]
            y = (b - a).normalized()
            ref = (
                V((1, 0, 0))
                if not key.endswith(("Shoe", "Sole"))
                else y.cross(V((0, 0, 1)))
            )
            if key.startswith("Grid"):
                ref = V((0, 1, 0))
            if key == "Jersey":
                ref = pose["RSleeve"][0] - pose["LSleeve"][0]
            elif key == "Waist":
                ref = pose["RThigh"][0] - pose["LThigh"][0]
            elif key.endswith("Pad"):
                ref = pose[key[0] + "Rib2"][0] - pose[key[0] + "Rib-2"][0]
            z = ref.cross(y).normalized()
            rotation = Matrix((y.cross(z), y, z)).transposed().to_quaternion()
            if key in previous and previous[key].dot(rotation) < 0:
                rotation.negate()
            previous[key] = rotation
            bone.location = a
            bone.rotation_quaternion = rotation
            bone.scale = (1, (b - a).length, 1)
            for path in ("location", "rotation_quaternion", "scale"):
                bone.keyframe_insert(data_path=path, frame=f)


actor("Striker", True)
actor("Seamer", False)
for i in range(-7, 8):
    mesh("Turf", (i * 6, 10, -0.065), (3, 45, 0.06), "green" if i % 2 else "lime")
mesh("Strip", (0.44, 10, 0), (1.55, 11.5, 0.012), "clay")
for y in (-0.15, 19.97):
    mesh("Crease", (0.44, y, 0.013), (1.5, 0.023, 0.002), "ivory")
    for x in (0.34, 0.44, 0.54):
        mesh(
            "Stump",
            (x, y + (-1.1 if y < 0 else 1.1), 0.36),
            (0.018, 0.018, 0.36),
            "ash",
        )
for i in range(32):
    angle = i * pi / 16
    for level in range(3):
        r = 32 + level * 1.9
        stand = mesh(
            "Tier",
            (r * sin(angle), 10 + r * cos(angle), level + 0.4),
            (r * 0.098, 1, 0.65),
            ("ink", "stand", "blue")[level],
        )
        stand.rotation_euler.z = -angle

scene.frame_set(HIT)
bpy.ops.export_scene.fbx(
    filepath=str(ROOT / "Unity/Assets/Models/Drive.fbx"),
    add_leaf_bones=False,
    bake_anim_use_all_actions=False,
    bake_anim_use_nla_strips=False,
    bake_anim_simplify_factor=0,
    object_types={"MESH", "ARMATURE"},
    use_custom_props=False,
)
scene.render.engine = "BLENDER_WORKBENCH"
scene.display.shading.color_type = "MATERIAL"
scene.display.shading.show_cavity = True
scene.display.shading.show_shadows = True
scene.display.shading.light = "STUDIO"
scene.display.shading.studio_light = "paint.sl"
scene.render.resolution_x, scene.render.resolution_y = 480, 480
scene.render.resolution_percentage = 100
for label, pos, target in [
    ("Side", (4, 0.45, 1.1), (0.2, 0.35, 1)),
    ("Front", (1.9, 4, 1.45), (0.2, 0.25, 1)),
    ("Release", (4, 14, 1.6), (0.6, 18, 1.1)),
]:
    bpy.ops.object.camera_add(location=pos)
    cam = bpy.context.object
    cam.name = label
    cam.rotation_euler = (V(target) - cam.location).to_track_quat("-Z", "Y").to_euler()
    cam.data.type = "ORTHO"
    cam.data.ortho_scale = 3.35
scene.camera = bpy.data.objects["Front"]
bpy.ops.wm.save_as_mainfile(filepath=str(ROOT / "Art/Drive.blend"))
for label, frames in [
    ("Side", [1, 71, 84, 104]),
    ("Front", [79, 84, 89]),
    ("Release", [39]),
]:
    scene.camera = bpy.data.objects[label]
    for frame in frames:
        scene.frame_set(frame)
        scene.render.filepath = str(ROOT / f"Review/{label}{frame}.png")
        bpy.ops.render.render(write_still=True)

scene.render.resolution_x = scene.render.resolution_y = 352
scene.display.render_aa = "FXAA"
for label in ("Side", "Front", "Release"):
    scene.camera = bpy.data.objects[label]
    for frame in range(3, 70) if label == "Release" else range(32, 157):
        scene.frame_set(frame)
        scene.render.filepath = str(ROOT / f"Review/frames/{label}{frame:03d}.png")
        bpy.ops.render.render(write_still=True)
