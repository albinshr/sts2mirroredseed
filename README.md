# Mirrored Seed for Slay the Spire 2

Mirrored Seed is a co-op mod for players who pick the same character. Those players receive the same randomized offers and outcomes, so the lobby can compare decisions instead of comparing luck.

When two or more players use the same character, they share that character's effective RNG seed. This covers:

- combat card rewards
- shop inventories
- card transformations
- Neow and event offers
- event-specific random outcomes
- other player-scoped non-combat generation

Players using different characters keep their normal seeds. Multiplayer synchronization arrays and player indexes are not changed; only seed generation is adjusted.

## Toggle

The mod is enabled by default. If the optional **ModConfig** mod is installed, Mirrored Seed adds a **Mirror same-character RNG** toggle to ModConfig's settings UI.

Without ModConfig, edit:

```text
user://ModConfig/MirroredSeed.json
```

Set `enabled` to `true` or `false`:

```json
{
  "enabled": true
}
```

The toggle is read when a new run initializes its player seeds. Changing it mid-run does not change that run's behavior.

## Multiplayer requirements

Every player who should receive mirrored rewards must install and enable the mod. Rewards are generated locally by each client, so installing it only on the host is not enough.

For perfectly identical pools, the mirrored players should also have the same unlocked cards, relics, potions, and events. The base game filters some generation by each player's unlock state, so different unlock progress can still produce different offers.

## Install from source

```bash
./scripts/install.sh
```

Then restart Slay the Spire 2. The installer builds the mod and copies it to the local Steam installation's mod folder.

The build expects:

- macOS Steam installation at the default path
- .NET 9 SDK at `$HOME/.dotnet/dotnet`
- STS2 `v0.115.0` (tested version)

Set `DOTNET` or `MODS` to override those paths.

## Compatibility

The manifest declares `min_game_version` as `0.115.0` and `affects_gameplay` as `true`. The mod patches private game methods with Harmony, so game updates can break it. Patch failures are logged independently at startup.

Other content mods can change card, relic, potion, or event pools. Mirrored Seed aligns the random seeds, but it does not remove gameplay effects or player-state differences introduced by other mods.

## Project layout

```text
src/                 C# mod source and manifest
scripts/install.sh   build and local install script
```
