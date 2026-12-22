# Redline Garage · 0.6

An owner-operated auto shop for iPhone. Start with $160, a 1.0 rating, one floor-jack bay and no employees. The owner works for free and never occupies a crew slot.

## Astra · World, progression and polish

The [one-bay scene](Preview/Target.png) sets the scale, 42° camera pitch, teal roofs, coral signage and warm work lights for the block. Keep the player’s attention on the current repair. Preserve clear sightlines across the driveway, keep street props outside the reserved footprints in SitePlan and check shapes at phone size before adding more models.

## First shift

- **Jobs** lists up to three parked customers. The time on each card uses the least experienced eligible mechanic available for the fastest suitable free bay. Tap Assign, pick a mechanic, check the time and confirm. Choose Do It Myself, tighten the five numbered bolts in order and collect the first payment. Later repairs pay automatically. Quoted times cover service. Cars may also need time to enter and clear the bay.
- **Shop** upgrades a bay one or ten levels at a time. The ten-level price adds the next ten individual prices. Additional bays start at $550 and $2,400. Repairs already underway retain their quoted times.
- **Crew** opens hiring after three successful jobs and one upgrade to Bay 1. Three applicants rotate every ten minutes. Hiring leaves an empty slot until refresh. A new mechanic needs ten extra seconds on each of their first five jobs. Higher ratings attract more experienced applicants. Hiring requires cash for at least one hour of combined payroll. Workers charge continuously during play and for up to two hours per absence. The owner can always work without a parts fee, even with negative cash.
- Firing requires confirmation. Firing a busy mechanic cancels that job without payment. Current employees can gain expertise on every completed job.
- Drag to pan and pinch to zoom. Tap a parked car or the road for Jobs, the office or a hired worker for Crew, and a bay or the expansion sign for Shop. Settings includes music, sound effects, haptics, payment notifications, graphics quality, privacy, credits and promo entry.

| Bay level | Equipment | New work at sufficient shop rating and expertise |
| --- | --- | --- |
| 1–99 | Floor jacks | Oil service, battery tests, tires, alternators, bodywork and gold finishes |
| 100–199 | Air jacks | Brake pads and suspension |
| 200–299 | Two-post lift | Panel repair and engine swaps |
| 300+ | Four-post lift | Gold supercar overhauls |

Tap READY above a free bay to see the queue. Select a specific parked car to bring its card to the front. The shop grows along a shared driveway. Confirm the construction preview to build the next module. Parking expands to 3, 6, 10, 16 and 24 spaces as the shop grows through 2, 4, 8, 12 and 20 bays. You can hire up to six mechanics initially, then one per bay from the seventh bay onward, plus a manager. Activities previews three future events. None are playable yet.

Each new ten-point expertise milestone prompts a $100/hour raise after the mechanic clears their bay. The mechanic waits for your answer before taking another job. Declining means they quit.

Each level costs `ceil(6 × 1.08^(level − 1) × property multiplier)`. Each level saves mechanics 0.1 seconds down to six seconds of service. Equipment changes at 100, 200 and 300. The last upgrade is level 400.

## Customers and staff

Customers arrive at intervals of 15, 11.5, 8, 4.5 and 1 seconds from one to five stars, interpolated between levels. The first tutorial customer is already parked. Incoming cars reserve a free stall and wait offscreen for the single driveway. Outbound customers turn west on the frontage road. The train runs north of the shop on a separate line, with gates at the side road. Through traffic stays in separate lanes. Routes follow absolute timestamps and resume after a suspended frame or saved game.

| Completed stars | Easy | Medium | Hard | Unique |
| --- | --- | --- | --- | --- |
| 1 | 80% | 20% | 0% | 0% |
| 2 | 75% | 24% | 1% | 0% |
| 3 | 60% | 35% | 5% | 0% |
| 4 | 40% | 50% | 10% | 0% |
| 5 | 20% | 50% | 20% | 10% |

Difficulty is drawn first. The shop then offers a repair compatible with installed equipment. Easy jobs keep the existing rating. Other successes earn 0.5 stars at Redline Garage and 0.1 at franchises, up to five. Personal work earns a 10% bonus rounded to the nearest dollar. Misses add a short retry delay. Review the failure risk before sending a mechanic. A failed inspection pays one quarter of the fee, grants one experience point and costs 0.02, 0.05, 0.10 or 0.15 stars respectively, down to one star.

At two stars the original garage unlocks managers across the company. Compare three candidates in Crew → Hire → Managers. An open slot can refill every 30 minutes while recruiting. Each manager covers only their property's bays. Turn automatic assignment on or off in Current crew.

## Returning to the shop

Only properties with a manager and automatic assignment enabled process work while away. Personal work always waits for input. Production and payroll count up to two hours per absence. Recruitment uses the full absence. Collect the offline report to settle the net change to shared cash.

On iOS the game requests the HTTPS Date header from www.apple.com at startup and resume. No save data is sent. Without a valid response it uses device UTC. Time cannot retreat behind the saved timestamp. This fallback cannot verify forward changes to the device clock.

## Hands-on work and franchises

Choose Do It Myself for one, two or three steps depending on difficulty. Tap bolts, drag components, wipe spills, match tools, control pressure or stop a gauge. Unique work ends with a reverse sweep. The game saves completed steps and individual bolts. A manager can dispatch hired mechanics while you work. Personal jobs wait for input across restarts.

At five stars, tap the blue EXIT gate to visit the [franchise map](Preview/Map.png). Drag or pinch to explore the regions. Tap a pin to inspect its price or switch properties. The map contains five additional auto shops and four dynamometer facilities. The racing company is a preview only. Each shop keeps its own staff, rating, equipment, earnings, orders and queue. The company shares a balance. New dispatches run at all properties while the game is open.

Each type has its own purchase count. The first additional shop costs $250,000 and the first dyno costs $500,000. Each subsequent purchase of that type costs triple. Upgrade multipliers follow total purchase order, starting at 1× for the original shop, then 1.5×, 2×, 2.75×, 3.75× and 5×. Each later property adds 0.75×. Job fees scale by 1 + 3 times the property order, with a further 2× for dyno work.

Dyno cells use inertia rollers, load cells, twin drums and active hubs. Their power runs have a live graph, changing engine pitch, cooling fans, spinning wheels and exhaust. Hold and drag to stay in the moving RPM band. More demanding jobs add mixture adjustment and shift timing. Seven synthesized motor profiles and tool sounds play in response to service and driving actions.

## Saves

The company save migrates existing 0.3, 0.4 and 0.5 shops in shop-v3.json. Cash uses whole 64-bit dollars and fractional payroll accrues until a dollar is due. The redemption flag is part of the company save. Restoring a save made after redemption preserves that flag. This project has no account backend or cloud synchronization. A brand-new save is independent.

## Run and build

Open Assets/Dock17.unity in Unity 6000.7.0f1 with Universal RP 17.7.0. Use a portrait game view and the legacy Input Manager. A mouse click simulates a tap and the scroll wheel zooms or scrolls cards.

With Unity closed, set UNITY to the editor executable. Unity iOS Build Support is required for export. Authenticate GitHub CLI as a maintainer and push the game and workflow before dispatching.

    bash dispatch-ios.sh

The script exports locally and transfers the generated project through a draft release. The macOS runner verifies the archive digest and builds an unsigned IPA. Remove the temporary draft using the printed command once the build succeeds. On a Mac with Xcode use bash build-ios.sh for a local build. Sign the app before installing on iOS 16 or later.

## Tests

    mkdir -p Build
    csc -out:Build/Run.exe Assets/Shop.cs Assets/Company.cs Assets/SitePlan.cs Tests/Run.cs
    mono Build/Run.exe
    "$UNITY" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget iOS -executeMethod BlockCheck.Run -logFile "$PWD/Build/check.log"

The simulation suite covers the opening, eligibility, individual estimates, payroll, firing, recruitment, equipment milestones, placement reserves, manager timers, promo redemption, property pricing and isolation, offline settlement, raises, flagship staffing and one million difficulty draws. The Unity check exercises scene creation, save reload, expansion and working bays.

## Art

    python3 Art/interface.py
    blender -b --factory-startup --python-exit-code 1 -P Art/foundry.py

The first command regenerates the original launch illustration, icons, worker portraits and equipment thumbnails using librsvg, Cairo and DejaVu Sans. The Blender 4.2 LTS pipeline generates the Dock17 parts library, Technician and Service animation examples and the Foundry mesh data used by Unity. The live animation uses elapsed order time and rigid joints. Street traffic and pedestrians follow timed paths.

[KayKit City Builder Bits](https://kaylousberg.itch.io/city-builder-bits) by Kay Lousberg is released under CC0. Art/CityBits contains the building A, water tower and shared atlas from the [Godot distribution](https://github.com/Malcolmnixon/KayKitCityBuilderBits/tree/c3fab1ea0f3e30cbde45254342569bb6e10c2e6a/addons/kaykit_city_builder_bits/Assets/gltf). The Blender pipeline scales those two background pieces and maps their colours to the garage palette.
