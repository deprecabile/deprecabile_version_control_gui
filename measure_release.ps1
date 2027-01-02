# Misura avvio e memoria del pacchetto con il metodo di doc/architettura.md §1: pacchetto estratto,
# un primo avvio scartato, poi mediana di cinque. Fallisce se una soglia è superata.
$ErrorActionPreference = 'Stop'
$maximumSeconds = 1.5
$maximumMegabytes = 150
$archive = Join-Path $PSScriptRoot 'artifacts\Deprecabile.GitGui-win-x64.zip'
if (!(Test-Path -LiteralPath $archive)) { throw "Pacchetto mancante: $archive. Esegui prima build_release.ps1." }

function Measure-Start([string]$Path) {
    $clock = [Diagnostics.Stopwatch]::StartNew()
    $start = [Diagnostics.ProcessStartInfo]::new($Path)
    $start.UseShellExecute = $false
    # La misura non deve creare preferenze nel profilo di chi la esegue.
    $start.EnvironmentVariables['APPDATA'] = $isolatedProfile
    $process = [Diagnostics.Process]::Start($start)
    try {
        # La finestra è utilizzabile quando è visibile e il suo thread ha smaltito i messaggi di avvio.
        while ($process.MainWindowHandle -eq [IntPtr]::Zero) {
            if ($process.HasExited) { throw "Il programma è terminato con codice $($process.ExitCode)." }
            if ($clock.Elapsed.TotalSeconds -gt 30) { throw 'La finestra non è comparsa entro 30 secondi.' }
            Start-Sleep -Milliseconds 5
            $process.Refresh()
        }
        [void]$process.WaitForInputIdle(30000)
        $seconds = $clock.Elapsed.TotalSeconds
        # La memoria si legge a finestra ferma, dopo il lavoro in coda dell'avvio.
        Start-Sleep -Seconds 2
        $process.Refresh()
        [pscustomobject]@{ Seconds = $seconds; Megabytes = $process.PrivateMemorySize64 / 1MB }
        [void]$process.CloseMainWindow()
        if (!$process.WaitForExit(10000)) { throw 'Il programma non si è chiuso.' }
        if ($process.ExitCode -ne 0) { throw "Il programma si è chiuso con codice $($process.ExitCode)." }
    } finally {
        if (!$process.HasExited) { $process.Kill() }
        $process.Dispose()
    }
}

function Get-Median([double[]]$Values) { ($Values | Sort-Object)[[Math]::Floor($Values.Count / 2)] }

$folder = Join-Path ([IO.Path]::GetTempPath()) ('gitgui misura ' + [guid]::NewGuid().ToString('N'))
$isolatedProfile = Join-Path $folder 'profile'
try {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $package = Join-Path $folder 'package'
    [IO.Compression.ZipFile]::ExtractToDirectory($archive, $package)
    [IO.Directory]::CreateDirectory($isolatedProfile) | Out-Null
    $executable = Join-Path $package 'Deprecabile.GitGui.exe'
    [void](Measure-Start $executable)
    $samples = @(1..5 | ForEach-Object { Measure-Start $executable })
} finally {
    if (Test-Path -LiteralPath $folder) { Remove-Item -LiteralPath $folder -Recurse -Force }
}

$seconds = Get-Median $samples.Seconds
$megabytes = Get-Median $samples.Megabytes
Write-Output ('Avvio {0:N2} s (massimo {1:N2}), memoria privata {2:N0} MB (massimo {3})' -f $seconds, $maximumSeconds, $megabytes, $maximumMegabytes)
if ($seconds -gt $maximumSeconds -or $megabytes -gt $maximumMegabytes) { throw 'Soglia di architettura §1 superata.' }
