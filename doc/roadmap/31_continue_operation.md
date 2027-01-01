# 31 — Completamento e ripresa dopo un conflitto

Completare un’operazione già avviata, anche dopo un riavvio o più arresti per conflitti.

## Requisiti da chiudere

[CONF](../to_be/06_conflitti.md) `CONF-02`, `CONF-15`, `CONF-16`

## Lavoro in ordine TDD

1. Abilitare il completamento solo quando non restano file irrisolti. Offrire messaggio proposto modificabile per merge, cherry-pick e revert. Registrare il messaggio scelto prima di proseguire: l’editor nullo della tappa 03 impedisce a `rebase --continue` e agli altri comandi di aprirne uno. Per il merge eseguire il commit dell’intero indice. Elencare nella finestra i file tracciati con modifiche non incluse, non selezionati, e aggiungere all’indice solo quelli scelti. Nel rebase non proseguire finché ne restano e spiegarne il motivo.
2. Proseguire l’operazione corretta leggendo lo stato su disco. Dopo ogni passo aggiornare progresso, conflitti, branch, Log e working tree. In una sequenza tornare alla risoluzione quando necessario. Ripristinare gli altri comandi solo a operazione conclusa.

## Prove di accettazione

- Avviare da fuori app i quattro tipi di operazione. Riaprire prima e dopo la risoluzione, verificare il messaggio finale e due arresti successivi per rebase e cherry-pick multiplo. Provare il completamento fallito senza perdere lo stato.
- Con `core.editor` impostato su un programma che segnala l’avvio, verificare che nessun completamento lo apra.
- Durante un merge modificare un file non in conflitto. Completare una volta senza includerlo, e ritrovarlo tra le modifiche locali, e una volta includendolo nel commit. Ripetere in un rebase, che deve fermarsi finché la modifica non è inclusa o annullata nell’editor.
- Preparare con Git CLI uno stash di B prima di generare un conflitto su A. Dopo completamento o abort controllare che lo stash sia ancora presente, che B non sia entrato nel commit e che non sia stato riapplicato automaticamente.

**Prova sul pacchetto estratto** — Riprendere un merge già risolto nell’indice, cambiare messaggio e verificare i genitori del nuovo commit. Su una sequenza controllare indicazione di avanzamento e nuovo elenco.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 31 dell’indice nello stesso cambiamento.
