# Redline Garage · 0.3

An owner-operated auto shop for iPhone. Start with $160, a 1.0 rating, one floor-jack bay and no employees. The owner works for free and never occupies a crew slot.

## First shift

- **Jobs** lists three customers. The time on each card uses the least experienced eligible mechanic available for the fastest suitable free bay. Tap Assign, pick a mechanic, check the time and confirm. Payment, rating and expertise update when work finishes.
- **Shop** upgrades a bay one or ten levels at a time. The ten-level price adds the next ten individual prices. Additional bays cost $550 and $2,400. Repairs already underway retain their quoted times.
- **Crew** opens hiring after three jobs and one upgrade to Bay 1. Three applicants rotate every ten minutes. Higher ratings attract more experienced applicants. Hiring requires cash for at least one hour of combined payroll. Workers charge continuously, including time away. The owner can always work without a parts fee, even with negative cash.
- Firing requires confirmation. Firing a busy mechanic cancels that job without payment. Current employees can gain expertise on every completed job.
- Drag to pan and pinch to zoom. Tap a parked car or the road for Jobs, the office or a hired worker for Crew, and a bay or the expansion sign for Shop. Settings controls the weather cycle, payment alerts and camera centering.

| Bay level | Equipment | New work at sufficient shop rating and expertise |
| --- | --- | --- |
| 1–99 | Floor jacks | Oil service, battery tests, tires and alternators |
| 100–199 | Air jacks | Brake pads and suspension |
| 200–299 | Two-post lift | Panel repair and engine swaps |
| 300+ | Four-post lift | Unique classic overhauls |

New offers use the shop rating, available equipment and owner experience. Medium work begins at 2.0, Hard at 3.0 and Unique at 4.0. Unique jobs have a 30-minute cooldown. The garage supports three bays and up to six paid workers.

Version 0.3 stores its economy in shop-v3.json with a backup in Unity's persistent data directory. It leaves earlier saves untouched.

## Run and build

Open Assets/Dock17.unity in Unity 6000.7.0f1 with Universal RP 17.7.0. Use a portrait game view and the legacy Input Manager. A mouse click simulates a tap and the scroll wheel zooms or scrolls cards.

With Unity closed, set UNITY to the editor executable. Unity iOS Build Support is required for export. Authenticate GitHub CLI as a maintainer and push the game and workflow before dispatching.

    bash dispatch-ios.sh

The script exports locally and transfers the generated project through a draft release. The macOS runner verifies the archive digest and builds an unsigned IPA. Remove the temporary draft using the printed command once the build succeeds. On a Mac with Xcode use bash build-ios.sh for a local build. Sign the app before installing on iOS 16 or later.

## Tests

    mkdir -p Build
    csc -out:Build/Run.exe Assets/Shop.cs Tests/Run.cs
    mono Build/Run.exe
    "$UNITY" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget iOS -executeMethod BlockCheck.Run -logFile "$PWD/Build/check.log"

The simulation suite covers the opening, eligibility, individual estimates, payroll, firing, recruitment, equipment milestones and cooldowns. The Unity check exercises scene creation, save reload, expansion and working bays.

## Art

    python3 Art/interface.py
    blender -b --factory-startup --python-exit-code 1 -P Art/foundry.py

The first command regenerates the original launch illustration, icons, worker portraits and equipment thumbnails using librsvg, Cairo and DejaVu Sans. The Blender 4.2 LTS pipeline generates the Dock17 parts library, Technician and Service animation examples and the Foundry mesh data used by Unity. The live animation uses elapsed order time and rigid joints. Street traffic and pedestrians follow timed paths.
