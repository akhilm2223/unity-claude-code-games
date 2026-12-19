<div align="center">

# Build Unity games with Codex and GPT-6.3 Astra

**12 Codex skills and 4 C# tools for Unity 6.** Connect Codex to the editor, translate plain English into pro game-dev terms, build one mechanic at a time, and check the result in Play mode.

Free and MIT-licensed. By [Akhil Mattaparthi](https://github.com/akhilm2223), creator of [Sportacle](https://livewebtennis.com).

![Webcam tennis built in Unity](docs/media/demo.gif)

*Webcam tennis in Unity. This repository shares the development tools, not the game source.*

**[Start here](docs/00-start-here-beginner.md)** · [Install](#install-the-skills) · [Skills](#the-skills) · [Connect Codex to Unity](docs/01-connect-codex-to-unity.md) · [First game](docs/02-build-your-first-game.md) · [Toolkit](docs/03-the-agent-toolkit.md) · [Lessons](docs/04-lessons-from-real-sessions.md)

</div>

---

## Start with one playable moment

**Have an idea?** Copy [GAME.md](GAME.md) beside `Assets/` in your Unity project. It walks through an original sky-crane game, from deciding when to release a battery to lighting a floating lighthouse. Adapt the example to your own game. After [connecting the editor](#connect-the-editor), try:

> Read GAME.md. My idea is ___. The one decision I want players to enjoy is ___. Build just enough to let me succeed, miss and retry. Use primitives. Spend $0 on generation. Give me the controls and one test that would prove the game is ignoring my input.

**Already building?** Jump to the [Unity debugging field guide](skills/unity-regression-check/references/field-guide.md). Pick one of nine experiments, from a character's slipping feet to a Web build that ignores touch. Each explains what to measure and which result would rule out a suspected cause.

**Not a game dev and don't know the pro words?** Start with [`$gamedev-director`](skills/gamedev-director/SKILL.md). Describe what looks or feels wrong in plain English ("looks plastic", "hits feel weak", "lags on phones") and it translates your words into exact studio terminology, picks the right workflow stage, and routes to the right skill.

## Why this exists

I kept rebuilding physics, lighting and editor tools by hand in my web games. Moving to Unity saved that work. But a clean compile still doesn’t tell you whether the player has a movement script attached or whether pressing Jump actually does anything.

These skills give Codex a way to check. Through [MCP for Unity](https://github.com/CoplayDev/unity-mcp), it can inspect the scene, wire up components, read the console and capture the Game view. You decide what feels right by playing it.

## Install the skills

Install the [Codex CLI](https://developers.openai.com/codex/cli/) and Git. Choose **one** way to install the skills:

**Plugin** (Codex CLI with `codex plugin` support):

```bash
codex plugin marketplace add akhilm2223/unity-codex-astra-games
codex plugin add unity-gamedev@unity-codex-astra-games
```

**Project only:** Copy the folders inside [`skills/`](skills/) to `.agents/skills/` at your Unity project root, keeping each skill’s C# files with it.

For either method, adapt [`template/AGENTS.md`](template/AGENTS.md) at the project root. Merge it with existing instructions rather than overwriting them.

## Connect the editor

1. Install [uv](https://docs.astral.sh/uv/), open your Unity 6 project and choose **Window → Package Manager → + → Add package from git URL**:

   ```
   https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main
   ```

2. In **Window → MCP for Unity**, start the HTTP server. Register it once for your user account, or use the [project-only configuration](docs/01-connect-codex-to-unity.md#5-connect-codex) instead:

   ```bash
   codex mcp add UnityMCP --url http://127.0.0.1:8080/mcp
   codex mcp list
   ```

3. From the project folder containing `Assets/`, start Codex with [GPT-6.3 Astra](https://developers.openai.com/codex/models/) if available on your account:

   ```bash
   codex -m gpt-6.3-astra
   ```

   To check availability, start `codex` and type `/model`. In Codex, use `/mcp` to check the connection and `/skills` to find the skills. Try this first:

   > `$unity-gamedev:unity-connect-check` Show me the active scene, console errors and a Game view screenshot. Don’t change the scene.

The quickstart uses the plugin prefix. If you copied the skills into `.agents/skills/`, use `$unity-connect-check` instead. Once you see the right project, try a small feature in a test scene:

> `$unity-gamedev:unity-feature` Add a bouncing ball and a floor. Done when the ball bounces three times without falling through the floor. Count the contacts in Play mode and show me a screenshot.

New to Unity? Follow the [four-evening beginner guide](docs/00-start-here-beginner.md). If the connection fails, see [troubleshooting](docs/01-connect-codex-to-unity.md#10-troubleshooting).

## The skills

The table and guides use the project-local names. For the plugin, replace `$` with `$unity-gamedev:` or select the skill from `/skills`.

| Skill | What it does | Drop-in tool |
|---|---|---|
| [`$gamedev-director`](skills/gamedev-director/SKILL.md) | Translate plain English into pro game-dev terms (500+ studio concepts), audit builds, and orchestrate the other skills | [Phrasebook & 10 manuals](skills/gamedev-director/references/00-plain-english-translator.md) |
| [`$unity-connect-check`](skills/unity-connect-check/SKILL.md) | Verify the editor connection, scene, console and Game view | |
| [`$first-game-coach`](skills/first-game-coach/SKILL.md) | Scope a small game and write a one-page `DESIGN.md` | |
| [`$unity-use-the-engine`](skills/unity-use-the-engine/SKILL.md) | Choose built-in Unity systems and check API compatibility | |
| [`$unity-feature`](skills/unity-feature/SKILL.md) | Plan, implement and playtest one feature | |
| [`$unity-compile-gate`](skills/unity-compile-gate/SKILL.md) | Check compilation, warnings and tests | |
| [`$unity-playtest-eyes`](skills/unity-playtest-eyes/SKILL.md) | Collect frame rate, errors and screenshots | `PlaytestProbe.cs` |
| [`$unity-regression-check`](skills/unity-regression-check/SKILL.md) | Replay the same action before and after a change and find the first difference | [Field guide](skills/unity-regression-check/references/field-guide.md) |
| [`$game-feel-pass`](skills/game-feel-pass/SKILL.md) | Tune hit-stop, shake, sound and slow motion | `FeelKit.cs` |
| [`$unity-build-ship`](skills/unity-build-ship/SKILL.md) | Run platform builds and report errors | `BuildAll.cs` |
| [`$unity-web-check`](skills/unity-web-check/SKILL.md) | Test desktop and phone layouts with Playwright | |
| [`$unity-asset-store`](skills/unity-asset-store/SKILL.md) | Inspect downloaded assets, materials, scale and colliders | `AssetIntake.cs` |

The four drop-in tools were compiled and run in a Unity 6 (6000.7.0f1) Windows build before publishing: 0 errors, 0 warnings, and the playtest probe wrote its report and screenshots.

The original Unity cricket port (PC and Android) and tennis demo informed these skills. They predate this Codex edition. The toolkit doesn't include game assets or a verified iPhone build. Building for iPhone requires a Mac and Xcode.

## The rules that matter most

These come from real overnight sessions where things broke:

1. **Never leave half-written C# in `Assets/` or `Packages/`.** Unity recompiles on every save. One broken file stops the whole editor, and the agent loses its tools. Write work in progress outside the project and copy it in only when it compiles.
2. **The agent must look before it says done.** A screenshot of the Game view beats "I added the component."
3. **One feature per step, committed.** Small steps are cheap to undo.
4. **Write down what you learn** in `AGENTS.md` so the next session does not repeat the mistake.

## References and inspiration

- [PJ Accetturo’s Astra article](https://x.com/PJaccetturo/status/2133321658165539088) and [original GAME.md](https://gist.github.com/theatlas-hub/3b0c9acff4ae13ce65025151faa184ae) inspired the exercises in [our Unity guide](GAME.md).
- [gstack](https://github.com/garrytan/gstack) by Garry Tan (President and CEO of Y Combinator): the skills-repo format this follows.
- OpenAI’s [Codex skills](https://developers.openai.com/codex/skills/) and [MCP configuration](https://developers.openai.com/codex/mcp/).
- [MCP for Unity](https://github.com/CoplayDev/unity-mcp) by Coplay: the bridge between Codex and the editor.
- [Hugging Face: VibeGame](https://huggingface.co/blog/vibegame): why one-shot prompting does not make good games.
- [YC gaming companies](https://www.ycombinator.com/companies/industry/gaming), including AI game builders like [Rosebud](https://www.ycombinator.com/companies/rosebud-ai).

## Contributing

Found a gotcha? Built something with this? Open an issue or PR. See [CONTRIBUTING.md](CONTRIBUTING.md).

⭐ **If this helped you, star the repo.** It is the only way other beginners find it.

## License

[MIT](LICENSE). Independent project, not affiliated with Unity Technologies or OpenAI.
