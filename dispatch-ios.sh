#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
mkdir -p Build
if [[ "${1:-}" != --from-export ]]; then
  "${UNITY:?Set UNITY to your Unity editor executable}" -batchmode -nographics -quit \
    -projectPath "$PWD" -buildTarget iOS -executeMethod GarageBuild.Export \
    -logFile "$PWD/Build/unity.log" || { tail -80 Build/unity.log; exit 1; }
fi
test -f Build/iOS/Unity-iPhone.xcodeproj/project.pbxproj
tar -C Build -czf Build/export.tar.gz iOS
digest=$(shasum -a 256 Build/export.tar.gz | cut -d' ' -f1)
tag="ios-export-$(date +%s)"
gh release create "$tag" Build/export.tar.gz --draft --title "$tag" --notes 'Temporary Unity export for GitHub Actions'
asset=$(gh release view "$tag" --json assets --jq '.assets[0].apiUrl | split("/") | last')
echo "Remove the draft after the build with gh release delete $tag --yes"
gh workflow run ios.yml -f "asset=$asset" -f runner=macos-15-intel -f "sha256=$digest"
