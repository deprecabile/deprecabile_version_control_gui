# 03 — Working Tree e Commit

## 1. Obiettivo

Offrire una vista chiara e rapida dello stato corrente della cartella di lavoro (ispirata al pannello Commit di IntelliJ IDEA), per ispezionare tutte le modifiche, visualizzarne le diff e creare commit.

---

## 2. Funzionalità target

### 2.1 Elenco dei file nel Working Tree
La vista mostra in modo distinto e immediato tutti i file che differiscono da `HEAD` o non sono tracciati:
- **WT-01** — File modificati (modified).
- **WT-02** — File cancellati (deleted).
- **WT-03** — File nuovi (added / staged).
- **WT-04** — File untracked (non ancora versionati).

I file sono divisi in gruppi, come nel pannello Commit di IntelliJ:
- **WT-10** — I file già tracciati da Git e quelli untracked compaiono in due gruppi visivamente separati, **Changes** e **Untracked**.
- **WT-18** — Ogni gruppo mostra il numero di file e si può comprimere. I file sono in una lista semplice: nome, seguito dal percorso della cartella in secondo piano. Il colore del nome indica lo stato del file.
- **WT-26** — Un file rinominato occupa una sola riga, nella forma `vecchio → nuovo`, e si seleziona come un unico elemento.
- **WT-14** — I file in **Changes** sono inizialmente selezionati per il commit, quelli in **Untracked** no. Le scelte dell'utente si mantengono quando l'elenco si aggiorna.

- **WT-21** — L'elenco si aggiorna da solo quando cambiano i file su disco e quando l'utente torna sulla finestra. Un pulsante **Refresh** lo aggiorna a richiesta, insieme al resto dello stato del repository.

Dal menu contestuale dei file selezionati:
- **WT-22** — **Rollback** riporta i file tracciati allo stato di `HEAD`, previa conferma che elenca i file le cui modifiche andranno perse. Un file nuovo già aggiunto a Git torna untracked, senza essere eliminato.
- **WT-23** — **Delete** elimina dal disco i file untracked, previa conferma che li elenca.
- **WT-24** — **Add to .gitignore** aggiunge i file untracked al `.gitignore` nella radice del repository.

### 2.2 Visualizzazione Diff (`git diff`)
- **WT-05** — Con il doppio click su un file dell'elenco, l'utente può visualizzarne la diff generata tramite `git`.
- **WT-06** — La diff evidenzia chiaramente righe aggiunte, rimosse e contesto.
- **WT-15** — La diff è sempre affiancata (*side-by-side*): versione precedente a sinistra, nuova a destra, con le righe corrispondenti allineate. Per un file nuovo o cancellato, il lato mancante è vuoto. Una differenza dovuta solo alla conversione dei fine riga configurata in Git non compare. Vale per tutte le diff dell'applicativo, comprese quelle del Git Log.
- **WT-16** — La diff si apre in una scheda dell'area centrale e mostra i numeri di riga e l'origine delle due versioni (hash del commit o file locale).
- **WT-17** — Dalla diff l'utente vede il numero di differenze, può spostarsi alla precedente o alla successiva e passare al file precedente o successivo dello stesso elenco.
- **WT-25** — Per i file binari, al posto della diff compaiono tipo e dimensione delle due versioni.

### 2.3 Creazione Commit
- **WT-07** — L'utente sceglie i file da includere nel commit con una checkbox accanto a ciascun file. Una checkbox sul gruppo li seleziona tutti.
- **WT-11** — Il commit contiene solo i file selezionati. Un file untracked selezionato viene aggiunto a Git con lo stesso commit. Se il commit non riesce, quel file torna untracked e il suo contenuto su disco non cambia.
- **WT-12** — I file non selezionati restano come sono, compresi quelli messi in staging da un altro programma.
- **WT-13** — Un file in staging solo in parte, ad esempio da terminale, è riconoscibile nell'elenco. Se viene selezionato, l'utente è avvisato che il commit ne includerà tutto il contenuto.
- **WT-08** — Sotto l'elenco, l'utente può inserire il messaggio ed eseguire il commit tramite `git`.
- **WT-19** — Sotto il messaggio ci sono due pulsanti, **Commit** e **Commit and Push...**. Sono disabilitati se il messaggio è vuoto o se nessun file è selezionato. In stato `HEAD` detached **Commit** segue le regole ordinarie e aggiorna solo HEAD senza creare o spostare branch. **Commit and Push...** è disabilitato come previsto da [BR-33](./02_branch_e_remotes.md).
- **WT-20** — **Commit and Push...** esegue il commit e poi apre l'anteprima del push (vedi [02_branch_e_remotes.md](./02_branch_e_remotes.md)). Se il commit fallisce, l'anteprima non si apre; se l'utente annulla l'anteprima, il commit resta locale.
- **WT-27** — Un menu accanto al messaggio propone gli ultimi 10 messaggi di commit, da riutilizzare e modificare.
- **WT-09** — Al termine del commit, l'elenco dei file nel working tree e il Git Log si aggiornano automaticamente.

---

## 3. Fuori dal perimetro

- `Amend`: per correggere un messaggio c'è **Edit commit message** (vedi [04_git_log.md](./04_git_log.md)).
- Commit di singole parti di un file.
