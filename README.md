# POLO CRICKET · offline batting prototype

[Master brief](AGENTS.md) · [Development status](STATUS.md) · [Blender speed preview](Review/QuickDrive.mp4) · [Side and front views](Review/Drive.gif)

## Play and review

Run [PoloCricket.exe](Unity/Builds/Windows/PoloCricket.exe) from its build folder. To move the game, extract the entire [Windows archive](Unity/Builds/PoloCricket-Windows.zip) and keep the data folder and libraries beside the executable. Builds are local artifacts excluded from Git.

To work in the editor, open the Unity folder with Unity 6000.3.31f1 after license activation. Run **POLO → Build match and review** and press Play in QuickOver. Select Quick match, Chase 12 or the three-over high-score challenge. Tap the play area, click, or press Space near the bounce. The first tap after release locks in the shot. Aim for the gold band to hit six. Wider timing errors score four, two or one. Missing a straight ball costs a wicket. Leaving a body ball or outside delivery scores a dot. Each over shuffles two straight drives, two cover drives and two pulls. The batter selects the stroke automatically, so only tap timing is required. Only challenge scores are saved locally.

Back pauses the match. Crowd and Replay stop the game clock and return to the same state. Back also works with Escape on desktop and system Back on Android using the legacy input manager. Select 30 or 60 FPS on the home screen.

## Build and test on Windows

Run the commands in PowerShell from this repository. Tools accept an editor path override. The build regenerates the scenes and the build settings list. Save any manual scene edits separately.

```powershell
./Tools/TestMatch.ps1
./Tools/CheckRuntime.ps1
./Tools/BuildUnity.ps1
./Tools/BuildUnity.ps1 -Windows
./Tools/TestPlayer.ps1 -Visible
./Tools/PackageWindows.ps1
./Tools/BuildUnity.ps1 -Android
./Tools/VerifyApk.ps1
```

The first two checks need Visual Studio Build Tools. CheckRuntime uses installed editor libraries and excludes the URP partial class, which requires package resolution. BuildUnity requires an active Unity license and the project closed in other editors. Android also requires matching Android Build Support, SDK, NDK and OpenJDK. The development APK output is Unity/Builds/PoloCricket-dev.apk. The provisional Android identifier is com.pologames.polocricket.dev. iOS signing and builds need macOS and Xcode.

| Module | Responsibility |
| --- | --- |
| Delivery | Shuffled line, length, pace, bounce and shot selection |
| QuickOver | Timing, score, wickets, target and replay snapshot |
| MatchSession | Match modes, navigation, pause and replay clocks |
| DriveFlight | Time-based trajectory after impact, bounce and roll |
| QuickMatch | Rig playback, input, camera and local settings |
| MatchHud | Safe-area layout and match controls |
| StandCrowd | Batched cheering supporters with shader-driven arm movement |
| Editor | Scene generation, URP configuration, FBX checks and development APK build |

The Blender clips are motion references. Art/variants.py bakes the cover and pull clips on the same skeleton. Unity verifies the blade position for each shot at frame 84. The score comes from timing. Dynamic collision detection, fielding and full stadium production remain future work. Refine the characters separately and preserve the clip markers and bone bindings.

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
| Art/kit.py | Rig-bound equipment, faces and jersey detailing |
| Art/arena.py | Tiered stadium, turf, floodlights and structural details |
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
