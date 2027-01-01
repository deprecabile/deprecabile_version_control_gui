# 23 — Nuovo branch da un commit

Creare un riferimento da un commit storico scegliendo se passarvi subito.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-31`

## Lavoro in ordine TDD

1. Abilitare **New branch from here** per una revisione, chiedere nome e scelta di passaggio. Creare sul commit scelto anche quando HEAD punta altrove.
2. Riutilizzare validazione e switch protetto. Se non è richiesto il passaggio, conservare branch attivo, indice e file. Aggiornare etichette del grafo e selettore.

## Prove di accettazione

- Verificare hash della nuova ref nelle due modalità, nome duplicato, annullamento, selezione multipla e switch bloccato da file locali.

**Prova sul pacchetto estratto** — Creare un branch su un commit vecchio senza spostarsi. Ripetere con un altro nome e passaggio immediato.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 23 dell’indice nello stesso cambiamento.
