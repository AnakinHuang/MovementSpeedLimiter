# Development and release

Place the source in `ModSources/MovementSpeedLimiter` for tModLoader 1.4.4 and keep the generated targets. Use `python docs/check_release.py` for preparation and `python docs/check_release.py --final` for the target version. Check the bilingual copy and local links. Changes to the packaged description or changelog need a fresh Build + Reload and package inspection before distributing a new binary.

源码目录使用 `ModSources/MovementSpeedLimiter`。检查中英文案、链接和目标版本。改动了随模组打包的简介或更新日志时，请先重新构建并检查实际包，再分发新文件。

See [review](review_v2.0.1.md), [development history](development_v2.md) and [feature freeze](validation_feature_freeze_v2.0.1.md). Publish the matching tested tag and binary, update the existing Workshop item, then verify subscription. Preserve all five existing Workshop identities and collection links; verify submission and public availability separately.

Movement Speed Limiter v2.0.1 passed its checks at 41870b3 (27/27). Use the [historical release-note archive](releases/README.md) for metadata maintenance; never move a published tag or replace a historical binary to change its notes.

MSL v4 development: see [development_v4.md](development_v4.md) for scoped implementation and historical v4.1.1 series development. Prior release history and accepted behavior remain intact.

For the current package scope and version-specific acceptance, see [release notes](../RELEASE_NOTES.md), [release index](releases/README.md) and [shared development standard](development_standard.md). Historical reviews are evidence of their respective revisions, not current release gates.
