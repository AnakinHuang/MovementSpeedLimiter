#!/usr/bin/env python3
"""Static repository checks only; not a build, profiler or package inspector."""
import argparse
import hashlib
from pathlib import Path
import re
import struct
from normalize_text import localization_issues
from publication_contract import audit_release_version

parser = argparse.ArgumentParser()
parser.add_argument("--final", action="store_true")
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
errors = []

def require(ok, message):
    if not ok:
        errors.append(message)

def read(name):
    p = root / name
    require(p.is_file(), "Missing " + name)
    return p.read_text(encoding="utf-8-sig") if p.is_file() else ""

def png_size(name):
    p = root / name
    if not p.is_file():
        return None
    with p.open("rb") as file:
        h = file.read(24)
    if len(h) != 24 or h[:8] != bytes.fromhex("89504e470d0a1a0a") or h[12:16] != b"IHDR":
        return None
    return struct.unpack(">II", h[16:24])

build = dict(line.split(" = ", 1) for line in read("build.txt").splitlines() if " = " in line)
expected_title = "[c/6ED7B4:Movement Speed] [c/E3C989:Limiter] [c/6ED7B4:移动速度][c/E3C989:限制器]"
require(build.get("displayName") == expected_title, "Bilingual native title and collection suffix colors")
clean_title = re.sub(r"\[c/[0-9A-Fa-f]{6}:([^\]]+)\]", r"\1", build.get("displayName", ""))
require(clean_title == "Movement Speed Limiter 移动速度限制器" and len(clean_title.encode("utf-8")) < 128, "Clean Workshop title and UTF-8 limit")
require(audit_release_version(build, "MovementSpeedLimiter", args.final), "Tracked build version / final release target")
require(build.get("side") == "Both", "Expected Both side")
require(not any(build.get(k) for k in ("modReferences", "weakReferences")), "Unexpected dependencies")
for pattern in (".git/*", ".idea/*", ".vs/*", "bin/*", "obj/*", "*.csproj", "*.md", "Properties/*", ".gitignore", "docs/*", ".vscode/*", "*.user", "*.suo", "*.tmod", "*.sln.DotSettings.user", ".DS_Store", "Thumbs.db", "description_workshop.txt"):
    require(pattern in build.get("buildIgnore", "").split(", "), "Missing exclusion " + pattern)
require(".gitattributes" in build.get("buildIgnore", "").split(", "), "Exclude Git attributes")
require((root / ".gitattributes").is_file() and "* text=auto eol=lf" in read(".gitattributes"), "LF checkout policy")
profile = read("Common/MovementProfile.cs")
require(all(t in profile for t in ("[OnSerializing]", "[OnSerialized]", "[OnDeserializing]", "[OnDeserialized]", "MovementProfileId.Default", "internal struct MovementProfile")), "Profile storage lifecycle")
require((root / "Common/Items/SuperKineticRecycler.png").read_bytes() ==
        (root / "docs/assets/movement_speed_limiter/icon/small/body.png").read_bytes(), "Recycler uses original 30px MSL dial")
for name in ("Client", "Server"):
    config = read("Common/MovementSpeed" + name + "Config.cs")
    require("[BackgroundColor(32, 61, 57, 216)]" in config, name + ": native page theme")
    require(config.count("[BackgroundColor(49, 89, 79, 224)]") == (38 if name == "Client" else 37) and config.count("[SliderColor(110, 215, 180)]") == 32, name + ": row and slider theme")
    for attribute in ("[Increment(0.1f)]", "[DefaultValue(0f)]"):
        require(config.count(attribute) == 31, name + ": expected thirty individual and one global " + attribute)
    for field in ("Speed", "Acceleration", "JumpHeight", "JumpSpeed", "FlightHeight", "FlightSpeed"):
        require("public float " + field + "Adjustment { get =>" in config and
                f"[Range(GlobalMovementPolicy.{field}Min, GlobalMovementPolicy.{field}Max)]" in config, name + ": missing or inconsistent " + field)
    require(all(t in config for t in ("public bool SyncGlobalMovement", "public float GlobalMovementAdjustment", "public bool ScaleGlobalMovement", "public float GlobalMovementScale", "[Range(GlobalMovementPolicy.Min, GlobalMovementPolicy.Max)]", "[Range(0f, 200f)]", "[Increment(1f)]", "[DefaultValue(100f)]", "public MovementProfileId EditingProfile", " : MovementProfileConfig")), name + ": global control and lifecycle contract")
    require(not re.search(r"public (?:bool|float|MovementSpeedControlMode) \w+(?:\s*=\s*[^;]+)?;", config), name + ": avoid field/property order drift")
def keys(lang):
    data = read("Localization/Config/" + lang + "_Mods.MovementSpeedLimiter.hjson")
    require(data.endswith("\n"), lang + ": trailing newline")
    require(data.splitlines()[0] == 'DisplayName: "' + expected_title + '"', lang + ": identical bilingual native title")
    stack, result = [], []
    multiline = False
    for line in data.splitlines():
        line = line.strip()
        if line == "'''":
            multiline = not multiline
            continue
        if multiline or not line or line.startswith(("#", "//")):
            continue
        if line == "}":
            require(bool(stack), lang + ": unmatched brace")
            if stack:
                stack.pop()
            continue
        key, sep, value = line.partition(":")
        require(bool(sep), lang + ": key syntax " + key)
        if not sep:
            continue
        if value.strip() == "{":
            stack.append(key)
        else:
            result.append(".".join(stack + [key]))
    require(not stack and not multiline, lang + ": unclosed group/string")
    require(len(set(result)) == len(result), lang + ": unique keys")
    for scope in ("Client", "Server"):
        for key in ("SyncGlobalMovement", "GlobalMovementAdjustment", "ScaleGlobalMovement", "GlobalMovementScale"):
            for leaf in ("Label", "Tooltip"):
                require(f"Configs.MovementSpeed{scope}Config.{key}.{leaf}" in result, lang + ": missing global setting " + scope + "/" + key + "/" + leaf)
    for name, sections in (("Client", ("General", "GroundMovement", "Jumping", "Flight", "Diagnostics", "StatusDisplay")),
                           ("Server", ("General", "GroundMovement", "Jumping", "Flight"))):
        for section in sections:
            require("Configs.MovementSpeed" + name + "Config.Headers." + section in result,
                    lang + ": missing section " + name + "/" + section)
    return result
require(keys("en-US") == keys("zh-Hans"), "Localization keys/order differ")
require({p.relative_to(root).as_posix() for p in (root / "Localization").rglob("*.hjson")} == {"Localization/Config/en-US_Mods.MovementSpeedLimiter.hjson", "Localization/Config/zh-Hans_Mods.MovementSpeedLimiter.hjson"}, "Exact native localization paths; review and back up obsolete duplicates")
require(root.name == "MovementSpeedLimiter", "Source folder must be MovementSpeedLimiter")
for name, size in (("icon.png", 80), ("icon_small.png", 30), ("icon_workshop.png", 512)):
    require(png_size(name) == (size, size), "Invalid icon " + name)
readme = read("README.md")
require("version-v" + build.get("version", "") + "-" in readme, "README tracked version badge")
if args.final:
    print("NOTE: Actual Workshop publication and installation are verified separately.")
require("MIT License" in read("LICENSE"), "Missing MIT license")
require("## 3.0.0 " in read("CHANGELOG.md"), "Historical release changelog retained")
for name in ("description.txt", "description_workshop.txt", "changelog.txt", "RELEASE_NOTES.md", "docs/review_v3.0.0.md", "docs/development_standard.md"):
    require(bool(read(name).strip()), "Empty " + name)

# Steam Workshop descriptions are limited to 8000 UTF-8 bytes, not characters.
# Account for both the on-disk file and a Windows CRLF copy with a UTF-8 BOM.
workshop_path = root / "description_workshop.txt"
workshop_text = read("description_workshop.txt")
workshop_bytes = max(
    workshop_path.stat().st_size if workshop_path.is_file() else 0,
    len(workshop_text.replace("\n", "\r\n").encode("utf-8")) + 3,
)
require(workshop_bytes < 8000, f"Workshop description must stay below 8000 UTF-8 bytes: {workshop_bytes}")
for p in root.rglob("*.cs"):
    if not any(x in (".git", "bin", "obj") for x in p.relative_to(root).parts):
        require(not re.search(r"^(<<<<<<<|=======|>>>>>>>)", p.read_text(encoding="utf-8-sig"), re.M), "Merge markers " + str(p))
# Shared Unicode standard: reject corruption, not legitimate typography.
for path in root.rglob("*"):
    if not path.is_file() or any(part in {".git", ".idea", ".vs", ".vscode", "bin", "obj", "__pycache__"} for part in path.relative_to(root).parts):
        continue
    if path.suffix in {".cs", ".hjson", ".md", ".txt", ".py", ".json", ".csproj"}:
        data = read(str(path.relative_to(root)))
        require(chr(0xFFFD) not in data and not any(ord(c) < 32 and c not in "\t\n\r" for c in data),
                "Corrupt text/control character: " + str(path.relative_to(root)))
# Final collection artwork: preserve the exact uploaded bytes.
for collection_rel, collection_blob in {
    "docs/assets/collection/background.png": "984b71913edd36f2567ed11124e8cf6656c88a98",
    "docs/assets/collection/cover.png": "a7f6c9463ff68c0a121d745eb8e744fb499f734d",
    "docs/assets/divider/cover.png": "5a9086e2d60300bbc9cb186fa17b07a5436d8923",
    "docs/assets/collection/cover/title/en.png": "41f00cca5420d779b608b8431eff90d81516c609",
    "docs/assets/collection/cover/title/slogan.png": "c009f0f86f3ee97368f966db5d2a40e24b5bd2ef",
    "docs/assets/collection/cover/title/zh.png": "4977fae05319efd760ef102646e67795782a31fb",
}.items():
    collection_path = root / collection_rel
    collection_raw = collection_path.read_bytes() if collection_path.is_file() else b""
    require(hashlib.sha1(b"blob " + str(len(collection_raw)).encode() + b"\0" + collection_raw).hexdigest() == collection_blob, "Collection artwork bytes: " + collection_rel)
require(not (root / "assets/collection").exists() and not (root / "screenshots").exists(), "Collection/screenshot paths under docs")
# Selected publication screenshots follow the v4.2.0 Workshop gallery.
expected = {
    "screenshot_status_buff_en.png": "ba44b82b8d69c9d5f925c15116b840f792c4d1f8d19916be0d600ad19b3fc7b2",
    "screenshot_status_buff_zh.png": "68c8cb876f9dd96117c11497291ad7bc398577026c9a0ad425d009b053d3fa60",
    "screenshot_native_local_en.png": "a44ae09d3b6f465e5c514da6cca20147c85470827134baf984873d45cfbbc35a",
    "screenshot_native_local_zh.png": "a58100b290684c7ecdf45ac1f18f21a316be900128e636e68788fcaf62c477d9",
    "screenshot_native_server_en.png": "1bd538e87bbccf9dfb449030d14222533eb58b612b8ec6d565ab14440f051e07",
    "screenshot_native_server_zh.png": "6b3b40c9ef0adb8e883cda99a24a3a63b6b63801f020e3d5e205f1d91c090079",
}
seen = {}
positions = []
for name, expected_digest in expected.items():
    rel = "docs/screenshots/" + name
    require(png_size(rel) is not None and readme.count(rel) == 1, "Missing or repeated screenshot/reference " + rel)
    if rel in readme:
        positions.append(readme.index(rel))
    if (root / rel).is_file():
        digest = hashlib.sha256((root / rel).read_bytes()).hexdigest()
        require(digest == expected_digest, "Selected screenshot bytes differ: " + rel)
        if digest in seen:
            require(False, "Duplicate screenshot; verify and replace: " + seen[digest] + " / " + name)
        seen[digest] = name
require(positions == sorted(positions) and len(positions) == len(expected), "Selected screenshot order (EN then ZH)")
# Shared file naming; framework/culture/version exceptions are intentional.
for path in (root / "docs").rglob("*"):
    if not path.is_file() or "__pycache__" in path.parts:
        continue
    require("-" not in path.name, "Nonstandard hyphenated documentation/resource name: " + str(path.relative_to(root)))
    if path.suffix.lower() in {".png", ".jpg", ".jpeg", ".webp", ".gif"}:
        require(re.fullmatch(r"[a-z][a-z0-9]*(?:_[a-z0-9]+)*\.[a-z0-9]+", path.name) is not None,
                "Nonstandard visual asset name: " + str(path.relative_to(root)))
        require(re.search(r"_\d+_(?:en|zh)(?:_|\.)", path.name) is None,
                "Image sequence must follow language: " + str(path.relative_to(root)))
for path in root.iterdir():
    if path.is_file() and path.suffix in {".md", ".txt", ".py", ".png"}:
        require("-" not in path.name, "Nonstandard hyphenated root file: " + path.name)
statistics_ui = read("Common/UI/MovementStatisticsUIState.cs")
statistics_row = read("Common/UI/MovementStatisticsRow.cs")
section = read("Common/UI/ReadOnlySection.cs")
require("new ReadOnlySection(group)" in statistics_ui and 'new("", 1f)' in statistics_row and "Height.Set(64, 0)" in statistics_row and "Height.Set(34, 0)" in section, "Read-only section band and native-size text")
standard_bytes = (root / "docs/development_standard.md").read_bytes()
standard_hash = hashlib.sha1(b"blob " + str(len(standard_bytes)).encode() + b"\0" + standard_bytes).hexdigest()
# F.2 owns the geometry on a passive band, not directly on the UIText.
require("ReadOnlyStatisticsLayout.Band(heading, 4, 26)" in section and
        "band.Left.Set(8, 0)" in section and "band.Width.Set(-16, 1)" in section and
        "Append(band)" in section, "Read-only section inset")
shared_layout_raw = (root / "Common/UI/ReadOnlyStatisticsLayout.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(shared_layout_raw)).encode() + b"\0" + shared_layout_raw).hexdigest() ==
        "9586acd2173d971f04027d0778a1c613cfc50ef6", "Shared full statistics layout source")
require(standard_hash == "5a73e4ad77dab6b84186161831a8b0cfcfa94e1f", "Canonical five-mod standard blob")
require("lockButton.Left.Set(-194, 1)" in read("Common/UI/MovementStatisticsUIState.cs") and "resetLayout.Left.Set(-94, 1)" in read("Common/UI/MovementStatisticsUIState.cs"), "Right-aligned HUD toolbar")
# IV-B / D.1: retain the existing row IDs; new global rows append after PlayerStatistics.
movement_statistics = read("Common/Diagnostics/MovementDiagnostics.cs")
player_statistics = read("Common/Diagnostics/PlayerStatistics.cs")
legacy_rows = re.findall(r'\bAdd\("([^"]+)", "([^"]+)"', movement_statistics)
extra_rows = re.findall(r'\badd\("([^"]+)", "([^"]+)"', player_statistics)
extra_rows += [("CombatSpeed", key) for key in re.findall(r'\bSpeed\("([^"]+)", latest\.', player_statistics)]
all_rows = legacy_rows + extra_rows
require(len(legacy_rows) == 42 and len(extra_rows) == 39 and len(set(all_rows)) == 81 and legacy_rows[35:39] == [("Mode", key) for key in ("SyncGlobalMovement", "GlobalMovementAdjustment", "ScaleGlobalMovement", "GlobalMovementScale")],
        "Statistics unique stable row catalog")
require(movement_statistics.index("PlayerStatistics.AppendRows(Add, Main.GameUpdateCount)") < movement_statistics.index('Add("Mode", "SyncGlobalMovement"'), "Global rows appended after existing catalog")
require("PlayerStatistics.AppendRows(Add, Main.GameUpdateCount)" in movement_statistics and
        "PlayerStatistics.Observe(p, sampleTick, pendingPrint)" in movement_statistics and
        "PlayerStatistics.Request(now)" in movement_statistics, "Shared demand-based statistics path")
require("GetFishingConditions(" not in player_statistics and "GetWeaponDamage(" not in player_statistics,
        "No extra fishing or weapon hook probes")
for lang in ("en-US", "zh-Hans"):
    loc_keys = set(keys(lang))
    actions = re.findall(r"WriteStep\((\w+)\);", read("Common/ActionAdjustments.cs"))
    require(len(set(actions)) == 24, "Independent adjustment catalog")
    for scope in ("Client", "Server"):
        config = read("Common/MovementSpeed" + scope + "Config.cs")
        require(config.count("CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))") == 32, "Precision editors")
        for field in actions:
            require(f"public float {field}Adjustment " in config and
                    all(f"Configs.MovementSpeed{scope}Config.{field}Adjustment.{leaf}" in loc_keys for leaf in ("Label","Tooltip")),
                    f"{lang}: missing {scope} {field}")
    for group, field in all_rows:
        require("Statistics." + group in loc_keys and "Statistics." + field in loc_keys,
                lang + ": missing statistics row " + group + "." + field)
    for tip in re.findall(r'\badd\("[^"]+", "[^"]+", .*?, "([^"]+)"\);', player_statistics):
        require("Statistics." + tip in loc_keys, lang + ": missing statistics tooltip " + tip)
# Match published counts to the actual local row catalog. The sibling counts
# describe the specific versions named in the table and can change independently.
catalog = read("docs/api_statistics_v2.md")
counts = {mod: int(count) for mod, count in re.findall(r"^\| ([A-Z]+) \| (\d+) \|", catalog, re.M)}
require(set(counts) == {"MSL", "LMC", "OTC", "SBM", "EVS"} and counts.get("MSL") == len(all_rows),
        "V2 provider list and MSL row count")
total = sum(counts.values())
require(f"{total} entries" in catalog and f"{total} 项" in catalog, "Bilingual V2 catalog totals")
for page in ("docs/api_read_only_panel_v1.md", "docs/status_buff_consumer.md", "docs/api_public_v1.md"):
    require(f"{len(all_rows)} 项" in read(page) and re.search(rf"\b{len(all_rows)} (?:MSL stats|stats|rows)\b", read(page)),
            "Current bilingual statistics count in " + page)
# Native status icon and optional consumer: protect scope and source asset identity.
status = read("Common/Status/MovementStatusBuff.cs")
status_system = read("Common/Status/MovementStatusSystem.cs")
require("Main.buffNoSave[Type] = true;" in status and "Main.buffNoTimeDisplay[Type] = true;" in status and
        "public override bool RightClick(int buffIndex)" in status and "return false;" in status,
        "Native status lifetime and cancellation veto")
# SBM\'s frozen native admission rejects any ModBuff drawing override, even a passive one.
require(not re.search(r"\boverride\s+\w+\s+(?:PreDraw|PostDraw)\s*\(", status) and
        "ObserveNativeDraw" not in status_system, "Status provider inherits native drawing for SBM compatibility")
require("public bool ShowStatusBuff { get; set; } = true;" in read("Common/MovementSpeedClientConfig.cs") and
        "ShowStatusBuff" not in read("Common/MovementSpeedServerConfig.cs"), "Local default-on status switch")
require('sbm.Call("RegisterStatusBuffV1", Mod, buffType, true, 2, true)' in status_system and
        "IsStatusBuffPanelOpenV1" in status_system and "PublishStatusBuffRowsV1" in status_system,
        "Optional status provider registration and gated publication")
require(png_size("Common/Status/MovementStatusBuff.png") == (30, 30) and
        (root / "Common/Status/MovementStatusBuff.png").read_bytes() == (root / "icon_small.png").read_bytes(),
        "Native status uses exact small icon")
for lang in ("en-US", "zh-Hans"):
    k = set(keys(lang))
    require({"Configs.MovementSpeedClientConfig.ShowStatusBuff.Label",
             "Configs.MovementSpeedClientConfig.ShowStatusBuff.Tooltip",
             "Buffs.MovementStatusBuff.DisplayName", "Buffs.MovementStatusBuff.Description"} <= k,
            lang + ": status localization")
# Shared canonical localization lint (read-only, never rewrite translations).
for loc in sorted((root / "Localization").rglob("*.hjson")):
    for issue in localization_issues(loc.read_bytes()):
        require(False, f"{loc.relative_to(root)}: {issue}")

# Shared configuration order and icons.
ordered_config = read("Common/MovementSpeedClientConfig.cs")
require(ordered_config.rfind('[Header("StatusDisplay")]') < ordered_config.rfind('[Header("Diagnostics")]') and ordered_config.rfind('[Header("Diagnostics")]') == ordered_config.rfind("[Header(") and ordered_config.index("public bool DebugMode") > ordered_config.index("public bool ShowStatusBuff"), "Shared final status and diagnostics sections")
for lang in ("en-US", "zh-Hans"):
    loc = read("Localization/Config/" + lang + "_Mods.MovementSpeedLimiter.hjson")
    require('Diagnostics: "[i:3123]' in loc and 'StatusDisplay: "[i:395]' in loc, lang + ": shared icons")

require(all(t in movement_statistics for t in ("[MSL][DEBUG] state=enabled", "[MSL][DEBUG] state=disabled", "[MSL][DEBUG] event=adjustments", "now - lastLog < 30", "SameAs(lastLogged.Adjustments)")), "Bounded MSL debug file evidence")
debug_body = movement_statistics.split("private static void UpdateDebug()", 1)[1].split("internal static void RequestPrint()", 1)[0]
require("Chat(" not in debug_body and "Main.NewText" not in debug_body, "No automatic debug chat dump")
welcome = read("Common/WelcomePlayer.cs")
require(all(t in welcome for t in ("WelcomeDelayTicks = 30", "ClearPending()", "[c/AAAAAA:- v{Mod.Version}]", "OnWorldUnload()", "PlayerDisconnect()")), "Delayed local welcome lifecycle")
require("StatusSummary()" in read("Common/Status/MovementStatusBuff.cs") and "Mod.DisplayName" not in read("Common/Status/MovementStatusBuff.cs") and 'L("Title")' not in read("Common/Status/MovementStatusBuff.cs"), "Compact status summary without redundant subtitle or self footer")
require("internal const int SeriesTooltipContract = 1;" in read("Common/Status/MovementStatusBuff.cs"), "Reviewed local tooltip presentation capability")
# VII-A-r1 shared settings are ordinary themed rows, not movement attributes.
require("public bool ShowWelcomeMessage { get; set; } = true;" in read("Common/MovementSpeedClientConfig.cs"), "Default local welcome")
require("public bool RestrictServerConfigChanges { get; set; } = true;" in read("Common/MovementSpeedServerConfig.cs") and "AcceptClientChanges" in read("Common/MovementSpeedServerConfig.cs"), "Default server restriction")
server_config = read("Common/MovementSpeedServerConfig.cs")
require(server_config.find('[Header("ServerSettings")]') >= 0 and server_config.find('[Header("ServerSettings")]') < server_config.index("public bool RestrictServerConfigChanges") < server_config.index("public MovementSpeedControlMode ControlMode") < server_config.find('[Header("General")]'), "Server Settings is the first server config section")
for lang in ("en-US", "zh-Hans"):
    loc = read("Localization/Config/" + lang + "_Mods.MovementSpeedLimiter.hjson")
    server_loc = loc.split("MovementSpeedServerConfig: {", 1)[1].split("\\n\\t}", 1)[0]
    require("ServerSettings:" in server_loc and server_loc.index("ServerSettings:") < server_loc.index("General:"), lang + ": Server Settings header order")
    require(("禁止客户端修改服务端设置" in server_loc) if lang == "zh-Hans" else ("Prevent clients from modifying server-side settings" in server_loc), lang + ": shared server permission label")
require('[c/E3C989:{L("Greeting")}]' in read("Common/WelcomePlayer.cs"), "Collection-gold welcome greeting")
require("ReadOnlyStatisticsLayout.GroupRows" in statistics_ui and "ReadOnlyStatisticsLayout.Section" in statistics_ui and "Height.Set(64, 0)" in statistics_row, "F.2 full read-only layout")

typed_raw = (root / "Common/UI/StatisticsRows.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(typed_raw)).encode() + b"\0" + typed_raw).hexdigest() == "ad5ac30f1b7da341b78a1c86550a9796f988ac37", "Shared V2 statistics source")
require("GetStatisticsApiVersionV2" in read("MovementSpeedLimiter.cs") and "GetStatisticsRowsV2" in read("MovementSpeedLimiter.cs"), "Additive V2 statistics")
precision_label_raw = (root / "Common/UI/NativePrecisionLabel.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(precision_label_raw)).encode() + b"\0" + precision_label_raw).hexdigest() == "dbf18e2f02b432643682bf3c832f4f0651710c9b", "Shared measured precision label")
require("NativePrecisionLabel.Draw" in read("Common/UI/MovementSpeedAdjustmentElement.cs"), "Native precision header fits the reserved input area")
from native_section_contract import audit_native_sections
require(all(token in read("Common/UI/MovementSpeedAdjustmentElement.cs") for token in ("client.ScaleGlobalMovement", "server.ScaleGlobalMovement", "if (!Editable", "editable() && MemberInfo.CanWrite")), "Global multiplier editor guard")
contract_raw = (root / "docs/native_section_contract.py").read_bytes()
require(hashlib.sha1(b"blob " + str(len(contract_raw)).encode() + b"\0" + contract_raw).hexdigest() == "d5ae871f7516b82ab2d2ede813bee80546b48b5e", "Canonical native section contract")
errors.extend(audit_native_sections(root, "MovementSpeedLimiter"))
# Icon v3 publication assets: exact original bytes, including sibling documentation copies.
for rel, expected_blob in {
    "icon.png": "fc3133c99785fbc09cc1e164ff7826844c9aff05",
    "icon_small.png": "87a215f8d0781dd99eef5dbc27250c72716d397b",
    "icon_workshop.png": "74176d7a3d01ede25ad8dfd7ad5a13b4d3868dbc",
    "docs/assets/live_mod_config/icon.png": "371a340efd5995f6f1715fc8d349f78df4699382",
    "docs/assets/live_mod_config/icon/small.png": "cb0f0dc2215988b149c98e4f996fcb32f44d4fc0",
    "docs/assets/live_mod_config/icon/workshop.png": "8573f86510be9bd3ca427550fc6fb708b7c23d8b",
    "docs/assets/opacity_transparency_controller/icon.png": "3613e2ae7b4fe15b61da60f0538aa2076c7bab26",
    "docs/assets/opacity_transparency_controller/icon/small.png": "da56d539b27cfe9b07a02875729d9b69dbe62650",
    "docs/assets/opacity_transparency_controller/icon/workshop.png": "819311cb3375849589a8f591b3c2461fc76f880c",
    "docs/assets/equipment_vanity_switch/icon.png": "1652bc577facbf2a39017af6490bd6a8979ad66d",
    "docs/assets/equipment_vanity_switch/icon/small.png": "a95762f29f3867a9940b36cbc308f3c64084a101",
    "docs/assets/equipment_vanity_switch/icon/workshop.png": "36a63fc9c56679ce92b8fcbabefb7c4e1722f8e9",
    "docs/assets/summon_buff_manager/icon.png": "cf14505d16ddf9ed66485766dbd17ef5ea04219b",
    "docs/assets/summon_buff_manager/icon/small.png": "821d0e38ab76febcc034245a780608a2c163059f",
    "docs/assets/summon_buff_manager/icon/workshop.png": "39a2592c209df7d5f9bdde1b9cbdc59c4c1e6169",
    "Common/Status/MovementStatusBuff.png": "87a215f8d0781dd99eef5dbc27250c72716d397b",
}.items():
    asset = root / rel
    raw = asset.read_bytes() if asset.is_file() else b""
    size = 512 if rel.endswith(("icon_workshop.png", "/icon/workshop.png")) else 80 if rel.endswith("/icon.png") or rel == "icon.png" else 30
    require(raw[:8] == b"\x89PNG\r\n\x1a\n" and len(raw) >= 24 and
            int.from_bytes(raw[16:20], "big") == size and int.from_bytes(raw[20:24], "big") == size and
            hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == expected_blob,
            "Icon v3 exact asset " + rel)
    if rel.startswith("docs/assets/") and rel.endswith("/icon/small.png"):
        require(readme.count(rel) == 1, "Sibling icon reference " + rel)
require(not any((root / "docs").glob("assets_*")) and not (root / "docs/assests").exists(), "Canonical docs/assets paths")
from publication_contract import audit_publication
publication_raw = (root / "docs/publication_contract.py").read_bytes()
require(hashlib.sha1(b"blob " + str(len(publication_raw)).encode() + b"\0" + publication_raw).hexdigest() == "c6af41948b7f9753af71760b33c7e1d96107f111", "Canonical publication contract")
errors.extend(audit_publication(root, "MovementSpeedLimiter"))
for error in errors:
    print("ERROR:", error)
if errors:
    raise SystemExit(1)
print("Static checks passed; compilation, visual review and package inspection remain separate.")
