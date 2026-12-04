# v2.0.0 development candidate — native movement adjustments

Baseline: v1.1.3 source plus the maintainer's newly committed icons (24cc7bcb38a3cca500d0e891abdd59a00f1b04e1). The main branch and existing releases must remain stable. The development branch is not a published release.

## Scope and references

- Keep the original additive Player.moveSpeed behavior, config type names, SpeedAdjustment field, range and step. DragonLens PlayerEditor uses the same native attribute approach: https://github.com/ScalarVector1/DragonLens/blob/master/Content/Tools/Editors/PlayerEditor.cs
- tML 1.4.4 Player patch documents moveSpeed and runAcceleration update order, static jump recalculation and native wing hooks: https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/Player.cs.patch
- Calamity independently uses native wingTimeMax and wing speed hooks and edits UpdateJumpHeight: https://github.com/CalamityTeam/CalamityModPublic/blob/1a8cebd27ec5615316b78f71973446b5528d2b78/ILEditing/BalancingILChanges.cs ; https://github.com/CalamityTeam/CalamityModPublic/blob/1a8cebd27ec5615316b78f71973446b5528d2b78/Items/CalamityGlobalItem.cs ; https://github.com/CalamityTeam/CalamityModPublic/blob/1a8cebd27ec5615316b78f71973446b5528d2b78/Items/Accessories/AscendantInsignia.cs
- Independent implementation, no third-party code copied or additional dependencies. No IL edits or direct velocity overrides. Two method detours for scoped static jump adjustment; native ModPlayer and GlobalItem hooks elsewhere.

## Semantics

| Setting | Effect | Range | Step |
| --- | --- | --- | --- |
| SpeedAdjustment | additive moveSpeed offset | -5..10 | 0.1 |
| AccelerationAdjustment | runAcceleration factor 1+x after native speed calculation | -0.9..5 | 0.1 |
| JumpHeightAdjustment | native jumpHeight (held-jump ticks), rounded with minimum 1 | -0.9..5 | 0.1 |
| JumpSpeedAdjustment | native calculated jumpSpeed factor 1+x | -0.9..5 | 0.1 |
| FlightHeightAdjustment | wingTimeMax factor 1+x, rounded with minimum 1 for positive original | -0.9..5 | 0.1 |
| FlightSpeedAdjustment | horizontal wing speed/acceleration and five ascent parameters factor 1+x | -0.9..5 | 0.1 |

All defaults are 0 (unchanged); every control uses 0.1 increments. Each row has a precise text input with +/- above a native FloatElement bound to the same pending field. The tML text box class is internal, so the small adapter uses the public Terraria input pipeline; Enter/outside click commits, Escape cancels, slider and buttons read/write the same value. Effective config and packet values are clamped and rounded to one decimal (including legacy off-grid values); JSON field names/types are unchanged. The original field and config class names remain compatible with old JSON. Jump height is not a tile height; jump speed is not gravity. Wing duration does not refill wingTime or create wings. Movement speed affects acceleration already; wing acceleration can interact with the run acceleration setting. Jump speed, jump duration and wing ascent interact in native physics, so sliders do not guarantee independent final velocity or height ratios. New adjustments skip mounts. Special wings, infinite flight, extra jumps, grapples, custom movement and other mods' later hooks may behave differently. GlobalItem wing hooks only cover the item-backed native wing path (texture-only wings may not invoke them).

Static jump fields are modified only after native UpdateJumpHeight inside the current Player.Update; a finally block restores incoming values when changed, including nested updates. Calls outside that scope remain untouched. Verify the actual hook signatures and ordering with installed tML and Calamity; no runtime claim yet. This is deliberately not an IL patch.

## Multiplayer

Retain Server/Local selection and v1 local application policy. Local config edits and local world entry send a 25-byte payload (type 1 plus six floats). Server accepts only exact lengths, recognized type, finite values and an active sender, clamps per-field bounds and caches by actual sender even in Server mode. Reset cache on initialization/disconnect. No per-tick packets. v1 packet type 0 is rejected; all peers should upgrade together. Local mode does not broadcast others' preferences; remote client visual prediction follows the previous policy. This is cooperative, not anti-cheat.

Live Mod Config v1.1.0 introduces the optional scalar editor registration protocol; register the editor once in PostSetupContent for float. No hard dependency and no field-name whitelist; older LMC v1.0.0 will still recognize only SpeedAdjustment. The unregistered legacy MSL v1.x custom slider is omitted by LMC v1.1.0, so coordinate the two upgrades.

## Local acceptance gate (pending)

- Build + Reload on installed tML 1.4.4; verify On_Player hook signatures, no warnings or exceptions; HJSON canonical formatting and bilingual labels.
- Load old v1 configs (nonzero speed in each mode), verify preserved speed, five zeros and identical zero-setting gameplay.
- Test each new setting in isolation with negative, zero and positive values; test range endpoints and precise input including 0.1, Enter/Escape/outside click, slider and +/- synchronization. Check combined acceleration/speed/flight effects.
- Measure repeatable held/tapped jump height and duration, start speed, extra jumps, inverted gravity, and no change to mounts. Test two players with different jump settings and a neutral third player, including slot reuse/rejoin. Check Calamity interactions and reload/unload.
- Test wings equipped/unequipped, ground refill, airborne decrease/increase (no unintended refill), wing swap, vanilla and Calamity wings, infinite flight, hover, mounts and nonstandard flight. Compare horizontal and vertical speed and duration.
- Host & Play and dedicated server, both modes, live edits, Server-to-Local switch, reconnect, stale slot reuse, malformed packet, non-finite values and range clamping.
- Verify Live Mod Config old field still works, then verify all six fields with LMC v1.1.0. No release until actual build and local regression are accepted.

Version 2.0.0 in build.txt is for the development build; new icons were already committed by maintainer. Public docs, new screenshots, release checks and final package validation follow functional acceptance. Do not tag or publish yet.

## UI and interoperability refinement

All 12 config declarations (local and server) use a 0.1 increment. The existing custom editor type name is retained for optional registration. Native FloatElement is a child bound to the same member; no shadow property, reflection of private UI, duplicated config data or dependency. Test long bilingual labels, minimum UI scale, text input focus, config Save/Cancel, reset, and both synchronization directions. Actual build and visual review pending.
