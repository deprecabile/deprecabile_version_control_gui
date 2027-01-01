# 24 — Clone da Home con annullamento sicuro

Clonare nella destinazione scelta e aprire il repository, oppure correggere il tentativo senza perdere dati.

## Requisiti da chiudere

[HOME](../to_be/07_schermata_iniziale_e_clone.md) `HOME-09`, `HOME-10`, `HOME-11`, `HOME-12`, `HOME-13`, `HOME-14`, `HOME-15`, `HOME-18`

[BR](../to_be/02_branch_e_remotes.md) `BR-10`, `BR-11`, `BR-36`

## Lavoro in ordine TDD

1. Da Home chiedere URL e cartella finale vuota o inesistente. Su cartella occupata bloccare e proporre un sottopercorso modificabile dal nome del repository. Rifiutare password e token nell’URL spiegando perché. Rifiutare anche gli URL SSH, compresi quelli che diventano SSH per effetto di `url.<base>.insteadOf`, con le regole di [architettura §3.4](../architettura.md). Non trasferire dati sensibili a modelli persistenti o diagnostica.
2. Usare il runner senza sessione, senza submodule, con avanzamento da stderr e annullamento esplicito. Delegare autenticazione a GCM. Evitare attese interattive. Distinguere accesso negato, remoto irraggiungibile e repository assente, offrendo output oscurato. Condividere queste regole con i comandi di rete successivi.
3. Al successo aprire e registrare nei recenti. Su errore o annullamento mantenere wizard e dati validi, terminare il processo con i figli e rimuovere solo quanto creato dal tentativo. Conservare directory preesistenti e file estranei.
4. Preparare in `GitTests` il supporto comune per i remoti: repository bare locale in una cartella temporanea e secondo clone che simula l’altro sviluppatore. Lo riutilizzano tutte le tappe successive sui remoti.
5. Preparare `RemoteTests` con le protezioni di [metodologia §3.3](../metodologia_tdd.md) e i soli scenari di clone HTTPS, autenticazione e repository inesistente. Verificare il rifiuto dell’hook su ref fuori test/ usando input locale prima di qualunque scrittura remota.

## Prove di accettazione

- Provare destinazione personalizzata, esistente vuota, piena e proposta modificata. Simulare errore, credenziali incorporate, cancellazione e file estraneo comparso nel frattempo. Verificare che non restino segreti in Console o preferenze.
- Nel clone dal repository bare locale controllare destinazione esatta, avanzamento, sessione aperta, recenti e pulizia dei tentativi interrotti.
- Provare `ssh://host/repo`, `git@host:repo` e un URL HTTPS riscritto in SSH da `insteadOf`. Il wizard li rifiuta con il motivo, senza connessioni. Un percorso Windows come `C:/repo.git` non deve essere scambiato per SSH.
- Con `core.askPass` impostato e credenziali mancanti, l’operazione termina con un errore senza aprire quella finestra.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Da Home annullare un clone in una directory temporanea preesistente. Correggere la destinazione e completarne uno verificando apertura e recenti.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 24 dell’indice nello stesso cambiamento.
