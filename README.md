# Cockpit Excelence

Build a cockpit for **Flyout** with 73 configurable parts, aircraft-specific pages and physical controls. Version **0.4.5** for Windows x64 uses MelonLoader and .NET 6.

[Download 0.4.5](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/tag/v0.4.5) · [Installation / Update](INSTALLATION.md) · [Wiki](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki) · [Complete source and SDK](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Source.zip)

## Choose the right download

Close Flyout first. Keep the helper and all active modules on the same release.

| Your installation | Download and order |
| --- | --- |
| New or already modular | [Manager 2.1](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Manager-2.1.zip) |
| Mod Manager still manages 0.4.4 or another single package | [Helper migration](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Helper-Migration.zip), then immediately [Manager 2.1](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Manager-2.1.zip) |
| Manually managed | [Manual](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Manual.zip) |

**Enable all parts used by your aircraft before opening it.** Saving a design with missing physical parts can remove them from the aircraft. The [installation guide](INSTALLATION.md) covers both German and English.

## Build your first panel

1. Place an instrument in the hangar under **CE** or **Interior**. Open the editor with **Ctrl+F8** or the part menu.
2. Select the display and choose **Pages** to add widgets. Choose **Displays → Controls** to edit annunciators and their triggers.
3. Save your layout for this aircraft. Set the refresh rate and rendering options under **Settings**.

## New in 0.4.5

- [Modules](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki/Modules) let you select eight functional modules and ten aircraft packs alongside the helper.
- [Instruments](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki/Instruments) adds nine widgets, including HSI, ECAM, EICAS, dual needle, checklist and digital attitude. Round gauges support adjustable smoothing.
- [Controls](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki/Drums-Slider-and-Potentiometer) include adjustable arc scales, detents, safety stops and mechanical pointers. [Cockpit](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki/Pilot-Station) lets you combine seats, sticks and throttles, change the mount and mirror the controls.
- [Warning panels](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki/Warnings) have three selectable faces. Move a lamp and its rule as one item. [Display scheduling](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki/Performance) gives busy cockpits less repeated work.
- Updated housings, RWR and CRT faces, graphical tank selection, hydraulic pressure and optional compatibility with the NextSpawn autopilot expand the cockpit editor.

![Hornet and Soviet warning panel styles](https://github.com/Radio-Active1991/Cockpit-Excelence/raw/main/docs/warning-panels.png)

## More features

Configure MFDs, HUDs, UFCs, LEDs, mechanical counters, switches, shifters and audio warnings. Use flight, navigation, engine, radar and fuel data, transferable pages and the F-35 split layout. Camera and FLIR features remain experimental.

## Source and credits

The repository mirrors the Manager package folders. The named [Source ZIP](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Source.zip) includes the complete source, original parts, model tools, tests and Display SDK v1 examples. See [SDK integration](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki/Mod-Integration-and-SDK) and [license and source](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki/License-and-Source).

Created by **Radio-Active1991** with programming, debugging, modeling and documentation assistance from **OpenAI ChatGPT / Codex**. Licensed under [GPL-3.0](https://github.com/Radio-Active1991/Cockpit-Excelence/blob/main/LICENSE).
