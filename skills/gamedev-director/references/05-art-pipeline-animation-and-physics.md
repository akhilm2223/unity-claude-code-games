# 05. 2D/3D Art Pipeline, Animation, Rigging & Physics

Use this manual when generating/importing 2D or 3D art, fixing stiff or sliding characters, debugging limb glitches, or tuning collision, combat, and sports ball physics.

---

## 1. End-to-End 2D & 3D Asset Production Pipeline

Whether building assets in Blender, buying from the Asset Store, or using AI 3D tools (Tripo, Meshy, Rodin, Patina), world-class devs follow strict gates so art never breaks gameplay:

1. **Concept Art & Style Consistency Lock:** Lock silhouette, palette, proportions, and one asymmetric landmark on an approved reference sheet before modeling.
2. **Character Turnaround & Expression Sheet:** Front, side, and back views at matched scale before building 3D geometry. Never let a mesh invent a random back face unchecked!
3. **2D Production Terms:** *Sprite Sheets* (frame-by-frame animation grids), *Tilesets* (snapping level grids), *9-Slice UI*, *Parallax Scene Layers*.
4. **3D Modeling & Game-Ready Conversion:**
   - *High-Poly Sculpt -> Retopology (Retopo):* Converting dense millions-of-triangles AI/sculpt meshes into clean low/mid-poly game-ready topology (clean edge loops around shoulders, elbows, knees, and faces so joints bend without pinching!).
   - *UV Unwrapping:* Flattening 3D surfaces cleanly onto 2D space with consistent **Texel Density** and zero stretching.
   - *High-Poly-to-Low-Poly Normal & AO Baking:* Transferring fine high-poly sculpted detail onto fast lightweight game meshes via Normal + Ambient Occlusion maps.
   - *Scale, Pivot & Orientation Check:* Confirm real-world meters (`1 unit = 1 m`), feet/hinge at clean local origin (never spinning around mesh center!), forward axis aligned, and back faces solid.
   - *Modular Kits & Trim Sheets:* Reusing shared atlases and snapping kits instead of bespoke bloated meshes.
5. **The Mandatory Mannequin Gate (`GAME.md` Rule):** Always prove movement, swing contact, and grips on a **plain grey mannequin rig first**, then compare the dressed hero side-by-side at identical scale and speed! If both slide, fix animation/root motion; if only the dressed hero breaks, fix bind pose, scale, retargeting, or skin weights!

---

## 2. Character Animation, Rigging & Motion Craft

- **Rig / Skeleton / Control Rig:** Internal bone hierarchy + animator-friendly control handles driving a 3D mesh.
- **Skinning & Weight Painting (`FourBones` Gotcha!):** Mapping how strongly each vertex follows up to 4 bones. *Critical Unity/WebGL/Mobile gotcha:* Some quality presets default to **2 bone weights**, silently dropping 30-40% of limb weights and causing "broken/twisted arms"! Explicitly enforce `QualitySettings.skinWeights = SkinWeights.FourBones` when rigs use 3-4 influences.
- **Animation State Machine & Cross-Fade:** States connected by clean transition rules with smooth blend windows (`0.08-0.25 s`) so transitions never snap harshly.
- **Blend Trees / Blend Spaces (1D / 2D):** Continuously interpolating clips from live speed/direction parameters (`Idle -> Walk -> Run`, directional strafing, shot power/height mixes).
- **Motion Matching:** Modern AAA technique (used in *The Last of Us II*, *For Honor*, sports games) that searches a motion-capture database every frame for the exact pose + trajectory match, eliminating rigid state-machine spiderwebs!
- **Motion Warping:** Subtly adjusting root translation/rotation mid-clip so a character's foot lands squarely on a ledge, a hand lands squarely on a door handle, or a racket meets the exact ball contact point!
- **FK (Forward Kinematics) vs IK (Inverse Kinematics):**
  - *FK:* Rotate shoulder -> elbow -> wrist sequentially.
  - *IK / Full-Body IK / Two-Bone IK:* Pin hands to grips/handles or feet onto uneven stairs/slopes (**Foot Planting IK**) and solve joint rotations backward automatically.
  - *Look-At IK:* Turning head and eyes organically toward the incoming ball, target, or speaker.
- **Avatar Masks & Animation Layers:** Separating lower-body locomotion from upper-body actions (running while swinging/aiming/reloading).
- **Additive Animation:** Layering tiny delta clips (breathing, hit flinch, sprint chest lean + neck counter-pitch, recoil) on top of *any* base animation.
- **Root Motion vs In-Place Animation:**
  - *Root Motion:* Animation clip drives world movement (heavy realistic weight, eliminates foot sliding).
  - *In-Place:* Code drives velocity cleanly (snappier competitive controls; must synchronize stride phase & speed to eliminate **Foot Sliding**!).
- **Retargeting & Video-to-Motion Capture:** Transferring clips onto new skeletons (Humanoid Avatar / IK Retargeter); always audit quaternion flips and sudden single-frame joint jumps (`> 60 deg/frame`) before shipping!
- **Ragdoll, Active Ragdoll & Physical Animation:** Blending live spring-motor physics with authored poses so characters stumble, absorb impact, and recover realistically instead of collapsing like rubber dolls.
- **Secondary Motion (Spring Bones, Cloth Simulation, Groom / Strand Hair):** Automatic bouncy follow-through on hair, capes, jerseys, and straps. Use Spring Bones for mobile/WebGL performance; reserve Cloth/Groom Hair for desktop/console.
- **Facial Animation, Blend Shapes (Morph Targets), Lip Sync, Eye & Skin Shading:** Driven facial expressions (`30-50` morph targets for hero close-ups), corneal eye wet speculars, and SSS skin shaders.
- **Smear Frames:** Deliberate stretched silhouette or swing-arc ribbon on peak 1-2 strike frames so fast swings read smoothly at 30-60 FPS.

---

## 3. Physics, Hit Detection, Combat & Sports Simulation

- **Fixed Timestep (`FixedUpdate` / `fixedDeltaTime`):** Running all simulation & physics on a rock-steady clock (`50-120 Hz`) independent of render FPS, with visual transform **Interpolation** for silky 60-144Hz monitors.
- **Single-Clock, Single-Trajectory Truth:** Never calculate one fake path for the preview/AI and a second physics path for the rendered ball! Draw, collide, preview, and score from **one authoritative state and clock**.
- **Tunneling & CCD (Continuous Collision Detection):** Fast balls/projectiles warping straight through bats or thin walls between frames. Fix with `ContinuousDynamic` CCD or **Swept SphereCast / Sub-stepping** from `prevPos` to `currPos`.
- **Hitbox vs Hurtbox & Forgiving Asymmetry:**
  - *Hitbox:* Active strike volume (blade edge, bat sweet spot).
  - *Hurtbox:* Vulnerable receiving volume.
  - *Pro rule:* Keep player hitboxes slightly generous and player hurtboxes slightly smaller than visual meshes, while keeping genuine misses clean misses!
- **Startup / Active / Recovery Frames & I-Frames:** Clear 3-phase attack anatomy (`Wind-up -> Contact Window -> Follow-Through`) plus brief Invincibility Frames (`I-Frames`) during dodges or post-hit grace windows.
- **Raycast, SphereCast & CapsuleCast:** Thin line checks (line of sight, ground height) vs thick swept volumes (ball collisions, generous melee checks, camera wall clearance).
- **Solid Collider vs Trigger Volume & Layer Matrix:** Solid physical bounces vs invisible sensor zones (boundary rope, goal line, strike zone), cleanly filtered in the Collision Layer Matrix.
- **Surface Physics (`PhysicMaterial` - Restitution & Friction):**
  - *Restitution (`0..1`):* Bounce elasticity (hard court vs clay vs grass).
  - *Static vs Dynamic Friction:* Tangential skid/grip on bounce or shoe slide.
- **Aerodynamics, Drag & Magnus Effect:**
  - *Linear & Angular Drag:* Air slowdown and spin decay.
  - *Magnus Effect (`F ~ cross(angularVelocity, velocity)`):* Spin-driven trajectory curve (tennis topspin dip, backspin slice float, cricket swing/drift, curveballs).
- **Ballistic Arc / Launch Solver:** Solving exact initial velocity `(vx, vy, vz)` to clear a net/obstacle and land at a target point at a chosen flight time or apex height.
- **Rigid Body vs Soft Body vs Vehicle Physics vs Fracture/Destruction:** Choosing lightweight rigid-body approximations first before heavy soft-body/deformable sims.
- **Coordinate Space & Webcam/Touch Input Calibration:** Strictly guarding World vs Local vs Mirrored Selfie-Camera space, handedness, confidence thresholds, cooldowns, and empty-room false-positive rejection.
