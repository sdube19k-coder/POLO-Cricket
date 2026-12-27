"""Pose generators yield named bone endpoints and local cross sections."""

from math import cos, pi, radians, sin, sqrt

from motion import RELEASE, V, ease, flight, joint, swing


def player(f, batting):
    parts = {}

    def segment(name, a, b, width, color, shape="round"):
        parts[name] = (a, b, width, color, shape)

    if batting:
        step = ease(f, 50, 78) - ease(f, 124, 155)
        load = ease(f, 32, 65) - ease(f, 68, 88)
        turn = ease(f, 70, 96) - ease(f, 116, 156)
        hips = V((0.02 + 0.055 * step, 0.19 * step - 0.05 * load, 0.92 - 0.09 * step))
        yaw = radians(74 + 21 * load - 67 * turn)
        lean = V((0.13, 0.13 * step, 0.47 - 0.05 * step))
        grip, angle = swing(f)
        shaft = V((0, sin(angle), -cos(angle)))
        segment("Handle", grip - shaft * 0.16, grip + shaft * 0.16, 0.021, "ink")
        segment(
            "Blade",
            grip + shaft * 0.14,
            grip + shaft * 0.72,
            (0.055, 0.025),
            "ash",
            "box",
        )
        segment(
            "Decal",
            grip + shaft * 0.18,
            grip + shaft * 0.34,
            (0.039, 0.026),
            "mint",
            "box",
        )
        ball = flight(f)
    else:
        # Short delivery stride with planted lead foot and trailing leg recovery.
        drive = ease(f, 7, 35)
        follow = ease(f, 39, 71)
        lead = 19.04 - 1.86 * drive
        trail = 18.10 - 1.83 * follow
        height = 0.083 + sqrt(0.87**2 - ((lead - trail) / 2) ** 2)
        hips = V((0.61, (lead + trail) / 2, height))
        yaw = radians(180 - 36 * sin(pi * drive) + 42 * follow)
        lean = V((0, -0.09 - 0.28 * follow, 0.49 - 0.18 * follow))
        arc = radians(-185 + 370 * ease(f, 22, 56))
        hand = V(
            (
                0.44,
                hips.y + lean.y + 0.70 * sin(-arc),
                hips.z + lean.z + 0.70 * cos(arc),
            )
        )
        hand += V((0, 0.071, 0.214)) * (ease(f, 28, 39) - ease(f, 39, 52))
        if f == RELEASE:
            hand = flight(RELEASE)
        ball = hand if f <= RELEASE else flight(f)

    chest = hips + lean
    right = V((cos(yaw), -sin(yaw), 0))
    shirt = "blue" if batting else "red"
    segment("Jersey", hips, chest, (0.21, 0.15), shirt)
    segment(
        "Waist", hips - V((0, 0, 0.09)), hips + V((0, 0, 0.09)), (0.18, 0.14), "ink"
    )
    head = chest + V((0.025 if batting else 0, 0.065 if batting else -0.08, 0.18))
    face = V((0, 1 if batting else -1, 0))
    up = V((0, 0, 1))
    segment("Neck", chest, head, 0.078, "skin")
    segment("Face", head - up * 0.135, head + up * 0.135, 0.11, "skin")
    segment("Cap", head, head + up * 0.16, 0.133, "ink")
    segment(
        "Peak",
        head + up * 0.056,
        head + up * 0.056 + face * 0.19,
        (0.11, 0.014),
        "ink",
        "box",
    )
    segment(
        "Nose", head + face * 0.095, head + face * 0.125 - up * 0.028, 0.021, "skin"
    )
    segment(
        "Collar",
        chest - up * 0.018,
        chest + up * 0.055,
        0.105,
        "mint" if batting else "ivory",
    )
    if batting:
        for bar in range(2):
            mid = head + face * 0.147 - up * (0.025 + 0.045 * bar)
            segment(
                "Grid" + str(bar),
                mid - V((0.112, 0, 0)),
                mid + V((0.112, 0, 0)),
                0.006,
                "ink",
                "box",
            )
    for s, side in [(-1, "L"), (1, "R")]:
        segment(
            side + "Eye",
            head + face * 0.099 + V((s * 0.043, 0, 0.01)),
            head + face * 0.099 + V((s * 0.043, 0, 0.031)),
            0.012,
            "ink",
        )
        if batting:
            ear = head + V((0.112 * s, 0, 0))
            segment(side + "Cover", ear + up * 0.048, ear - up * 0.07, 0.035, "ink")
            segment(
                side + "Guard",
                ear - up * 0.066,
                ear + face * 0.15 - up * 0.066,
                0.007,
                "ink",
                "box",
            )
        hip = hips + right * 0.095 * s
        shoulder = chest + right * 0.163 * s
        if not batting and s > 0:
            shoulder.z += 0.23 * (ease(f, 29, 39) - ease(f, 39, 50))
        if batting:
            lift = sin(pi * step) if s < 0 else 0
            foot = V(
                (
                    0.07 if s < 0 else -0.05,
                    0.20 + 0.35 * step if s < 0 else -0.21,
                    0.083 + 0.09 * lift,
                )
            )
            toe = V((0.075, 0.14, 0)) if s < 0 else V((0.15, 0.03, 0))
            wrist = grip + shaft * 0.062 * s
            pole = V((-0.4, -s, -0.65))
        else:
            shift = ease(f, 7, 35) if s < 0 else ease(f, 39, 71)
            foot = V(
                (
                    0.61 - 0.15 * s,
                    lead if s < 0 else trail,
                    0.083 + 0.24 * sin(pi * shift),
                )
            )
            toe = face * 0.16
            wrist = (
                hand
                if s > 0
                else shoulder + V((0.18, -0.32, 0.56 - 1.09 * ease(f, 18, 42)))
            )
            pole = V((s, 0.4, -1))
            if s > 0 and f != RELEASE:
                delta = hand - shoulder
                wrist = hand = shoulder + delta.normalized() * min(0.719, delta.length)
                if f < RELEASE:
                    ball = hand
        knee = joint(hip, foot, toe + V((0, 0, 0.04)), 0.455)
        elbow = joint(shoulder, wrist, pole, 0.36)
        segment(side + "Thigh", hip, knee, 0.104, "ink")
        segment(side + "Shin", knee, foot, 0.078, "ink")
        segment(
            side + "Shoe", foot - toe * 0.42, foot + toe, (0.069, 0.06), "ivory", "box"
        )
        sole = foot - up * 0.052
        segment(
            side + "Sole", sole - toe * 0.42, sole + toe, (0.07, 0.018), shirt, "box"
        )
        if batting:
            segment(
                side + "Pad",
                foot + toe * 0.46,
                knee + toe * 0.46,
                (0.091, 0.055),
                "ivory",
                "box",
            )
            for rib in range(-2, 3):
                offset = toe * 0.80 + V((-toe.y, toe.x, 0)) * 0.19 * rib
                segment(
                    side + "Rib" + str(rib),
                    foot + offset,
                    knee + offset,
                    0.018,
                    "ivory",
                )
        segment(side + "Sleeve", shoulder, elbow, 0.078, shirt)
        segment(
            side + "Trim",
            shoulder.lerp(elbow, 0.57),
            shoulder.lerp(elbow, 0.66),
            0.078,
            "mint" if batting else "ivory",
        )
        segment(side + "Arm", elbow, wrist, 0.057, "skin")
        segment(
            side + "Glove",
            wrist - up * 0.072,
            wrist + up * 0.072,
            0.066,
            "ivory" if batting else "skin",
        )
    if not batting:
        segment("Ball", ball - up * 0.036, ball + up * 0.036, 0.036, "ball")
    return parts
