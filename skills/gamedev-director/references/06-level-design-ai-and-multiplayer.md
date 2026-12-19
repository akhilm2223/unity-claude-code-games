# 06. Level Design, World Building, Encounters, AI & Multiplayer Netcode

Use this manual when designing arenas/worlds, fixing player confusion or empty spaces, making bots feel smart and fair, or building rock-solid online multiplayer and bug-free game systems.

---

## 1. Level Design & World Building Vocabulary

- **Whitebox / Greybox & Strict Metrics:** Testing every space with plain boxes built to exact human-scale metrics (player height `1.8 m`, eye height `1.65 m`, door `2.1-2.4 m`, real sports court/pitch dimensions) before adding props.
- **Sightlines:** Controlling what the player sees first upon entering a space - frame the goal, rival, or landmark immediately without text instructions.
- **Weenies / Landmarks:** Prominent, unmistakable visual anchors (stadium pavilion, giant tower, bright arch) acting as spatial magnets so players always feel oriented.
- **Leading Lines & Golden Path:** Roads, court lines, lights, shadows, and architecture naturally guiding the eye along the primary route (**Golden Path**) while keeping optional side discoveries intriguing.
- **Breadcrumbing:** Placing small visual/reward trails (coins, lights, scuffs, distant movement) pulling curious players smoothly forward.
- **Affordances & Signifiers:** Designing objects so their visual shape/color communicates function automatically (yellow chalk = climbable, glowing ring = target zone, bright awning = turn ahead at high driving speed).
- **Composition, Value Hierarchy, Color Scripting & Silhouette Readability:** Organizing foreground/midground/background brightness and color progression across a level so the action always pops off the backdrop (e.g., dark **sightscreen / negative space** behind a bowler or opponent!).
- **Choke Points, Loops & Flanking Routes:** Narrow high-tension funnels balanced with alternate loops so arenas never feel like boring dead-end hallways.
- **Speed-Scaled Detail (`GAME.md` Rule):** On foot, small signs read well; at driving/sprinting speed, players need huge high-contrast silhouettes/awnings well before the turn. Always test detail at actual play speed!
- **Environmental Storytelling, Set Dressing & Clutter/Props:** Telling history through subtle wear, props, and lived-in traces while strictly excluding clutter from doors, stairs, landings, and critical sightlines!
- **Scale & Production Tools:**
  - *Modular Assets & Kitbashing:* Snapping reusable kits to a shared grid to build districts/stadiums fast with consistent quality.
  - *World Partition / Open World Streaming & Data Layers / Level Instances:* Dynamically loading/unloading distant world cells and swapping daytime/nighttime/event layers seamlessly.
  - *PCG (Procedural Content Generation), Landscape Sculpting & Spline Tools / Road Generation:* Rule-based scattering and spline-extruded roads, fences, cables, and rivers - always anchored by one hand-crafted "gold standard" block!

---

## 2. Encounter Design & Game AI Vocabulary

- **NavMesh (Navigation Mesh), NavMeshAgent & Off-Mesh Links:** Baked walkable polygons enabling fast `A*` pathfinding around geometry, dynamic obstacles, and climb/jump links.
- **Steering Behaviors:** Smooth continuous movement vectors (*Seek, Flee, Arrive, Intercept, Obstacle Avoidance, Flocking/Boids*). *Intercept* predicts where a moving ball or target *will be*, not where it currently sits.
- **AI Decision Architectures:**
  - *Finite State Machine (FSM):* Clean explicit states (`Idle -> Approach -> Telegraph -> Strike -> Recover`). Ideal default for most indie and sports bots.
  - *Behavior Tree (BT):* Modular tree of *Selectors*, *Sequences*, *Conditions*, and *Actions* for rich enemy/boss/teammate routines.
  - *Utility AI:* Scoring every available move (`0..1`) dynamically (e.g., *Drop vs Lob vs Crosscourt Pass* based on opponent recovery angle & stamina) for genuinely smart tactical variety.
  - *GOAP (Goal-Oriented Action Planning):* AI dynamically chains multi-step plans to fulfill shifting goals.
- **Encounter Craft (Pressure, Telegraphing & Openings):**
  - *Pressure:* Keeping the player actively making decisions instead of waiting passively.
  - *Telegraphing:* Clear early wind-up pose + audio tell before attacks so hits feel fair.
  - *Openings:* Deliberate recovery windows rewarding players who read and dodge/counter properly.
- **Humanized AI (Anti-Cheating Rules):**
  - Never let bots read future player inputs!
  - Model realistic **Human Reaction Delay (`180-350 ms`)**, **Anticipation**, **Bounded Aim Error Cones**, **Balance/Reach Limits** (bots MUST miss truly unreachable balls too!), and **Shot History** (adapting fielders/tactics if the player spams one shot).
- **Dynamic Difficulty Adjustment (DDA), Rubber-Banding & AI Director:** Adapting intensity, spacing, and opponent risk dynamically so matches stay dramatic without feeling rigged.
- **Memory-Based AI NPCs & Dialogue Trees:** Branching narrative scripts or LLM-backed NPCs grounded in bounded world facts and memory state.

---

## 3. Multiplayer Netcode & Systems Correctness Vocabulary

- **Authoritative Server vs Host / Peer-to-Peer (P2P):** Server-authoritative is the gold standard for fairness and **Cheat Resistance**; P2P/relay is faster for small friend co-op prototypes.
- **Tick Rate, Bandwidth Budget, Snapshot Compression & Delta Encoding:** Fixed simulation rate (`20-60 Hz`) sending only *changed* quantized deltas instead of full world dumps.
- **Interest Management / Relevancy:** Sending clients updates only for entities near enough to matter, slashing bandwidth in large worlds.
- **RTT (Ping), Jitter Buffer & Clock Synchronization:** Measuring round-trip delay and smoothing erratic packet spacing so timing clocks stay aligned across devices.
- **Client-Side Prediction & Server Reconciliation:** Executing local player inputs **immediately** on screen so controls feel offline-crisp, then smoothly reconciling any mismatch when server confirmation arrives (avoiding jarring **Network Rubber-Banding**!).
- **Entity Interpolation vs Extrapolation (Dead Reckoning):** Smoothly blending remote players between two recent snapshots (`50-100 ms` buffer) rather than snapping/teleporting; capping extrapolation tightly so lagging players don't warp through walls.
- **Lag Compensation (Server Rewind):** Temporarily rewinding hitboxes on the server to what the attacking client saw at trigger time so aiming feels honest at 80 ms ping.
- **Rollback Netcode:** Premier 1v1 fighting/sports architecture: predict remote input locally; if real input differs, roll back a few deterministic frames, apply true input, and fast-forward silently in <1 ms!
- **Co-op & Match Recovery:** Heartbeats, reconnect grace windows across Wi-Fi/mobile drops, graceful host migration, and smart bot backfill so nobody gets stuck on an endless matchmaking spinner.
- **Systems Correctness (Pro Engineering Discipline):**
  - *Invariants:* Rules that must ALWAYS hold (e.g., *"Score never goes negative"*, *"Only one active ball per rally"*, *"A clean miss never awards runs"*).
  - *Determinism & Floating-Point Determinism:* Identical inputs + seed = identical simulation output across machines and frame rates.
  - *Race Conditions, Deadlock Freedom, Livelock & Starvation:* Preventing freeze bugs where two state machines wait forever on each other (e.g., player frozen after restarting mid-transition!).
  - *Idempotency & Atomicity:* Pressing a button twice or receiving a duplicate network packet never awards double points or fires two sound clicks.
  - *Linearizability, Serializability & Eventual Consistency:* Clear guarantees on leaderboard, save-file, and multiplayer state ordering.
  - *Fuzzing, Property-Based Testing, Golden/Snapshot Tests & Regression Gates:* Throwing hundreds of random/edge-case inputs at game logic automatically to catch broken states before players ever hit them.
