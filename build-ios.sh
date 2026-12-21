#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
xcodebuild -version
if [[ "${1:-}" != --from-export ]]; then
  UNITY="${UNITY:-/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/MacOS/Unity}"
  [ -x "$UNITY" ] || { echo "Set UNITY to the licensed Unity 6.7 executable with iOS support."; exit 1; }
  mkdir -p Build
  "$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget iOS \
    -executeMethod GarageBuild.Export -logFile "$PWD/Build/unity.log" || { tail -100 Build/unity.log; exit 1; }
fi
test -d Build/iOS/Unity-iPhone.xcodeproj
out="$(mktemp -d "$PWD/Build/ios.XXXXXX")"
xcodebuild -project Build/iOS/Unity-iPhone.xcodeproj -scheme Unity-iPhone \
  -configuration Release -destination 'generic/platform=iOS' -derivedDataPath "$out/Derived" \
  CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO CODE_SIGN_IDENTITY="" build
app="$(find "$out/Derived/Build/Products/Release-iphoneos" -maxdepth 1 -name '*.app' -type d -print -quit)"
test -f "$app/Info.plist"
exe="$(/usr/libexec/PlistBuddy -c 'Print :CFBundleExecutable' "$app/Info.plist")"
test -s "$app/$exe"
mkdir "$out/Payload"
ditto "$app" "$out/Payload/$(basename "$app")"
(cd "$out" && ditto -c -k --keepParent Payload RedlineGarage-unsigned.ipa)
unzip -tq "$out/RedlineGarage-unsigned.ipa"
cp "$out/RedlineGarage-unsigned.ipa" Build/
echo "Created Build/RedlineGarage-unsigned.ipa. Sign before installing."
