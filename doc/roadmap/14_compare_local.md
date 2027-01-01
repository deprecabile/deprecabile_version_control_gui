# 14 — Confronto di un commit con i file locali

Individuare in una scheda tutte le differenze fra un commit scelto e la copia di lavoro corrente.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-33`

## Lavoro in ordine TDD

1. Aggiungere **Compare with local** al menu per una singola revisione. Produrre l’elenco delle differenze rispetto ai file attuali, compresi stati di aggiunta, eliminazione e rinomina. Distinguere elenco vuoto ed errore.
2. Aprire da ogni voce la diff comune con origine storica e lato locale. Riesaminare il confronto se cambia lo stato del disco, senza confonderlo con la selezione corrente del Log.

## Prove di accettazione

- Confrontare un commit diverso da HEAD con indice e contenuti locali diversi tra loro. Verificare lati, percorsi, lista vuota e assenza di scritture.

**Prova sul pacchetto estratto** — Aprire il confronto, modificare un file di prova e aggiornare. Controllare nella diff il testo effettivo su disco.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 14 dell’indice nello stesso cambiamento.
