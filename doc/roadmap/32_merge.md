# 32 — Merge nel branch corrente

Integrare un altro branch dal selettore o dal Log e risolvere eventuali conflitti nella stessa finestra.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-08`, `BR-09`, `BR-22`

## Lavoro in ordine TDD

1. Condividere le azioni sui branch già disponibili tra selettore e menu del Log, incluse regole di disponibilità e motivazioni. Aggiungere Merge con sorgente e destinazione esplicite. Disabilitarlo in HEAD detached (BR-33).
2. Gestire i buffer non salvati e proteggere le modifiche locali. Preservare quelle compatibili con Git. In caso di blocco, anche per staging estraneo, spiegare il motivo, mostrare i percorsi e lasciare invariato il lavoro locale. Mai autostash. L’offerta di stash selettivo si aggiunge a questo blocco nella tappa 39. Se possibile avanzare in fast-forward, altrimenti creare il merge commit con messaggio esplicito, indipendentemente dalla configurazione personale.
3. Eseguire localmente senza interruzione, aggiornare Log, branch, albero e working tree anche su fallimento. In conflitto attivare il flusso delle tappe 28–31.

## Prove di accettazione

- In `GitTests` provare già integrato, fast-forward senza commit aggiuntivo, divergenza con due genitori, lock e conflitto con completamento o abort. Confrontare anche modifiche locali disgiunte e sovrapposte.
- Preparare B parzialmente in staging e un merge divergente che modifica A. Dopo il rifiuto di Git verificare che HEAD, indice e file siano invariati e che B sia indicato all’utente.
- Ripetere con `merge.ff=only` e `merge.autoStash=true` nella configurazione personale e ottenere gli stessi risultati.

**Prova sul pacchetto estratto** — Verificare parità dei due menu e integrare da entrambi su copie diverse. Controllare grafo, stato e file dopo successo e conflitto.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 32 dell’indice nello stesso cambiamento.
