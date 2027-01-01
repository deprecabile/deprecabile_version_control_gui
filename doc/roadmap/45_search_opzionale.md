# 45 — Ricerca globale con Ctrl+H (opzionale)

**Facoltativa, solo dopo la 44.** Trovare testo salvato nel repository e raggiungere la riga esatta nell’editor.

## Requisiti da chiudere

[FILE](../to_be/05_esplora_file_e_viewer.md) `FILE-26`, `FILE-27`, `FILE-28`, `FILE-29`, `FILE-30`, `FILE-31`

## Lavoro in ordine TDD

1. Attivare insieme la scheda Search di UI-17 e la scorciatoia Ctrl+H di UI-23. Prima di questa tappa non esporre controlli vuoti né intercettare la scorciatoia. Ctrl+F resta indipendente.
2. Aprire **Search** in basso con Ctrl+H. Offrire testo, regex e distinzione maiuscole. Usare `git grep --untracked` escludendo binari e ignorati. Segnalare eventuali buffer non salvati.
3. Mostrare risultati progressivi per file con numero e testo della riga. Interpretare exit 1 come nessuna corrispondenza. Esporre Stop, terminare la lettura sostituita e scartare risultati tardivi.
4. Al doppio click raggiungere la riga nel sorgente, anche Markdown. Rispettare soglia e buffer aperti.

## Prove di accettazione

- Cercare in tracked, untracked, ignorati e binari. Provare nomi con spazi, regex errata, zero risultati, due ricerche sovrapposte e interruzione esplicita.

**Prova sul pacchetto estratto** — Modificare un Markdown senza salvarlo, cercare il testo su disco e aprire la riga. Verificare avviso e conservazione del buffer.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 45 dell’indice nello stesso cambiamento.
