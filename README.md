# Movement Speed Limiter

A configurable movement-speed adjustment mod for tModLoader 1.4.4+.

Movement Speed Limiter follows the same core approach used by DragonLens' player editor: it applies an additive offset to the vanilla `Player.moveSpeed` multiplier in `ModPlayer.PostUpdateEquips`.

## Settings

- Default adjustment: `0.0` (no change)
- Allowed range: `-5.0` to `10.0`
- Increment: `0.1`
- Example: `-3.0` subtracts 3.0 from the movement-speed multiplier.

The value is a multiplier offset, not a final percentage. It is not a direct velocity clamp. The final result depends on the player's other equipment, buffs, and modded movement-speed effects.

## Multiplayer modes

- **Server**: the host/server applies one shared adjustment to all players.
- **Local**: each player uses their own client-side adjustment. Clients send their value to the server, where it is applied to that player's server-side simulation.

The host player's Local-mode behavior should be verified in Host & Play, since tModLoader's host process differs from a dedicated server/client setup.

## Install from source

1. Close tModLoader.
2. Place this folder, named `MovementSpeedLimiter`, in:
   `Documents/My Games/Terraria/tModLoader/ModSources/`
3. Launch tModLoader.
4. Open **Workshop → Develop Mods**.
5. Select **MovementSpeedLimiter** and choose **Build + Reload**.
6. Enable the mod and reload.

All players joining a multiplayer world must have the mod enabled.

## Notes

- The adjustment is applied in `PostUpdateEquips`, after equipment effects have been calculated.
- It affects the vanilla movement-speed multiplier, which influences horizontal maximum running speed and acceleration.
- It does not directly change jump velocity, gravity, or vertical movement.
- tModLoader's native `SliderAttribute` supports integer and enum fields, not floating-point fields. This mod therefore uses a precise numeric float input with 0.1 increments instead of a misleading integer slider.
- Build and test against the exact tModLoader 1.4.4 Stable installation before publishing.
