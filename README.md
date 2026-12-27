<div align="center">

<img src="icon.png" width="80" height="80" alt="Movement Speed Limiter icon">

<h1 align="center"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/title/dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/title/light.svg"><img src="docs/assets/movement_speed_limiter/title/light.svg" width="632" alt="Movement Speed Limiter 移动速度限制器"></picture></h1>

<picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/slogan/dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/slogan/light.svg"><img src="docs/assets/movement_speed_limiter/slogan/light.svg" alt="Your speed. Your control."></picture>

**你的速度，由你掌控。**  
*Sometimes, faster isn't better.*

![Source version](https://img.shields.io/badge/version-v5.1.0-6ED7B4) ![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue) [![Code: MIT](https://img.shields.io/badge/Code-MIT-yellow.svg)](LICENSE)

<img src="icon_workshop.png" width="360" alt="Movement Speed Limiter artwork">

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/MovementSpeedLimiter/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/MovementSpeedLimiter/issues) / [🧩 Collection / 合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[English](#english) / [简体中文](#simplified-chinese) / [Screenshots / 游戏截图](#screenshots) / [🧩 Compatibility / 模组兼容](docs/compatibility.md) / [🎨 Artwork / 美术设计](docs/artwork.md)
</div>

<a id="english"></a>

## 🌐 English

### 💡 Why I made this mod

Late in a playthrough with [Fargo's Souls](https://steamcommunity.com/sharedfiles/filedetails/?id=2815540735), [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) or [Thorium](https://steamcommunity.com/sharedfiles/filedetails/?id=2909886416), a tap to dodge one shot can send you straight into the next. I wanted to keep my boots and still be able to take a small step.

The Extra Speed control in [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) gave me the idea for MSL. MSL lets you tune the stats behind running, jumping and flight. You can still build up speed. There is no fixed cap.

### ✨ Features

Use casting speed for Thorium Healer and Bard attacks, and throwing speed for Thorium Thrower and Calamity Rogue. Overlapping attack speed changes are combined for supported all-class weapons.

- **Five presets** - Keep your finely tuned endgame settings in Default. Presets 2-5 start with every adjustment at zero. Every preset has its own 30 adjustments, global sync and scaling.
- **Six basic settings** - Adjust movement speed, acceleration, jump height, jump speed, wing duration and flight speed. Use the sliders, enter a value or fine-tune it with the buttons.
- **Global controls** - Sync sets all six to the same value. Scaling changes the size of each adjustment while keeping your saved values. Both are off by default. The scale starts at 100% and ranges from 0 to 200% in 1% steps.
- **24 independent settings** - Adjust sprint speed, braking, gravity, fall speed, wings, rocket boots, swimming, hooks, attack speed, mining and building. Each starts at 0. Global sync and scaling leave these settings alone.
- **Multiplayer** - Server (Shared) lets each character pick from the server's five presets. Local (Individual) uses each player's own presets. Only the host can change server settings by default.
- **Live stats** - Right-click the Status Buff to see 81 stats covering movement, survival, class bonuses, summoning and utility. The Status Buff is on by default. You can bind both stats shortcuts in Controls.
- **Optional integrations** - Use [Live Mod Config (LMC)](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) to change settings while playing and view read-only stats. [Summon & Buff Manager (SBM)](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) can open the stats panel from the Status Buff.
- **Other options** - Move the stats window, read tooltips in either language or turn on the welcome guide. Local debug logging is off by default.

### 🎮 Getting started

**Try it in game** - Open the stats window, walk a few steps, then change one value at a time. Editing a preset and activating it are separate actions.

**Starting a new character?** Craft a Super Kinetic Recycler - Preset 2 by hand with 10 Stone Blocks. It works right from your inventory. You can turn it into any of the other four recyclers at no extra cost.

MSL counts recyclers in your inventory, Void Vault (even when closed), accessory slots and vanity accessory slots. Exactly one activates its preset. With none or more than one, even duplicates, you get Default. Keep spares in a chest or Piggy Bank.

Use **Edit preset** to choose which settings to change. Check the Status Buff to see which preset is active. The native page reset clears all five presets on that page. Live Mod Config resets the visible controls, including the preset being edited.

Open Mod Configuration -> Movement Speed Limiter -> Server Settings. Choose a mode, then open the matching settings page. If you keep overshooting, try -0.2 for Movement speed adjustment and save. This takes a 150% movement multiplier down to 130%. Set the adjustment back to 0 to undo it.

For the 24 independent sliders, +1 doubles the rate or amount and -1 halves it. For example, you can speed up mining without changing how fast you place blocks or walls. Jump height controls how long holding jump helps you rise. Wing duration at -5.0 gives you about a sixth of your usual flight time. At -6.0 you get none, even with global scaling at 0%.

Editing one of the six basic settings turns sync off. With both global options on, MSL syncs first, then scales. At 50%, an adjustment of -1.0 becomes -0.5. Your gear and buffs still matter.

### 🛠️ Stability & Compatibility

Use the same version on every client and the server. Mounts and modded flight may use their own movement rules. The stats window marks unavailable readings. The Status Buff takes one slot, waits if the bar is full and gives no bonuses. English and Simplified Chinese are supported. No other mods required.

<a id="simplified-chinese"></a>

## 🇨🇳 简体中文

**你的速度，由你掌控。**  
*有时候，更快并不意味着更好。*

### 💡 开发初衷

玩 [Fargo's Souls](https://steamcommunity.com/sharedfiles/filedetails/?id=2815540735)、[灾厄](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)或[瑟银](https://steamcommunity.com/sharedfiles/filedetails/?id=2909886416)到了后期，轻点一下方向键，躲开第一发弹幕，正好撞上第二发。我想留着跑鞋，也想让角色能挪一小步。

最早我用 [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) 试着把移速往回调，后来就做了 MSL。跑、跳、飞可以分开调，改完依然能加速，最终速度没有硬上限。

### ✨ 主要功能

瑟银牧师和吟游诗人的攻击跟随魔法攻速，瑟银投手和灾厄盗贼跟随投掷攻速。已适配的全职业武器会合并多条攻速调整。

- **五套预设** - 毕业号调好的数值会保留在默认预设里。预设 2 到 5 的调整量初始都为 0。每套都有独立的 30 项调整、全局同步和倍率。
- **六项基础设置** - 移动速度、移动加速度、跳跃高度、跳跃速度、翅膀续航和飞行速度。可以拖动滑块、直接输入数值，也能用加减按钮微调。
- **全局调整** - 全局同步会把这六项设成相同的值。全局倍率可以放大或缩小调整幅度，保留你填的原值。两个开关默认都关。倍率默认 100%，范围 0-200%，每次调 1%。
- **24 项独立调整** - 跑鞋冲刺、减速、重力、下落、翅膀、火箭靴、水中移动、抓钩、攻速、挖掘和放置等都能单独调。默认都是 0，不受全局同步和倍率影响。
- **联机设置** - 默认选「服务端统一控制」，共用五套预设，每个角色可以各选一套。切到「本地独立控制」后，每位玩家用自己的五套预设。默认只有房主能改服务端设置。
- **实时统计** - 右键状态 Buff 可以查看移动、生存、各职业战斗、召唤和实用属性等 81 项统计。状态 Buff 默认开启，两个统计快捷键可以在控制设置里绑定。
- **可选联动** - 用[模组实时配置器（LMC）](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384)边玩边调、查看统计，或通过[召唤与Buff管理器（SBM）](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157)打开统计面板。
- **其他选项** - 统计窗口可以移动，悬停提示支持中英文，还可以打开欢迎指南。本地调试日志默认关闭。

### 🎮 使用方式

**先试一项** - 打开统计窗口，走几步，再改一个数值。想知道当前用的是哪套预设，看状态 Buff 就好。

**刚开新号，跑不动？** 用 10 个石块徒手做一个「超级动能回收器 - 预设 2」，放在背包里就能生效，不占饰品栏。想换一档，直接拿它合成另一个就行。

背包、虚空袋、饰品栏和时装饰品栏里合计只有一个回收器时，对应的预设才会生效。虚空袋关着也算。没带或带了多个都会用默认预设，同款也算多个。备用的可以放在箱子或猪猪储蓄罐里。

「编辑预设」决定你改哪一套，当前生效的是哪套可以看状态 Buff。原生配置页的「恢复默认值」会重置该页全部五套预设。[LMC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 只重置页面上的可见设置，预设数值只重置正在编辑的这一套。

打开模组配置 -> 移动速度限制器 -> 服务端设置。选好模式，再到对应的设置页。想跑慢一点，可以先把「移动速度调整量」设为 -0.2，保存后试试手感。比如原来的移速倍率是 150%，这样就会降到 130%。调回 0 就能恢复。

24 项独立调整里，+1 翻倍，-1 减半。比如只想挖矿快一点，就调「挖掘速度」，放物块和铺背景墙的速度都不会变。

「跳跃高度」调的是按住跳跃键能持续上升多久。「翅膀续航」调到 -5.0，还能飞原来约六分之一的时间。调到 -6.0，翅膀时间就会归零，即使全局倍率设为 0% 也一样。

单独修改六项基础设置中的任意一项会退出同步。两个全局开关都打开时，先同步，再按倍率调整。比如倍率设为 50%，填的 -1.0 就按 -0.5 生效。最终移速还要看装备和 Buff。

### 🛠️ 稳定性与兼容性

联机时请把客户端和服务端更新到同一版本。部分坐骑和模组翅膀有自己的移动方式，可能不受这些设置影响。读不到的数值会在统计窗口里标明。状态 Buff 占一格，满栏时会等到有空位再显示，不加属性。支持中英双语，无需其他前置模组。

<a id="screenshots"></a>

## 📸 Screenshots / 游戏截图

<div align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/screenshots/v5/update/dark.svg">
    <source media="(prefers-color-scheme: light)" srcset="docs/screenshots/v5/update/light.svg">
    <img src="docs/screenshots/v5/update/light.svg" width="756" alt="HUGE UPDATE! / 重大更新！ v5.1.0">
  </picture>
</div>

Check your speed, adjust a few sliders, then carry a recycler to switch presets on the next character.

先看看角色跑多快，再调跑、跳、飞。换号时带上对应的回收器，就能换一套手感。

[**All v5 screenshots / 完整图册**](docs/screenshots/README.md) / [Earlier versions / 历史截图](docs/screenshots/v4/README.md)

### Live movement stats / 实时运动统计

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/v5/screenshot_movement_stats_en.png" width="420" alt="Live movement stats"> | <img src="docs/screenshots/v5/screenshot_movement_stats_zh.png" width="420" alt="实时运动统计"> |

### Running, jumping & flight / 跑、跳与飞行

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/v5/screenshot_movement_en.png" width="420" alt="Running, jumping & flight"> | <img src="docs/screenshots/v5/screenshot_movement_zh.png" width="420" alt="跑、跳与飞行"> |

### Super Kinetic Recycler / 超级动能回收器

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/v5/screenshot_kinetic_recycler_en.png" width="420" alt="Super Kinetic Recycler"> | <img src="docs/screenshots/v5/screenshot_kinetic_recycler_zh.png" width="420" alt="超级动能回收器"> |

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

<a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975"><picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/assets/collection/background.png"><img src="docs/assets/collection/background.gif" width="720" alt="Anakin's QoL Collection artwork / 模组合集美术"></picture></a>

**Your game. Your control. / 你的游戏，由你掌控。**

*Five QoL tools and an optional set of endgame gear. Each mod works on its own.*<br>
*五款实用工具，一套可选的毕业装备。六个模组都能独立使用。*

[🎮 View the collection / 查看合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[📚 Compare all six / 六款模组与安装要求](docs/collection.md)

</div>

<ul>
  <li>
    <img src="docs/assets/live_mod_config/icon/small.png" width="30" height="30" alt="LiveModConfig icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/live_mod_config/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/live_mod_config/title/light.svg">
      <img src="docs/assets/live_mod_config/title/light.svg" width="243" alt="Live Mod Config 模组实时配置器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/LiveModConfig">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/opacity_transparency_controller/icon/small.png" width="30" height="30" alt="OpacityTransparencyController icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/opacity_transparency_controller/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/opacity_transparency_controller/title/light.svg">
      <img src="docs/assets/opacity_transparency_controller/title/light.svg" width="376" alt="Opacity &amp; Transparency Controller 透明度控制器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/OpacityTransparencyController">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/summon_buff_manager/icon/small.png" width="30" height="30" alt="SummonBuffManager icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/summon_buff_manager/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/summon_buff_manager/title/light.svg">
      <img src="docs/assets/summon_buff_manager/title/light.svg" width="331" alt="Summon &amp; Buff Manager 召唤与Buff管理器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/SummonBuffManager">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/equipment_vanity_switch/icon/small.png" width="30" height="30" alt="EquipmentVanitySwitch icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/equipment_vanity_switch/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/equipment_vanity_switch/title/light.svg">
      <img src="docs/assets/equipment_vanity_switch/title/light.svg" width="349" alt="Equipment &amp; Vanity Switch 装备与时装切换器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/EquipmentVanitySwitch">💻 GitHub</a>
  </li>
  <li>
    <picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/assets/project_zenith/icon/small.png"><img src="docs/assets/project_zenith/icon/small.gif" width="30" height="30" alt="Project Zenith icon"></picture>
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/project_zenith/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/project_zenith/title/light.svg">
      <img src="docs/assets/project_zenith/title/light.svg" width="182" alt="Project Zenith 天顶计划">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/ProjectZenith">💻 GitHub</a> / <a href="https://github.com/AnakinHuang/ProjectZenith/blob/main/docs/actions.md">🎬 Gameplay / 实录</a>
    <br>Optional endgame gear, combat abilities and reforging / 可选毕业装备、战斗能力与重铸
  </li>
</ul>

## 🌐 Translations & Patches / 汉化与补丁

<ul>
  <li>
    <img src="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/icon_small.png" width="30" height="30" alt="StarsAboveCNUltra icon">
    <picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/zh/dark.svg"><source media="(prefers-color-scheme: light)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/zh/light.svg"><img src="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/zh/light.svg" width="186" alt="星海苍穹 &#183; 个人深度汉化"></picture>
    <picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/en/dark.svg"><source media="(prefers-color-scheme: light)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/en/light.svg"><img src="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/en/light.svg" width="299" alt="The Stars Above &#183; Unofficial CN Ultra"></picture>
    <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3863511478">🎮&nbsp;Workshop</a>&nbsp;/&nbsp;<a href="https://github.com/AnakinHuang/StarsAboveCNUltra">💻&nbsp;GitHub</a>
    <br>Client-side Simplified Chinese translation for <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=2563862309">The Stars Above</a> / 需启用原模组，汉化只需安装在客户端。
  </li>
</ul>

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
