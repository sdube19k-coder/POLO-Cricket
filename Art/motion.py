"""Metres, Z up, +Y down the wicket. All channels share one 60 Hz clock."""

import itertools
from math import radians, sqrt

from mathutils import Vector as V

RELEASE, BOUNCE, HIT, END = 39, 73, 84, 168


def ease(f, a, b):
    t = max(0, min(1, (f - a) / (b - a)))
    return t * t * (3 - 2 * t)


def joint(a, b, pole, length):
    # Equal-length analytical two-link IK. Report unreachable goals separately.
    axis = (b - a).normalized()
    bend = (pole - axis * pole.dot(axis)).normalized()
    return (a + b) / 2 + bend * sqrt(max(0, length**2 - (a - b).length_squared / 4))


def swing(f):
    # Cubic Hermite tangents keep angular velocity continuous across impact.
    keys = [
        (1, 0.40, 0.12, 0.82, -12),
        (33, 0.41, 0.09, 0.86, -18),
        (60, 0.43, -0.12, 1.08, -97),
        (71, 0.44, -0.04, 1.10, -110),
        (79, 0.44, 0.30, 0.96, -60),
        (84, 0.44, 0.56, 0.84, 0),
        (89, 0.44, 0.79, 1.04, 59),
        (104, 0.27, 0.74, 1.54, 153),
        (115, 0.19, 0.66, 1.56, 158),
        (140, 0.40, 0.39, 1.06, 30),
        (162, 0.40, 0.12, 0.82, -12),
    ]
    for i, (a, b) in enumerate(itertools.pairwise(keys)):
        if f > b[0]:
            continue
        p, q = keys[max(i - 1, 0)], keys[min(i + 2, len(keys) - 1)]
        dt = b[0] - a[0]
        t = (f - a[0]) / dt

        values = []
        for k in range(1, 5):
            m = (b[k] - p[k]) / (b[0] - p[0]) if i else 0
            n = (q[k] - a[k]) / (q[0] - a[0]) if b != keys[-1] else 0
            values.append(
                a[k]
                + (b[k] - a[k]) * t * t * (3 - 2 * t)
                + dt * t * (1 - t) * ((1 - t) * m - t * n)
            )

        return V(values[:3]), radians(values[3])
    return swing(1)


def flight(f):
    # Ball centre at contact = blade centre + half thickness + ball radius.
    if f >= HIT:
        t = (f - HIT) / 60
        return V((0.44 + 1.6 * t, 0.621 + 26 * t, 0.26 + 7.5 * t - 4.905 * t * t))
    start, end, z0, z1 = (
        (RELEASE, BOUNCE, 2.25, 0.036) if f < BOUNCE else (BOUNCE, HIT, 0.036, 0.26)
    )
    t = (f - start) / 60
    duration = (end - start) / 60
    return V(
        (
            0.44,
            0.621 + (HIT - f) * 17 / 45,
            z0 + (z1 - z0) * t / duration + 4.905 * t * (duration - t),
        )
    )
