# 35 — Scelta tra versioni binarie o eliminazione

Chiudere un conflitto che richiede di conservare un’intera versione o confermare una cancellazione.

## Requisiti da chiudere

[CONF](../to_be/06_conflitti.md) `CONF-14`

## Lavoro in ordine TDD

1. Distinguere binario e modifica contro eliminazione dagli stadi disponibili. Identificare i lati e mostrare le alternative effettive, compresa l’assenza del file. Evitare conversioni in testo.
2. Applicare la scelta preservando i byte o registrando la cancellazione. Ricontrollare lo stato del file e aggiornare l’indice solo dopo l’applicazione riuscita. Mantenere il conflitto aperto su errore.

## Prove di accettazione

- Confrontare byte e indice per entrambi i lati binari. Provare modifica contro eliminazione nei due versi, scelta di eliminare, annullamento e file bloccato.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Scegliere una versione binaria e poi l’eliminazione in un secondo conflitto. Controllare elenco residuo e stato su disco.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 35 dell’indice nello stesso cambiamento.
