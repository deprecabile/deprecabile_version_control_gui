# 01 — UI e Navigazione

## 1. Obiettivo

Fornire un'interfaccia grafica desktop Windows (WPF) ispirata alla produttività e all'ergonomia di **IntelliJ IDEA** per le operazioni Git, mantenendo al tempo stesso avvio rapido, leggerezza e semplicità d'uso.

---

## 2. Principi UX target

- **Ispirazione IntelliJ IDEA**: flussi e punti d'accesso familiari a chi usa la sezione Git/VCS di IntelliJ (accesso rapido a branch, pull, push, merge, working tree/commit, git log, diff e ispezione commit).
- **Focalizzazione**: l'applicativo si concentra sugli strumenti Git e sulla consultazione e modifica dei file di testo del repository; non offre funzionalità di build o debug da IDE.
- **Reattività**: l'utente può continuare a consultare il repository mentre un'operazione Git è in corso (vedi sezione 5).
- **Accesso immediato alle azioni frequenti**: le operazioni quotidiane devono richiedere il minor numero di click possibile.

---

## 3. Aree funzionali principali

L'applicativo organizza l'esperienza utente attorno alle seguenti aree:

1. **Gestione branch e remoti** (vedi [02_branch_e_remotes.md](./02_branch_e_remotes.md)): indicatore del branch corrente e azioni rapide per switch, pull, push, merge.
2. **Working tree, commit e diff** (vedi [03_working_tree_e_commit.md](./03_working_tree_e_commit.md)): stato corrente dei file del repository, visualizzazione diff e creazione commit.
3. **Git Log** (vedi [04_git_log.md](./04_git_log.md)): cronologia dei commit, dettaglio dei file modificati in un commit, filtri e azioni sui commit selezionati.
4. **Esplora file** (vedi [05_esplora_file_e_viewer.md](./05_esplora_file_e_viewer.md)): albero dei file nel pannello di sinistra, editor per i file di testo e viewer per il Markdown renderizzato.
5. **Risoluzione dei conflitti** (vedi [06_conflitti.md](./06_conflitti.md)): editor a tre pannelli per i conflitti di merge, rebase, cherry-pick e revert.
6. **Schermata iniziale e clone** (vedi [07_schermata_iniziale_e_clone.md](./07_schermata_iniziale_e_clone.md)): repository recenti, apertura e clone.

### 3.1 Finestra del repository

- **UI-16** — La parte alta della finestra mostra sempre il branch corrente, da cui si apre il selettore dei branch, e i pulsanti **Fetch**, **Pull** e **Push**.
- **UI-17** — Il resto della finestra segue la disposizione di IntelliJ, in tre zone:
  - a sinistra un pannello che alterna **Commit** (file modificati e messaggio) e **Files** (albero dei file) tramite icone lungo il bordo sinistro;
  - al centro un'ampia area a schede, in cui si aprono diff, file e conflitti;
  - in basso, sotto l'area centrale, un pannello con le schede **Log**, **Console** e **Search**.
- **UI-19** — L'utente può ridimensionare e chiudere i pannelli a sinistra e in basso, per lasciare più spazio all'area centrale.
- **UI-18** — L'interfaccia ha un solo tema, scuro.

---

## 4. Prerequisiti di avvio, finestre e istanze

- **UI-01** — All'avvio l'applicativo verifica che `git` sia disponibile nel `PATH` di sistema, in versione 2.40 o successiva.
- **UI-02** — Se `git` è assente, non eseguibile o troppo vecchio, l'utente riceve un messaggio chiaro e specifico per il caso.
- **UI-04** — Ogni finestra lavora su un solo repository. Si possono tenere aperti più repository in finestre diverse.
- **UI-05** — Avviare di nuovo l'eseguibile apre un'istanza indipendente da quelle già in esecuzione.

---

## 5. Esecuzione delle operazioni Git

- **UI-06** — Le operazioni Git non bloccano mai la UI.
- **UI-07** — L'utente vede quando un'operazione è in corso, con il suo avanzamento, nella parte alta della finestra accanto ai pulsanti e, se fallisce, riceve un messaggio di errore chiaro.
- **UI-20** — Le notifiche di successo scompaiono da sole; quelle di errore restano finché l'utente non le chiude.
- **UI-21** — La scheda **Console** mostra i comandi `git` eseguiti dalla finestra e il loro output, da consultare e copiare.
- **UI-08** — In una finestra si esegue un solo comando che modifica il repository alla volta. Mentre è in corso, gli altri comandi di modifica sono disabilitati e non vengono accodati.
- **UI-09** — L'utente può annullare le operazioni di rete in corso. Le operazioni locali, come commit, merge, rebase, cherry-pick e squash, una volta avviate, non si possono interrompere.

---

## 6. Preferenze

- **UI-10** — Le preferenze utente sono salvate nel file `settings.json`, in `%APPDATA%\DeprecabileVersionControlGui`, e ritrovate all'avvio successivo.
- **UI-11** — Se le preferenze salvate sono illeggibili, l'applicativo si avvia con i valori predefiniti e avvisa l'utente.
- **UI-13** — L'utente può modificare le preferenze in una schermata **Settings**, raggiungibile anche dalla schermata iniziale.
- **UI-14** — L'utente può modificare `settings.json` anche a mano; le modifiche valgono dall'avvio successivo. Il file viene creato al primo avvio con tutte le preferenze e i loro valori predefiniti.
- **UI-15** — Se una singola preferenza ha un valore non valido, l'applicativo usa per quella il valore predefinito, mantiene le altre e avvisa l'utente.
- **UI-22** — Le preferenze sono: cartella iniziale (predefinita `C:\`), numero di repository recenti (da 1 a 50, predefinito 10), soglia dei file grandi (da 1 a 100 MB, predefinita 5), a capo automatico nell'editor (predefinito disattivato).

---

## 7. Scorciatoie da tastiera

- **UI-23** — Sono disponibili queste scorciatoie:

| Tasti | Azione | Dove |
|---|---|---|
| `Ctrl+K` | apre il pannello Commit | ovunque |
| `Ctrl+Shift+K` | apre l'anteprima del push | ovunque |
| `Ctrl+T` | pull | ovunque |
| `F5` | Refresh | ovunque |
| `Ctrl+H` | cerca in tutti i file | ovunque |
| `Ctrl+S` | salva | editor di testo e, per i conflitti, solo quando il file è interamente risolto (CONF-10) |
| `Ctrl+Z` | annulla l'ultima modifica | editor di testo e dei conflitti |
| `Ctrl+Y` | ripristina la modifica annullata | editor di testo e dei conflitti |
| `Ctrl+F` | cerca nel testo | editor di testo e diff |
| `F7` / `Shift+F7` | differenza o conflitto successivo / precedente | diff ed editor dei conflitti |
| `Ctrl+C` | copia l'hash completo | elenco dei commit |

---

## 8. Lingua

- **UI-12** — L'interfaccia è solo in inglese, qualunque sia la lingua del sistema.
