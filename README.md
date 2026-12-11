<div align="center">

<img src="icon.png" width="80" alt="Movement Speed Limiter icon">

<h1 align="center"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/title_light.svg"><img src="docs/assets/movement_speed_limiter/title_light.svg" width="632" alt="Movement Speed Limiter 移动速度限制器"></picture></h1>

<picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/slogan_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/slogan_light.svg"><img src="docs/assets/movement_speed_limiter/slogan_light.svg" alt="Your speed. Your control."></picture>

**你的速度，由你掌控。**  
*Sometimes, faster isn't better.*

<img src="icon_workshop.png" width="360" alt="Movement Speed Limiter artwork">

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/MovementSpeedLimiter/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/MovementSpeedLimiter/issues) / [🧩 Collection / 合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[English](#english) / [简体中文](#simplified-chinese) / [Screenshots / 游戏截图](#screenshots)

![Source version](https://img.shields.io/badge/version-v4.2.0-6ED7B4)

</div>

<a id="english"></a>

## 🌐 English

### 💡 Why we made this mod

In late-game [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) and other large modpacks, equipment and Buffs can make movement so fast that precise positioning becomes frustrating. We wanted comfortable movement without giving up earned equipment or replacing Terraria's movement system.

Inspired by [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748), MSL adjusts native attributes rather than overriding final velocity. Tune movement, acceleration, jumps and flight separately or together, without sacrificing the equipment that earned those bonuses.

### ✨ Features

- **Six native adjustments:** Movement speed, run acceleration, held-jump duration, jump speed, wing duration and wing speed. Precise input, +/- buttons and sliders; -5.0 to 10.0, step 0.1, default 0.0.
- **Global controls:** Synchronize all six base adjustments to one value, or scale their adjustment magnitudes from 0-200% (step 1%, default 100%). Both switches default off. Scaling preserves saved base values; enable scaling before editing its multiplier.
- **Multiplayer control:** Server (Shared) is the default; Local (Individual) lets each player use personal settings. Server settings are host-protected by default.
- **Live statistics:** 76 statistics cover movement, survival, class combat modifiers, summoning and utility. Right-click the default-on status Buff to open or close statistics; bind the two statistics shortcuts in Controls.
- **Optional integrations:** [Live Mod Config (LMC)](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) supports eligible live settings and read-only statistics; [Summon & Buff Manager (SBM)](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) supports the status panel. Both are optional.
- **Quality of life:** bilingual native tooltips, optional welcome guide, movable statistics window and opt-in local debug logging.

### 🎮 Getting started

Open Mod Configuration -> Movement Speed Limiter -> Server Settings and choose a configuration mode. Use the corresponding settings page, adjust small values first, and save. Zero means no adjustment. The two global controls are independent: synchronization changes all six saved bases (editing an individual value exits sync); scaling multiplies the bases, rounds to tenths and clamps to their original ranges. When both are on, synchronization comes first. Scaling adjusts the signed offsets, not final movement speed.

Movement speed adds an offset to the native movement multiplier. The other five use factor `1+x` for nonnegative x and `1/(1-x)` for negative x. Jump height means held-jump duration, not exact height in tiles; flight duration does not grant infinite flight.

### 🛠️ Stability & Compatibility

Both sides must install compatible versions in multiplayer; upgrade together (v1 and v2 packets differ). MSL does not impose a hard speed cap or grant wings. Special movement, mounts and custom flight may not follow all native adjustment paths. Statistics distinguish observed samples from unavailable values; later mods may change sampled values. The status Buff occupies one real native slot and waits when full; it grants no gameplay bonuses. This is a cooperative QoL tool, not anti-cheat. No additional mod dependencies; English and Simplified Chinese.

<a id="simplified-chinese"></a>

## 🇨🇳 简体中文

**你的速度，由你掌控。**  
*有时候，更快并不意味着更好。*

### 💡 开发初衷

在灾厄等大型整合包后期，装备与 Buff 的叠加可能使角色快到难以精准走位。我们希望不舍弃已经获得的装备、不替换原生运动机制，也能舒适地移动。

受 [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) 启发，MSL 调整原生属性，而非覆盖最终速度。无需舍弃带来属性加成的装备，即可独立或统一调整移动、加速、跳跃及飞行体验。

### ✨ 主要功能

- **六项原生运动属性：** 移动速度、移动加速度、跳跃高度（持续起跳时间）、跳跃速度、飞行续航及飞行速度。支持精确输入、加减按钮及滑块；范围 -5.0 至 10.0，步进 0.1，默认 0.0。
- **全局调整：** 将六项基准调整量同步至同一数值，或以 0-200% 整体倍率缩放调整量（步进 1%，默认 100%）。两项开关均默认关闭；缩放保留基准值，开启全局倍率后才可调整倍率数值。
- **多人联机控制：** 默认服务端统一控制；本地独立控制允许每位玩家使用自己的设置。服务端设置默认仅房主可修改。
- **实时统计：** 76 项统计涵盖运动、生存、各职业战斗属性、召唤及实用属性。右键默认开启的状态 Buff 可打开或关闭统计；在控制设置中绑定两个统计快捷键。
- **可选联动：** [模组实时配置器（LMC）](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384)支持符合条件的实时设置及只读统计；[召唤与Buff管理器（SBM）](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157)支持状态面板。均非必需依赖。
- **体验优化：** 双语原生悬停提示、可选欢迎语、可移动统计窗口及默认关闭的本地调试日志。

### 🎮 使用方式

进入模组配置 -> 移动速度限制器 -> 服务端设置，选择配置模式。在对应设置页面从小幅调整开始并保存。0 表示不调整。全局同步与整体倍率缩放相互独立：同步修改六项保存的基准值（编辑单项会退出同步）；缩放计算基准调整量的倍率、舍入至一位小数并限制在原范围内。两项同时开启时先同步再缩放。缩放的是带符号的调整量，而不是最终移速。

移速使用原生运动倍率的加法偏移；其余五项正数 x 使用 `1+x`，负数使用 `1/(1-x)`。跳跃高度指持续起跳时间，并非精确格数；飞行续航不赋予无限飞行。

### 🛠️ 稳定性与兼容性

联机双方均需安装兼容版本，并同步升级（v1 与 v2 数据包不兼容）。MSL 不强制设置移速上限，也不赋予翅膀。特殊移动、坐骑及自定义飞行可能不经过全部原生调整路径。统计区分实际观察与不可用数据，后续模组可能修改采样值。状态 Buff 占用一个原生 Buff 栏位，满栏时等待空位，不提供额外属性。本工具用于合作式体验优化，并非反作弊工具。中英双语，无额外前置依赖。

<a id="screenshots"></a>

## 📸 Screenshots / 游戏截图

> These real in-game captures retain the original Icon v2 appearance. Current approved artwork uses Icon v3; historical screenshots are preserved without retouching. / 真实实机截图保留拍摄时的 Icon v2 外观，现行正式美术采用 Icon v3；历史截图保留原样，不进行修饰。

Real in-game captures from the accepted core. Paired images show the same feature, not necessarily identical values or scroll positions. / 已验收核心的真实实机画面；双语组展示同一功能，不一定采用完全相同的数值或滚动位置。

### Status Buff and live movement statistics / 运动状态 Buff 与实时属性

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_status_buff_en.png" width="420" alt="Status Buff and live movement statistics"> | <img src="docs/screenshots/screenshot_status_buff_zh.png" width="420" alt="运动状态 Buff 与实时属性"> |

### Local movement adjustments / 本地运动属性精确调整

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_native_local_en.png" width="420" alt="Local movement adjustments"> | <img src="docs/screenshots/screenshot_native_local_zh.png" width="420" alt="本地运动属性精确调整"> |

### Server permissions, modes and global controls / 服务端权限、配置模式与全局调整

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_native_server_en.png" width="420" alt="Server permissions, modes and global controls"> | <img src="docs/screenshots/screenshot_native_server_zh.png" width="420" alt="服务端权限、配置模式与全局调整"> |

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) - subscribe and enable in tModLoader / 订阅并在 tModLoader 启用。
- 📦 [GitHub Releases / 正式版本](https://github.com/AnakinHuang/MovementSpeedLimiter/releases) - install a matching published `.tmod` in the Mods folder / 下载已发行的对应版本并放入 Mods 目录。
- 🛠️ Source / 源码：place `MovementSpeedLimiter` under `ModSources`, keep the native `tModLoader.targets`, then Workshop -> Develop Mods -> Build + Reload. / 将同名源码目录放入 ModSources，保留原生 targets 文件，构建并重载。
- Multiplayer / 联机：install matching versions on both clients and server / 客户端及服务器均需安装匹配版本。

## 📋 Changelog & documentation / 更新日志与文档

[CHANGELOG.md](CHANGELOG.md) / [Release notes / 发行说明](RELEASE_NOTES.md) / [Development Standard / 开发规范](docs/development_standard.md) / [Historical releases / 历史版本](docs/releases/README.md)

[HUD & Statistics V1](docs/api_public_v1.md) / [Read-only Panel API / 只读面板协议](docs/api_read_only_panel_v1.md) / [Statistics V2 / 统计协议](docs/api_statistics_v2.md) / [Screenshot index / 截图索引](docs/screenshots/README.md)

## 🧩 Anakin's QoL Collection / 同系列模组

<div align="center">

<a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975"><img src="docs/assets/collection/background/background.png" width="720" alt="Anakin's QoL Collection artwork / 模组合集美术"></a>

**Your game. Your control. / 你的游戏，由你掌控。**

*Five independent quality-of-life mods. One consistent experience.*  
*五个独立的体验优化模组，一套统一的游玩体验。*

[🎮 View the collection / 查看合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

</div>

- <img src="docs/assets/live_mod_config/icon_small.png" width="30" height="30" alt="LiveModConfig icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/live_mod_config/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/live_mod_config/title_light.svg"><img src="docs/assets/live_mod_config/title_light.svg" width="243" height="30" alt="Live Mod Config 模组实时配置器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) / [💻 GitHub](https://github.com/AnakinHuang/LiveModConfig)
- <img src="docs/assets/opacity_transparency_controller/icon_small.png" width="30" height="30" alt="OpacityTransparencyController icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/opacity_transparency_controller/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/opacity_transparency_controller/title_light.svg"><img src="docs/assets/opacity_transparency_controller/title_light.svg" width="376" height="30" alt="Opacity &amp; Transparency Controller 透明度控制器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) / [💻 GitHub](https://github.com/AnakinHuang/OpacityTransparencyController)
- <img src="docs/assets/summon_buff_manager/icon_small.png" width="30" height="30" alt="SummonBuffManager icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/summon_buff_manager/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/summon_buff_manager/title_light.svg"><img src="docs/assets/summon_buff_manager/title_light.svg" width="331" height="30" alt="Summon &amp; Buff Manager 召唤与Buff管理器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) / [💻 GitHub](https://github.com/AnakinHuang/SummonBuffManager)
- <img src="docs/assets/equipment_vanity_switch/icon_small.png" width="30" height="30" alt="EquipmentVanitySwitch icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/equipment_vanity_switch/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/equipment_vanity_switch/title_light.svg"><img src="docs/assets/equipment_vanity_switch/title_light.svg" width="349" height="30" alt="Equipment &amp; Vanity Switch 装备与时装切换器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368) / [💻 GitHub](https://github.com/AnakinHuang/EquipmentVanitySwitch)

All five mods are independently usable; integrations are optional. / 五个模组均可独立使用，联动为可选功能。

## 💬 Feedback & credits / 反馈与致谢

[GitHub Issues](https://github.com/AnakinHuang/MovementSpeedLimiter/issues). Thanks to the tModLoader community and [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) for inspiration. / 感谢 tModLoader 社区及 DragonLens 带来的启发。

## 📜 License / 开源协议

[MIT License](LICENSE).

---

<div align="center">

**Made for players who want to enjoy Terraria at their own pace.**

献给每一位希望按照自己的节奏享受泰拉瑞亚的玩家。

</div>
