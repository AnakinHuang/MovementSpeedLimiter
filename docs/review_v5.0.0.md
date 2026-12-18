# MSL v5.0.0 RC1 / 预设与回收器审查

Reviewed against 36b4c56 on 2026-12-18. The last released code was v4.4.0 (176e9da). The intervening change was documentation.

## Existing behavior retained / 保留原有行为

- Six basic movement adjustments retain their ranges, rounding, sync, scaling and explicit wing cutoff. The other 24 values keep their independent ranges and hooks for running, falls, wings, rocket boots, water, grapples, combat and construction.
- Native numeric controls, the 81 statistics IDs and order, optional LMC/SBM integrations, guest edit permissions and the global choice of Server or Local remain in place.
- No dependencies, character save tags, bank writes or extra effects from equip callbacks. Existing characters without recyclers continue using the old settings in Default.

## Findings and changes / 问题与处理

- A single client or server config used to apply the same values to every character in that scope. The five value snapshots now share one normalization policy. The original flat JSON belongs to Default. Editing a preset does not equip it.
- LMC discovers top-level scalar controls. A nested editor would hide the sliders from LMC 4.3.1. The public controls keep their order and act on the selected preset. Resetting visible controls in LMC keeps the editor on the selected preset. Resetting a native config page restores all five in that scope.
- tML 1.4.4 uses a shared receive buffer. The previous length comparison could discard a valid Local settings packet. The reader now validates the frame length before passing an isolated 48-byte payload to the existing decoder. Server mode selects values exclusively from the server config.
- Identical duplicates count separately. The active loadout, unlocked accessory slots, vanity accessory slots, backpack and Void Vault count. The cursor, inactive loadouts, other banks and items nested inside third-party containers do not count.
- The five item types use the original 30 px MSL dial. Each has one stone recipe and four direct conversions. Shimmer decrafting is disabled for the conversion cycle.

## Validation / 验证

| Check | Result |
| --- | --- |
| Config lifecycle and movement policy | 125/125, including the original 89 |
| Terraria 1.4.4.9 headless probe with MSL and a test accessory slot | 102/102 |
| Same probe with EVS 5.0.0, Antisocial 1.7, AccBag 1.161 and LMC 4.3.1 | 127/127, including the 102 above |
| LMC discovery | 38 client and 37 server controls |

The headless tests exercise real items, recipes, config cloning, slot changes, two player objects and simulated network frames. The mixed run loads a test build of the client-only LMC source with its side changed to Both and invokes its editor under simulated client conditions. The test harness and dependencies are excluded from the shipping mod. The tML compiler reported CS1701 for the Newtonsoft.Json runtime reference. No compiler errors.

## Release review / 发行审查

2026-12-18. The maintainer accepted MSL v5.0.0 RC1 in game, **18/18**. Retain the tested binary from source `2e49917` for publication. The review covers this build only.

| Artifact | SHA-256 |
| --- | --- |
| `MSL_v5.0.0_RC1.zip` | `253d71b1a16cd0827a770a0b300c9991002a2021e440f4c114d599b3f7877523` |
| `MovementSpeedLimiter.tmod` (105,579 bytes) | `759461cbe4e5db95e88ef019be7d8669c6b7e29ec27a34808f60f969dbd85ee0` |

- Rechecked the tModLoader 2026.10.3.1 archive and embedded English and Chinese resources. The compiled assembly matches the portable PDB. All 32 source checksums match after accounting for the compiler's UTF-8 preamble.
- Repeated the two probe runs with the signed-off MSL binary. The mixed run now uses EVS v5.0.0 RC3. Both counts above held, as did the 38 client and 37 server LMC controls.
- Offline tests passed 125 config and movement checks, 47 statistics and status checks and 12 text normalization tests. No release archive, tag or Workshop upload was created during review.

实机验收由维护者确认。自动化联机检查使用模拟消息，未另行连接两台图形客户端。同一角色在背包和虚空袋各带一个回收器时会回到默认预设，即使两个回收器型号相同。
