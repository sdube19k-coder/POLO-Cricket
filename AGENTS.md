POLO GAMES — POLO CRICKET | Master Project Brief / AGENTS.md

1. Product vision and agreed scope
- POLO GAMES is a gaming brand intended to launch multiple games. The first title is POLO CRICKET.
- Inspired by Stick Cricket's easy, timing-based batting gameplay, but with its own identity, polished stylized 3D visuals, and a more realistic, cinematic stadium experience. Not a 2D/browser-only project.
- Build for Android and iOS from day one, using the same core game code. Initial version is batting-first: the player controls batting; an automated bowler delivers the ball. Player-controlled bowling and fielding are later phases.
- The game should be easy to play but premium to watch. Smooth camera transitions, visible crowd reactions, player-specific personality, natural body movements, and exciting shots are differentiators.
- User explicitly wants the gamer to be able to view the audience reaction when desired. Plan batting, ball-follow, audience, and replay cameras. Crowd reacts to boundaries, wickets and key match moments (cheers, clapping, flags, disappointment).
- Character concept: the user discussed famous cricketers and other personalities (Virat Kohli, Cristiano Ronaldo, Narendra Modi, Donald Trump) as fun inspiration. Do not assume permissions or copy a recognizable likeness merely by changing the name. Use distinct fictional characters unless appropriate rights are secured; check names, likeness and assets before commercial release.
- Suggested modes, not yet locked: Quick Match, Target Chase, High Score Challenge. Runs, wickets and overs are core scoring; leaderboards, tournaments, multiplayer, monetization and login can follow after the MVP.
2. Highest priority — animation quality

The user and their team can manage coding. They do NOT have a dedicated 3D animator. The assistant/Codex is expected to take primary responsibility for animation planning, rigging, Blender scripts, animation pipeline, asset selection, and prototype integration. This is the main project risk. The user's non-negotiable requirement is high-quality, smooth 3D animation with no compromise. Do not treat placeholders as production-ready. Validate visually in Blender and Unity; iterate until the user accepts the quality. If AI-assisted/procedural methods do not meet the bar, identify what needs specialist help rather than pretending completion.

First animation milestone: one rigged batsman, one automated bowler, one simple pitch/basic stadium and ONE polished, realistic batting shot (start with a straight drive as proposed implementation). Capture stance, backlift, foot placement, hip/shoulder rotation, coordinated hands/grip, weight transfer, bat-ball contact, follow-through and recovery. Then add cover drive, pull shot, and other shots after approval. Establish believable contact and timing between animated bat and simulated ball; check from multiple angles and in slow motion, with no foot sliding, hand detachment, clipping or obvious snapping.

Proposed pipeline:
1. Blender for original stylized character modelling, skeletal rigging and animation; Python scripts for repeatable generation and retargeting.
2. Licensed motion capture or custom keyframes where useful; verify commercial use rights and keep an asset manifest. Use procedural animation and inverse kinematics to keep the bat grip and contact believable.
3. Unity Animator + Animation Rigging for blending, constraints, animation states and gameplay-driven timing.
4. Separate reusable modules: idle/stance, shot selection, backlift/contact/follow-through, bowling action, running/celebrations, crowd reactions and cameras. Avoid large-scale stadium or character production before the first shot passes review.
5. Target 60 FPS on appropriate mobile devices, with a 30 FPS option for weaker devices. Optimize crowd with instancing/LOD and shared low-cost animations; profile actual target hardware. Quality and performance both matter.
3. Agreed base stack
- Unity LTS, C#, Universal Render Pipeline (URP).
- Blender and Blender Python for 3D modelling, skeletal rigging, animation and assets.
- Unity Animator, Animation Rigging, and Cinemachine for character motion and cinematic cameras/replays.
- Visual Studio Community or compatible C# IDE; Android Build Support, SDK/NDK and JDK matching the chosen Unity version.
- Proposed later backend: Firebase for login, leaderboard and analytics; not required for the first offline prototype.
- Use local Git for version control; private GitHub repository is optional and may be connected later. No requirement to connect GitHub before starting.
- Maintain one shared Android/iOS codebase; iOS build/signing will require an appropriate Mac/Xcode setup later.
4. Device and local workflow

User's Windows development PC: Intel Core i7 12th generation, 16 GB system RAM, AMD Radeon RX 9070; user reports ample free storage (exact amount not yet measured). Prior recommendation: approximately 100 GB free, check actual capacity; later 32 GB RAM upgrade only if needed. Verify GPU driver and Blender AMD HIP support before enabling GPU rendering; do not assume installation/version.
User may have already downloaded or installed Unity and/or Blender. FIRST audit local development environment (Unity Hub, Editor versions/modules, Blender version, graphics drivers/HIP, IDE, Git, space), reuse valid installations, and set up only missing components. Do not reinstall unnecessarily.
Create/open local SSD folder POLO-Cricket via Codex with user-granted access. Keep this brief as AGENTS.md in its root (do not overwrite existing instructions without merging). Use separate discussion and development chats:
- POLO GAMES – Discussion & Strategy: features, ideas, planning, decisions.
- POLO CRICKET – Development: actual implementation, code, 3D modeling, animation, testing and builds.
  Record decisions, progress, tests, and open issues in the repository so new sessions can continue without re-explanation.
5. Navigation and device requirements
- Visible in-game Back control on all applicable screens, including iOS which lacks a system Back button.
- Android system Back support: during a match open pause menu, do not accidentally exit the match. Design consistent screen-to-screen navigation.
- Responsive UI for different screen sizes/aspect ratios, safe areas and iPhone notches; consistent Android/iOS experience.
6. Proposed development roadmap and first tasks

Phase 0: inspect local machine and existing project files; confirm installed software, installation gaps, usable Unity LTS version and license availability. Write a short audit and project structure; configure URP and Android build support. Preserve existing work.
Phase 1: create a small Blender/Unity vertical slice: batsman and automated bowler, basic environment, bat and ball, high-quality shot animation. Implement test scene and camera; review actual animation playback and bat-ball contact. Make the result reproducible, not just a mockup.
Phase 2: timing-based batting interaction, trajectory/physics, runs/wickets/overs, shot library, feedback and core match loop.
Phase 3: expand original character variety, stadium and optimized crowd; dynamic cameras and replays.
Phase 4: UI, navigation and scoring; optional selected modes; Android/iOS testing and performance.
Phase 5: polish, QA, asset/likeness/license review, build/signing and launch planning. Evaluate later features based on MVP performance.

7. Instructions for the next assistant

Treat the above decisions as project context; do not ask the owner to repeat them. Distinguish agreed requirements from proposed implementation choices, and only ask focused questions for unresolved decisions that block progress. Start by auditing the local machine if available and then implement the first animation milestone. If the machine is not accessible, explain precisely what access is needed. Do not claim to have created assets, installed software, or tested animation unless verified. Keep discussion and code work separate, with this brief as their shared reference.

Source conversations
- Hello greeting — product strategy and animation requirements (https://chatgpt.com/c/6b30ee67-0624-83e8-8da6-a4ea650c1d0d)
- Cricket Game Kaam Shuru Karna — development and local setup (https://chatgpt.com/c/6b30f218-c6d8-83ee-a4af-7097ff1013df)
- POLO-GAMES project (https://chatgpt.com/g/g-p-6b30ee5365248191a2f30c050ae91ef4/project)
इसे POLO-GAMES में रखने का तरीका:
1. ऊपर वाले Master Project Brief को Copy करें।
2. POLO-GAMES project खोलें (https://chatgpt.com/g/g-p-6b30ee5365248191a2f30c050ae91ef4/project) और नई chat में Paste करें। Chat का नाम POLO CRICKET – Development रखें।
3. लिखें: “इस Master Project Brief को context मानकर development शुरू करें। सबसे पहले local environment का audit करें।”
4. अगर Codex में काम करना है, तो इसी brief को AGENTS.md नाम की text file के रूप में अपने POLO-Cricket folder में रखें और Codex में वह folder खोलें।
दोनों पुराने chats भी अभी इसी project से जुड़ी दिख रही हैं: Discussion (https://chatgpt.com/c/6b30ee67-0624-83e8-8da6-a4ea650c1d0d) और Development (https://chatgpt.com/c/6b30f218-c6d8-83ee-a4af-7097ff1013df)। उन्हें delete करने की जरूरत नहीं है।
## Repository maintenance

For each game change, update README.md and STATUS.md to describe the current controls, features and known limits. Rebuild and run Tools/TestPlayer.ps1 -Visible, inspect the refreshed Review/Player screenshots and keep the README gallery current. Include the relevant screenshots and documentation with the code in the same commit. Keep the private GitHub origin up to date as requested. Do not commit builds, caches or credentials.
