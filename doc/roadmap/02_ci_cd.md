# 02 — Controlli obbligatori e pacchetto con GitHub Actions

Impedire che una modifica con test falliti entri in `main` e produrre su GitHub lo stesso ZIP verificato in locale. Il controllo si applica all’integrazione tramite pull request (PR). Un commit locale non contatta GitHub.

Tappa tecnica guidata da [architettura §9](../architettura.md) e [metodologia TDD §3](../metodologia_tdd.md).

## Lavoro in ordine TDD

1. Versionare i workflow in `.github/workflows/`. Usare un runner Windows x64, l’SDK fissato in 01, permessi di sola lettura per il checkout e nessuna credenziale per i test remoti. Propagare gli errori di ogni comando e conservare i rapporti di test anche in caso di fallimento.
2. Per ogni PR verso `main`, inclusi gli aggiornamenti, e per i push ordinari, ripristinare e compilare la solution Release, compilare separatamente `RemoteTests`, eseguire `Tests` e poi `GitTests`. Nessuna delle due suite usa la rete. Dare al controllo PR un nome stabile e univoco, `pr-checks`. In un secondo controllo, `git-min-version`, ripetere `GitTests` con Git 2.40, la versione minima promessa. Entrambi senza filtri per percorso o condizioni che li facciano risultare saltati.
3. Escludere dai push i branch `test/**` riservati alla suite remota. Su PR il filtro branch riguarda la destinazione. Rifiutare in entrambi i controlli obbligatori una sorgente `test/**` identificata da `github.head_ref`, prima di eseguire test del progetto. Tenere separati i nomi dei controlli di push e PR.
4. Dopo la prima esecuzione configurare e documentare su GitHub la protezione effettiva di `main`. Richiedere PR, branch aggiornato e i controlli `pr-checks` e `git-min-version` dalla GitHub App attesa, senza bypass, push diretto, force push o eliminazione. Verificare l’effetto nelle impostazioni del repository. Il solo YAML non chiude la tappa.
5. Per la release prevedere un avvio tramite tag su revisione integrata e verificata. Sullo stesso SHA esigere i due controlli obbligatori, in job distinti, riutilizzando l’esito se il push su `main` li ha già superati. Il job che richiama lo script di 01 e carica lo ZIP come artefatto dipende dal successo di entrambi. Documentare la prova manuale di `RemoteTests` prima del lancio, quando la suite contiene scenari. Mai eseguirla in Actions.

## Workflow di riferimento

Adattare il modello di VerbaFabula al contratto di [01](./01_empty_project.md). Tenere tutte le istruzioni eseguibili da questo repository, senza riferimenti a checkout vicini.

- **CI ordinaria**. In `.github/workflows/ci.yml` usare `pull_request` verso `main` e `push` con `branches-ignore: ['test/**']`. Verificare checkout completo con `git ls-files --deleted`, disattivare la persistenza delle credenziali, installare e controllare .NET 11 stabile. Indicizzare la cache NuGet per sistema, SDK, solution, progetti e configurazioni di build. Ripristinare anche il progetto fuori solution e trattare i warning di compilazione come errori.
- **Controlli ripetibili**. Nello stesso job usare `build_release.ps1 --testOnly` e poi `build_release.ps1 --gitTestOnly`. Togliere Git dal PATH solo durante la fase Tests, per attestarne l’assenza, e ripristinarlo prima di GitTests. Verificare che i TRX esistano, contengano i test attesi e siano caricati anche con test rossi. Eseguire `check_checkout.ps1` della tappa 01 al termine dei controlli e prima di allegare il pacchetto. Qualsiasi modifica o operazione sospesa fa fallire il job.
- **Versione minima di Git**. Nel job `git-min-version` scaricare la distribuzione portabile ufficiale di Git for Windows 2.40, verificarne lo SHA-256 fissato nel workflow e metterla per prima nel PATH. Eseguire `build_release.ps1 --gitTestOnly` e fallire se la versione stampata dalla suite non è 2.40. In `pr-checks` resta il Git del runner, più recente.
- **Tag**. In `release.yml` accettare solo creazioni di tag di release `X.Y.Z` sullo storico di `main`, escludendo cancellazioni e riferimenti riservati. Risolvere il commit del tag e usare quello in tutti i job. Se esiste una CI completa e riuscita per un push su `main` dello stesso SHA, non ripetere i due controlli. Se manca, non è riuscita o non si può consultare, eseguirli sul commit del tag.
- **Bozza**. Dopo i due controlli riusciti, qui o su `main`, richiamare lo script con `--skipTests` e con `GITGUI_RELEASE_VERSION` dal tag. Solo il job che allega lo ZIP verificato alla GitHub Release in bozza può avere `contents: write`. Su riesecuzione aggiornare la sola bozza dello stesso tag, rifiutare una release già pubblicata. Verificare SHA-256 e metadati dopo il download. Nessuna pubblicazione pubblica automatica.

Riferimenti GitHub per [protezione di main](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches), [eventi PR](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows) e [filtri dei workflow](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax).

## Prove di accettazione

Verificare il controllo della PR e la protezione di `main` sul progetto. Per provare la sequenza di release prima dell’integrazione si può usare un repository GitHub di prova autorizzato con le stesse regole. Evitare tag di collaudo nello storico di release del progetto.

- Su PR di prova un’asserzione rossa blocca il merge. Correggerla, controllare che il nuovo SHA sia di nuovo valutato e integrabile solo a esito verde. Ripetere con un’asserzione rossa nella sola GitTests. Verificare che l’errore di compilazione del progetto remoto blocchi la PR senza avviare la suite.
- Verificare dai rapporti che `git-min-version` abbia davvero usato Git 2.40 e che una sua prova rossa blocchi la PR.
- Verificare l’esclusione dei push di prova e il divieto di integrazione dei branch riservati. In una prova controllata fare fallire a turno le due suite di release e verificare l’assenza di ZIP pubblicato. Con entrambe verdi deve comparire un solo pacchetto.

**Prova sul pacchetto estratto** — Scaricare l’artefatto verde, confrontare l’inventario con la release locale dello stesso SHA e ripetere l’avvio di 01. Registrare nella PR le esecuzioni e la protezione verificata.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 02 dell’indice nello stesso cambiamento.
