# 42 — Reset con anteprima delle perdite

Riportare il branch al commit selezionato scegliendo esplicitamente quali modifiche conservare.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-39`, `LOG-40`

[FILE](../to_be/05_esplora_file_e_viewer.md) `FILE-10`

## Lavoro in ordine TDD

1. Aggiungere **Reset to here** al menu. Disabilitarlo in HEAD detached con il motivo. Mostrare Soft, Mixed predefinito e Hard. Dopo la gestione dei buffer, per Hard calcolare i file locali a rischio e richiedere conferma con elenco aggiornato prima di procedere.
2. Soft conserva indice e file, Mixed riallinea l’indice preservando il lavoro, Hard riallinea anche i file interessati. Rileggere lo stato e ricaricare gli editor secondo le regole comuni.
3. Verificare la gestione dei buffer per switch, pull, merge, rebase, cherry-pick, revert e reset. Prima di procedere salvare o scartare su scelta dell’utente. Interrompere l’avvio se il salvataggio fallisce. Inibire Ctrl+S e pulsanti durante la mutazione.

## Prove di accettazione

- Su tre copie della stessa storia con staging parziale confrontare HEAD, indice e byte dopo ogni modalità. Per Hard verificare elenco completo e assenza di cambi se si annulla. Provare un file modificato dopo l’anteprima.

**Prova sul pacchetto estratto** — Controllare la scelta iniziale Mixed. Rifiutare Hard, verificare i file e poi confermare su una copia sacrificabile. Ripetere con una scheda non salvata.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 42 dell’indice nello stesso cambiamento.
