# Ground Run Limiter (tModLoader 1.4.4)

A small source mod that reduces **grounded horizontal running speed** without
changing game speed, damage, attack speed, flight speed, or mount speed.

## Default settings

- Ground speed: `75%`
- Ground acceleration: `75%`

Both values appear as sliders in Mod Configuration. The configuration is
`ServerSide`, so the host/server's settings are synchronized to clients.

## Install

1. Close tModLoader.
2. Extract this ZIP. Copy the `GroundRunLimiter` folder into:
   `Documents/My Games/Terraria/tModLoader/ModSources/`
3. Start tModLoader.
4. Open **Workshop → Develop Mods**.
5. Select `GroundRunLimiter` and choose **Build + Reload**.
6. Enable the mod in **Mods** and reload the mods.
7. Open **Settings → Mod Configuration → Ground Run Limiter**.
8. Set the sliders. Host the world; the server-side config is synchronized.

All players joining the world must have the mod enabled. tModLoader's normal
mod synchronization should be used to ensure every client has the same mod.

## Suggested tuning

Start with:
- Ground speed: `75%`
- Ground acceleration: `100%`

If still too fast, try `50%` speed. If starting or changing direction feels
sluggish, raise acceleration toward `100%`.

## Scope and caveats

- The limiter runs in `ModPlayer.PostUpdateRunSpeeds`, after equipment and buff
  speed modifiers have been calculated.
- It only applies when `Player.velocity.Y == 0` and `Player.collideY` indicate
  ground contact, and it skips mounts.
- It is not a universal horizontal velocity clamp. It does not attempt to slow
  flight, dashes, grappling hooks, knockback, or special movement mechanics.
  A mod that directly overwrites horizontal velocity after this hook may bypass it.
- This is source code, not a precompiled `.tmod`. Build it with the installed
  tModLoader version so it links against that exact 1.4.4 Stable API.
