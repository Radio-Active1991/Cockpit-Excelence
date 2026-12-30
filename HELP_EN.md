# Cockpit Excelence 0.4.5 — Help

## Installation and update

Cockpit Excelence 0.4.5 for Flyout on Windows x64. Close Flyout. For an older single-component installation such as 0.4.4 managed by Mod Manager 2.1, install Helper-Migration followed immediately by Manager-2.1. New users only need Manager-2.1. For manual installs merge 1-Game into the game directory and 2-LocalLow into %USERPROFILE%/AppData/LocalLow/Stonext Games/Flyout. Enable the required model packs before loading the craft.

## Contents

- Getting started
- Cockpit · seat and controls
- Jammer, data table and pushbuttons
- Rotary pointer & round display
- Round gauge smoothing
- Gauge origin, warning colours and circular scales
- Engine switches, guards and mushroom button
- Slider, arc lever & handwheel
- Pages & editor
- Data & units
- Colors & fonts
- Modules & instruments
- Buttons & axes
- HUD & horizon
- Reflector and gyro sights
- HUD modes & weapons
- Ballistic files and CCIP
- Radar & locks
- Datalink & RWR
- Cameras (WIP), optical pod and jammer
- Tank groups, drop tanks & jettison
- Stores & outlines
- Navigation & UFC
- Warnings & PULL UP
- Switches & knobs
- Mini LED display
- Editor settings
- Saving & updates
- Performance and memory
- Troubleshooting
- Aircraft sets & F-35 panorama
- Exporting & importing pages
- Scrolling lists
- Warning tones & speakers
- Number drums, slider & knurled knob

## Getting started

Cockpit Excelence adds configurable cockpit displays and controls to Flyout. This mod is developed with support from ChatGPT/Codex (OpenAI), including programming, models and documentation. Ideas, references and in-game feedback come from apfel.

1. Place a part from CE in the hangar and select it. If the CE tab is unavailable, look under Interior. The mounting screws stay round when resizing one axis.

Mini LED and odometer values support up to 256 px under Typography. Fit to width may reduce the size. Mechanical wheels keep the print inside each digit cell. The library contains 73 parts: MFDs, HUDs, UFCs/UFCD, radar and RWR housings, warning panels, switches, rotary knobs and a mini LED display.
2. Open the editor with the left-side launch button or the part's stock menu. The default shortcut is Ctrl+F8; change it under Settings.
3. Select the part under Displays, then edit its page and widgets under Pages. The preview shows data and symbols; without flight data it uses preview values.
4. Save the cockpit layout with Save. Also save the aircraft in Flyout, especially after changing parts, physical size or axes.

Housings take inspiration from the F/A-18, Gripen, Eurofighter, Tornado, MiG-29/Su-30 and an early F-16A, alongside generic designs, CRT radars and several RWR modules. These are Flyout-adapted models and configurable instruments. A marking on a housing does not imply simulation of every system in the original aircraft.

New in 0.4.0: Rafale, F-22, F-35 and JF-17 styles, independent F-35 display halves, page transfer, scrolling lists, advanced HUD readouts, warning tones, stall warning, mechanical number drums, slider and knurled potentiometer. Part selection now shows previews of the actual models. Cockpit Excelence remains a cockpit mod; wing, flap and other airframe changes are outside its scope.

New in 0.4.1: the public name is Cockpit Excelence. Technical part, DLL and storage paths stay unchanged for compatibility. Flatter UFC/MFD surrounds, brighter model previews, a paintable mechanical counter housing, autopilot targets and additional HUD exclusions extend the existing features. Internal comparison switches and diagnostic panels are absent from the public interface.

Internal test version 0.4.2 adds an External mod content widget for registered RGBA images and bounded drawing commands from other mods. New stock FLIR and GPS-target actions write only on explicit activation. These additions are absent from public 0.4.1. Cameras, native target movement and GPS positioning require in-game verification.

## Cockpit · seat and controls

Use Ctrl+F8 → Cockpit to choose a set or mix any seat, stick and throttle. Invisible hides the selected grip and shaft. The throttle console stays visible and the controls keep working. Complete set → Original restores the Flyout models and both hand positions. The fingers stay open. Adjust each hand in centimetres and degrees. Positive offsets move it right, up or forward. Changing a grip resets its hand adjustment. Choosing a set resets both. Save stores your choices with this aircraft. Save as default keeps stock models for new aircraft. The Eurofighter has twin levers that move together. Grip switches are visual details. Saved aircraft keep their existing Modern and Classic parts. The leather seat is listed under Airliner.

For the F-16, F/A-18 and Eurofighter, choose Centre stick or Sidestick in Cockpit → Mount. By default the F-16 uses a sidestick and the other two use a centre stick. The sidestick base and boot stay fixed. Swap sides and mirror puts the throttle on the right and the stick in the left hand. A centre stick stays in the middle. Hand adjustments follow the grips. Left and right reverser assignments still refer to the pilot’s left and right. Roll turns the yoke up to 75° left or right. Pitch moves the column fore and aft by up to 10°. In flight the custom throttles rotate about fixed hinges. The hangar shows the centre position. The original Flyout model keeps its own motion. In Cockpit → Throttle unit, move the housing, levers and the corresponding hand together. Positive X moves right, Y up and Z forward. Each axis allows ±100 cm of travel in 0.25 cm steps and ±180° of local rotation in 1° steps. Save the settings for this aircraft. Sidestick mounting shows the same six fields for the stick. They move the base, pivot, grip and hand together. Fine-tune the hand separately. Centre mounting ignores the sidestick offsets. Changing models preserves both placements. Reset clears only the six offsets in its row. Complete set → Original clears both placements and mirroring. The main levers share Flyout’s throttle input. The Spitfire propeller lever and the Bf 109 auxiliary lever each accept a freely chosen axis. On the airliner, Follow left links the reversers. Select a second axis on the right for independent reverse thrust. Each axis can be inverted. Assignments start empty and survive style changes.

In Cockpit below the hand adjustments, select a writable axis or use + in the hangar to create a slider from 0 to 1. Connect the axis to the appropriate aircraft function, such as reverse thrust. Save both the cockpit layout and the aircraft. In flight, hold your cockpit modifier (Alt by default) and drag the grip with the left button or scroll the wheel. A short click toggles a switch or reverser. External input moves the levers too.

The Bf 109 offers both KG 12 A and KG 13 B under Stick. Grip buttons and ejection handles are visual details. Camera and collision stay unchanged. These models are inspired by real cockpits and require the stock cockpit.

## Jammer, data table and pushbuttons

Add Jammer or Data table in the page editor. Show the first 1–8 channels. CH−/+ selects a channel; LO−/+ and HI−/+ adjust each end in MHz. Each channel allows up to 1500 MHz of span; the opposite end stays put. Hiding a channel does not switch it off. To bind a knob, select the jammer and CH low/high (MHz) under Aircraft system output. Buttons can set, increase or decrease an endpoint using System control. For a table, select a row and column, then enter text or choose a source, divisor and decimals. Select a pushbutton keycap under Appearance.

## Rotary pointer & round display

On the Control tab, enable the rotary scale. Font size and radius are independent; 100% preserves the previous appearance. Toggle individual ticks starting at position 0 without hiding their labels. Place a Small Round Instrument Display for a classic airspeed dial. Select its round widget in the page editor to change its source, range and colors. Display divisor scales the readout and tick labels. At ×100, an altitude of 10,000 ft reads 100.

## Round gauge smoothing

Under Pages select a round gauge or dual needle widget. In Content, turn on Enable smoothing and choose the smoothing mode.

Exponential reduces jitter. Smoothing time ranges from 50 to 2000 ms. At 250 ms the display covers about 63% of a step in a quarter of a second. Older profiles keep this response.

Linear limits motion to a percentage of the full scale per simulation second. A flap command on a 0 to 4 scale at 60%/s takes 1.67 s for full travel and 0.42 s per step in either direction. Leave smoothing off when the data source already follows actual flap movement.

Numbers and pointers move together. Colour thresholds and controls still use live values. Smoothing is off by default.

## Gauge origin, warning colours and circular scales

Select a bar or round gauge in the page editor. Bars, arcs and segments can fill in either direction from an optional origin. Enable each of three colour ranges separately and set its limits. The highest numbered matching range takes priority. Needle gauges offer a width and a triangular pointer. Full circle spans 1–100,000 turns across the measuring range. Choose a rotating scale to keep the pointer fixed at 12, 3, 6 or 9 o’clock. Scale labels are upright as they reach the pointer. All dial styles support minor ticks between major marks. Set the count to 0 to hide them.

## Engine switches, guards and mushroom button

Under Aircraft system output, choose the engine and function. With separate outputs on a three-position switch, select an axis or engine function for each end. Center sends both inactive values. A three-position rocker shows AUTO in the middle for OFF|AUTO|ON. Use OFF||ON to leave it blank. For starter control choose spring return to center. Part appearance offers side rails, a hinged cover, a flat paddle and a plate or tip LED. The plate LED needs a visible label plate. In flight use the configured click modifier and left-click to open a closed cover, then click again to operate the switch. Modifier + right-click opens or closes the cover. A closed cover blocks switch operation. The separate mushroom pushbutton is momentary by default. Arc lever appearance includes both travel limits and length from pivot to grip center in cm.

## Slider, arc lever & handwheel

For landing gear, bind the arc lever output to the Landing gear standard axis. This includes RaycastLG. Slider Control, Arc Lever and Trim Handwheel are cockpit/Interior parts. Displays > PART APPEARANCE and the stock menu provide case, grip/wheel, plate, scale/pointer and track colors. Enable Housing override for a custom case color; otherwise native Flyout paint remains authoritative. Screws default off.

Use Alt+left-click and drag to move the arc lever. Set its travel limits under Appearance within −55° to +55°. Control → Show scale follows this travel. Enable Slider detents and set Slider detent count. Four steps mark positions 0 through 4. Position 0 stays at the lower end even with reversed output. Closely spaced detents keep every tick and skip crowded numbers. Continuous travel has an unnumbered scale. Under Appearance → Grip the slider offers Thumb grip and Round head. The arc lever offers crossbar, ball, disc, flap airfoil, landing gear wheel with a plain rim or spoiler.

In Control, choose a safety stop for one or both directions. Set the boundary between two detents or enter a percentage for continuous travel. Detent zero is at the left or bottom. Alt + right-click on the control retracts the red bolt. Begin dragging within four seconds or right-click while dragging. The bolt locks on release. Substitute your configured cockpit modifier for Alt. External inputs and spring return remain independent.

In Control → Mechanical pointer, choose Simulated travel for a yellow follower with adjustable full-scale speed. At 60%/s it takes 1.67 s for full travel. Choose Data source for measured feedback. Set the measured values at the two output endpoints. Use 0 and 37 for a 0–37° sensor that reports degrees. Reverse also reverses the pointer. The editor previews the pointer at mid travel. Missing data or equal calibration values hide the pointer in flight. Both features default to off.

There is no lower LEVER/numeric display. Minimum/Maximum, Reverse, detents and spring return retain the existing slider-output behavior.

Trim Handwheel is a sideways closed wheel without spokes with a rim marker and optional crank. Internal.5 adopts the approved design: closed wheel and indicator sides, smoother curves, a marker on the outer tread, and an extended rounded grip reaching the metal collar. Indicator diameter is halved and its sweep is65degrees. The live indicator lies directly on its curved bow. Show handwheel curved indicator and bow hides the indicator, bow and supports together. Show handwheel crank handle independently hides the crank. Use Alt+drag or the mouse wheel; scale, rotation limits, steps and sensitivity remain configurable.

Mirror handwheel for opposite cockpit side reflects the full assembly for the other side of the cockpit while keeping indicator text readable. It does not reverse the output axis or range; use Reverse for an intentional output reversal. The side option is stored per handwheel and survives save/load.

Green band from and Green band to set the marked interval in the configured output values. Example: minimum -1, maximum +1, green from -0.2 to +0.2. Physical outputs use the displayed units. Endpoints are sorted for display and clipped to the output range; a completely non-overlapping interval is hidden. Reset green band to middle 20% restores the middle fifth of the current output range. Band color remains independent.

All three parts drive existing standard/custom axes or Aircraft system output, such as trim, autopilot targets or EO camera zoom. Configure the source/range first and create a missing custom axis in the hangar if needed. Displaying the indicator alone sends no extra continuous commands. Ordinary value changes reuse the curved display mesh. Native rendering/interaction still need in-game acceptance; cameras/FLIR remain WIP.

## Pages & editor

Under Pages or Settings, Clean up unused pages lists removal candidates for this aircraft. Use Undo to restore removed pages.

Each aircraft stores its own pages. Save as default creates a template for new aircraft. When Flyout renumbers parts, saved data sources and switch outputs follow the selected part, including both outputs of a three-position switch. In Appearance, individual switches and rotary controls can backlight their markings. In Settings → Performance, Light cockpit from display colors controls the light cast by the screen surface. At 100 percent the spill matches the previous 300 percent setting. Saved strengths are converted automatically. A darker image casts less light on the bezel and nearby instruments. Use the HUD dimmer to boost symbol brightness in daylight.

In Add widget, choose a category and then a widget. Under Pages, select a widget to see Content, Typography, Colors and Layout. The search above its settings finds fields across all four groups. Use the arrows or Enter to move between matches. The Displays tab groups part setup, page permissions, display settings and available controls. The key and knob selectors follow the visible controls on the selected part.

Switches, pushbuttons, knobs, levers and shifters open on the Control tab. Use Appearance to adjust the housing and handle. On displays, choose Show page permissions to edit the allowed pages. The left selection chooses the display. The page selector above the preview chooses the page being edited. Click a widget to open its options on the right. Drag widgets to move them; drag their bottom-right corner to resize them.

Content types include horizon/PFD, HUD, numbers, bars, round gauges, text, radar, RWR/MAW, engines, fuel, stores/ammunition, fuel range/endurance estimates, warnings, UFC, navigation, drawings, stores diagrams, selected weapon and single-value 7/14-segment displays. Some parts use a fixed dedicated page.

Pages offers grid snap off, 1%, 2.5%, 5% or 10%, including contour points. Test mode lets preview buttons and knobs run their assigned actions. During flight, these may issue real aircraft commands.

Undo/Redo covers cockpit-editor layout edits; it does not reverse aircraft commands already executed. Save stores the current layout. Save as default creates a template for new layouts. Reload discards unsaved layout changes after confirmation. Reset layout and Reset this part restore the complete layout or selected instrument.

Displays contains allowed/blocked pages, fixed pages, brightness, radar scale, hardware and knob bindings. Appearance contains display colors and title/button fonts. Housing options are under Displays → PART APPEARANCE. Settings contains global editor preferences.

## Data & units

Under Source group select Flight, then Hydraulic pressure. The reading matches the stock aircraft hydraulic gauge in flight. The initial 0 to 100 PSI scale is adjustable. Missing data shows as ---. Individual pump power remains under engine data.

Display unit offers Pa, kPa, bar and PSI for pressure, and K, °C and °F for temperature. The choice applies to the individual widget, row or table cell. Numeric, bar, round and other widgets can use individual engines, tanks, magazines, systems and axes. Select the specific component and measurement in the source picker. Custom names help distinguish similar components.

Examples include IAS/TAS/ground speed, Mach, altitude, radar height, vertical speed, heading, pitch/bank, g, angle of attack, RPM, temperature, thrust, consumption, fuel, ammunition, navigation and warning states. Availability depends on the aircraft and the data Flyout exposes.

Choose metric or imperial units in the top toolbar. Metric speeds can additionally use m/s or km/h. Switching units retains physical scale limits. Decimal places, range, title, units, label size and presentation depend on the widget.

Fuel reserve/endurance estimates use current consumption and movement; they do not guarantee a later flight distance. Missing data may display as ---, which differs from a measured zero. A preview without valid flight data does not verify a working sensor connection.

External mod content: the producing mod registers a stable ID such as my-mod/status. Select it or enter its key in the widget; configure Contain/Stretch/Cover and the stale timeout. 0 retains the last frame indefinitely. Missing, waiting and stale sources report recoverable status states. Normal MFD/UFC raster scheduling, power and freezing apply. External images are not projected onto a collimated HUD. The v1 API uses the existing CPU raster to GPU texture path, not a new GPU renderer. Modder documentation and a sample are in the separate source package.

Internal0.4.2 adds stock electric motors, standalone stock rocket motors and Airframe Excelence rocket, bleed-air and hydraulic drives. They also appear in the engine list; enable the desired columns. Individual sources work on numeric, LED, mechanical counter, gauge and warning widgets. Gearboxes expose native zero-based gear index, total ratio, input/output RPM, clutch command and actual engagement. A native index is not an inferred human gear number. Missing/invalid readings remain unavailable rather than becoming zero. Airframe is optional and accessed through its already loaded public API.

## Colors & fonts

Depending on the widget, edit colors, font size, labels, units, background, borders and scales separately. Auto fit adjusts supported text to the available space. Drawing widgets provide basic shapes, lines and custom outlines.

Built-in fonts include Pixel, Condensed, Bold, seven-segment and fourteen-segment. The fourteen-segment lettering was created for this mod and is also available for HUD and hardware text.

Use loaded game font / Use in-game font selects an available loaded Unity font for supported elements. TMP entries are hidden from this picker. An enabled game font overrides the built-in font choice; disable it to use segment lettering.

Appearance (controls) or Displays → PART APPEARANCE (displays) offers part-dependent screw visibility, housing color, switch/knob heads, label plates, plastic, engraving and material settings. Change physical size and placement with Flyout's hangar tools. Existing housings retain their modeled key positions.

New part configurations hide mounting screws by default. Explicitly saved visibility choices are preserved. Paint the mechanical counter’s native housing in the hangar like the rest of the part; its optional cockpit-editor housing color override takes precedence. Its screws sit against the case. UFC/MFD and mini LED screen surrounds are flat against the housing. Sunshades and controls retain their individual shapes.

Shifter panel/page, gate markings and slot labels have separate colors. The three colors are available in the shifter options on the Control tab and under Appearance. The panel now uses the normal saved page background; color changes also invalidate an unchanged cached image. Housing color and screw visibility stay separate under PART APPEARANCE. Existing saved page colors are honored rather than replaced by new model defaults.

## Modules & instruments

Enable Instruments under Displays in Mod Manager. In Pages look for Flight instruments and Advanced instruments. Use Colors for HSI and both pointers. For Dual needle, use Content to hide the numbers below the dial and choose each pointer shape and width. In Content, Mirror tape swaps the scale and value box left to right or top to bottom on horizontal tapes. Reverse dial controls travel separately. Trend records up to five minutes while visible. Tap any of twelve checklist rows or bind Checklist next. RESET clears the ticks. Landing gear detects RaycastLG and LandingGear. DN is down, MOV intermediate and UP retracted. Manual inputs use 0 for DN and 1 for UP. THR shows the current throttle per engine. TT4 shows the live station 4 temperature in kelvin. ECAM and EICAS include engine, fuel and system views plus round dial styles. Dashes indicate missing data.

## Buttons & axes

Cockpit defaults: Alt+left click for buttons; Alt+drag or scroll over a knob for rotary control. Change or remove the modifier under Settings. The left mouse button itself stays the same.

Bezel buttons, widget buttons, UFC keys and knobs can run actions: direct/next/previous page, power, brightness, contrast, radar scale/mode/filter, RWR style, HUD mode, UFC input, navigation, autopilot, warning acknowledgement and supported engine/system/axis commands. Select another target display when needed.

Bind existing Flyout axes under Inputs. Trigger fires once when crossing its threshold; release the axis before triggering again. Other modes continuously control page, brightness, radar scale or display power. Match the input range and negative direction to the axis.

For an external HUD power switch, bind its axis to the HUD using Display power. For a dimmer, choose Brightness: a usual 0…1 input maps to 0…2 brightness; zero is dark. Normal axis and system commands operate during flight rather than changing the hangar preview aircraft.

Native system outputs include battery and fuel dump; choose available engine/axis controls for the selected target. Landing gear axis: 0 = extended, 1 = retracted. Lights reads and switches the stock light input (0 off, 1 on). Select std:Lights for a cockpit switch or an input binding. Not every readable axis is writable.

For shared page navigation, select a bezel button in the preview and enable Show this bezel button on every page. Its label and action then apply to every existing and newly added page on that MFD. A link to a new destination page only needs to be assigned once. Disabling sharing restores the previous per-page bindings. Fixed housing labels already use common buttons.

New actions: WeaponSelect accepts select:WeaponName, next, previous or none and uses Flyout weapon selection; cycling skips empty systems. SystemControl can switch stock smoke pods on, off or toggle them. Individually mounted modular rocket motors can be ignited. A motor belonging to a missile is excluded in the picker and checked again at ignition. Hardpoint mounting does not bypass this restriction. A fired motor cannot be reset by this action; zero/off commands do not ignite it. Stock actions are available in flight.

System control → Gearboxes offers native gear index and manual clutch commands. Set chooses an index; Increase/Decrease follows native entry order. One activation writes the index/total-ratio pair once, matching stock keyboard behavior. Invalid slots are never guessed. Clutch command is0% open /100% engaged, internally inverted to the stock0-engaged /1-open input. Assigned stock clutch axes are preserved; use the connected axis instead. Actual clutch engagement is a separate reading and may be zero in neutral despite an engaged clutch command. Sliders, knobs and switches can select the same available gearbox controls. Airframe CVT gear indices remain read-only.

## HUD & horizon

On the HUD Glass Only part, set the vertical field of view separately for each glass. HUD colors apply in flight without opening the editor. Physical optical geometry still needs a current palette texture, refreshed on first flight paint, color changes and transitions from editor rendering. Unchanged colors reuse the upload. Pitch-ladder lines and labels stop behind the compass region without covering the outside view. Compass number, tick and pointer spacing follows text size; large fonts use a sparser set of numeric labels. Palette sampling also supports narrow HUD textures.

Horizon and HUD widgets provide attitude, heading, speed/altitude and optional flight path markers, target-lock cues and warnings. Styles take inspiration from the Hornet, Gripen, Eurofighter, Tornado, MiG-29/Su-30 and F-16A. Adapt their symbols and arrangement to your cockpit.

HUD Glass Only is a single combiner pane for custom-built supports. Other HUDs include a housing and controls. Mounting rotations of 0°, 90°, 180° and 270° support wall/ceiling layouts. Set the remaining position, tilt and physical size in the hangar.

New HUDs default to 10° vertical FoV. Existing saved fields of view are retained. FoV, lettering size, symbol size, stroke thickness and color affect readability. Optical HUD symbols use continuous geometry. Glass tint/opacity are independent from symbol dimming.

Show built-in HUD knobs hides the built-in controls and their click areas. Bind external controls through axes; see Buttons & axes. Configure the attitude style and desired readouts in the widget; the Hornet HUD does not require an additional AOA indexer.

The preview shows placement but does not replace a check from the actual pilot viewpoint. For clipping or tiny symbols, check FoV, physical size, eye position, widget area and symbol scale together.

HUD value options divide speed and altitude independently by 1, 10, 100 or 1000. With factor 10 and truncation, 555 ft reads 55 and the unit identifies X10 ft. Configure decimal places and truncation/rounding. Telemetry and warning thresholds retain their real units. The attitude ladder is interrupted behind compass, speed and altitude readouts, including frames and unit labels; native glyph heights and overhangs are considered.

Automatic radar altitude can appear below a threshold in metres as an additional R line or replace normal altitude. Hysteresis prevents threshold flicker. Invalid radar height hides the additional line or restores normal altitude. Speed, altitude and vertical speed each offer an optional side tape with position, side, height, span, tick interval, independent number factor and decimal places. Altitude tapes use ASL, radar or automatic selection. Tapes do not alter flight data.

In 0.4.1: Radar altitude multiplier scales radar height independently from normal altitude: X1, X10, X100 or X1000. For example,555ft becomes55 with the X10 FT label. Inherit preserves the previous altitude factor in older layouts. The explicit radar factor applies to the extra readout, replaced altitude number and altitude tape in radar mode. Each tape has Additional outward spacing (% HUD width), independent of the large numbers;0 preserves its previous position. Tapes moved beyond the physical HUD glass remain clipped. Pitch-ladder exclusions follow the displaced tapes. HUD vertical scale (deg) retains the selected field of view; an explicit12° is no longer automatically migrated to40°. Glass tilt remains separate.

The pitch ladder is also excluded behind Mach (M), g (G), vertical speed, AP values, radar range and configured mode/weapon/status text. Exclusions follow actual text size, position and visibility. The ladder is interrupted locally while the readouts remain visible.

From 0.4.3: Newly placed cockpit parts can be configured before native part IDs have been saved. Layout edits save automatically after a short editing pause, when closing the cockpit editor and immediately before launch. Folder changes carry session edits even after autosave. This does not save the native aircraft file: use Flyout’s regular Save to retain new aircraft parts and structural changes across sessions. If a layout write fails, edits remain pending and launch is held to protect them; check the error and retry.

## Reflector and gyro sights

The fixed Spitfire Mk II has two working collars. RANGE controls the range input and BASE controls the wingspan input. The fixed artwork varies its ring diameter and horizontal mark spacing. Hold your interaction modifier to scroll or drag a collar. Reassign them under Displays → Controls. The A6M Zero Type 98 has a fixed amber ring pattern. The knob below the brow pad controls the brightness. Under Displays → Controls, select a sight knob. Set the scale, intermediate marks and numbers for each knob individually. The 0, 5 and 10 labels mark relative dial positions. The library includes fixed reflector sights inspired by the Spitfire Mk II, F4U Mk 8, A-4E and UH-1 XM60, plus an additional Spitfire Mk II gyro sight. These are original simplified models based on visual references. The Reflex sight widget also works on other displays.

Choose Reticle pattern, then adjust color, diameter in milliradians, depression, stroke width and optical field of view. Display brightness controls intensity. A fixed mark requires neither a weapon nor a radar lock. Optional gun/rocket cues are enabled independently; enable the corresponding sight/ballistic function under HUD / Weapons as well.

Gyro or FixedAndGyro adds six moving diamonds. Set target wingspan and range, fit the target between the diamonds and track steadily. The optical marks are collimated like the other HUDs. The Spitfire gyro knobs control brightness, wingspan and range; external axes and ReflexControl actions are available too.

The gyro approximation uses aircraft angular rates, range and native or saved muzzle velocity. Optional manual velocity, gravity correction, damping and maximum deflection are configurable. Radar ranging is used only when explicitly enabled. Without valid speed/rate data, no computed gyro mark is shown. This is a lead estimate rather than a complete simulation of the original mechanical computer.

0.4.0 refines collars, padding, mounting brackets and housing details on all five models. Glass outline remains shared with the actual optical surface. Housing screws now remain fixed to the case instead of accidentally following combiner inclination. Models remain original simplified style adaptations; the gyro is a calculated approximation.

## HUD modes & weapons

Enable NAV / AA / AG HUD master modes enables configurable presentation modes. Each mode can control its ladder, targets, weapon cues, weapon text and mode label. AA uses air targets and valid lead cues; AG uses ground locks and calculated impact cues. The impact fall line requires a valid CCIP solution.

Mode input axis: 0 = NAV, 0.5 = AA, 1 = AG. Alternatively bind HudModeControl with NAV/AA/AG or Cycle. These modes control presentation; they do not select weapons or automatically change Flyout's radar mode.

Under HUD / Weapons, enable gun sight, rocket sight and ballistic estimate as needed. Choose the weapon/pod and ballistic mode: Auto, LockedTarget or GroundImpact. Use GroundImpact for ground impact cues. Displays require available data and a valid solution; calculated cues are estimates.

Under HUD symbology or in the Selected weapon widget, enable Show modular core lock / GPS status. An infrared core shows LOCK while the seeker has a target and NO LOCK when it has none. A coordinate core shows GPS SET or NO GPS for the aircraft designation. Deselecting the core or selecting an unsupported type clears the line. The option starts off for each widget.

The Selected weapon widget reads the current native weapon selection. Name, category and count can be shown separately. Filter categories or individual weapons, assign aliases and prefixes/suffixes, and choose SAFE text or hiding when nothing is selected. Filtered and empty-weapon behavior is configurable too. This widget does not change weapon selection.

Stock weapon GPS target writes the native coordinate designation once in internal0.4.2. It is a separate action, not automatically sent whenever the FLIR moves. Choose navigation/UFC or custom signed decimal-degree coordinates and terrain or ASL altitude. Invalid values, unavailable spherical conversion or a failed native inverse check leave the old target unchanged. Stock designation remains usable afterward. The command neither fires a weapon nor engages the autopilot.

## Ballistic files and CCIP

Enable persistent ballistic caching under HUD / Weapons. A readable JSON file is stored per weapon name, type and variant under UserData/FlyoutMFD/Ballistics in the game installation. Filenames also contain a short identity key so different calibers do not borrow each other's data.

Files store weapon parameters such as muzzle velocity, mass, area/drag coefficient and rocket thrust/burn duration. Aircraft velocity, gravity direction, wind and the current density needed by rocket calculations still come from the running flight. A file is not a prerecorded trajectory replayed under different flight conditions.

When Flyout has not supplied initial parameters, matching valid files can be used immediately. Complete new native values update the corresponding file. Changed records are flushed in batches within about 30 seconds or on exit; unchanged values do not cause repeated writes. Previous records receive a .bak backup.

Reload ballistic files rereads saved or edited files. Relearn installed weapons suppresses old fallback values until complete live data arrives, while keeping the existing files. Valid native values take precedence; automatic updating can be disabled. A completely unknown weapon without parameters or a file still needs an initial valid measurement. Damaged or mismatched files cannot fabricate a solution. The cache neither changes nor fires a weapon.

## Radar & locks

On the C-scope, an optional horizontal bar represents contact distance. Nearer contacts have wider bars. A radar widget needs native radar data from your aircraft. Views include B, C, horizontal/vertical L, horizontal/vertical fan, Doppler and PPI. Bind enabled views to buttons/knobs. Configure field of view, scale, labels, colors, track direction and target distance.

Multiple locks reported by the game are marked. Show target distance adds range beside the locked contact, independently of its direction arrow. In B/PPI/horizontal fan views, the small contact number is target altitude in thousands: metric 1.0 = 1000 m, imperial 1.0 = 1000 ft. It is not a target ID.

Displays → RNG +/- behavior offers doubling/halving, fixed increments or custom range presets. Labels use km or NM according to units. Separate presets with semicolons, for example 2.5; 5; 10. Either a decimal point or a decimal comma works. Press Enter or select Apply presets to commit the list. The widget's azimuth/elevation limits constrain its displayed angles.

Optional target filtering handles air, ground and unknown contacts separately. Doppler displays only contacts classified as airborne. RadarFilterControl can toggle the filter or air/ground visibility from a button. Filtering changes presentation, not native detection or locks.

Show native antenna steering / sweep reads the direction reported by the game. B uses a line, C an angular marker and PPI/fan views a ray. Tracking can hold the direction on a target. There is no invented sweep animation; unavailable steering data produces no line.

TEST: override native radar seeker angles is experimental. It sets native radar seeker search/lock half-angles in flight and restores original values when disabled, switching aircraft or entering the hangar. Flyout may overwrite those values internally. Widget display angles remain independent. In Pages → Radar widget → Content, enable PPI mode. Switch RWR bearings, autopilot heading and the active NAV destination on independently. Amber rim chevrons show RWR bearings. The dashed cyan line shows the commanded heading while heading hold is active. A pink diamond marks the GPS destination or airfield being followed. A double pink chevron points to an off-scale destination. The top of the scope is the nose. Overlays are also available in radar standby.

## Datalink & RWR

Show missile limits adds S/D bars in B/C views for available seeker and datalink limits. These are native parameters, not a calculated dynamic maximum launch range or a guaranteed engagement zone. Missing values remain marked ---.

Show datalink missiles displays available missile information. DL1 means one-way uplink; DL2 means two-way datalink. Missile positions are plotted only from available DL2 feedback: one-way links provide no aircraft-side position return. Optional lines connect reported missile positions to their targets.

A question mark marks a contact from the stock receiver list with no reported signal type. RWR/MAW needs the appropriate aircraft system. Widgets and dedicated housings offer round/classic displays, sectors, SPO-10, SPO-15 and western styles. Direction, warning/tracking state, relative signal strength and possible upper/lower cues depend on received data.

RWR does not provide actual range; positions on its rings are not distance measurements. Radar/missile warnings are distinct from radar target-lock symbols. Missing or failed sensor data produces a status instead of invented contacts.

## Cameras (WIP), optical pod and jammer

From 0.3.9.2, Settings > Performance must also globally enable cameras. This defaults to off for new and existing editor preferences. Global owned-camera caps apply in addition to widget values and bound both image dimensions. The new Mi8Screen path is described below and remains WIP.

WIP / experimental: the camera feature is still under development. Severe stuttering and a crash while adjusting it have been reported. Version 0.3.8 limits rendering work and avoids repeated camera creation; stability, imagery and actual FPS/RAM/VRAM effects still require in-game testing. Turn Camera enabled off if problems occur. A caught EO failure stops that feed; Restart camera permits another attempt.

A Camera widget shows imagery on an MFD. OpticalPod reads the optical/FLIR pod's native azimuth/elevation, following its slewing motion while aiming. Follow native pod gimbal controls this behavior. View direction comes from sensor angles, independently of the visible ball mesh's art-space orientation. Configure position, additional rotation, field of view and pan/zoom axes. AircraftPart uses a selected aircraft part as its mount. Native target acquisition and laser behavior remain under Flyout control; video does not create another sensor lock.

NativeFeed borrows an existing active game camera's render target without rendering an additional scene. The native camera must already be active and have a render target. IR appears only when that camera actually supplies an IR image. Added EO cameras do not calculate temperatures or simulate thermal imagery.

Own EO views use a reduced HDRP profile. Choose 128/256/512 pixels, capped at 512 on either dimension; new widgets default to 128 pixels at 8 Hz. Set 2–15 Hz and a 500–80000 m render distance. All added views share at most 15 extra scene frames per second, with only one EO camera rendering in a game frame. Multiple views can therefore update below their individual requested rate. Identical views share a GPU image; at most four EO resources are retained together.

Opening the editor freezes added EO images by default. Apply changes, close the editor and check the result. Live camera while editing explicitly enables imagery during adjustment and adds render load. Resizing is briefly debounced in that mode. FOV and pose changes reuse the same camera; hidden or unpowered pages release unused resources. No continuous CPU image readback is performed.

Data sources include native jammer switches, bands, power/supply parameters and pod lock, target range and sensor range. SystemControl actions, buttons and hardware outputs can switch the stock jammer and bands. Jammer effects and electrical requirements remain native. Fields labeled native raw values are not assigned invented engineering units.

From 0.3.8, EO cameras no longer require a spare Unity layer. This removes the blocking “No unused camera-visible layer” condition introduced in 0.3.7. MFD video remains on its display's native layer; added EO cameras skip its renderer-list phase to avoid sampling their own output. Transparent glass and particle effects are therefore also omitted from EO imagery. The normal cockpit camera and its layer mask are not modified.

Mi8Screen adds the preferred experimental borrowed-image path: configure a camera and screen in the Mi8 mod first, then select Mi8Screen and its existing image in the Camera widget. Minimum version is the installed user version 3.3.4-unstable; older releases are rejected. Newer releases are read only when their public screen API remains compatible. Cockpit Excelence only samples the existing texture. Mi8 owns camera selection, gimbal, FOV, resolution and IR processing; this widget does not control them. A missing image produces status text instead of enabling a foreign camera.

Exterior-view freezing copies the last borrowed image once into an owned snapshot capped at 512 pixels. Cockpit return releases only that copy. Global cameras off or Camera enabled off hides our image surface; Mi8 can continue rendering for other screens. Its camera is not disabled and its texture is not destroyed. The own EO path remains until the bridge passes an actual in-game trial. All camera features are explicitly WIP / experimental; controlled offline checks do not establish GPU output or in-game FPS.

Internal0.4.2: Stock FLIR command offers left/right/up/down angular steps, GPS aiming and lock on/off/toggle. Bind an MFD button or trigger; one activation sends one command. GPS uses shared navigation/UFC coordinates or custom signed decimal degrees, with terrain height or ASL altitude. An explicitly selected missing pod reports an error. Native gimbal limits and speed remain in effect. No stock inputs are disabled and no persistent camera axis is imposed. This is independent of the WIP video feed; a designation command does not guarantee a camera image. Native motion and coordinates remain WIP until tested in flight.

0.4.3: Owned EO/FLIR cameras offer Camera image filter (WIP): None, BlackAndWhite and NightVision. Night vision uses green luminance amplification, with exposure gain in EV and contrast controls; this is not a thermal sensor simulation. Processing uses color grading on the owned GPU camera, without extra CPU image readbacks or additional scene captures. Filters default off. Borrowed Mi8/stock images are unchanged. Cameras and filters remain WIP pending in-game visual acceptance. With a frozen editor preview, changes appear after closing the editor or enabling Live camera while editing.

Direct zoom: on MFD buttons select Aircraft system control, then the desired Page / camera under EO cameras and Field of view (deg). Decrease by 5 narrows the angle (zoom in); Increase by 5 widens it (zoom out); Set selects a fixed angle. Range is 5–100 degrees. Switches, pushbuttons, rotaries and sliders use Aircraft system output with that same camera source. Min/max and switch values select the desired field angles. Smaller degrees mean more zoom. Add a camera widget first so its control source exists. Leave Camera FOV axis empty for direct commands; existing external-axis control remains an alternative. Zoom values autosave with the layout.

Select a widget in the page editor and use Bring to front. Text and outlines can overlay live video. Enabling a widget background covers the video inside its rectangle.

## Tank groups, drop tanks & jettison

The separate Aircraft groups tab contains fuel-tank groups and hardpoint jettison groups. They apply to every display on this aircraft and are saved in its cockpit layout, independently of any individual MFD.

Open Aircraft groups → Tank groups → Tank map. Create or choose a group. Click a tank number to add or remove it. A green check marks each selected tank. The nose points up. Leader lines link numbers to tank positions, including stacked tanks. The list on the right edits the same group. Opening the map captures a separate, detailed outline. Linked wing and flap pairs are projected together. Use Capture outline to refresh the shape after editing the aircraft. Saved MFD outlines stay unchanged. Selection also works without an outline.

Airframe Excelence FS Editable Tank 16, 32 and 64 provide mass, capacity and fill percentage. Find AE Box Magazine under Drum magazines for usable rounds and capacity.

Fuel groups: create and name a group under Tank groups, then select individual tanks, for example several cells in the left wing. The Tank groups data-source category supplies mass (fuel mass), capacity (capacity as fuel mass), percent (fill level), count (present tanks) and missing (absent members). Fill level is total mass divided by total capacity, not an average of individual percentages. Value, Bar, Round and LED widgets can use these sources. The Fuel widget's Fuel list setting selects existing fuel systems, individual tanks, groups, or groups plus ungrouped tanks. Grouping does not alter pipes, pumps or fuel routing.

Absent or jettisoned tanks leave the sum and are reported as missing. Unknown measurements keep the corresponding total unknown; with no tanks present, mass is 0 and percentage is unknown. Groups retain stable internal source IDs when renamed. Deleting and recreating a group produces a new source. A tank may belong to several analysis groups if needed; those groups are evaluated independently.

Stock drop tanks appear in the Stores list and aircraft diagram as TANK, quantity 1 while installed. An empty fuel tank remains installed. Only after jettison does its station become empty and follow the existing empty-station visibility rules. Station aliases and the Stores widget's visual station grouping remain available.

Hardpoints: each stock hardpoint menu provides Jettison group number (0 = none). The same positive number, such as 2, forms a release group. 0 or an empty field clears the assignment. The global Hardpoint groups view edits all assignments together. Use whole group numbers from 1 to 9999. These release groups are separate from the purely visual station groups in the Stores widget.

For an MFD/menu/bezel button or input binding, choose the Jettison hardpoints action and select a group or individual hardpoint. Physical buttons and switches can choose the corresponding Hardpoints source under Aircraft system output. On, Toggle or Set above 0.5 requests release; Off and returning to 0 do nothing. Readback 1 means requested, including a pending stock delay. Repeated requests cannot release the same hardpoint again.

Commands run only in flight through the native hardpoint/Connector implementation. Flyout's configured release delay and force apply; the hardpoint and its attached parts separate. Nothing is released in the hangar. The native inventory refreshes periodically, so the display may briefly lag detachment.

Save the cockpit layout and also save the aircraft in Flyout after editing it. Assignments use part ID plus part definition. Deleted, replaced or renumbered parts may need reassignment; labels alone never rebind them. Remove missing entries in the global tab. Save as default excludes aircraft-specific tank and hardpoint assignments.

## Stores & outlines

Stores shows weapon/ammunition information. The stores diagram places stations on an aircraft outline. Auto fit adapts it to detected dimensions; station aliases, spacing and visibility are configurable.

Capture traces visible, readable airframe/wing meshes and excludes weapons. Unreadable meshes cannot be captured automatically. For these cases or a custom shape, manually edit Custom/Captured outline points: add, move or remove points and mirror left-to-right or right-to-left. The selected source half replaces the other; Undo restores the earlier outline.

Station label layout → StackedCharacters puts letters vertically. Adjust character spacing and the separate total gun-ammunition font size at the top right. Combine weapons into stations; matching group labels provide explicit grouping. Nearby identical weapons can optionally be grouped too.

Empty stations can remain visible, dim, show only labels/counts or disappear entirely. Unavailable ammunition stays --- rather than becoming a claimed zero. Drawing widgets additionally support custom lines, shapes and polygons.

Capture now spreads work across game frames and also reads deformable skinned wings. Weapons, drop tanks and cockpit helper geometry are excluded separately. An incomplete or unreadable result never replaces a usable previous outline. Wait for capture status to complete. Atomic native mesh reads and final contour extraction can still cause work spikes. Manual outlines and mirroring remain available.

Since 0.4.1 the weapon registry is refreshed periodically after loading. Modular missiles use native module ownership and this aircraft's registry, including separate transform roots. Empty native hardpoints appear as empty stations; a detected payload replaces the overlapping empty hardpoint. One broken weapon entry does not suppress following stations.

Capture airframe also follows native ProcWing2 graphics outside the Part tree. If baked wing meshes are unreadable, available native leading/trailing corners provide a simplified wing footprint. Unknown unreadable geometry or substantial disconnected contour pieces still report an incomplete capture and preserve the previous outline. After updating, run Capture airframe again, check the completion status and save the layout. Span, length and outline center are saved together. Unreadable bounds fully inside the measured silhouette are harmless. If missing geometry might change the outside edge, review the partial outline and explicitly apply it or keep the old one. Disconnected or empty results are not offered.

## Navigation & UFC

NextSpawn / Drone Core is detected automatically. The cockpit reads the active hold targets. Use apSpeed for the selected speed reference. Enter a positive speed, set heading and altitude on the UFC as needed, then engage AP. End an active Drone Core mission in NextSpawn first. Knobs and NAV update the live session without saving the NextSpawn profile at every step.

Navigation displays destination, status, coordinates, bearing, distance, ETA and autopilot values. Configure row order/visibility, custom data rows, spacing and coordinate precision in the widget.

Under Navigation, select an airfield from the local Areas.txt or enter GPS latitude/longitude. Filter the list; hidden airfields are skipped by selection controls. Follow starts destination tracking and Stop ends it. Wind correction and arrival distance are configurable. Coordinate decoding normally uses Auto; manual formats support differing data sources.

Set and apply heading, altitude and IAS autopilot targets in the Navigation tab; engagement is separate. This calculation is not a flight controller guaranteed to stabilize every custom aircraft under all conditions. A suitable aircraft and valid native data remain necessary.

UFCs edit configured fields such as heading/altitude/IAS, GPS and axes. Enter digits, sign/decimal point as needed, then ENT to commit; CLR/BACK correct the input. Configure limits and steps in the UFC widget. Key/knob actions can target another display.

The new F/A-18C UFC and F/A-18F UFCD can hide only the extra HUD control module while retaining their permanent function row. Generic UFC Style 1 and Generic UFC Type 3 preserve earlier variants and IDs. COM/IFF/TACAN markings are model references, not a complete radio/avionics simulation.

Autopilot → Heading target, Altitude target, IAS target, TAS target, Mach target and Active speed target are available as sources and writable system targets. Active speed target follows the reference selected by the native autopilot. Speed reference reports 0 = IAS, 1 = TAS, 2 = Mach. These are mod-facing values; the native enum uses another order.

For MFD/button actions choose Autopilot control and select IAS, TAS, Mach, Next or Previous. This uses native target-speed conversion. It does not automatically engage the AP and preserves other targets and hold functions. Alternatively, drive Speed reference from a switch system output: Set to 0/1/2 or Toggle to cycle.

The UFC speed field edits the active IAS/TAS/Mach target. Mach input is dimensionless and +/- uses 0.01 increments. An explicitly committed UFC target retains its existing behavior for the associated hold function.

UFC coordinates from internal.4: select the UFC widget under Pages. Coordinate input / display format is independent per UFC: DD.DDDD (decimal degrees; 1–6 places, default4), or DD MM.MMM (degrees and minutes with three fractional minute digits). Latitude has two degree digits, longitude three. Changing format only rounds the readout; shared stored navigation coordinates are unchanged. It discards the unfinished draft.

F-16A, F/A-18C, F-22 and Rafale use the requested adapted ICP logic: choose LAT/LON, enter2/N or8/S for latitude,6/E or4/W for longitude, then all coordinate digits including leading zeros. Separators appear automatically. ENT applies; CLR restarts; BACK removes one character. In DMM, -24.67436° rounds to S24 40.462: LAT →8→2440462→ENT. With five DD decimal places: LAT →8→2467436→ENT. Direction keys have their hemisphere meaning only at the beginning of coordinate entry; elsewhere they remain ordinary digits. Keys show2/N,8/S,6/E,4/W. This unified mod interaction is not an exact real-avionics claim for every aircraft variant.

JF-17: the left arrow beside LAT/LON selects the field; press again or ENT to apply. Right N/S or E/W toggles the draft hemisphere. Numeric input initially inherits the current hemisphere and inserts separators automatically. Draft edits do not change the navigation target until confirmed. Existing customized bindings are preserved; only unused new side-key slots are filled. Generic/Gripen/F/A-18F bindings retain signed minus/point entry and also use the per-UFC format. Navigation and calculated targets continue to store signed decimal degrees.

Since 0.4.2: F-16 ENT, 0 and CLR are round as well. Rafale, F-22 and JF-17 UFC keys project half as far from the case, with matching print and hit planes. JF-17 coordinate side keys have complete sockets and caps. Multiline key labels are centred. The former Gripen UP key is labelled dot (.) and retains decimal entry. Custom assignments are retained.

## Warnings & PULL UP

Displays → Controls → Panel style offers A recessed cassettes, B illuminated lenses and C smoked glass for both panels. Hornet defaults to A and Soviet to B. The Flyout part menu also offers this style selector. Select a lamp by slot, row and column. Choose Move to for a destination or use the arrow buttons to shift one slot. Color and the entire rule move with the lamp. The other lamps retain their relative order. Undo is available. Save the layout.

Warnings widgets and caution panels use configurable sources, comparisons, thresholds/ranges, severity, colors, blinking and groups. Compare fixed limits, other measurements, differences or relative deviations. Missing-data behavior is configurable.

Master Warning/Master Caution can gather active warnings, latch until acknowledgement and report new warnings after acknowledgement. An output axis can drive a separate aircraft device. The mod does not include its own spoken PULL UP audio.

To enable PULL UP: HUD / Weapons → Enable terrain impact prediction, then add Show PULL UP cross on the horizon/HUD, + PULL UP warning in a Warnings widget or Add lamp → PULL UP in a Caution Panel. These outputs can enable prediction too. Save the layout afterwards.

Suggested first functional check: 10 s warning, 45 s lookahead, 15 m/s minimum speed, gear-down inhibition off. Leave native terrain sampling and radar-height/descent fallback enabled. The status explains the source/time or why prediction is unavailable.

Inhibit PULL UP with gear down suppresses warnings for extended gear: axis 0 = extended, 1 = retracted. Prediction uses current movement and terrain/height data; it does not calculate a complete recovery maneuver or guarantee obstacle clearance. impactTime is estimated time remaining and pullUpWarning is the warning state.

Enable the new stall warning under Audio / warnings. Configure angle-of-attack threshold, hysteresis, minimum IAS and optional ground clearance; absolute AoA also considers negative angles. STALL is available as a widget rule, lamp, master warning or aural source. This is a configurable AoA warning: it does not measure the wing actual stall boundary. Calibrate its threshold for the aircraft in game. Enabled warnings continue to be evaluated while exterior-view displays are frozen.

## Switches & knobs

Select hardware in the hangar. Its COCKPIT EXCELENCE stock menu exposes direct part settings and opens the complete cockpit editor when needed. Connect pushbuttons, switches, knobs and annunciators to axes/systems. Save newly created axes with the aircraft.

Pushbuttons support momentary or latching operation. Switches support two or three positions. Match rest position and output values to the axis. Three-position switches can latch down, center and up independently; a non-latching position returns to rest on release. Numeric positions mean 1 down, 2 center, 3 up.

Optional separate outputs: down activates A, up activates B, center makes both inactive. Set active/inactive values independently and use two different axis names. With this option off, the original single OFF/MID/ON output remains available.

Rotaries can be stepped or continuous, follow native Step-axis detents, reverse direction and spring back to a return position. Standalone minimum/maximum angles map the complete output span onto the chosen arc, including its scale. Default is -135°…+135°; equal bounds lock rotation.

Each MFD/UFC/HUD knob binding has optional Limit knob rotation with its own minimum/maximum. When enabled, the knob stops at its bounds and issues no further turn actions there; disabled retains free legacy rotation. Limits also apply in preview tests and persist in the layout. Angles are relative to model neutral; up to -3600°/+3600° is supported. The native Hornet NIGHT/OFF/DAY selector retains its fixed positions.

Lighting can follow output state, a separate source or blinking rules. Labels, sizes, colors, heads and base plates are configurable depending on the part.

Rotary controls can directly adjust heading, altitude and speed under Output → Autopilot. Edit minimum and maximum in the mod’s display units; storage remains metres and m/s. Mach is dimensionless. Active speed target additionally offers its own Mach minimum/maximum so, for example, 0–2 Mach spans a useful knob range. Changing the speed reference preserves the saved IAS/TAS range. The control follows the actual target value. Heading edits cancel active mod navigation; editing a target does not itself engage the AP.

H-Pattern Shifter and Ratchet Shifter are two new physical housings with moving three-dimensional levers. Under Displays choose the gearbox part and Map native ratios. Inspect N, R and1–8 forward slots: labels and zero-based native indices are independently editable; -1 disables a slot. Configure H-pattern reverse left/right and top/bottom plus lateral/fore-aft lever travel. With the configured click modifier, click a gate or hold left-click and drag across gates. This is discrete gate selection, not a physical manual-transmission simulation. Ratchet top + /bottom - shifts once per press and springs to centre on release; reverse is a separately enabled area, never selected automatically by downshifting. The optional open-clutch interlock checks both input command and actual engagement, so neutral cannot bypass it. The indication also follows stock gear changes. External-view freezing holds the lever. Hangar testing is preview-only and sends no native gear command.

Internal0.4.2 routes the H lever longitudinally into the centre cross-channel, then laterally across it, then longitudinally into the destination gate. Redirecting a shift during travel uses the same route. This is visual lever travel; it sends no additional neutral/gear commands. Revised original models add a shaped gaiter, metal lever and grip, or side mechanism cheeks, a transverse pivot and barrel ratchet grip. Part IDs, mappings, footprint and pivot remain unchanged.

From internal.4 the H part has an open metal gated plate instead of a covering gaiter. Plate openings and lever positions follow1–8gears and reverse left/right/top/bottom. Show reverse gate hides its legend, physical branch and click selection while retaining the saved native reverse mapping. Stock keyboard/other controls remain usable. H travel still follows the centre cross-channel. The ratchet grip and end cap overlap the metal stem; all moving pieces share one transform.

Both shifter plates no longer show the current gear. Reuse a separately placed Mini LED Value Display: choose Gearboxes → the intended gearbox → Selected gear (R / N / 1...), select14segments and enough digits. It shows R, N and1…; ordinary numeric/drum widgets receive -1,0,1… respectively. Gear index remains a separate zero-based raw reading. Each display can read its own gearbox. New sources are polled only when requested.

H gate from internal.5: a low metal plate with slender rounded slot ends and softer junctions, a straight metal stem and a long black grip based on the supplied image reference. The base model has11mm-wide slots and a4mm-thick plate. Existing mounting footprint and part ID are retained; native part scaling scales those dimensions.

Legends are painted directly on the metal plate. The closed backing display is hidden on this H model so the actual slots remain open. Panel/gate/label colors remain available under Displays, Pages or Appearance. New H configurations start grey; saved colors are not reset. Forward count, reverse left/right/top/bottom and hiding reverse remain supported. Compact slot hit areas also work with eight forward gears. Stem tilt is compensated so its centre intersects the selected slot; travel still uses the middle cross-channel. Current gear remains on a separately placed LED display. Ratchet, UFC coordinate functions and all other parts are unchanged. Native visuals and input still need an in-game check.

## Mini LED display

Mini LED Value Display shows one measurement. Choose its source and decimals; LED single value can also be added as a widget to another screen. Physical mini LEDs use separate pages so an edit affects only the selected part.

LED segments selects seven or fourteen segments. Digit count ranges from 1 to 24. Digit gap controls relative spacing. Leading zeros pads on the left; otherwise those cells stay blank. Inactive segments and Inactive brightness show unlit segments faintly.

Color, font size and Auto fit control presentation. A decimal point belongs to the preceding cell; a minus sign uses one cell. Missing or overflowing values show dashes rather than truncated numbers. Resize the physical housing with Flyout tools.

Direct settings are available in the part's stock menu. If the page limit is reached, remove an unused page in the cockpit editor first. Existing mini LED readouts are preserved when their pages are separated.

Autopilot targets are available under Autopilot in the source picker. Active speed target changes its units with IAS/TAS/Mach. Automatic Mach decimals shows at least two decimal places for Mach even when the display is configured for whole-number speeds; this option can be disabled. The physical counter’s decimal point follows the active reference too.

## Editor settings

Settings at the top of the editor applies to all aircraft. Part/widget appearance remains under Displays or Appearance.

- Set separate hangar and flight window width/height. The visible window is constrained to the current screen while requested dimensions are retained.
- Set separate hangar/flight page preview sizes: 0 = automatic; fixed requests 180…4096 pixels. The effective preview remains within room available for the preview, properties and controls. A larger window can restore a larger requested preview.
- Record the editor shortcut by clicking the button and pressing a combination; Ctrl/Alt/Shift can be combined. Esc cancels. Text entry suppresses the editor shortcut.
- Choose the cockpit click/drag modifier, including None. Alt remains the default; the left mouse button does not change.
- Select the editor launch-button icon. The hangar button remains available independently of the shortcut.

Restore default editor settings resets these preferences, not the aircraft layout. File: Flyout/UserData/FlyoutMFD/editor-settings.json; .bak contains the previous version. Grid snap remains directly on Pages.

On an MFD bezel key or button widget choose Plugin Button, then select a registered command. The Plugins tab appears when a loaded provider offers settings for the current aircraft. Select the provider at the top to edit its checkboxes, choices, text and numbers. Loading an aircraft restores its saved values.

## Saving & updates

Cockpit layouts are stored with the aircraft: Craft/<aircraft folder>/FlyoutMFD/layout.json. Technical DLL/part identities and schema remain stable for compatibility. Keep existing layouts and aircraft when updating; do not delete the JSON or rebuild your design from scratch.

Save in the cockpit editor stores pages, widgets and bindings. Also use Flyout's normal aircraft save for placement, physical size and newly created axes. Stock-menu edits save the cockpit layout after a short delay and mark the aircraft changed.

Before the first save with a new mod version, the existing layout is preserved as a before-<version> snapshot; a .bak may also be present. A readable backup is attempted after load failure. A damaged original is not silently replaced with an empty layout; recovery saves may create a recovered file.

Save as default creates a template; it does not replace backing up the aircraft folder. Global editor preferences are separate in UserData/FlyoutMFD/editor-settings.json. If a part appears to lose its page, check aircraft/part selection and fixed/allowed pages before resetting anything.

0.3.9.2 can automatically clean old orphan display entries in the hangar. Other actual mod displays must be present in the settled inventory, and the entry must remain absent across consecutive checks for at least eight seconds. Manual displays, empty/unsettled inventories and flight damage do not trigger this automatic cleanup. Disable the option in Settings > Performance if desired. The Displays tab retains Remove missing display entries for explicit cleanup. Shared pages remain available. The first save with the new release preserves the existing layout as a version snapshot.

Since internal.5 hidden HUD knobs and the hideable lower UFC panel are also stored in the part's own aircraft metadata. Newer explicit preferences take precedence; old parts without these fields do not overwrite the layout selection. The selected HUD field of view is also retained for the physical HUD part. Save both the cockpit layout and aircraft after edits.

From 0.4.3, Reload explicitly reads the current primary layout file. A missing or damaged file keeps the open layout and reports an error instead of silently substituting an older backup/default. After successful reload, loaded settings take precedence over older cached part appearance/visibility/HUD metadata. Instrument selection is retained. Confirmed Reload discards changes since the last successful save; automatic layout saving still runs. It does not save the native aircraft file.

## Performance and memory

Under Settings > Performance settings, GPU Render enables GPU drawing for supported cockpit displays in flight. The setting lasts until you quit Flyout. Editor previews use the standard renderer.

Read only required axis values and Reuse unchanged hardware display images default on and are saved. Axis demand follows active pages, F-35 halves, controls and warnings, and updates after layout, page or editor changes. Shared values are read once per game frame; our own control writes invalidate their cache. Other engine, fuel and sensor data is not yet fully demand-driven. Unchanged simple control/LED images can skip repainting.

Under Settings / Performance, choose MFD resolution, refresh rate, panels per game frame and a time budget. Economy, Balanced and Custom profiles group these options. Panel work is distributed;1–4 draws per game frame are configurable. A budget cannot interrupt an already-running native request or raster draw.

Cameras default to globally off. Own EO resolution and refresh caps are separate; radar/RWR detail and calculated gun/rocket cues can be disabled. Disabled features stop their own work when no other active consumer requires it. Mi8 owns borrowed feeds: our global camera switch does not terminate its foreign camera work.

Freeze displays outside cockpit defaults on and can be disabled. Recognized third-person modes retain the last image while new raster drawing, uploads and presentation-only HUD projection work pause. Own EO cameras pause; borrowed video gets one owned still-image copy. Cockpit return immediately schedules fresh data and images. Editor, hangar and unknown camera modes stay live. Warnings, warning outputs, navigation and functional inputs remain active. Presentation-only telemetry can also pause with PauseUnused when no functional warning or hardware consumer needs it. Explicit warning widgets retain evaluation; needed warning telemetry runs at least at 12 Hz independently of MFD drawing caps.

0.4.0 uses stable inventory/module indices, reused layouts, value-based presentation checks and a continuous raster projection for native HUD fonts. Native labels still use loaded Unity fonts. Capture no longer silently stops at a global 100,000 triangle limit. Decorative colliders are reduced while an existing housing collider remains for native part selection. Its in-game behavior still needs verification.

Diagnostics write PERFORMANCE, PERFORMANCE CONTEXT, PERFORMANCE STAGES, PERFORMANCE PRESENTATION, PERFORMANCE TELEMETRY and recorded slow updates as PERFORMANCE HITCH to the normal MelonLoader log: MelonLoader/Latest.log and archived loader logs in the game directory. Avg/peak describe measured sections; KB/sample reports allocations per sample. Sections may overlap, so do not add them into a total. GC counters describe the whole process, including the game and other mods. Include display count, editor/hangar state, camera options and measurement duration; identify pauses, loading and resets separately.

Offline checks establish no guaranteed FPS gain, confirmed minimum hardware or complete removal of frame skipping. CPU raster work, texture upload, GPU cameras, simulation and other mods have different costs. Compare the same aircraft, view, settings and elapsed time with real frame-time measurements. Orphan displays are only removed after a grace period with confirmed stable hangar inventory; manual screens and configurations affected by flight damage remain preserved.

The public release exposes no internal diagnostic/comparison switches and starts no detailed diagnostic files or additional Unity profiler recordings. Ordinary MelonLoader messages remain available.

The existing cached layout-demand plan now includes the new motor/drive sources, selected engine-list columns and gearbox feedback. Layout/page/editor changes update it. Native components and optional Airframe readers bind at inventory discovery instead of being searched on every read. Unused new signal fields are not polled; disabling demand optimization reads all new fields. This does not imply that every older telemetry path is already demand-driven. Any actual FPS improvement still requires in-game measurement.

0.4.3 avoids repeated native axis-list shape checks within the same game frame and unchanged local display-transform writes. Part binding tests the persistent key first; manual panels no longer search native cockpit parts. Missing parts retry by the next frame. Resolution, refresh, warnings and live controls are not reduced. Controlled offline tests establish avoided calls; FPS changes still require a like-for-like in-game comparison.

0.4.3 reuses slider/trim indicator images while the displayed value and pointer pixel remain unchanged. Small axis noise then needs no new raster draw or texture upload. Physical motion and functional outputs retain their precision. Fully hidden trim indicators need no ongoing image drawing. Identical owned tint materials are shared within one control part; different parts keep independent colors. Controlled checks establish these avoided operations, not a particular in-game FPS gain.

## Troubleshooting

Blank display: check the selected part/page, Enabled/power, brightness, allowed pages, widget area and source. The hangar has no real flight/sensor data. If built-in HUD knobs are hidden, check their external axis bindings.

Unresponsive controls: use the configured click modifier, Alt by default. Close the complete layout editor before direct cockpit clicking. Check axis names, input range, trigger release and writable function. For stopped knobs, check angle limits.

Small or clipped preview: adjust window/preview size under Settings; zero restores automatic preview sizing. Properties and lower preview controls need room. The game viewport also depends on physical part size and eye position.

No radar/RWR/missile/weapon cue: check native hardware, active state, widget/HUD modes, filters, display angles/range and valid data. An unavailable reading is not replaced with an invented measurement. --- means unavailable or undisplayable information.

To reduce drawing work, use fewer/simpler widgets and lower Display updates / second. A larger editor preview does not automatically increase every physical MFD's resolution. Adjust HUD symbol scale, FoV and stroke thickness deliberately.

Calculations, experimental radar angles and native menu/material presentation still need checks in the running game. Useful feedback includes mod/game version, part, setting, expected/actual behavior and, if possible, an image.

## Aircraft sets & F-35 panorama

Rafale, F-22 and JF-17 each supply an MFD, UFC/ICP and HUD. F-35 supplies a panoramic MFD and a physical combiner adaptation of HMD-style symbology. A real F-35 uses a helmet display; this part is a Flyout adaptation. Housings and pages are original style models using available Flyout data, not complete avionics simulations.

In F-35 display options select split mode, left page, right page and whole-display page. Clicking a half gives it input focus. Page, NextPage, PreviousPage and a PageSelector input act on that half. LEFT and RIGHT bezel keys also set focus directly. SPLIT switches mode; TACT and FLIGHT open whole-width templates. Returning to split restores both previous half pages; the whole area also remembers its own selection.

Three wide templates are provided: Tactical with radar, threats and stores; Flight with attitude and engine/fuel data; Systems with engines, tanks and warnings. Each half can show a normal custom page. Camera widgets are placed within their own half. Editor Test buttons previews split operation; with testing off, the chosen page occupies the full preview for editing. Profile limits are128 pages and128 displays; each page still permits64 widgets.

## Exporting & importing pages

Under Pages choose Export / import pages. Export current page writes a .ccpage.json file into UserData/FlyoutMFD/Pages in the game directory. Include linked pages follows connected pages, handling cycles once. Styling, widgets and currently effective page/display button overrides are carried over.

In another aircraft choose Refresh, a file and import preview. Explicitly map listed native parts, axes, tank groups, jettison groups and target displays. Missing data receives unresolved references; unmapped control actions are disabled. Unmapped camera mounts are disabled, old Mi8 screen keys removed and station aliases cleared for reassignment. An accidentally equal part index must not operate an unrelated weapon, axis or station.

Import adds fresh page/widget IDs and rewrites internal page links while preserving existing pages. Limits are4 MB and64 pages per file,128 pages in the destination profile. Check mappings, warning sources and buttons, then save both layout and aircraft. A page file does not replace an aircraft and creates no native parts or axes.

External-content source IDs survive transfer; the producing mod must be available at the destination. Explicit stock FLIR pod bindings must be remapped like other parts. An unresolved pod disables its imported action. Custom GPS numbers travel with the action; shared navigation/UFC coordinates use the destination aircraft after import.

## Scrolling lists

Engine, Fuel, Stores, Warnings and NAV lists can scroll within the same widget rectangle. The configured first row is the initial position; runtime offsets belong to each display/widget and are clamped when a list shrinks. The display indicates additional entries.

For buttons or axes choose WidgetScroll and the target widget. Increase/Decrease moves the chosen number of rows; Set selects an offset. This works independently of the mouse wheel. Target IDs belong to the operated display current page; the selected F-35 half supplies that context.

Mouse-wheel control defaults off: enable it globally under Settings and separately on the widget. Then scroll over that widget while holding the configured click modifier. Without both opt-ins, wheel input is not sampled for it. Disabling widget scrolling restores the configured first row.

## Warning tones & speakers

Drive speaker through axes reveals the shared assignments. Each tone can also publish its warning condition as 1 or 0 on an individual output, including when speaker control is disabled. Enable warning outputs in Audio / warnings. Choose the aircraft’s volume axis and optional pitch axis once and connect them to the corresponding stock speaker inputs. You can create the axes in the hangar. For variable volume, use a slider axis whose range includes zero. The mod compensates direct volume input gains above 1. Speakers with different wiring gains retain their mix.

Enable each desired warning. Source, volume (0–1), pattern, frequency and priority belong to the individual tone. The highest priority audible warning plays. The louder tone wins a tie. A pitch of 1 plays the clip at its original frequency. The in-flight speaker test plays one second at 25% and one at 75%. Active warnings take priority. Matching bindings from older layouts are imported. If the old bindings differ, choose the shared output.

For a DataSource route under Audio, set Active above. The tone condition and optional warning output become active when the raw source value exceeds this threshold. The default is 0.5.

## Number drums, slider & knurled knob

Mechanical Roller Value Display shows one source on mechanical number drums. Configure digit count, gap, leading zeros and smooth rollover. Higher drums move during carry; sign, invalid values and overflow are handled. The Odometer widget also works on another page. Separate physical value displays retain independent pages.

Slider Control is a physical slider. Drag with the configured click modifier; its grip follows position. Configure output axis or supported stock system, minimum/maximum value, reverse travel, continuous positioning or detents and optional return. Create a custom axis in the hangar and connect the intended native input. Output is applied in flight.

Knurled Potentiometer uses a ribbed rotary head with the other knobs output, detent and angular-limit options. Minimum and maximum angles are separate. With mechanical limits the value stops at its endpoint. The existing Mini LED type remains available for 7/14-segment values with configurable digit spacing and count.

Since 0.4.1 the physical Mechanical Roller Value Display has actual three-dimensional digit cylinders in an open housing. Values rotate the cylinder meshes; printed digits share a texture generated once when the assembly is built. Live changes use no camera and do not redraw a number image. External-view/diagnostic freezing holds wheel positions. Invalid values and overflow select dash faces; suppressed leading zeros select a blank face. The Odometer widget on ordinary MFD pages and the editor preview remain two-dimensional. Lighting, installation and readability of the physical wheels need in-game verification.

Autopilot targets are available under Autopilot in the source picker. Active speed target changes its units with IAS/TAS/Mach. Automatic Mach decimals shows at least two decimal places for Mach even when the display is configured for whole-number speeds; this option can be disabled. The physical counter’s decimal point follows the active reference too.

0.4.3 adds Arc Lever and Trim Handwheel using the existing axis/system outputs. The curved lever offers crossbar, ball and disc grips. The closed trim wheel has a crank and curved indicator; indicator/bow housing and crank hide independently. Mirror handwheel for opposite cockpit side mirrors the assembly while keeping text readable. Mirroring preserves output direction; use Reverse to reverse the control. Green band from/to uses configured output values; Reset restores the middle 20%. Under Displays > PART APPEARANCE or the stock part menu, Scale / number color and Pointer / rim mark color are independent. Show handwheel numeric value hides only the lower number without moving the scale/pointer. Existing layouts retain their previous linked color and visible number.
