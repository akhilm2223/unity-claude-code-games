# 00. Plain-English to Pro Game-Dev Translator & Symptom Diagnostic Matrix

Start here whenever a creator describes what they feel, notice, or dislike in everyday language. Every row gives:
1. **Everyday phrase / symptom**
2. **Exact pro game-dev terms** (what the AI/engine needs to hear)
3. **Cheapest local diagnostic test & fix** (test before buying or regenerating assets!)
4. **Deep reference manual** (`01` to `09`)

---

## 1. Visuals, Lighting, Scale & "Looks Fake / Plastic / Cheap"

| When you say or notice... | Pro game-dev terms | Cheapest local test & real fix | Ref |
|---|---|---|---|
| "It looks like a default Unity / student game" | **PBR Roughness Variance**, **ACES / AgX Tonemapping**, **Linear Color Space**, **Baked GI + Light Probes**, **SSAO**, **Aerial Perspective / Fog** | Turn on Linear Color + ACES/AgX tone mapping, add Roughness maps so surfaces aren't uniformly shiny, add SSAO contact shadows, Light Probes, and subtle distance fog. | `03`, `04` |
| "Everything looks plastic or weirdly shiny" | **Roughness / Smoothness Map**, **Microfacet GGX BRDF**, **Metallic Workflow**, **Wet vs Dry Roughness Contrast** | Never use one flat roughness slider for an entire floor or character. Put dry and wet/scuffed patches side by side; keep non-metals (`skin, grass, cloth, wood, stone`) at `Metallic = 0`. | `04` |
| "The world looks like a toy miniature" | **Camera Eye Height**, **Scale Reference (Doorway/Human)**, **Focal Length / FOV**, **Depth of Field (DoF)**, **Ground Speed Parallax** | Put a real 1.8 m human and 2.1 m doorway in the shot, match horizon height to real eye level, widen/normalize focal length, turn off heavy tilt-shift blur, and re-check. | `04`, `06` |
| "It looks fine up close but wrong from play distance" | **Thumbnail Silhouette Check**, **Value Hierarchy**, **Negative Space**, **Macro Variation**, **Texel Density** | Shrink the player-camera screenshot to thumbnail size in grayscale; fix the 5 largest shapes and contrast gaps before touching tiny props. | `06`, `09` |
| "Characters look pasted on / floating over the floor" | **Contact Shadows**, **SSAO / GTAO**, **Capsule Shadows**, **Blob Shadow Decal**, **Foot IK**, **Light Probes** | Add SSAO or a grounded soft shadow directly under feet/shoes and bake Light Probes so dynamic characters receive colored floor bounce light. | `03`, `05` |
| "The character blends into the background" | **Rim Lighting**, **Fresnel**, **Value Contrast**, **Silhouette Readability**, **Sightscreen / Negative Space** | Add subtle backlight or Fresnel edge rim on the character shader; push background value/saturation slightly cooler or lower contrast than the hero. | `03`, `04` |
| "Shadows look jagged, striped, or detached from feet" | **Cascaded Shadow Maps (CSM)**, **PCF / PCSS Soft Shadows**, **Shadow Acne**, **Peter Panning**, **Shadow Bias / Slope Bias** | Tighten CSM near-camera splits, enable PCF/PCSS soft filtering; raise bias slightly to stop striped flickering (acne), lower bias / use Normal Bias if shadows detach from feet (Peter Panning). | `03` |
| "Two flat surfaces flicker through each other" | **Z-Fighting**, **Depth Buffer Precision**, **Near Clip Plane**, **Polygon Offset / Deferred Decals** | Raise camera Near Clip Plane (`0.01 -> 0.15+`), separate coplanar meshes by a few millimeters, or project surface marks with Deferred Decals. | `04` |
| "Everything turned bright pink / magenta" | **Broken Shader / Render Pipeline Mismatch (URP vs Built-in / Stripped Shader)** | Convert materials to the active pipeline's Lit shader, or move runtime-loaded shaders into `Resources` / Always Included Shaders so WebGL/mobile builds don't strip them! | `04`, `08` |
| "Floors, grass, or walls look obviously repeated/tiled" | **Texture Bombing / Stochastic Anti-Tiling**, **Macro Variation Map**, **Detail Normal Maps**, **Vertex / Height Blending**, **Wear Masks** | Blend a low-frequency macro patch map (`+/- 3-5%` color/roughness) or stochastic anti-tiling shader over the repeating tile, plus localized wear/grime masks. | `04` |
| "The street or stadium feels copy-pasted" | **Modular Variation**, **Roofline / Skyline Silhouette**, **Address Seed Variation**, **Set Dressing** | Vary a small set of facades, heights, signage, and crowd clothing/poses by index while keeping navigation landmarks recognizable. | `06` |
| "Grass, trees, or water look frozen and dead" | **Vertex Wind (Trunk/Branch/Leaf)**, **Pivot Painter**, **Grass Interaction**, **Gerstner / FFT Waves**, **Flow Maps**, **Foliage Translucency** | Add hierarchical GPU vertex wind sway + leaf backlighting translucency on foliage; separate broad wave motion from fine scrolling normal ripples on water. | `03`, `04` |
| "Night stadium or neon lights don't pop" | **HDR Emissive Materials**, **Selective Bloom (Threshold > 1.0)**, **Volumetric Froxel Fog**, **God Rays / Light Shafts**, **EV100 Exposure** | Push lights/LEDs into HDR emissive above `1.0`, set Bloom threshold `>= 1.0` so white jerseys don't glow, add subtle volumetric haze/light cones and cool-shadow/warm-highlight grading. | `03`, `04` |
| "Distant trees/cliffs look like flat cardboard" | **Aerial Perspective**, **Exponential Height Fog**, **Parallax Depth Layers**, **Octahedral Impostors**, **LOD / HLOD** | Separate near, mid, and far silhouettes; tint distant layers smoothly into sky haze; reserve full 3D geometry for objects the player can circle or touch. | `03`, `04` |
| "Textures look blurry at angles or shimmer in motion" | **Anisotropic Filtering (8x-16x)**, **Mipmapping**, **Specular Anti-Aliasing**, **TAA / MSAA / SMAA**, **Temporal Stability** | Enable 8x-16x Anisotropic Filtering on courts/pitches/roads, keep mipmaps on, enable Specular AA to stop bright sparkles, and pick MSAA (crisp stylized) or TAA/SMAA (dense detail). | `04` |
| "The boat/ball/prop looks disconnected from the water or ground" | **Single-Source Physics Coupling**, **Support Plane Sampling**, **Contact Marks / Decals**, **Terrain Blending** | Drive object motion from the same broad waves/ground height function as the surface shader; keep tiny ripples in shading only; stamp scuffs/skids where real contact occurs. | `03`, `05` |
| "Make it look like Pixar / Zelda / Anime / Photoreal" | **Stylized PBR + SSS + ACES** (Pixar), **Cel/Toon Ramp + Rim + Outline** (Zelda/Anime), **PBR + GI + Photogrammetry + Physical Camera** (Photoreal) | Lock one cohesive style Bible and reference still before generating or buying assets; judge every asset in the actual game camera under the game's lighting. | `04`, `09` |

---

## 2. Game Feel, Controls & "Feels Weak / Floaty / Unfair"

| When you say or notice... | Pro game-dev terms | Cheapest local test & real fix | Ref |
|---|---|---|---|
| "Hitting, swinging, or shooting feels weak / weightless" | **Game Feel / Juice**, **Hitstop**, **Impact Frame**, **Trauma Camera Shake**, **Layered Foley + Sub-Bass**, **Trail Ribbon**, **Hit Flash** | Inspect the 3 frames around contact (before, at, after). Stack: short hitstop (`8-24 ms` reactive sports; `40-100 ms` melee), decaying Perlin trauma shake, directional burst particles, layered transient+body SFX. | `02`, `07` |
| "Controls feel laggy or swallow my presses" | **Input Latency / Input-to-Photon**, **Input Buffering**, **Jump Buffering**, **Animation Canceling**, **Early Recovery Window** | Sample inputs in `Update`, buffer presses `80-150 ms` ahead of window opening, and allow canceling late recovery frames into the next move. | `02` |
| "Jumping feels unfair at edges or floaty like the moon" | **Coyote Time**, **Variable Jump Height**, **Fall Gravity Multiplier**, **Apex Hang Time**, **Fast Fall** | Allow jump `80-120 ms` after leaving a ledge; cut upward velocity on early release; boost falling gravity `1.8x-2.5x`; slightly soften gravity at the jump peak. | `02` |
| "I clip my head on ceilings or snag on stair edges" | **Corner Correction**, **Ledge Forgiveness**, **Step-Up / Step Offset**, **Slope Handling** | Nudge the character smoothly around barely-clipped ceiling corners, auto-step low curbs (`<= 0.3 m`), and project movement onto slope normals so walking downhill doesn't bounce. | `02` |
| "Movement feels slippery like ice" | **Acceleration / Deceleration Curves**, **Ground Friction**, **Counter-Steer Snapping**, **Momentum Preservation** | Ramp up to top speed in `0.08-0.15 s`, double braking force on direction reversal, and preserve momentum cleanly across jumps/dashes. | `02` |
| "Players barely miss and feel cheated" | **Aim Assist**, **Target Magnetism**, **Generous Hitbox / Forgiving Hurtbox**, **Sweet-Spot Window** | Make player attack hitboxes slightly larger than visuals, player hurtboxes slightly smaller, and bend near-miss shots subtly toward valid play zones while keeping genuine misses real misses! | `02`, `05` |
| "Big moments (sixes, aces, KOs) don't feel epic" | **Slow-Motion Ramp (`Time.timeScale`)**, **Procedural Impact Frame**, **FOV Kick**, **Cinematic Cutaway**, **Audio Ducking + Crowd Swell** | Drop time scale smoothly (`0.2x-0.35x` for `0.35-0.6 s`, scaling `fixedDeltaTime` too!), punch FOV, trigger 1-frame impact shader/flash, swell crowd + stinger on unscaled time. | `02`, `07` |
| "Getting hit feels cheap / unpredictable" | **Telegraphing**, **Anticipation Wind-Up**, **Startup/Active/Recovery Frames**, **Audio Warning Cue** | Add a clear `0.3-0.6 s` readable silhouette wind-up + glint + rising sound cue before the active hitbox turns on. | `02`, `05` |
| "Shots or actions feel repetitive" | **Velocity-Scaled Feedback**, **Pitch/Volume Randomization + Round-Robin**, **Shot Variation Matrix**, **Combo Escalation** | Cycle 3-5 SFX clips with `+/- 8%` pitch variance, scale particles/shake/power by timing grade (`Early / Good / Perfect`), and vary animations by height, reach, and balance. | `02`, `07` |

---

## 3. Camera & Framing

| When you say or notice... | Pro game-dev terms | Cheapest local test & real fix | Ref |
|---|---|---|---|
| "Camera jitters or makes me motion sick" | **Camera Damping (`SmoothDamp`)**, **Deadzone & Soft Zone**, **Rigidbody Interpolation Sync**, **Cinemachine** | Match camera update tick to interpolated physics (`LateUpdate` + `Rigidbody.Interpolation`), add a central deadzone, smooth rotation damping, and keep horizon level. | `02` |
| "Camera clips into walls or my own arm/bat blocks the view" | **Spring Arm / Camera Collision**, **Occluder Dithering**, **Dynamic Lateral Offset**, **Helmet/Eyes Cam Clearance** | SphereCast behind the player to pull camera in on obstacle hit, dither foreground blockers, or slide first-person eyes camera cleanly clear of raised bats/equipment. | `02` |
| "I can't see where the ball or road is going" | **Look-Ahead / Camera Lead**, **Target Group Framing**, **Broadcast Framing**, **Vertical FOV Calibration** | Lead camera slightly along velocity vector or frame player + ball together with a Target Group; audit portrait AND landscape framing across full rallies! | `02`, `09` |
| "Camera cuts feel harsh or flip my controls" | **Ease-In-Out Camera Blend**, **Virtual Camera Priority**, **180-Degree Rule (Screen Direction Continuity)** | Blend virtual cameras over `0.3-0.7 s` with smoothstep and never invert left/right player controls across an abrupt cut. | `02` |
| "Speed doesn't feel fast" | **Dynamic FOV Kick**, **Dolly Zoom**, **Close Foreground Parallax**, **Motion Trails / Speed Lines**, **Per-Object Motion Blur** | Widen FOV `+6 to +12 deg` at high speed, place close foreground objects passing near camera edges, and add crisp ribbon trails. | `02`, `04` |

---

## 4. Characters, Animation & Physics

| When you say or notice... | Pro game-dev terms | Cheapest local test & real fix | Ref |
|---|---|---|---|
| "The character stops/starts like a robot" | **Blend Trees / Blend Spaces**, **Motion Matching**, **Cross-Fade Transitions**, **Follow-Through** | Blend Idle -> Walk -> Sprint smoothly by speed/velocity; use `0.1-0.2 s` cross-fades; add brief deceleration/braking poses. | `05` |
| "The character slides across the floor (moonwalking)" | **Foot Sliding**, **Root Motion**, **Stride Phase Sync**, **Foot Planting IK** | Compare ground speed vs authored stride distance on a plain mannequin first; sync playback speed to travel distance or use Root Motion + Foot IK locks during stance. | `05` |
| "Limbs twist, tear, or break on WebGL / mobile" | **Skin Weights (`FourBones` vs `TwoBones`)**, **Weight Painting**, **Retargeting / Bind Pose**, **Quaternion Sign Flip** | Check `QualitySettings.skinWeights = SkinWeights.FourBones` (WebGL/mobile often default to 2 bones, dropping 30%+ weights!); compare plain rig vs dressed rig side by side. | `05`, `08` |
| "The character can't swing or aim while running" | **Avatar Mask**, **Animation Layers**, **Additive Animation** | Put legs/locomotion on Base Layer and upper-body swing/aim/react on a masked Upper Body or Additive Layer. | `05` |
| "Hands miss the bat, racket, or door handle" | **Two-Bone Hand IK**, **Grip Socket Calibration**, **Motion Warping**, **Contact Frame Audit** | Pause before, at, and after contact from profile & reverse views; align hand socket + grip offset and snap contact with Hand IK / Motion Warping. | `05`, `09` |
| "Hair, jersey, or cape looks frozen solid" | **Secondary Motion**, **Spring Bones**, **Cloth Simulation**, **Groom / Strand Hair** | Use lightweight Spring Bones on hair/scarves/tails (fast on mobile/WebGL) and reserve full cloth sim for desktop hero moments. | `05` |
| "Fast ball or bullet passes straight through the bat/wall" | **Tunneling**, **Continuous Collision Detection (CCD)**, **Swept SphereCast**, **Fixed Timestep** | Enable `ContinuousDynamic` CCD or sweep a SphereCast from `prevPos` to `currPos` every `FixedUpdate`; run ball flight & contact on one shared clock! | `05` |
| "Ball bounce or curve feels fake" | **Restitution**, **Surface Friction**, **Linear/Angular Drag**, **Magnus Effect**, **Ballistic Arc Solver** | Tune surface-specific restitution & friction (clay vs grass vs hard court) and compute aerodynamic spin lift/curve via Magnus force `cross(spin, velocity)`. | `05` |
| "Webcam swings go to the wrong side (left/right flipped)" | **Mirrored Camera Space vs World Space**, **Handedness Calibration**, **Confidence & Cooldown Thresholds** | Explicitly normalize selfie-mirror flip, verify left/right handedness with real front-facing footage, and reject low-confidence / empty-room ghost hits. | `05`, `09` |
| "Generated character loses their face or outfit between angles" | **Style Consistency Lock**, **Turnaround Reference Sheet**, **Asymmetric Landmark**, **Single Approved Sheet** | Lock one approved front/side/back sheet with clear landmarks before generating 3D meshes; test the unseen back face under one moving light before importing. | `05`, `09` |

---

## 5. Level Design, AI, Encounters & Multiplayer

| When you say or notice... | Pro game-dev terms | Cheapest local test & real fix | Ref |
|---|---|---|---|
| "Players don't know where to go or miss the exit" | **Sightlines**, **Weenies / Landmarks**, **Golden Path**, **Breadcrumbing**, **Lighting Contrast**, **Affordances / Signifiers** | Watch a fresh player without hints; light the exit brighter than dead ends, remove competing visual noise, and frame the landmark on arrival. | `06`, `09` |
| "The world feels empty and lifeless" | **Ambient Life**, **Environmental Storytelling**, **Grouped Crowd Reactions**, **Points of Interest (POI) Density** | Give background NPCs simple destinations, gaze tracking toward the ball/action, and staggered group reactions instead of frozen statues. | `06` |
| "Bots feel dumb, robotic, or unfairly omniscient" | **NavMesh**, **FSM / Behavior Tree / Utility AI**, **Steering / Intercept**, **Human Reaction Delay**, **Error Cone**, **DDA** | Remove frame-0 future-input peeking; add `180-350 ms` human reaction time, bounded aim scatter, and tactical adaptation based on player history. | `06` |
| "Online 1v1 feels laggy, teleports, or drops mid-match" | **Client-Side Prediction**, **Server Reconciliation**, **Entity Interpolation**, **Rollback Netcode**, **Jitter Buffer**, **Reconnect Grace Window** | Predict local input immediately, interpolate remote players over `50-100 ms`, add heartbeat + reconnect grace across Wi-Fi/mobile switches, and backfill bots if matchmaking stalls. | `06` |

---

## 6. UI, Onboarding & Audio

| When you say or notice... | Pro game-dev terms | Cheapest local test & real fix | Ref |
|---|---|---|---|
| "People open the game and leave before playing" | **FTUE (First-Time User Experience)**, **Time-to-First-Fun (<5s)**, **Teach by Doing**, **Onboarding Friction** | Drop players straight into a playable first shot/action in 1 tap (first round = tutorial); move sign-up walls *after* the first fun moment. | `07` |
| "UI gets cut off or overlaps on sideways phones" | **Safe Area (`Screen.safeArea`)**, **9-Slice**, **Responsive Canvas Scaler**, **Landscape Phone Layout (`844x390`)**, **SDF Fonts** | Always test both portrait (`390x844`) and landscape (`844x390`) phone viewports; anchor inside `SafeArea` and use TextMeshPro SDF fonts. | `07`, `09` |
| "Menus feel cluttered or confusing" | **Visual Hierarchy**, **Progressive Disclosure**, **Hick's Law**, **Fitts's Law**, **Information Scent**, **Diegetic / Spatial UI** | Cut choices per screen to <= 3 primary actions; make primary buttons big/reachable; push in-play cues into world-space Spatial/Diegetic indicators. | `07` |
| "Every sound is there yet the game feels dead" | **Foley Layering (Transient+Body+Tail)**, **Spatial Audio / HRTF**, **Occlusion**, **Convolution Reverb**, **Audio Ducking**, **Anticipation Silence** | Mute music and listen blind! Drive hit sound from real string/bat contact + velocity; add room/stadium reverb, duck crowd on big hits, and randomize pitch `+/- 8%`. | `07`, `09` |

---

## 7. Performance, Bugs & Shipping

| When you say or notice... | Pro game-dev terms | Cheapest local test & real fix | Ref |
|---|---|---|---|
| "Runs smoothly on PC, lags on phones or browser" | **Frame Budget (`16.6 ms`)**, **Draw Calls**, **SRP Batcher**, **GPU Instancing**, **Overdraw**, **Fill-Rate / Render Scale**, **ASTC/ETC2 Compression** | Profile on a real phone (emulators lie!); cap mobile pixel ratio/render scale, cut transparent particle overdraw, instance crowds/grass, and strip desktop-only post passes on mobile. | `08`, `09` |
| "Smooth mostly, then randomly hitches for a split second" | **p99 / 1% Low Frame Pacing**, **GC Allocation Spike**, **Shader Precompilation / PSO Cache**, **Object Pooling**, **Async Loading** | Profile p95/p99 (never just average FPS!); eliminate `new`/LINQ/strings inside `Update()`, pool recurring objects, and pre-warm shaders on load. | `08` |
| "Web build takes forever to load or breaks on tap" | **Build Size Budget**, **Brotli/Gzip**, **Texture Max Size**, **WASM Exceptions / JSPI**, **Audio Unlock Gesture** | Audit textures & meshes (the biggest size lever), cap non-hero textures to `512-1024 px`, test cold load in Chrome + Safari mobile, and unlock Web Audio on first user tap. | `08`, `09` |
| "Yesterday's version felt better and I don't know why" | **Bisecting Regressions**, **Golden / Snapshot Tests**, **A/B Matched Captures**, **Recoverable Checkpoint** | Run the exact same input sequence from the same start state in both builds, find the first diverging frame, and isolate the single changed cause. | `09` |
| "Works on my PC, crashes on someone else's machine" | **Cold Launch Test**, **Relative Paths / Case Sensitivity**, **Run In Background**, **Shader Stripping**, **Clean Directory Test** | Launch the packaged build from a separate clean folder outside the editor with default settings (and offline if sold as offline). | `09` |
