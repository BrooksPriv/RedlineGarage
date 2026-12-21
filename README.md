# Redline Garage • 0.1

An iPhone portrait prototype of an idle repair shop and a one-touch racing team. The project builds the garage, vehicles, crew and track from 3D primitives at runtime. The editor script creates the entry scene and rendering assets on first import.

## Play in Unity

1. Add this folder to Unity Hub. Use Unity 6000.7.0f1 with Universal RP. The package manifest targets 17.7.0. If the editor cannot resolve that version, select its bundled Universal RP package.
2. Wait for import. The Dock17 scene should open automatically. Use **Redline → Prepare garage** to regenerate missing assets. Use the legacy Input Manager or Both for Active Input Handling.
3. Choose a portrait Game view such as 390 × 844 and press Play. The interface uses the safe area. Mouse clicks simulate taps. Space or a held click controls drifting.

## First session

- Open Jobs and diagnose the Nori Q. Premium parts cost $42. Aim to finish within the quoted target for the best review. Change mechanics by tapping the worker row.
- Buy an air jack for faster basic service. Hire a second worker and expand to a second bay for concurrent jobs. Tap More in Shop to find the service desk. Once purchased, tap AUTO OFF to start automatic intake. It uses slot one and any available worker.
- Wages accrue even when idle. Both wages and work pause after eight hours away. A negative balance can be recovered with budget parts in the first slot. Local JSON saves rotate a backup in Application.persistentDataPath.
- At 2.0 rating, buy a used car, name the team and pick a color and mark. Hold through bends and release on straights. Your rival is a non-colliding ghost. A win brings fans, parts and a performance referral when the second slot has a basic job.
- Regular performance work arrives at 3.0 and rare offers at 4.0. Refresh the third slot by taking or declining its job. Rare work returns after a two-hour cooldown. Late delivery lowers its rating.
- For an engine swap, buy a two-post lift and crane. For a prototype, fit a dyno and CNC mill. Rare commissions require skill 60 in the relevant discipline.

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

The 19 simulation checks passed on Linux using Unity's bundled Mono compiler. Rendering, touch controls and saves still need testing on an iPhone.

This cut contains one sprint, six vehicle configurations, six workers, three bays, 22 job types and ten equipment or expansion purchases. Handling uses a fixed-step lateral acceleration and traction model. Racing and the garage share one scene. Art and controls are provisional. Additional properties, detailed condition checks and optional requests, auction and restoration ownership, hired drivers, sponsors, merchandise, alternate routes, traffic, other race types, audio, cloud saves, payments, ads, notifications and analytics remain future work.
