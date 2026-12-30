param(
    [string]$GamePath = 'N:\Program Files (x86)\Steam\steamapps\common\Flyout',
    [string]$OutputPath = "$PSScriptRoot\build"
)
$ErrorActionPreference='Stop'
$pilotFiles=@('PilotStationRuntime.cs','StationMotion.cs','PilotQuadrant.cs','StationMesh.cs','StationVariants.cs','StationThrottles.cs')
$featureFiles=@{
    Pilot=$pilotFiles
    Displays=@('HorizonPainter.cs','FeaturePainter.cs')
    Sensors=@('SensorPainter.cs','RwrModulePainter.cs')
    Controls=@('PlatePainter.cs','ShifterPainter.cs')
}
$separate=@($featureFiles.Values | ForEach-Object { $_ })
$coreFiles=@(Get-ChildItem "$PSScriptRoot\src" -Filter '*.cs' | Where-Object { $_.Name -notin $separate } | Select-Object -ExpandProperty FullName)
$corePath=Join-Path $OutputPath 'FlyoutMFD.dll'
& "$PSScriptRoot\Compile-Mfd.ps1" -GamePath $GamePath -SourceFiles $coreFiles -OutputPath $corePath
foreach($module in 'Displays','Controls','Warnings','Optics','Sensors','Sights','Instruments','Pilot'){
    $files=@("$PSScriptRoot\modules\$module.cs","$PSScriptRoot\modules\Version.cs")
    if($featureFiles.ContainsKey($module)){ $files+=@($featureFiles[$module] | ForEach-Object { "$PSScriptRoot\src\$_" }) }
    & "$PSScriptRoot\Compile-Mfd.ps1" -GamePath $GamePath -SourceFiles $files -AdditionalReferences @($corePath) -OutputPath (Join-Path $OutputPath "FlyoutMFD.$module.dll")
}
