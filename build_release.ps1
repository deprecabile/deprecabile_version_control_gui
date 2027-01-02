[CmdletBinding()]
param([Parameter(ValueFromRemainingArguments)][string[]]$Options = @())

$ErrorActionPreference = 'Stop'
foreach ($option in $Options) {
    if ($option -cnotin '--help', '--testOnly', '--gitTestOnly', '--skipTests', '--skipZip') {
        throw "Opzione sconosciuta: $option. Usa --help."
    }
}
if ($Options -ccontains '--help') {
    Write-Output @'
.\build_release.ps1 [--testOnly | --gitTestOnly | --skipTests | --skipZip]
  Compila e prova Deprecabile Version Control GUI, poi prepara il pacchetto portabile
  in release\ e artifacts\Deprecabile.GitGui-win-x64.zip.
  --testOnly     Compila tutto, RemoteTests compresi, ed esegue Tests. Non richiede git.
  --gitTestOnly  Compila la solution ed esegue GitTests con il git trovato nel PATH.
  --skipTests    Prepara e verifica il pacchetto senza eseguire le suite. Lo usa la release su GitHub,
                 per un commit che le ha già superate. Non basta per chiudere una tappa.
  --skipZip      Prepara e verifica soltanto la cartella release\. Non basta per chiudere una tappa.
  --help         Mostra questa guida.
  Senza GITGUI_RELEASE_VERSION il pacchetto è DEV, anche sul commit di un tag.
  Imposta GITGUI_RELEASE_VERSION a X.Y.Z per un pacchetto con versione.
'@
    return
}
if (@($Options | Sort-Object -Unique).Count -gt 1) { throw 'Scegli una sola opzione. Usa --help.' }
$testOnly = $Options -ccontains '--testOnly'
$gitTestOnly = $Options -ccontains '--gitTestOnly'
$skipTests = $Options -ccontains '--skipTests'
$skipZip = $Options -ccontains '--skipZip'

$projectRoot = [IO.Path]::GetFullPath($PSScriptRoot)
$solution = Join-Path $projectRoot 'Deprecabile.GitGui.slnx'
$app = Join-Path $projectRoot 'src\Deprecabile.GitGui.App\Deprecabile.GitGui.App.csproj'
$testRoot = Join-Path $projectRoot 'test'
$artifacts = Join-Path $projectRoot 'artifacts'
$testResults = Join-Path $artifacts 'test-results'
$release = Join-Path $projectRoot 'release'
$archive = Join-Path $artifacts 'Deprecabile.GitGui-win-x64.zip'
$executable = 'Deprecabile.GitGui.exe'
$verifyTimeoutSeconds = 60

# Contenuto esatto del pacchetto: un file in più o in meno fa fallire la pubblicazione.
$packageFiles = @(
    $executable
    # Assembly misto di WPF e sue due dipendenze native: Windows non li carica dal file singolo.
    'DirectWriteForwarder.dll'
    'ijwhost.dll'
    'vcruntime140_cor3.dll'
    # Licenza del progetto e dei runtime ridistribuiti.
    'LICENSE'
    'DOTNET-LICENSE.txt'
    'DOTNET-THIRD-PARTY-NOTICES.txt'
    'WINDOWSDESKTOP-LICENSE.txt'
)

function Invoke-Dotnet([string[]]$Arguments) {
    & dotnet @Arguments | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($Arguments[0]) non riuscito (codice $LASTEXITCODE)." }
}

function Assert-PlainPath([string]$Path) {
    if ((Get-Item -LiteralPath $Path -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) {
        throw "Il percorso è un collegamento: $Path"
    }
}

function Assert-Child([string]$Parent, [string]$Child) {
    $prefix = [IO.Path]::GetFullPath($Parent).TrimEnd('\') + '\'
    if (!([IO.Path]::GetFullPath($Child)).StartsWith($prefix, [StringComparison]::OrdinalIgnoreCase)) {
        throw "Percorso esterno a ${Parent}: $Child"
    }
}

# Il test sentinella dimostra che il rapporto appartiene alla suite attesa.
function Invoke-Suite([string]$Name, [string]$Sentinel) {
    $report = Join-Path $testResults "$Name.trx"
    # Un rapporto precedente non deve passare per il risultato di questa esecuzione.
    if (Test-Path -LiteralPath $report) { Remove-Item -LiteralPath $report -Force }
    Invoke-Dotnet @('test', '--project', (Join-Path $testRoot "Deprecabile.GitGui.$Name"), '-c', 'Release', '--no-build',
        '--report-trx', '--report-trx-filename', "$Name.trx", '--results-directory', $testResults)

    if (!(Test-Path -LiteralPath $report -PathType Leaf)) { throw "Rapporto mancante per la suite ${Name}: $report" }
    $xml = [xml][IO.File]::ReadAllText($report)
    $counters = $xml.TestRun.ResultSummary.Counters
    if ([int]$counters.total -eq 0 -or [int]$counters.passed -ne [int]$counters.total) {
        throw "La suite $Name non ha eseguito con successo tutti i test ($($counters.passed) su $($counters.total))."
    }
    if (!@($xml.TestRun.Results.UnitTestResult | Where-Object { $_.testName -ceq $Sentinel })) {
        throw "Il rapporto della suite $Name non contiene il test atteso $Sentinel."
    }
    Write-Host "Suite ${Name}: $($counters.passed) test superati, rapporto in $report"
    if ($Name -eq 'GitTests') {
        $version = [regex]::Match($xml.OuterXml, 'git version [^\r\n<]+').Value
        if (!$version) { throw 'GitTests non ha riportato la versione di git in uso.' }
        Write-Host "GitTests eseguiti con $version"
    }
}

function Get-RelativeFiles([string]$Folder) {
    foreach ($entry in Get-ChildItem -LiteralPath $Folder -Recurse -Force) {
        Assert-PlainPath $entry.FullName
        $entry.FullName.Substring($Folder.Length + 1)
    }
}

function Assert-PackageContent([string]$Folder) {
    $found = @(Get-RelativeFiles $Folder)
    $extra = @($found | Where-Object { $_ -cnotin $packageFiles })
    $missing = @($packageFiles | Where-Object { $_ -cnotin $found })
    if ($extra) { throw "File estranei al pacchetto in ${Folder}: $($extra -join ', ')" }
    if ($missing) { throw "File mancanti nel pacchetto in ${Folder}: $($missing -join ', ')" }
}

# Get-FileHash non si carica in Windows PowerShell 5.1 avviato da PowerShell 7.
function Get-Sha256([string]$Path) {
    $algorithm = [Security.Cryptography.SHA256]::Create()
    $stream = [IO.File]::OpenRead($Path)
    try { [BitConverter]::ToString($algorithm.ComputeHash($stream)).Replace('-', '') }
    finally { $stream.Dispose(); $algorithm.Dispose() }
}

function Assert-SameContent([string]$Expected, [string]$Actual) {
    Assert-PackageContent $Actual
    foreach ($name in $packageFiles) {
        if ((Get-Sha256 (Join-Path $Expected $name)) -ne (Get-Sha256 (Join-Path $Actual $name))) {
            throw "Il file estratto è diverso da quello pubblicato: $name"
        }
    }
}

# La destinazione si sostituisce per intero, quindi può contenere soltanto un pacchetto precedente.
function Assert-ReplaceableDestination {
    foreach ($path in $artifacts, $release, $archive) { if (Test-Path -LiteralPath $path) { Assert-PlainPath $path } }
    if (Test-Path -LiteralPath $archive -PathType Container) { throw "La destinazione dell'archivio è una cartella: $archive" }
    if (!(Test-Path -LiteralPath $release)) { return }
    if (!(Test-Path -LiteralPath $release -PathType Container)) { throw "La destinazione non è una cartella: $release" }
    $extra = @(Get-RelativeFiles $release | Where-Object { $_ -notin $packageFiles })
    if ($extra) { throw "File estranei in ${release}: $($extra -join ', '). Spostali prima di riprovare." }
    $current = Join-Path $release $executable
    if (Test-Path -LiteralPath $current) {
        try { [IO.File]::Open($current, 'Open', 'ReadWrite', 'None').Dispose() }
        catch { throw "Il programma in $release è in uso. Chiudilo prima di riprovare." }
    }
}

function Assert-Version([string]$Folder) {
    $expectedFile, $expectedProduct = if ($releaseVersion) { "$releaseVersion.0", "$releaseVersion+$releaseCommit" } else { '0.0.0.0', 'DEV' }
    $actual = [Diagnostics.FileVersionInfo]::GetVersionInfo((Join-Path $Folder $executable))
    if ($actual.FileVersion -cne $expectedFile -or $actual.ProductVersion -cne $expectedProduct) {
        throw "Versione inattesa nell'eseguibile: $($actual.FileVersion), $($actual.ProductVersion)."
    }
}

# Avvia il pacchetto con un profilo vuoto e senza strumenti di sviluppo raggiungibili.
function Invoke-InstallCheck([string]$Folder, [string]$IsolatedProfile) {
    [IO.Directory]::CreateDirectory($IsolatedProfile) | Out-Null
    $start = [Diagnostics.ProcessStartInfo]::new((Join-Path $Folder $executable), '--verify-install')
    $start.UseShellExecute = $false
    $start.RedirectStandardError = $true
    $start.WorkingDirectory = $IsolatedProfile
    foreach ($name in 'APPDATA', 'LOCALAPPDATA', 'USERPROFILE', 'TEMP', 'TMP') { $start.EnvironmentVariables[$name] = $IsolatedProfile }
    $start.EnvironmentVariables['PATH'] = "$env:SystemRoot\System32;$env:SystemRoot"
    $start.EnvironmentVariables['DOTNET_ROOT'] = Join-Path $IsolatedProfile 'no-dotnet'
    $process = [Diagnostics.Process]::Start($start)
    try {
        $errorOutput = $process.StandardError.ReadToEndAsync()
        if (!$process.WaitForExit($verifyTimeoutSeconds * 1000)) {
            $process.Kill()
            $process.WaitForExit()
            throw "La verifica del pacchetto non è terminata entro $verifyTimeoutSeconds secondi."
        }
        if ($process.ExitCode -ne 0) {
            throw "Verifica del pacchetto fallita (codice $($process.ExitCode)). $($errorOutput.Result)"
        }
    } finally { $process.Dispose() }
}

function Move-WithRetry([string]$Source, [string]$Destination) {
    # Windows può trattenere per poco i file della verifica appena terminata.
    for ($attempt = 0; ; $attempt++) {
        try {
            if (Test-Path -LiteralPath $Source -PathType Container) { [IO.Directory]::Move($Source, $Destination) }
            else { [IO.File]::Move($Source, $Destination) }
            return
        } catch {
            $cause = $_.Exception.GetBaseException()
            if ($attempt -ge 20 -or ($cause.HResult -band 0xffff) -notin 5, 32, 33) { throw }
            Start-Sleep -Milliseconds 100
        }
    }
}

# Sostituisce cartella e archivio insieme. In caso di errore rimette al loro posto quelli precedenti.
function Publish-Package([string]$NewRelease, [string]$NewArchive, [string]$Backup) {
    [IO.Directory]::CreateDirectory($Backup) | Out-Null
    $undo = [Collections.Generic.Stack[object]]::new()
    try {
        foreach ($item in @(@($NewRelease, $release), @($NewArchive, $archive))) {
            $source, $destination = $item
            if (Test-Path -LiteralPath $destination) {
                $saved = Join-Path $Backup (Split-Path $destination -Leaf)
                Move-WithRetry $destination $saved
                $undo.Push(@($saved, $destination))
            }
            # Con --skipZip resta tolto l'archivio precedente, che non corrisponde più alla cartella.
            if ($source) {
                Move-WithRetry $source $destination
                $undo.Push(@($destination, $source))
            }
        }
    } catch {
        while ($undo.Count) { $from, $to = $undo.Pop(); Move-WithRetry $from $to }
        throw
    }
}

function New-Package {
    $work = Join-Path $artifacts ('.release-' + [guid]::NewGuid().ToString('N'))
    $backup = Join-Path $work 'previous'
    $stage = Join-Path $work 'release'
    Assert-Child $projectRoot $release
    Assert-Child $projectRoot $archive
    Assert-Child $artifacts $work
    $promoted = $false
    try {
        [IO.Directory]::CreateDirectory($stage) | Out-Null
        $arguments = @('publish', $app, '-c', 'Release', '-r', 'win-x64', '--self-contained', 'true', '--nologo', '-o', $stage,
            '-p:PublishSingleFile=true', '-p:IncludeNativeLibrariesForSelfExtract=true', '-p:PublishReadyToRun=true',
            '-p:SatelliteResourceLanguages=en', '-p:PublishTrimmed=false', '-p:PublishAot=false')
        if ($releaseVersion) { $arguments += "-p:GitGuiReleaseVersion=$releaseVersion", "-p:GitGuiReleaseCommit=$releaseCommit" }
        Invoke-Dotnet $arguments
        Assert-PackageContent $stage
        Assert-Version $stage

        $checked = $stage
        $newArchive = $null
        if (!$skipZip) {
            Add-Type -AssemblyName System.IO.Compression.FileSystem
            $newArchive = Join-Path $work (Split-Path $archive -Leaf)
            $checked = Join-Path $work 'extracted'
            [IO.Compression.ZipFile]::CreateFromDirectory($stage, $newArchive)
            [IO.Compression.ZipFile]::ExtractToDirectory($newArchive, $checked)
            Assert-SameContent $stage $checked
            $archiveHash = Get-Sha256 $newArchive
        }
        Invoke-InstallCheck $checked (Join-Path $work 'profile')
        # L'app non scrive mai nella propria cartella.
        Assert-PackageContent $checked

        Assert-ReplaceableDestination
        Publish-Package $stage $newArchive $backup
        $promoted = $true
    } finally {
        # Se il ripristino non è riuscito, qui resta l'unica copia del pacchetto precedente.
        if ($promoted -or !(Test-Path -LiteralPath $backup) -or !(Get-ChildItem -LiteralPath $backup -Force)) {
            if (Test-Path -LiteralPath $work) { Remove-Item -LiteralPath $work -Recurse -Force }
        } else { Write-Warning "Pacchetto precedente conservato in $backup" }
    }

    Write-Output (Join-Path $release $executable)
    if (!$skipZip) {
        Write-Output $archive
        Write-Output "SHA256 $archiveHash"
    }
}

$releaseVersion = $env:GITGUI_RELEASE_VERSION
if ($releaseVersion) {
    if ($releaseVersion -cnotmatch '\A(?:0|[1-9][0-9]{0,4})(?:\.(?:0|[1-9][0-9]{0,4})){2}\z' -or
        @($releaseVersion.Split('.') | Where-Object { [int]$_ -gt 65534 })) {
        throw 'GITGUI_RELEASE_VERSION deve essere X.Y.Z, con componenti da 0 a 65534.'
    }
    # Le modalità di solo test non producono un pacchetto e la prima deve funzionare senza git.
    if (!$testOnly -and !$gitTestOnly) {
        $releaseCommit = git -C $projectRoot rev-parse --verify HEAD
        if ($LASTEXITCODE -ne 0 -or $releaseCommit -cnotmatch '\A(?:[0-9a-f]{40}|[0-9a-f]{64})\z') {
            throw 'Impossibile determinare il commit del pacchetto con versione.'
        }
    }
}

[IO.Directory]::CreateDirectory($artifacts) | Out-Null
Assert-PlainPath $artifacts
try { $lock = [IO.File]::Open((Join-Path $artifacts 'build.lock'), 'OpenOrCreate', 'ReadWrite', 'None') }
catch { throw "Un'altra esecuzione di build_release.ps1 è in corso in questo checkout." }
# global.json vale dalla directory corrente: lo script può essere invocato da qualunque posizione.
Push-Location -LiteralPath $projectRoot
try {
    if (!$testOnly -and !$gitTestOnly) { Assert-ReplaceableDestination }

    if (!$skipTests) {
        Invoke-Dotnet @('restore', $solution)
        Invoke-Dotnet @('build', $solution, '-c', 'Release', '--no-restore', '--nologo')
    }
    if (!$gitTestOnly -and !$skipTests) {
        # RemoteTests scrive sul remoto: qui si compila soltanto, e si lancia esclusivamente a mano.
        $remoteTests = Join-Path $testRoot 'Deprecabile.GitGui.RemoteTests'
        Invoke-Dotnet @('restore', $remoteTests)
        Invoke-Dotnet @('build', $remoteTests, '-c', 'Release', '--no-restore', '--nologo')
        Invoke-Suite 'Tests' 'TestSuites_CurrentSources_UseOnlyDefinedRequirements'
    }
    if (!$testOnly -and !$skipTests) { Invoke-Suite 'GitTests' 'GitVersion_ExecutableInPath_IsSupported' }
    if (!$testOnly -and !$gitTestOnly) { New-Package }
} finally {
    Pop-Location
    $lock.Dispose()
}
