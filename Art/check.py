"""Run with Blender --python-exit-code 1. Check source poses and exported timing."""

import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from motion import END, HIT, RELEASE, V, flight, swing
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
        assert ball.z >= 0.036 - 0.00001
        assert (ball - flight(f)).length < 0.00001
    if f == HIT:
        grip, angle = swing(f)
        contact = grip + V((0, 0.025, -0.58))
        assert (ball - contact - V((0, 0.036, 0))).length < 0.00001
    for side in ("L", "R"):
        if f <= 50 or 78 <= f <= 124 or f >= 155 or side == "R":
            anchor = 78 if 78 <= f <= 124 else 1
            assert (
                midpoint(batter[side + "Shoe"])
                - midpoint(player(anchor, True)[side + "Shoe"])
            ).length < 0.00001
        a, b = batter["Handle"][:2]
        palm = midpoint(batter[side + "Glove"])
        assert abs((palm - a).length + (b - palm).length - (b - a).length) < 0.00001
print(
    "PASS: 168 source poses, release, bounce clearance, impact, planted feet and grip centres"
)
