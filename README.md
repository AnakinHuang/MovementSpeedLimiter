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

All players joining a multiplayer world must have the mod enabled.

## Version 1.1.0

Adds a custom ModConfig element that combines the existing float slider with a numeric text-entry field. Both controls edit the same pending configuration value; valid typed values are clamped to the configured range and rounded to the 0.1 increment.
