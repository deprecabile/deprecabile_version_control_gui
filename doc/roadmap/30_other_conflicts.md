# 30 — Conflitti binari, di eliminazione, di rinomina e di submodule

Chiudere un conflitto che richiede di conservare un’intera versione o confermare una cancellazione. Dopo questa tappa nessun tipo di conflitto obbliga a uscire dall’app.

## Requisiti da chiudere

[CONF](../to_be/06_conflitti.md) `CONF-14`

## Lavoro in ordine TDD

1. Distinguere binario e modifica contro eliminazione dagli stadi disponibili. Identificare i lati e mostrare le alternative effettive, compresa l’assenza del file. Evitare conversioni in testo.
2. Trattare le rinomine percorso per percorso, offrendo per ciascuno le versioni presenti negli stadi e l’eliminazione. Una rinomina diversa sui due lati lascia tre voci: il nome originale, con la sola base, ammette solo l’eliminazione. Spiegare il legame tra le voci quando è noto.
3. Per un submodule mostrare i due commit e registrare nell’indice quello scelto, oppure l’eliminazione. Non aggiornare né scaricare la sua cartella.
4. Applicare la scelta preservando i byte o registrando la cancellazione. Ricontrollare lo stato del file e aggiornare l’indice solo dopo l’applicazione riuscita. Mantenere il conflitto aperto su errore.

## Prove di accettazione

- Confrontare byte e indice per entrambi i lati binari. Provare modifica contro eliminazione nei due versi, scelta di eliminare, annullamento e file bloccato.
- Provare rinomina contro rinomina diversa, rinomina contro eliminazione e due file rinominati allo stesso nome. In ogni caso le voci offerte devono permettere di svuotare l’elenco e completare l’operazione.
- Provare un submodule spostato su commit diversi dai due lati. Verificare il commit registrato nell’indice, la cartella invariata e nessun accesso alla rete.

**Prova sul pacchetto estratto** — Scegliere una versione binaria e poi l’eliminazione in un secondo conflitto. Controllare elenco residuo e stato su disco.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 30 dell’indice nello stesso cambiamento.
