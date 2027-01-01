# 04 — Schermata iniziale e preferenze

Aprire la Home, modificare le quattro preferenze da Settings e ritrovarle al riavvio.

## Requisiti da chiudere

[HOME](../to_be/07_schermata_iniziale_e_clone.md) `HOME-01`

[UI](../to_be/01_ui_e_navigazione.md) `UI-10`, `UI-11`, `UI-13`, `UI-14`, `UI-15`, `UI-22`

## Lavoro in ordine TDD

1. Alla prima apertura creare `%APPDATA%\DeprecabileVersionControlGui\settings.json` completo. Esporre cartella iniziale (`C:\`), limite recenti (10), soglia file grandi (5 MB), a capo automatico. Prima dei test fissare nel target il default del ritorno a capo e gli intervalli validi se ancora assenti.
2. Usare un componente condiviso tra finestre, `System.Text.Json`, sostituzione tramite temporaneo e ultima scrittura tra processi. Scrivere percorsi con slash, leggere entrambi i separatori, commenti e virgole finali. Le modifiche manuali si applicano al prossimo avvio. Evitare riscritture alla sola apertura di un file valido.
3. Aprire Settings da Home e, appena disponibile, dalla finestra del repository. Avvisare per un valore invalido e ripristinare solo quello. Con file illeggibile preservarne copia, avvisare e partire con i default. Nessuna importazione da vecchi formati.

## Prove di accettazione

- Con store simulato provare primo avvio, salvataggio, lettura manuale, valore errato e documento corrotto. Verificare su disco temporaneo che un salvataggio interrotto non tronchi l’originale.

**Prova sul pacchetto estratto** — Cambiare preferenze, riavviare, modificare a mano un solo valore rendendolo invalido e verificare avviso e conservazione degli altri in un profilo di prova.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 04 dell’indice nello stesso cambiamento.
