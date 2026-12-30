# Cockpit Excelence 0.4.5

- **Modular install.** Choose the helper, eight functional modules and ten aircraft packs in Flyout Mod Manager 2.1. All 73 parts keep their existing identifiers.
- **Instruments.** Add an HSI, a digital attitude indicator, a landing gear display, a checklist, a trend graph, a dual needle, a scale tape, ECAM and EICAS. Round dials gain smoothing and two additional styles.
- **Warning panels.** Choose between recessed cassettes, illuminated lenses and smoked glass. Reorder lamps with their complete trigger rules and colors.
- **Physical controls.** Arc lever markings track the selected travel and detents. Sliders and arc levers offer safety stops and mechanical pointers. Choose pilot seats, stick mounts, throttle layouts, offsets and mirrored controls.
- **Aircraft systems.** Select tanks on a top-down diagram, read hydraulic pressure and use supported NextSpawn autopilot modes. Updated RWR, CRT and cockpit models retain their part bindings.
- **Performance.** Schedule due displays in one pass and share warning samples between change detection and painting. The configured display rate and paint budget still apply.

See [Installation](INSTALLATION.md) for the one-time migration from 0.4.4.

# Cockpit Excelence 0.4.4

- **GPU Render** in Settings enables GPU drawing on supported flight displays for the current session.
- **Clean up unused pages** lists orphaned pages for the current aircraft and removes them in one undoable edit. Switches and warning panels can share a page while retaining per-part settings.
- Plugins can expose MFD buttons and per-aircraft settings. Camera widgets follow the page drawing order.
- Audio warnings support a per-source threshold and an optional activity output. Round gauges, tables and additional physical control styles expand cockpit layouts.

# Cockpit Excelence 0.4.3

- Automatic live editor-part registration and cockpit-layout saving/pre-launch
  flush. New HUDs default to10degrees; saved FoV/layouts/bindings remain.
- Own EO BW/NV filters, gain/contrast and command zoom for MFD/buttons/knobs/
  sliders. Cameras/FLIR/filter/native GPS movement remain WIP.
- Revised slider, arc lever with crossbar/ball/disc and approved smooth closed
  trim wheel. Optional mirrored indicator/crank, green from/to in output values.
- Separate scale/number and pointer/rim colors; optional bottom numeric value.
- Reuse subpixel/rounded control imagery, share owned identical material slots
  within each control and compute rotation once per pose. Functional precision
  retained; no measured game FPS improvement claimed.
- Reload reads the primary sidecar explicitly; failed reads keep open edits.
  Loaded layouts override stale native appearance metadata; selection retained.
- Bilingual in-game help/wiki updated. Public diagnostic/comparison UI hidden.
- Only gamefiles and complete Source ZIP assets; SDK/examples inside Source,
  SHA-256 only in release text. GPL-3.0 and OpenAI ChatGPT/Codex credit explicit.
-11793controlled checks/17suites,215compiled contracts,911native refs/14normal
  hooks,9445proxy paths,222control-model and586UFC checks pass. Native GPU/FPS
  and physical integration remain separate in-game acceptance.

# Cockpit Excelence 0.4.2

- Public Display API v1 and External mod content widgets. Separate SDK ZIP with three simple providers, independent consumer check, build template and optional loader-demo source. Registry, drawing/RGBA layers, fit modes, lifetime/error handling, budgets and demand hints documented in the expanded wiki.
- Native stock rocket/electric machinery and gearbox signals, optional compatible Airframe machinery bridge, gear/clutch control and physical H-pattern/ratchet shifters with configurable native slot maps/interlocks.
- Refined true gated H plate, connected ratchet lever/grip, page/gate/label colors, optional reverse gate and separate freely placed LED gear indication. H lever travels through the middle cross-channel.
- Per-UFC decimal-degree or degree/minute input/display, implied decimal positions and hemisphere keys. Complete JF17 coordinate side keys, round F16 ENT/0/CLR, centred F22/Rafale multiline legends, half-height Rafale/F22/JF17 keys and Gripen dot legend. Custom mappings retained.
- Additional optical-pod direction/lock and one-shot GPS target commands preserve stock pathways; cameras/FLIR/native GPS positioning remain explicitly WIP.
- Public UI hides internal comparison/diagnostic controls. Technical part/DLL IDs and layout paths remain stable. Update DLL and Parts together; retain saves.
- Expanded wiki covers SDK setup/examples, coordinate walkthroughs, gearbox/shifter setup and current source groups. Existing resolution/refresh and HUD FoV guides retained. Bilingual in-game/exported help included; source and SDK are separate downloads.
- 8184controlled checks,586model/layout checks,154compiled contracts,894native references/13existing hooks and9151proxy paths pass on inspected0.2504metadata. No measured FPS gain claimed. GPL-3.0; created with OpenAI ChatGPT / Codex assistance.

# Cockpit Excelence 0.4.1

- Renamed the public mod while preserving FlyoutMFD.dll, native part keys/folders, page format and saved-data paths. Assembly version 0.4.1.6 follows internal.5.
- Removed internal diagnostic panels/comparison controls from the public UI; detailed diagnostics and native timing sampling default off.
- Added native AP targets for heading, altitude, IAS, TAS, Mach, active speed and speed reference. LED/drum sources, MFD actions and physical controls use them. Speed-reference changes use native conversion and preserve engagement/other holds.
- Physical knobs show target bounds in the mod’s units. Active-speed knobs have a separate Mach range; LED/drum Mach decimals adapt without changing saved whole-speed formatting.
- The physical counter now retains the same native, paintable housing used in the hangar. Real default digit cylinders and attached screws match the live mechanical counter. Static wheels are replaced by owned moving wheels in flight.
- Made UFC/MFD screen surrounds flatter and flush with each case; mini LED surround is flush. Kept control faces, apertures, UVs, sunshades and native part identities.
- New part configurations hide screws; explicit saved visibility is preserved. Brighter 400px previews render the actual models with screws hidden.
- Pitch-ladder exclusions now follow Mach, g, vertical speed, AP, radar range and configurable weapon/mode/status readouts, in addition to compass, speed/altitude and tapes.
- Retained internal.5 corrections: demand-based axis reads/shared caches, simple panel reuse, modular stores/hardpoints, external native-wing capture fallback, hidden control and HUD-FOV persistence, independent tape spacing and radar-altitude factor.
- Updated shared German/English help and external installation instructions. Cameras remain WIP. No measured in-game/FPS improvement is claimed.
