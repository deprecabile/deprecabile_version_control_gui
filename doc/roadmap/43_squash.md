# 43 — Squash di commit contigui

Sostituire più commit contigui del branch corrente con un commit unico, conservando i successivi anche in presenza di merge.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-06`, `LOG-08`, `LOG-09`, `LOG-10`, `LOG-11`, `LOG-12`, `LOG-13`, `LOG-14`, `LOG-44`

## Lavoro in ordine TDD

1. Offrire **Squash** dal menu solo per almeno due commit contigui sul branch corrente e nessun merge nella selezione. Validare la storia reale anche con Log filtrato. Motivare l’indisponibilità.
2. Riutilizzare il dialogo di 42 con messaggi ordinati dal più vecchio al più recente, OK disabilitato su testo vuoto, Cancel senza effetti e avviso non bloccante se almeno uno risulta pubblicato all’ultimo fetch. Nessun accesso automatico al remoto.
3. Riutilizzare la riscrittura atomica di 42. Usare albero del più recente e genitori del più vecchio, autore configurato e data corrente. Ricostruire i discendenti inclusi i merge, preservare altri riferimenti, indice e working tree anche sporchi. Riallineare il Log e rimuovere selezioni scomparse.

## Prove di accettazione

- Provare selezione singola, buco nascosto da filtro, altro branch, merge selezionato e ordine inverso. Confrontare sia Squash sia Edit per messaggi, avvisi, autore e data, anche per una selezione che comprende la radice.
- In GitTests confrontare alberi, topologia e metadati dei successivi, altri branch, tag, reflog e staging parziale. Provare errore e concorrenza sulla ref. Verificare che non inizi alcun conflitto.

**Prova sul pacchetto estratto** — Eseguire uno squash con file locali modificati e un merge successivo. Controllare messaggio, autore, grafo e lavoro locale. Prima della chiusura eseguire anche il controllo di copertura del percorso obbligatorio nell’indice.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 43 dell’indice nello stesso cambiamento.
