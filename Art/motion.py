"""Metres, Z up, +Y down the wicket. All channels share one 60 Hz clock."""

from math import radians, sqrt

from curves import spline
from mathutils import Vector as V

RELEASE, BOUNCE, HIT, END = 39, 73, 84, 168


def ease(f, a, b):
    t = max(0, min(1, (f - a) / (b - a)))
    return t**3 * (10 - 15 * t + 6 * t * t)


def joint(a, b, pole, length):
    # Equal-length analytical two-link IK. Report unreachable goals separately.
    axis = (b - a).normalized()
    bend = (pole - axis * pole.dot(axis)).normalized()
    return (a + b) / 2 + bend * sqrt(max(0, length**2 - (a - b).length_squared / 4))


def swing_curve():
    # Delay wrist release until the front foot has settled.
    keys = [
        (1, 0.40, 0.12, 0.82, -12),
        (33, 0.40, 0.09, 0.88, -18),
        (60, 0.43, -0.12, 1.08, -97),
        (71, 0.44, -0.04, 1.10, -110),
        (79, 0.44, 0.32, 0.96, -68),
        (84, 0.44, 0.56, 0.84, 0),
        (89, 0.44, 0.77, 1.00, 63),
        (104, 0.27, 0.74, 1.54, 153),
        (115, 0.24, 0.66, 1.56, 149),
        (140, 0.40, 0.39, 1.06, 30),
        (162, 0.40, 0.12, 0.82, -12),
    ]
    return spline(keys)


_sample = swing_curve()
FPS, G, FLOOR = 60, 9.81, 0.048


def swing(f):
    x, y, z, angle = _sample(f)
    return V((x, y, z)), radians(angle)


def impact_speed(rate=1.0):
    """Normal impulse with finite effective bat mass and a moving sweet spot."""

    def sweet_spot(f):
        from math import sin

        grip, angle = swing(f)
        return grip.y + 0.58 * sin(angle)

    bat = (sweet_spot(HIT + 0.05) - sweet_spot(HIT - 0.05)) * FPS / 0.1 * rate
    incoming = -17 * FPS / (HIT - RELEASE)
    return incoming + (1 + 0.47) * (bat - incoming) / (1 + 0.156 / 1.18)


EXIT_SPEED = impact_speed()


def flight(f):
    if f < HIT:
        start, end, z0, z1 = (
            (RELEASE, BOUNCE, 2.25, FLOOR) if f < BOUNCE else (BOUNCE, HIT, FLOOR, 0.26)
        )
        t = (f - start) / FPS
        duration = (end - start) / FPS
        return V(
            (
                0.44,
                0.621 + (HIT - f) * 17 / 45,
                z0 + (z1 - z0) * t / duration + 0.5 * G * t * (duration - t),
            )
        )

    # A straight drive skims the turf. Solve each bounce time analytically
    # so a frame straddling impact never pushes the ball below ground.
    t = (f - HIT) / FPS
    height, rise, speed, distance = 0.26, -0.23, EXIT_SPEED, 0.0
    while True:
        landing = (rise + sqrt(rise**2 + 2 * G * (height - FLOOR))) / G
        if t <= landing:
            distance += speed * t
            height += rise * t - 0.5 * G * t * t
            break
        distance += speed * landing
        t -= landing
        rise = (G * landing - rise) * 0.53
        height = FLOOR
        speed *= 0.89
        if rise < 0.30:
            t = min(t, speed / 2.1)
            distance += speed * t - 1.05 * t * t
            break
    # A slight tangential deflection takes the drive past the non-striker wicket.
    return V((0.44 - 0.036 * distance, 0.621 + distance, height))
