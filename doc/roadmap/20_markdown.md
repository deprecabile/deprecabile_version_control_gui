# 20 — Lettura e modifica del Markdown

Aprire Markdown già renderizzato, passare al sorgente e vedere subito l’anteprima delle modifiche non salvate.

## Requisiti da chiudere

[FILE](../to_be/05_esplora_file_e_viewer.md) `FILE-02`, `FILE-04`, `FILE-11`, `FILE-12`, `FILE-22`, `FILE-23`

## Lavoro in ordine TDD

1. Instradare il doppio click in Files verso editor di testo o vista .md. Usare Markdig nella libreria per un modello immutabile con titoli, liste, enfasi, tabelle, task list e blocchi di codice. Renderizzare in WPF in sola lettura col tema comune.
2. Alternare vista e sorgente senza duplicare il testo. Rigenerare l’anteprima dal buffer attuale, mantenendo stato non salvato, cronologia di modifica e salvataggio normale.
3. Mostrare immagini locali del repository senza scaricare immagini remote. Aprire file interni in schede e link HTTP o HTTPS nel browser predefinito su click. Verificare la destinazione effettiva dei percorsi relativi.

## Prove di accettazione

- Provare i costrutti supportati, link relativi annidati, immagine mancante, destinazione esterna alla radice e URL remoto. Verificare zero richieste automatiche e nessuna scrittura al cambio vista.

**Prova sul pacchetto estratto** — Aprire un .md, cambiare una tabella nel sorgente, tornare alla vista, seguire un link locale e verificare la diff solo dopo il salvataggio.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 20 dell’indice nello stesso cambiamento.
