#!/bin/bash
# Package the rebuilt plugin with the macOS loader, without game data.
set -euo pipefail
cd "$(dirname "$0")"
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
build_args=("-p:UseSharedCompilation=false")
if [[ $# -gt 0 ]]; then build_args+=("-p:GameDir=$1"); fi
dotnet build ZHLocalizer.csproj -c Release "${build_args[@]}" -o "$work/out"
fetch() {
    if [[ -n "${ARCHIVE_DIR:-}" ]]; then
        cp "$ARCHIVE_DIR/$2" "$work/$2"
    else
        curl -fLSs --retry 2 "$1" -o "$work/$2"
    fi
    echo "$3  $work/$2" | shasum -a 256 -c -
}
fetch 'https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-macos-x64-6.0.0-be.793%2Bdbc82f0.zip' be.zip 23e694c30f85908ec084fd6644d91daf5874bc20605bdffceb5cc4f27d20f4f4
fetch 'https://github.com/pmanyeh/The-Bard-s-Tale-Trilogy-for-zh/releases/download/Release_1.0.1/TheBardsTaleTrilogy_ZH_Mod_for_x64_v1.0.1.zip' zh.zip d48189688f0696afdc978eee8f22ae9ca65f3a99fdb4360ee7604a961ff5f45d
unzip -q "$work/be.zip" -d "$work/mod"
unzip -q "$work/zh.zip" 'BepInEx/plugins/*' -d "$work/mod"
# Carry the corrected chest template into the upstream macOS dictionary.
chest=$(grep -A2 '^KEY: CHEST_ROGUE_AUTO_DISARM$' ../ZHLocalizer/btr_localization_zh.txt | grep '^  EN: ')
CHEST="$chest" perl -i -pe 'if (/^KEY: /) { $active = /^KEY: CHEST_ROGUE_AUTO_DISARM\r?$/ } if ($active && s/^  EN:[^\r\n]*/$ENV{CHEST}/) { ++$count } END { die "Missing or duplicate chest template" unless $count == 1 }' "$work/mod/BepInEx/plugins/btr_localization_zh.txt"
# Unity expects multiline translation delimiters on separate lines.
perl -i -pe 'if (/^  EN:@@(.+)@@\r?$/) { $v=$1; $v =~ s/\\n/\r\n/g; $_="  EN:\@\@\r\n$v\r\n\@\@\r\n"; }' "$work/mod/BepInEx/plugins/btr_localization_zh.txt"
cp ../ZHLocalizer/combat_translations.txt "$work/out/ZHLocalizer.dll" "$work/mod/BepInEx/plugins/"
mkdir -p "$work/mod/BepInEx/config"
cp BepInEx.cfg "$work/mod/BepInEx/config/"
cp 繁體中文.command "$work/mod/"
chmod +x "$work/mod/"{繁體中文.command,run_bepinex.sh}
package="$work/Bard-ZH-macOS"
mkdir "$package"
mv "$work/mod" "$package/"
cp 安裝繁體中文.command 移除繁體中文.command installer.sh "$package/"
cp README.md "$package/使用說明.txt"
ditto -c -k --norsrc --keepParent "$package" Bard-ZH-macOS.zip
shasum -a 256 Bard-ZH-macOS.zip > Bard-ZH-macOS.zip.sha256
