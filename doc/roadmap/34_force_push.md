# 34 — Force push vincolato all’anteprima

Pubblicare una riscrittura solo dopo aver mostrato cosa andrà perso e solo se il remoto è ancora quello visto.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-20`, `BR-21`

## Lavoro in ordine TDD

1. Aggiungere un pulsante distinto con avviso ed elenco dei commit remoti noti che scomparirebbero. Associare alla decisione remoto, ref completa e hash visto. Se mancano dati affidabili richiedere un aggiornamento esplicito.
2. Riutilizzare la verifica locale di BR-37 e inviare `<hash-locale-confermato>:<ref>` con `--force-with-lease=<ref>:<hash-remoto-confermato>`, mai force semplice o lease implicito. Un fetch successivo non aggiorna una conferma già data. A sorgente o destinazione cambiata ricalcolare anche l’elenco delle perdite e richiedere una nuova conferma.

## Prove di accettazione

- In `GitTests`, con repository bare locale, un secondo clone pubblica dopo l’anteprima. Aggiornare anche il tracking locale e provare la vecchia decisione. L’invio deve fallire e conservare il commit altrui. Provare anche il successo con hash invariato.
- A remoto invariato spostare il branch locale dopo l’anteprima. Il lease remoto sarebbe valido, ma la vecchia conferma deve essere respinta prima dell’invio.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Sul solo branch di test verificare pulsanti separati, elenco delle perdite, annullamento e rifiuto in caso di concorrenza.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 34 dell’indice nello stesso cambiamento.
