# Cockpit Excelence 0.4.5 — Display and interaction SDK

This SDK lets another mod supply images, text and drawing commands to a normal
Cockpit Excelence MFD/UFC page. Install the matching 0.4.5 release as described in INSTALLATION.md.
The complete Source ZIP includes this SDK under Source/SDK. Players can skip the SDK.

Created with OpenAI ChatGPT / Codex assistance. GPL-3.0; see LICENSE/NOTICE.

## Quick start

1. Install Cockpit Excelence **0.4.5** with the Displays module and the parts for your cockpit.
2. Reference the matching installed or freshly compiled `FlyoutMFD.dll` when compiling your producer. Its
   version is the same as the runtime DLL; do not redistribute a second copy.
3. Copy a provider class from `Source/SDK/Examples`, or use `DisplayProviderExample.cs`.
   Create one instance at mod startup, call its Tick method from your update
   callback and Dispose it when your mod unloads. Keep the instance alive.
4. In the cockpit editor, select a page, add **External mod content**, choose
   the registered source and save. A source can appear in more than one widget.

Examples and the exact editor keys:

| Example | Source key | What it shows |
| --- | --- | --- |
| HelloDisplayProvider | `hello-mod/hello` | Static text, background rectangle and line |
| RgbaDisplayProvider | `image-mod/pattern` | Original RGBA gradient image plus text overlay |
| DisplayProviderExample | `example-mod/status` | Show/hide the title, edit its text, set heading text size and choose units |

The examples publish synthetic content, not native telemetry. The RGBA buffer
is raw, tightly packed pixel data, not encoded PNG/JPEG bytes. Image rows use
top-left origin by default. The host makes its own copy of published data.

## Try a button and a setting

The optional demo registers **Example navigation status**. Open an aircraft, go to **Plugins → Navigation display** and try **Show title**, **Title**, **Heading text size** and **Heading units**. On an MFD bezel key choose **Plugin Button → Example navigation status / Switch heading units**. In test mode or flight, pressing it switches between degrees and radians. The setting is shared by this source’s widgets on the current aircraft.

## Build and check without the game

From the extracted Source ZIP root, run the following in PowerShell 7 with the .NET 6 runtime installed. Replace the example path with the DLL from the matching game ZIP or your build.

~~~powershell
pwsh -File ./Source/SDK/Run-Smoke.ps1 -HostDLL C:/path/to/FlyoutMFD.dll
~~~

This checks registration, drawing commands, image publication and cleanup with an independent consumer and the three examples. The output goes to `Source/SDK/smoke-results`.

To compile the example provider library with a .NET 6-compatible SDK, run:

~~~powershell
dotnet build ./Source/SDK/ExampleProvider.csproj -c Release -p:FlyoutMfdAssembly=C:/path/to/FlyoutMFD.dll
~~~

## Optional MelonLoader demo

To build the loadable demo with its plugin settings and button, provide your local game path and the matching host DLL:

~~~powershell
pwsh -File ./Source/SDK/Build-Demo.ps1 -GamePath 'C:/path/to/Flyout' -HostDLL C:/path/to/FlyoutMFD.dll
~~~

The demo produces `CockpitExcelenceSdkDemo.dll` and registers the synthetic source `example-mod/status`.

## Practical limits

- Keep one channel per stable owner/id. Registering each frame causes duplicate
  registration errors. Dispose only channels you own.
- Publish only on change or at a bounded rate. `IsRequested` is a two-second
  demand hint, not an exact visibility signal. `KeepAlive()` refreshes a static
  frame without copying it again; for static pages, the widget's stale timeout
  can also be set to 0 to retain the frame.
- Your worker may publish immutable/captured data. Do not call native game APIs
  from a worker or mutate an input buffer concurrently with publication.
- The widget shares normal host page refresh limits, power and external-view
  freezing. Publishing at 60 Hz does not force a 60 Hz screen update.
- The drawing API remains at version 1. This host also exposes interaction API 1.
  Register commands on a source and select **Plugin Button** on an MFD key.
  Aircraft-specific fields appear in **Plugins** when a provider registers its first field. Use the selector at the top to switch providers.

See [EXTERNAL_DISPLAY_API.md](EXTERNAL_DISPLAY_API.md) for the complete
contract, limits, errors and lifetime rules, and the [wiki examples](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki/SDK-Examples).

## Deutsch: Kurzablauf

Das SDK liegt in Source.zip unter Source/SDK und ist für Mod-Entwickler; zum Spielen reicht das Spielpaket.
Den passenden Host referenzieren, eine Quelle einmal registrieren, Bilder
oder Zeichenbefehle veröffentlichen und die Quelle im Widget **External mod
content** auswählen. Die Anbieterinstanz bis zum Entladen aufbewahren und
dann freigeben. Host-DLL, SDK und Beispielversion müssen zusammenpassen.
Keine zweite FlyoutMFD.dll mit dem eigenen Mod verteilen. Die drei oben
genannten Beispielquellen und die ausführlichen Wiki-Beispiele helfen beim
Einstieg. Bildqualität und Aktualisierungsgrenzen stellt der Anwender im
Cockpit-Editor ein; Kameras/FLIR bleiben WIP.
