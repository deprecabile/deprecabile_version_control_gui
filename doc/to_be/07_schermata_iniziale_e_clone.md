# 07 — Schermata iniziale e Clone

## 1. Obiettivo

Accogliere l'utente con una schermata da cui riprendere subito un repository recente, aprirne un altro o clonarne uno nuovo.

---

## 2. Funzionalità target

### 2.1 Schermata iniziale
- **HOME-01** — All'apertura, l'applicativo mostra la schermata iniziale.
- **HOME-02** — La schermata elenca gli ultimi repository aperti, dal più recente, con nome e percorso di ciascuno.
- **HOME-03** — L'utente può aprire un repository scegliendolo dall'elenco.
- **HOME-04** — Se un repository dell'elenco non esiste più nel percorso salvato, l'utente viene avvisato e può toglierlo dall'elenco.
- **HOME-05** — L'utente può togliere un repository dall'elenco. I file su disco non vengono toccati.
- **HOME-16** — L'elenco contiene al massimo 10 repository. Il numero si può cambiare nelle preferenze.

### 2.2 Apertura di un altro repository
- **HOME-06** — L'utente può aprire un repository non in elenco scegliendone la cartella con la finestra di selezione di Windows.
- **HOME-07** — La selezione parte dalla cartella iniziale indicata nei Settings. Il valore predefinito è `C:\`, usato anche se la cartella indicata non esiste più.
- **HOME-08** — Se la cartella scelta non appartiene a un repository Git, l'utente riceve un messaggio chiaro e resta nella schermata iniziale.
- **HOME-19** — Se la cartella scelta è una sottocartella di un repository, si apre il repository che la contiene.
- **HOME-17** — Con un repository già aperto, il comando **Open another repository** apre la schermata iniziale in una nuova finestra.

### 2.3 Clone di un repository
- **HOME-09** — L'utente può avviare dalla schermata iniziale un wizard leggero, in cui incolla l'URL del remoto e sceglie la cartella di destinazione. Gli URL SSH non sono accettati, come previsto da BR-41 in [02_branch_e_remotes.md](./02_branch_e_remotes.md).
- **HOME-10** — La cartella di destinazione è quella finale: il repository viene clonato direttamente al suo interno, quindi l'utente può darle il nome che preferisce.
- **HOME-11** — La destinazione deve essere vuota o non esistere ancora. Se contiene già qualcosa, il clone non parte e l'utente ne vede il motivo.
- **HOME-18** — Se l'utente sceglie una cartella non vuota, il wizard propone di aggiungere al percorso il nome del repository ricavato dall'URL: per `C:\dev` propone `C:\dev\nome-del-repo`. La proposta si può modificare.
- **HOME-12** — Durante il clone l'utente vede l'avanzamento e può annullare.
- **HOME-13** — Al termine del clone, il repository si apre direttamente e compare tra i recenti.
- **HOME-14** — Se il clone fallisce o viene annullato, il wizard resta aperto con i dati inseriti e, in caso di errore, ne mostra il motivo. Vengono rimossi solo i file creati da quel tentativo.
- **HOME-15** — Un URL che contiene una password o un token non viene accettato, perché Git lo salverebbe in chiaro nel repository. L'utente ne riceve la spiegazione. L'autenticazione segue le regole di [02_branch_e_remotes.md](./02_branch_e_remotes.md).

---

## 3. Fuori dal perimetro

- Submodule: il clone non li scarica.
