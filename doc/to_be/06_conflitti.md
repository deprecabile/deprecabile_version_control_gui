# 06 — Risoluzione dei conflitti

## 1. Obiettivo

Consentire di risolvere i conflitti di merge, rebase, cherry-pick e revert senza uscire dall'applicativo, con un editor a tre pannelli ispirato a quello di **IntelliJ IDEA**.

---

## 2. Funzionalità target

### 2.1 Operazione in sospeso
- **CONF-01** — Quando un merge, un rebase, un cherry-pick o un revert si ferma per un conflitto, l'utente vede quale operazione è in sospeso e l'elenco dei file in conflitto.
- **CONF-02** — Se si apre un repository con una di queste operazioni già in sospeso, anche avviato da un altro programma, l'applicativo lo riconosce e permette di proseguire.
- **CONF-03** — Finché l'operazione è in sospeso, gli unici comandi disponibili che modificano il repository sono la risoluzione, il completamento e l'annullamento. L'utente può comunque modificare e salvare i file di testo non in conflitto. Quelli ancora in conflitto si modificano solo nell'editor dei conflitti.

### 2.2 Editor a tre pannelli
- **CONF-04** — Un file di testo in conflitto si apre in una scheda dell'area centrale, con tre pannelli: una versione a sinistra, il risultato al centro, l'altra versione a destra. I pannelli laterali sono in sola lettura.
- **CONF-05** — I pannelli laterali sono identificati dal nome del branch o dal commit da cui provengono, non solo da "mia" e "altra", perché durante un rebase questi termini sono invertiti.
- **CONF-06** — Le modifiche che non sono in conflitto sono già applicate nel risultato.
- **CONF-07** — Per ogni conflitto, l'utente può accettare con un pulsante una versione, l'altra o entrambe.
- **CONF-08** — L'utente può modificare liberamente il testo del risultato.
- **CONF-09** — L'utente vede quanti conflitti restano da risolvere nel file e può spostarsi dall'uno all'altro.
- **CONF-18** — L'utente può annullare e ripristinare sia le modifiche scritte a mano sia le scelte fatte con i pulsanti.
- **CONF-19** — I tre pannelli scorrono insieme e le differenze sono evidenziate.

### 2.3 Salvataggio della risoluzione
- **CONF-10** — Finché nel file resta almeno un conflitto aperto, le modifiche al risultato restano in memoria e il salvataggio e la marcatura come risolto sono disabilitati. Quando tutti i conflitti del file sono chiusi, l'utente può salvare il risultato e segnarlo come risolto, anche se altri file sono ancora in conflitto.
- **CONF-11** — Il salvataggio conserva la codifica e i fine riga del file.
- **CONF-12** — Se il file è cambiato su disco dopo l'apertura, l'applicativo avvisa l'utente e non lo sovrascrive senza conferma.
- **CONF-13** — Chiudere la scheda o la finestra con modifiche non salvate richiede conferma. Per una risoluzione parziale l'utente può tornare all'editor o scartare il lavoro sul file. Alla riapertura di quel file si riparte dalle versioni nell'indice Git, senza recuperare le scelte parziali. L'operazione in sospeso e i file già segnati come risolti restano riconoscibili.

### 2.4 Conflitti binari, di eliminazione, di rinomina e di submodule
- **CONF-14** — Per i file binari e per quelli modificati da una parte ed eliminati dall'altra, l'utente sceglie quale versione tenere, compresa l'eliminazione. Lo stesso vale per ogni percorso coinvolto in un conflitto di rinomina e per i submodule, di cui si sceglie il commit registrato senza aggiornarne la cartella. Ogni voce in conflitto ha sempre almeno una scelta che la chiude.

### 2.5 Completamento e annullamento
- **CONF-15** — Quando tutti i file sono risolti, l'utente può completare l'operazione. Per merge, cherry-pick e revert può modificare il messaggio di commit proposto. Se altri file tracciati hanno modifiche non incluse, la finestra di completamento li elenca, non selezionati, e l'utente può includerli. Un rebase non prosegue finché restano modifiche di questo tipo: vanno incluse, oppure annullate nell'editor.
- **CONF-16** — Un rebase, o un cherry-pick di più commit, può fermarsi più volte: dopo ogni completamento l'applicativo mostra gli eventuali nuovi conflitti e l'avanzamento.
- **CONF-17** — L'utente può annullare l'intera operazione, previa conferma, e tornare allo stato precedente.
