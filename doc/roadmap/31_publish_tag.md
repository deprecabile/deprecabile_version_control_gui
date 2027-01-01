# 31 — Pubblicazione esplicita di un tag

Inviare al remoto un singolo tag locale scelto dal Log.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-43`

## Lavoro in ordine TDD

1. Offrire l’azione esplicita sul tag, identificare destinazione e ref e usare il flusso di rete comune. Limitare il push al tag selezionato. Evitare pubblicazione implicita di altri tag anche nei push di branch.
2. Riallineare e segnalare l’esito. In caso di collisione mostrare il rifiuto senza forzare.

## Prove di accettazione

- Con RemoteTests usare solo tag sotto test/ con hook di protezione. Creare due tag, pubblicarne uno, verificare dal secondo clone anche il caso di tag annotato, poi rimuovere i soli riferimenti di prova.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Selezionare un tag di prova, annullare e poi completare l’invio. Verificare che gli altri tag siano rimasti locali e che non sia partita una release.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 31 dell’indice nello stesso cambiamento.
