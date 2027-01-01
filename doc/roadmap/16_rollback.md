# 16 — Ripristino dei file tracciati

Annullare le modifiche scelte lasciando sul disco i nuovi file già aggiunti.

## Requisiti da chiudere

[WT](../to_be/03_working_tree_e_commit.md) `WT-22`

## Lavoro in ordine TDD

1. Aggiungere **Rollback** al menu della selezione tracciata. Elencare le perdite prima della conferma e verificare che stato e selezione siano ancora validi. Usare il percorso di mutazione della sessione.
2. Riportare indice e file selezionati a HEAD. Per un file nuovo già aggiunto rimuovere soltanto lo staging. Gestire i due percorsi delle rinomine e aggiornare i gruppi anche in caso di errore.

## Prove di accettazione

- Provare annullamento, file modificato, eliminato, rinominato e nuovo staged anche senza commit iniziale. Verificare byte del nuovo untracked e assenza di effetti sugli esclusi.

**Prova sul pacchetto estratto** — Annullare una prima conferma e poi accettare su una selezione mista. Confrontare Changes, Untracked e contenuti su disco.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 16 dell’indice nello stesso cambiamento.
