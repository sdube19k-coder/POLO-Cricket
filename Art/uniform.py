"""Cross sections along local bone Y. Extra rings round off the cuffs."""

from math import cos, sin, tau

import bpy

PROFILES = {
    "Jersey": [
        (-0.04, 0.60),
        (0.02, 0.8),
        (0.28, 0.77),
        (0.72, 1),
        (0.93, 1.03),
        (1, 0.87),
        (1.07, 0.45),
    ],
    "Sleeve": [
        (-0.16, 0.4),
        (-0.09, 0.87),
        (0.08, 1.1),
        (0.28, 1),
        (0.9, 0.82),
        (1, 0.74),
        (1.1, 0.35),
    ],
    "Arm": [(-0.1, 0.32), (0, 1), (0.22, 1.08), (0.85, 0.72), (1, 0.69), (1.09, 0.35)],
    "Thigh": [
        (-0.15, 0.36),
        (-0.06, 0.92),
        (0.18, 1),
        (0.47, 0.94),
        (0.95, 0.74),
        (1.1, 0.49),
    ],
    "Shin": [
        (-0.11, 0.52),
        (0, 0.98),
        (0.23, 1),
        (0.79, 0.72),
        (1, 0.68),
        (1.08, 0.36),
    ],
    "Cap": [
        (-0.07, 0.94),
        (0.12, 1),
        (0.42, 0.94),
        (0.78, 0.71),
        (0.96, 0.4),
        (1, 0.15),
    ],
}


def tailored(name, radius, profile, material):
    segments = 16
    vertices, faces = [], []
    for y, scale in PROFILES[profile]:
        for i in range(segments):
            a = tau * i / segments
            vertices.append(
                (radius[0] * scale * cos(a), y - 0.5, radius[1] * scale * sin(a))
            )
    for j in range(len(PROFILES[profile]) - 1):
        for i in range(segments):
            a = j * segments + i
            b = j * segments + (i + 1) % segments
            faces.append((a, a + segments, b + segments, b))
    faces.append(tuple(range(segments)))
    faces.append(tuple(reversed(range(len(vertices) - segments, len(vertices)))))
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(vertices, [], faces)
    mesh.update()
    mesh.materials.append(material)
    for polygon in mesh.polygons:
        polygon.use_smooth = True
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj
