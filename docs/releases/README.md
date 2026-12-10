# Release metadata / 发行文档规范

Use a title of `Movement Speed Limiter vX.Y.Z - Update theme` and the same bilingual sections in each release. The public metadata for previous releases can be updated from these files without changing source tags or assets. Current v4.1.1 preparation notes are in [RELEASE_NOTES.md](../../RELEASE_NOTES.md). Historical notes remain at their original source tags or in this archive; do not publish before the joint gate.

| Version | Title | Notes |
| --- | --- | --- |
| v1.1.1 | Movement Speed Limiter v1.1.1 - Initial Public Release | [Notes](v1.1.1.md) |
| v1.1.2 | Movement Speed Limiter v1.1.2 - Documentation & Packaging Update | [Notes](v1.1.2.md) |
| v1.1.3 | Movement Speed Limiter v1.1.3 - Workshop Metadata & Visual Update | [Notes](v1.1.3.md) |
| v2.0.1 | Movement Speed Limiter v2.0.1 - Series Integration | [Notes at source tag](https://github.com/AnakinHuang/MovementSpeedLimiter/blob/v2.0.1/RELEASE_NOTES.md) |
| v3.0.0 | Movement Speed Limiter v3.0.0 - Movement Diagnostics | [Archived notes](v3.0.0.md) |
| v4.1.1 | Movement Speed Limiter v4.1.1 - Series Consolidation (preparation) | [Current notes](../../RELEASE_NOTES.md) |

## Repository About description

Movement Speed Limiter - native movement adjustment for Terraria and tModLoader 1.4.4. Shared server and individual local settings, precise input, English and Simplified Chinese, and no additional mod dependencies.

This version-neutral description is valid for the currently published v1.1.3 as well as the v2 candidate. All historical release titles and bodies are prepared from their existing public notes; the v1.1.2 manual download now links to its own tag. GitHub metadata changes are separate from Git commits. The available repository connection cannot edit release metadata or About; run the following authenticated GitHub CLI commands from the integration branch root, or paste the notes and description into the corresponding GitHub edit pages. This edits only the three existing release titles/bodies and repository description. It does not upload, delete, retag or publish a release.

```powershell
gh auth status
gh repo edit AnakinHuang/MovementSpeedLimiter --description "Movement Speed Limiter - native movement adjustment for Terraria and tModLoader 1.4.4. Shared server and individual local settings, precise input, English and Simplified Chinese, and no additional mod dependencies."
gh release edit v1.1.1 --repo AnakinHuang/MovementSpeedLimiter --title "Movement Speed Limiter v1.1.1 - Initial Public Release" --notes-file docs/releases/v1.1.1.md
gh release edit v1.1.2 --repo AnakinHuang/MovementSpeedLimiter --title "Movement Speed Limiter v1.1.2 - Documentation & Packaging Update" --notes-file docs/releases/v1.1.2.md
gh release edit v1.1.3 --repo AnakinHuang/MovementSpeedLimiter --title "Movement Speed Limiter v1.1.3 - Workshop Metadata & Visual Update" --notes-file docs/releases/v1.1.3.md
```

Keep the release candidate branch until all three mods have passed final review.
