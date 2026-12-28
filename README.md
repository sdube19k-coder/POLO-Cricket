# POLO Cricket

An offline batting game in Unity. Choose 1, 3, 5, 10 or 20 overs. Bat first for a high score or chase 12 runs per over. The separate three-over Challenge keeps a personal best.

![Five-second shot selection](Review/Player/Selection.png)

## How to play

Hold the phone in landscape with either edge up. Choose **Overs** before selecting **Bat first** or **Chase**. The first launch defaults to three overs, and future sessions remember your selection. An innings ends when you reach the target, use all the balls or lose ten wickets.

The opening shot tracks the bowler before the batting view takes over ahead of release. A four or six cuts to the cheering stands. Tap **Crowd** during play for a longer moving view and **Back** to resume the same delivery.

1. **Choose a stroke.** Every delivery takes five seconds from the start of the run-up to bat contact. Pick Straight drive, Cover drive or Pull shot on the right, or use keys 1, 2 or 3. The recommended stroke matches the delivery. Choose it and the batter swings automatically for a controlled shot. You can switch until you commit a timing tap.
2. **Add power if you want.** After release, tap the field, click or press Space in the gold zone for a six. The marker returns through gold once if you wait. A timing tap locks the swing. If you skip the shot buttons, a timing tap uses the recommended stroke. Leaving both controls alone lets the ball through. At contact the camera follows the play.
3. **Read the field.** A less precise shot can go for four or stay in play. The first run starts automatically and takes 2.5 seconds once the batters set off. The return sprint takes 2.8 seconds. When **Tap for two** appears, tap again to turn back. A deep fielder gives you more time. Against a close fielder, keep the single.
4. **Beat the throw.** A late return to the crease loses a wicket. The completed first run still counts. An early mistimed shot can carry to a diving fielder. A late edge can go to the keeper. Watch for **Dropped!** when a fielder only gets fingertips to the ball. Cover can still pick it up and throw down the stumps.
5. **Review the play.** Pause with the top-right button or Escape. Replay and Crowd freeze the live match clock. Choose 30 or 60 FPS on the home screen. Only challenge best scores are saved locally.

## Reading the field and score

The captain reviews completed shots before each delivery. Recent boundaries carry more weight than older singles. The inset shows the opening field, with a gold ring around the defender covering the strongest scoring direction. Watch the ring move in to stop singles, spread out to protect the boundary or attack after a wicket. Positions settle before release, so shots can find different gaps as the innings develops.

The lower strip shows Azure batting against Ember, runs and wickets, overs, current run rate (CRR) and the last six balls of the current over. During a chase, it adds the runs needed, balls remaining and required rate (RRR). The star on the live strip marks the striker. Batter figures show runs (balls), and the current bowler’s figures show wickets–runs (overs). A run-out counts as a team wicket only.

Turesh Maina and Vikas Mogli open against Jassi Bhumra. A single changes the strike. At the end of an over the batters change ends again and a new bowler takes over. A single on ball six therefore keeps the same batter on strike. Wickets bring in the next available batter.

Choose **Full scorecard** from pause or the result screen to see each batter’s boundaries and strike rate, plus each bowler’s dot balls and economy. The scorecard marks unbeaten batters with a star.

| Match length | Bowling approach |
| --- | --- |
| ![Overs selector](Review/Player/Home.png) | ![Bowler run-up](Review/Player/Bowler.png) |
| **Shot selection** | **Late overs** |
| ![Recommended shot](Review/Player/Selection.png) | ![Late over field](Review/Player/DeepField.png) |
| **Boundary reaction** | **Crowd camera** |
| ![Supporters after a six](Review/Player/Celebration.png) | ![Moving crowd view](Review/Player/Stands.png) |
| **Opening field** | **Chase after a cover drive** |
| ![Opening positions](Review/Player/Batting.png) | ![Protecting the single](Review/Player/Chase.png) |
| **Second timing pass** | **Individual figures** |
| ![Cyan return marker](Review/Player/Return.png) | ![Full innings scorecard](Review/Player/Scorecard.png) |
| **Running between wickets** | **Return to the keeper** |
| ![Running two](Review/Player/Running.png) | ![Run-out](Review/Player/RunOut.png) |
| **Diving catch** | **Caught behind** |
| ![Fielder diving](Review/Player/Dive.png) | ![Keeper catch](Review/Player/Keeper.png) |
| **Dropped chance** | **Covering player** |
| ![Dropped catch](Review/Player/Drop.png) | ![Chase after a deflection](Review/Player/Recovery.png) |
| **In flight** | **Landing** |
| ![Diving before contact](Review/Player/Takeoff.png) | ![Sliding after contact](Review/Player/Landing.png) |
| **Boundary** | **Scorecard** |
| ![Six](Review/Player/Six.png) | ![Fielding test scorecard](Review/Player/FieldResult.png) |

## Open the project

Open the **Unity** directory with Unity 6000.3.31f1 LTS. Choose **POLO → Build match and review**, open the generated QuickOver scene and press Play. Art sources, FBX models, scenes and screenshots are tracked. Build outputs stay local under `Unity/Builds`. Extract the complete Windows ZIP before launching `Windows/PoloCricket.exe` from the build folder or the executable at the root of the extracted archive.

[Project brief](AGENTS.md) · [Development notes](STATUS.md) · [Blender preview](Review/QuickDrive.mp4)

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
| Scorebook | Fictional lineups, strike changes, individual figures and batting order |
| QuickOver | Timing, score, wickets, target and replay snapshot |
| MatchSession | Match modes, navigation, pause and replay clocks |
| FieldSetting | Weighted shot history, match pressure and opening positions for each delivery |
| FieldPlay | Ball flight, bounce, interception, drops, recovery and boundary decisions |
| DriveFlight | Missed deliveries and reference trajectories |
| QuickMatch | Rig playback, input, camera and local settings |
| MatchHud | Safe-area layout and match controls |
| FieldTeam | Shared mesh for the fielders, wicketkeeper and runners, plus pickups and returns |
| StandCrowd | Batched cheering supporters with shader-driven arm movement |
| Editor | Scene generation, URP configuration, FBX checks and development APK build |

The Blender clips are motion references. Art/variants.py bakes the cover and pull clips on the same skeleton. Unity verifies the blade position for each shot at frame 84. The shot sets the launch direction and velocity. FieldPlay integrates gravity, bounce and turf friction at 100 Hz and checks each player’s reaction delay, acceleration, sprint speed and reach against the ball. A marginal touch can deflect the ball. Cover then reacts from its position at the touch. Crossing the rope before the first bounce scores six. A grounded boundary scores four. The same simulation drives the live view and replay.

The keeper stays behind the stumps while the nine outfielders adjust automatically. Each replay retains its own field. The game uses reach checks and procedural animation for catches. Return throws use a compressed clock to keep overs short.

## Refresh the gallery

After changing the game, rebuild Windows and run `./Tools/TestPlayer.ps1 -Visible`. Two scripted matches refresh the PNGs in [Review/Player](Review/Player). The check fails on missing, stale or blank captures. Inspect the frames, update the controls and feature notes above, and commit the new images alongside the code. GitHub renders the tracked images directly.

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

In the original Blender study, the delivery leaves the hand at frame 39, bounces at 73 and reaches the blade at 84. Coordinates are metres with Blender Z up. The normal exit speed uses bat velocity, incoming speed and a simplified restitution model. Vertical and lateral launch components are tuned for this one shot. Ground motion uses gravity, diminishing bounces and rolling resistance. Impact timing remains authored and baked into the FBX. Test at fractional frames for hand drift and mesh intersections in Unity. The loop resets the outgoing ball to the bowler.

The independent rigid bone sections and mitts are for blocking. Refine shoulder and wrist articulation, finger grip, torso deformation, gaze, bowler gather and follow-through. Check silhouette and balance with an animator or cricket coach before treating this as final. Animation Rigging and Cinemachine are listed for subsequent integration. Current playback uses baked poses and direct cameras. No further shots before approval.

See [development notes](STATUS.md) for the machine audit, test results and outstanding work.
