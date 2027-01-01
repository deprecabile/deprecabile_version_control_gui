# 04 — Git Log

## 1. Obiettivo

Fornire una vista della cronologia molto simile al **Git Log di IntelliJ IDEA**, per navigare la storia del repository, ispezionare i commit e agire su di essi dal menu contestuale.

---

## 2. Funzionalità target

### 2.1 Struttura del pannello
- **LOG-15** — Il pannello Log è diviso in tre parti: branch e tag a sinistra, elenco dei commit al centro, dettagli a destra.
- **LOG-16** — La parte sinistra mostra il branch corrente e i gruppi **Local**, **Remote** e **Tags**, con un campo di ricerca. Selezionando una voce, l'elenco mostra solo i commit raggiungibili da essa.
- **LOG-17** — Il click destro su un branch offre le stesse azioni del selettore dei branch (vedi [02_branch_e_remotes.md](./02_branch_e_remotes.md)).

### 2.2 Elenco dei commit
- **LOG-01** — Il log mostra la lista dei commit del repository con le informazioni essenziali per orientarsi rapidamente nella storia.
- **LOG-18** — Ogni riga mostra il grafo, la prima riga del messaggio, le etichette di branch e tag, l'autore e la data.
- **LOG-19** — Le date recenti sono in forma immediata, ad esempio `12 minutes ago`, `Today 13:46`, `Yesterday 19:31`; le altre riportano data e ora.
- **LOG-20** — Senza filtri, l'elenco comprende tutti i branch locali, quelli remoti e i tag.
- **LOG-21** — I commit più vecchi si caricano man mano che l'utente scorre l'elenco.
- **LOG-22** — L'utente può selezionare uno o più commit.

### 2.3 Filtri
- **LOG-23** — Sopra l'elenco ci sono i filtri per testo o hash, **Branch**, **User**, **Date** e **Paths**. I filtri si possono combinare e azzerare.
- **LOG-24** — Per la ricerca nel testo, l'utente può attivare le espressioni regolari e la distinzione tra maiuscole e minuscole.

### 2.4 Dettagli dei commit selezionati
- **LOG-02** — Selezionando un commit nel log, la UI ne mostra i dettagli: messaggio completo, hash, autore, email e data.
- **LOG-03** — Selezionando un commit nel log, la UI mostra l'elenco completo dei file coinvolti (modificati, aggiunti, eliminati, ecc.).
- **LOG-42** — I dettagli di un commit indicano anche i branch che lo contengono.
- **LOG-25** — I file sono disposti in un albero di cartelle, con il numero di file per ciascuna. L'albero si può espandere e comprimere per intero.
- **LOG-26** — Con più commit selezionati, la UI mostra l'insieme dei file coinvolti e tutti i messaggi, uno dopo l'altro.
- **LOG-27** — Un piccolo pulsante accanto al messaggio lo copia per intero negli appunti.
- **LOG-04** — Per ciascun file, la diff confronta la versione immediatamente precedente al primo commit selezionato che lo modifica con quella risultante dall'ultimo commit selezionato che lo modifica. Conta l'ordine della storia, indipendentemente dall'ordine dei click. Con un solo commit si confrontano il suo genitore e il commit stesso. Come versione precedente a un merge si usa il primo genitore, per un commit radice il lato sinistro è vuoto. Se la selezione non è contigua, il confronto fra gli estremi include anche gli effetti dei commit intermedi. Se i commit selezionati che modificano il file si trovano su rami paralleli, cioè non sono tutti in un'unica linea di discendenza, non esistono un primo e un ultimo: per quel file la diff combinata non è disponibile e l'utente ne vede il motivo.
- **LOG-28** — Il doppio click su un file ne apre la diff in una scheda dell'area centrale della finestra, sopra il Log.

### 2.5 Menu contestuale dei commit
- **LOG-29** — Il click destro sui commit selezionati apre il menu delle azioni. Il click destro su un commit già selezionato mantiene la selezione.
- **LOG-30** — Le voci non applicabili alla selezione sono disabilitate e l'utente può vederne il motivo.

#### Azioni che non modificano la cronologia
- **LOG-05** — L'utente può copiare negli appunti di Windows l'hash completo di un commit, dal menu o con `Ctrl+C`. Con più commit selezionati si copiano tutti gli hash, uno per riga.
- **LOG-31** — **New branch from here** crea un branch dal commit scelto, con il nome indicato dall'utente, che può anche decidere di passarvi subito.
- **LOG-32** — **New tag** crea un tag sul commit scelto, con nome e messaggio facoltativo.
- **LOG-43** — L'utente può pubblicare un tag sul remoto con un'azione esplicita.
- **LOG-33** — **Compare with local** elenca, in una scheda dell'area centrale, i file che differiscono tra il commit scelto e i file locali attuali, e permette di aprirne la diff. I file untracked sono compresi, quelli ignorati da Git no. Un file untracked presente nel commit scelto si confronta con il suo contenuto su disco.

#### Push parziale
- **LOG-34** — **Push all up to here** pubblica i commit del branch corrente fino a quello scelto, compreso. I successivi restano solo locali.
- **LOG-35** — L'azione è disponibile solo per i commit del branch corrente non ancora pubblicati, passa dalla stessa anteprima del push normale e non esegue mai un force push.

#### Azioni che aggiungono commit
- **LOG-36** — **Revert** crea sul branch corrente un nuovo commit che annulla le modifiche di quello scelto.
- **LOG-37** — **Cherry-pick** copia sul branch corrente i commit selezionati, dal più vecchio al più recente.
- **LOG-38** — Revert e cherry-pick non sono disponibili per i merge commit. Gli eventuali conflitti si risolvono come descritto in [06_conflitti.md](./06_conflitti.md).

#### Reset
- **LOG-39** — **Reset to here** riporta il branch corrente al commit scelto. L'utente sceglie la modalità: **Soft** (conserva modifiche e staging), **Mixed** (conserva le modifiche, azzera lo staging; predefinita) o **Hard** (elimina le modifiche).
- **LOG-40** — La modalità **Hard** richiede una conferma che elenca i file con modifiche locali destinate a essere perse.

### 2.6 Riscrittura della cronologia: Squash ed Edit commit message
- **LOG-06** — L'utente può selezionare più commit nel Git Log e avviare lo squash dal menu contestuale, con la voce **Squash**.
- **LOG-08** — Lo squash è disponibile solo se i commit selezionati sono almeno due, contigui, appartenenti al branch corrente e nessuno di essi è un merge commit. Lo squash è **disabilitato** anche quando da metà della selezione parte un ramo poi unito al branch corrente, cioè quando un commit non selezionato della sua storia ha come genitore un commit selezionato diverso dal più recente. In questo caso l'utente vede il motivo.
- **LOG-41** — **Edit commit message** permette di cambiare il messaggio di un singolo commit del branch corrente, anche se non è l'ultimo.
- **LOG-12** — Prima di eseguire l'operazione, una finestra mostra il messaggio modificabile. Per lo squash è precompilato con i messaggi originali, dal più vecchio al più recente; altrimenti con il messaggio attuale.
- **LOG-13** — La finestra ha i pulsanti **OK**, che esegue l'operazione, e **Cancel**, che la chiude senza modificare nulla. Con un messaggio vuoto **OK** è disabilitato.
- **LOG-14** — Se almeno uno dei commit selezionati risulta già pubblicato su un remoto, in base all'ultimo fetch, la stessa finestra mostra un avviso: per pubblicare il risultato servirà un force push. L'avviso non impedisce di procedere.
- **LOG-09** — Il nuovo commit prende il posto di quelli selezionati. I commit successivi, merge compresi, conservano contenuto, autore, data e messaggio; cambiano solo i loro hash. Durante la riscrittura l'utente vede l'avanzamento.
- **LOG-44** — Il commit risultante da uno squash ha come autore l'utente configurato in Git e la data attuale. **Edit commit message** conserva invece autore e data originali.
- **LOG-10** — L'operazione non modifica i file locali né lo staging e non genera conflitti, quindi è disponibile anche con modifiche non committate.
- **LOG-11** — L'operazione riscrive solo il branch corrente. Gli altri branch e i tag restano sui commit originali.

### 2.7 Aggiornamento
- **LOG-07** — Al termine di ogni azione che modifica il repository, eseguita tramite `git` CLI, il log viene aggiornato per riflettere la nuova cronologia.
