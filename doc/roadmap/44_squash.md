# 44 — Squash di commit contigui

Sostituire più commit contigui del branch corrente con un commit unico, conservando i successivi anche in presenza di merge.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-06`, `LOG-08`, `LOG-09`, `LOG-10`, `LOG-11`, `LOG-12`, `LOG-13`, `LOG-14`, `LOG-44`

[BR](../to_be/02_branch_e_remotes.md) `BR-33`

## Lavoro in ordine TDD

1. Offrire **Squash** dal menu solo per almeno due commit contigui sul branch corrente e nessun merge nella selezione. **Disabilitare lo squash** anche se da metà della selezione parte un ramo poi unito al branch corrente, cioè se un commit non selezionato e raggiungibile da HEAD ha come genitore un commit selezionato diverso dal più recente: quel genitore scomparirebbe. Disabilitarlo anche in HEAD detached. Validare la storia reale anche con Log filtrato. Motivare l’indisponibilità.
2. Riutilizzare il dialogo della tappa 43 con messaggi ordinati dal più vecchio al più recente, OK disabilitato su testo vuoto, Cancel senza effetti e avviso non bloccante se almeno uno risulta pubblicato all’ultimo fetch. Nessun accesso automatico al remoto.
3. Riutilizzare la riscrittura atomica e l’avanzamento della tappa 43. Usare albero del più recente e genitori del più vecchio, autore configurato e data corrente. Ricostruire i discendenti inclusi i merge, preservare altri riferimenti, indice e working tree anche sporchi. Riallineare il Log e rimuovere selezioni scomparse.

## Prove di accettazione

- Provare selezione singola, buco nascosto da filtro, altro branch, merge selezionato e ordine inverso. Confrontare sia Squash sia Edit per messaggi, avvisi, autore e data, anche per una selezione che comprende la radice.
- Nella storia `P → A → B → C`, con `X` figlio di `B` unito a `C` da un merge, selezionare A, B e C. Lo squash è disabilitato e il motivo è visibile, anche se un filtro nasconde X. Selezionando solo A e B deve essere disponibile e X deve discendere dal nuovo commit. Se X appartiene solo a un altro branch non unito, lo squash di A, B e C è disponibile e quel branch resta sui commit originali.
- Chiudere la matrice di BR-33. In HEAD detached verificare, da menu, pulsanti e tastiera, che siano disabilitati con il motivo Pull, Push, Commit and Push, Push all up to here, Merge, Cherry-pick, Revert, Reset, Squash ed Edit commit message. Verificare che siano disponibili Commit, Fetch, cambio e creazione di branch e creazione di tag.
- In GitTests confrontare alberi, topologia e metadati dei successivi, altri branch, tag, reflog e staging parziale. Provare errore e concorrenza sulla ref. Verificare che non inizi alcun conflitto.

**Prova sul pacchetto estratto** — Eseguire uno squash con file locali modificati e un merge successivo. Controllare messaggio, autore, grafo e lavoro locale. Prima della chiusura eseguire anche il controllo di copertura del percorso obbligatorio nell’indice.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 44 dell’indice nello stesso cambiamento.
