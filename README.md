# Knowledge is Power: translated game code

This repository holds C# code and shaders translated from the PS4 game Knowledge is Power (CUSA09558, version 1.01), so that people who own the game can run it on a computer. The build tools and the instructions are in [knowledge-is-power-desktop](https://github.com/007hacky007/knowledge-is-power-desktop).

## What you need to know before using it

**You need your own copy of the game.** There are no models, textures, sounds, voices, questions or other assets here. Without a backup of your own PS4 game and its update, this code does not build into anything you can run.

**This code is not open source.** The PS4 game contains only compiled machine code. The files in `src/` were translated from it, and most files in `shaders/` were ported from the game's compiled shaders. The rights to the game belong to its owners, Sony Interactive Entertainment and Wish Studios. No licence is given here, because it is not ours to give. The MIT licence of the tools repository does not apply to this one.

**Third-party packages are not included.** The original game used commercial Unity add-ons. Their code is not here. The tools repository has its own small replacements for the parts the game uses.

This project is not affiliated with or endorsed by Sony Interactive Entertainment or Wish Studios. "Knowledge is Power" and PlayLink are their trademarks.

If you hold rights to this code and want it removed, open an issue in this repository and it will be taken down.

## Contents

| Path | Contents |
|------|----------|
| `src/` | Translated C#, one file per type, by assembly and namespace |
| `shaders/` | Shaders of the game, ported to Unity 6 |

Comments starting with `KIP-` mark places where the translation differs from the original or was uncertain: `KIP-FIX` and `KIP-COMPAT` are deliberate changes, `KIP-API` adapts to Unity 6, `KIP-HARDEN` adds a check on data from phones, `KIP-VERIFY` marks a reading of the machine code that was not certain.
