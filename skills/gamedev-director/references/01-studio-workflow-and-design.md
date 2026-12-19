# 01. Studio Workflow, Game Direction & Systems Design

Use this manual when starting a new game, scoping an idea, fixing boredom/pacing, designing progression/economies, or structuring maintainable game architecture.

---

## 1. The 12-Phase Real Studio Production Pipeline

World-class studios never polish final shaders, cosmetics, or settings menus before proving the core interaction feels awesome in plain shapes.

| Phase | Studio Milestone | Plain-English Meaning | Exit Gate ("Done When") |
|---|---|---|---|
| 1 | **High-Concept Pitch** | One-sentence fantasy ("Webcam cricket in a packed night stadium, zero download"). | A stranger immediately gets why it sounds fun in 10 seconds. |
| 2 | **The 5 Lines + One-Page GDD** | Fantasy, Decision, Signal, Recovery, Proof + explicit **Not in v1** scope firewall. | Small enough to build a real playable loop fast. |
| 3 | **Greybox / Whitebox (Blockout)** | Playable game built from plain cubes/capsules and flat colors (zero final art). | Scale, speeds, sightlines, and core interaction work with ugly boxes. |
| 4 | **3C Pass (Character, Controls, Camera)** | Movement, swinging/aiming, and framing feel tight and crisp in an empty arena. | Just controlling the character feels genuinely satisfying. |
| 5 | **Playable Prototype (Core Loop)** | Start -> play -> win OR miss -> recover -> instant replay without restarting. | Passes the **Divergence Proof** (real human input changes outcome). |
| 6 | **Vertical Slice** | One tiny slice (1 arena, 1 match, 1 level) upgraded to final art, lighting, audio, UI, and feel. | Proves the real quality bar and device frame rate before scaling content. |
| 7 | **Lookdev (Look Development)** | Locked visual formula: lighting rig, PBR/stylized shaders, post-processing, color script. | Any new asset drops into the game and matches automatically. |
| 8 | **Production Scale-Up** | Building remaining arenas, characters, modes, or levels using the locked Vertical Slice pipeline. | Content multiplies without breaking performance or consistency. |
| 9 | **Alpha (Feature Complete)** | Every planned v1 system works end to end, even if some polish is rough. | Zero missing core features; feature freeze begins. |
| 10 | **Beta (Content Complete)** | All v1 content, art, UI, and audio are integrated. Focus shifts 100% to playtesting, balance, optimization, and bugs. | Stable target FPS on real target devices; blocker bugs = 0. |
| 11 | **Polish & Juice Pass** | Micro-interactions, audio mix, hit feedback, onboarding friction removal, edge-case hardening. | Game feels cohesive, intentional, and effortless to pick up. |
| 12 | **Gold Master / 1.0 & Live Ops** | Cold-launch verified build shipped to players, backed by telemetry, crash reports, and player feedback loops. | Real players can launch, play, finish, and return cleanly. |

---

## 2. The 5 Lines That Matter (Write Before Building Anything Expensive)

Adapted from real AI+GameDev production (`GAME.md`). Write one line for each before touching art or buying assets:
1. **Fantasy:** What do I get to do or feel that I cannot do from my desk?
2. **Decision:** What meaningful choice can I make differently on the second try?
3. **Signal:** Which unmistakable change in picture, sound, or motion proves what just happened?
4. **Recovery:** How fast can I retry after a mistake, and what cleanly resets?
5. **Proof:** Which two input sequences (one intended, one deliberate miss/walk-past) would expose a fake or broken mechanic?

---

## 3. Fun, Motivation & Systems Design Vocabulary

### Loops & Structure
- **Core Verb:** The single physical action repeated hundreds of times (swing, jump, dash, parry, shoot, steer, stack). Make the verb irresistible first.
- **Core Loop (Second-to-Second / Minute-to-Minute):** The tight repeating gameplay cycle (*Read pitch -> Time swing -> Watch ball fly & score -> Next delivery*).
- **Meta Loop (Session-to-Session):** The long-term motivation wrapper (*Win matches -> Climb divisions / unlock venues / collect rivalries / beat daily challenge*).
- **Vertical Slice vs Horizontal Prototype:** *Horizontal* builds shallow stubs of 10 menus/levels; *Vertical* builds 1 complete polished minute from top to bottom. Always choose **Vertical Slice** first!
- **Sandbox / Toybox:** A playful space where interacting with objects/physics is fun even without a score timer.

### Player Psychology & Depth
- **Flow State:** The mental zone where challenge tightly tracks rising skill (too easy = boredom, too hard = anxiety).
- **Skill Floor vs Skill Ceiling:** *Floor* = how fast a total beginner succeeds; *Ceiling* = how deep mastery goes after 100 hours. Viral hits aim for **low floor, high ceiling**.
- **Risk vs Reward (Sakurai's Core Essence):** The safest move must never also be the highest-scoring move! Big rewards must invite real, fair risk (e.g., lofted shot for a 6 risks getting caught out).
- **Meaningful Choice & Player Agency:** When a player's decision clearly shapes the outcome (opposite of randomness or scripted rails).
- **Player Expression:** Allowing players to solve problems in their own style (aggressive slugger vs clever placement, stealth vs loud, custom loadouts).
- **Emergence & Systemic Design:** Deep surprising moments arising naturally when simple, consistent rules interact (fire spreads on grass -> wind pushes fire -> rain extinguishes fire) rather than one-off scripted events.
- **Variable Reward:** Unpredictable excitement within fair bounds (critical hits, dramatic bounce, rare drops, unexpected opponent tactics) that keeps anticipation alive.
- **Intrinsic vs Extrinsic Motivation:** *Intrinsic* = playing because the moment-to-moment action feels great; *Extrinsic* = playing for badges, XP, coins, ranks. Intrinsic fun must carry the game; extrinsic rewards amplify it.
- **Mastery Curve & Difficulty Curve / Pacing:** Alternating escalating tension peaks with brief breathers so players feel themselves getting visibly better.
- **Feedback Loops (Positive vs Negative):**
  - *Positive ("Snowball / On Fire"):* Success grants momentum/streaks. Exciting in bursts; cap it so matches stay competitive.
  - *Negative ("Catch-Up / Rubber-Banding"):* Subtly narrows runaway gaps so games stay tense to the final ball/lap.
- **Discoverability & Secrets:** Rewarding curious players who notice environmental details, alternate paths, or hidden mechanics.
- **Economy & Loot Balance (Numerical Model):** Balancing sources (how currency/points enter) vs sinks (how they are spent) and tuning drop rates/power curves in a spreadsheet/data table before hardcoding.
- **Collections, Completionism & Visual Checklists:** Interactive reward grids (Sakurai's *Air Ride / Smash* panels) that show adjacent unlockable goals visually so players always see one exciting target just within reach.
- **Social Presence, Daily Rhythm & Photo Mode:** Seeing real rivals/friends, subtle day-night/seasonal life, and pause-to-frame photo/replay tools that turn players into organic sharers.
- **Replayability:** Variety in opponents, physics outcomes, builds, or procedural layouts so run #20 still creates fresh stories.
- **Scope Creep:** Uncontrolled feature piling that kills unfinished games. Defeat it with a ruthless **Not in v1** list.

---

## 4. Game Software Architecture Patterns (Robert Nystrom & Production Unity)

Naming these patterns stops AI agents from writing tangled spaghetti scripts:

- **Game Loop:** The continuous heartbeat (`Process Input -> FixedUpdate Physics -> Update Gameplay -> LateUpdate Camera -> Render -> Audio`) decoupled from raw frame speed.
- **Update Method Pattern:** Each independent entity updates one slice of time cleanly instead of one 3,000-line God Manager script.
- **Component Pattern (Composition over Inheritance):** Assemble entities from small focused behaviors (`SwingController`, `HitFlash`, `BallTrail`, `CrowdReaction`) instead of deep fragile inheritance chains.
- **Finite State Machine (FSM):** Mutually exclusive states (`Menu -> Ready -> Serving -> InFlight -> PointEnd -> MatchOver`) with explicit transitions so impossible overlap bugs cannot happen.
- **Event Queue / Event Bus (Pub/Sub):** Systems broadcast gameplay events (`OnBallStruck(speed, spin, grade)`) and Audio, VFX, Camera, and UI listen independently with zero tight coupling.
- **Data-Driven Design (`ScriptableObject` / `DataAsset` / JSON Tables):** Keep stats, physics curves, feel timings, and match rules in editable data assets rather than magic numbers buried in C#.
- **Simulation vs Presentation Split (Model-View):** Keep rules, trajectories, and scoring 100% separate from meshes, shaders, and UI so replays, netcode, automated tests, and visual overhauls stay clean.
- **Object Pool:** Pre-spawn and recycle recurring items (balls, sparks, hit popups, projectiles) instead of `Instantiate`/`Destroy` spikes.
- **Spatial Partition (Grid / Quadtree / Octree / BVH):** Organize objects by position so proximity and collision lookups avoid slow `O(N^2)` checks.
- **Data-Oriented Design (DOD / ECS) & Cache Locality:** Packing hot numeric arrays contiguously in memory when simulating thousands of units, bullets, or crowd agents.
- **Determinism & Fixed Timestep:** Ensuring identical starting states and inputs produce identical results across 30/60/120 Hz hardware.
- **Large-World Coordinates / Origin Rebasing:** Shifting world origin smoothly around the player in huge open worlds/space games so floating-point precision jitter never breaks rendering or physics miles from `(0,0,0)`.
