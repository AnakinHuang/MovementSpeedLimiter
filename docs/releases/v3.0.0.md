# Movement Speed Limiter v3.0.0 - Movement Diagnostics

**Your speed. Your control.**

*Sometimes, faster isn't better.*

## ✨ What's new

- Local debug mode (off by default), on-demand chat report and draggable live movement statistics window; bind both statistics keys in Controls.
- Shared local-player snapshots with jump-context and wing-hook sampling; unavailable samples are marked N/A.
- Optional versioned read-only panel provider for future Live Mod Config integration; existing scalar API retained.
- Normalize C# conventions and avoid duplicate movement packets when only diagnostic settings change.

- Six native movement adjustments: movement speed, run acceleration, held-jump duration, jump speed, wing duration and wing speed.
- Shared server and individual local modes; all six values range from -5.0 to 10.0, step 0.1, default 0.
- Precise input and native sliders, optional [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) scalar-editor integration, validated six-float synchronization.
- Improve bilingual native configuration tooltips with readable line breaks.
- Updated series artwork, screenshots, bilingual documentation and release checks; no additional mod dependencies.

## 🇨🇳 中文更新日志

- 本地调试模式（默认关闭）、聊天栏详细统计和可拖动实时运动属性窗口；请在控制设置绑定两个统计快捷键。
- 共享本地玩家运动快照，在跳跃上下文和翅膀 Hook 中采样，不可用数据明确标记。
- 新增供后续 Live Mod Config 集成的可选版本化只读面板数据接口，保留原有标量接口。
- 统一 C# 代码规范，避免仅修改诊断设置时重复发送运动同步包。

- 六项原生运动属性：移动速度、移动加速度、跳跃高度（持续起跳时间）、跳跃速度、飞行续航及飞行速度。
- 服务端统一与本地独立模式；全部范围 -5.0 至 10.0，步进 0.1，默认 0。
- 精确输入与原生滑块、可选 [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 标量控件协议、六项联机数值校验与同步。
- 优化中英文原生配置提示的分行显示，提升可读性。
- 统一系列图标、截图、双语文档及发行检查，无额外前置依赖。

## 🛠️ Compatibility / 兼容性

Upgrade all multiplayer peers together: v1 and v2 wire formats differ. Existing SpeedAdjustment remains a float; effective off-grid values round to tenths. Jump height represents held-jump duration, not the [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) jump-speed meter. Special movement and wings may bypass native hooks. [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) is optional.

联机各方同时升级；保留原有 float 配置字段，实际生效值舍入至一位小数。跳跃高度并非[灾厄](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)跳速统计，特殊运动机制可能不受影响。[Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 为可选功能。

[Technical review / 技术审查](https://github.com/AnakinHuang/MovementSpeedLimiter/blob/v2.0.1/docs/review-v2.0.1.md)

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) - subscribe and enable the mod / 订阅后启用模组。
- 📦 [MovementSpeedLimiter.tmod / 编译包](https://github.com/AnakinHuang/MovementSpeedLimiter/releases/download/v2.0.1/MovementSpeedLimiter.tmod) - install the matching version manually / 手动安装对应版本。
- 🛠️ [Source and build instructions / 源码与构建说明](https://github.com/AnakinHuang/MovementSpeedLimiter/tree/v2.0.1) - build from the matching source tag / 从对应源码标签构建。

## 🔗 Project links / 项目链接

[💻 GitHub](https://github.com/AnakinHuang/MovementSpeedLimiter) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/MovementSpeedLimiter/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/MovementSpeedLimiter/issues) / [📋 Changelog / 更新日志](https://github.com/AnakinHuang/MovementSpeedLimiter/blob/v2.0.1/CHANGELOG.md) / [📜 MIT License / 开源协议](https://github.com/AnakinHuang/MovementSpeedLimiter/blob/v2.0.1/LICENSE)

[🧩 Anakin's QoL Collection / 同系列模组合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

Thanks to the tModLoader community and [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) for inspiration. / 感谢 tModLoader 社区与 [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) 带来的启发。
