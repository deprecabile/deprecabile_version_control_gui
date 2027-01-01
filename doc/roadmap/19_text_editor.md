# 19 — Modifica e salvataggio dei file di testo

Modificare testo in più schede e salvarlo senza perdere modifiche locali o cambiamenti esterni.

## Requisiti da chiudere

[FILE](../to_be/05_esplora_file_e_viewer.md) `FILE-03`, `FILE-05`, `FILE-06`, `FILE-07`, `FILE-08`, `FILE-09`, `FILE-17`, `FILE-18`, `FILE-19`, `FILE-20`, `FILE-21`

## Lavoro in ordine TDD

1. Al doppio click aprire AvalonEdit con numeri di riga, sintassi per estensione nei colori del tema, a capo configurabile, Ctrl+F, Ctrl+Z, Ctrl+Y e Ctrl+S. Chiedere conferma oltre soglia. Tenere testo, operazioni di modifica per posizione e stato non salvato nella libreria.
2. Conservare il buffer al cambio scheda. Segnalare le modifiche e offrire salvataggio, scarto o annullamento alla chiusura di scheda o finestra. Ricaricare automaticamente solo buffer puliti. Chiedere conferma prima di sovrascrivere cambiamenti esterni.
3. Usare un solo componente per salvare passando da temporaneo, controllando versione su disco, codifica, BOM e fine riga. Aggiornare albero e working tree. Prima di Rollback o altre azioni che possono cambiare i file gestire i buffer sporchi. Durante le mutazioni disabilitare il salvataggio.

## Prove di accettazione

- Verificare undo e redo fino allo stato pulito, più schede, tutte le decisioni di chiusura, modifica esterna tra lettura e scrittura, scrittura fallita e conservazione dei byte con BOM, CRLF e LF.

**Prova sul pacchetto estratto** — Aprire due testi, modificarli, cambiare scheda e simulare un aggiornamento esterno. Annullare la chiusura, salvare e aprire la diff. Controllare sintassi, ricerca e ritorno a capo.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 19 dell’indice nello stesso cambiamento.
