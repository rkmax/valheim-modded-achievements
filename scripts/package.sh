#!/usr/bin/env bash
# Builds ModdedAchievements in Release and makes the Thunderstore zip in dist/.
# Runs local only: the build needs Valheim's assemblies from your Steam install.
# The version comes from Version in Plugin.cs and is copied into manifest.json.
set -euo pipefail

command -v zip >/dev/null || { echo "error: zip is required" >&2; exit 1; }
cd "$(dirname "$0")/.."

VERSION="$(sed -n 's/.*const string Version = "\([^"]*\)".*/\1/p' src/ModdedAchievements/Plugin.cs | head -1)"
[[ -n "$VERSION" ]] || { echo "error: no Version in Plugin.cs" >&2; exit 1; }
echo "Packaging ModdedAchievements $VERSION"

dotnet build src/ModdedAchievements -c Release
DLL=src/ModdedAchievements/bin/Release/ModdedAchievements.dll

STAGE="$(mktemp -d)"
trap 'rm -rf "$STAGE"' EXIT
mkdir -p "$STAGE/plugins"
cp package/thunderstore/icon.png README.md CHANGELOG.md LICENSE "$STAGE/"
cp "$DLL" "$STAGE/plugins/"
sed -E "s/(\"version_number\": \")[^\"]*\"/\1$VERSION\"/" package/thunderstore/manifest.json > "$STAGE/manifest.json"

mkdir -p dist
OUT="$PWD/dist/ModdedAchievements-$VERSION.zip"
rm -f "$OUT"
(cd "$STAGE" && zip -rq "$OUT" .)
echo "Wrote $OUT"
