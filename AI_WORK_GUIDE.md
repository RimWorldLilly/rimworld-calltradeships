# Lilly Call Trade Ships - AI Work Guide

## Project identity

- Repository: https://github.com/RimWorldLilly/rimworld-calltradeships
- Display name: Lilly Call Trade Ships
- PackageId: Lilly.CallTradeShips
- Legacy upstream PackageId: calltradeships.kv.rw (intentionally replaced)
- Original repository: https://github.com/KiameV/rimworld-calltradeships
- Original author: Kiame Vivacity
- Assembly: CallTradeShips.dll
- Root namespace: CallTradeShips
- Supported game version: RimWorld 1.7 only
- Main branch: master

## Origin and licensing status

This repository is a maintained fork of Kiame Vivacity's [KV] Call Trade Ships. It uses the distinct display name Lilly Call Trade Ships and PackageId Lilly.CallTradeShips. The upstream repository does not contain a LICENSE or NOTICE file, and its license and redistribution permissions are not specified. Do not add a new project-wide license or claim that the original content is GPL-licensed without new evidence. Preserve the original author, source URL, and translator credits. Do not load the original [KV] mod together with this fork because both define the same JobDef and Harmony patch identity.

## Project structure

- About/About.xml: Mod metadata, supported game version, package identity, Harmony dependency, icon resource key, user-facing description, and origin notice.
- About/Version.xml: Current mod version and repository identity.
- Defs/JobDefs/JobDef_CallTradeShips.xml: JobDef for walking to the Comms Console and calling a ship.
- Source/CallTradeShips.csproj: .NET SDK project and RimWorld 1.7 reference configuration.
- Source/HarmonyPatch.cs: 1.7 float-menu postfix and call-option generation.
- Source/Settings.cs: ModSettings persistence, orbital trader discovery, TraderShips detection, and settings UI.
- Source/Util.cs: Silver availability check.
- Source/Job_CallTradeShip.cs: Runtime job payload containing the selected trader.
- Source/JobDriver_CallTradeShip.cs: Console interaction, silver payment, and ship or incident creation.
- Languages/English, Languages/Korean, Languages/ChineseSimplified: User-facing translations.
- Textures/Lilly_64.png: Mod Settings icon.
- Build.bat: Local Release build.
- .github/workflows/build.yml: Windows CI build using .NET SDK 10 and the ModBase reference DLLs.

## Runtime behavior

1. Harmony patches FloatMenuMakerMap.GetOptions in RimWorld 1.7.
2. The postfix adds call options only when exactly one pawn is selected and the clicked cell contains a Comms Console.
3. Orbital trader options are generated from TraderKindDef.orbital, filtered by the persisted selected defName list.
4. If TraderShips is detected by its loaded assembly name, the optional landed-trader menu can be shown. Orbital options can also be hidden while that integration is active using the compatibility toggle.
5. The pawn takes a Job_CallTradeShip, walks to the Comms Console, pays the configured fee, then generates the selected orbital ship or executes the TraderShips arrival incident.

## Settings and save compatibility

- All persistent settings belong to the Settings : ModSettings instance. Do not move persisted values back to static fields.
- Cost, the TraderShips toggles, the selected trader defNames, and the selection-initialized flag are serialized through Scribe.
- SettingsController obtains the settings instance through GetSettings<Settings>(), assigns Settings.Current, and calls WriteSettings() whenever a valid setting changes.
- Old saves without a trader selection are initialized to all currently loaded orbital traders once. The initialized flag prevents later UI redraws from overwriting player choices.
- New trader defs introduced by mods after the initial migration are not silently enabled; users can enable them from the checklist.
- Do not clear unknown defNames during load. Keeping them allows a trader from a temporarily disabled mod to retain its selected state if that mod is re-enabled.
- Keep the SettingsController class name and the existing Scribe keys stable when changing the display name or PackageId.

## Important implementation constraints

- Current PackageId is Lilly.CallTradeShips. The previous upstream PackageId calltradeships.kv.rw is intentionally no longer used.
- Keep the Harmony ID stable. Do not load the original [KV] mod together with this fork.
- Use only RimWorld 1.7 APIs. The old FloatMenuMakerMap.AddHumanlikeOrders patch target does not exist in 1.7; use FloatMenuMakerMap.GetOptions.
- Build references are Assembly-CSharp.dll, UnityStubs.dll, and Harmony 3.0 from RimWorldModBase's dll folder for CI. Do not add UnityEngine.CoreModule.dll.
- The local project computes its GameRoot relative to Source/CallTradeShips.csproj; Build.bat checks game and Workshop DLL paths relative to the mod root.
- The output DLL is Assemblies/CallTradeShips.dll. Keep this folder tracked.
- The game settings UI shows orbital traders grouped by source mod. Selection checkboxes are on the left of trader names. Select all and deselect all apply to the entire current trader list.
- TraderShips is an optional compatibility integration, not a required mod dependency.

## Documentation and validation

- Detailed user instructions are in README.ko.md, README.en.md, and README.zh-CN.md.
- Update all three language documents and keyed translations when user-visible settings or menu behavior changes.
- Every source or documentation commit must include a CHANGELOG.txt entry and the matching About/Version.xml version. The PATCH component equals the total reachable commit count on the default branch, including merge commits.
- The original repository has no README; the supported language set is based on the existing English, Korean, and Simplified Chinese language folders.
- CI success verifies compilation and DLL generation only. It does not verify in-game behavior, the visual layout, or TraderShips integration in a running game.
