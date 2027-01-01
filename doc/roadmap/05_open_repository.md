# 05 — Apertura e finestre indipendenti

Aprire una cartella da Home e lavorare in finestre separate, con radice e branch corretti in ciascuna.

## Requisiti da chiudere

[HOME](../to_be/07_schermata_iniziale_e_clone.md) `HOME-06`, `HOME-07`, `HOME-08`, `HOME-17`, `HOME-19`

[UI](../to_be/01_ui_e_navigazione.md) `UI-04`

[BR](../to_be/02_branch_e_remotes.md) `BR-01`

## Lavoro in ordine TDD

1. Collegare il selettore Windows alla cartella di Settings, tornando a `C:\` se inesistente. Risolvere con Git la radice anche da una sottocartella. Su annullamento o cartella estranea restare in Home, spiegando l’errore nel secondo caso.
2. Costruire con la factory di Composition una `RepositorySession` per finestra. Mostrare sempre il branch in alto, rappresentare repository senza commit e segnalare HEAD detached con hash. Leggere dal disco lo stato di eventuali operazioni sospese e impedire da subito le mutazioni incompatibili.
3. Aggiungere Settings e **Open another repository**. Quest’ultimo apre una nuova Home senza perdere lo stato della prima finestra. Rilasciare le risorse della sola sessione chiusa.

## Prove di accettazione

- Aprire due repository temporanei con branch diversi, uno attraverso una sottocartella con accenti. Verificare isolamento, impostazioni condivise e comportamento per cartella estranea, HEAD detached e branch senza commit.

**Prova sul pacchetto estratto** — Aprire due finestre, controllare percorsi iniziali e branch, chiuderne una e continuare a usare l’altra. Riprovare dopo aver rimosso la cartella iniziale di prova.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 05 dell’indice nello stesso cambiamento.
