<div align="center">

<img src="./icon.png" width="80" alt="Movement Speed Limiter icon">

# Movement Speed Limiter 移动速度限制器

> **v4.1.0 Joint Validation Candidate / 联合验收候选** — development branch only. Published version badges, historical screenshots and release text below are retained pending Joint III acceptance and Joint IV v4.1.1 publication. / 以下为历史发行资料，尚未授权正式发行。

**Your speed. Your control.**

*Sometimes, faster isn't better.*

![Version](https://img.shields.io/badge/version-3.0.0-14b8a6)
![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

<img src="./icon_workshop.png" width="480" alt="Movement Speed Limiter artwork">

[🎮 Steam Workshop - Subscribe](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) / [🌐 English](#why-this-mod) / [🇨🇳 简体中文](#中文介绍) / [🧩 Collection](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975) / [📦 Releases](https://github.com/AnakinHuang/MovementSpeedLimiter/releases) / [💬 Issues](https://github.com/AnakinHuang/MovementSpeedLimiter/issues)

</div>

<a name="why-this-mod"></a>

## 💡 Why this mod?

In heavily modded Terraria, especially in late-game [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) playthroughs, equipment and buffs can make movement so fast that precise positioning becomes frustrating.

Your character becomes stronger, your equipment gets better, and your movement speed keeps increasing. A small adjustment in position turns into overshooting your destination; building, exploring and navigating platforms become unnecessarily frustrating.

I didn't want to remove the equipment bonuses I had earned, replace Terraria's movement system, or impose an arbitrary maximum velocity. I just wanted to move at a speed that felt comfortable.

That's why I created Movement Speed Limiter.

## ✨ Features

- Local debug mode (off by default), on-demand chat report and draggable live movement statistics window; bind both statistics keys in Controls.
- Shared local-player snapshots with jump-context and wing-hook sampling; unavailable samples are marked N/A.
- Optional versioned read-only panel provider for future Live Mod Config integration; existing scalar API retained.
- Normalize C# conventions and avoid duplicate movement packets when only diagnostic settings change.

- Six native movement adjustments: movement speed, run acceleration, held-jump duration, jump speed, wing duration and wing speed. Inspired by the [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) player editor.
- Optional [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) integration through its public scalar editor API.
- Native float sliders and precise numeric input (-5.0 to 10.0, step 0.1, default 0).
- Readable multiline bilingual configuration tooltips.
- Server mode for shared settings; Local mode for individual preferences.
- Multiplayer synchronization and packet validation.
- English and Simplified Chinese localization.
- No additional mod dependencies.

## 📸 Screenshots / 游戏截图

### 🎮 In-game demonstrations / 实机演示

<table>
<tr><th>English</th><th>简体中文</th></tr>
<tr><td><img src="docs/screenshots/demo_en_1.png" width="400" alt="Demonstration 1, English file"></td><td><img src="docs/screenshots/demo_zh_1.png" width="400" alt="实机演示 1，中文文件"></td></tr>
<tr><td><img src="docs/screenshots/demo_en_2.png" width="400" alt="Demonstration 2, English file"></td><td><img src="docs/screenshots/demo_zh_2.png" width="400" alt="实机演示 2，中文文件"></td></tr>
<tr><td><img src="docs/screenshots/demo_en_3.png" width="400" alt="Demonstration 3, English file"></td><td><img src="docs/screenshots/demo_zh_3.png" width="400" alt="实机演示 3，中文文件"></td></tr>
</table>

### ⚙️ Native configuration / 原生设置

<table>
<tr><th>Server Settings</th><th>Local Settings</th></tr>
<tr><td><img src="docs/screenshots/settings_server_en.png" width="400" alt="English server settings"></td><td><img src="docs/screenshots/settings_local_en.png" width="400" alt="English local settings"></td></tr>
<tr><th>服务端设置</th><th>本地设置</th></tr>
<tr><td><img src="docs/screenshots/settings_server_zh.png" width="400" alt="中文服务端设置"></td><td><img src="docs/screenshots/settings_local_zh.png" width="400" alt="中文本地设置"></td></tr>
</table>

Screenshots supplied by us show the accepted movement implementation. Server Settings selects the control mode; Local Settings controls personal adjustments in Local mode.

截图由我们提供，来自已验收的 v2.0.0 开发基线。服务端设置用于选择控制模式，本地设置用于本地模式下的个人属性调节。

## 🎮 Configuration

| Setting | Value |
| --- | --- |
| Default | `0.0` |
| Range | `-5.0` to `10.0` |
| Increment | `0.1` |

Open **Mod Configuration -> Server Settings** to choose a mode. In Local mode, use Local Settings to adjust your own values. Save the configuration to apply changes.

| Setting | Native effect |
| --- | --- |
| Movement Speed | Additive offset to moveSpeed |
| Movement Acceleration | Run acceleration multiplier |
| Jump Height | Held-jump duration, not exact tile height |
| Jump Speed | Native per-player jump speed boost |
| Flight Height / Duration | Maximum wing flight time |
| Flight Speed | Native horizontal and vertical wing parameters |

Zero leaves each attribute unchanged. Movement speed retains the original additive offset; the other five use factor `1+x` for nonnegative x and `1/(1-x)` for negative x. At -5 the factor is 1/6; at +10 it is 11. Start small: combined adjustments interact and extreme movement values may be impractical. These are not final speed or height percentages.

## 🌐 Multiplayer

| Mode | Behavior |
| --- | --- |
| Server | Six shared adjustments for all players |
| Local | Each player chooses their own six adjustments; clients send their settings to the server |

All players joining a multiplayer world must have the mod enabled and use the same compatible version. The v2 packet format is incompatible with v1; upgrade together. Local mode does not broadcast personal settings to other clients. This is a cooperative configuration tool, not an anti-cheat mechanism.

## ⚡ How it works

The mod applies an additive offset to `Player.moveSpeed`, adjusts native `jumpSpeedBoost`, `runAcceleration`, held-jump ticks and wing parameters using native hooks and a scoped jump-height detour. It does not directly override velocity, impose a hard cap or grant wings. New adjustments skip mounts; special flight mechanisms may bypass native hooks. Actual results depend on equipment, buffs, other mods and hook ordering. [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)'s jump-speed meter does not measure held-jump duration. See [technical review](docs/review_v2.0.1.md).

We passed all 27 final v2.0.1 release-candidate checks, including dedicated-server, reconnect, slot-reuse and controlled invalid-packet tests. We also completed the three-mod joint regression and tooltip validation. No noticeable new performance issue was observed in a large modpack; no independent benchmark is claimed. Universal mod compatibility is not guaranteed.

## 📦 Installation

- 🎮 **Steam Workshop:** [Subscribe on Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589), then enable the mod in tModLoader.
- 📦 **Manual:** Download [MovementSpeedLimiter.tmod](https://github.com/AnakinHuang/MovementSpeedLimiter/releases/latest/download/MovementSpeedLimiter.tmod) from the [latest published release](https://github.com/AnakinHuang/MovementSpeedLimiter/releases/latest) and place it in your tModLoader Mods directory and enable it.
- 🛠️ **From source:** Place the source folder named `MovementSpeedLimiter` in `Documents/My Games/Terraria/tModLoader/ModSources/`. Launch tModLoader, open **Workshop -> Develop Mods**, then select **Build + Reload** and enable the mod.

<a name="中文介绍"></a>

## 🇨🇳 中文介绍

**你的速度，由你掌控。**

*有时候，更快并不意味着更好。*

在[灾厄](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)等大型模组的后期，随着装备和 Buff 不断叠加，角色移动速度可能快到难以精准操作。我不想为了减速而舍弃装备，也不想粗暴地覆盖游戏原有的移动机制，只想让角色以自己觉得舒服的速度移动。

于是，Movement Speed Limiter 诞生了。

### ✨ 主要功能

- 六项原生运动属性调节：移动速度、移动加速度、跳跃高度、跳跃速度、飞行续航及飞行速度，而非强制限制最终速度。
- 可选通过 [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 通用协议进行实时编辑，无硬依赖。
- 原生滑动条与精确数值输入，范围 -5.0 至 10.0，步进 0.1，默认 0。
- 中英文配置提示分行显示。
- 服务端统一控制与本地独立控制双模式。
- 多人联机配置同步及网络数据验证。
- 支持简体中文与英文，无额外前置模组依赖。

### 📦 使用与安装

进入模组配置 -> 服务端设置，选择控制模式。本地模式下，在本地设置中调整个人数值并保存配置。0 不调整；移速保留加法偏移，其余五项正数 x 使用 1+x，负数 x 使用 1/(1-x)。跳跃高度指持续起跳时间，飞行高度指翅膀续航，并非直接指定格数。建议从较小数值开始，组合及极端数值可能影响操作。

可直接在 [Steam 创意工坊订阅](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589)，或从 [GitHub Release](https://github.com/AnakinHuang/MovementSpeedLimiter/releases/latest) 下载编译文件。源码编译方式见上方 Installation。

本模组使用原生属性与 Hook，不覆盖最终速度、不赋予翅膀；新增属性跳过坐骑，特殊飞行机制可能不受影响。[灾厄](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)跳跃速度统计不包含持续起跳时间。我们已通过 v2.0.1 最终候选版 27/27 验收，包含专用服务器、重连、栏位复用及受控异常数据包检查；我们也已通过三模组联合回归及提示优化验收；大型整合包中未观察到明显新增性能问题，但未进行独立性能基准测量。联机各方须使用兼容版本，v1 与 v2 数据包不兼容。不保证兼容所有模组，也不属于反作弊工具。

## 📋 Changelog / 更新日志

v2.0.1 consolidates the accepted six-attribute implementation and final series release resources. See [CHANGELOG.md](CHANGELOG.md), [release notes](RELEASE_NOTES.md) and [historical release notes](docs/releases/README.md).

v2.0.1 整合已验收的六项运动属性实现与系列发行资源。

## 🧩 Anakin's QoL Collection / 同系列模组

[🔗 View the complete collection / 查看完整合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

- 🧩 [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) - [💻 GitHub](https://github.com/AnakinHuang/LiveModConfig) / [🎮 Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384)
- 🧩 [Opacity & Transparency Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) - [💻 GitHub](https://github.com/AnakinHuang/OpacityTransparencyController) / [🎮 Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669)

All three mods work independently; [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) integration is optional. / 三个模组均可独立运行，[Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 联动为可选功能。

## 💬 Feedback & credits / 反馈与致谢

Feedback and contributions are welcome through [GitHub Issues](https://github.com/AnakinHuang/MovementSpeedLimiter/issues).

Thanks to the tModLoader community and [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) for inspiration.

## 📜 License / 开源协议

[MIT License](LICENSE).

---

<div align="center">

**Made for players who want to enjoy Terraria at their own pace.**

献给每一位希望按照自己的节奏享受泰拉瑞亚的玩家。

</div>

## v3.0.0 运动诊断

- 本地调试模式（默认关闭）、聊天栏详细统计和可拖动实时运动属性窗口；请在控制设置绑定两个统计快捷键。
- 共享本地玩家运动快照，在跳跃上下文和翅膀 Hook 中采样，不可用数据明确标记。
- 新增供后续 Live Mod Config 集成的可选版本化只读面板数据接口，保留原有标量接口。
- 统一 C# 代码规范，避免仅修改诊断设置时重复发送运动同步包。

### Native configuration theme / 原生设置主题

The native config page uses the series teal palette, themed setting rows and sliders, and localized vanilla item section icons. Configuration values, permissions and behavior remain unchanged. LMC v3.0.0 can mirror the eligible sections and native presentation metadata.

原生设置采用系列青绿主题、对应设置行及滑块颜色，并使用原生物品图标作为双语分区标识。不改变配置值、权限或功能；LMC v3.0.0 可同步可编辑分区及原生样式。
