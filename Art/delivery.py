"""Render a continuous perspective view to inspect the whole delivery in context."""

import sys
from pathlib import Path

import bpy
from mathutils import Vector

root = Path(__file__).resolve().parents[1]
bpy.ops.wm.open_mainfile(filepath=str(root / "Art/Drive.blend"))
scene = bpy.context.scene
scene.render.resolution_x = 720
scene.render.resolution_y = 404
scene.display.render_aa = "FXAA"
bpy.ops.object.camera_add(location=(2.45, -4.8, 1.95))
camera = bpy.context.object
camera.data.lens = 40
camera.rotation_euler = (
    (Vector((0.22, 0.5, 1.12)) - camera.location).to_track_quat("-Z", "Y").to_euler()
)
scene.camera = camera
quick = "--quick" in sys.argv
for frame in [] if quick else range(2, 169, 2):
    scene.frame_set(frame)
    scene.render.filepath = str(root / f"Review/frames/Pitch{frame:03d}.png")
    bpy.ops.render.render(write_still=True)

# Native 60 fps review without GIF frame quantization.
scene.render.resolution_x = 1280
scene.render.resolution_y = 720
scene.render.image_settings.media_type = "VIDEO"
scene.render.image_settings.file_format = "FFMPEG"
scene.render.ffmpeg.format = "MPEG4"
scene.render.ffmpeg.codec = "H264"
scene.render.ffmpeg.constant_rate_factor = "HIGH"
if quick:
    # A successful drive at the 1.30x prototype pace. Preserve the original study.
    scene.render.frame_map_old = 130
    scene.render.frame_map_new = 100
    scene.frame_end = 118
scene.render.filepath = str(
    root / "Review" / ("QuickDrive.mp4" if quick else "Drive60.mp4")
)
bpy.ops.render.render(animation=True)
