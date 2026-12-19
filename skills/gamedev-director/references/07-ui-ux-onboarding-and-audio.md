# 07. UI / UX, Onboarding (FTUE), Ergonomics & Game Audio

Use this manual whenever new players drop off early, menus feel cluttered or break on mobile, feedback feels unclear, or sound feels flat, repetitive, or harsh.

---

## 1. The 4 Layers of Game UI

1. **Non-Diegetic (Classic HUD):** Flat screen overlay (score bug, timer, pause). Crisp and instant; keep minimal during play (`<= 2-3` clusters!).
2. **Spatial UI:** Floating inside 3D world space (landing ring on pitch, floating `75 M` / `+100` popup, overhead arrow). Keeps the player's eyes on the action!
3. **Diegetic UI:** Physically built into the world (stadium jumbotron scoreboard, watch display, weapon ammo screen, painted court lines). Maximum immersion.
4. **Meta UI:** Full-screen atmospheric feedback without text (heartbeat vignette at low health, edge golden glow when "On Fire", sweat/rain drops on visor).

---

## 2. Onboarding (FTUE), UX Laws & Ergonomics

- **FTUE (First-Time User Experience) & Time-to-First-Fun:** Get a brand-new player executing the core verb within **3 to 5 seconds**. Make the **first playable round the tutorial** (**Teach by Doing**) instead of forcing login screens or walls of text!
- **Visual Hierarchy:** One unmistakable focal point per screen using size, brightness, and contrast.
- **Gestalt Principles:** Grouping related stats by proximity, shared container, and alignment so the brain scans a scoreboard in `0.2 seconds`.
- **Fitts's Law:** Big, close targets are fast and error-free to hit. Make primary mobile/touch actions generous (`>= 44-48 pt`) and inside natural thumb reach!
- **Hick's Law:** Every extra button doubles decision time. Cut menus down to <= 3 clear choices and use **Progressive Disclosure** (show advanced modes/settings only when asked).
- **Recognition Over Recall & Mental Models:** Show visual icons/buttons instead of making players memorize hidden hotkeys; match player intuition (red = danger/out, green/lime = go/perfect, swipe up = hit forward).
- **Information Scent & Wayfinding:** Clear labels, minimap, compass, waypoints, and **Contextual Prompts** (only showing "Press E" when actually within reach!).
- **Consistency / Standards & Focus States (Controller Navigation):** Every menu must work cleanly with mouse, touch, AND keyboard/gamepad D-pad with crystal-clear highlight focus states.
- **Perceived Latency, Optimistic UI & Loading Masking:**
  - *Instant Feedback:* Button press animation + click sound fires on frame 0.
  - *Optimistic UI & Skeleton Screens:* Show immediate responsive states while background requests settle, with **Graceful Degradation** if offline or camera permission is denied.
  - *Loading Masking:* Hide asset loads behind elevators, stadium walkout tunnels, camera pans, or smooth transitions instead of freezing on a dead progress bar.
- **Technical UI Craft:**
  - *9-Slice (Nine-Patch) Sprites:* Stretch panels cleanly without distorting corners.
  - *Safe Area / Overscan (`Screen.safeArea`):* Keep HUD clear of iPhone notches, rounded corners, gesture bars, and TV edges. Always test **landscape phones (`844x390`)** as well as portrait (`390x844`)!
  - *SDF Fonts (TextMeshPro) & Legibility at Distance:* Razor-sharp outlines/scrims at every resolution.
  - *Hit Markers & Micro-Interactions:* Eased spring pop-ins (`1.0 -> 1.25 -> 1.0`), counter roll-ups, crisp confirmation ticks.
  - *Accessibility:* Control remapping, subtitles/captions, colorblind-safe icons (never rely on color alone!), reduced motion / shake toggles.
  - *Localization (L10n):* Keeping UI strings out of hardcoded scripts and leaving ~30% extra horizontal padding for longer translated languages (German/Spanish/etc.).

---

## 3. Game Audio, Spatial Sound & Adaptive Music

Audio is **50% of Game Feel**. Blind-test your game with the screen covered (or muted music) to verify every event reads by ear alone!

- **Foley & 3-Layer Impact Design (Transient + Body + Tail):**
  1. *Transient (`0-20 ms`):* Crisp crack/snap locking exact impact frame.
  2. *Body (`20-150 ms`):* Mid/low punch selling weight and velocity.
  3. *Tail (`150 ms - 2 s`):* Room decay, crowd swell, or metallic ring.
- **Randomized Variation (Pitch, Volume & Round-Robin):** Cycle 3-5 recorded takes with `+/- 5-10%` pitch and `+/- 1-2 dB` volume jitter so repeated footsteps, swings, or gunshots never sound robotic.
- **Velocity / Intensity & Footstep Surface Detection:** Drive SFX volume, low-pass brightness, and clip selection directly from real contact speed, mishit offset, and surface type (clay slide grit vs grass skids vs wood floor).
- **Spatial Audio, HRTF & Ambisonics:** Full 3D directional positioning (including behind/above/below on headphones via **HRTF** - Head-Related Transfer Function, and rotating 360-degree **Ambisonic** ambient beds).
- **Attenuation Rolloff & Doppler Effect:** Smooth distance volume + high-frequency dropoff, plus subtle pitch shift as fast balls/cars whip past the camera (**Doppler Effect**).
- **Audio Occlusion & Obstruction:** Muffling sounds with a low-pass filter when behind walls, doors, or ceilings (walk from outdoors into a tunnel and *hear* the roof!).
- **Reverb Zones & Convolution Reverb:** Applying realistic room/stadium impulse responses dynamically as the player moves between open air, locker rooms, and tunnels.
- **Dynamic Mixing, Audio Mixer Buses, Ducking & Snapshots:**
  - Group buses cleanly: `Master -> SFX / Foley / Crowd / Ambience / Commentary / Music / UI`.
  - **Sidechain Ducking:** Automatically dip crowd/music `-4` to `-8 dB` when commentary or a huge impact lands.
  - **Anticipation Silence Dip:** Dip background ambience briefly right before a climax hit so the impact feels massive.
  - **Snapshots:** Cross-fade full EQ/volume presets smoothly (Normal Play -> Slow-Mo Muffled -> Pause Menu -> Victory).
- **Adaptive / Dynamic Music & Stingers:**
  - *Vertical Remixing:* Fade synchronized musical stems (pulse, percussion, strings, brass) up/down seamlessly with match tension.
  - *Horizontal Resequencing:* Transition cleanly on beat boundaries between musical cues (`Intro -> Rally -> Match Point -> Victory`).
  - *Stinger:* Short `1-3 s` musical punch on key milestones.
- **Procedural Audio, Audio LOD & Sound Priority / Voice Limiting:** Synthesizing wind/engine/slide friction procedurally, culling distant sounds smoothly (**Audio LOD**), and capping max simultaneous voices so 50 collisions never clip or distort the mix.
- **Loudness Normalization (LUFS & True Peak):** Master cleanly with a limiter around `-14` to `-16 LUFS` and `<= -1.0 dBTP` so phone speakers and headphones never clip.
