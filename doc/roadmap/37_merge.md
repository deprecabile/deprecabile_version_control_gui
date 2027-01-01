# 37 — Merge nel branch corrente

Integrare un altro branch dal selettore o dal Log e risolvere eventuali conflitti nella stessa finestra.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-08`, `BR-09`, `BR-22`

[LOG](../to_be/04_git_log.md) `LOG-17`

## Lavoro in ordine TDD

1. Condividere tutte le azioni sui branch tra selettore e menu del Log, incluse regole di disponibilità e motivazioni. Aggiungere Merge con sorgente e destinazione esplicite.
2. Gestire i buffer non salvati e proteggere le modifiche locali. Preservare quelle compatibili con Git. In caso di blocco, anche per staging estraneo, spiegare il motivo e offrire lo [stash selettivo](./36a_selective_stash.md). Attendere che l’utente rilanci il merge. Mai autostash. Se possibile avanzare in fast-forward, altrimenti creare il merge commit con messaggio esplicito, indipendentemente dalla configurazione personale.
3. Eseguire localmente senza interruzione, aggiornare Log, branch, albero e working tree anche su fallimento. In conflitto attivare il flusso delle tappe 33–36.

## Prove di accettazione

- Con RemoteTests provare già integrato, fast-forward senza commit aggiuntivo, divergenza con due genitori, lock e conflitto con completamento o abort. Confrontare anche modifiche locali disgiunte e sovrapposte.
- Preparare B parzialmente in staging e un merge divergente che modifica A. Dopo il rifiuto di Git mettere da parte solo B e riprovare. Verificare anche conflitto su A, riapertura, completamento e abort. Nessun commit deve includere le modifiche di B. Solo **Pop stash** deve ripristinare B con lo staging iniziale e rimuovere la voce dopo il successo.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Verificare parità dei due menu e integrare da entrambi su copie diverse. Controllare grafo, stato e file dopo successo e conflitto.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 37 dell’indice nello stesso cambiamento.
