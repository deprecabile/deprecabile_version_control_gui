# 11 — Ispezione e copia di più commit

Selezionare più commit, esplorarne i file e copiare messaggi o identificatori.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-03`, `LOG-05`, `LOG-22`, `LOG-25`, `LOG-26`, `LOG-27`, `LOG-29`, `LOG-30`

## Lavoro in ordine TDD

1. Aggiungere multiselezione e albero dei file coinvolti con stati, conteggio per cartella, espansione e compressione globale. Mostrare l’unione dei file e tutti i messaggi in sequenza. Copiare per intero il singolo messaggio dal pulsante accanto.
2. Aprire il menu contestuale preservando la selezione se il click cade al suo interno. Condividere tra disponibilità ed esecuzione la regola di ogni azione e mostrare il motivo di disabilitazione. Introdurre solo azioni già funzionanti.
3. Copiare gli hash completi dal menu o con Ctrl+C nella lista, uno per riga tramite il contratto clipboard. Estendere lo stesso menu nelle tappe successive.

## Prove di accettazione

- Provare commit radice, cancellazioni, rinomine, merge e due commit che toccano lo stesso file. Verificare unione senza perdite, conteggi, messaggi multilinea, selezione al click destro e testo esatto copiato.

**Prova sul pacchetto estratto** — Espandere e comprimere l’albero, selezionare tre righe, copiare gli hash e incollarli in un editor esterno. Confrontare anche il messaggio completo.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 11 dell’indice nello stesso cambiamento.
