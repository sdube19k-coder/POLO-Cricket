"""Clamped cubic interpolation with continuous velocity and acceleration."""

import itertools
from bisect import bisect_right


def spline(keys):
    times = [row[0] for row in keys]
    spans = [b - a for a, b in itertools.pairwise(times)]

    def slopes(values):
        # Solve the tridiagonal system for interior tangents. Rest at both ends.
        tangent = [0.0] * len(times)
        upper = tangent.copy()
        for i in range(1, len(times) - 1):
            left, right = spans[i - 1 : i + 1]
            rhs = 3 * (
                right * (values[i] - values[i - 1]) / left
                + left * (values[i + 1] - values[i]) / right
            )
            pivot = 2 * (left + right) - right * upper[i - 1]
            upper[i] = left / pivot
            tangent[i] = (rhs - right * tangent[i - 1]) / pivot
        for i in reversed(range(1, len(times) - 1)):
            tangent[i] -= upper[i] * tangent[i + 1]
        return tangent

    channels = [(v, slopes(v)) for v in list(zip(*keys))[1:]]

    def sample(frame):
        frame = min(times[-1], max(times[0], frame))
        i = min(len(spans) - 1, bisect_right(times, frame) - 1)
        dt = spans[i]
        t = (frame - times[i]) / dt
        return [
            v[i]
            + (v[i + 1] - v[i]) * t * t * (3 - 2 * t)
            + dt * t * (1 - t) * ((1 - t) * m[i] - t * m[i + 1])
            for v, m in channels
        ]

    return sample
