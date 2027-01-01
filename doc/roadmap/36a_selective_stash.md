# 36a — Mettere da parte e ripristinare file selezionati

Eseguire dopo la 36 e prima della 37. Dal pannello Commit l’utente può liberare il working tree dalle sole modifiche scelte, eseguire un’altra operazione e riapplicare quel lavoro solo in locale.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-38`, `BR-39`, `BR-40`

## Lavoro in ordine TDD

1. Offrire **Stash selected changes...** nel pannello Commit e quando lo switch è bloccato da modifiche locali. Mostrare e far confermare i percorsi effettivi. Gestire i buffer non salvati prima di rileggere i file. Rifiutare selezioni vuote e cambiamenti intervenuti dopo la conferma. Vietare creazione e applicazione durante operazioni pendenti.
2. Creare uno stash Git locale con un messaggio riconoscibile. Usare percorsi letterali delimitati da NUL, entrambi i percorsi di una rinomina e includere gli untracked solo se scelti. Seguire [architettura §5](../architettura.md) per isolare lo staging. Prima di rimuovere le modifiche dal lavoro locale verificare su una copia isolata la corrispondenza tra file scelti e contenuto salvato. Preservare file e staging esclusi.
3. Rileggere **Stashes** dal repository anche dopo il riavvio. Mostrare descrizione, hash e file. Spiegare che **Pop stash** rimuove la voce dopo il ripristino riuscito. Identificare lo stash scelto tramite hash anche se una nuova voce ne ha cambiato la posizione.
4. Verificare il ripristino in una copia isolata secondo [architettura §5](../architettura.md). Prima dell’esecuzione reale ricontrollare lo stato e risolvere l’hash nel selettore corrente. Se manca o è ambiguo, aggiornare l’elenco e richiedere una nuova scelta. Eseguire `git stash pop --index stash@{n}` sulla sola voce scelta. Verificare il ripristino di file e staging e la rimozione della voce. In caso di errore o conflitto conservare lo stash e mostrare i percorsi coinvolti e gli eventuali effetti parziali. Nessun secondo tentativo o cancellazione separata.
5. Ogni azione è una singola mutazione della sessione con riallineamento anche su errore. Condividere il comando di stash con le operazioni delle tappe 37–40. Il ripristino resta una scelta esplicita dopo successo, rinuncia o abort.

## Prove di accettazione

- In GitTests preparare B e C con contenuti distinti in HEAD, indice e working tree. Mettere da parte solo B. Verificare che entrambe le versioni salvate nello stash differiscano dalla base solo per B, che B sia pulito e che indice e file di C siano invariati.
- Passare a un branch che cambia solo A, riaprire l’app e scegliere lo stash di B. Creare un altro stash prima della conferma. Verificare che **Pop stash** rimuova solo la voce di B, lasciando intatta quella più recente. Controllare A aggiornato, B identico alle due versioni originali, C invariato, stessa punta del branch e nessun contatto remoto.
- Provare un conflitto rilevato nella copia isolata e un errore durante il pop reale. Nel primo caso il repository deve restare intatto. In entrambi i casi verificare che lo stash sia ancora presente e che lo stato mostrato corrisponda al disco.
- Provare file nuovo, cancellato, rinominato, untracked, nomi speciali, annullamento e selezione vuota. Simulare modifiche esterne, errore di scrittura, nuovo contenuto incompatibile su B e operazione sospesa. Verificare il recupero dello stash e l’assenza di sovrascritture estranee.

**Prova sul pacchetto estratto** — Mettere da parte un file parzialmente in staging, cambiare branch, riaprire il repository e scegliere **Pop stash**. Confrontare `git diff` e `git diff --cached` con le differenze iniziali sul file e verificare con `git stash list` che sia scomparsa solo la voce scelta.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 36a dell’indice nello stesso cambiamento.
