# POLO CRICKET · straight-drive study

[Master brief](AGENTS.md) · [60 fps film](Review/Drive60.mp4) · [Full delivery](Review/Pitch.gif) · [Batting](Review/Drive.gif) · [Bowling](Review/Delivery.gif) · [Motion sheet](Review/Motion.jpg)

[Quick pace preview](Review/QuickDrive.mp4) shows a Blender timing reference. The Unity prototype adds a six-ball over using the same original drive. Open POLO → Build match and review, then press Play in QuickOver. Use a tap, mouse click or Space near the bounce. Misses count as wickets. The over continues for six deliveries. Back pauses and New over restarts.

QuickOver.cs owns timing and scoring. QuickMatch.cs samples the two clocks and displays the match. The 1.3x speed and timing bands are initial tuning choices. Run ./Tools/TestMatch.ps1 for standalone C# tests. The score is timing-based, with no live fielding simulation. The first pass uses two instances of the rig with separate visible meshes. Profile and split these before shipping. Refine the characters separately and preserve the clip markers and bone bindings.

## Reproduce the Blender study

Open Art/Drive.blend in Blender 5.2.2. Frame 84 is the contact pose. Use the Front, Side and Release cameras and play frames 1–168 at 60 fps. The Pitch GIF runs at normal speed. The batting GIF samples every frame at half speed. The bowling GIF plays at 25 fps. The MP4 uses all 168 frames at the native 60 fps.

From the repository root in PowerShell, run the following. The full build replaces generated Blender, FBX and preview files. Keep edits in the source scripts or save manual art separately.

```powershell
./Tools/Rebuild.ps1 -CheckOnly
./Tools/Rebuild.ps1
```

The script accepts -Blender with a different executable path. Preview encoding needs Python and Pillow. Blender provides mathutils and bpy.

| Source | Responsibility |
| --- | --- |
| Art/motion.py | Clamped cubic swing curves, two-link joint solve, impact and ground motion |
| Art/poses.py | Anatomical endpoints, hand constraints, foot plants and equipment |
| Art/uniform.py | Tapered mesh profiles |
| Art/build.py | Mesh skinning, skeletal bake, stadium, cameras, FBX and renders |
| Art/check.py | Source pose invariants at every sampled frame |
| Art/roundtrip.py | Reimport and inspect deformed FBX geometry |
| Unity/Assets/Editor/ReviewBuilder.cs | Import one synchronized take, set URP, create scene and controller |
| Unity/Assets/DriveReview.cs | Pause, view, speed and impact inspection |

## Unity review procedure

Target Unity 6000.3.31f1 LTS with Android Build Support, its matching SDK/NDK and OpenJDK. Open the Unity subfolder after activating an appropriate license. Allow package resolution, then run **POLO → Build match and review** and enter Play. The tool writes Assets/Generated and sets the build scene list to the match followed by the review scene. Use a clean working tree before regenerating. Commit Unity-generated .meta and lock files after first successful import.

Check that the characters are upright, both skeletons animate together, the ball touches the front face at Contact, and the kits use URP shaders. Inspect all views at quarter speed. Back / Pause and Android Escape toggle playback. This first viewer uses the legacy input API, so select Input Manager or Both if needed. Test on devices before drawing performance conclusions. iOS uses the same assets and scripts and needs a Mac and Xcode for build and signing.

## Animation review criteria

The delivery leaves the hand at frame 39, bounces at 73 and reaches the blade at 84. Coordinates are metres with Blender Z up. The normal exit speed uses bat velocity, incoming speed and a simplified restitution model. Vertical and lateral launch components are tuned for this one shot. Ground motion uses gravity, diminishing bounces and rolling resistance. Impact timing remains authored and baked into the FBX. Test at fractional frames for hand drift and mesh intersections in Unity. The loop resets the outgoing ball to the bowler.

The independent rigid bone sections and mitts are for blocking. Refine shoulder and wrist articulation, finger grip, torso deformation, gaze, bowler gather and follow-through. Check silhouette and balance with an animator or cricket coach before treating this as final. Animation Rigging and Cinemachine are listed for subsequent integration. Current playback uses baked poses and direct cameras. No further shots before approval.

See [development notes](STATUS.md) for the machine audit, test results and outstanding work.
