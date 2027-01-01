# 27 — Commit seguito dall’anteprima di push

Passare direttamente da un commit riuscito alla decisione di pubblicarlo.

## Requisiti da chiudere

[WT](../to_be/03_working_tree_e_commit.md) `WT-19`, `WT-20`

## Lavoro in ordine TDD

1. Mostrare **Commit** e **Commit and Push...** sotto il messaggio. Riutilizzare il commit della tappa 15. Disabilitare entrambi senza messaggio o senza selezione.
2. Per il comando composto riutilizzare il controllo di HEAD detached già applicato al push nella tappa 26 (BR-33). In questo stato disabilitare **Commit and Push...** prima del commit e spiegarne il motivo. Lasciare disponibile **Commit** secondo le regole ordinarie. Nessun branch creato automaticamente o invio diretto da HEAD detached nella GUI.
3. Solo al successo locale, dopo l’aggiornamento, aprire l’anteprima della tappa 26 sul commit appena creato. Annullarla lascia il commit locale. Un errore di push non deve ripetere il commit.

## Prove di accettazione

- Provare messaggio vuoto, selezione vuota, hook di commit che fallisce, annullamento dell’anteprima, rifiuto e successo. Confrontare HEAD locale e remoto e contare i nuovi commit.
- Creare un altro commit dal terminale mentre l’anteprima è aperta. Verificare BR-37 e chiedere una nuova conferma senza ripetere il commit iniziale.
- Con HEAD detached, messaggio e selezione validi, verificare che il comando composto non produca commit, anteprima o traffico di rete. Provare il solo commit locale e controllare il nuovo hash. Tornare su un branch e verificare la disponibilità del comando con una nuova modifica selezionata.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Creare un commit di prova e annullare l’anteprima. Verificare il commit nel Log e ritrovarlo tra quelli in uscita.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 27 dell’indice nello stesso cambiamento.
