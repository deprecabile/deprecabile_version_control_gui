# 01 — Progetto WPF vuoto e release portabile

Aprire e chiudere una finestra vuota dal pacchetto Windows x64, anche su un computer senza runtime .NET installato. Questa prima versione non richiede un repository.

## Requisiti da chiudere

[UI](../to_be/01_ui_e_navigazione.md) `UI-05`, `UI-12`, `UI-18`

## Lavoro in ordine TDD

1. Creare la solution alla radice con i due progetti di produzione e i due progetti MSTest locali indicati in [architettura §2](../architettura.md). Tenere `Deprecabile.GitGui.RemoteTests` fuori dalla solution ma compilabile per percorso. Fissare l’SDK .NET 11 e documentare il comando di build da checkout pulito.
2. Separare la libreria `net11.0` dalla WinExe WPF `net11.0-windows`. Avviare una finestra indipendente per processo, solo titolo in inglese e tema scuro con colori semantici in una risorsa unica. Intercettare e mostrare gli errori imprevisti al confine WPF. Nessuna voce fittizia.
3. Preparare `InternalsVisibleTo`, attributo MSTest `Requirement` e controllo degli ID nei sorgenti di tutte e tre le suite. Fallire sugli ID ignoti, elencare gli scoperti. Verificare dai sorgenti anche dipendenze nei corpi dei metodi e colori fuori tema. Provare i controlli con violazioni mirate, poi rimuoverle.
4. Creare alla radice `build_release.ps1` con il contratto sotto. Aggiungere `/release/` al .gitignore e usare `/artifacts/` per ZIP, lavoro temporaneo e rapporti non distribuibili. Aggiornare le istruzioni nel README. Verificare che build e test non sporchino il checkout.
5. In `GitTests` introdurre un primo test reale di ambiente con `git --version` e repository temporaneo isolato. Non far dipendere la finestra vuota dal risultato. In `Tests` verificare i vincoli osservabili sui sorgenti e la configurazione di avvio, lasciando il rendering al controllo manuale.
6. Creare `check_checkout.ps1` come indicato nel [controllo del checkout](./indice_roadmap.md#controllo-del-checkout). Tenerlo separato dalla build per poter generare e provare il pacchetto anche durante lo sviluppo.

## Contratto di `build_release.ps1`

Riprendere il flusso di VerbaFabula in uno script autonomo. Risolvere i percorsi da `$PSScriptRoot`, anche se invocato da un’altra directory. Gestire `--help`, rifiutare opzioni sconosciute e controllare `$LASTEXITCODE` dopo ogni programma esterno.

| Comando da PowerShell | Risultato |
|---|---|
| `.\build_release.ps1 --testOnly` | Build Release, compilazione separata di RemoteTests e suite Tests senza Git. Nessun pacchetto. |
| `.\build_release.ps1 --gitTestOnly` | Build Release e suite GitTests con il Git trovato nel PATH. Nessun pacchetto. |
| `.\build_release.ps1` | Come `--testOnly`, poi GitTests, pubblicazione, ZIP, verifica e installazione locale. |
| `.\build_release.ps1 --skipTests` | Solo pubblicazione, ZIP, verifica e installazione locale, per la release di un commit già provato. Non basta per chiudere una tappa. |
| `.\build_release.ps1 --skipZip` | Stessi controlli sulla cartella, senza produrre l’archivio. Non basta per chiudere una tappa. |

1. **Compilazione**. Usare `global.json`, MSTest e Microsoft.Testing.Platform coerenti in locale e CI. Salvare i TRX, fallire se una suite prevista non esegue test. Nessuna invocazione implicita di RemoteTests. Pacchetto locale DEV. Se è impostata `GITGUI_RELEASE_VERSION`, validare `X.Y.Z`, rilevare HEAD e controllare sull’EXE versione file `X.Y.Z.0` e versione prodotto `X.Y.Z+<commit>`.
2. **Pubblicazione**. Acquisire un lock esclusivo e pubblicare in una directory temporanea univoca sullo stesso volume. Usare `dotnet publish` sull’app in Release, `win-x64`, self-contained, con `PublishSingleFile=true`, `IncludeNativeLibrariesForSelfExtract=true`, `PublishReadyToRun=true`, `SatelliteResourceLanguages=en`, `PublishTrimmed=false`, `PublishAot=false`. Tenere i simboli fuori dal pacchetto. Vedi [distribuzione a file singolo di .NET](https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/overview).
3. **Contenuto minimo**. Ottenere direttamente `C:\dev\prj\gitgui\release\Deprecabile.GitGui.exe` in questo checkout. Ammettere solo componenti indispensabili e licenze richieste. Provare caricamento, testo e rendering WPF su macchina pulita. In VerbaFabula il progetto desktop esclude dal bundle `DirectWriteForwarder.dll`, `ijwhost.dll` e `vcruntime140_cor3.dll` con `ExcludeFromSingleFile`. Verificare il caso su questo SDK e motivare ogni accessorio mantenuto. Fallire per file mancanti o estranei. Escludere Git, profilo, preferenze, test, PDB e log.
4. **Prova**. Comprimere il solo contenuto validato in `artifacts/Deprecabile.GitGui-win-x64.zip` tramite un file temporaneo. Riestrarre in una cartella vuota, confrontare percorsi e byte e avviare l’EXE estratto in modalità tecnica `--verify-install` con profilo isolato. Verificare caricamento di risorse e inizializzazione WPF, terminazione entro un limite e codice zero. La prova automatica integra quella visiva. Stampare percorsi e SHA-256 dello ZIP.
5. **Sostituzione**. Promuovere cartella e archivio solo dopo i controlli. Convalidare i percorsi assoluti, rifiutare collegamenti e destinazioni con dati estranei. Ripristinare gli artefatti precedenti in caso di errore, pulire solo i propri temporanei e rilasciare il lock. Provare lock concorrente, ZIP danneggiato e un file estraneo. Nessuna copia di vecchie configurazioni.

## Prove di accettazione

- Misurare avvio e memoria della finestra vuota con il metodo di [architettura §1](../architettura.md) e registrare i valori nella prova di chiusura. Devono già rientrare nelle soglie della schermata iniziale. Una soglia irraggiungibile si corregge qui, prima di costruirvi sopra.
- Da checkout pulito devono compilare anche i test fuori solution. Verificare che un ID inventato e un riferimento WPF nella libreria siano respinti. La suite locale deve trovare ed eseguire test reali.
- Pubblicare due volte, confrontare gli elenchi di file e verificare che lo ZIP contenga esattamente il contenuto distribuibile. Una pubblicazione fallita deve restituire errore senza presentare un vecchio pacchetto come nuovo.
- Provare il controllo in repository temporanei normali e worktree collegati. Deve accettare un checkout pulito anche con stash salvati, rifiutare modifiche e operazioni sospese, incluso un rebase fermo con status vuoto, e tornare verde dopo completamento o abort.

**Prova sul pacchetto estratto** — Estrarre in una cartella con spazi su Windows x64 senza .NET preinstallato. Su sistema non inglese avviare due volte, osservare due processi, titolo inglese e tema scuro. Chiudere il primo, usare e chiudere il secondo. Ripetere dalla cartella release senza elevazione.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 01 dell’indice nello stesso cambiamento.
