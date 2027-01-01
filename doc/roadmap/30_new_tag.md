# 30 — Creazione locale di un tag

Assegnare un tag al commit selezionato senza pubblicarlo.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-32`

## Lavoro in ordine TDD

1. Aggiungere **New tag** per una selezione singola. Validare il nome, accettare un messaggio facoltativo e creare un tag leggero senza messaggio o annotato con messaggio esplicito.
2. Gestire collisioni senza sovrascrittura. Aggiornare gruppo Tags, filtri ed etichette del grafo senza spostare HEAD.

## Prove di accettazione

- Provare i due tipi di tag, anche su un commit vecchio. Verificare destinazione effettiva, messaggio, nome invalido, duplicato e assenza di accessi di rete.

**Prova sul pacchetto estratto** — Creare i due tag in un repository temporaneo, filtrarli e verificare la storia raggiungibile.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 30 dell’indice nello stesso cambiamento.
