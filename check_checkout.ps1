$ErrorActionPreference = 'Stop'
$previousEncoding = [Console]::OutputEncoding
try {
    # Git scrive i percorsi in UTF-8. Con un'altra codifica un percorso accentato risulterebbe inesistente.
    [Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)

    git diff --check
    if ($LASTEXITCODE -ne 0) { throw 'Verifica delle modifiche fallita' }
    $pending = git status --porcelain=v1 --untracked-files=all --ignore-submodules=none
    if ($LASTEXITCODE -ne 0 -or $pending) { throw "Checkout non pulito $pending" }

    $gitDirectory = git rev-parse --path-format=absolute --git-dir
    if ($LASTEXITCODE -ne 0 -or !(Test-Path -LiteralPath $gitDirectory)) { throw 'Cartella Git non risolta' }
    $markers = @('MERGE_HEAD', 'CHERRY_PICK_HEAD', 'REVERT_HEAD', 'sequencer',
                 'rebase-merge', 'rebase-apply', 'BISECT_START')
    foreach ($marker in $markers) {
        $path = git rev-parse --path-format=absolute --git-path $marker
        if ($LASTEXITCODE -ne 0 -or !$path) { throw "Percorso Git non risolto per $marker" }
        if (Test-Path -LiteralPath $path) { throw "Operazione Git in sospeso ($marker)" }
    }
} finally {
    [Console]::OutputEncoding = $previousEncoding
}
