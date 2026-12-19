# 00. Start here: never built a game before?

This page is the whole path, from "I have never opened Unity" to "I shipped a small game and sent the link to a friend." It tells you what **you** do, what **Codex** does, how long each step takes, and what to do when you get stuck.

Be honest with yourself about one thing first: **this repo will not build a game for you.** It sets up Codex so it can work inside Unity properly, and it teaches you a way of working that actually finishes games. You are the designer. Codex is your engineer.

---

## Is this for you?

| You... | This repo |
|---|---|
| Want to make a small game and are willing to spend a few evenings | Yes, start below |
| Have never coded | Yes, but expect the setup evening to be the hardest part. Codex writes the code; you need to be comfortable with a terminal and copy-pasting commands |
| Want a full game from one sentence | No. Nothing does that well yet |
| Only want a quick browser toy | Honestly, the web is faster for that. Come back when you want real physics, 3D, phones and polish |
| Are on a Mac | Yes. Everything works; paths differ (noted below). iPhone builds need a Mac anyway |

## What you need

- A computer that can run Unity 6: 16 GB RAM is comfortable, 8 GB works for small games. **20 GB free disk** at least.
- Codex CLI access. To follow the Astra examples, check that GPT-6.3 Astra is available in `/model`.
- About 4 evenings for your first game. Do not try to do it in one night.

---

## The path

### Evening 1: Set up (1 to 2 hours)

**You do:**
1. Install Unity Hub, then Unity 6 (any 6000.x) from [unity.com](https://unity.com/download). In Hub, also tick the **Web** build module.
2. Install [Codex](https://developers.openai.com/codex/cli/), [git](https://git-scm.com), and [uv](https://docs.astral.sh/uv/) (Python tool the Unity connection uses).
3. In Unity Hub, create a new project with the **Universal 3D** template.
4. Follow [01. Connect Codex to Unity](01-connect-codex-to-unity.md). It is copy-paste.
5. Start `codex -m gpt-6.3-astra` from your Unity project. Check `/skills` for `unity-connect-check`.

The examples below use project-local skill names. If you installed the plugin, use `$unity-gamedev:unity-connect-check` for the first step and add `unity-gamedev:` after `$` for the other skills too.

**Then type into Codex:**
> $unity-connect-check

**Codex does:** checks the connection, reads the Unity console, lists your scene and takes a screenshot of the Game view.

**You are done when:** Codex describes what it sees in your Game view. If it cannot, use the troubleshooting table in doc 01, or paste the exact error into Codex and ask it to help you fix the setup.

> Stuck on setup? This is where most people quit, and it is normal. Every problem here has a fix: Unity not started, the MCP window not running, git missing, or Codex needing a restart. Ask Codex: *"Here is the error I see: ... Walk me through fixing it one step at a time."*

### Evening 2: Decide the game (1 hour, no code)

If your idea is huge, see [GAME.md](../GAME.md) for an example of shrinking a floating city to a single decision the player can make.

**Type into Codex:**
> $first-game-coach

**Codex does:** asks you what games you like, then helps you pick **one** small game you can finish: one mechanic, one screen, under two minutes a round, a number that goes up. It writes a one-page `DESIGN.md` with you, including a "not in version 1" list.

**You do:** make the decisions. Codex suggests; you choose. If you cannot explain why your game is fun in one sentence, pick a simpler one.

**You are done when:** `DESIGN.md` exists and fits on one screen.

### Evening 3: Build the ugly, complete game (2 to 3 hours)

**Type, one feature at a time:**
> $unity-feature the main action (from DESIGN.md). Done when: I can do it in Play mode and you show me a screenshot.

Then the goal, then the rules (score, timer, win and lose), then "play again."

**Codex does, every time:** plans the change, writes the C#, wires the scene, checks the console for errors, enters Play mode, takes a screenshot, tells you what it sees, commits.

**You do, every time:** **press Play yourself and try it.** Then tell Codex what felt wrong in plain words: "the jump is too floaty", "I can't tell when I scored." That feedback is the most important thing you contribute.

Rules for this evening:
- Grey boxes only. No art yet. If it is not fun as boxes, art will not save it.
- One feature per prompt. Never ten.
- If Codex says done but you did not see it work, it is not done.
- Before you stop for the night: `$unity-compile-gate`.

**You are done when:** you can play a full round, win or lose, and play again.

### Evening 4: Make it feel good and ship it (2 hours)

**Optional, only if the grey-box game is already fun: real art and sound.** Pick a pack on the Asset Store (or free CC0 packs from Kenney or Quaternius), download it in **Package Manager > My Assets** (that part needs your login, so you do it), then type:
> $unity-asset-store

**Codex does:** imports it, tells you what came in, fixes pink materials, scale, colliders and texture sizes, swaps the grey boxes, and shows you a screenshot. Commit before, so one command undoes it if you hate it.


**Type:**
> $game-feel-pass

**Codex does:** adds sound, camera shake, hit-stop, particles and slow motion on the big moment, one at a time, using values tuned on a real shipped game. All the numbers go into a settings asset you can tweak.

**You do:** play after each effect. Keep what feels better, turn off what does not.

**Then type:**
> $unity-playtest-eyes

**Codex does:** runs the game and reads back the frame rate, any errors and screenshots, so problems you did not notice get caught.

**Then ship:**
> $unity-build-ship web

> $unity-web-check

**Codex does:** builds the web version, opens it in a real browser at laptop and phone sizes (including sideways), and reports anything broken.

**You do:** upload the build folder to [itch.io](https://itch.io) (free), send the link to three friends, and watch one of them play without helping.

**You are done when:** someone else has played your game.

---

## What Codex does vs what you do

| Stage | Codex | You |
|---|---|---|
| Setup | Diagnoses errors, checks the connection | Installs software, clicks the Unity windows |
| Design | Asks questions, suggests scope, writes DESIGN.md | Decides what the game is and why it is fun |
| Build | Writes code, wires scenes, checks errors, screenshots | Plays every feature, says what feels wrong |
| Feel | Adds effects with tunable settings | Tunes the numbers by playing |
| Ship | Builds, tests in a browser at phone sizes | Uploads, shares, watches people play |

## When you get stuck

| Problem | Do this |
|---|---|
| Codex cannot see Unity | `$unity-connect-check`, then the table in doc 01 |
| Unity shows red errors and nothing works | `$unity-compile-gate`. One broken script stops everything |
| Codex keeps "fixing" the same bug | Stop. Ask it to explain the cause before changing code. Add the lesson to `AGENTS.md` |
| Codex wrote a big custom system | Ask: *"Does Unity already have this? Use $unity-use-the-engine."* |
| The game works but is boring | Not a code problem. Simplify the design, or run `$game-feel-pass` |
| Everything broke | Ask `$unity-regression-check` to compare against a working checkpoint. Save your current changes before attempting a rollback. |
| You lost motivation | Cut scope. Ship what you have. A finished small game beats an unfinished big one |

## Mac notes

- Unity installs under `/Applications/Unity/Hub/Editor/<version>/`.
- Follow the same Codex setup in doc 01 using Terminal.
- iPhone builds: Unity exports an Xcode project; open it in Xcode, sign with your Apple ID and run on your phone.

## After your first game

Make a second, different small game. Then read [04. Lessons from real sessions](04-lessons-from-real-sessions.md) and [03. The agent toolkit](03-the-agent-toolkit.md) to work the way we do on bigger projects.
