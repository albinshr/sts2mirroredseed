# Agent notes

## Build and install

```bash
./scripts/install.sh
```

This builds `src` in Release mode and installs into the macOS Steam STS2 mod folder. Override with `DOTNET` or `MODS`.

## Verification

- Build: `DOTNET_ROOT=$HOME/.dotnet $HOME/.dotnet/dotnet build src -c Release`
- Manifest JSON: `python3 -m json.tool src/MirroredSeed.json`
- Runtime verification requires restarting STS2 because mods load at startup. Do not close an active run without user approval.
- Never commit decompiled game source. Use `/tmp` for reverse-engineering output.

## Isolated runtime tests

Use a temporary `HOME` and a temporary copy of the app when testing mod interactions. The game executable resolves mods relative to its own `Contents/MacOS/mods` folder, so copying the executable and symlinking `Contents/Resources` and `Contents/Frameworks` is enough for a disposable app.

Steam cloud can copy the real profile into the temporary home. Do not use isolated launches to test progression-changing behavior.

Useful headless evidence:

- `[MirroredSeed] loaded: 3/3 patches applied`
- With ModConfig installed: `[MirroredSeed] ModConfig toggle registered`
