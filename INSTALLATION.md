# Cockpit Excelence 0.4.5

Flyout · Windows x64 · MelonLoader · .NET 6

## Installation und Update

Flyout vollständig schließen. Im [Release 0.4.5](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/tag/v0.4.5) das zur bisherigen Installation passende Paket wählen.

| Bisherige Installation | Vorgehen mit Flyout Mod Manager 2.1 |
| --- | --- |
| Neu oder bereits modular | [Manager-2.1.zip](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Manager-2.1.zip) über **Open ZIP** öffnen und installieren. |
| Der Manager verwaltet 0.4.4 oder ein anderes Einzelpaket | Erst [Helper-Migration.zip](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Helper-Migration.zip) installieren, unmittelbar danach [Manager-2.1.zip](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Manager-2.1.zip). Dazwischen Flyout geschlossen lassen. |

Der Zwischenschritt gibt die bisher gemeinsam verwalteten Dateien für die neuen Module frei. Der Helper allein enthält nur die Haupt-DLL. Alle verwendeten Komponenten zusammen aktualisieren. Bei der ersten Installation am besten alle aktivieren.

**Vor dem Öffnen alle benötigten Teile aktivieren.** Beim Speichern mit fehlenden Bauteilen kann Flyout diese aus dem Flugzeug entfernen. Fehlt nur ein Widgetmodul, bleiben die Einstellungen erhalten.

### Manuell

Das [Manual-Archiv](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Manual.zip) entpacken. Den Inhalt von `1-Game` in den Spielordner und den Inhalt von `2-LocalLow` nach `%USERPROFILE%/AppData/LocalLow/Stonext Games/Flyout` kopieren. Die Hauptdatei gehört nach `Mods/FlyoutMFD.dll`, die acht Modul-DLLs nach `UserData/FlyoutMFD/Modules` im Spielordner. Eigene Flugzeuge und Layouts bleiben in ihren bisherigen Ordnern.

### Einstieg

Im Hangar **CE** oder **Interior** öffnen. Über **Strg+F8** oder das Teilemenü den Editor starten. Das Modul **Instrumente** hängt von **Anzeigen & Navigation** ab. Die Panelstile und **Verschieben auf** findest du unter **Displays → Bedienung**. Die Winkel des Bogenhebels stehen unter **Darstellung**, die Raststufen unter **Bedienteil**. Das Layout speichern. Weitere Anleitungen stehen in der integrierten Hilfe und im [Wiki](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki).

## Install or update

Close Flyout. Open [release 0.4.5](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/tag/v0.4.5) and select the package for your installation method.

| Current installation | Flyout Mod Manager 2.1 steps |
| --- | --- |
| New or already modular | Use **Open ZIP** to install [Manager-2.1.zip](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Manager-2.1.zip). |
| Manager owns 0.4.4 or another single package | Install [Helper-Migration.zip](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Helper-Migration.zip), then immediately install [Manager-2.1.zip](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Manager-2.1.zip). Keep Flyout closed between steps. |

The migration package releases ownership of the old shared files. It contains only the helper DLL. Update all active components together. Start with all components enabled.

**Enable required physical parts before loading an aircraft.** Saving with missing parts can remove them from the design. Settings for unavailable widgets are retained.

### Manual installation

Extract [Manual.zip](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Manual.zip). Merge the contents of `1-Game` into the game directory and `2-LocalLow` into `%USERPROFILE%/AppData/LocalLow/Stonext Games/Flyout`. The main DLL belongs at `Mods/FlyoutMFD.dll`. Place all eight module DLLs in `UserData/FlyoutMFD/Modules` under the game directory. Leave existing aircraft and layouts in place.

### Getting started

Find the parts under **CE** or **Interior** in the hangar. Open the editor with **Ctrl+F8** or the part menu. Instruments depends on Displays. Use **Displays → Controls** for warning panel styles and **Move to**. Set arc lever limits under **Appearance** and detents under **Control**. Save the layout. See the in-game help or [Wiki](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki).

## Source and SDK

[Complete source, tests and SDK](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Source.zip) · [License](https://github.com/Radio-Active1991/Cockpit-Excelence/blob/main/LICENSE) · [SHA-256 checksums](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/tag/v0.4.5)
