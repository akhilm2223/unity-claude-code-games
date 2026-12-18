# 02. Build your first game

This guide takes you from an empty Unity project to a small game that is **actually fun**: a target-smashing arcade game you can finish in a weekend. Not a tech demo. A game with a goal, a score, a fail state and feel.

It assumes you finished [01. Connect Claude Code to Unity](01-connect-claude-code-to-unity.md) and Claude can take a screenshot of your Game view.

---

## Contents

1. [The mindset: you design, Claude builds](#1-the-mindset-you-design-claude-builds)
2. [Pick a game you can finish](#2-pick-a-game-you-can-finish)
3. [Write a one-page design](#3-write-a-one-page-design)
4. [Build order: the vertical slice](#4-build-order-the-vertical-slice)
5. [Step by step: Smash](#5-step-by-step-smash)
6. [Game feel: why your game feels flat](#6-game-feel-why-your-game-feels-flat)
7. [Playtest like a designer](#7-playtest-like-a-designer)
8. [Ship it](#8-ship-it)
9. [Prompts that work and prompts that do not](#9-prompts-that-work-and-prompts-that-do-not)
10. [Where to go next](#10-where-to-go-next)

---

## 1. The mindset: you design, Claude builds

The biggest mistake beginners make with AI is asking for "a game." You get something that runs and is not fun, and you cannot tell why.

Split the work:

| You own | Claude owns |
|---|---|
| What the game is and why it is fun | Writing the C# |
| The feel: too slow, too floaty, too easy | Wiring scenes, prefabs and components |
| Deciding what to cut | Fixing compile errors |
| Playtesting | Running tests and taking screenshots |

Claude is the fastest junior engineer you will ever work with. It is not a game designer. Your taste is the product.

## 2. Pick a game you can finish

Your first game should be:

- **One mechanic.** Throw, jump, swing, steer. One verb.
- **One screen.** No levels to design yet.
- **Under 2 minutes a round.** So you can playtest 30 times in an evening.
- **A number that goes up.** Score, distance, combo, time survived.

Good first games: a ball-throwing target game, an endless dodger, a one-button runner, a paddle game, a golf putting game.

Bad first games: an open world, an RPG, anything multiplayer, anything with a story.

We will build **Smash**: throw balls at a tower of blocks. Knock every block off the platform within 30 seconds. Fewer throws means a better score.

## 3. Write a one-page design

Before any code, write `DESIGN.md` in your project. Claude reads it every time you ask for a feature, so it never drifts from your idea. Keep it short:

```markdown
# Smash

## The fantasy
Feeling powerful: one perfect throw that brings the whole tower down.

## The loop
Aim with the mouse, hold to charge, release to throw. Blocks fall off the platform.
Round ends when all blocks are off (win) or 30 seconds pass (lose).

## Score
Blocks cleared x 100, minus 50 per throw, plus a time bonus.

## Controls
Mouse to aim. Hold left button to charge (0.1 to 1.0 s). Release to throw.

## Done for v1
- 3 tower layouts, picked at random
- Score, timer, throw counter on screen
- Win and lose screens with "Play again"
- Feels good: impact sounds, camera shake, slow motion on the last block

## Not in v1
Menus beyond play again, levels, unlocks, online anything.
```

The "Not in v1" list matters as much as the rest. It is how you finish.

## 4. Build order: the vertical slice

Build the **ugly, complete** game first, then make it pretty. Order:

1. **Core verb.** Can I throw a ball and does it hit things? (cubes and spheres only)
2. **Goal.** Blocks, platform, detection of blocks falling off.
3. **Rules.** Timer, score, win and lose.
4. **Loop.** Play again without restarting Unity.
5. **Feel.** Sound, shake, particles, slow motion.
6. **Look.** Materials, lighting, a skybox, maybe models.

Do not touch step 6 until steps 1 to 5 are fun with grey boxes. If it is not fun with grey boxes, art will not save it.

## 5. Step by step: Smash

Each step is one prompt, one compile gate, one screenshot, one commit. Copy the prompts, then adjust to taste.

### Step 1: The throw

> Read DESIGN.md. Build only the core throw. Create a ThrowController script on the Main Camera: hold left mouse to charge from 0.1 to 1.0 seconds, release to spawn a sphere with a Rigidbody at the camera and launch it toward the mouse ray with force scaled by charge. Use the new Input System. Put the tuning values (min force, max force, charge time) in a ScriptableObject called ThrowSettings. Add a 30x30 ground plane. Compile, enter Play mode, then tell me what you see in a screenshot. Do not build anything else yet.

Then **you** play it. Is the throw too weak? Too floaty? Change the numbers in the ThrowSettings asset. Commit.

### Step 2: The tower

> Add a platform (5x1x5) at 12 units in front of the camera. Write a TowerBuilder script that stacks blocks (1x1x1 cubes with Rigidbodies, mass 0.5) in a 3x3 base, 4 levels high, on the platform when the round starts. Make the block a prefab. Screenshot the Game view.

Watch for blocks that jitter or explode on spawn. If they do, ask Claude to check Rigidbody sleep settings and spawn spacing. This is a real physics problem worth learning.

### Step 3: Detect a cleared block

> Add a trigger volume below the platform edge. When a block falls below the platform top by 1 unit, count it as cleared exactly once. Add a GameState script that tracks blocks cleared, throws used and time left (30 s). Log each change to the console. Test in Play mode and report the console output after three throws.

### Step 4: Win, lose, score and UI

> Add a UI with UI Toolkit or uGUI: score, timer and throws at the top. When all blocks are cleared, show a Win panel with the final score using the formula in DESIGN.md. When time runs out, show a Lose panel. Both have a Play Again button that resets the round without reloading Unity. Screenshot both panels.

Now you have a **complete game**. Ugly, but complete. Play it 10 times. Commit. Write in `DESIGN.md` what felt wrong.

### Step 5: Three layouts

> Make TowerBuilder pick one of three layouts at random each round: the 3x3x4 block, a tall 2x2x7 tower, and a pyramid. Layouts should be data (a ScriptableObject list), not hard-coded.

### Step 6: Feel

Run the [`/game-feel-pass`](../skills/game-feel-pass/SKILL.md) skill, or ask for each item yourself. See the next section.

## 6. Game feel: why your game feels flat

Game feel is most of the difference between "it works" and "one more go." These are cheap and powerful. Add them one at a time and play after each.

| Technique | What it is | Smash example |
|---|---|---|
| **Anticipation** | A wind-up before the action | Ball pulls back and glows while charging |
| **Hit-stop** | Freeze 40 to 80 ms on a big impact | Tiny freeze when the ball hits the tower |
| **Camera shake** | Short, decaying shake on impact | Shake scaled by impact speed |
| **Sound** | Every action has a sound; vary the pitch slightly | Charge hum, throw whoosh, block thuds with random pitch |
| **Particles** | Dust, sparks, debris | Dust puff where blocks hit the ground |
| **Slow motion** | Time slows on the key moment | Last block falls at 30% speed |
| **Easing** | Nothing moves linearly in UI | Score number punches up in size and settles |
| **Feedback numbers** | Show the reward where it happened | "+100" floats up from each cleared block |

Two rules:

1. **Feel is tuned, not coded.** Claude writes the system. You play and change the numbers. That is why tuning values belong in ScriptableObjects.
2. **Too much is a real failure.** If the screen shakes on everything, nothing feels big. Save the biggest effects for the biggest moments.

## 7. Playtest like a designer

- **Watch someone else play** without helping. Where they get confused is your next fix.
- **Write down the first 3 things** they say. "Wait, how do I..." is gold.
- **Track one number.** For Smash: average throws per win. If everyone wins in 2 throws, it is too easy.
- **Ask Claude to add a debug overlay** (F1 toggles it) showing physics values and the score breakdown. It makes tuning 10x faster.

## 8. Ship it

You learn more from shipping a small game than from building half of a big one.

- **Web:** File > Build Profiles > Web. Upload the build to [itch.io](https://itch.io) (free) and share the link.
- **Android:** install the Android module in Unity Hub, switch the build profile, build an APK.
- **iPhone:** needs a Mac with Xcode. Unity exports an Xcode project you build there.

Ask Claude to write an editor build script (`Assets/Editor/BuildAll.cs`) that builds every platform with one menu item and reports errors. Run it before every release, so "it compiles in the editor" and "it builds" are never confused.

Then post a 15-second clip of the best moment. That clip is your game's real landing page.

## 9. Prompts that work and prompts that do not

| Do not | Do |
|---|---|
| "Make me a fun game." | "Read DESIGN.md. Build only step 2. Screenshot when done." |
| "Fix the bugs." | "Blocks jitter when the round starts. Reproduce it in Play mode, find the cause, fix only that." |
| "Make it look better." | "Add a warm sunset directional light, a skybox and soft shadows. Keep the blocks readable against the background. Screenshot before and after." |
| "Add multiplayer." | Finish and ship the single-player game first. |
| Ten features in one prompt | One feature, one compile gate, one commit |

Patterns that work:

- **Give a "done when."** "Done when: the ball never passes through the paddle in 20 hits."
- **Ask for the plan first** on anything bigger than one script.
- **Make it look.** "Screenshot and describe" catches more bugs than any review.
- **Teach it once.** When Claude makes the same mistake twice, add the rule to `CLAUDE.md`.

## 10. Where to go next

Once Smash is shipped:

1. **Add one new verb** and see if it makes the game better or just bigger.
2. **Try a new input.** Our games use a webcam: the player's real swing is the controller. Unusual input is the fastest way to make a small game feel new.
3. **Make a second, different small game.** Your second game will be twice as good as your first.

If this repo reaches enough people, I will add a deeper guide on what I learned taking a game from the web to native Unity: models and animation, phones, and performance. Star the repo to follow along.

---

Back to the [README](../README.md) · Previous: [01. Connect Claude Code to Unity](01-connect-claude-code-to-unity.md)
