# 29 — Eliminazione di un branch remoto

Rimuovere soltanto il riferimento remoto scelto dal selettore o dal Log.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-32`

## Lavoro in ordine TDD

1. Chiedere conferma indicando il remoto e il nome completo del branch. Distinguere l’azione da quella locale. Eseguire solo sulla destinazione confermata, con avanzamento e annullamento di rete.
2. Rileggere i riferimenti e aggiornare selettore e Log anche su errore, mantenendo il locale e spiegando l’eventuale rifiuto.

## Prove di accettazione

- Provare annullamento, branch omonimo locale e remoto, accesso negato e rimozione riuscita. Controllare dal secondo clone la sola ref rimossa.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Dal Log selezionare un branch remoto di prova. Leggere la destinazione, annullare, poi confermare e verificare che il locale resti disponibile.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 29 dell’indice nello stesso cambiamento.
