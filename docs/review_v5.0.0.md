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
| tML 1.4.4.9 headless probe with MSL and a test accessory slot | 102/102 |
| Same probe with EVS 5.0.0, Antisocial 1.7, AccBag 1.161 and LMC 4.3.1 | 127/127, including the 102 above |
| LMC discovery | 38 client and 37 server controls |

The headless tests exercise real items, recipes, config cloning, slot changes, two player objects and simulated network frames. The mixed run loads a test build of the client-only LMC source with its side changed to Both and invokes its editor under simulated client conditions. The test harness and dependencies are excluded from the shipping mod. The tML compiler reported CS1701 for the Newtonsoft.Json runtime reference. No compiler errors.

仍需在图形客户端核对中英文排版、原生输入、LMC 显示和换号手感。联机测试使用模拟消息，仍需真人联机确认主机、访客和中途加入的表现。
