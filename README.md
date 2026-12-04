<div align="center">

<img src="./icon.png" width="80" alt="Movement Speed Limiter icon">

# Movement Speed Limiter

**Your speed. Your control.**

*Sometimes, faster isn't better.*

![Version](https://img.shields.io/badge/version-1.1.3-14b8a6)
![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

<img src="./icon_workshop.png" width="480" alt="Movement Speed Limiter artwork">

[Steam Workshop — Subscribe](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) · [English](#why-this-mod) · [简体中文](#中文介绍) · [Releases](https://github.com/AnakinHuang/MovementSpeedLimiter/releases) · [Issues](https://github.com/AnakinHuang/MovementSpeedLimiter/issues)

</div>

## Development branch

This branch prepares the accepted v2.0.0 feature baseline for v2.0.1 integration. The stable published version remains v1.1.3. See [development design and test gate](docs/v2-development.md) for the five additional movement settings, native hooks and limitations. The updated screenshots show the development baseline; remaining public feature descriptions still describe the stable release until final integration.

本分支为尚未验收的 v2.0.0 开发版，公开稳定版本仍为 v1.1.3。新增五项属性及测试要求见开发文档。

## Why this mod?

In heavily modded Terraria, especially in late-game Calamity playthroughs, equipment and buffs can make movement so fast that precise positioning becomes frustrating.

Your character becomes stronger, your equipment gets better, and your movement speed keeps increasing. A small adjustment in position turns into overshooting your destination; building, exploring and navigating platforms become unnecessarily frustrating.

I didn't want to remove the equipment bonuses I had earned, replace Terraria's movement system, or impose an arbitrary maximum velocity. I just wanted to move at a speed that felt comfortable.

That's why I created Movement Speed Limiter.

## ✨ Features

- Native movement-speed modifier adjustment, inspired by the DragonLens player editor.
- Native float slider and precise numeric input.
- Server mode for shared settings; Local mode for individual preferences.
- Multiplayer synchronization and packet validation.
- English and Simplified Chinese localization.
- No additional mod dependencies.

## 📸 Screenshots / 游戏截图

### In-game demonstrations / 实机演示

<table>
<tr><th>English</th><th>简体中文</th></tr>
<tr><td><img src="docs/screenshots/demo_1_en.png" width="400" alt="Demonstration 1, English file"></td><td><img src="docs/screenshots/demo_1_zh.png" width="400" alt="实机演示 1，中文文件"></td></tr>
<tr><td><img src="docs/screenshots/demo_2_en.png" width="400" alt="Demonstration 2, English file"></td><td><img src="docs/screenshots/demo_2_zh.png" width="400" alt="实机演示 2，中文文件"></td></tr>
<tr><td><img src="docs/screenshots/demo_3_en.png" width="400" alt="Demonstration 3, English file"></td><td><img src="docs/screenshots/demo_3_zh.png" width="400" alt="实机演示 3，中文文件"></td></tr>
</table>

### Native configuration / 原生设置

<table>
<tr><th>Server Settings</th><th>Local Settings</th></tr>
<tr><td><img src="docs/screenshots/server_settings_en.png" width="400" alt="English server settings"></td><td><img src="docs/screenshots/local_settings_en.png" width="400" alt="English local settings"></td></tr>
<tr><th>服务端设置</th><th>本地设置</th></tr>
<tr><td><img src="docs/screenshots/server_settings_zh.png" width="400" alt="中文服务端设置"></td><td><img src="docs/screenshots/local_settings_zh.png" width="400" alt="中文本地设置"></td></tr>
</table>

The screenshots are supplied by the maintainer from the accepted v2.0.0 development baseline. Server Settings selects the control mode; Local Settings controls personal adjustments in Local mode. Final visual and documentation review remains pending.

截图由维护者提供，来自已验收的 v2.0.0 开发基线。服务端设置用于选择控制模式，本地设置用于本地模式下的个人属性调节。最终视觉与文档审查待完成。

## 🎮 Configuration

| Setting | Value |
| --- | --- |
| Default | `0.0` |
| Range | `-5.0` to `10.0` |
| Increment | `0.1` |

Open **Mod Configuration → Server Settings** to choose a mode. In Local mode, use Local Settings to adjust your own value. Save the configuration to apply changes.

Negative values reduce the modifier, positive values increase it, and zero leaves it unchanged. For example, `-3.0` subtracts 3.0 from the modifier. Start with small adjustments; extreme negative values may impair movement.

## Multiplayer

| Mode | Behavior |
| --- | --- |
| Server | One shared adjustment for all players |
| Local | Each player chooses their own adjustment; clients send their value to the server |

All players joining a multiplayer world must have the mod enabled. This is a cooperative configuration tool, not an anti-cheat mechanism.

## ⚡ How it works

The mod applies an additive offset to `Player.moveSpeed` in `ModPlayer.PostUpdateEquips`. It does not directly override velocity or impose a hard speed cap. Actual movement depends on equipment, buffs, other mods and hook ordering.

Single-player, Host & Play, dedicated server, and Calamity gameplay have been tested by the maintainer. Universal mod compatibility is not guaranteed.

## 📦 Installation

- **Steam Workshop:** [Subscribe on Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589), then enable the mod in tModLoader.
- **Manual:** Download [MovementSpeedLimiter.tmod](https://github.com/AnakinHuang/MovementSpeedLimiter/releases/latest/download/MovementSpeedLimiter.tmod) from the [latest published release](https://github.com/AnakinHuang/MovementSpeedLimiter/releases/latest) and place it in your tModLoader Mods directory and enable it.
- **From source:** Place the source folder named `MovementSpeedLimiter` in `Documents/My Games/Terraria/tModLoader/ModSources/`. Launch tModLoader, open **Workshop → Develop Mods**, then select **Build + Reload** and enable the mod.

## 中文介绍

**你的速度，由你掌控。**

在灾厄等大型模组的后期，随着装备和 Buff 不断叠加，角色移动速度可能快到难以精准操作。我不想为了减速而舍弃装备，也不想粗暴地覆盖游戏原有的移动机制，只想让角色以自己觉得舒服的速度移动。

于是，Movement Speed Limiter 诞生了。

### 主要功能

- 基于原版移动速度属性进行调整，而非强制限制最终速度。
- 原生滑动条与精确数值输入，范围 -5.0 至 10.0，步进 0.1。
- 服务端统一控制与本地独立控制双模式。
- 多人联机配置同步及网络数据验证。
- 支持简体中文与英文，无额外前置模组依赖。

### 使用与安装

进入模组配置 → 服务端设置，选择控制模式。本地模式下，在本地设置中调整个人数值并保存配置。负数减速，正数加速，0 不调整。建议从较小数值开始尝试。

可直接在 [Steam 创意工坊订阅](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589)，或从 [GitHub Release](https://github.com/AnakinHuang/MovementSpeedLimiter/releases/latest) 下载编译文件。源码编译方式见上方 Installation。

本模组通过 `PostUpdateEquips` 调整 `Player.moveSpeed`，实际效果取决于装备、Buff 和其他模组。已由维护者完成单人、房主联机、专用服务器及灾厄环境测试，但不保证兼容所有模组，也不属于反作弊工具。

## Changelog / 更新日志

Version 1.1.3 is a Workshop metadata and visual update to remove the incorrectly selected Translation category and add unified gold pixel-art borders to all three mod icons. English and Simplified Chinese localization, gameplay, configuration schema and multiplayer synchronization remain unchanged.

v1.1.3 修正创意工坊分类标签，移除误选的 Translation 标签，并为三个规格的模组图标添加统一金色像素边框，完善系列化视觉设计。中英文支持、游戏机制、配置结构及多人联机同步逻辑保持不变。 See [CHANGELOG.md](CHANGELOG.md) and [release notes](RELEASE_NOTES.md).

## 💬 Feedback & credits / 反馈与致谢

Feedback and contributions are welcome through [GitHub Issues](https://github.com/AnakinHuang/MovementSpeedLimiter/issues).

Thanks to the tModLoader community and DragonLens for inspiration.

## License / 开源协议

[MIT License](LICENSE).

---

<div align="center">

**Made for players who want to enjoy Terraria at their own pace.**

献给每一位希望按照自己的节奏享受泰拉瑞亚的玩家。

</div>
