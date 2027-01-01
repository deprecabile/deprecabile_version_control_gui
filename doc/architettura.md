# Architettura — Deprecabile Version Control GUI

Questo documento descrive la struttura tecnica dell'applicazione. Il comportamento visibile all'utente è definito in [to_be/](./to_be/README.md), i principi di scrittura del codice in [design_patterns.md](./design_patterns.md), il processo di sviluppo e i test in [metodologia_tdd.md](./metodologia_tdd.md).

## 1. Vincoli principali

| Tema | Decisione |
|---|---|
| Piattaforma | Windows desktop, `win-x64` |
| Framework | .NET 11, WPF |
| Distribuzione | Archivio zip self-contained, senza installer né permessi amministrativi |
| Motore Git | Eseguibile `git` trovato nel `PATH`, versione minima 2.40 |
| Dipendenze di produzione | Solo Markdig e AvalonEdit |
| Configurazione | Sempre in `%APPDATA%` |
| Lingua | Codice e interfaccia in inglese, nessun supporto i18n |

Requisiti non funzionali:

- avvio rapido e consumo di memoria ridotto rispetto a un IDE completo;
- interfaccia sempre reattiva: nessuna operazione Git o di I/O sul thread UI;
- logica interamente testabile senza finestre e senza `git`.

---

## 2. Struttura della solution

```text
src/
  Deprecabile.GitGui/            libreria, net11.0, nessun riferimento a WPF
    Domain/
    Application/
    Infrastructure/
    Presentation/                ViewModel
    Composition/
  Deprecabile.GitGui.App/        applicazione WPF, net11.0-windows
test/
  Deprecabile.GitGui.Tests/       test senza git
  Deprecabile.GitGui.GitTests/    test con git reale, in locale
  Deprecabile.GitGui.RemoteTests/ test sul remoto, fuori dalla solution, solo manuali
```

La separazione in due progetti di produzione garantisce in compilazione il confine più importante: **nulla di ciò che sta nella libreria, ViewModel compresi, può usare tipi WPF**.

I confini interni alla libreria sono invece namespace e il compilatore non li protegge. Li verifica un test di architettura (vedi [metodologia_tdd.md](./metodologia_tdd.md)).

### 2.1 Dipendenze tra strati

```text
App WPF ──► Presentation ──► Application ──► Domain ◄── Infrastructure
```

| Strato | Può dipendere da |
|---|---|
| `Domain` | nessun altro strato |
| `Application` | `Domain` |
| `Infrastructure` | `Domain` |
| `Presentation` | `Application`, `Domain` |
| `Composition` | tutti gli strati della libreria |
| App WPF | `Composition`, `Presentation`, `Domain` |

### 2.2 Domain

- Modelli immutabili: `CommitSummary`, `WorkingTreeEntry`, `BranchInfo`, `DiffDocument`.
- Regole pure, ad esempio la validità di una selezione per lo squash.
- Contratti verso l'esterno: `IGitProcessRunner`, `IFileSystem`, `IRepositoryWatcher`, `ISettingsStore`, `IClipboardService`, `IUiDispatcher`.

### 2.3 Application

- Costruzione degli argomenti per `git`.
- Parsing dell'output in modelli tipizzati.
- Casi d'uso (clone, commit, checkout, fetch, pull, push, merge, rebase, cherry-pick, revert, reset, squash, modifica del messaggio, risoluzione dei conflitti).
- Sessione e stato del repository (sezione 4).

### 2.4 Infrastructure

- Individuazione ed esecuzione di `git`.
- Accesso al filesystem e osservazione delle modifiche su disco.
- Lettura e scrittura della configurazione.

### 2.5 Presentation

I ViewModel espongono proprietà osservabili e comandi, e delegano la logica allo strato `Application`. `ICommand` e `INotifyPropertyChanged` fanno parte della libreria base di .NET, quindi non richiedono WPF.

### 2.6 App WPF

Contiene solo ciò che richiede WPF:

- View XAML, stili e risorse, con code-behind limitato ad aspetti grafici;
- implementazioni dei contratti legati alla UI, come `IClipboardService` e `IUiDispatcher`;
- traduzione dei modelli della libreria in elementi visivi, senza decisioni applicative.

Editor di testo, diff ed editor dei conflitti usano **AvalonEdit** (sezione 6). Per il Markdown, la libreria usa **Markdig** e produce un modello di documento immutabile; l'app si limita a convertirlo in elementi WPF. In questo modo la parte con logica resta testabile.

I colori della sintassi predefiniti di AvalonEdit sono pensati per uno sfondo chiaro: vengono sostituiti con quelli del tema, secondo le regole in [design_patterns.md](./design_patterns.md).

### 2.7 Composizione

Gli oggetti si collegano a mano, senza container. `Composition` espone una factory pubblica che costruisce la sessione di un repository e i suoi ViewModel. L'app le fornisce soltanto le implementazioni legate a WPF, quindi le classi interne della libreria possono restare `internal`.

---

## 3. Integrazione con `git`

### 3.1 Individuazione

- All'avvio l'app cerca `git.exe` nelle directory assolute del `PATH` e da quel momento usa **il percorso assoluto trovato**. Lanciare semplicemente `git` farebbe cercare a Windows anche nella directory corrente, che potrebbe essere un repository non fidato.
- Se `git` manca, non è eseguibile o è più vecchio della versione minima, l'utente riceve un messaggio specifico per il caso.

### 3.2 Esecuzione

- Gli argomenti si passano come lista (`ProcessStartInfo.ArgumentList`), mai come stringa concatenata e mai attraverso una shell.
- I percorsi seguono sempre `--`. I nomi di branch e revisioni sono preceduti da `--end-of-options` dove il comando lo supporta, così un nome che inizia con `-` non diventa un'opzione.
- `stdout` e `stderr` si leggono contemporaneamente, per evitare blocchi quando uno dei due buffer si riempie.
- Per le operazioni lunghe, come clone e fetch, `git` riceve `--progress` e il runner inoltra le righe di `stderr` man mano che arrivano.
- Lo standard input è chiuso, salvo i comandi che lo usano esplicitamente.

Ogni processo riceve un ambiente controllato:

| Variabile | Valore | Motivo |
|---|---|---|
| `GIT_TERMINAL_PROMPT` | `0` | nessuna attesa su un terminale che non esiste |
| `GIT_LITERAL_PATHSPECS` | `1` | i caratteri speciali nei nomi file non sono interpretati |
| `LC_ALL` | `C` | messaggi indipendenti dalla lingua del sistema |
| `GIT_OPTIONAL_LOCKS` | `0`, solo in lettura | le letture non contendono `index.lock` |

I comandi che potrebbero aprire un editor ricevono il messaggio in modo esplicito, così l'editor non si apre mai.

### 3.3 Output

- Gli hash sono identificatori opachi: i repository possono usare SHA-1 (40 caratteri) o SHA-256 (64), quindi il codice non presuppone mai una lunghezza fissa.
- Si usano formati pensati per le macchine: `--porcelain=v2`, `-z`, `--format=...`.
- Le opzioni esplicite prevalgono sulla configurazione utente che altera l'output, ad esempio `--no-color` e `--no-ext-diff`. Lo stesso vale per la configurazione che cambia il comportamento, come `--ff` e `--no-autostash`.
- Il runner restituisce `stdout` come **byte**. Metadati e percorsi si decodificano in UTF-8; il contenuto dei file, diff comprese, può avere altre codifiche e si decodifica separatamente.

### 3.4 Credenziali

**L'app non chiede, non legge e non salva mai credenziali** (requisito BR-10). L'autenticazione è delegata agli strumenti configurati nel sistema, come Git Credential Manager e l'agente SSH.

Ne derivano due vincoli: nessun contratto o modello dell'app rappresenta una password o un token, e le credenziali eventualmente contenute nell'URL di un remoto vengono oscurate prima di mostrare comandi, output o errori.

---

## 4. Sessione e stato del repository

Ogni finestra lavora su **un solo repository** e possiede una propria `RepositorySession`, che comprende stato, esecuzione dei comandi e osservazione del disco. Un processo può avere più finestre; le sessioni non condividono stato mutabile.

La sessione nasce quando si apre un repository. La schermata iniziale e il clone funzionano senza sessione: il clone usa lo stesso runner e, al termine, ne fa creare una per il nuovo repository.

### 4.1 Contenuto dello stato

- La fonte di verità definitiva è **il repository su disco**. Lo stato in memoria ne è una proiezione.
- Lo stato contiene solo dati del repository: branch corrente, branch, working tree, stash locali, parte di log caricata, comando in esecuzione, operazione in sospeso (merge, rebase, cherry-pick o revert).
- È uno snapshot immutabile: ogni aggiornamento lo sostituisce per intero, quindi le viste non osservano mai uno stato parziale.
- **La selezione non ne fa parte**: appartiene al ViewModel della vista in cui avviene. Dopo un aggiornamento, il ViewModel rimuove dalla selezione gli elementi che non esistono più, ad esempio i commit riscritti da uno squash.

### 4.2 Riallineamento

Lo stato si rilegge da `git`:

- al termine di ogni comando mutante, **anche se fallito**: un merge in conflitto, per esempio, modifica comunque il repository;
- su richiesta dell'utente e quando torna sulla finestra;
- quando viene rilevata una modifica esterna.

Le notifiche del filesystem possono arrivare a raffica o andare perse. Valgono quindi solo come indizio: si raggruppano e provocano una rilettura, ma non aggiornano mai direttamente lo stato.

---

## 5. Concorrenza e prestazioni

- **Comandi mutanti**: uno alla volta per sessione. Mentre uno è in corso gli altri sono disabilitati, non accodati, perché un comando in coda agirebbe su uno stato che l'utente non ha ancora visto.
- **Letture**: possono procedere in parallelo. Una nuova selezione cancella la lettura precedente, e un risultato arrivato in ritardo viene scartato.
- **Cancellazione**: le letture si interrompono terminando il processo e i suoi figli. I comandi mutanti locali non si interrompono, per non lasciare il repository a metà. Le operazioni di rete si interrompono solo su richiesta esplicita, seguita da un riallineamento.
- **Pull**: non usa `git pull`, ma `git fetch` seguito da un comando di integrazione separato. Solo il primo è annullabile, e tra i due l'app può chiedere all'utente come procedere. L'intera sequenza conta come un solo comando mutante.
- **Anteprima di push**. Un solo caso d'uso costruisce una proposta immutabile con ref locale e hash della punta, hash sorgente da inviare, remoto e ref completa di destinazione. Alla conferma, dentro la mutazione, rilegge branch e punta da Git. In caso di differenza richiede una nuova conferma su dati aggiornati. Invia sempre `<hash-sorgente>:refs/heads/<branch>` per evitare che uno spostamento successivo della ref locale cambi la sorgente. Per il push parziale la sorgente è il commit selezionato. Se è stato richiesto un nuovo upstream, collegare il branch esplicitamente solo dopo il successo e previa verifica del branch interessato.
- **Force push**. Alla protezione della sorgente aggiunge `--force-with-lease=<ref>:<hash-remoto>` con l'hash remoto mostrato nell'anteprima, mai `--force` né la forma senza hash. Un fetch successivo non deve alterare il valore confermato.
- **Clone**: se viene annullato, il processo è terminato bruscamente e `git` può non ripulire la destinazione. Lo fa l'app, che elimina solo ciò che ha creato quel tentativo e mai una cartella preesistente.
- **Commit**: usa `git commit --only` con l'elenco dei file selezionati, passato tramite standard input per non superare il limite di lunghezza della riga di comando di Windows. Ciò che è in staging ma non selezionato resta intatto. I file untracked vengono prima aggiunti all'indice; per un file rinominato si passano entrambi i percorsi. Il completamento di un merge fa eccezione e usa un commit dell'intero indice, perché `git` non ammette commit parziali in quel caso.
- **Squash e modifica del messaggio**: condividono lo stesso meccanismo e non usano `rebase`. I commit selezionati sono contigui, quindi il contenuto del risultato è quello del più recente tra loro; cambiare un messaggio è il caso con un solo commit. L'app crea il nuovo commit con `git commit-tree`, ricrea allo stesso modo i commit successivi con contenuto e metadati originali e sposta il branch con `git update-ref`, indicando anche l'hash di partenza atteso. Fino a quell'ultimo passo il branch non cambia, quindi un errore non lascia il repository a metà. I vecchi commit restano recuperabili dal reflog. Le eventuali firme GPG o SSH dei commit ricreati vanno perse.
- **Stash selettivo**. Creazione e ripristino sono mutazioni locali distinte e richieste dall'utente. Disabilitare entrambe durante operazioni sospese e gestire prima i buffer non salvati. Un semplice filtro di percorsi su `stash push` può includere lo staging di file esclusi. Preparare un indice temporaneo con la base e il solo staging selezionato tramite `GIT_INDEX_FILE` limitato ai processi interessati. Verificare che gli alberi dello stash contengano solo le modifiche richieste.
- **Pop stash**. Provare il ripristino in una copia isolata che riproduca HEAD, indice e modifiche locali e abbia un proprio elenco degli stash. Se emergono conflitti o effetti su file estranei, fermarsi. Prima del comando reale ricontrollare HEAD, indice e file. Rileggere l'elenco da Git e risolvere l'hash scelto nel selettore corrente `stash@{n}`. Se la corrispondenza manca o è ambigua, richiedere una nuova scelta. Eseguire `git stash pop --index stash@{n}` sul repository reale. Git ripristina anche lo staging e rimuove la voce in caso di successo. Nessun `drop` aggiuntivo. Rileggere sempre elenco, indice e working tree. In caso di conflitto o errore mostrare anche eventuali effetti parziali, senza ritentare né azzerare l'indice.
- **Ricerca nei file**: usa `git grep --untracked`, che rispetta `.gitignore`. Il codice di uscita 1 significa "nessun risultato" e non è un errore. Come le altre letture, si annulla quando ne parte una nuova.
- **Lock esterni**: se un altro programma detiene `index.lock`, l'app mostra l'errore e non elimina mai il file.
- **Grandi volumi**: il log si carica a pagine e le liste sono virtualizzate. File e diff oltre una soglia configurabile si caricano solo su conferma dell'utente.

---

## 6. Modifica dei file e conflitti

### 6.1 Modifica e salvataggio

Queste regole valgono sia per l'editor di testo sia per quello dei conflitti.

- **Modello di modifica**: il testo e lo stato "non salvato" stanno nella libreria. Il controllo AvalonEdit inoltra ogni modifica come posizione, testo rimosso e testo inserito; la logica resta così testabile senza WPF.
- **Scrittura**: un solo componente salva i file del repository. Conserva codifica, BOM e fine riga, controlla che il file non sia cambiato su disco dall'apertura e lo sostituisce passando da un file temporaneo.
- **Comandi Git**: finché un comando mutante è in corso, il salvataggio è disabilitato.

### 6.2 Risoluzione dei conflitti

Il comportamento è definito in [to_be/06_conflitti.md](./to_be/06_conflitti.md).

- **Stato in sospeso**: si ricava dal repository e non da ciò che l'app ricorda di aver avviato. Così sopravvive a un riavvio e comprende le operazioni iniziate altrove.
- **Versioni di partenza**: antenato comune e due lati si leggono dall'indice di `git`, non dai marcatori nel file di lavoro, che potrebbe essere già stato modificato.
- **Calcolo dei conflitti**: è delegato a `git merge-file`, su file temporanei e con marcatori di lunghezza non ambigua rispetto al contenuto. L'app non implementa un proprio algoritmo di merge.
- **Modello del risultato**: estende il modello di modifica per composizione, aggiungendo i conflitti aperti e la loro posizione nel testo.
- **Risoluzione parziale**. Il risultato parziale vive solo nel modello di modifica della scheda. Finché restano blocchi aperti nel file, il comando di salvataggio è disabilitato. Alla riapertura si ricostruisce il risultato dagli stadi dell'indice, senza bozze persistenti né scritture sul file di lavoro.
- **Conferma**. A zero blocchi aperti nel file, il salvataggio usa il componente comune. Solo dopo la scrittura riuscita il file può essere segnato come risolto con `git add`.

---

## 7. Errori

- I fallimenti previsti di `git` sono valori di ritorno con comando, codice di uscita e `stderr`, non eccezioni (vedi [design_patterns.md](./design_patterns.md)).
- Il messaggio per l'utente spiega il problema e rende consultabile l'output originale di `git`.
- Le eccezioni non gestite vengono intercettate nell'app WPF e mostrate all'utente.

---

## 8. Configurazione

- Le preferenze si trovano in `%APPDATA%\DeprecabileVersionControlGui\settings.json`, pensato per essere modificato anche a mano. L'app non scrive nella propria cartella né nel Registro di Windows.
- I repository recenti stanno nella stessa cartella, in un file distinto, `recent.json`: sono dati che l'app aggiorna a ogni apertura, non preferenze. Così `settings.json` viene riscritto solo quando l'utente cambia qualcosa nei Settings.
- Il formato è JSON, gestito con `System.Text.Json`. In lettura sono ammessi commenti e virgole finali; i commenti non vengono conservati quando l'app riscrive il file.
- L'app scrive i percorsi con `/` (`C:/dev`), perché in JSON ogni `\` andrebbe raddoppiato. In lettura accetta entrambe le forme.
- La scrittura avviene su un file temporaneo che poi sostituisce l'originale, così un'interruzione non lo danneggia.
- Se il file è illeggibile, l'app parte con i valori predefiniti, conserva una copia del file e avvisa l'utente. Un singolo valore non valido viene sostituito con quello predefinito senza scartare gli altri.
- Le finestre dello stesso processo condividono un solo componente di configurazione. Tra processi diversi prevale l'ultima scrittura.

---

## 9. Build e release

- La release è una cartella self-contained compressa in zip, compilata con ReadyToRun per ridurre i tempi di avvio. Trimming e NativeAOT non si usano, perché WPF non li supporta. Si includono solo le risorse in inglese (`SatelliteResourceLanguages=en`).
- La pipeline ordinaria compila ed esegue i test senza `git`. Ignora i branch `test/**`, riservati ai test sul remoto (vedi [metodologia_tdd.md](./metodologia_tdd.md)).
- La pipeline di release aggiunge un job con i test locali su `git` reale; il pacchetto si pubblica solo se entrambe le suite passano.
- I test sul remoto non fanno parte di nessuna pipeline: si lanciano a mano.
