# Metodologia di sviluppo — Test Driven Development (TDD)

Lo sviluppo di **Deprecabile Version Control GUI** segue il TDD, guidato dalle specifiche in [to_be/](./to_be/README.md).

---

## 1. Principi

1. **La specifica guida i test.** Ogni funzionalità parte da un requisito di `doc/to_be/`. Se il requisito manca o è ambiguo, prima si corregge la specifica.
2. **Prima il test.** Non si scrive logica di produzione senza un test che fallisce.
3. **I test restano.** Sono la specifica eseguibile del progetto e proteggono dalle regressioni. Si eliminano solo se il requisito scompare.
4. **I cambiamenti seguono lo stesso ordine.** Prima la specifica, poi i test, infine il codice.
5. **Ogni bug diventa un test.** La correzione inizia da un test che riproduce il difetto.

---

## 2. Il ciclo Red – Green – Refactor

1. **Scelta**: individuare un solo comportamento verificabile nel requisito.
2. **RED**: scrivere il test e vederlo fallire per il motivo atteso.
3. **GREEN**: scrivere il codice minimo che lo fa passare, con il resto della suite verde.
4. **REFACTOR**: migliorare la struttura secondo [design_patterns.md](./design_patterns.md), senza cambiare comportamento.

**Un errore di compilazione non è un RED.** Se il tipo o il metodo non esiste ancora, se ne crea lo scheletro, con la sola firma e `throw new NotImplementedException()`. Il RED è valido quando il test viene eseguito e fallisce su un'asserzione o su quella eccezione.

### Cosa resta fuori dal ciclo

XAML, stili e adattatori dell'app WPF non hanno test automatici e si verificano a mano avviando l'applicazione. È accettabile solo perché non contengono logica: se un adattatore inizia a prendere decisioni, queste vanno spostate nella libreria.

---

## 3. Le tre suite

I test usano **MSTest** e si dividono in tre progetti, secondo ciò di cui hanno bisogno.

| | `Deprecabile.GitGui.Tests` | `Deprecabile.GitGui.GitTests` | `Deprecabile.GitGui.RemoteTests` |
|---|---|---|---|
| Usa `git` reale | no | sì | sì |
| Usa la rete | no | no, i remoti sono repository bare locali | sì |
| Usa il disco | solo per leggere sorgenti e specifiche nei test di struttura | cartelle temporanee | cartelle temporanee |
| `dotnet test` sulla solution | sì | sì | **no** |
| Pipeline ordinaria | sì | sì, anche con `git` 2.40 | no, solo compilazione |
| Pipeline di release | solo se il commit non l'ha già superata su `main` | come `Tests`, anche con `git` 2.40 | no |
| Avvio | a ogni ciclo | quando serve (sezione 3.4) | **solo esplicito, a mano** (sezione 3.4) |

### 3.1 Test senza `git`

- Costruzione degli argomenti e parsing dell'output.
- Regole di dominio, casi d'uso e stato della sessione.
- ViewModel: comandi, proprietà, transizioni, reazione agli errori.
- Flussi che combinano ViewModel e servizi, con `git` simulato.
- **Test di architettura**: verifica le dipendenze tra i namespace descritte in [architettura.md](./architettura.md). Analizza i sorgenti, perché la reflection sulle firme non vede i tipi usati nei corpi dei metodi.
- **Test sui colori**: verifica che nessun file dell'app, tranne quello del tema, contenga valori di colore.

Gli output di `git` usati come esempio provengono da **esecuzioni reali**, non sono inventati. Accanto a ciascuno si annotano il comando e la versione di `git` che lo hanno prodotto.

### 3.2 Test con `git` reale

- **Integrazione**: ogni comando usato dall'app ha almeno un test, in `GitTests` o in `RemoteTests`, che lo esegue davvero e ne interpreta l'output. È ciò che garantisce che gli esempi della prima suite siano ancora validi.
- **Accettazione**: i flussi principali di `doc/to_be/`, dal ViewModel al repository su disco. Pochi scenari per requisito; i casi limite restano nella prima suite.
- **Remoto locale**: fetch, pull, push, force push, push parziale, tag ed eliminazione di branch remoti si provano in `GitTests` contro un **repository bare** in una cartella temporanea. Un secondo clone locale simula l'altro sviluppatore che pubblica commit. Anche clone, avanzamento e annullamento si provano così.
- **Operazioni locali**: merge, rebase, cherry-pick, revert, reset, stash, riscrittura della cronologia e conflitti stanno solo in `GitTests`. Non richiedono mai `RemoteTests`.
- **Configurazione avversa**: ogni comando si prova anche con una configurazione personale che imposta i valori contrastati dalla [tabella delle opzioni forzate](./roadmap/03_git_startup.md#opzioni-forzate).

Regole comuni a `GitTests` e `RemoteTests`:

- ogni test lavora in una propria cartella temporanea, mai nella copia di lavoro dello sviluppatore, e la elimina alla fine, rimuovendo prima l'attributo di sola lettura che `git` assegna ai propri oggetti;
- la configurazione personale non influisce: `GIT_CONFIG_NOSYSTEM=1` e `GIT_CONFIG_GLOBAL` verso un file dedicato, con autore fittizio, date e branch iniziale fissati;
- se `git` non è disponibile i test **falliscono**, non vengono saltati;
- la versione di `git` in uso compare nell'output dell'esecuzione.

### 3.3 Test sul remoto: branch `test/***`

`RemoteTests` contiene **pochi test**, solo su ciò che un repository bare locale non può riprodurre:

- **clone HTTPS** da GitHub;
- **autenticazione** tramite Git Credential Manager e riconoscimento di accesso negato e repository inesistente;
- **rifiuti del server**: un push non fast-forward respinto da GitHub.

Usa come remoto **questo stesso repository**, su branch dedicati con prefisso `test/`. Ogni test crea sul remoto la situazione che gli serve e poi la verifica. Tutto il resto sta in `GitTests` (sezione 3.2).

- **Avvio esplicito**: il progetto `RemoteTests` non fa parte della solution, quindi `dotnet test` dalla radice non lo esegue. Parte solo indicandone il percorso. La pipeline ordinaria lo compila senza eseguirlo, perché non smetta di compilare senza che nessuno se ne accorga.
- **Nomi**: `test/<id-esecuzione>/<scenario>`, ad esempio `test/a1b2c3/push-rejected`. L'identificativo è diverso a ogni esecuzione, così due esecuzioni contemporanee non interferiscono.
- **Protezione**: la configurazione isolata dei test imposta `core.hooksPath` verso una cartella con un hook `pre-push`, che vale quindi per ogni repository usato nei test, compresi quelli clonati dall'app. L'hook rifiuta qualsiasi push, force push o eliminazione di branch e tag fuori da `test/`, sia quando parte dal codice di test sia quando parte dall'app. Come seconda barriera, su GitHub il branch `main` è protetto da force push ed eliminazione.
- **Preparazione**: un secondo clone temporaneo simula l'altro sviluppatore che pubblica commit.
- **Contenuto**: i branch partono da una cronologia minima creata dal test e non dipendono dai file del progetto.
- **Pulizia**: ogni test elimina i propri branch, anche se fallisce. Quelli rimasti da esecuzioni interrotte si possono eliminare in qualsiasi momento: nessun branch `test/` contiene lavoro da conservare.
- **Credenziali**: si usa Git Credential Manager con l'accesso già configurato sul PC, da riattivare nella configurazione isolata dei test. Nessuna credenziale è salvata nei sorgenti.
- **Nessuna interazione**: se mancano rete o credenziali i test falliscono subito con un messaggio chiaro, senza aprire finestre di autenticazione.
- **Pipeline**: le push sui branch `test/**` non avviano la pipeline ordinaria.

### 3.4 Quando eseguire i test con `git` reale

`GitTests` gira su ogni PR, `RemoteTests` in nessuna pipeline. Sul PC vanno lanciati:

- **`GitTests`**, prima di aprire la PR per ogni modifica che riguarda argomenti, parsing, esecuzione di `git` o casi d'uso mutanti;
- **`RemoteTests`**, prima di integrare ogni modifica al clone, ai comandi di rete, all'autenticazione o all'interpretazione degli errori del remoto, e prima di creare una release. Una modifica a operazioni solo locali non li richiede.

```powershell
dotnet test --project test/Deprecabile.GitGui.Tests
dotnet test --project test/Deprecabile.GitGui.GitTests

# Scrive sui branch test/*** del remoto: solo quando serve
dotnet test --project test/Deprecabile.GitGui.RemoteTests
```

---

## 4. Tracciabilità dei requisiti

Ogni requisito verificabile di `doc/to_be/` ha un **ID stabile**, composto dal prefisso del documento e da un numero. L'ID è definito in un solo punto, in grassetto all'inizio della voce di elenco che descrive il requisito:

| Documento | Prefisso |
|---|---|
| `01_ui_e_navigazione.md` | `UI` |
| `02_branch_e_remotes.md` | `BR` |
| `03_working_tree_e_commit.md` | `WT` |
| `04_git_log.md` | `LOG` |
| `05_esplora_file_e_viewer.md` | `FILE` |
| `06_conflitti.md` | `CONF` |
| `07_schermata_iniziale_e_clone.md` | `HOME` |

- Gli ID non si rinumerano e non si riutilizzano, nemmeno quando un requisito viene eliminato.
- Il test dichiara il requisito con `[Requirement("LOG-04")]`, un attributo del progetto derivato da `TestCategoryBaseAttribute`. I test si possono quindi filtrare con `--filter TestCategory=LOG-04`.
- Un test automatico confronta gli ID usati nei sorgenti delle tre suite con quelli definiti in `doc/to_be/`. Un ID inesistente lo fa fallire; i requisiti ancora senza test vengono elencati.
- I test puramente tecnici, come quelli di architettura, non hanno ID.

---

## 5. Regole di qualità

- **Comportamento, non implementazione**: si verificano risultati ed effetti osservabili, non la sequenza delle chiamate interne.
- **Fake scritti a mano**: solo per i contratti verso l'esterno, senza librerie di mocking. I collaboratori interni si usano reali.
- **Nomi descrittivi**: in inglese, nella forma `Method_Condition_ExpectedResult`, oppure una frase equivalente per i flussi.
- **Un solo motivo di fallimento** per test.
- **Nessuna attesa a tempo**: niente `Thread.Sleep` o `Task.Delay`. Il tempo si controlla con `TimeProvider`, la concorrenza con fake che completano le operazioni a comando.
- **Isolamento**: nessun test dipende dall'ordine di esecuzione o lascia file e stato condiviso.

Casi limite da valutare per ogni requisito:

- input vuoti, repository senza commit, `HEAD` detached, repository con hash SHA-256;
- spazi, accenti, caratteri speciali e `-` iniziale in nomi di file e branch;
- contenuti non UTF-8 o binari;
- errori di `git`, `git` assente o troppo vecchio, cartella che non è un repository;
- conflitti, lock esterni, cancellazione, risultati arrivati in ritardo.

---

## 6. Quando un requisito è concluso

- Ogni suo comportamento ha un test con l'ID corrispondente.
- La suite senza `git` è verde; quelle con `git` reale lo sono nei casi indicati nella sezione 3.4.
- Le eventuali parti visive sono state verificate nell'applicazione avviata.
- Codice e specifica descrivono lo stesso comportamento.
