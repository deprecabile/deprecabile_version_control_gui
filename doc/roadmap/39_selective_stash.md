# 39 — Mettere da parte e ripristinare file selezionati

Dal pannello Commit l’utente può liberare il working tree dalle sole modifiche scelte, eseguire un’altra operazione e riapplicare quel lavoro solo in locale.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-38`, `BR-39`, `BR-40`

## Lavoro in ordine TDD

1. Offrire **Stash selected changes...** nel pannello Commit e nei blocchi per modifiche locali già presenti in switch, merge e pull. Mostrare e far confermare i percorsi effettivi. Gestire i buffer non salvati prima di rileggere i file. Rifiutare selezioni vuote e cambiamenti intervenuti dopo la conferma. Vietare creazione e applicazione durante operazioni pendenti.
2. Creare uno stash Git locale con un messaggio riconoscibile. Usare percorsi letterali delimitati da NUL, entrambi i percorsi di una rinomina e includere gli untracked solo se scelti. Seguire [architettura §5](../architettura.md) per isolare lo staging. Prima di rimuovere le modifiche dal lavoro locale confrontare gli alberi salvati con la base e verificare che contengano solo i file scelti. Preservare file e staging esclusi.
3. Rileggere **Stashes** dal repository anche dopo il riavvio. Mostrare descrizione, hash e file. Spiegare che **Pop stash** rimuove la voce dopo il ripristino riuscito. Identificare lo stash scelto tramite hash anche se una nuova voce ne ha cambiato la posizione.
4. Ripristinare con la procedura di [architettura §5](../architettura.md): controllo delle modifiche locali, calcolo in memoria con `git merge-tree`, ripristino dei soli percorsi dello stash, verifica e rimozione della voce. Non copiare il repository e non usare `git stash pop --index`, che fallisce se altri file hanno modifiche in staging e può azzerarlo. In caso di errore o conflitto conservare lo stash e mostrare i percorsi coinvolti e gli eventuali effetti parziali. Nessun secondo tentativo.
5. Ogni azione è una singola mutazione della sessione con riallineamento anche su errore. Collegare l’offerta di stash ai blocchi delle tappe 21, 32 e 33. Le tappe 40 e 41 la riutilizzano. Il ripristino resta una scelta esplicita dopo successo, rinuncia o abort.

## Prove di accettazione

- In GitTests preparare B e C con contenuti distinti in HEAD, indice e working tree. Mettere da parte solo B. Verificare che entrambe le versioni salvate nello stash differiscano dalla base solo per B, che B sia pulito e che indice e file di C siano invariati.
- Passare a un branch che cambia solo A, riaprire l’app e scegliere lo stash di B. Creare un altro stash prima della conferma. Verificare che **Pop stash** rimuova solo la voce di B, lasciando intatta quella più recente. Controllare A aggiornato, B identico alle due versioni originali, C invariato, stessa punta del branch e nessun contatto remoto.
- Ripetere il ripristino di B con C solo in staging, solo fuori staging e in entrambi gli stati. Indice e contenuto di C devono restare identici ogni volta.
- Merge: con B parzialmente in staging e un merge divergente che modifica A, accettare lo stash di B dal blocco e riprovare. Verificare anche conflitto su A, riapertura, completamento e abort. Nessun commit deve includere B.
- Pull: mettere da parte B dal blocco, ripetere il Pull che aggiorna A e poi scegliere **Pop stash**. A resta aggiornato, B torna solo in locale con lo staging originale e il repository bare locale è invariato.
- Provare un conflitto rilevato dal calcolo in memoria e un errore durante il ripristino reale. Nel primo caso il repository deve restare intatto. In entrambi i casi verificare che lo stash sia ancora presente e che lo stato mostrato corrisponda al disco.
- Provare file nuovo, cancellato, rinominato, untracked, nomi speciali, annullamento e selezione vuota. Simulare modifiche esterne, errore di scrittura, nuovo contenuto incompatibile su B e operazione sospesa. Verificare il recupero dello stash e l’assenza di sovrascritture estranee.

**Prova sul pacchetto estratto** — Mettere da parte un file parzialmente in staging, cambiare branch, riaprire il repository e scegliere **Pop stash**. Confrontare `git diff` e `git diff --cached` con le differenze iniziali sul file e verificare con `git stash list` che sia scomparsa solo la voce scelta.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 39 dell’indice nello stesso cambiamento.
