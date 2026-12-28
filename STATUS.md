# Development handoff

## Phase 0 · Windows audit

E is a 512 GB EVM SSD with about 303 GiB available at audit. C had about 16 GiB available. Keep the editor, project and large downloads on E. Intel i7-12700 and AMD Radeon RX 9070 detected. Driver 32.0.32031.5009. Blender Cycles lists the card under HIP. Workbench previews do not establish HIP render stability or mobile performance.

Reused Blender 5.2.2 LTS, Git 2.55, Python 3.12, VS Code and existing Android tools. Installed Unity Hub 4.0.4, Unity CLI 1.4.0 and the VS Code Microsoft C# extension. Visual Studio Build Tools present. Local Ruff is outside the repo under E:\POLO\Formatting. Android platform folders and Java 21 already exist. Their compatibility with Unity is unverified.

## Phase 1 · Evidence and decisions

- Created original fictional blue and orange kits. All geometry, rig poses and ball path originate in Art. No external mocap, music, trademarks on clothing or third-party character assets were imported. This is the prototype asset manifest. Commercial clearance remains open.
- Authored 168 frames at 60 Hz. Reduced bowler stride after detecting limb stretch. Source tests now check limb lengths within 1 mm, feet, glove centres, release, clearance and impact.
- Reimported Drive.fbx with zero frame offset. Evaluated mesh bounds put the blade front and near ball surface at Y = 0.585 m on frame 84. Verified the grip midpoint across 168 frames and ball centre at release. No continuous collision or clipping guarantee.
- Inspected Blender renders from multiple angles. Limited glove geometry, rigid shoulders, foot roll and follow-through still need work. The headless sandbox denied Blender user cache and thumbnail writes. Project and review files were saved.
- Python lint passed with E402 excluded for Blender script path bootstrapping. Unity package resolution, C# compilation, runtime import, lighting, cameras, navigation and target-device checks remain pending. No FPS or production-quality claim.
- Next gate is an activated editor, actual Unity playback and frame review. Retain one shot until approval. The brief in AGENTS.md governs future phases.

The Unity 6000.3.31f1 LTS installer on E passed the release checksum and Windows Authenticode signature check. Hub activation remains unverified. Android module license consent is pending.

## Motion revision 2

- Original timing changes use clamped splines, delayed wrist release, a planted lead foot, rear heel lift, independent hip and shoulder turns and bowler recovery.
- Ball speed along the shot comes from a one-dimensional collision model. Masses and restitution are tunable prototype assumptions. The pitch surface is 12 mm above the origin. Ground checks sample the ball at 480 Hz and include bowler and wicket clearance for this shot.
- The MP4 is the main full-speed reference. GIFs are for pose review. The runtime still plays a single fixed delivery. Live timing, off-centre hits, spin and dynamically detected collisions are future work.

## Quick over implementation

The owner approved the smoothness for gameplay prototyping, requested a faster pace, and reserved character refinement for later. One over, one drive and 1.3x speed are provisional design decisions. The standalone C# tests passed at 30, 60 and 120 simulated FPS, including timing thresholds, repeated deliveries and no input. The Unity editor installation was cancelled at Windows elevation. The scene generator and runtime integration remain uncompiled and unverified in Unity. Next verify input, camera, avatar bindings, ball clearance, timing on devices and pause behavior. The Blender speed preview is generated with Art/delivery.py -- --quick.

## Offline match checkpoint

Unity 6000.3.31f1 is installed under E:\POLO\Editor. The earlier installer cancellation was resolved. Unity found no active Editor license in two batch attempts. No APK or Unity playback has been verified. Android module consent and installation remain pending.

Seven runtime scripts compile with warnings as errors against the installed .NET and Unity assemblies. Editor API compilation also passes excluding MobileRendering.cs, which needs resolved URP assemblies. Standalone simulation tests cover 30/60/120 Hz, scoring boundaries, no input, pause, replay isolation, crowd return, chase, 10 wickets, 18 balls and post-contact travel. Run Tools/BuildUnity.ps1 after activation to check FBX import, rig scale, scene references and impact clearance. Check actual input, camera, crowd and performance on a device.

Current tuning uses a 12-run chase, a three-over challenge, local best score and pace variation. These are adjustable prototype choices. The original character assets are unchanged. The crowd is a single low-detail section with grouped motion. Automated mobile signing, store releases and online services are outside this checkpoint.

## Playable Windows checkpoint

The license is now active. Unity imported the packages, compiled the URP setup and generated QuickOver and Drive. Frame 84 validation measured a 0.036 m gap from ball centre to blade face. Scene verification uses the bone bind pose so imported scale is applied once. The editor maps the named kit colours explicitly because FBX materials imported as grey.

The standalone Windows game and portable ZIP are under Unity/Builds. The visible smoke test drives a six-ball innings at 60 simulated ticks per second. One visible test scored 16/2 instead of 20/1. The repeat produced the expected 20/1 and all five scene captures passed the image checks. Input stays enabled during this test, so leave the window untouched. The earlier discrepancy was not conclusively attributed. Hidden windows produced black images on this PC. Use the visible test command. The smoke test exercises match state, animation and rendering, and does not replace manual touch testing or frame-rate profiling.

- [Start menu](Review/Player/Home.png)
- [Delivery](Review/Player/Batting.png)
- [Drive](Review/Player/Impact.png)
- [Crowd](Review/Player/Stands.png)
- [Result](Review/Player/Result.png)

Unity Android Build Support, JDK 17, NDK r27c, SDK platforms 34–37 and build tools 36 are installed in the E drive editor. Android module installation was authorized. iOS requires a Mac and Xcode for a signed build.

## Android build checkpoint

Unity produced Unity/Builds/PoloCricket-dev.apk for ARM64. Tools/VerifyApk.ps1 verified APK Signature Scheme v2, a single signer, the launcher activity and the development package name. Minimum API 25, target API 36. This is a debug-signed development build. Device installation, touch responsiveness, frame pacing and thermals remain untested. The Windows ZIP and the APK are kept locally under Unity/Builds outside source control.

## Stadium and character revision

The original skeleton and 168-frame take are retained. Art/kit.py adds curved cloth markings, glove panels, helmets, facial features and footwear on the same bone transforms. Art/arena.py builds the pitch, crowd silhouettes, trusses, floodlights, suites, perimeter signage and stands in material batches. Unity adds generated turf grain, shadows and four sections of animated close-up supporters. All assets are original and generated locally.

Both visual passes completed the scripted Windows over with the expected 20/1. The new camera and materials were reviewed from in-game frames in Review/Player. The 1.3x delivery tuning, scoring and speed options are unchanged. Desktop smoke tests use a controlled clock and do not establish the frame rate on a phone. The distant spectators use simplified geometry. Individual finger articulation, facial animation and device performance profiling remain open.
The refreshed Windows archive contains 169 entries. The rebuilt Android development APK passed v2 signature, launcher and ARM64 checks. Hardware performance remains unverified.

## Three-shot batting and timing meter

The six-ball smoke test uses seed 73 and leaves one straight delivery. The Windows player finished at 30/1 with all three strokes and five sixes. Review/Player contains captures for each stroke, the lofted flight, menu and scorecard. Tools/TestMatch.ps1 exercises the timing model at simulated 30, 60 and 120 Hz. These simulations do not measure rendering performance.

Tap once at the bounce. The white marker locks at the first valid input. Gold spans 1.65 source frames either side of the bounce and coral extends to six frames. A short body ball selects the pull, outside off selects the cover drive and middle selects the straight drive. Runs are timing-based. The flight model visualizes the result and the game has no fielding or catches.

## Fielding and running

Nine outfielders plus the wicketkeeper join the existing bowler. A shared procedural mesh animates the chase, dive, keeper, non-striker and sprinting batters. The first run is automatic, the second is optional, and a run-out preserves the first run. The source clock slows briefly for fielding plays. Timing selects the play, with fixed pickup and throw windows. No free-form catches, player-controlled fielding or individual batter identities yet.

TestPlayer now captures two seeded overs. The boundary test expects 30/1. The fielding test expects 10/3 from two runs, one plus a run-out, two catches, a single and a six. TestMatch also checks late calls and replay state at three simulated rates. Real-device performance remains unmeasured.

Both Windows matches passed with the expected scores. Verified the regenerated scenes and ARM64 Android development APK signature and launcher. The corrected keeper capture leaves the non-striker at the far crease.

## Fielding motion and kit

The keeper wears a navy helmet, grille, leg guards and segmented gloves. Fielders have shaped jerseys, boot soles, caps, faces, wristbands and cast shadows. The mesh caches the ready stance, reuses topology and computes normals with the player geometry.

FieldTeam solves knees and elbows using two-link geometry. Distance drives the lead chase, with staggered reactions from backing fielders. Take-off uses a vertical velocity calculated for a 27-frame flight at 48 source frames per second under 9.81 m/s². A short friction slide follows the catch. The ball and throw use endpoint-constrained parabolas. Timing still chooses the result. Contact targets and the landing surface are authored, with no ragdoll or dynamic catch adjudication.

The Windows test also records frames before contact and after landing. The README displays those beside the match screenshots.

The updated Windows build passed both scripted matches and the 300-over timing suite. The gallery includes the flight, contact and landing frames. Mobile frame pacing still needs hardware measurements.

## Ball-driven fielding and brighter match controls

FieldPlay runs a fixed 10 ms simulation on bat contact. It evaluates the nine outfielders and keeper against the moving ball, with a short window to secure the catch. Drops continue from the contact point with reduced velocity. Covering players must react again after a deflection. FieldTeam and replay sample that same path. Starting stations remain fixed. Catch tests are reach-based, and throw duration is compressed for arcade play.

The second scripted over now exercises a two, a dropped chance recovered for one, a diving catch, a keeper catch, a run-out on the second run and a six. TestMatch covers deflection continuity and compares an identical launch with and without a reachable player. TestPlayer captures the drop and subsequent recovery. Menu and match controls use yellow, mint, pink and cyan with darker labels and pressed states.

Both Windows matches passed. The simulation suite passed 300 perfect overs at three render rates, 3,864 launch and replay checks, and a position test that moves a fielder away from the same incoming ball.

## Adaptive field and broadcast strip

FieldSetting chooses a new layout at the end of a completed play, before the next ball is revealed. Recent run-producing shots increase protection straight, through cover or on the leg side. Wickets reduce that history. Low required rates draw the field in, late overs and high required rates favour the boundary, and wickets can bring catchers forward. The keeper stays in place. A shift is limited to 3.4 metres per delivery, inside a 27.3 metre radius. The formation, tactical inset and interception simulation share the same positions. Animated shifts finish by frame 37 without extending the delivery clock.

Azure and Ember identify the existing blue and orange kits. The lower third includes completed overs in cricket notation, current and required rates, the chase equation, a six-ball ribbon and the seamer’s figures. Run-outs count against the team only. TestPlayer captures the opening, late-over and chase fields. TestMatch exercises 1,800 layouts, including movement bounds, pressure decisions, replay consistency and over resets.

Both Windows matches and the chase capture passed. The run-out frame shows three wickets lost and two credited to the seamer. All 13 README image links were checked.

## Named players and return timing

Scorebook stores eleven fictional batters and five bowlers. Ball outcomes update an independent snapshot, with changes of ends and replacements applied before the next delivery. A run-out on the attempted second run removes the original striker and credits the completed single. The next over changes both ends and bowler. The character rigs remain shared by each side.

An uncommitted swing gets one return pass. On the bounce the remaining approach uses a longer timing window, with the ball continuing forward. Both directions use the same timing bands. The first tap locks the swing. Tests cover changes of ends, new batters, bowler rotation, run-outs, snapshots and 864 second-pass shots at 30, 60 and 120 simulated FPS. The gallery includes the return marker and the batting and bowling tables.

Windows verification passed with the return-sweep six, 30/1 boundary match, 10/3 fielding match and chase. The fielding scorecard showed five batters and two wickets credited to Jassi Bhumra. Verified all 15 README gallery links.

## Landscape, match lengths and camera direction

Mobile autorotation permits either landscape grip. The menu remembers 1, 3, 5, 10 or 20 overs for batting and chase sessions. Chase targets scale by 12 per over. The separate three-over challenge retains its existing best-score record. Matches remain batting-only innings.

Each run-up gets a tracking shot until source frame 28. The batting view settles before release at frame 39. The opening run-up of each over and the last 20 frames of boundary celebrations have slower presentation clocks. The active swing and running windows are unchanged. The crowd camera pans along the supporters.

All five match lengths, both Windows scripted games and the Android package checks passed. The connected Samsung reported landscape at 2340 x 1080. The gallery uses game-only Windows captures of the run-up and boundary crowd. All 19 README gallery links were checked.

Device follow-up: Unity on Android rejected MaterialPropertyBlock allocation in the StandCrowd component constructor. Moved it to Build, after AddComponent. Rebuilt and installed the APK, then checked the landscape menu and bowler camera on the connected Samsung. No Unity errors appeared in the new process during the check.

## Five-second assisted batting

MatchSession enables a five-second delivery window from the start of each run-up to contact. The shot panel and optional timing tap use separate input regions. Choosing the matching stroke alone produces a controlled shot, while a timed tap can add power. A mismatch swings through the wrong line. After contact the runners, fielders, ball and broadcast camera share a clock. A single takes 2.5 seconds and a second run takes 2.8 seconds. The batters accelerate, brake and pivot through the crease. Catches and boundaries also play at a slower pace. Original-speed QuickOver instances are available to the low-level simulation tests. The Windows verification uses a controlled capture clock.

The bowler uses a two-step approach, weighted gather, splined arm paths, front-foot brace and follow-through. The close camera tracks the revised stride. Arm and leg lengths, release and impact passed the Blender source and FBX roundtrip checks. The rebuilt Drive.blend and Drive.fbx carry this motion. Older Blender previews are historical references. The menu and in-match buttons use a consistent navy, ivory and gold palette.

The guided timing tests passed at 30, 60 and 120 simulated FPS. Both Windows scripted matches passed with the revised running pace.
