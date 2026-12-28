"""Pose variants. Angle, roll and azimuth describe a rigid bat, including both gloves."""

from math import radians
from mathutils import Matrix, Vector as V
from motion import ease, swing
from curves import spline

# Frame, grip XYZ, swing, sideways lift and direction of the face.
curves = {
    "Cover": spline(
        [
            (55, 0.42, -0.10, 1.09, -84, 0, 0),
            (69, 0.46, -0.08, 1.12, -112, 6, 13),
            (78, 0.52, 0.22, 0.99, -69, 11, 24),
            (84, 0.555, 0.515, 0.852, 0, 13, 31),
            (91, 0.56, 0.66, 1.14, 74, 9, 38),
            (105, 0.39, 0.66, 1.53, 147, 2, 34),
            (120, 0.30, 0.55, 1.48, 132, 0, 22),
            (148, 0.4, 0.23, 0.88, 5, 0, 0),
        ]
    ),
    "Pull": spline(
        [
            (52, 0.44, -0.09, 1.05, -75, 0, 0),
            (65, 0.44, -0.13, 1.19, -108, 13, 0),
            (74, 0.46, 0.02, 1.30, -90, 34, -6),
            (80, 0.36, 0.24, 1.25, -65, 60, -24),
            (84, 0.09, 0.30, 1.22, 0, 77, -48),
            (89, -0.11, 0.37, 1.33, 56, 56, -85),
            (97, -0.22, 0.29, 1.47, 110, 6, -114),
            (110, -0.17, 0.28, 1.52, 142, -8, -119),
            (128, 0.20, 0.51, 1.37, 87, 5, -28),
            (149, 0.4, 0.19, 0.84, 4, 0, 0),
        ]
    ),
}


def axes(f, shot):
    grip, swing_angle = swing(f)
    weight = ease(f, 53, 68) - ease(f, 120, 149)
    x, y, z, angle, lift, azimuth = curves[shot](f)
    grip = grip.lerp(V((x, y, z)), weight)
    rotation = (
        Matrix.Rotation(-radians(azimuth * weight), 3, "Z")
        @ Matrix.Rotation(swing_angle * (1 - weight) + radians(angle) * weight, 3, "X")
        @ Matrix.Rotation(-radians(lift * weight), 3, "Y")
    )
    return rotation @ V((0, 0, -1)), rotation @ V((1, 0, 0)), grip
