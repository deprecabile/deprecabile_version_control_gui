# 03 — Controllo di Git all’avvio

All’avvio distinguere un Git funzionante da uno assente, inutilizzabile o troppo vecchio, senza bloccare la finestra.

## Requisiti da chiudere

[UI](../to_be/01_ui_e_navigazione.md) `UI-01`, `UI-02`

## Lavoro in ordine TDD

1. Cercare `git.exe` solo nelle directory assolute del PATH e fissare il percorso assoluto per il processo. Verificare `--version` e la soglia 2.40, compresi suffissi di Git for Windows. Mostrare una diagnosi inglese specifica prima di abilitare l’uso di Git.
2. Implementare per questo caso il runner di [architettura §3](../architettura.md). Separare costruzione argomenti, processo, parsing ed esito. Usare `ArgumentList`, nessuna shell, stdin chiuso salvo necessità, letture simultanee di stdout in byte e stderr, ambiente controllato e cancellazione delle letture con i figli.

## Prove di accettazione

- Simulare PATH vuoto, voci relative, eseguibile non avviabile, output anomalo, 2.39, 2.40 e versione successiva. Provare stream voluminosi, codice di uscita e annullamento senza attese reali nei test unitari.
- Con Git reale controllare versione e percorso scelto da una cartella temporanea non fidata. Annotare versione e comando delle catture usate nei test.

**Prova sul pacchetto estratto** — Avviare con PATH valido e poi con PATH privo di Git limitato al processo di prova. Verificare diagnosi e reattività senza cambiare l’ambiente di sistema.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 03 dell’indice nello stesso cambiamento.
