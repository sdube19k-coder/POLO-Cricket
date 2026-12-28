"""Kit details share the existing rig. Build one extra skin per colour per actor."""

import itertools
from collections import defaultdict
from math import cos, pi, sin

import bpy
from uniform import PROFILES

# Profiles are expressed along each bone's own Y axis. The other axes are metres.
PROFILES.update(
    {
        "Face": [
            (0, 0.34),
            (0.055, 0.64),
            (0.19, 0.84),
            (0.40, 0.97),
            (0.59, 1),
            (0.78, 0.98),
            (0.91, 0.74),
            (1, 0.38),
        ],
        "Shoe": [
            (-0.03, 0.58),
            (0.04, 0.86),
            (0.22, 1),
            (0.49, 0.91),
            (0.69, 0.95),
            (0.87, 0.89),
            (0.97, 0.68),
            (1, 0.32),
        ],
        "Pad": [
            (-0.01, 0.56),
            (0.05, 0.91),
            (0.21, 0.88),
            (0.67, 1),
            (0.87, 1.04),
            (0.98, 0.87),
            (1.04, 0.44),
        ],
        "Glove": [
            (0.01, 0.48),
            (0.06, 0.78),
            (0.19, 0.97),
            (0.43, 1),
            (0.57, 1),
            (0.81, 0.97),
            (0.94, 0.78),
            (0.99, 0.48),
        ],
        "Jersey": [
            (-0.035, 0.69),
            (0.03, 0.8),
            (0.08, 0.81),
            (0.12, 0.77),
            (0.17, 0.80),
            (0.24, 0.77),
            (0.38, 0.79),
            (0.54, 0.87),
            (0.72, 0.97),
            (0.85, 1.01),
            (0.94, 1.025),
            (1, 0.92),
            (1.055, 0.62),
            (1.09, 0.42),
        ],
        "Thigh": [
            (-0.14, 0.42),
            (-0.04, 0.9),
            (0.12, 1.05),
            (0.32, 1.01),
            (0.61, 0.88),
            (0.78, 0.81),
            (0.84, 0.84),
            (0.9, 0.78),
            (0.96, 0.8),
            (1.06, 0.57),
        ],
        "Arm": [
            (-0.1, 0.44),
            (0, 0.90),
            (0.15, 1.06),
            (0.31, 1.08),
            (0.58, 0.9),
            (0.81, 0.72),
            (0.98, 0.67),
            (1.04, 0.52),
        ],
        "Sleeve": [
            (-0.18, 0.39),
            (-0.11, 0.8),
            (0.04, 1.1),
            (0.23, 1.04),
            (0.47, 0.92),
            (0.55, 0.96),
            (0.6, 0.9),
            (0.64, 0.81),
            (0.84, 0.82),
            (0.97, 0.77),
            (1.08, 0.4),
        ],
    }
)


def kit(rig, batting, palette):
    batches = defaultdict(lambda: ([], [], defaultdict(list)))
    trim = "gold" if batting else "ivory"
    shirt = "blue" if batting else "red"
    front = -1 if batting else 1

    def oval(key, tint, centre, size, rings=6):
        verts, faces, groups = batches[tint]
        start = len(verts)
        n = 12
        for i in range(rings + 1):
            b = (i / rings - 0.5) * 3.12
            for j in range(n):
                a = j * 2 * pi / n
                v = (cos(b) * cos(a), sin(b), cos(b) * sin(a))
                verts.append(tuple(c + d * s for c, d, s in zip(centre, v, size)))
        groups[key].extend(range(start, len(verts)))
        for i in range(rings):
            for j in range(n):
                a = start + i * n + j
                b = start + i * n + (j + 1) % n
                faces.append((a, a + n, b + n, b))

    def band(key, tint, y, depth, x, z):
        verts, faces, groups = batches[tint]
        start = len(verts)
        for h in (y - depth / 2, y + depth / 2):
            for j in range(24):
                a = j * pi / 12
                verts.append((x * cos(a), h, z * sin(a)))
        groups[key].extend(range(start, len(verts)))
        for j in range(24):
            a, b = start + j, start + (j + 1) % 24
            faces.append((a, a + 24, b + 24, b))

    # Knit collar, waist binding and two-tone sleeve cuffs.
    band("Collar", trim, 0.65, 0.19, 0.104, 0.104)
    band("Jersey", "ink", 0.046, 0.053, 0.174, 0.122)
    band("Jersey", trim, 0.09, 0.014, 0.173, 0.121)
    for side, sign in (("L", -1), ("R", 1)):
        band(side + "Sleeve", "ink", 0.57, 0.103, 0.078, 0.078)
        band(side + "Sleeve", trim, 0.512, 0.023, 0.077, 0.077)
        band(side + "Arm", shirt, 0.865, 0.16, 0.048, 0.048)
        band(side + "Arm", trim, 0.86, 0.037, 0.049, 0.049)
        # Moulded trainers with contrasting laces, heel panel and sole.
        for j in range(4):
            oval(
                side + "Shoe",
                "slate",
                (0, 0.32 + 0.09 * j, 0.053),
                (0.042, 0.024, 0.006),
            )
        oval(side + "Shoe", shirt, (0, 0.085, 0.004), (0.063, 0.118, 0.047))
        if batting:
            for h in (0.18, 0.73, 0.9):
                band(side + "Pad", "pearl", h, 0.05, 0.094, 0.057)
            oval(side + "Pad", "ink", (0, 0.828, 0.059), (0.038, 0.043, 0.009))
            oval(side + "Pad", trim, (0, 0.828, 0.068), (0.019, 0.016, 0.003))
            for j in range(4):
                oval(
                    side + "Glove",
                    "pearl",
                    (0, 0.2 + 0.20 * j, 0.024),
                    (0.064, 0.108, 0.05),
                )
            band(side + "Glove", "ink", 0.18, 0.08, 0.065, 0.065)
            band(side + "Glove", trim, 0.18, 0.026, 0.066, 0.066)
        else:
            # Curl fingers around the seam and oppose them with the thumb.
            key = side + "Glove"
            for finger in range(4):
                oval(key, "skin", (-0.025 + finger*0.018, 0.67, 0.035),
                     (0.011, 0.18, 0.029))
            oval(key, "skin", (0.043*sign, 0.41, 0.039), (0.016, 0.17, 0.025))
        # Facial planes and details remain aligned with the cranium.
        oval("Face", "skin", (0.101 * sign, 0.43, 0), (0.019, 0.105, 0.022))
        oval(
            "Face", "ivory", (0.042 * sign, 0.554, front * 0.102), (0.022, 0.025, 0.007)
        )
        oval("Face", "ink", (0.041 * sign, 0.553, front * 0.109), (0.009, 0.027, 0.004))
        oval(
            "Face", "hair", (0.043 * sign, 0.615, front * 0.102), (0.032, 0.017, 0.009)
        )
        oval(
            "Face", "hair", (0.080 * sign, 0.314, front * 0.052), (0.012, 0.145, 0.021)
        )
        oval("Cap", trim, (sign * 0.075, 0.57, 0.074), (0.012, 0.058, 0.013))
        for i in range(3):
            oval(
                "Cap",
                "hair",
                (sign * 0.121, 0.30, 0.037 * (i - 1)),
                (0.011, 0.045, 0.012),
            )
    oval("Face", "hair", (0, 0.135, front * 0.058), (0.077, 0.131, 0.042))
    oval("Face", "umber", (0, 0.24, front * 0.102), (0.032, 0.018, 0.007))
    oval("Face", "hair", (0, 0.29, front * 0.098), (0.041, 0.022, 0.01))
    band("Cap", trim, 0.064, 0.035, 0.135, 0.135)
    oval("Cap", trim, (0, 0.31, front * 0.127), (0.031, 0.164, 0.008))
    oval("Cap", shirt, (0, 0.31, front * 0.134), (0.019, 0.094, 0.004))

    # Jersey number strips follow the curved fabric instead of a floating plane.
    def fabric(x, y, side):
        levels = PROFILES["Jersey"]
        for (a, u), (b, v) in itertools.pairwise(levels):
            if a <= y <= b:
                scale = u + (v - u) * (y - a) / (b - a)
                return (
                    x,
                    y,
                    side * (0.15 * (scale**2 - (x / 0.21) ** 2) ** 0.5 + 0.002),
                )

    def stripe(tint, x, y, w, h, side=1, skew=0):
        verts, faces, groups = batches[tint]
        start = len(verts)
        for j in range(9):
            t = j / 8
            for dx in (-w / 2, w / 2):
                verts.append(fabric(x + dx + skew * t, y + h * t, side))
        groups["Jersey"].extend(range(start, len(verts)))
        for j in range(8):
            a = start + j * 2
            face = (a, a + 1, a + 3, a + 2)
            faces.append(face if side == 1 else face[::-1])

    # Original squad numbers 17 and 11, stitched on the back.
    stripe("ivory", -0.043, 0.38, 0.023, 0.34)
    stripe("ivory", -0.057, 0.66, 0.025, 0.06, skew=0.014)
    if batting:
        stripe("ivory", 0.042, 0.67, 0.087, 0.055)
        stripe("ivory", 0.015, 0.38, 0.023, 0.30, skew=0.056)
    else:
        stripe("ivory", 0.043, 0.38, 0.023, 0.34)
    for sign in (-1, 1):
        stripe(trim, 0.108 * sign, 0.66, 0.014, 0.236, -1, skew=0.044 * sign)
        stripe("ink", 0.104 * sign, 0.73, 0.022, 0.183, 1, skew=0.042 * sign)
    stripe(trim, -0.068, 0.675, 0.043, 0.101, -1)
    stripe("ink", -0.068, 0.71, 0.026, 0.027, -1)
    for tint, (verts, faces, groups) in batches.items():
        name = rig.name + "Detail_" + tint
        data = bpy.data.meshes.new(name)
        data.from_pydata(verts, [], faces)
        data.materials.append(palette[tint])
        data.update()
        for polygon in data.polygons:
            polygon.use_smooth = True
        obj = bpy.data.objects.new(name, data)
        bpy.context.scene.collection.objects.link(obj)
        for bone, indices in groups.items():
            obj.vertex_groups.new(name=bone).add(indices, 1, "REPLACE")
        obj.parent = rig
        obj.modifiers.new("Skin", "ARMATURE").object = rig
