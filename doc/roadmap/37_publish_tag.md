# 37 — Pubblicazione esplicita di un tag

Inviare al remoto un singolo tag locale scelto dal Log.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-43`

## Lavoro in ordine TDD

1. Offrire l’azione esplicita sul tag, identificare destinazione e ref e usare il flusso di rete comune. Limitare il push al tag selezionato. La regola contro la pubblicazione implicita di altri tag è già attiva dalla tappa 26.
2. Riallineare e segnalare l’esito. In caso di collisione mostrare il rifiuto senza forzare.

## Prove di accettazione

- In `GitTests`, con repository bare locale, creare due tag, pubblicarne uno e verificare dal secondo clone anche il caso di tag annotato. Provare la collisione con un tag remoto diverso.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — In un clone con un repository bare locale come remoto selezionare un tag, annullare e poi completare l’invio. Verificare che gli altri tag siano rimasti locali.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 37 dell’indice nello stesso cambiamento.
