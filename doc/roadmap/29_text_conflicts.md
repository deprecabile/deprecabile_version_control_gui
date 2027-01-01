# 29 — Risoluzione dei conflitti testuali

Risolvere i blocchi di un file di testo, salvare il risultato e marcarlo risolto nell’indice.

## Requisiti da chiudere

[CONF](../to_be/06_conflitti.md) `CONF-04`, `CONF-05`, `CONF-06`, `CONF-07`, `CONF-08`, `CONF-09`, `CONF-10`, `CONF-11`, `CONF-12`, `CONF-13`, `CONF-18`, `CONF-19`

[FILE](../to_be/05_esplora_file_e_viewer.md) `FILE-25`

[UI](../to_be/01_ui_e_navigazione.md) `UI-17`

## Lavoro in ordine TDD

1. Aprire la scheda centrale con lati in sola lettura identificati da branch o commit anche durante rebase. Leggere base e lati dagli stadi dell’indice. Leggerli con `git cat-file --filters`, così hanno i fine riga e la codifica del file su disco. Usare `git merge-file` su temporanei con marcatori non ambigui. Se manca la base, perché il file è stato aggiunto da entrambi i lati, usare una base vuota. Preapplicare le modifiche compatibili.
2. Comporre il modello di testo con intervalli e conteggio dei conflitti. Consentire un lato, l’altro, entrambi o modifica manuale. Supportare undo e redo di testo e scelte, scorrimento sincrono, evidenziazione e F7 in entrambe le direzioni con Shift per tornare indietro.
3. Tenere il risultato parziale solo in memoria, anche al cambio di scheda. Con blocchi aperti nel file disabilitare Save, Ctrl+S e la marcatura come risolto. Alla chiusura della scheda o della finestra con modifiche parziali offrire scarto o annullamento della chiusura. Dopo lo scarto ricostruire il risultato dall’indice alla riapertura.
4. A zero conflitti aperti nel file abilitare il salvataggio comune con verifica esterna, codifica, BOM e fine riga. Usare `git add` solo dopo salvataggio riuscito. Gestire l’errore di staging senza perdere il risultato.
5. Verificare soglia predefinita di 5 MB e soglia modificata per file, diff e conflitti prima dell’apertura. Completare le tre zone della finestra con schede centrali, Commit e Files a sinistra, Log e Console sotto. Search appartiene alla sola tappa facoltativa 45.

## Prove di accettazione

- Provare più blocchi con testo simile ai marcatori, lati di rebase, undo di una scelta e correzione manuale che sposta i blocchi. Verificare che conflitti residui, modifica esterna o scrittura fallita impediscano la marcatura.
- Risolvere uno di due blocchi e premere Ctrl+S. Verificare file e indice invariati. Annullare la chiusura e ritrovare la scelta, poi confermare lo scarto e riaprire il file. Entrambi i blocchi devono essere di nuovo aperti. Ripetere dopo un riavvio controllando che un altro file già risolto resti tale.
- Risolvere l’ultimo blocco, annullare la scelta e ripristinarla. Verificare che Save e Ctrl+S seguano lo stesso conteggio del file indipendentemente dagli altri file in conflitto.
- Con `core.autocrlf=true` e file CRLF risolvere un conflitto. Il file salvato deve contenere solo CRLF, l’indice solo LF e le righe non toccate non devono comparire nella diff. Ripetere con un file aggiunto da entrambi i lati.
- Confrontare file alla soglia e appena oltre nelle tre viste. Controllare le versioni dell’indice prima e dopo la conferma, comprese codifiche non UTF-8.

**Prova sul pacchetto estratto** — Risolvere un blocco con entrambi i lati e un altro a mano, annullare e ripristinare, scorrere i tre pannelli e verificare che il file risolto esca dall’elenco.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 29 dell’indice nello stesso cambiamento.
