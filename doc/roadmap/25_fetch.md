# 25 — Aggiornamento esplicito dei remoti

Aggiornare tutti i remoti solo su richiesta, lasciando invariato il branch locale.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-12`, `BR-13`, `BR-35`, `BR-41`

[UI](../to_be/01_ui_e_navigazione.md) `UI-09`

## Lavoro in ordine TDD

1. Aggiungere **Fetch** in alto. Aggiornare tutti i remoti configurati con avanzamento e una sola mutazione per sessione. Mostrare quale remoto ha dato errore e riallineare anche dopo esito parziale. Riconoscere dall’URL effettivo i remoti SSH, non contattarli e segnalarli come non supportati. Se tutti i remoti sono SSH, **Fetch** spiega il motivo e non avvia nulla. Riutilizzare questo controllo in ogni operazione di rete successiva.
2. Rendere annullabili solo le fasi di rete su esplicita richiesta. Terminare i processi interessati e rileggere il disco. Mantenere non interrompibili i comandi locali già avviati. Vietare contatti automatici da apertura, timer, focus e Refresh.

## Prove di accettazione

- In `GitTests` usare due repository bare locali come remoti. Pubblicare da un secondo clone e controllare entrambi, poi renderne uno irraggiungibile. Verificare hash di HEAD, file e indice immutati. Simulare Stop durante la ricezione e arrivo tardivo di output.
- Aggiungere un remoto SSH fittizio accanto a uno locale. Il secondo si aggiorna, il primo compare come non supportato e non parte alcun processo `ssh`. Il resto del repository resta consultabile.
- Con `fetch.prune` e `fetch.pruneTags` attivi verificare che un tag solo locale sopravviva al fetch.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Tornare alla finestra, premere F5 e verificare in Console l’assenza di fetch automatici. Usare Fetch, annullare e poi completare l’aggiornamento.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 25 dell’indice nello stesso cambiamento.
