"""Run with Blender --python-exit-code 1. Check source poses and exported timing."""

import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from motion import END, FLOOR, HIT, RELEASE, V, flight, impact_speed, swing
from poses import player


def midpoint(part):
    return (part[0] + part[1]) / 2


for f in range(1, END + 1):
    batter = player(f, True)
    bowler = player(f, False)
    for pose in (batter, bowler):
        for side in ("L", "R"):
            for limb, expected in [
                ("Sleeve", 0.36),
                ("Arm", 0.36),
                ("Thigh", 0.455),
                ("Shin", 0.455),
            ]:
                a, b = pose[side + limb][:2]
                assert abs((a - b).length - expected) < 0.001, (
                    f,
                    side,
                    limb,
                    (a - b).length,
                )
    ball = midpoint(bowler["Ball"])
    if f <= RELEASE:
        assert (ball - midpoint(bowler["RGlove"])).length < 0.00001
    if f >= RELEASE:
        assert ball.z >= FLOOR - 0.00001
        assert (ball - flight(f)).length < 0.00001
    if f == HIT:
        grip, angle = swing(f)
        contact = grip + V((0, 0.025, -0.58))
        assert (ball - contact - V((0, 0.036, 0))).length < 0.00001
    for side in ("L", "R"):
        if f <= 46 or 76 <= f <= 124 or f >= 155 or side == "R":
            anchor = 76 if 76 <= f <= 124 else 1
            assert (
                batter[side + "Shoe"][1] - player(anchor, True)[side + "Shoe"][1]
            ).length < 0.00001
        a, b = batter["Handle"][:2]
        palm = midpoint(batter[side + "Glove"])
        assert abs((palm - a).length + (b - palm).length - (b - a).length) < 0.00001
print(
    "PASS: 168 source poses, release, bounce clearance, impact, planted feet and grip centres"
)


# Inspect the flight at 480 Hz, including the transition to rolling.
assert impact_speed(0.8) < impact_speed() < impact_speed(1.2)
for sample in range(HIT * 8, END * 8 + 1):
    point = flight(sample / 8)
    assert point.z >= FLOOR - 0.00001
    if 16 < point.y < 17.5:
        assert point.x < 0.25, "Drive clips the bowler"
    if abs(point.y - 21.07) < 0.1:
        assert abs(point.x - 0.44) > 0.17, "Drive clips far wicket"
assert flight(END).z < FLOOR + 0.00001
print(f"PASS: grounded drive, exit speed {impact_speed():.2f} m/s")
