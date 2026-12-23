#!/usr/bin/env bash
# Download Bidinfluence Android SDK AARs from the official GitHub release
# and copy them into this Unity package under the bundled filenames.
#
# Source of truth:
#   https://github.com/Bidinfluence/bidinfluence-sdk-android/releases/tag/v1.0.0
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
VER="${1:-1.0.0}"
TAG="v${VER}"
BASE="https://github.com/Bidinfluence/bidinfluence-sdk-android/releases/download/${TAG}"
CACHE="$ROOT/tools/.android-sdk-download/${TAG}"
DEST="$ROOT/Runtime/Plugins/Android"

mkdir -p "$CACHE" "$DEST"

download() {
  local name="$1"
  local out="$CACHE/$name"
  echo "Downloading $BASE/$name"
  curl -fsSL -o "$out" "$BASE/$name"
}

download "sdk-liteNoVideo-release.aar"
download "sdk-fullVideo-release.aar"

cp "$CACHE/sdk-liteNoVideo-release.aar" "$DEST/bidinfluence-sdk-lite-no-video-${VER}.aar"
cp "$CACHE/sdk-fullVideo-release.aar" "$DEST/bidinfluence-sdk-full-video-${VER}.aar"

echo "Wrote $DEST/bidinfluence-sdk-lite-no-video-${VER}.aar"
echo "Wrote $DEST/bidinfluence-sdk-full-video-${VER}.aar"
echo "Source: https://github.com/Bidinfluence/bidinfluence-sdk-android/releases/tag/${TAG}"
