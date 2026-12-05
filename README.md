# Cockpit Excelence

Configurable cockpit displays and physical controls for **Flyout**.

**Public 0.4.4** · Windows x64 / .NET6 IL2CPP · 73 original parts

[Download](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/latest) · [Wiki](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki) · [SDK/examples](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki/Mod-Integration-and-SDK)

Created by **Radio-Active1991** with extensive programming, debugging,
original-model and documentation assistance from **OpenAI ChatGPT / Codex**.
GPL-3.0: [LICENSE](LICENSE).

## Build your cockpit

- MFDs, HUDs, UFCs, warning panels, buttons, switches, knobs, real number drums,
  LED values, gated H/ratchet shifters, slider, arc lever and trim handwheel.
- Styles inspired by F/A-18, F-16A, Gripen, Eurofighter, Tornado, Soviet
  instruments, Rafale, F-22, F-35 and JF-17; editable pages and F-35 split layout.
- Flight/engine/fuel/stores/radar/RWR/navigation pages, transferable pages,
  shared bezel shortcuts, scrolling, warnings/tones and supported stock actions.
- HUD modes, masks, tapes, radar-altitude factors and per-part FoV; UFC decimal
  or degree/minute coordinates; AP IAS/TAS/Mach targets on MFD/UFC/LED/drums.
- Native motor/rocket/gearbox data, gear/clutch controls and separate gear LEDs.
- Resolution/refresh/work limits, required-axis polling, unchanged-image reuse
  and exterior-view freezing. Functional warnings/inputs remain active.
- **Display SDK v1:** publish images/drawing commands into a normal widget;
  three simple examples included in the complete Source ZIP, under Source/SDK.

These are Flyout-adapted configurable instruments, not full reference-aircraft
avionics simulations. Cameras/FLIR/Mi8 video and native GPS targeting remain
**WIP**. This is exclusively a cockpit mod.

![Actual owned part models](docs/parts-preview.png)

## New in 0.4.4

- **GPU Render** in Settings enables GPU drawing on supported flight displays for the current session.
- **Clean up unused pages** lists orphaned pages for the current aircraft and removes them in one undoable edit. Switches and warning panels can share a page while retaining per-part settings.
- Plugins can expose MFD buttons and per-aircraft settings. Camera widgets follow the page drawing order.
- Audio warnings support a per-source threshold and an optional activity output. Round gauges, tables and additional physical control styles expand cockpit layouts.

## Downloads

[Game ZIP](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.4/Cockpit-Excelence-0.4.4.zip) · [Complete source ZIP with SDK](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.4/Cockpit-Excelence-0.4.4-Source.zip)

Open the game ZIP in Flyout Mod Installer and select **Install / Update**. The [installation guide](INSTALLATION.md) also covers manual installation. SHA-256 hashes are in the [release notes](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/tag/v0.4.4).
