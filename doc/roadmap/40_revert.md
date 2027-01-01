# 40 — Revert e protezione delle modifiche locali

Creare sul branch corrente un commit inverso del commit selezionato salvaguardando il lavoro locale.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-36`, `LOG-38`

[BR](../to_be/02_branch_e_remotes.md) `BR-23`, `BR-25`

## Lavoro in ordine TDD

1. Offrire **Revert** per un commit non merge. Spiegare perché merge commit e selezioni non applicabili bloccano Revert o Cherry-pick. Verificare buffer e percorsi prima di agire.
2. Applicare l’inverso come nuovo commit. Su conflitto consentire risoluzione, modifica del messaggio proposto, completamento o annullamento. Riallineare stato e cronologia.
3. Chiudere la matrice comune di switch, merge, pull, cherry-pick e revert. Preservare i file compatibili con Git. Se lo staging o i file a rischio impediscono di procedere, elencarli e offrire lo [stash selettivo](./36a_selective_stash.md). Nessuno stash implicito anche con configurazione Git favorevole all’autostash. Per il rebase vale inoltre BR-24.

## Prove di accettazione

- Confrontare albero e storia prima e dopo Revert, includendo un conflitto. Per ogni azione della matrice provare modifiche staged e non staged disgiunte o a rischio, confrontando indice, HEAD, stash e file locali. Distinguere le ref aggiornate dal fetch del pull.
- In ciascun caso bloccato provare rinuncia e conferma dello stash di B, nuovo tentativo su A e ripristino locale esplicito. Confrontare lo staging parziale di B prima e dopo. Nessun commit di Revert deve includere il lavoro messo da parte.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Provare Revert su un merge, su un commit bloccato da file locali e infine su uno applicabile. Verificare il nuovo commit e la permanenza dell’originale.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 40 dell’indice nello stesso cambiamento.
