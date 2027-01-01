# 15 — Commit dei soli file selezionati

Registrare solo i file scelti anche quando un altro programma ha già preparato lo staging di altri file.

## Requisiti da chiudere

[WT](../to_be/03_working_tree_e_commit.md) `WT-08`, `WT-09`, `WT-11`, `WT-12`, `WT-13`, `WT-27`

[UI](../to_be/01_ui_e_navigazione.md) `UI-08`

[LOG](../to_be/04_git_log.md) `LOG-07`

## Lavoro in ordine TDD

1. Sotto l’elenco inserire messaggio, ultimi dieci messaggi riutilizzabili e modificabili e pulsante **Commit**. Disabilitarlo senza testo o senza selezione. Evidenziare lo staging parziale e avvertire prima di includere l’intero file selezionato.
2. Serializzare le mutazioni per sessione senza accodarle. Aggiungere solo gli untracked scelti, passare i percorsi a `git commit --only` via stdin con separazione NUL e messaggio esplicito su canale distinto. Per rinomine passare entrambi i percorsi. Se il commit fallisce, togliere dall’indice solo gli untracked aggiunti dall’app, come descritto in [architettura §5](../architettura.md), senza toccare i file su disco. Escludere commit parziali durante operazioni sospese.
3. Rileggere working tree, branch e Log dopo ogni mutazione anche fallita. Riconciliare le selezioni, impedire il doppio avvio e lasciare intatti gli eventuali lock esterni. Rendere questa regola comune alle azioni successive.

## Prove di accettazione

- Verificare su disco primo commit, elenco oltre il limite di riga Windows, rinomina, untracked, staging parziale scelto e non scelto. Confrontare indice e file esclusi prima e dopo. Provare undici messaggi e modifica del testo richiamato.
- Con HEAD detached e nessuna operazione sospesa eseguire un commit valido. Verificare che HEAD resti detached, l’avviso mostri il nuovo hash e nessun branch sia stato creato o spostato.
- Far fallire il commit con un hook `pre-commit`, con e senza commit iniziale, selezionando un untracked. Il file deve tornare untracked con gli stessi byte e l’indice essere identico a prima. Ripetere con un hook che modifica il file prima di fallire: il contenuto su disco resta quello lasciato dall’hook.
- Con `commit.cleanup=strip` verificare che una riga del messaggio che inizia con `#` sia conservata.
- Simulare lock e comando lento. La seconda mutazione non parte neppure a fine attesa, il Log resta consultabile e un errore non lascia uno snapshot vecchio.

**Prova sul pacchetto estratto** — Preparare due file da terminale, deselezionarne uno e aggiungere un untracked. Eseguire Commit e verificare dal Log e da Git che lo staging escluso sia rimasto intatto.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 15 dell’indice nello stesso cambiamento.
