# 05 — Esplora File, Editor di Testo e Viewer Markdown

## 1. Obiettivo

Offrire l'accesso ai file del repository, con navigazione ad albero nel pannello di sinistra (**Files**), un editor per i file di testo e un viewer per i file Markdown renderizzati.

---

## 2. Funzionalità target

### 2.1 Navigazione e apertura
- **FILE-01** — Il pannello sinistro (Esplora risorse) mostra la struttura gerarchica di cartelle e file della directory del repository aperto.
- **FILE-13** — La radice dell'albero mostra il nome e il percorso del repository. L'albero si può espandere e comprimere per intero.
- **FILE-14** — L'albero mostra tutti i file e le cartelle, compresi quelli nascosti e quelli ignorati da Git, questi ultimi in un colore attenuato. Solo la cartella `.git` è esclusa.
- **FILE-15** — Il colore del nome di un file ne indica lo stato Git, con gli stessi colori del pannello Commit.
- **FILE-16** — L'albero si aggiorna da solo quando i file cambiano su disco, anche per effetto di un comando Git.
- **FILE-02** — Il doppio click su un file nell'albero lo apre in una scheda dell'area centrale: nell'editor per i file di testo, nella vista renderizzata per i file Markdown.

### 2.2 Editor dei file di testo
- **FILE-03** — L'utente può leggere, modificare e salvare i file di testo.
- **FILE-05** — Le modifiche vengono scritte su disco solo quando l'utente salva. Un file con modifiche non salvate è riconoscibile.
- **FILE-06** — Chiudere la scheda di un file, o la finestra, con modifiche non salvate richiede di salvarle, scartarle o annullare la chiusura. Passare a un'altra scheda non le fa perdere.
- **FILE-07** — Il salvataggio conserva la codifica e i fine riga del file.
- **FILE-08** — Se un file aperto cambia su disco, viene ricaricato quando non ha modifiche non salvate. Se le ha, l'utente viene avvisato e nulla viene sovrascritto senza conferma.
- **FILE-09** — Dopo il salvataggio, il working tree mostra il nuovo stato del file.
- **FILE-10** — Prima di un comando Git che può cambiare i file (cambio branch, pull, merge, rebase, cherry-pick, revert, reset), l'applicativo chiede di salvare o scartare le modifiche non salvate. Durante il comando non è possibile salvare.
- **FILE-17** — L'editor mostra i numeri di riga.
- **FILE-18** — L'utente può cercare nel testo con `Ctrl+F`.
- **FILE-19** — L'utente può annullare e ripetere le modifiche.
- **FILE-20** — L'utente può attivare e disattivare l'a capo automatico.
- **FILE-21** — L'editor colora la sintassi in base all'estensione del file, per i linguaggi supportati.

### 2.3 Visualizzatore file Markdown
- **FILE-04** — I file Markdown (`.md`) vengono visualizzati **renderizzati correttamente** (titoli, liste, grassetto/corsivo, blocchi di codice, tabelle, ecc.), in una vista **non modificabile**.
- **FILE-11** — Dalla vista renderizzata l'utente può passare al sorgente Markdown, che si modifica e si salva come ogni altro file di testo, e tornare indietro.
- **FILE-12** — Tornando alla vista renderizzata si vede il testo corrente, comprese le modifiche non ancora salvate.
- **FILE-22** — La vista supporta la sintassi GitHub: tabelle, task list e blocchi di codice. Mostra le immagini locali del repository, ma non scarica quelle remote.
- **FILE-23** — I link esterni `http` e `https` si aprono nel browser predefinito; quelli ad altri file del repository si aprono in una scheda.

### 2.4 File binari e file grandi
- **FILE-24** — Per un file binario, al posto del contenuto compaiono tipo e dimensione.
- **FILE-25** — Prima di aprire un file più grande di 5 MB, l'applicativo chiede conferma. La soglia si può cambiare nelle preferenze e vale anche per diff e conflitti.

### 2.5 Ricerca in tutti i file
- **FILE-26** — L'utente può cercare un testo in tutti i file del repository, con `Ctrl+H`. Campo di ricerca e risultati si trovano nella scheda **Search** del pannello in basso.
- **FILE-27** — La ricerca comprende i file tracciati e quelli untracked. Esclude i file ignorati da Git e quelli binari.
- **FILE-28** — L'utente può attivare le espressioni regolari e la distinzione tra maiuscole e minuscole.
- **FILE-29** — I risultati sono raggruppati per file e mostrano numero e testo di ogni riga trovata. Il doppio click apre il file nell'editor su quella riga, anche per i file Markdown.
- **FILE-30** — I risultati compaiono man mano che vengono trovati. L'utente può interrompere la ricerca e una nuova ricerca sostituisce la precedente.
- **FILE-31** — La ricerca riguarda il contenuto salvato su disco. Se ci sono file aperti con modifiche non salvate, la scheda lo segnala.
