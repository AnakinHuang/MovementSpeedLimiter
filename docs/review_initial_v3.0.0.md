# v3.0.0 development review

Baseline: a75395a9b09cc1f1b20342ef601e480ed7fe002c (v2.0.1). Static review, not an in-game validation.

- Existing six adjustments, native hooks and packet payload remain unchanged. Local diagnostic fields do not enter the wire format. Duplicate normalized settings are skipped, with forced entry sync.
- Shared static jump values sampled only inside the existing jump calculation hook and restored by the existing try/finally. Jump-speed base timing in PostUpdateEquips requires further verification against the installed game.
- Wing samples are MSL-stage observations and reset per update. No additional physics hooks.
- Debug logs are local, state-change based and throttled. Numeric snapshots are local-only; formatting is demand-driven. UI and keybinds are client-only.
- LMC integrations negotiate independent versions; no hard reference. The future LMC consumer remains deferred.
- Native float input claims and releases text ownership and cancels on focus loss/deactivation. Verify native save/cancel and IME behavior in-game.
- Grapple observation moved before the vanilla end-of-update reset; unavailable when run hook does not execute. Invalid control mode falls back to Server. UI viewport fallback and auto-scaled header buttons follow LMC patterns.
- Verify with installed tML 1.4.4: build, both languages, keybinds, UI scaling/scroll/drag/layout, dead/respawn and world transitions, all six adjustments, Calamity/DragonLens, server/local multiplayer, and dedicated server. No compilation or runtime tests were executed in the connector environment.

## Collection chat output convention

- Each independent print report or diagnostic event begins with `[MOD]` alone on its own line. The localized title/message and subsequent details begin on the next line without repeating the identifier. No extra blank line is required. Use `[MSL]`, `[LMC]` and `[PEOC]` respectively.
- Preserve the mod's established accent color throughout the report (MSL: RGB 110, 215, 180). Apply the same convention with the respective mod acronym and accent color in future LMC and PEOC updates.
- User-reported baseline validation at `d9866e7`: 46/46 passed, including tML Build + Reload and in-game/multiplayer checks. The subsequent chat-format-only change requires a brief presentation regression check; no movement, networking, UI or localization changes.
- User-reported final validation at `26f7678`: 50/50 passed, including the four incremental chat-format checks. The subsequent identifier-only header refinement needs a presentation/build check; no gameplay changes.

## Shared precision control polish

Use the same font-independent pixel step symbols as LMC v3.0.0 in native numeric config and statistics opacity controls. Button dimensions, events, ranges, steps, config storage and gameplay remain unchanged. LMC now implements the matching Read-only Panel API v1 consumer on its development branch; cross-mod runtime verification is pending. This presentation-only MSL update needs Build + Reload and button regression testing.

## Final shared UI convention

Match LMC v3.0.0: 10 UI pixel maximum +/- symbol span, two-pixel stroke, one-pixel black outline drawn before fill, white normal and gold hover. Preserve hitboxes, event handlers and step sizes. Statistics background opacity now ranges from 10% to 100%, default 75%, 5% increments. No gameplay or protocol changes. User-reported prior MSL baseline and LMC joint regression passed; incremental build and UI checks pending.
