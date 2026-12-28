"""Pose generators yield named bone endpoints and local cross sections."""

from math import cos, pi, radians, sin, sqrt

from motion import RELEASE, V, ease, flight, joint, swing


from strokes import axes
from curves import spline

# Angles are measured from vertical in the delivery plane. The bowling arm
# trails the front arm, then crosses the shoulder at release without a pause.
delivery_arc = spline([
    (1, -279), (10, -256), (18, -226), (25, -164), (32, -92),
    (36, -46), (39, -5.69), (43, 55), (50, 143), (59, 191),
    (75, 157), (95, 171), (168, 171),
])
guide_arm = spline([
    (1, -0.16, -0.47), (10, -0.43, -0.10), (20, -0.43, 0.36),
    (26, -0.28, 0.56), (32, -0.40, 0.23), (39, -0.23, -0.42),
    (48, 0.29, -0.44), (63, 0.14, -0.60), (90, -0.10, -0.58),
    (168, -0.10, -0.58),
])


def player(f, batting, shot=None):
    parts = {}

    def segment(name, a, b, width, color, shape="round"):
        parts[name] = (a, b, width, color, shape)

    if batting:
        step = ease(f, 46, 76) - ease(f, 124, 155)
        load = ease(f, 32, 65) - ease(f, 62, 87)
        turn = ease(f, 68, 100) - ease(f, 116, 156)
        # Pelvis initiates rotation before the shoulders. Compress into the
        # planted leg, then extend through the arc as the wrists release.
        shift = ease(f, 60, 92) - ease(f, 116, 151)
        push = ease(f, 77, 101) - ease(f, 110, 144)
        hips = V(
            (
                0.02 + 0.055 * step,
                0.24 * shift - 0.065 * load,
                0.92 - 0.115 * step + 0.047 * push - 0.025 * load,
            )
        )
        pelvis = radians(74 + 13 * load - 59 * (ease(f, 59, 89) - ease(f, 120, 155)))
        yaw = radians(74 + 21 * load - 67 * turn)
        lean = V((0.13, 0.15 * step - 0.045 * push, 0.47 - 0.05 * step + 0.04 * push))
        grip, angle = swing(f)
        shaft = V((0, sin(angle), -cos(angle)))
        if shot:
            shaft, _, grip = axes(f, shot)
            gather = ease(f, 46, 77) - ease(f, 115, 152)
            if shot == "Cover":
                hips.x += 0.077 * gather
                lean.x += 0.058 * gather
                yaw += radians(23 * turn)
            else:
                step *= 0.32
                hips.y -= 0.21 * gather
                hips.z += 0.048 * gather
                lean.y -= 0.11 * gather
                yaw -= radians(42 * (ease(f, 66, 94) - ease(f, 112, 148)))
                pelvis -= radians(22 * turn)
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

    else:
        # Front-foot contact precedes release. Each shoe remains planted
        # until its own swing phase, including the step through after release.
        approach = ease(f, 1, 14)
        drive = ease(f, 12, 35)
        follow = ease(f, 39, 67)
        lead = 19.04 - 1.86 * drive
        trail = 20.0 - 1.90 * approach - 1.83 * follow
        height = 0.083 + sqrt(0.87**2 - ((lead - trail) / 2) ** 2)
        load = sin(pi * drive)
        hips = V((0.61 + 0.048 * load, (lead + trail) / 2, height - 0.072 * load))
        yaw = radians(180 - 42 * load + 37 * sin(pi * follow))
        fold = ease(f, 39, 56) - 0.82 * ease(f, 57, 88)
        lean = V((0.053 * load - 0.10 * fold, -0.09 - 0.29 * fold, 0.49 - 0.13 * fold))
        arc = radians(delivery_arc(f)[0])
        guide_y, guide_z = guide_arm(f)
        ball = flight(max(f, RELEASE))

    chest = hips + lean
    right = V((cos(yaw), -sin(yaw), 0))
    shirt = "blue" if batting else "red"
    segment("Jersey", hips, chest, (0.21, 0.15), shirt)
    segment(
        "Waist", hips - V((0, 0, 0.09)), hips + V((0, 0, 0.09)), (0.18, 0.14), "ink"
    )
    head = chest + V((0.025 if batting else 0, 0.065 if batting else -0.08, 0.18))
    if batting:
        watch = ease(f, 45, 84) - ease(f, 86, 112)
        head += V((0.04, 0.052, -0.052)) * watch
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
        "ink",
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
            0.006,
            "ink",
        )
        if batting:
            ear = head + V((0.112 * s, 0, 0))
            segment(side + "Cover", ear + up * 0.048, ear - up * 0.07, 0.035, "ink")
            segment(
                side + "Guard",
                ear - up * 0.061,
                ear + face * 0.15 - up * 0.061,
                0.007,
                "ink",
                "box",
            )
        hip = (
            hips + (V((cos(pelvis), -sin(pelvis), 0)) if batting else right) * 0.095 * s
        )
        shoulder = chest + right * 0.163 * s
        if batting:
            shoulder.z += s * (0.033 * load - 0.055 * shift + 0.075 * push)
        if not batting and s > 0:
            shoulder.z += 0.23 * (ease(f, 25, 39) - ease(f, 39, 53))
        elif not batting:
            shoulder.z += 0.095 * load - 0.10 * fold
        if batting:
            lift = (
                sin(pi * (step / 0.32 if shot == "Pull" else step))
                if s < 0
                else (0.12 if shot == "Pull" else 0.53) * push
            )
            foot = V(
                (
                    0.07 if s < 0 else -0.05,
                    0.20 + 0.35 * step if s < 0 else -0.21,
                    0.083 + 0.09 * lift,
                )
            )
            toe = V((0.075, 0.14, 0)) if s < 0 else V((0.15, 0.03, 0))
            if s > 0:
                toe.z = -0.09 * lift
            if shot == "Cover" and s < 0:
                foot.x += 0.16 * step
            wrist = grip + shaft * 0.062 * s
            pole = V((-0.4, -s, -0.65))
        else:
            shift = drive if s < 0 else approach + follow
            lift = abs(sin(pi * shift))
            foot = V((0.61 - 0.15 * s, lead if s < 0 else trail,
                      0.083 + (0.33 if s < 0 else 0.26) * lift))
            toe = V((0.023 * s, -0.16, -0.089 * lift))
            if s > 0:
                # Keep the elbow soft during the gather and extend through release.
                length = 0.45 + 0.264 * ease(f, 9, 35) - 0.105 * ease(f, 48, 68)
                wrist = shoulder + V((-0.098 * load, -length*sin(arc), length*cos(arc)))
                wrist.x -= 0.007
                if f == RELEASE:
                    wrist = flight(RELEASE)
                if f < RELEASE:
                    ball = wrist
                pole = V((-1, 0.14, -0.12))
            else:
                wrist = shoulder + V((0.13 + 0.066 * load, guide_y, guide_z))
                pole = V((1, 0.35, -0.35))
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
            wrist - (shaft if batting else up) * 0.072,
            wrist + (shaft if batting else up) * 0.072,
            0.061 if batting else 0.047,
            "ivory" if batting else "skin",
        )
    if not batting:
        segment("Ball", ball - up * 0.036, ball + up * 0.036, 0.036, "ball")
    return parts
