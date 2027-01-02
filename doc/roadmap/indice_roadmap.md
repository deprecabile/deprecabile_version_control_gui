# Roadmap di Deprecabile Version Control GUI

**Stato attuale — WIP · 4/44 tappe obbligatorie completate · tappa 45 facoltativa da valutare.**

**Prossima tappa — [05 · Apertura e finestre indipendenti](./05_open_repository.md).**

Questo indice è il punto di partenza di ogni sessione. La presenza di una scheda descrive lavoro pianificato. È lo stato della sua riga a indicare se la funzionalità è disponibile.

## Come procedere

1. Partire dalla prima riga obbligatoria diversa da **Fatta**. Verificare che le precedenti siano integrate e che il checkout iniziale sia pulito. Se esiste già lavoro sulla stessa tappa, identificarlo e riprenderlo senza cancellare modifiche altrui.
2. Portare una sola riga a **In corso**. In caso di impedimento usare **Bloccata** e indicare motivo e verifica mancante nell’ultima colonna. Non saltare la riga. Aggiornare sempre anche il riepilogo e il collegamento iniziale.
3. Leggere la scheda e le voci originali in [to_be](../to_be/README.md). Ogni numero indica la tappa che chiude il requisito per il perimetro scelto. Un requisito comune si applica dal primo uso e si verifica di nuovo nelle tappe successive. Gli intervalli sono inclusivi. Per esempio `WT 01–04` indica da `WT-01` a `WT-04`.
4. Completare un flusso utilizzabile, dalla UI al risultato verificato. Non lasciare comandi finti, test disattivati, parti da collegare o dipendenze da una tappa futura. Concludere con la [chiusura obbligatoria](#chiusura-obbligatoria).

## Sequenza

Seguire l’ordine della tabella. Il percorso obbligatorio termina con la 44.

Merge e Pull arrivano subito dopo il push e la risoluzione dei conflitti, perché servono ogni giorno. Force push, tag, push parziale e stash selettivo seguono.

| N. | Stato | Funzionalità | Requisiti di chiusura | PR o evidenza |
|---|---|---|---|---|
| 01 | Fatta | [Progetto WPF vuoto e release portabile](./01_empty_project.md) | UI 05, 12, 18 | [PR #1](https://github.com/deprecabile/deprecabile_version_control_gui/pull/1) |
| 02 | Fatta | [Controlli obbligatori e pacchetto con GitHub Actions](./02_ci_cd.md) | Tecnica | [PR #1](https://github.com/deprecabile/deprecabile_version_control_gui/pull/1) |
| 03 | Fatta | [Controllo di Git all’avvio](./03_git_startup.md) | UI 01–02 | [PR #10](https://github.com/deprecabile/deprecabile_version_control_gui/pull/10) |
| 04 | Fatta | [Schermata iniziale e preferenze](./04_settings.md) | HOME 01 · UI 10–11, 13–15, 22 | [PR #11](https://github.com/deprecabile/deprecabile_version_control_gui/pull/11) |
| 05 | Da fare | [Apertura e finestre indipendenti](./05_open_repository.md) | HOME 06–08, 17, 19 · UI 04 · BR 01 | — |
| 06 | Da fare | [Repository recenti](./06_recent_repositories.md) | HOME 02–05, 16 | — |
| 07 | Da fare | [Refresh, avanzamento e Console](./07_console.md) | UI 06–07, 20–21 | — |
| 08 | Da fare | [Stato e selezione del working tree](./08_working_tree.md) | WT 01–04, 07, 10, 14, 18, 21, 26 · UI 19 | — |
| 09 | Da fare | [Cronologia navigabile con grafo](./09_history.md) | LOG 01–02, 15–16, 18–21, 42 | — |
| 10 | Da fare | [Filtri combinabili del Log](./10_history_filters.md) | LOG 23–24 | — |
| 11 | Da fare | [Ispezione e copia di più commit](./11_commit_inspection.md) | LOG 03, 05, 22, 25–27, 29–30 | — |
| 12 | Da fare | [Confronto affiancato delle modifiche](./12_working_diff.md) | WT 05–06, 15–17, 25 | — |
| 13 | Da fare | [Diff dei file dei commit selezionati](./13_history_diff.md) | LOG 04, 28 | — |
| 14 | Da fare | [Confronto di un commit con i file locali](./14_compare_local.md) | LOG 33 | — |
| 15 | Da fare | [Commit dei soli file selezionati](./15_selected_commit.md) | WT 08–09, 11–13, 27 · UI 08 · LOG 07 | — |
| 16 | Da fare | [Ripristino dei file tracciati](./16_rollback.md) | WT 22 | — |
| 17 | Da fare | [Gestione dei file untracked](./17_untracked.md) | WT 23–24 | — |
| 18 | Da fare | [Esplorazione del repository](./18_file_tree.md) | FILE 01, 13–16, 24 | — |
| 19 | Da fare | [Modifica e salvataggio dei file di testo](./19_text_editor.md) | FILE 03, 05–09, 17–21 | — |
| 20 | Da fare | [Lettura e modifica del Markdown](./20_markdown.md) | FILE 02, 04, 11–12, 22–23 | — |
| 21 | Da fare | [Selettore e cambio di branch](./21_switch_branch.md) | BR 02–03, 26–29 | — |
| 22 | Da fare | [Rinomina ed eliminazione di branch locali](./22_local_branches.md) | BR 30–31 | — |
| 23 | Da fare | [Nuovo branch da un commit](./23_branch_from_commit.md) | LOG 31 | — |
| 24 | Da fare | [Clone da Home con annullamento sicuro](./24_clone.md) | HOME 09–15, 18 · BR 10–11, 36 | — |
| 25 | Da fare | [Aggiornamento esplicito dei remoti](./25_fetch.md) | BR 12–13, 35, 41 · UI 09 | — |
| 26 | Da fare | [Anteprima e push ordinario](./26_push.md) | BR 06–07, 17–19, 37 | — |
| 27 | Da fare | [Commit seguito dall’anteprima di push](./27_commit_and_push.md) | WT 19–20 | — |
| 28 | Da fare | [Riconoscimento e annullamento delle operazioni sospese](./28_pending_operation.md) | CONF 01, 03, 17 | — |
| 29 | Da fare | [Risoluzione dei conflitti testuali](./29_text_conflicts.md) | CONF 04–13, 18–19 · FILE 25 · UI 17 | — |
| 30 | Da fare | [Conflitti binari, di eliminazione, di rinomina e di submodule](./30_other_conflicts.md) | CONF 14 | — |
| 31 | Da fare | [Completamento e ripresa dopo un conflitto](./31_continue_operation.md) | CONF 02, 15–16 | — |
| 32 | Da fare | [Merge nel branch corrente](./32_merge.md) | BR 08–09, 22 | — |
| 33 | Da fare | [Pull con scelta fra merge e rebase](./33_pull.md) | BR 04–05, 14–16, 24, 34 · UI 16, 23 | — |
| 34 | Da fare | [Force push vincolato all’anteprima](./34_force_push.md) | BR 20–21 | — |
| 35 | Da fare | [Eliminazione di un branch remoto](./35_delete_remote_branch.md) | BR 32 · LOG 17 | — |
| 36 | Da fare | [Creazione locale di un tag](./36_new_tag.md) | LOG 32 | — |
| 37 | Da fare | [Pubblicazione esplicita di un tag](./37_publish_tag.md) | LOG 43 | — |
| 38 | Da fare | [Push fino al commit selezionato](./38_partial_push.md) | LOG 34–35 | — |
| 39 | Da fare | [Mettere da parte e ripristinare file selezionati](./39_selective_stash.md) | BR 38–40 | — |
| 40 | Da fare | [Cherry-pick di uno o più commit](./40_cherry_pick.md) | LOG 37 | — |
| 41 | Da fare | [Revert e protezione delle modifiche locali](./41_revert.md) | LOG 36, 38 · BR 23, 25 | — |
| 42 | Da fare | [Reset con anteprima delle perdite](./42_reset.md) | LOG 39–40 · FILE 10 | — |
| 43 | Da fare | [Correzione del messaggio di un commit storico](./43_edit_message.md) | LOG 41 | — |
| 44 | Da fare | [Squash di commit contigui](./44_squash.md) | LOG 06, 08–14, 44 · BR 33 | — |
| 45 | Facoltativa | [Ricerca globale con Ctrl+H (opzionale)](./45_search_opzionale.md) | FILE 26–31 | — |

## Perimetro e copertura

Le sette specifiche contengono **203 ID**. Ogni ID è assegnato una sola volta nella tabella. Non riempire numeri mancanti né riutilizzare ID ritirati. Se cambia il target, aggiornare nella stessa modifica le assegnazioni, le prove e i totali.

| Specifica | Percorso obbligatorio | Solo 45 |
|---|---:|---:|
| [UI e navigazione](../to_be/01_ui_e_navigazione.md) | 22 | — |
| [Branch e remoti](../to_be/02_branch_e_remotes.md) | 41 | — |
| [Working tree e commit](../to_be/03_working_tree_e_commit.md) | 27 | — |
| [Git Log](../to_be/04_git_log.md) | 44 | — |
| [File ed editor](../to_be/05_esplora_file_e_viewer.md) | 25 | 6 |
| [Conflitti](../to_be/06_conflitti.md) | 19 | — |
| [Home e clone](../to_be/07_schermata_iniziale_e_clone.md) | 19 | — |
| **Totale** | **197** | **6** |

**Eccezione esplicita per la ricerca globale.** La tappa 45 è l’unica facoltativa, eseguibile dopo la 44. Comprende FILE-26–31, la voce Search di UI-17 e Ctrl+H di UI-23. Queste due sole parti degli ID UI si verificano nella 45. Il resto di UI-17 e UI-23, inclusa la ricerca locale Ctrl+F, resta obbligatorio. Prima della 45 non mostrare Search e non assegnare Ctrl+H.

Alla chiusura della 44 confrontare le specifiche con le prove delle tre suite. Per i 197 ID obbligatori esigere tutti i comportamenti previsti nel percorso, incluse le verifiche visive, e nessuna lacuna oltre all’eccezione dichiarata. Registrare **Percorso obbligatorio completato**. La 45 può restare **Facoltativa** senza bloccare il pacchetto. Per dichiarare la **copertura integrale di to_be** occorrono anche la 45 e tutte le prove dei 203 ID, comprese entrambe le parti UI della ricerca.

## Regole durante lo sviluppo

- **Work in progress**. Finché il target non è integralmente soddisfatto, implementare solo il formato e il comportamento correnti. Nessuna migrazione, configurazione storica, conversione di vecchi dati, porting, alias di compatibilità o doppio percorso. Quando cambia una decisione, sostituire direttamente codice, specifica e test interessati. Conservare il recupero dei file illeggibili e i valori predefiniti previsti oggi. Non cancellare dati dell’utente per semplificare una prova.
- **Specifiche e TDD**. Seguire [metodologia TDD](../metodologia_tdd.md). Risolvere prima le ambiguità nel target. Per ogni comportamento vedere fallire un test eseguibile, implementare il minimo e rifattorizzare a suite verde. Un errore di compilazione non vale come prova. Usare `[Requirement("WT-01")]` con l’ID pertinente. Nessun ID fittizio per test tecnici. Le parti puramente grafiche si provano a mano. Ogni regressione riceve un test.
- **Struttura**. Rispettare [architettura](../architettura.md) e [design pattern](../design_patterns.md). Tenere logica e ViewModel nella libreria senza WPF, UI e codice in inglese, dipendenze per costruttore e composizione manuale. Solo Markdig nella libreria e AvalonEdit nell’app quando servono. Mantenere un solo tema scuro e verificare leggibilità, reattività e le soglie di avvio e memoria di [architettura §1](../architettura.md).
- **Git e dati**. Applicare le regole del runner a ogni comando, inclusi separatori di opzioni e percorsi letterali, hash opachi e formati indipendenti dalla configurazione. Ogni comando applica la propria riga della [tabella delle opzioni forzate](./03_git_startup.md#opzioni-forzate). Il disco è la fonte dei dati, la sessione pubblica snapshot interi, i ViewModel possiedono le selezioni. Nessun I/O sul thread UI. Una mutazione per sessione, mai in coda, rilettura anche su errore, nessuna eliminazione di lock esterni. Niente credenziali nell’app o nei rapporti.
- **Prove**. Nei test senza Git usare fake manuali solo per confini esterni, tempo controllato e campioni da Git reale annotati con comando e versione. Provare le operazioni remote in `GitTests` contro un repository bare locale e riservare `RemoteTests` a clone HTTPS, autenticazione e rifiuti del server. Le operazioni solo locali non richiedono mai `RemoteTests`. Per ogni comando introdurre almeno una prova reale e per i flussi principali arrivare dal ViewModel al disco. Usare repository temporanei isolati, mai il checkout del progetto. Coprire dove pertinente repository vuoto, detached HEAD, SHA-256, spazi, accenti, nomi speciali, file grandi o binari, concorrenza, errori e annullamento.
- **Esclusioni**. Niente remoti SSH nella prima release, build o debug da IDE nell’app, amend, commit di porzioni di file o download dei submodule nel clone.

## Chiusura obbligatoria

Questa lista fa parte di **ogni scheda**, inclusa la 45 se avviata. La tappa 01 crea gli strumenti richiesti. La 02 introduce i controlli su GitHub. Da allora si riutilizzano senza eccezioni.

1. **Accettazione**. Controllare i requisiti assegnati, i casi negativi e i flussi precedenti interessati. Provare le parti WPF nel pacchetto. Confrontare gli ID definiti, assegnati e testati. Gli ID ancora scoperti devono appartenere esclusivamente a lavoro successivo. Nessuna prova fallita, saltata o lasciata in sospeso per chiudere una tappa.
2. **Suite complete**. Eseguire `Tests` e `GitTests` in Release e compilare separatamente `RemoteTests`. Eseguire anche `RemoteTests` **a mano, prima del pacchetto di chiusura**, solo nelle tappe la cui scheda lo richiede (24, 25, 26, 34, 35, 37 e 38) e quando si modificano clone, comandi di rete, autenticazione o interpretazione degli errori del remoto, secondo [metodologia §3.4](../metodologia_tdd.md). Le altre tappe non lo richiedono. Un ambiente di prova mancante blocca la chiusura.
3. **Prova della release**. Misurare avvio e memoria e confrontarli con le soglie di [architettura §1](../architettura.md). Usare lo script completo della tappa 01 dalla radice. Verificare l’EXE in `C:\dev\prj\gitgui\release`, il contenuto minimo e l’avvio da ZIP riestratto in una directory vuota fuori dal checkout. Ripetere la prova della scheda e, dalla 02, un flusso precedente, poi chiudere e riaprire l’app. Il pacchetto deve funzionare fino alla tappa corrente. Per questa verifica locale non servono un tag né una pubblicazione.
4. **Indice e integrazione**. Inserire nella riga **Fatta** e il riferimento alla PR o alla prova locale, aggiornare riepilogo e prossima tappa. Registrare esiti, prova manuale e SHA-256 del pacchetto nella PR o nel rapporto di verifica. Includere indice, codice, documentazione e test nello stesso cambiamento. La riga è definitiva solo dopo il commit, i controlli verdi sulla revisione finale e l’integrazione. Dalla 02 passare per PR con controllo obbligatorio. Se qualcosa fallisce, correggere e ripetere le verifiche prima di avanzare.
5. **Checkout pulito**. Sulla revisione integrata ripetere la generazione del pacchetto e l’avvio. Verificare che non restino operazioni Git in sospeso, modifiche staged, non staged o file non tracciati. Non aggiungere gli artefatti al commit. Il comando finale deve riuscire senza stampare righe. Solo allora iniziare la tappa successiva.

### Comandi di verifica da PowerShell

Dalla radice, dopo la realizzazione di 01, interrompere la sequenza a ogni errore. Lo script completo esegue entrambe le suite locali. La modalità rapida serve durante il ciclo TDD.

```powershell
.\build_release.ps1 --testOnly
```

Quando è richiesta la suite remota, lanciare esplicitamente il comando seguente **solo** nell’ambiente isolato di [metodologia §3.3](../metodologia_tdd.md). Scrive su questo stesso remoto nei soli riferimenti `test/<id-esecuzione>/<scenario>`. Richiedere hook pre-push attivo anche nei clone, GCM già configurato senza interazione, rifiuto di operazioni fuori prefisso e pulizia dei riferimenti creati anche su errore. Non inserirlo nello script di release o in Actions.

```powershell
dotnet test --project test/Deprecabile.GitGui.RemoteTests -c Release
```

Per ogni chiusura, dopo le prove applicabili, generare il pacchetto e controllare il checkout dopo l’integrazione.

```powershell
.\build_release.ps1
if (-not $?) { throw 'Creazione del pacchetto fallita' }
.\check_checkout.ps1
```

### Controllo del checkout

La 01 introduce `check_checkout.ps1` alla radice con il controllo seguente, da riutilizzare dalla 02 anche in CI. Eseguirlo dalla radice del checkout da verificare. Un rebase in pausa può avere indice e file puliti. Chiedere a Git i percorsi effettivi anche nei worktree collegati. Gli stash salvati sono dati locali e non costituiscono un’operazione in corso. Il controllo segnala eventuali blocchi senza rimuovere file o interrompere operazioni.

```powershell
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
```
