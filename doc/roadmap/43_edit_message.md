# 43 — Correzione del messaggio di un commit storico

Cambiare il messaggio di un commit del branch corrente anche se seguito da altri commit, conservando il lavoro locale.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-41`

## Lavoro in ordine TDD

1. Aggiungere **Edit commit message** per un solo commit del branch corrente. Disabilitarlo in HEAD detached con il motivo. Precompilare il testo, disabilitare OK se vuoto e chiudere con Cancel senza scritture. Avvisare senza bloccare se già pubblicato secondo le ref dell’ultimo fetch. Spiegare la necessità di force push e la perdita di eventuali firme dei commit ricreati.
2. Usare il meccanismo di [architettura §5](../architettura.md) per un solo commit. Ricreare con `git commit-tree` conservando albero, genitori, autore e data. Rimappare i discendenti interessati compresi i merge mantenendo ordine dei genitori, contenuti, messaggi e metadati. Mostrare l’avanzamento come commit ricreati sul totale, nel flusso comune della tappa 07: con molti discendenti l’operazione può durare minuti.
3. Spostare solo il branch corrente con `git update-ref` condizionato all’hash di partenza. Conservare reflog, altri branch, tag, indice e file. Nessun amend o rebase. Invalidare selezioni obsolete.

## Prove di accettazione

- Provare primo commit, punta e commit interno seguito da merge. Confrontare genitori, metadati e alberi prima e dopo con file modificati e staging parziale. Simulare errore prima dell’aggiornamento e ref cambiata da un altro processo.
- Cambiare il messaggio di un commit seguito da 1.000 discendenti. L’avanzamento deve crescere fino al totale, il Log restare consultabile e il branch spostarsi solo alla fine. Registrare la durata nella prova di chiusura.

**Prova sul pacchetto estratto** — Correggere un vecchio messaggio, controllare il grafo e la diff locale. Su un commit già pubblicato verificare avviso e annullamento senza modifiche.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 43 dell’indice nello stesso cambiamento.
