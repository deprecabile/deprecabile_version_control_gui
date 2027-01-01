# 08 — Stato e selezione del working tree

Aprire Commit, riconoscere ogni modifica e preparare una selezione stabile anche dopo un refresh.

## Requisiti da chiudere

[WT](../to_be/03_working_tree_e_commit.md) `WT-01`, `WT-02`, `WT-03`, `WT-04`, `WT-07`, `WT-10`, `WT-14`, `WT-18`, `WT-21`, `WT-26`

[UI](../to_be/01_ui_e_navigazione.md) `UI-19`

## Lavoro in ordine TDD

1. Leggere status porcelain v2 delimitato da NUL. Distinguere modificati, cancellati, nuovi già aggiunti, untracked, staging parziale e rinomine. Per queste ultime usare una riga vecchio → nuovo con entrambi i percorsi.
2. Con **Ctrl+K** o l’icona sinistra aprire Commit. Rendere Changes e Untracked comprimibili con conteggi e checkbox individuali e di gruppo. Mostrare nome colorato per stato e cartella secondaria. Consentire chiusura, riapertura e ridimensionamento dei pannelli sinistro e inferiore.
3. Selezionare inizialmente solo Changes. Nel ViewModel conservare le scelte sui file presenti, eliminare quelle obsolete e applicare i default alle nuove voci. Collegare watcher, ritorno in finestra e Refresh.

## Prove di accettazione

- Provare in GitTests tutti gli stati insieme, incluse rinomina staged e cartelle untracked annidate. Ripetere con `status.showUntrackedFiles=no` e `status.renames=false` nella configurazione personale e ottenere lo stesso elenco. Verificare che un aggiornamento non ribalti la selezione manuale e che i conteggi siano esatti.

**Prova sul pacchetto estratto** — Modificare file fuori dall’app, alternare finestre e aggiornare manualmente. Verificare nomi, colori, gruppi e spazio recuperato chiudendo i pannelli.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 08 dell’indice nello stesso cambiamento.
