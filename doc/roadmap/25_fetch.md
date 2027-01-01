# 25 — Aggiornamento esplicito dei remoti

Aggiornare tutti i remoti solo su richiesta, lasciando invariato il branch locale.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-12`, `BR-13`, `BR-35`

[UI](../to_be/01_ui_e_navigazione.md) `UI-09`

## Lavoro in ordine TDD

1. Aggiungere **Fetch** in alto. Aggiornare tutti i remoti configurati con avanzamento e una sola mutazione per sessione. Mostrare quale remoto ha dato errore e riallineare anche dopo esito parziale.
2. Rendere annullabili solo le fasi di rete su esplicita richiesta. Terminare i processi interessati e rileggere il disco. Mantenere non interrompibili i comandi locali già avviati. Vietare contatti automatici da apertura, timer, focus e Refresh.

## Prove di accettazione

- Con secondo clone pubblicare su ref di prova e controllare due remoti, uno anche irraggiungibile. Verificare hash di HEAD, file e indice immutati. Simulare Stop durante la ricezione e arrivo tardivo di output.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Tornare alla finestra, premere F5 e verificare in Console l’assenza di fetch automatici. Usare Fetch, annullare e poi completare l’aggiornamento.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 25 dell’indice nello stesso cambiamento.
