# Lilly Call Trade Ships

[한국어](README.ko.md) | [English](README.en.md) | [简体中文](README.zh-CN.md)

This is a RimWorld 1.7-maintained continuation of Kiame Vivacity's original [KV] Call Trade Ships. Pay silver at a powered Comms Console to call a selected trader.

## Features

- Choose a trader from the Comms Console float menu.
- Configure the silver fee per call. A fee of 0 makes calls free.
- Enable or disable each orbital trader independently.
- View the trader checklist in Mod Settings and select or clear the full list.
- Traders are grouped by their source mod.
- When TraderShips is installed, its landed-trader option can be enabled or disabled separately.
- The call fee and trader selections are persisted in mod settings.

## Differences from the original

The original [KV] Call Trade Ships targeted RimWorld 1.2 and 1.3. This maintained continuation updates the menu integration for RimWorld 1.7 and adds or improves the following:

- An orbital trader checklist grouped by source mod. Only checked traders appear in the call menu.
- Improved saving of the call fee and trader selections when settings change.
- Separate controls for the TraderShips landed-trader and orbital-trader menu options.
- A separate Lilly display name and PackageId for this maintained version.

Do not enable this mod together with the original [KV] Call Trade Ships.

## How to use

1. Ensure that a Comms Console has power.
2. Open the Comms Console float menu.
3. Choose one of the listed traders.
4. The selected pawn walks to the console, pays the configured fee, and calls the ship.

When there is not enough silver, the menu shows an insufficient-silver message instead of the trader options. Set the fee to 0 to call without spending silver.

## Mod Settings

Open Options > Mod Settings > Lilly Call Trade Ships.

- Silver cost per call: Silver required for one call. The range is 0 to 100,000.
- Enable the landed trader option: Shows the TraderShips landed-trader option when that mod is detected.
- Also show orbital traders when TraderShips is active: Controls whether orbital traders remain available while the TraderShips integration is active.
- Orbital traders available to call: Only checked traders are added to the Comms Console menu.
- Select all / Deselect all: Changes every trader in the list.

For existing saves without a saved trader selection, the current orbital traders are selected during the first initialization. That initial selection is saved and is not reapplied when the list is redrawn. Traders added later by newly installed mods start unchecked and can be enabled in Mod Settings.

## Compatibility

- RimWorld 1.7 only.
- Harmony is required.
- TraderShips support is optional. Its landed-trader option is hidden when TraderShips is not installed.
- The individual checklist contains orbital TraderKindDef entries.

## Origin and rights

- Original author: Kiame Vivacity
- Original project: https://github.com/KiameV/rimworld-calltradeships
- The original repository has no LICENSE or NOTICE file. Its license and redistribution permissions could not be verified. This fork does not infer or declare a new license and preserves the original attribution.
- Existing translation credits: HawnHan (Simplified Chinese), isty2e (Korean)

Lilly maintains the 1.7 adaptation, settings persistence, and trader selection features.
