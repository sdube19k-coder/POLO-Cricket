"""Encode Blender's two inspection views at half speed, without a pause at impact."""

from pathlib import Path

from PIL import Image

root = Path(__file__).resolve().parents[1] / "Review"
frames, durations = [], []
for f in range(32, 157):
    pair = Image.new("RGB", (704, 352))
    for x, view in enumerate(("Side", "Front")):
        with Image.open(root / f"frames/{view}{f:03d}.png") as source:
            pair.paste(source, (352 * x, 0))
    frames.append(pair)
    durations.append(40 if f % 3 == 0 else 30)
frames[0].save(
    root / "Drive.gif",
    save_all=True,
    append_images=frames[1:],
    duration=durations,
    loop=0,
)
delivery = [
    Image.open(path).convert("RGB")
    for path in sorted((root / "frames").glob("Release*.png"))
]
delivery[0].save(
    root / "Delivery.gif",
    save_all=True,
    append_images=delivery[1:],
    duration=40,
    loop=0,
)

# Full-speed context uses the same frames as the front and side detail views.
pitch = [
    Image.open(path).convert("RGB")
    for path in sorted((root / "frames").glob("Pitch*.png"))
]
pitch[0].save(
    root / "Pitch.gif",
    save_all=True,
    append_images=pitch[1:],
    duration=[30, 30, 40] * 28,
    loop=0,
)

# Keep the contact sheet in sync with the rendered take.
sheet = Image.new("RGB", (1056, 528))
for row, view in enumerate(("Release", "Front", "Side")):
    frames_to_show = (3, 23, 33, 39, 47, 67) if row == 0 else (32, 64, 74, 84, 98, 122)
    for col, frame in enumerate(frames_to_show):
        with Image.open(root / f"frames/{view}{frame:03d}.png") as pose:
            sheet.paste(pose.resize((176, 176)), (176 * col, 176 * row))
sheet.save(root / "Motion.jpg", quality=95)
