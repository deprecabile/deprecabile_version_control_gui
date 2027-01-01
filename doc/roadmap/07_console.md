# 07 — Refresh, avanzamento e Console

Controllare lo stato del repository e consultare il risultato dei comandi senza perdere la possibilità di navigare.

## Requisiti da chiudere

[UI](../to_be/01_ui_e_navigazione.md) `UI-06`, `UI-07`, `UI-20`, `UI-21`

## Lavoro in ordine TDD

1. Aggiungere **Refresh** e F5. Rileggere lo snapshot immutabile della sessione anche al ritorno del focus e dopo notifiche del watcher raggruppate. Pubblicare sul dispatcher solo l’ultima lettura valida.
2. Mostrare attività e avanzamento vicino ai comandi in alto. In basso aprire **Console** per consultare e copiare comando e output della sola finestra. Oscurare credenziali e URL sensibili prima di notifiche, diagnostica e appunti. Separare metadati UTF-8 da contenuti in byte.
3. Mostrare successi temporanei ed errori persistenti chiudibili, con descrizione, codice e stderr consultabile. Gestire la scadenza con TimeProvider. Collegare ogni comando successivo allo stesso flusso.

## Prove di accettazione

- Completare due letture in ordine inverso e inviare una raffica di eventi. Simulare avanzamento, errore e successo e verificare la durata delle notifiche, la cancellazione e l’assenza di segreti nel testo copiabile.

**Prova sul pacchetto estratto** — Cambiare branch da terminale in un repository di prova. Tornare alla finestra, usare F5 e copiare dalla Console. Una seconda finestra deve avere una cronologia distinta.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 07 dell’indice nello stesso cambiamento.
