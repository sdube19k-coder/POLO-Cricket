from strokes import axes
from mathutils import Matrix, Vector as V


def animate(rig, poses, shot=None):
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
            if shot and key in ("Handle", "Blade", "Decal", "LGlove", "RGlove"):
                ref = axes(f, shot)[1]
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
