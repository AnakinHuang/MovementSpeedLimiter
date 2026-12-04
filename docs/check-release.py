#!/usr/bin/env python3
"""Static repository checks only; not a build, profiler or package inspector."""
import argparse
import hashlib
from pathlib import Path
import re
import struct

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
require(build.get("version") == "2.0.1", "Expected v2.0.1")
require(build.get("side") == "Both", "Expected Both side")
require(not any(build.get(k) for k in ("modReferences", "weakReferences")), "Unexpected dependencies")
for pattern in (".git/*", ".idea/*", ".vs/*", "bin/*", "obj/*", "*.csproj", "*.md", "Properties/*", ".gitignore", "docs/*", ".vscode/*", "*.user", "*.suo", "*.tmod", "*.sln.DotSettings.user", ".DS_Store", "Thumbs.db", "description_workshop.txt"):
    require(pattern in build.get("buildIgnore", "").split(", "), "Missing exclusion " + pattern)
for name in ("Client", "Server"):
    config = read("Common/MovementSpeed" + name + "Config.cs")
    for attribute in ("[Range(-5f, 10f)]", "[Increment(0.1f)]", "[DefaultValue(0f)]"):
        require(config.count(attribute) == 6, name + ": expected six " + attribute)
    for field in ("Speed", "Acceleration", "JumpHeight", "JumpSpeed", "FlightHeight", "FlightSpeed"):
        require("public float " + field + "Adjustment;" in config, name + ": missing " + field)
def keys(lang):
    s = read("Localization/Config/" + lang + "_Mods.MovementSpeedLimiter.hjson")
    require(s.endswith("\n"), lang + ": trailing newline")
    return [line.split(":", 1)[0] for line in s.splitlines() if ":" in line]
require(keys("en-US") == keys("zh-Hans"), "Localization keys/order differ")
for name, size in (("icon.png", 80), ("icon_small.png", 30), ("icon_workshop.png", 512)):
    require(png_size(name) == (size, size), "Invalid icon " + name)
readme = read("README.md")
require("version-2.0.1-" in readme, "README version")
require("MIT License" in read("LICENSE"), "Missing MIT license")
require("## 2.0.1 " in read("CHANGELOG.md"), "Changelog version")
for name in ("description.txt", "description_workshop.txt", "changelog.txt", "RELEASE_NOTES.md", "docs/review-v2.0.1.md"):
    require(bool(read(name).strip()), "Empty " + name)
for p in root.rglob("*.cs"):
    if not any(x in (".git", "bin", "obj") for x in p.relative_to(root).parts):
        require(not re.search(r"^(<<<<<<<|=======|>>>>>>>)", p.read_text(encoding="utf-8-sig"), re.M), "Merge markers " + str(p))
if args.final:
    expected = [f"demo_{i}_{lang}.png" for i in (1,2,3) for lang in ("en","zh")] + [f"{scope}_settings_{lang}.png" for scope in ("local","server") for lang in ("en","zh")]
    seen = {}
    for name in expected:
        rel = "docs/screenshots/" + name
        require(png_size(rel) is not None and rel in readme, "Missing screenshot/reference " + rel)
        if (root / rel).is_file():
            digest = hashlib.sha256((root / rel).read_bytes()).hexdigest()
            if digest in seen:
                require(False, "Duplicate screenshot; verify and replace: " + seen[digest] + " / " + name)
            seen[digest] = name
for error in errors:
    print("ERROR:", error)
if errors:
    raise SystemExit(1)
print("Static checks passed; compilation, visual review and package inspection remain separate.")
