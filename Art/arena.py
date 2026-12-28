"""Original oval ground. Batch static geometry per material, never per seat."""

from collections import defaultdict
from math import cos, sin, tan, tau
from random import Random

import bpy
from mathutils import Vector as V


def build_arena(materials):
    batches = defaultdict(lambda: ([], []))
    rng = Random(734)
    sectors = 48
    step = tau / sectors

    def add(tint, points, faces):
        verts, polys = batches[tint]
        start = len(verts)
        verts.extend(points)
        polys.extend(tuple(start + i for i in face) for face in faces)

    def block(tint, centre, x, y, z):
        points = [
            centre + x * i + y * j + z * k
            for k in (-1, 1)
            for j in (-1, 1)
            for i in (-1, 1)
        ]
        add(
            tint,
            points,
            [
                (0, 2, 3, 1),
                (4, 5, 7, 6),
                (0, 1, 5, 4),
                (2, 6, 7, 3),
                (0, 4, 6, 2),
                (1, 3, 7, 5),
            ],
        )

    up = V((0, 0, 1))
    # Mown outfield, sight lines, perimeter rope and pitch wear.
    for i in range(-12, 13):
        block(
            "green" if i % 2 else "lime",
            V((i * 3.4, 10, -0.055)),
            V((1.701, 0, 0)),
            V((0, 43, 0)),
            up * 0.05,
        )
    for i in range(950):
        x = rng.uniform(-1.02, 1.90)
        y = rng.uniform(-1.43, 21.4)
        if abs(y - 10) < 6 and i % 3:
            continue
        w = rng.uniform(0.005, 0.028)
        add(
            rng.choice(("sand", "dust")),
            [
                (x, y, 0.0123),
                (x + w, y - 0.014, 0.0123),
                (x + w * 0.7, y + w * 2, 0.0123),
            ],
            [(0, 1, 2)],
        )
    for y in (-1.25, 21.07):
        block(
            "ivory", V((0.44, y, 0.014)), V((1.49, 0, 0)), V((0, 0.014, 0)), up * 0.001
        )
        for x in (-0.86, 1.74):
            block(
                "ivory",
                V((x, y + (0.48 if y < 0 else -0.48), 0.014)),
                V((0.015, 0, 0)),
                V((0, 0.61, 0)),
                up * 0.001,
            )
        for x in (0.39, 0.49):
            block(
                "ash", V((x, y, 0.73)), V((0.054, 0, 0)), V((0, 0.009, 0)), up * 0.009
            )

    def build_section(sector):
        a = step * sector
        radial, lateral = V((sin(a), cos(a), 0)), V((cos(a), -sin(a), 0))
        origin = V((0, 10, 0))

        def p(x, r, h):
            return origin + lateral * x + radial * r + up * h

        def bar(color, x, r, h, w, d, v):
            block(color, p(x, r, h), lateral * (w / 2), radial * (d / 2), up * (v / 2))

        def belt(color, r, h, d, v):
            bar(color, 0, r, h, 2 * (r + d / 2) * tan(step / 2), d, v)

        def brace(color, x, r, h, r2, h2, width):
            axis = p(x, r2, h2) - p(x, r, h)
            block(
                color,
                p(x, r, h) + axis * 0.5,
                lateral * width,
                axis * 0.5,
                lateral.cross(axis).normalized() * width,
            )

        belt("ivory", 29, 0.038, 0.095, 0.08)
        belt("ink", 30.4, 0.58, 0.19, 1.16)
        belt("mint" if sector % 3 else "gold", 30.28, 1.1, 0.08, 0.052)
        # Stencil POLO into the boundary fascia, oriented toward the pitch.
        for j, ch in enumerate("POLO"):
            x = (j - 1.5) * 0.56
            bar("ivory", x - 0.17, 30.28, 0.59, 0.075, 0.045, 0.56)
            if ch != "L":
                bar("ivory", x, 30.28, 0.85, 0.39, 0.045, 0.066)
            if ch != "P":
                bar("ivory", x, 30.28, 0.33, 0.39, 0.045, 0.066)
            if ch == "O":
                bar("ivory", x + 0.17, 30.28, 0.59, 0.075, 0.045, 0.56)
            if ch == "P":
                bar("ivory", x, 30.28, 0.59, 0.39, 0.045, 0.066)
                bar("ivory", x + 0.17, 30.28, 0.72, 0.075, 0.045, 0.28)

        for row in range(12):
            r = 31.6 + row * 0.86
            h = 1.04 + row * 0.53 + (1.8 if row >= 6 else 0)
            belt("stand" if row % 2 else "slate", r, h - 0.38, 0.89, 0.76)
            # Leave a camera section on the +X side for Unity's animated fans.
            if sector in range(10, 15) and row < 6:
                continue
            for i in range(8):
                if rng.random() < 0.09:
                    continue
                x = (i - 3.5) * (r * 0.0146) + rng.uniform(-0.055, 0.055)
                y = r - 0.12
                height = h + rng.uniform(0.52, 0.79)
                shirt = rng.choice(
                    ("ivory", "blue", "blue", "gold", "red", "mint", "stand", "ink")
                )
                # Distant seats only need a tapered torso and a head silhouette.
                add(
                    shirt,
                    [
                        p(x + dx, y, z)
                        for dx, z in [
                            (-0.17, h),
                            (0.17, h),
                            (0.2, height - 0.07),
                            (0.1, height),
                            (-0.1, height),
                            (-0.2, height - 0.07),
                        ]
                    ],
                    [(0, 1, 2, 3, 4, 5)],
                )
                add(
                    rng.choice(("skin", "tan", "umber")),
                    [
                        p(x + dx, y, height + z)
                        for dx, z in [
                            (-0.08, -0.01),
                            (0.08, -0.01),
                            (0.11, 0.14),
                            (0.06, 0.22),
                            (-0.06, 0.22),
                            (-0.11, 0.14),
                        ]
                    ],
                    [(0, 1, 2, 3, 4, 5)],
                )
        belt("ink", 36.3, 4.85, 1, 1.44)
        belt("glass", 35.76, 4.9, 0.06, 0.92)
        for x in (-1.7, 0, 1.7):
            bar("slate", x, 35.68, 4.9, 0.075, 0.12, 1.1)
        belt("ivory", 35.86, 5.5, 0.88, 0.19)
        belt("blue", 35.43, 5.19, 0.09, 0.26)
        # Segmented cantilever canopy and roof ribs.
        belt("ink", 41.5, 8.65, 0.28, 1.9)
        bar("steel", 0, 41.45, 11.12, 0.16, 0.24, 5.8)
        if sector % 12 not in (5, 6):
            block(
                "pearl",
                p(0, 37, 11.25),
                lateral * 2.79,
                radial * 4.7 - up * 0.65,
                up * 0.095,
            )
            # Exposed truss under each cantilever and a support from the upper deck.
            for dx in (-1.62, 1.62):
                brace("slate", dx, 32.38, 11.65, 41.4, 10.29, 0.068)
                brace("steel", dx, 35.45, 11.18, 41.42, 8.03, 0.078)
                brace("steel", dx, 38.8, 9.4, 38.8, 10.75, 0.043)
            bar("steel", 0, 37.3, 10.89, 5.3, 0.08, 0.15)
            bar("slate", 0, 39.88, 10.52, 5.4, 0.09, 0.16)
            brace("steel", 0, 32.3, 12.03, 41.4, 10.78, 0.064)
            brace("steel", 0, 33.8, 11.94, 41.4, 13.87, 0.043)
            bar("ivory", 0, 32.35, 11.89, 4.37, 0.21, 0.31)
            bar("ink", 0, 32.35, 11.65, 4.37, 0.21, 0.16)
            for k in range(6):
                bar("lamp", (k - 2.5) * 0.66, 32.16, 11.56, 0.39, 0.09, 0.092)
        else:
            bar("steel", 0, 40.4, 12.9, 0.23, 0.23, 8.5)
            bar("ink", 0, 40.4, 16.33, 4.85, 0.32, 2.25)
            for i in range(8):
                for j in range(4):
                    bar(
                        "lamp",
                        (i - 3.5) * 0.56,
                        40.18,
                        15.55 + j * 0.52,
                        0.46,
                        0.16,
                        0.4,
                    )

    for sector in range(sectors):
        build_section(sector)

    for tint, (verts, polys) in batches.items():
        data = bpy.data.meshes.new("Arena_" + tint)
        data.from_pydata(verts, [], polys)
        data.update()
        data.materials.append(materials[tint])
        obj = bpy.data.objects.new(data.name, data)
        bpy.context.scene.collection.objects.link(obj)
