param(
    [string]$Editor = (Join-Path $env:ProgramFiles 'Unity/Hub/Editor/6000.2.10f1/Editor/Unity.exe')
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'Unity'
$output = Join-Path $root '.local/Builds'
$log = Join-Path $root ('.local/build-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '.log')
$lock = "$project/Temp/UnityLockfile"
if (Test-Path -LiteralPath $lock) {
    try { [IO.File]::Open($lock, 'Open', 'Read', 'None').Dispose() }
    catch { throw 'Bitte den Unity-Editor für das Projekt vor dem Batch-Build schließen.' }
}
if ((Get-Content "$project/ProjectSettings/ProjectVersion.txt" -First 1) -ne 'm_EditorVersion: 6000.2.10f1' -or
    (Get-Item -LiteralPath $Editor).VersionInfo.ProductVersion -notlike '6000.2.10f1_*') {
    throw 'Projekt und Editor müssen für diesen Test Unity 6000.2.10f1 verwenden.'
}
$packages = (Get-Content "$project/Packages/packages-lock.json" -Raw | ConvertFrom-Json).dependencies
if (!$packages.'net.laumania.fireworksmania-modtools' -or $packages.'com.unity.netcode.gameobjects'.version -ne '2.7.0') {
    throw 'Zuerst die Mod Tools mit Netcode 2.7.0 in Unity importieren.'
}

# Only the runtime scripts belong inside the exported mod.
foreach ($pair in @(
    @{ Source = 'Mod/Scripts'; Target = 'Assets/Mods/Timo_TerritoryWars/Scripts' }
    @{ Source = 'Tools/Editor'; Target = 'Assets/Editor' }
)) {
    $target = Join-Path $project $pair.Target
    [void][IO.Directory]::CreateDirectory($target)
    Get-ChildItem -LiteralPath (Join-Path $root $pair.Source) -File -Filter '*.cs' |
        Copy-Item -Destination $target
}

$started = [DateTime]::UtcNow
Write-Host "Unity-Protokoll: $log"
# Mono and Unity's source generator must see the same ASCII path.
$drive = $null
try {
    $buildRoot = $root
    if ($root -match '[^\x00-\x7f]') {
        # Match the exact Unicode target when releasing the mapping, even if subst.exe
        # would replace characters in its console output.
        Add-Type -Namespace TerritoryWars -Name DosDevice -MemberDefinition @"
[System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
public static extern bool DefineDosDevice(uint flags, string device, string target);
"@
        $used = [IO.DriveInfo]::GetDrives().Name
        $free = 'T:', 'U:', 'V:', 'W:' | Where-Object { "$_\" -notin $used } | Select-Object -First 1
        if (!$free) { throw 'Kein freier temporärer Laufwerksbuchstabe.' }
        subst.exe $free $root
        if ($LASTEXITCODE -ne 0) { throw 'Temporärer Projektpfad konnte nicht eingerichtet werden.' }
        $drive = $free
        $buildRoot = $drive
    }
    $arguments = "-batchmode -quit -projectPath `"$buildRoot\Unity`" -logFile `"$log`" -territoryRoot `"$root`" -executeMethod Timo.TerritoryWars.Editor.BuildProbe.Build"
    $process = Start-Process -FilePath $Editor -ArgumentList $arguments -WorkingDirectory "$buildRoot\Unity" -WindowStyle Hidden -PassThru
    $process.WaitForExit()
}
finally {
    # RAW_TARGET_PATH | REMOVE_DEFINITION | EXACT_MATCH_ON_REMOVE
    if ($drive -and ![TerritoryWars.DosDevice]::DefineDosDevice(7, $drive, "\??\$root")) {
        throw "Temporäre Zuordnung $drive konnte nicht gelöst werden. Win32-Fehler $([Runtime.InteropServices.Marshal]::GetLastWin32Error())."
    }
}
if ($process.ExitCode -ne 0) { throw "Unity-Fehler $($process.ExitCode). Siehe $log" }
$messages = Get-Content -LiteralPath $log -Raw
if ($messages -notmatch 'Netcode for Gameobject CodeGen patching assembly:' -or
    $messages -match 'ILPP returned null|No output written|Failed to register patches assembly|Diagnostics from ILPP' -or
    $messages -notmatch '\[Territory Wars\] Export abgeschlossen') {
    throw "Export oder Netcode-Verarbeitung ungeklärt. Siehe $log"
}
$files = Get-ChildItem -LiteralPath $output -Filter '*.mod' -File |
    Where-Object { $_.LastWriteTimeUtc -ge $started -and $_.Length -gt 0 }
if (!$files) { throw 'Keine frisch erstellte Mod gefunden.' }
$files | Select-Object Name, Length, LastWriteTime
