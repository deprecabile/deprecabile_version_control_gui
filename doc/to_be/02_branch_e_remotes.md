# 02 — Branch e Remotes

## 1. Obiettivo

Consentire di gestire branch e sincronizzazione con i repository remoti con la stessa immediatezza della UX di **IntelliJ IDEA**, delegando tutte le operazioni a `git` CLI.

---

## 2. Funzionalità target

### 2.1 Cambio branch
- **BR-01** — L'utente vede sempre qual è il branch corrente.
- **BR-02** — L'utente può passare a un altro branch.
- **BR-03** — L'elenco dei branch è accessibile in modo diretto dalla UI (ispirato al widget/menu branch di IntelliJ).
- **BR-26** — Il selettore ha un campo di ricerca che filtra i branch mentre si scrive.
- **BR-27** — Il selettore mostra i branch in due gruppi separati, **Local** e **Remote**.
- **BR-28** — Scegliendo un branch remoto senza un corrispondente locale, l'applicativo crea il branch locale collegato e vi passa.
- **BR-29** — L'utente può creare un nuovo branch a partire da quello corrente, o dal commit corrente in stato `HEAD` detached, e passarvi.
- **BR-30** — L'utente può rinominare un branch locale.
- **BR-31** — L'utente può eliminare un branch locale, previa conferma, tranne quello corrente. Se contiene commit non uniti altrove, la conferma lo segnala.
- **BR-32** — L'utente può eliminare un branch dal remoto, previa conferma che indica remoto e branch.
- **BR-33** — In stato `HEAD` detached, al posto del nome del branch compare un avviso ben visibile con l'hash del commit corrente. Le azioni che agiscono sul branch corrente sono disabilitate e l'utente può vederne il motivo: **Pull**, **Push**, **Commit and Push...**, **Push all up to here**, merge, **Cherry-pick**, **Revert**, **Reset to here**, **Squash** ed **Edit commit message**. Restano disponibili il commit locale secondo [WT-19](./03_working_tree_e_commit.md), il fetch, il cambio di branch e la creazione di branch e tag. Se `HEAD` è detached per un'operazione in sospeso, come un rebase, valgono le regole di [06_conflitti.md](./06_conflitti.md) e l'operazione si può completare o annullare. L'eventuale pubblicazione diretta di un HEAD detached con destinazione esplicita è lasciata all'utente tramite Git CLI.

### 2.2 Fetch
- **BR-12** — L'utente può eseguire il `git fetch` con un'azione dedicata, senza modificare il branch locale.
- **BR-13** — L'applicativo contatta il remoto solo in seguito a un'azione dell'utente, mai in automatico.
- **BR-35** — Con più remoti, il fetch li aggiorna tutti, tranne quelli SSH (BR-41).

### 2.3 Pull
- **BR-04** — L'utente può eseguire il `git pull` sul branch corrente con un'azione rapida dedicata.
- **BR-05** — Al termine del pull, la UI aggiorna automaticamente lo stato del repository (log, branch e working tree).
- **BR-14** — Il pull avviene in due passi: `fetch`, che l'utente può annullare, e integrazione nel branch locale, che non si può interrompere.
- **BR-15** — Se il branch locale non ha commit propri, l'integrazione è un fast-forward.
- **BR-16** — Se branch locale e remoto sono divergenti, l'applicativo chiede all'utente se eseguire un merge o un rebase, oppure rinunciare. Non sceglie mai da solo.
- **BR-34** — Se il branch non ha un upstream, il pull chiede quale branch remoto collegare e poi prosegue.

### 2.4 Push
- **BR-06** — L'utente può eseguire il `git push` dei commit locali verso il remoto con un'azione rapida dedicata.
- **BR-07** — Al termine del push, lo stato del repository viene riallineato.
- **BR-17** — Prima del push, una finestra di anteprima mostra i commit in uscita, il remoto e il branch di destinazione. Il remoto proposto è quello collegato al branch; se ce ne sono altri, l'utente può sceglierne uno diverso.
- **BR-37** — La conferma vale solo per il branch locale, la sua punta, il commit da pubblicare e la destinazione mostrati nell'anteprima. Se alla conferma il branch o la punta locale sono cambiati, l'applicativo interrompe l'invio, avvisa l'utente e richiede una nuova anteprima e conferma. Anche se la punta si sposta durante l'invio, non vengono pubblicati commit locali successivi a quello confermato. Vale per Push, Commit and Push, force push e push parziale.
- **BR-18** — Se il branch non ha un upstream, l'anteprima lo segnala e propone di crearlo.
- **BR-19** — Se il remoto rifiuta il push, l'utente riceve una spiegazione e nulla viene forzato in automatico.
- **BR-20** — Il force push si esegue solo con un **pulsante distinto** da quello del push normale, accompagnato da un avviso e dall'elenco dei commit remoti noti che verrebbero rimossi.
- **BR-21** — Il force push ha effetto solo se il branch remoto è ancora nello stato mostrato nell'anteprima. Se nel frattempo è cambiato, viene rifiutato e i commit altrui non vengono cancellati.

### 2.5 Merge
- **BR-08** — L'utente può eseguire il `git merge` di un altro branch nel branch corrente direttamente dalla GUI.
- **BR-09** — Al termine del merge, anche se fallito o in conflitto, lo stato del repository (working tree, log e branch) viene aggiornato.
- **BR-22** — Se è possibile un fast-forward, il branch corrente avanza senza merge commit; altrimenti il merge commit viene creato.

### 2.6 Modifiche locali non committate
- **BR-23** — Cambio branch, merge, pull, cherry-pick e revert preservano le modifiche locali estranee quando Git consente di procedere. Se i file a rischio o lo staging impediscono l'operazione, l'applicativo spiega il blocco, mostra i percorsi interessati e offre di mettere da parte le modifiche. Un rifiuto preliminare lascia invariati HEAD, indice e file locali. Nel pull restano gli aggiornamenti del fetch già concluso.
- **BR-24** — Il rebase richiede che non ci siano modifiche locali ai file tracciati; se ce ne sono, l'utente viene avvisato e l'operazione non parte.
- **BR-25** — L'applicativo non esegue mai uno stash automatico.

#### Stash locale dei file selezionati

- **BR-38** — Dal pannello Commit o in seguito a un blocco per modifiche locali, l'utente può scegliere **Stash selected changes...** e confermare l'elenco dei file da mettere da parte. Lo stash comprende solo quei file, incluse le loro modifiche in staging e fuori staging. Gli altri file e il loro staging restano invariati. L'utente può poi rilanciare l'operazione.
- **BR-39** — Da **Stashes** l'utente ritrova lo stash anche dopo un riavvio, ne verifica i file e sceglie **Pop stash** per ripristinarli nel working tree e nell'indice locali, conservando anche lo staging parziale. Il ripristino riuscito rimuove soltanto la voce scelta. Creazione e ripristino non spostano il branch, non aggiungono commit alla sua storia e non contattano il remoto.
- **BR-40** — In caso di annullamento, errore o conflitto lo stash resta disponibile. Durante un'operazione sospesa creazione e ripristino sono disabilitati. Se il ripristino rischia di sovrascrivere altre modifiche, l'applicativo si ferma e indica i file interessati. Se Git ha già applicato parte delle modifiche, l'utente vede lo stato effettivo e può intervenire manualmente.

### 2.7 Conflitti
I conflitti generati da merge e pull si risolvono come descritto in [06_conflitti.md](./06_conflitti.md).

### 2.8 Credenziali
- **BR-10** — L'applicativo non chiede, non legge e non salva mai credenziali. L'autenticazione è delegata interamente agli strumenti configurati nel sistema, come Git Credential Manager.
- **BR-11** — Se l'autenticazione non riesce, l'operazione termina con un errore chiaro e non resta in attesa di un input. La finestra di accesso aperta da Git Credential Manager è ammessa: appartiene a quello strumento e l'utente può annullare l'operazione.
- **BR-41** — I remoti SSH non sono supportati. Un'operazione di rete verso un remoto SSH non parte e l'utente ne vede il motivo. Consultazione e operazioni locali restano disponibili. Con più remoti, il fetch aggiorna gli altri e segnala quelli SSH non aggiornati.

### 2.9 Errori del remoto
- **BR-36** — Per remoto irraggiungibile, accesso negato e repository inesistente, l'utente riceve un messaggio specifico e comprensibile, da cui può consultare l'output originale di `git`.

---

## 3. Fuori dal perimetro

- Remoti SSH: esclusi dalla prima release, sono una possibile evoluzione futura. Si usano i remoti HTTPS.
