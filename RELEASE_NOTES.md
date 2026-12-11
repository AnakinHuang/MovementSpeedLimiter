# Movement Speed Limiter v4.1.3 - Documentation & Publication Alignment

**Your speed. Your control.**

*Sometimes, faster isn't better.*

> v4.1.3 - Documentation & Publication Alignment; package and in-game checks accepted; Workshop v4.1.3 publicly downloadable as confirmed by the maintainer on 2026-12-11. See GitHub Releases for GitHub package availability. / 文档与发行规范统一，编译包及实机专项验收完成；维护者于 2026-12-11 确认工坊 v4.1.3 公开可下载，GitHub 编译包状态见 Releases。
>
> Preceding release: v4.1.1; its Workshop public availability was confirmed by the maintainer. / 上一发行版本为 v4.1.1；维护者已确认该版本工坊公开可用。

## ✨ What's new

- Refine bilingual README, in-game and Workshop descriptions; align feature summaries, usage guidance, compatibility warnings and series links.
- Clarify native movement adjustments, synchronization/scaling, multiplayer permissions and the limits of observed statistics.
- Add the original collection background to the README and organize shared artwork layers and fixed frame masters without changing image bytes. Preserve curated in-game screenshots.
- Align maintained API and release documentation, preserve historical evidence, and synchronize the shared Development Standard and publication checks.
- Preserve the accepted gameplay behavior, configuration defaults, public APIs, multiplayer scope and Icon v3 artwork.

## 🇨🇳 中文更新日志

- 完善双语 README、游戏内简介及创意工坊描述，统一功能摘要、使用说明、兼容性警告与系列链接。
- 明确原生运动属性调整、同步/缩放、联机权限及观察统计的边界。
- 在 README 中引用原始合集背景，规范共享美术图层及固定边框母版的命名与归档，不改变图片字节；保留精选实机截图。
- 统一现行 API 与发行文档，保留历史验收证据，同步共享开发规范及发行检查。
- 保留已验收的游戏行为、配置默认值、公共 API、联机安装范围及 Icon v3 正式美术。

## 🛠️ Stability & Compatibility / 稳定性与兼容性

Both sides must install compatible versions in multiplayer; upgrade together (v1 and v2 packets differ). MSL does not impose a hard speed cap or grant wings. Special movement, mounts and custom flight may not follow all native adjustment paths. Statistics distinguish observed samples from unavailable values; later mods may change sampled values. The status Buff occupies one real native slot and waits when full; it grants no gameplay bonuses. This is a cooperative QoL tool, not anti-cheat. No additional mod dependencies; English and Simplified Chinese.

联机双方均需安装兼容版本，并同步升级（v1 与 v2 数据包不兼容）。MSL 不强制设置移速上限，也不赋予翅膀。特殊移动、坐骑及自定义飞行可能不经过全部原生调整路径。统计区分实际观察与不可用数据，后续模组可能修改采样值。状态 Buff 占用一个原生 Buff 栏位，满栏时等待空位，不提供额外属性。本工具用于合作式体验优化，并非反作弊工具。中英双语，无额外前置依赖。

## 📦 Installation / 安装

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/MovementSpeedLimiter/releases)

After release, update both client and server to matching versions via the existing Workshop subscription or the published `.tmod`. / 正式发行后，通过原有工坊订阅或已发行编译包同步更新客户端与服务端。

## 📋 Validation & release scope / 验收与发行范围

The frozen v4.1.0 Joint III-F core recorded 113/113 accepted MSL automated cases at [`6b59df2`](https://github.com/AnakinHuang/MovementSpeedLimiter/tree/6b59df2c3962bf315a0f252d3d991be5461b0425), within the 1,839/1,839 series run; ten native localization paths were EXACT. See the [immutable Core Freeze receipt](https://github.com/AnakinHuang/SummonBuffManager/blob/5c032bc99497c95d462da96e9368b3db2d48c607/docs/core_freeze_v4.1.0_20261210.md) for the evidence and its limits. These are historical core results, not new v4.1.3 tests.

v4.1.0 Joint III-F 冻结核心在上述提交通过本模组 113/113 项自动化用例，系列合计 1,839/1,839，十项原生本地化文件 EXACT。具体证据与边界见不可变核心冻结记录。这些是历史核心验收结果，不是 v4.1.3 新执行的测试。

The v4.1.3 documentation changes retain the previously accepted runtime scope; no new gameplay features are claimed. Shared DS/checker alignment and static document/artwork review are complete. Git tree comparison against the previous release tag confirms unchanged runtime source, native localization and root artwork. All five final release checkers and package inspections passed; the maintainer confirmed Build + Reload, version, descriptions and in-game smoke tests. The independent final binary review matched source resources and the package report. The maintainer confirmed all five v4.1.3 Workshop updates and the collection description update, with v4.1.3 publicly downloadable on 2026-12-11.

v4.1.3 文档变更继承此前已验收的运行时范围，不宣称新增游戏功能。共享 DS/检查器统一及文档、美术静态审查已完成。与上一发行 Tag 的 Git 文件树比较确认运行时源码、原生本地化及根目录美术不变。五模组最终检查器及编译包核验通过；维护者确认 Build + Reload、版本、简介及实机专项测试通过。独立二进制核验与源码资源及采集报告一致。维护者于 2026-12-11 确认五模组 v4.1.3 工坊更新与合集描述更新全部完成，v4.1.3 已公开可下载。

Final package / 最终编译包: `MovementSpeedLimiter.tmod`, 86168 bytes, tML 2026.10.3.1.

SHA256: `ad831a0a37aa0b5f2577548fea26a9c1f00b71e7e0a889ba6c19b7d9912b7205`

Accepted build source / 实际受验源码: [`bf95126d`](https://github.com/AnakinHuang/MovementSpeedLimiter/tree/bf95126dcd090ae961e4ac7b17d4233232f748e0). Only publication documentation changed after this build. / 此构建之后仅更新发行文档。

## 🗂️ Previous release / 上一发行版本

[v4.1.1 GitHub release / GitHub 正式版本](https://github.com/AnakinHuang/MovementSpeedLimiter/releases/tag/v4.1.1) / [Archived original release notes / 原始发行说明归档](docs/releases/v4.1.1.md)

The archived notes are preserved byte-for-byte as historical records; their old publication-status wording is not a current availability check. / 归档说明按原始字节保留，历史发行状态措辞不代表当前公开可用性验证。

## 💬 Feedback & Project Links / 反馈与项目链接

[💻 GitHub / 开源项目主页](https://github.com/AnakinHuang/MovementSpeedLimiter)

[💬 Issues / 问题反馈](https://github.com/AnakinHuang/MovementSpeedLimiter/issues)

[📋 Changelog / 更新日志](https://github.com/AnakinHuang/MovementSpeedLimiter/blob/main/CHANGELOG.md)

[📜 MIT License / 开源协议](https://github.com/AnakinHuang/MovementSpeedLimiter/blob/main/LICENSE)

## 🧩 Anakin's QoL Collection / 同系列模组

[🔗 View the complete collection / 查看完整合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)
