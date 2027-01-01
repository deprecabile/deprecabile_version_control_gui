# 35 — Eliminazione di un branch remoto

Rimuovere soltanto il riferimento remoto scelto dal selettore o dal Log.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-32`

[LOG](../to_be/04_git_log.md) `LOG-17`

## Lavoro in ordine TDD

1. Chiedere conferma indicando il remoto e il nome completo del branch. Distinguere l’azione da quella locale. Con questa azione si completa la parità tra selettore e menu dei branch del Log. Eseguire solo sulla destinazione confermata, con avanzamento e annullamento di rete.
2. Rileggere i riferimenti e aggiornare selettore e Log anche su errore, mantenendo il locale e spiegando l’eventuale rifiuto.

## Prove di accettazione

- Provare annullamento, branch omonimo locale e remoto, accesso negato e rimozione riuscita. Controllare dal secondo clone di un repository bare locale la sola ref rimossa.
- Confrontare i due menu per branch locale, corrente, remoto e HEAD detached. Azioni, disponibilità e motivazioni devono coincidere.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Dal Log selezionare un branch remoto di prova. Leggere la destinazione, annullare, poi confermare e verificare che il locale resti disponibile.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 35 dell’indice nello stesso cambiamento.
