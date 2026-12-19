# 09. World-Class Audits, Verification Gates, Playtesting & Shipping

This is what separates the top 1% of shipped game developers from people who build pretty demos that break the moment a real player touches them. Synthesized from real shipped Unity lessons, PJ Accetturo's `GAME.md`, Nemanja Dragun's `gamedev-craft`, and OpenAI Astra playtesting workflows.

---

## 1. The 12-Pillar Game Audit Protocol (Run Before Polishing Blindly)

When asked "audit my game", "what's wrong?", or "what should I fix first?", inspect the actual running build (review-only first!) across all 12 pillars and rank the **top 3 highest-impact defects** with exact observed evidence and a verifiable test for each:

1. **First-5-Second Onboarding (FTUE):** Can a brand-new player launch and execute the core verb within 5 seconds without reading a manual?
2. **Controls & Input Truth:** Do press, hold, release, reverse, interrupt, double-tap, and cancel behave cleanly with zero swallowed inputs or stuck states?
3. **Core Loop & Divergence:** Can a player win, genuinely miss/fail, recover, and play again without restarting?
4. **3C & Camera Clarity:** Does the camera keep the player, target, and action readable without jitter, clipping, or blind spots in BOTH portrait and landscape?
5. **Movement & Physics Grounding:** Zero foot sliding, zero tunneling through bats/walls, zero floating feet, consistent behavior across 30/60/120 Hz?
6. **Game Feel & Impact Layering:** Do the 3 hero moments have synchronized visual + motion + audio feedback scaled to impact quality?
7. **Visual Readability & Silhouette:** Pass the **Thumbnail Grayscale Test** - do hero, ball/target, and hazards pop immediately from the background?
8. **Lighting, Materials & Atmosphere:** Consistent style, varied PBR roughness, grounded contact shadows, clean ACES tone mapping, zero pink/stripped shaders?
9. **Audio Truth & Mix:** Mute music and blind-listen - does every event fire exactly once at the true contact frame with natural reverb, pitch variation, and zero clipping?
10. **UI Safe Areas & Ergonomics:** Does every HUD element fit inside `SafeArea` on desktop, portrait phone (`390x844`), AND landscape phone (`844x390`) with zero overlaps?
11. **Frame Pacing & Cold Performance:** Measure median, **p95, p99**, and worst hitch on real target hardware (not just desktop editor!).
12. **Recovery, Packaging & Shipping:** Cold launch outside editor, zero missing files/paths, clean build size, telemetry wired, and crash-safe recovery?

---

## 2. The 6 Non-Negotiable Verification Gates

### Gate 1: The Divergence Proof ("Walk Past the Door")
Never accept a scripted demo video as proof a feature works! From the **exact same starting position, camera, and state**:
- **Run A (Intended Action):** Execute the move/hit/interaction cleanly -> verify the expected win, visual cue, and single sound event.
- **Run B (Deliberate Miss / Walk Past):** Intentionally do NOT act, or miss wildly -> verify the game **stays a clean miss** (player keeps control, camera does not cut away to a fake canned animation, miss sound/score triggers honestly).
- **Run C (Recovery & Repeat):** Recover from the miss, reset without restarting the app, and win cleanly again.

### Gate 2: Five-Views Visual Capture
A beauty shot pointed at one polished corner hides 90% of bugs. Capture and inspect:
1. **Player's Normal Camera:** At the exact distance where the player makes decisions.
2. **Point-of-Contact Close-Up:** Hands on grip, feet on floor, ball on strings, hinge on door frame (pause before, at, and after contact!).
3. **180-Degree Reverse View:** Check the back of characters/buildings, reflected scenery, and the way back.
4. **Least-Flattering Plausible Angle:** Against a wall, under an overhang, low angle, narrow sideways phone (`844x390`).
5. **Continuous Gameplay Clip:** Real play speed including one deliberate mistake and recovery.

### Gate 3: Thumbnail & Grayscale Silhouette Check
Shrink your player-camera screenshot to tiny phone-thumbnail size in grayscale. Compare the **5 largest shapes, contrast gaps, and negative spaces** against your target reference. Fix big silhouette/lighting defects before wasting hours on tiny micro-props.

### Gate 4: Blind Audio Verification
Listen to an exported capture (or mute visuals) - an audio event printed in a console log does NOT prove sound actually reached the player's speakers! Verify: zero clipping, non-zero through the end, exact contact frame sync, and zero duplicate double-triggers.

### Gate 5: Multi-Hz + Hitch + Cold-Launch Smoke Test
- Test simulation & scoring at **30 Hz, 60 Hz, and 120 Hz** plus a simulated **100 ms hitch** to confirm frame-rate independence.
- Launch the packaged build from a **separate clean folder outside the editor** (with default settings and `Run In Background` enabled for automated tests).
- Never trust a PC screenshot or Android emulator to certify real phone FPS, touch feel, or shader compatibility (check WebGL shader stripping and `FourBones` skin weights!).

### Gate 6: Honest Provenance & Spend Discipline
Always label media honestly so neither you nor players confuse mockups with playable builds:
- `Concept Art` (image/paint) vs `Motion Reference` (AI video) vs `Offline Render` vs `Scripted Engine Capture` vs `Live Human Gameplay` vs `Playable Build`.
- **Cost & Spend Gate:** Default to **$0 local fixes first**. Before any paid generation API call, state: exact defect being solved, exact endpoint + worst-case cost cap, approved input asset, and the pass/reject visual check. Keep a local ledger of accepted and rejected takes.

---

## 3. Production Hygiene, Debugging & Recoverable Checkpoints

- **One Broken Script Stops the Editor (Unity Rule):** Never leave half-written non-compiling C# scripts inside `Assets/`. Draft large refactors safely, verify 0 compile errors + 0 new obsolete warnings (`#if UNITY_6000_7_OR_NEWER` if multi-version).
- **Kill Switches / Feature Flags:** Every new feel, post-process, or experimental system gets an Inspector/config toggle so you can A/B compare with zero friction.
- **A/B Matched Captures & Blind Review:** Compare before vs after using the **exact same camera, lens, seed, time-of-day, and input sequence**. Change ONE variable per test; if you can't tell which unlabeled frame is better, cut the complexity!
- **Bisecting Regressions & Visual Regression Testing:** When yesterday's build felt better, replay the exact same inputs on both builds to locate the **first frame** where behavior diverges, then isolate the single commit/change before that frame.
- **Recoverable Checkpoints (`NEXT.md`):** Before ending a long session or starting risky refactors, preserve the last verified playable build and record: revision/launch command, controls, verified win+miss evidence, known defect with repro steps, and the single next highest-impact step.
- **Two-Strike Rule:** If the exact same fix fails twice in a row, STOP repeating variations. Step back, isolate the smallest reproducible case (plain mannequin, empty scene, single script), and prove the root cause first.

---

## 4. Shipping, Telemetry & Getting Real Players

Shipping a great game is half engineering, half getting strangers to understand and love it in 2 seconds:

- **Telemetry & Heatmaps:** Track real player funnels (`opened -> camera/input ready -> first action -> completed round -> returned next day`) and spatial heatmaps (where players miss, quit, or score) - never guess why players leave when data tells you in 1 day.
- **Crash Reporting & Hot Updates:** Capture client errors, load failures, and device/OS/browser breakdowns so you fix the #1 real-world crash first.
- **Blind Playtesting & Talking to Users:** Watch real strangers play for 5 minutes **without helping**. Every hesitation is a UX fix; talk to at least one real player every day.
- **Store Packaging & Trailer Craft:**
  - *Capsule / Store Icon Art:* Readable at tiny mobile/Steam sizes with 1 bold subject and clear genre signal.
  - *First-2-Second Trailer Rule:* Show the real unique gameplay hook immediately (never a 6-second studio logo!).
  - *The Stranger Test:* Show the first 3 seconds of your clip to someone (or a fresh AI with zero context) and ask *"What is this game and how do you play it?"* If they cannot tell immediately, fix the framing/hook before posting.
- **Platform Readiness Checklist:**
  - *WebGL:* Brotli compression, asset size audit (textures & meshes first!), canvas ID + touch/JSPI check, Web Audio unlock on first tap, mobile portrait + landscape viewport checks.
  - *Android / iOS:* Real physical phone thermal/FPS test, safe areas, store icons/privacy strings, Xcode/Mac signing plan for iOS.
  - *Steam / Desktop:* Controller + keyboard/mouse support, resolution/windowed toggles, save-file cloud/local path sanity, clean cold-launch test, patch notes & community feedback loop.
