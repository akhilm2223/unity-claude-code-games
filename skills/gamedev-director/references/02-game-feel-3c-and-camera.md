# 02. Game Feel, 3C (Character, Controls, Camera) & Juice

Use this manual whenever movement feels floaty/stiff/slippery, hits lack weight, inputs get dropped, or the camera jitters, clips, or disorients the player.

---

## 1. The 3Cs (Character, Controls, Camera)

The 3Cs are the soul of any interactive game. Test and polish them in a plain greybox arena before investing in final art or levels:
1. **Character:** Scale, top speed, turn rate, acceleration, jump arc, reach, stance, hitbox, and physical presence.
2. **Controls:** Input mapping, latency, forgiveness windows, analog curves, gesture/webcam intent decoding, and cancellation rules.
3. **Camera:** Perspective, framing, damping, deadzone, look-ahead, collision safety, FOV dynamics, and readability over cinematic ego.

---

## 2. Controls & Movement Micro-Mechanics (What Makes AAA Controls Feel "Like Butter")

- **Input Latency / Input-to-Photon Latency:** Total milliseconds from pressing a key (or starting a webcam swing) to the first changed pixel on screen. Keep input polling in `Update()` and minimize extra frame queues.
- **Input Buffering & Jump Buffering:** Saving a button press made `80-150 ms` *before* an action becomes legal (e.g., pressing jump right before feet touch down, or pressing swing right before recovery ends) and firing it automatically on frame 1 of availability.
- **Coyote Time:** Allowing a jump for `80-120 ms` *after* walking off a ledge so human reaction delay never feels like a cheap fall.
- **Variable Jump Height:** Cutting upward velocity (`vy *= 0.5`) when the player releases jump early for crisp short hops vs full arcs.
- **Apex Hang Time (Gravity Modulation):** Lowering gravity slightly right at the peak of a jump (`|vy| < threshold`) so mid-air positioning feels generous and heroic.
- **Fall Gravity Multiplier & Fast Fall:** Multiplying gravity `1.8x-2.5x` on the way down (and allowing intentional fast-fall) so jumps feel snappy rather than floaty.
- **Corner Correction:** Nudging a jumping character a few centimeters sideways if only the edge of their head grazes a ceiling corner, instead of bonking them straight down.
- **Ledge Forgiveness / Ledge Mantle:** Automatically snapping feet up onto a ledge when the character clears 85%+ of its height instead of sliding down frustratingly.
- **Step-Up / Step Offset:** Smoothly stepping over tiny curbs, rugs, or low steps (`<= 0.3 m`) without getting snagged on micro-geometry.
- **Slope Handling:** Aligning ground velocity to slope angles, clamping max walkable incline, and snapping downward gently on descents so characters do not hop off ramps.
- **Acceleration / Deceleration / Friction Curves:** Non-linear speed ramps (`AnimationCurve`) that accelerate crisply (`0.08-0.15 s` to top speed) and brake even faster on reverse input (eliminates "ice skating").
- **Air Control:** Deliberate percentage of horizontal steering allowed mid-air (`30-70%` for realistic weight; `80-100%` for snappy arcade platformers).
- **Momentum Preservation:** Carrying dash/slope/sprint speed cleanly into jumps or slides so skilled movement chains feel exhilarating.
- **Animation Canceling:** Allowing players to interrupt late recovery frames with a dodge, block, jump, or follow-up move so the character never feels stuck in mud.
- **Input Dead Zones & Response Curves:** Ignoring stick drift or webcam noise below a small radial deadzone (`~10-15%`), then mapping output through an exponential curve (`x^2`) for fine small adjustments + fast full turns.
- **Turn Rate & Sensitivity Curves:** Tuning rotational speed and subtle ramp-up so aiming feels steady without sluggish drag.
- **Aim Assist & Target Magnetism:** Subtly softening crosshair speed over targets or bending near-miss shots/swings gently toward fair targets on gamepads, touch, or webcams.

---

## 3. Game Feel, Weight & "Juice" (Feedback Layering)

**Juice** is never one loud gimmick - it is **layered micro-feedback** (visual + motion + audio + haptic) scaled proportionally to the significance of the moment.

- **Hitstop (Hit Freeze / Impact Lag):** Pausing motion on the exact contact frame so the eye registers weight and impact.
  - *Hard-won tuning rule:* Fighting/melee games use `40-100 ms`. **Fast reactive sports games** (tennis/cricket) must stay at **~1 rendered frame (`8-24 ms`)** or players perceive it as input lag!
- **Impact Frame:** A 1-to-2 frame high-contrast visual flash (silhouette inversion, white/lime shock flash, or procedural shader + particle burst centered at the exact contact point) that makes colossal hits unforgettable.
- **Camera Shake (Trauma System):** Maintain a decaying `trauma` value (`0..1`). Compute offset and slight roll using smooth **Perlin noise** scaled by `trauma^2` or `trauma^3` on **unscaled time** (`Time.unscaledDeltaTime`), never harsh raw random jumps.
- **Anticipation, Follow-Through & Overshoot:** Three classic animation principles applied to gameplay & UI:
  1. *Anticipation:* Brief pull-back wind-up (`0.08-0.20 s`) before explosive release.
  2. *Follow-Through:* Motion continuing past contact before relaxing.
  3. *Overshoot:* Passing the target slightly (`1.12x`) and springing back to `1.0x` so motion feels alive.
- **Squash and Stretch:** Compressing on impact and elongating along high velocity while keeping volume constant.
- **Easing Curves (Tweens):** Never use raw linear `Lerp` for juice or UI. Use:
  - *Ease-Out Cubic/Expo:* Snappy launch, velvety settle.
  - *Ease-Out Back / Spring:* Playful pop for scores, badges, pickups.
  - *Ease-In-Out Smoothstep:* Smooth camera blends and slow-motion exits.
- **Hit Flash:** Flashing an impacted object white or bright accent for `30-60 ms` (`1-3 frames`) on contact.
- **Weight / Heft & Recoil:** Combining brief startup wind-up, slower acceleration, camera recoil, knockback, deeper sub-bass sound, and grounded dust to make heavy things feel massive.
- **Slow Motion (`Time.timeScale` Ramp):** Reserved for non-interactive climax beats (winning six, final KO, ace). Example: `0.2x-0.35x` for `0.35-0.60 s`, smoothing back to `1.0x` over the final `15%`. Always scale `Time.fixedDeltaTime = 0.02f * Time.timeScale` so physics never judders!
- **Feedback Layering (Visual + Sound + Haptic):** Firing particles + flash + shake + layered SFX + rumble from the **exact same contact event**, scaled by impact velocity/grade.
- **Haptics / Rumble & Adaptive Triggers:** Short crisp impulse taps (`10-30 ms`) for light contact, dual-motor low-frequency rumble for heavy impacts/landings, and progressive trigger resistance on supported controllers.
- **Readability / Telegraphing:** Clear early visual + audio tells before attacks, fast deliveries, or hazards so outcomes feel skill-based and fair.

---

## 4. Camera Architecture & Cinematography

> **Sakurai's Golden Rule of Game Cameras:** Playability and clarity ALWAYS beat cinematic vanity. Never let a "cool angle" hide the ball, floor, or incoming danger.

- **Cinemachine / Virtual Camera Stack:** Author distinct purpose-built cameras (`Gameplay`, `Serve/Aim`, `Helmet/Eyes`, `Replay`, `Celebration`) driven by priorities and automatic eased blends.
- **Camera Damping / Smoothing (`SmoothDamp`):** Spring-damped follow eliminating micro-jitter while preserving responsiveness.
- **Camera Deadzone & Soft Zone:** Central screen box where minor player shifts do not drag the camera, eliminating nervous wobble.
- **Camera Lead / Look-Ahead:** Shifting framing ahead in the direction of velocity or aim so the player sees upcoming obstacles/balls early.
- **Target Group Camera:** Dynamically tracking and zooming to keep multiple key points inside safe screen margins (e.g., near player + racket + ball + far opponent).
- **Spring Arm & Camera Collision:** Sweeping a sphere from target to camera so geometry pushes the camera cleanly inward instead of clipping inside walls.
- **Occluder Dithering / Dynamic Sidestep:** Fading foreground pillars or sliding a first-person Eyes camera subtly sideways when equipment (like a raised bat) crosses the center sightline.
- **FOV Kick & Dolly Zoom:**
  - *FOV Kick:* Widening FOV `+5 to +12 deg` during sprints/boosts/big hits for instant rush of speed.
  - *Dolly Zoom (Perspective Framing):* Moving camera distance inversely as FOV changes so the subject stays the exact same screen size while background compression shifts dramatically!
- **Camera Framing Modes:** First-Person/Helmet POV, Over-the-Shoulder (OTS), Third-Person Chase, Broadcast Sports Camera, Side-Scroller, Isometric/Orthographic.
- **180-Degree Rule (Screen Direction Continuity):** Never flip across the line of action mid-control so left/right inputs stay spatially consistent.
