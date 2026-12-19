# 03. Lighting, Shadows, Reflections, Ray Tracing, Atmosphere & Water

Use this manual whenever a scene looks flat, plastic, muddy, overexposed, ungrounded, or lacks cinema-grade depth and realism. Lighting + Shadows + Atmosphere account for ~80% of what people call "AAA graphics".

---

## 1. Core Rendering & Global Illumination (GI)

- **PBR (Physically Based Rendering) & Linear Color Space:** Calculating light in mathematically linear space (never legacy gamma space!) so bright lights, bounces, and smooth falloffs behave like real cameras instead of muddy cartoon gradients.
- **HDR Rendering:** Keeping light values above `1.0` internally (e.g., sun at `100,000 lux`, floodlights at `8.0`) before **Tone Mapping** converts them cleanly for monitors.
- **Global Illumination (GI) & Multi-Bounce Indirect Light:** Simulating light bouncing off walls, floors, and grass into shaded crevices. Creates **Color Bleeding** (red clay bouncing warm orange onto white shoes; green grass bouncing subtle green onto pads).
- **Baked GI & Lightmaps:** Pre-calculating static indirect light and soft shadows offline into textures. Fastest runtime cost and gorgeous for static arenas, stadiums, and interiors.
- **Light Probes & Irradiance Volumes:** Invisible 3D sample grids placed throughout playable space so moving characters pick up accurate baked bounce lighting as they run around.
- **Real-Time GI Techniques (Know Which One Matches Your Hardware!):**
  - *DDGI (Dynamic Diffuse GI Probes):* Dynamic ray-updated irradiance probe grid for smooth moving bounce light.
  - *Lumen-Style Hybrid GI / Radiance Cache / Surfel GI:* Multi-stage software + hardware ray caches for real-time open-world bounce light (desktop/console).
  - *SSGI (Screen-Space GI):* Cheap bounce light computed from pixels currently on screen (good enhancement, misses off-screen walls).
  - *Voxel GI (VXGI):* Approximates bounce light in a 3D voxel grid around the camera.
- **Spherical Harmonics (SH) Lighting:** Ultra-compact mathematical representation of ambient direction-dependent light used inside Light Probes and Skylights.
- **IBL (Image-Based Lighting) & HDRI Environment Lighting:** Wrapping a High Dynamic Range 360-degree sky/studio image around the world so every surface receives authentic sky ambient light and glossy reflections automatically.
- **Sky Light & Skylight Occlusion:** Ambient light pouring down from the sky hemisphere, darkened cleanly under roofs, stadium pavilions, bridges, and overhangs.

---

## 2. Direct & Cinematic Lighting Vocabulary

- **Physical Sun & Sky + Physically Based Light Units (Lux, Lumens, Candela):** Measuring sun brightness in **Lux** (`~100,000` bright noon, `~10,000` overcast), bulbs in **Lumens**, and spotlights in **Candela**, paired with **Kelvin Color Temperature** (`2700K` warm indoor tungsten, `5500K` daylight, `7000-10000K` cool blue sky shade).
- **Light Types:** *Directional Light* (sun/moon), *Point Light* (bulb), *Spot Light* (floodlight/flashlight), *Rect / Area Light* & *LTC (Linearly Transformed Cosines) Area Lights* (soft rectangular stadium boards, windows, neon panels).
- **IES Light Profiles:** Real-world manufacturer light distribution patterns giving spotlights authentic rings, falloffs, and optical scallops instead of boring uniform cones.
- **Light Functions / Gobos / Cookies:** Projecting grayscale patterns through a light (window blinds, leafy tree canopies, stadium roof trusses) for instant cinematic texture.
- **Practical Lights & Motivated Lighting:** Making every bright light in a scene visibly come from a believable in-world fixture (floodlight towers, lamps, glowing screens) so lighting feels natural, never floating randomly.
- **Three-Point Lighting (Key, Fill, Rim) & Bounce Cards:**
  - *Key Light:* Primary directional light defining shadow direction and form.
  - *Fill Light / Bounce Card:* Soft opposite-side ambient lift keeping shadows readable and cool-tinted, never flat pitch black.
  - *Rim Light:* Backlight tracing a crisp bright silhouette around characters so they pop off the background.
- **Light Portals:** Marking doorways and windows so the lighting solver focuses bounce energy cleanly through openings into dark rooms.
- **Clustered / Tiled Lighting, ReSTIR & MegaLights-Style Stochastic Lighting:** Modern GPU techniques dividing the screen into 3D clusters/tiles or sampling lights probabilistically so scenes can support hundreds or thousands of real-time dynamic lights cleanly.
- **Emissive Lighting:** Surfaces glowing with HDR brightness (LED perimeter boards, scoreboards, lasers, stadium lamps).
- **Light Leaking Prevention:** Ensuring wall thickness, probe placement, and shadow bias prevent bright sun/lights from bleeding through solid walls into dark interiors.
- **Time-of-Day Lighting:** Shifting sun angle, Kelvin warmth, shadow length, sky haze, and practical floodlights smoothly across Morning / Noon / Golden Hour / Dusk / Night.

---

## 3. Shadows & Occlusion Vocabulary

- **Shadow Maps & Cascaded Shadow Maps (CSM) + Cascade Blending:** Rendering depth from the sun's view; CSM slices the camera frustum into near/mid/far shadow textures so close shadows stay razor sharp, with smooth blends across slice boundaries.
- **Virtual Shadow Maps (VSM):** Ultra-high-resolution tiled shadow maps (Unreal 5 / high-end desktop) for crisp pixel-accurate shadows everywhere.
- **PCF vs PCSS Soft Shadows:**
  - *PCF (Percentage-Closer Filtering):* Uniformly softens shadow edges.
  - *PCSS (Percentage-Closer Soft Shadows):* Real-world contact hardening - shadows stay razor sharp right where a foot touches the floor and soften naturally further away!
- **Contact Shadows & Screen-Space Shadows:** Fine short-range ray-marched shadows capturing tiny gaps (shoes on clay, fingers on racket, blades of grass) that coarse shadow maps miss.
- **Capsule Shadows & Distance Field Shadows:** Ultra-cheap soft grounding shadows underneath moving characters (huge win on mobile/WebGL!).
- **Cloud Shadows:** Gently scrolling cloud shadow textures across giant fields/landscapes so outdoor daylight feels alive.
- **Shadow Bias / Slope Bias / Shadow Acne / Peter Panning:**
  - *Shadow Acne:* Ugly shimmering stripes across lit surfaces (bias too low).
  - *Peter Panning:* Shadows floating detached from feet/poles (bias too high; fix with Normal/Slope Bias!).
- **Ambient Occlusion (AO): SSAO, HBAO+, GTAO, RTAO, Distance Field AO, Baked AO:** Darkening tight corners, creases, and contact seams where ambient sky light is blocked. *GTAO* (Ground-Truth AO) and *HBAO+* look far cleaner than basic *SSAO*; *Baked AO* is free at runtime for static meshes!
- **Specular Occlusion, Bent Normals & Micro-Shadowing:** Stopping shiny reflections from glowing unrealistically inside dark shaded crevices, tilting ambient lookups toward open sky (Bent Normals), and shading tiny normal-map cavities (Micro-Shadowing).

---

## 4. Reflections, Ray Tracing & Path Tracing

- **Reflection Probes / Reflection Captures & Box-Projected (Parallax-Corrected) Cubemaps:** Pre-baked 360-degree environment captures placed in rooms/arenas; box-projection fixes distortion so indoor floors and glass align properly with walls.
- **SSR (Screen-Space Reflections), Hi-Z SSR & Stochastic SSR:** Real-time glossy reflections computed by marching rays across the screen depth buffer (looks awesome on puddles, polished courts, metal; breaks when the reflected object goes off screen).
- **Planar Reflections:** Mirror-accurate reflection rendered from a flipped camera onto a flat water surface or polished indoor floor (expensive, pixel-perfect).
- **Hybrid Reflections (SSR + Ray-Traced + Probe Fallback):** Using cheap SSR where visible, falling back to Ray-Traced reflections or Reflection Probes when off-screen so puddles never show ugly black cutouts.
- **Hardware Ray Tracing & Ray Queries (Inline Ray Tracing):** Shooting true 3D rays on GPU through a **BVH (Bounding Volume Hierarchy)** split into **BLAS** (per-mesh geometry) and **TLAS** (scene instances) for **RTGI**, **RT Reflections**, **RT Shadows**, **RT Translucency**, and **RT Caustics**.
- **Path Tracing:** Offline or high-end multi-bounce Monte Carlo light simulation using **Importance Sampling**, **Next-Event Estimation (NEE)**, and **Russian Roulette** termination - the gold standard for photoreal baking and lookdev reference.
- **Denoising (SVGF / A-Trous / NRD) & Blue Noise Sampling:** Cleaning noisy low-sample ray-traced frames smoothly across time using blue-noise dithering patterns that look organic instead of blocky.

---

## 5. Atmosphere, Sky, Weather & Water

- **Physical Sky Atmosphere (Rayleigh & Mie Scattering):** Simulating sunlight scattering off air molecules (**Rayleigh** = blue sky & red sunsets) and aerosols/dust (**Mie** = bright glowing halo around the sun/floodlights).
- **Aerial Perspective:** Distant objects gradually losing contrast and shifting toward atmospheric sky color - the fastest way to make worlds feel vast and deep.
- **Height Fog & Exponential Height Fog:** Denser mist hugging low ground/valleys/stadium floors while skies stay crisp above.
- **Volumetric Fog / Froxel Fog & Participating Media:** 3D voxelized fog aligned to the camera frustum so headlights, torches, and stadium floodlights cast real 3D glowing cones and **God Rays / Light Shafts / Crepuscular Rays**!
- **Volumetric Clouds & Sky Dome / Star Field / Moonlight:** True 3D ray-marched clouds or crisp HDR sky domes with motivated cool moonlight for night arenas.
- **Weather Systems (Rain, Rain Streaks, Splashes, Snow, Wind, Dust/Haze, Heat Shimmer):** Layered environmental motion making static scenes breathe.
- **Water Rendering & Physics:**
  - *FFT Ocean / Gerstner Waves:* Realistic rolling swells (drive floating hulls/boats from the exact same broad wave math; keep tiny ripples in shading!).
  - *Depth-Based Water Color, Underwater Scattering/Absorption & Refraction:* Shallow water stays clear turquoise/amber; deep water absorbs red light first and turns rich navy.
  - *Flow Maps, Shoreline Waves, Foam/Whitecaps, Shoreline Wetness & Water Caustics:* Animated directional flow, soft depth-fade foam where water touches solid shores, darkened glossy wet borders, and dancing refracted light patterns underwater.
