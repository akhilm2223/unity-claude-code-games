# 08. Performance, Profiling & Multi-Engine Subsystem Map

Use this manual whenever a game drops frames, hitches randomly, heats up phones, bloats WebGL load times, or when mapping a game-dev concept to the native subsystem of your engine.

---

## 1. World-Class Performance & Profiling Vocabulary

> **Golden Rule:** Profile first on **real target hardware** (emulators lie about speed!), disable one subsystem at a time to isolate the bottleneck, and track **p95 / p99 / 1% lows** - average FPS hides terrible micro-stutters!

### Frame Budgets & Bottlenecks
- **Frame Budget:** Total CPU + GPU time per frame:
  - `60 FPS` = **`16.67 ms`** | `30 FPS` = **`33.33 ms`** | `120 FPS` = **`8.33 ms`**
- **Frame Pacing & Percentile Frame Times (`p99` / `1% lows`):** Even 60 FPS average feels horrible if 1 frame every second spikes to 50 ms (**Hitches / Stutter**). Smooth consistent pacing beats erratic peaks.
- **Bottleneck Classification:**
  - *CPU-Bound:* Too many draw calls, heavy scripts/AI/physics ticks, or GC spikes.
  - *GPU-Bound:* Too many triangles, expensive fragment shaders, heavy shadows/GI.
  - *Fill-Rate / Bandwidth-Bound:* Huge transparent **Overdraw** or rendering at raw 3x Retina phone resolution.
- **Thermal Throttling:** Phones run fast for 60 seconds, then overheat and slash clock speeds by 40% if you burn 100% GPU continuously. Always test sustained 5-10 minute phone sessions!

### GPU & Rendering Optimization
- **Draw Calls & State Changes:** CPU commands telling GPU what mesh + shader + material to render. Minimize material switches and separate objects.
- **Batching, Instancing & Modern GPU-Driven Pipelines:**
  - *SRP Batcher (Unity URP/HDRP):* Caches material uniforms on GPU so many objects sharing one shader render blazingly fast.
  - *GPU Instancing / Hierarchical Instanced Meshes:* Renders thousands of identical meshes (grass, stadium seats, spectators, trees) in 1 draw call.
  - *Static Batching:* Combines immovable level meshes sharing one material.
  - *GPU-Driven Rendering, Indirect Draws, Bindless Rendering & Render Graph:* Letting the GPU cull and dispatch geometry directly with minimal CPU involvement and automatic memory/pass scheduling.
- **Culling Stack:**
  - *Frustum Culling:* Skips anything outside camera view cone.
  - *Occlusion Culling & Hierarchical Z-Buffer (HZB / Hi-Z):* Skips objects hidden behind walls or grandstands.
  - *Distance Culling & Small-Object Culling:* Skips tiny distant props contributing <2 pixels.
- **LOD, HLOD & Impostors:** Lowering triangle counts with distance; collapsing far neighborhoods/stands into merged HLODs or flat impostors.
- **Overdraw Reduction:** Never stack 10 full-screen transparent particle quads or hidden UI alpha panels on top of each other - the #1 mobile/WebGL FPS killer!
- **Dynamic Resolution, Upscaling & Variable Rate Shading (VRS):** Lowering internal render scale dynamically when frame times exceed budget (e.g., auto-dropping render scale when FPS dips under 45 on mobile/WebGL) and shading smooth sky/background pixels at lower density (**VRS**).
- **Shader Precompilation / PSO Precaching & Shader Permutations:** Warming up active shader variants during loading screens and stripping unused keyword combinations so players never hit 300 ms mid-gameplay shader compile freezes!
- **Register Pressure, Occupancy & Async Compute:** Keeping shaders lean so GPU threads stay saturated, and overlapping compute/shadow passes alongside main rendering (**Async Compute**).
- **Asset & Texture Compression / Streaming:** Use GPU-native formats (`ASTC` on modern mobile, `BC7` on PC, `ETC2` fallback), cap non-hero textures to `512-1024 px`, enable **Mipmapping**, **Texture Streaming**, and **Brotli/Gzip** for WebGL builds.

### CPU & Memory Optimization
- **Allocation-Free Frames (Zero-GC Update Loops) & Memory Pools / Object Pooling:** Never allocate strings, lists, LINQ queries, or `new` objects inside `Update()` or `FixedUpdate()`. Pre-allocate and recycle via **Object Pools**.
- **Time Slicing & Amortization:** Spreading expensive work (AI path recalcs, crowd updates, procedural spawning) across multiple frames instead of spiking one frame.
- **Job System / Multithreading & Data-Oriented Design (Cache Locality):** Pushing heavy math/physics/skinning off the main thread onto worker cores with compact contiguous arrays.
- **GPU Timers & Profiling Tools:** Always inspect both CPU timeline and GPU frame breakdown (`Unity Profiler + Frame Debugger`, `Unreal Insights`, `Godot Monitors`, `Chrome Performance + renderer.info`).

---

## 2. Multi-Engine Subsystem Translation Map (Use Native Tools!)

| Game-Dev Concept | Unity 6 (Default) | Unreal Engine 5 | Godot 4 | Web (Three.js / WebGPU) | Roblox Studio |
|---|---|---|---|---|---|
| **Data Config** | `ScriptableObject` | `PrimaryDataAsset` / DataTable | `Resource` (`.tres`) | Typed JSON / TS config | `ModuleScript` config |
| **Camera Rig** | `Cinemachine` (`CinemachineCamera`, Impulse, TargetGroup) | `SpringArm` + `CineCamera` + Camera Shake | `Camera3D` + `SpringArm3D` | Damped custom rig + smoothstep | `Camera` + `Spring` module |
| **Input** | New `Input System` (`InputActionAsset`) | `Enhanced Input` | `InputMap` | DOM Pointer/Key/Gamepad + buffer | `UserInputService` / `ContextActionService` |
| **Materials & Shaders** | `URP Lit` + `Shader Graph` / HLSL | Material Graph (Substrate/PBR) | `StandardMaterial3D` + GDShader | `MeshStandardMaterial` / `ShaderMaterial` / TSL | `SurfaceAppearance` (PBR) |
| **Post-Processing** | `URP Volume` (ACES, Bloom, SSAO, Vignette, LUT) | `PostProcessVolume` (Lumen, ACES) | `WorldEnvironment` | `EffectComposer` (ACES, Bloom) | `Lighting` + PostEffect children |
| **Animation & IK** | `Animator` (Blend Trees, Masks) + `Animation Rigging` | `AnimBP` (Blend Spaces, Control Rig, Motion Matching) | `AnimationTree` + `SkeletonIK3D` | `AnimationMixer` + crossFade | `Animator` + `IKControl` |
| **VFX & Trails** | `Particle System` / `VFX Graph` + `TrailRenderer` + `Decal` | `Niagara` + `DecalActor` | `GPUParticles3D` + `Decal` | Instanced particles + ribbon mesh | `ParticleEmitter` + `Trail` + `Beam` |
| **Navigation / AI** | `AI Navigation` (`NavMeshSurface` / `NavMeshAgent`) | `NavMesh` + `Behavior Tree` / `StateTree` | `NavigationRegion3D` + `NavigationAgent3D` | Recast/Grid A* + steering | `PathfindingService` |
| **Audio** | `AudioMixer` (Buses, Snapshots, Ducking) + `AudioReverbZone` | `MetaSounds` + Sound Mixes | `AudioServer` Buses + Effects | Web Audio API Graph | `SoundGroup` + `SoundEffect` |
| **UI & Text** | `UGUI` / `UI Toolkit` + `TextMeshPro` (SDF) + `SafeArea` | `UMG` / `CommonUI` | `Control` / `Container` nodes | HTML/CSS overlay | `ScreenGui` + `UISizeConstraint` |
| **Networking** | Netcode for GameObjects / FishNet / WebSockets | Built-in Replication / Iris | `MultiplayerSpawner` / ENet | WebSockets / WebRTC | Built-in Client-Server `RemoteEvent` |
| **Profiling** | `Unity Profiler` + `Frame Debugger` | `Unreal Insights` + `stat unit/gpu` | `Profiler` + `Monitors` | Chrome DevTools + `renderer.info` | `MicroProfiler` + `Stats` |
