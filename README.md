# Movement Speed Limiter

A configurable movement-speed adjustment mod for tModLoader 1.4.4.

## Features

- Adjusts the vanilla `Player.moveSpeed` multiplier using a DragonLens-inspired additive offset in `ModPlayer.PostUpdateEquips`.
- Supports **Server** mode (one shared setting) and **Local** mode (each player controls their own setting).
- Includes English and Simplified Chinese localization.
- Provides both a native slider and a precise numeric input field for the movement-speed adjustment.

## Settings

- Default adjustment: `0.0` (no change)
- Range: `-5.0` to `10.0`
- Increment: `0.1`
- Example: `-3.0` subtracts 3.0 from the movement-speed multiplier.

The adjustment is an additive multiplier offset, not a final percentage or a direct velocity clamp. The final result depends on the player's equipment, buffs, and other mods' movement-speed effects.

## Multiplayer modes

- **Server**: the host/server applies one shared adjustment to all players.
- **Local**: each player uses their own client-side adjustment. Clients send their value to the server, where it is applied to that player's server-side simulation.

## Build from source

1. Place this folder, named `MovementSpeedLimiter`, in:
   `Documents/My Games/Terraria/tModLoader/ModSources/`
2. Launch tModLoader.
3. Open **Workshop → Develop Mods**.
4. Select **MovementSpeedLimiter** and choose **Build + Reload**.

All players joining a multiplayer world must have the mod enabled. Local mode is a cooperative preference, not an anti-cheat mechanism.

## Usage / 使用说明

Open Mod Configuration → Server Settings to select Server or Local mode. In Local mode, open Local Settings to change your personal adjustment. Save the configuration to apply changes. Start at 0 and adjust gradually; large negative offsets may impair movement. Compatibility depends on other mods and hook ordering.

打开模组配置 → 服务端设置，选择服务端统一控制或本地独立控制。本地模式下，在本地设置中调整个人数值。负数减速，正数加速，0 不调整。保存配置后生效。建议逐步调整，过大的负数可能影响正常移动。本模组并非反作弊工具，也不保证兼容所有模组。

## License

MIT. See [LICENSE](LICENSE).

## Version 1.1.1

Adds a custom ModConfig element that combines the existing float slider with a numeric text-entry field. Both controls edit the same pending configuration value; valid typed values are clamped to the configured range and rounded to the 0.1 increment.

Version 1.1.1 also hardens packet and numeric input validation and corrects configuration tooltips.
