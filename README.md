<div align="center">

<img src="icon.png" width="80" alt="Movement Speed Limiter icon">

<h1 align="center"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/title/dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/title/light.svg"><img src="docs/assets/movement_speed_limiter/title/light.svg" width="632" alt="Movement Speed Limiter 移动速度限制器"></picture></h1>

<picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/slogan/dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/slogan/light.svg"><img src="docs/assets/movement_speed_limiter/slogan/light.svg" alt="Your speed. Your control."></picture>

**你的速度，由你掌控。**  
*Sometimes, faster isn't better.*

![Source version](https://img.shields.io/badge/version-v4.4.0-6ED7B4) ![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue) [![Code: MIT](https://img.shields.io/badge/Code-MIT-yellow.svg)](LICENSE)

<img src="icon_workshop.png" width="360" alt="Movement Speed Limiter artwork">

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/MovementSpeedLimiter/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/MovementSpeedLimiter/issues) / [🧩 Collection / 合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[English](#english) / [简体中文](#simplified-chinese) / [Screenshots / 游戏截图](#screenshots) / [🧩 Compatibility / 模组兼容](docs/compatibility.md) / [🎨 Artwork / 美术设计](docs/artwork.md)
</div>

<a id="english"></a>

## 🌐 English

### 💡 Why I made this mod

By the end of a playthrough with [Fargo's Souls](https://steamcommunity.com/sharedfiles/filedetails/?id=2815540735), [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) or [Thorium](https://steamcommunity.com/sharedfiles/filedetails/?id=2909886416), a tiny dodge can send you halfway across the arena. I wanted to keep my gear and slow down a little.

[DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) gave me the idea for MSL. You can adjust running, jumping and flight separately or together. MSL changes Terraria's movement stats, so you can still pick up speed and there's no fixed speed cap.

### ✨ Features

- **Six movement settings** - Tune movement speed, run acceleration, how long you can hold a jump, jump speed, flight time and wing speed. Type a value or use the buttons or sliders. Set wing duration to -6.0 for zero wing time.
- **Global controls** - Sync sets all six values to the same number. Scaling changes the strength of each adjustment while keeping the values you saved. Both are off by default. Turn scaling on to set the multiplier from 0 to 200% in 1% steps. It starts at 100%.
- **Multiplayer** - Server (Shared) gives everyone the same settings by default. Local (Individual) lets each player choose. Only the host can change server settings by default.
- **24 independent settings** - Tune attack speed, mining, building, gravity, wing movement, hooks and more. Each starts at 0. Use +1 to double or -1 to halve a rate. Global controls leave these settings alone.
- **Live stats** - Right-click the Status Buff to see 81 stats covering movement, survival, class bonuses, summoning and utility. The Status Buff is on by default. You can bind both stats shortcuts in Controls.
- **Optional integrations** - Use [Live Mod Config (LMC)](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) to change settings while playing and view read-only stats. [Summon & Buff Manager (SBM)](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) can open the stats panel from the Status Buff.
- **Other options** - Move the stats window, read tooltips in either language or turn on the welcome guide. Local debug logging is off by default.

### 🎮 Getting started

Open Mod Configuration -> Movement Speed Limiter -> Server Settings. Pick a mode, then open the corresponding page. Try a small negative movement speed adjustment and save. Set it to 0 to undo the change. Editing one of the six turns sync off. If both global controls are on, MSL syncs first, then scales each adjustment, rounds to the nearest tenth and keeps it within range. At 50%, an adjustment of -1.0 becomes -0.5. Your final speed still depends on your gear and buffs.

MSL adds the movement speed adjustment to Terraria's own multiplier. The other five settings use `1+x` when x is zero or positive and `1/(1-x)` when x is negative. Jump height controls how long holding the jump key helps you rise. The number of tiles you clear can vary. Increasing flight time won't give you infinite flight.

### 🛠️ Stability & Compatibility

Update the server and all clients together. This version uses v3 packets. MSL doesn't grant wings or prevent cheating. Mounts, special movement and custom flight may ignore some settings. The stats window marks unavailable readings, and other mods may change values after MSL reads them. The Status Buff takes one buff slot, waits if the bar is full and gives no bonuses. English and Simplified Chinese are supported. No other mods required.

<a id="simplified-chinese"></a>

## 🇨🇳 简体中文

**你的速度，由你掌控。**  
*有时候，更快并不意味着更好。*

### 💡 开发初衷

玩 [Fargo's Souls](https://steamcommunity.com/sharedfiles/filedetails/?id=2815540735)、[Calamity（灾厄）](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)、[Thorium（瑟银）](https://steamcommunity.com/sharedfiles/filedetails/?id=2909886416) 时，到了后期只想挪一步躲个弹幕，一按方向键就冲出去老远。装备好不容易才凑齐，我只想跑慢一点。

受 [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) 启发，我做了 MSL。跑、跳、飞可以分开调，也能一起调。改的是角色的移动属性，最终移速没有硬性上限。

### ✨ 主要功能

- **六项移动设置** - 移动速度、移动加速度、跳跃高度（按住跳跃键的持续时间）、跳跃速度、飞行续航和飞行速度。可以直接输入，也能用加减按钮或滑块。飞行续航调到 -6.0，翅膀时间就会归零。
- **全局调整** - 同步会把六项设为相同的值。全局倍率只改变调整幅度，保留各项原值。两项默认都关闭。开启全局倍率后可以在 0-200% 之间调整，每次调 1%，默认 100%。
- **联机设置** - 默认选「服务端统一控制」。切换到「本地独立控制」后，每个人都可以自己调。默认只有房主能改服务端设置。
- **24 项独立调整** - 攻速、挖掘、放置、重力、翅膀和抓钩等都能单独调。默认 0，+1 翻倍，-1 减半，不受全局设置影响。
- **实时统计** - 右键状态 Buff 可以查看移动、生存、各职业战斗、召唤和实用属性等 81 项统计。状态 Buff 默认开启，两个统计快捷键可以在控制设置里绑定。
- **可选联动** - 用[模组实时配置器（LMC）](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384)边玩边调、查看统计，或通过[召唤与Buff管理器（SBM）](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157)打开统计面板。
- **其他选项** - 统计窗口可以移动，悬停提示支持中英文，还可以打开欢迎指南。本地调试日志默认关闭。

### 🎮 使用方式

打开模组配置 -> 移动速度限制器 -> 服务端设置。选好模式，到对应页面把移动速度稍微调低一点，保存后试试手感。调回 0 就能取消这项调整。单独修改六项中的任意一项会退出同步。如果两个全局开关都开着，MSL 会先同步，再按倍率计算各项调整量，四舍五入到一位小数，并限制在原范围内。比如倍率为 50% 时，填的 -1.0 就按 -0.5 生效。最终移速还要看装备和 Buff。

移动速度的调整值直接加到游戏原有的移速倍率上。其余五项按倍率计算，调整值 x 大于或等于 0 时用 `1+x`，小于 0 时用 `1/(1-x)`。跳跃高度控制的是按住跳跃键能持续起跳多久，实际能跳几格还会受到其他因素影响。延长飞行续航也不会获得无限飞行。

### 🛠️ 稳定性与兼容性

联机时请把服务端和客户端一起更新，新版使用 v3 数据包。MSL 不会赋予翅膀，也没有反作弊功能。坐骑、特殊移动和自定义飞行可能不受部分设置影响。统计窗口会标明哪些值无法读取，其他模组也可能在读取后改变数值。状态 Buff 占一格，满栏时会等到有空位再显示，不加属性。支持中英双语，无需其他前置模组。

<a id="screenshots"></a>

## 📸 Screenshots / 游戏截图

> Screenshots span several versions. Some icons and setting names have changed. New screenshots have only been cropped. / 截图来自不同版本，部分旧图中的图标和设置名称与当前版本有出入。新增截图只做了裁切。

### Status Buff and live movement statistics / 运动状态 Buff 与实时属性

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_status_buff_en.png" width="420" alt="Status Buff and live movement statistics"> | <img src="docs/screenshots/screenshot_status_buff_zh.png" width="420" alt="运动状态 Buff 与实时属性"> |

### Local movement adjustments / 本地移动属性精确调整

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_native_local_en.png" width="420" alt="Local movement adjustments"> | <img src="docs/screenshots/screenshot_native_local_zh.png" width="420" alt="本地移动属性精确调整"> |

### Server permissions, modes and global controls / 服务端权限及全局倍率

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_native_server_en.png" width="420" alt="Server permissions, modes and global controls"> | <img src="docs/screenshots/screenshot_native_server_zh.png" width="420" alt="服务端权限及全局倍率"> |

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) - Subscribe, then enable the mod in tModLoader. / 订阅后，在 tModLoader 中启用模组。
- 📦 [GitHub Releases / 正式版本](https://github.com/AnakinHuang/MovementSpeedLimiter/releases) - Download the matching `.tmod` file and put it in your Mods folder. / 下载对应版本的 `.tmod` 文件，放入 Mods 文件夹。
- 🛠️ Source / 源码 - Put the source in `ModSources/MovementSpeedLimiter` and keep `tModLoader.targets`. In tModLoader, choose Workshop -> Develop Mods -> Build + Reload. / 将源码放入 `ModSources/MovementSpeedLimiter`，保留 `tModLoader.targets`，然后在创意工坊的模组开发页面构建并重载。
- Multiplayer / 联机 - Install the same version on the server and every client. / 服务端和所有玩家都要安装相同版本。

## 📋 Changelog & documentation / 更新日志与文档

[CHANGELOG.md](CHANGELOG.md) / [Release notes / 发行说明](RELEASE_NOTES.md) / [Development Standard / 开发规范](docs/development_standard.md) / [Historical releases / 历史版本](docs/releases/README.md)

[HUD & Statistics V1](docs/api_public_v1.md) / [Read-only Panel API / 只读面板协议](docs/api_read_only_panel_v1.md) / [Statistics V2 / 统计协议](docs/api_statistics_v2.md) / [Screenshot index / 截图索引](docs/screenshots/README.md)

## 🧩 Anakin's QoL Collection / 同系列模组

<div align="center">

<a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975"><img src="docs/assets/collection/background.png" width="720" alt="Anakin's QoL Collection artwork / 模组合集美术"></a>

**Your game. Your control. / 你的游戏，由你掌控。**

*Five standalone Terraria mods. Pick the ones you want.*<br>
*五个模组都能单独用，挑喜欢的装就好。*

[🎮 View the collection / 查看合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

</div>

<ul>
  <li>
    <img src="docs/assets/live_mod_config/icon/small.png" width="30" height="30" alt="LiveModConfig icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/live_mod_config/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/live_mod_config/title/light.svg">
      <img src="docs/assets/live_mod_config/title/light.svg" width="243" height="30" alt="Live Mod Config 模组实时配置器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/LiveModConfig">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/opacity_transparency_controller/icon/small.png" width="30" height="30" alt="OpacityTransparencyController icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/opacity_transparency_controller/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/opacity_transparency_controller/title/light.svg">
      <img src="docs/assets/opacity_transparency_controller/title/light.svg" width="376" height="30" alt="Opacity &amp; Transparency Controller 透明度控制器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/OpacityTransparencyController">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/summon_buff_manager/icon/small.png" width="30" height="30" alt="SummonBuffManager icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/summon_buff_manager/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/summon_buff_manager/title/light.svg">
      <img src="docs/assets/summon_buff_manager/title/light.svg" width="331" height="30" alt="Summon &amp; Buff Manager 召唤与Buff管理器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/SummonBuffManager">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/equipment_vanity_switch/icon/small.png" width="30" height="30" alt="EquipmentVanitySwitch icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/equipment_vanity_switch/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/equipment_vanity_switch/title/light.svg">
      <img src="docs/assets/equipment_vanity_switch/title/light.svg" width="349" height="30" alt="Equipment &amp; Vanity Switch 装备与时装切换器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/EquipmentVanitySwitch">💻 GitHub</a>
  </li>
</ul>

Integrations are optional. / 联动功能按需使用。

## 💬 Feedback & credits / 反馈与致谢

[GitHub Issues](https://github.com/AnakinHuang/MovementSpeedLimiter/issues). Thanks to the tModLoader community and [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) for inspiration. / 感谢 tModLoader 社区及 DragonLens 带来的启发。

## 📜 License / 授权说明

**MIT Code + Reserved Artwork + Reserved Branding.**

[MIT License / 源码许可](LICENSE) / [Artwork & Branding Rights / 美术与品牌授权](ARTWORK_LICENSE.md) / [Third-party notices / 第三方声明](THIRD_PARTY_NOTICES.md)

Code and technical docs remain open under MIT. Original artwork and official visual identity have separate permissions. Gameplay screenshots, videos, guides and ordinary development forks are welcome; valid prior grants remain intact.

源码和技术文档继续采用 MIT，原创美术和官方视觉标识单独授权。欢迎分享截图、视频、攻略及正常开发 Fork，已有有效授权不变。

---

<div align="center">

**Made for players who want to enjoy Terraria at their own pace.**

献给每一位希望按照自己的节奏享受泰拉瑞亚的玩家。

</div>
