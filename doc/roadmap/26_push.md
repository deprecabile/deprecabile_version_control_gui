# 26 — Anteprima e push ordinario

Ispezionare i commit in uscita e pubblicarli sulla destinazione confermata.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-06`, `BR-07`, `BR-17`, `BR-18`, `BR-19`, `BR-37`

## Lavoro in ordine TDD

1. Aggiungere **Push** e Ctrl+Shift+K. Presentare commit, remoto collegato e branch di destinazione. Consentire altro remoto, ricalcolare la lista e segnalare l’assenza di upstream proponendone la creazione.
2. Costruire l’anteprima da una proposta immutabile contenente branch locale, hash della punta, hash da inviare, remoto e ref di destinazione. Alla conferma rileggere branch e punta da Git dentro la mutazione. Se sono cambiati, bloccare l’invio, mostrare la nuova anteprima e richiedere una nuova conferma. In detached HEAD disabilitare il push.
3. Eseguire il push annullabile con `<hash-confermato>:refs/heads/<branch>`. Usare l’hash anche dopo la rivalidazione per coprire spostamenti della ref tra controllo e invio. Se richiesto collegare l’upstream al branch verificato dopo il successo. Su rifiuto spiegare la causa senza forzare. Applicare le [opzioni forzate](./03_git_startup.md#opzioni-forzate) del push, così nessun tag parte insieme al branch. Verso un remoto SSH non inviare nulla e spiegarne il motivo. Riallineare anche su errore o cancellazione. Riutilizzare la proposta nelle tappe 27, 34 e 38.

## Prove di accettazione

- In `GitTests`, con repository bare locale e secondo clone, provare prima pubblicazione, cambio destinazione, annullamento senza invio e aggiornamento concorrente da un secondo clone. Verificare upstream, commit effettivamente ricevuti e nessun nuovo tentativo forzato.
- Mostrare A → B → C, poi creare D da terminale. La vecchia conferma non deve inviare nulla. Ripetere cambiando branch a parità di hash. Se invece D arriva dopo il controllo, il remoto deve ricevere al massimo C. Provare le due finestre temporali con un runner controllato e verificare la refspec ricevuta dal repository bare.
- Con `push.followTags=true` e un tag annotato locale verificare che sul remoto arrivi solo il branch.
- Aggiungere a `RemoteTests` il solo rifiuto reale di GitHub per un push non fast-forward e verificarne il messaggio all’utente.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Confrontare la lista con i commit locali, annullare e riaprire l’anteprima da tastiera. Pubblicare solo sul branch remoto di prova.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 26 dell’indice nello stesso cambiamento.
