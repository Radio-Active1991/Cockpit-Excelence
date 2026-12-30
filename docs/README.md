# Developer files

Use the [complete Source archive](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/download/v0.4.5/Cockpit-Excelence-0.4.5-Source.zip) to build the mod. It contains the editable C# project, module sources, test harnesses, assets and model tools. The scripts mirrored in this folder run from the extracted **Source** directory beside **src** and **modules**.

From PowerShell 7, with Flyout, MelonLoader and .NET 6 installed locally, run `./Build.ps1 -GamePath "D:/Games/Flyout"` with your own game path. Then run `./Run-ControlledTests.ps1 -Suite All -BasePartsPath ../Parts -ArtifactDirectory ../verification/tests`. The [Display SDK](SDK/README.md) includes sample producers and its own consumer test.

[Release notes](https://github.com/Radio-Active1991/Cockpit-Excelence/releases/tag/v0.4.5) · [Wiki](https://github.com/Radio-Active1991/Cockpit-Excelence/wiki) · [GPL-3.0](../LICENSE)
