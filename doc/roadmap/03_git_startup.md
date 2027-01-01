# 03 — Controllo di Git all’avvio

All’avvio distinguere un Git funzionante da uno assente, inutilizzabile o troppo vecchio, senza bloccare la finestra.

## Requisiti da chiudere

[UI](../to_be/01_ui_e_navigazione.md) `UI-01`, `UI-02`

## Lavoro in ordine TDD

1. Cercare `git.exe` solo nelle directory assolute del PATH e fissare il percorso assoluto per il processo. Verificare `--version` e la soglia 2.40, compresi suffissi di Git for Windows. Mostrare una diagnosi inglese specifica prima di abilitare l’uso di Git.
2. Implementare per questo caso il runner di [architettura §3](../architettura.md). Separare costruzione argomenti, processo, parsing ed esito. Usare `ArgumentList`, nessuna shell, stdin chiuso salvo necessità, letture simultanee di stdout in byte e stderr, ambiente controllato e cancellazione delle letture con i figli. L’ambiente comprende l’editor nullo `GIT_EDITOR=:` e `GIT_SEQUENCE_EDITOR=:`, così nessun comando può aprire un editor e restare in attesa.
3. Creare il componente unico che applica le [opzioni forzate](#opzioni-forzate). Qui si realizzano le opzioni comuni a ogni comando. Ogni altra riga si realizza nella tappa che introduce il comando.

## Opzioni forzate

La configurazione personale di Git può cambiare l’output o il comportamento dei comandi. Questa tabella è l’**unico elenco** delle opzioni che l’app impone. Ogni comando nuovo aggiunge o verifica la propria riga, con un test in `GitTests` che imposta il valore contrario.

| Comando | Opzioni sempre presenti | Configurazione neutralizzata | Prima tappa |
|---|---|---|---|
| tutti | `-c protocol.ssh.allow=never` | uso di SSH, escluso dalla prima release (BR-41) | 03 |
| tutti | `-c submodule.recurse=false` | `submodule.recurse`, che estende i comandi ai submodule | 03 |
| `status` | `--porcelain=v2 -z --untracked-files=all --find-renames` | `status.showUntrackedFiles`, che può nascondere gli untracked, `status.renames` | 08 |
| `log` e simili | `--no-color --no-show-signature --no-follow --encoding=UTF-8`, con `--format` e `-z` | `log.showSignature`, `log.follow`, `i18n.logOutputEncoding`, `color.*` | 09 |
| `log --grep`, `grep` | `--fixed-strings` o `--extended-regexp`, sempre espliciti | `grep.patternType`, `grep.extendedRegexp` | 10, 45 |
| `diff` e simili | `--no-color --no-ext-diff --no-textconv --find-renames --no-relative --submodule=short --src-prefix=a/ --dst-prefix=b/`, con `-U<n>` | `diff.external`, textconv, `diff.renames`, `diff.relative`, `diff.submodule`, `diff.noPrefix`, `diff.mnemonicPrefix`, `diff.context` | 12 |
| `commit` | `--cleanup=whitespace` | `commit.cleanup`, che può eliminare le righe che iniziano con `#` | 15 |
| `switch` | `--no-guess`, con `--track` o `--no-track` espliciti | `checkout.guess`, `branch.autoSetupMerge` | 21 |
| `fetch` | `--no-prune-tags --no-recurse-submodules` | `fetch.pruneTags`, che può eliminare tag solo locali, `fetch.recurseSubmodules` | 25 |
| `push` | `--porcelain --no-follow-tags --recurse-submodules=no --no-signed` | `push.followTags`, che pubblica anche i tag, `push.recurseSubmodules`, `push.gpgSign` | 26 |
| `merge` | `--ff --commit --no-squash --no-autostash`, con `-m`. Per il solo avanzamento `--ff-only` al posto di `--ff` | `merge.ff`, `merge.autoStash`, `branch.<nome>.mergeOptions` | 32 |
| `rebase` | `-c rebase.rebaseMerges=false`, `--merge --no-autostash --no-update-refs` | `rebase.updateRefs`, che sposta altri branch, `rebase.autoStash`, `rebase.rebaseMerges`, `rebase.backend` | 33 |
| `tag` senza messaggio | `--no-sign` | `tag.gpgSign`, che trasforma il tag leggero in annotato e chiede un messaggio | 36 |
| `revert` | `-c revert.reference=false`, `--no-edit` | `revert.reference`, che propone un messaggio incompleto | 41 |
| `grep` | `--no-color -n --null -I --no-column --untracked` | `grep.column`, `grep.lineNumber`, `color.grep` | 45 |

Restano volutamente rispettati identità, firma dei commit, hook, credential helper, proxy, `core.autocrlf`, `fetch.prune` e `merge.verifySignatures`: sono scelte dell’utente che l’app non deve aggirare.

## Prove di accettazione

- Simulare PATH vuoto, voci relative, eseguibile non avviabile, output anomalo, 2.39, 2.40 e versione successiva. Provare stream voluminosi, codice di uscita e annullamento senza attese reali nei test unitari.
- Con Git reale controllare versione e percorso scelto da una cartella temporanea non fidata. Annotare versione e comando delle catture usate nei test.
- Con una configurazione personale che imposta `core.editor` e `sequence.editor` su un programma che segnala l’avvio, verificare che l’ambiente del runner non lo faccia mai partire. Verificare che un URL SSH fittizio sia rifiutato da Git senza connessioni, anche se l’ambiente ereditato contiene `GIT_ALLOW_PROTOCOL=ssh`.

**Prova sul pacchetto estratto** — Avviare con PATH valido e poi con PATH privo di Git limitato al processo di prova. Verificare diagnosi e reattività senza cambiare l’ambiente di sistema.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 03 dell’indice nello stesso cambiamento.
