# 04. Materials, Shaders, Post-Processing, Optics, Geometry & VFX

Use this manual whenever surfaces look plastic/tiled/flat, colors feel washed out, edges flicker/ghost, foliage looks dead, or you want cinematic shaders and punchy VFX.

---

## 1. Art Styles & Lookdev Targets

Lock ONE clear visual direction before building assets:
- **Stylized PBR ("Pixar / Rocket League / Overwatch"):** Simplified bold silhouettes, soft clean gradients, warm-vs-cool lighting contrast, subtle SSS on skin, ACES tone mapping. Ages brilliantly and runs smoothly on mobile/WebGL.
- **Photorealistic PBR:** True-to-life roughness/wear variance, scanned/photogrammetry materials, GI, physical camera optics, subtle atmospheric haze.
- **Cel-Shaded / Toon ("Zelda / Genshin / Anime"):** Stepped hard shadow bands, crisp Fresnel rim highlights, optional inverted-hull or depth/normal edge outlines.
- **Low Poly / Isometric Diorama / Voxel / Painterly / Brutalist:** Deliberately stylized geometry or brushstroke shaders where strong silhouettes, color scripting, and lighting carry the visual wow.

---

## 2. Materials, PBR & Surface Shaders

- **BRDF & GGX Microfacet Model + Multi-Scatter Energy Compensation:** The physics formula describing how microscopic surface bumps scatter light; multi-scatter stops rough metals from turning unrealistically dark.
- **Metallic / Roughness Workflow:**
  - *Albedo / Base Color:* True surface pigment with **zero baked shadows or highlights**.
  - *Roughness (or inverted Smoothness) Map:* Controls matte chalk vs shiny wet gloss. *Varied roughness is the #1 secret to killing the "plastic CG" look.*
  - *Metallic Map:* `0` for all dielectrics (skin, grass, clay, cloth, wood, paint); `1` for raw bare metals.
- **Normal Maps & Detail Normal Maps:** Faking crisp micro-surface bumps (leather seams, fabric weave, brushed metal, clay grain) without extra polygons; Detail Normals tile tightly up close.
- **Height Maps, Parallax Occlusion Mapping (POM), Displacement & Tessellation:**
  - *POM:* Shader illusion giving bricks, cobbles, or gravel deep 3D parallax relief on a flat quad.
  - *Displacement / Tessellation / Micro-Displacement:* Subdividing and actually pushing vertices outward for true silhouette depth.
- **Specialized Real-World Material Layers:**
  - *Clear Coat:* Secondary glossy lacquer layer over a base surface (car paint, lacquered helmets, varnished wood, wet puddles).
  - *Sheen:* Soft grazing velvet/peach-fuzz highlight on cloth, jerseys, cotton, and grass!
  - *Anisotropy:* Stretched directional highlights on brushed aluminum, silk, hair strands, or mown grass stripes!
  - *Subsurface Scattering (SSS / Screen-Space SSS):* Light penetrating and glowing warmly inside translucent materials (ears, skin, marble, wax, leaves).
  - *Translucency / Transmission & Two-Sided Foliage Shading:* Light shining *through* thin leaves, nets, glass, or thin cloth.
  - *Thin-Film Iridescence:* Rainbow soap-bubble / oil-slick / visor tint shifting with viewing angle.
  - *Fresnel:* Stronger reflectivity or rim glow at shallow glancing angles (water, shields, holograms, rim highlights).
- **Anti-Tiling, Blending & Surface Storytelling:**
  - *Triplanar Mapping:* Projecting textures cleanly from X/Y/Z axes without UV seams (cliffs, rocks, procedural walls).
  - *Texture Atlases & Trim Sheets:* Packing many surface trims/props into one texture to slash draw calls while keeping uniform **Texel Density** (consistent pixels per meter everywhere!).
  - *Texture Bombing / Stochastic Anti-Tiling:* Randomly offsetting/rotating texture patches in the shader so huge grass fields or clay courts never show ugly repeating grid lines.
  - *Layered Materials, Vertex Color Blending & Height-Based Blending:* Blending dirt into grass, chalk into clay, or moss into stone crevices cleanly along height/curvature masks.
  - *Wear & Tear, Curvature Maps, Grime/Dirt Masks, Wetness/Puddles, Snow/Dust Accumulation:* Putting edge scratches on sharp corners, dirt in crevices, and glossy darkened puddles in low spots.
  - *Decals (Deferred Decals / Mesh Decals):* Projecting footprints, ball skid marks, court logos, scorch marks, or cracks onto surfaces cleanly without cutting geometry.
  - *Virtual Texturing / Runtime Virtual Texturing (RVT):* Streaming huge world textures dynamically and caching blended terrain/decal layers efficiently.
  - *Scanned / Photogrammetry vs Procedural Materials:* Real-world photo-scanned PBR surfaces vs math-generated infinitely tweakable materials (Substance / Shader Graph).

---

## 3. Camera Optics, Post-Processing & Image Stability

- **Tone Mapping (ACES / AgX / Filmic Tone Curve):** Compressing HDR light into crisp monitor colors. **ACES** gives punchy cinematic contrast; **AgX** keeps intense saturated lights (neon, fire, lasers) from skewing hue cleanly.
- **Exposure, EV100, Auto-Exposure (Eye Adaptation) & Local Exposure:** Adjusting brightness like a real camera shutter when walking from bright outdoors into a dark tunnel, while keeping stable framing during competitive play.
- **Color Grading, LUTs (Look-Up Tables) & White Balance:** Shifting shadow/midtone/highlight warmth (e.g., cool shadows + warm sunlit highlights) to unify all assets into one filmic look.
- **Physical Camera (Aperture / f-stop, Shutter Speed, ISO, Focal Length, Sensor Size):** Thinking in real lenses (`24mm` wide epic, `35-50mm` natural human eye, `85-200mm` compressed sports broadcast telephoto).
- **Depth of Field (DoF / Bokeh):** Optical background blur (keep subtle or off during precision gameplay; great for menus, entrances, replays).
- **Bloom, Glare, Lens Flare, Anamorphic Flare & Halation:** Soft glow around HDR bright sources (`threshold >= 1.0`), horizontal cinema streaks, and warm red-orange film halo bleed around bright highlights (**Halation**).
- **Motion Blur & Per-Object Motion Blur:** Blurring fast-moving limbs/wheels cleanly (avoid smudging small fast balls!).
- **Vignette, Chromatic Aberration, Film Grain & Lens Distortion:** Subtle cinema framing touches (keep light so gameplay stays razor crisp!).
- **Sharpening:** Subtle post-TAA clarity recovery (`0.2-0.35`).
- **Anti-Aliasing & Upscaling:**
  - *MSAA:* Hardware multisampling - super crisp edges, ideal for stylized games and WebGL/mobile forward rendering.
  - *FXAA / SMAA:* Cheap post-process edge smoothing (SMAA is much sharper than FXAA).
  - *TAA (Temporal AA) & TSR / TAAU / DLSS / FSR / XeSS:* Blending samples across frames using **Jitter** and **Motion Vectors** for ultra-clean detail and high-res upscaling. Watch out for **Ghosting** (smearing trails behind fast balls!) and **Disocclusion** artifacts when moving objects uncover new background.
  - *Specular Aliasing, Mipmapping, Anisotropic Filtering & Blue Noise Dithering:* Preventing tiny bright pixel sparkles on rough shiny surfaces, eliminating distant shimmer, keeping shallow-angle floors crisp, and hiding banding smoothly.

---

## 4. Geometry, Foliage & Nature Shaders

- **LOD (Level of Detail), HLOD (Hierarchical LOD), Impostors (Octahedral) & Billboards:** Swapping far objects to simpler meshes, merging distant building clusters into 1 mesh (`HLOD`), or replacing distant trees/crowds with 2D angle-sampled sprites (`Octahedral Impostors`) / camera-facing quads (`Billboards`).
- **Virtualized Geometry (Nanite-Style) / Meshlets / Cluster Culling / Mesh Shaders:** Splitting high-detail meshes into tiny GPU-culled clusters so geometry scales seamlessly to pixel size.
- **Beveled / Chamfered Edges & Weighted Normals:** Slightly beveling hard 90-degree edges so specular light catches realistic highlights instead of razor-fake computer edges - huge instant realism jump!
- **Alpha Testing (Cutout) vs Alpha Blending vs Alpha-to-Coverage vs OIT (Order-Independent Transparency):** Use Alpha-to-Coverage or Cutout for leaves/fences to avoid ugly transparency sorting bugs and massive **Overdraw**.
- **Nature & Foliage Craft:**
  - *Foliage Wind Animation (Vertex Wind / Pivot Painter):* Hierarchical GPU sway (trunk slow, branches medium, leaves flutter) without CPU bones!
  - *Grass Instancing & Grass Interaction:* Drawing millions of blades via GPU instancing and bending grass cleanly under player feet/balls.
  - *Foliage Translucency & Leaf Backlighting:* Warm glowing green/gold sunlight shining through leaves.
  - *Dithered LOD Transition:* Cross-fading LOD levels smoothly with blue-noise dithering instead of jarring pop-in.
  - *Procedural Scattering, Biome/Ecotope Rules, L-Systems / Space Colonization, Leaf Litter, Terrain Blending & Erosion/Hydrology:* Scattering rocks, grass, and fallen leaves according to slope/moisture rules and seamlessly blending prop bases into the ground so rocks/trees never look stuck on like pegs.

---

## 5. Shaders & VFX Pipeline

- **Vertex / Fragment (Pixel) / Compute Shaders:** Moving vertices on GPU, computing pixel shading, or running massive parallel GPU simulations (particles, grass, destruction).
- **Particle Systems & GPU Particles (VFX Graph / Niagara):** Driving sparks, dust clouds, clay sprays, splashes, sweat, and confetti with **Bursts** and **Sub-Emitters** (e.g., firework exploding into trails, clay splash triggering tiny clods).
- **Flipbook Textures:** Pre-rendered animated sprite sheets (smoke puffs, stylized fire, slash bursts) played on particles for rich organic motion at tiny cost.
- **Soft Particles (Depth Fade):** Fading smoke/fog smoothly where it intersects solid ground/walls so you never see hard straight clipping lines.
- **Trail Renderer / Motion Ribbon:** Fading smooth arc trailing behind swings, projectiles, or fast dashes.
- **Dissolve & Impact Frame Shaders:** Noise-driven burn/materialize effects and 1-frame procedural hit-impact shaders centered dynamically on the world hit position.
- **Fluid / Smoke / Fire Simulation, Fracture & Real-Time Destruction:** Shattering breakable props via pre-fractured chunks or GPU compute debris with strict particle budgets.
