# Redline Garage • 0.2

Run Dock 17, a one-bay repair shop on a miniature city block. The camera stays orthographic as you drag around the neighborhood or pinch to zoom. Tap **LOT** to center the shop.

[Watch a 30-second preview](https://github.com/BrooksPriv/RedlineGarage/raw/refs/heads/main/Preview/Dock17.mp4)

<p>
  <img src="Preview/Block.png" width="31%" alt="Dock 17 in daylight with two customers parked outside">
  <img src="Preview/Tires.png" width="31%" alt="Ari changes a wheel on the yellow Kestrel">
  <img src="Preview/Night.png" width="31%" alt="Three active bays during a rainy night">
</p>

The footage comes from a scripted Linux player run. It starts with a tire job and cuts to a funded three-bay shop at night. The capture controls and extra funds are confined to a separate test build.

[Watch seven repair sequences](https://github.com/BrooksPriv/RedlineGarage/raw/refs/heads/main/Preview/Repairs.mp4)

The repair reel uses a funded test save. Each order is compressed into eight seconds. In order, the reel shows oil service, a battery test, tires, brakes, bodywork, an engine swap and ECU tuning.

## First shift

- Tap a customer car or the road. Diagnose an order, choose a mechanic and parts, then start the job. Tap a working bay to watch it up close. Tapping an empty bay reserves that location for your next manual order.
- New saves start with Jo, Ari and Kai, two parking spaces and three curbside customers. The opening jobs cover oil, tires, battery service, brakes and bodywork. The last requires a paint booth. Older saves retain existing staff, upgrades and orders.
- Tap a worker to see skills and energy. Tap the office for hiring and payroll. The shop pays wages for up to eight hours away. Budget parts keep basic jobs available if you run out of cash.
- Tap the land sign to expand the garage. **Shop → East Yards** visits nine parcels with separate prices and benefits. Each purchased site appears on the map. Work still takes place in the main bays. Three bays unlock the racing HQ purchase, which in turn opens the test track purchase.
- At 2.0 rating, buy a car, tap the race sign and name your team. Hold through bends and release on straights in the 1.2 km Salt Flats sprint. The rival is a ghost. Win parts and fans for better shop earnings.
- Performance offers begin at 3.0 rating and rare commissions at 4.0. The latter require skill 60 and have a two-hour cooldown. Try the lift and crane for engine swaps or buy a dyno for tuning.

## Play in Unity

Use Unity 6000.7.0f1 with Universal RP 17.7.0. Open Assets/Dock17.unity, choose a portrait Game view and press Play. Use the mouse wheel to zoom. Click and drag to pan. Space or a held click controls drifting.

## Blender assets

Regenerate the original vehicle and character parts from the project root with Blender 4.2 LTS.

    blender -b --factory-startup --python-exit-code 1 -P Art/foundry.py

The script checks manifold edges, triangle areas, mesh sizes and pivots. It generates four files.

| File | Use |
| --- | --- |
| [Art/Dock17.glb](Art/Dock17.glb) | Library of 32 pieces including six detailed shells, six traffic variants and collision proxies. Isolate parts to inspect them because interchangeable pieces share origins. |
| [Art/Technician.glb](Art/Technician.glb) | Shared six-bone rig with walk, carry, wrench, weld, inspect and celebrate clips. |
| [Art/Service.glb](Art/Service.glb) | A synchronized animation of the lift, hood, trunk, doors, wheels, suspension, engine and hoist. |
| Assets/Resources/Foundry.bytes | Unity runtime mesh data with the matching triangulation, palette indices and metre-scale pivots. |

The GLBs include per-part ambient occlusion in vertex colors. Unity uses its own palette textures, lighting and real-time shadows. Unity animates rigid joints using job state and elapsed time, so the GLB demonstration clips are independent of the live simulation. Static scenery is combined by material at runtime.

## Build for iPhone

Use a Mac with Xcode, a licensed Unity editor and matching iOS Build Support. Close the project in Unity before running the script from this folder.

    bash build-ios.sh

Set UNITY to the full editor executable path if installed elsewhere. The script exports Build/iOS and packages Build/RedlineGarage-unsigned.ipa for subsequent signing. This unsigned file requires signing before installation. For device deployment through Xcode, open the exported Unity-iPhone project, set your signing team and a unique bundle identifier, and build for the connected device. The placeholder identifier is com.landenbrooks.redlinegarage. No credentials are included.

## GitHub Actions build

Push the project and workflow to GitHub. From a clean checkout with GitHub CLI authenticated as a maintainer, run

    UNITY=/path/to/Unity bash dispatch-ios.sh

Unity 6000.7.0f1 with iOS Build Support exports the project locally. The script uploads the export to a draft release and starts the macOS workflow on the default branch. The workflow checks the export digest, builds the device app with Xcode and uploads the unsigned IPA as a run artifact. Remove the temporary draft with the command printed by the script once the build succeeds. Future runs need a fresh export. Keep your Unity license and signing credentials off GitHub.

## Verification and scope

Run the engine-independent checks with a C# compiler and Mono from the project root.

    csc -out:Run.exe Assets/Shop.cs Assets/Sprint.cs Tests/Run.cs
    mono Run.exe

Run the Unity integration check with the project closed.

    mkdir -p Build
    "$UNITY" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget iOS -executeMethod BlockCheck.Run -logFile "$PWD/Build/check.log"

The simulation suite covers 36 checks. The Unity check builds the block, drives sample orders, reloads a serialized state and switches to the track and back. The editor can save inspection frames when a graphics device is available.

## Prototype limits

The motion uses timed paths. Traffic and pedestrians have no collision avoidance. Jobs reuse animation phases across the catalog. Facilities provide equipment or financial benefits. The test track grants a win bonus and the playable event remains Salt Flats. Daylight and rain follow a repeating schedule. Device performance, touch input and installation require a signed build on iPhone.
