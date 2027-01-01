# 02 — Controlli obbligatori e pacchetto con GitHub Actions

Impedire che una modifica con test falliti entri in `main` e produrre su GitHub lo stesso ZIP verificato in locale. Il controllo si applica all’integrazione tramite pull request (PR). Un commit locale non contatta GitHub.

Tappa tecnica guidata da [architettura §9](../architettura.md) e [metodologia TDD §3](../metodologia_tdd.md).

## Lavoro in ordine TDD

1. Versionare i workflow in `.github/workflows/`. Usare un runner Windows x64, l’SDK fissato in 01, permessi di sola lettura per il checkout e nessuna credenziale per i test remoti. Propagare gli errori di ogni comando e conservare i rapporti di test anche in caso di fallimento.
2. Per ogni PR verso `main`, inclusi gli aggiornamenti, e per i push ordinari, ripristinare e compilare la solution Release, compilare separatamente `RemoteTests`, eseguire solo `Tests`. Dare al controllo PR un nome stabile e univoco, ad esempio `pr-checks`, senza filtri per percorso o condizioni che lo facciano risultare saltato.
3. Escludere dai push i branch `test/**` riservati alla suite remota. Su PR il filtro branch riguarda la destinazione. Rifiutare nel controllo obbligatorio una sorgente `test/**` identificata da `github.head_ref`, prima di eseguire test del progetto. Tenere separati i nomi dei controlli di push e PR.
4. Dopo la prima esecuzione configurare e documentare su GitHub la protezione effettiva di `main`. Richiedere PR, branch aggiornato e controllo PR dalla GitHub App attesa, senza bypass, push diretto, force push o eliminazione. Verificare l’effetto nelle impostazioni del repository. Il solo YAML non chiude la tappa.
5. Per la release prevedere un avvio tramite tag su revisione integrata e verificata. Sullo stesso SHA eseguire il controllo ordinario e, in un job distinto, `GitTests` con Git ≥ 2.40. Il job che richiama lo script di 01 e carica lo ZIP come artefatto dipende dal successo di entrambi. Documentare la prova manuale di `RemoteTests` prima del lancio, quando la suite contiene scenari. Mai eseguirla in Actions.

## Workflow di riferimento

Adattare il modello di VerbaFabula al contratto di [01](./01_empty_project.md). Tenere tutte le istruzioni eseguibili da questo repository, senza riferimenti a checkout vicini.

- **CI ordinaria**. In `.github/workflows/ci.yml` usare `pull_request` verso `main` e `push` con `branches-ignore: ['test/**']`. Verificare checkout completo con `git ls-files --deleted`, disattivare la persistenza delle credenziali, installare e controllare .NET 11 stabile. Indicizzare la cache NuGet per sistema, SDK, solution, progetti e configurazioni di build. Ripristinare anche il progetto fuori solution e trattare i warning di compilazione come errori.
- **Controlli ripetibili**. Usare la stessa procedura di `build_release.ps1 --testOnly`. Limitare il PATH alla sola fase Tests per attestare l’assenza di Git. Verificare che i TRX esistano, contengano i test attesi e siano caricati anche con test rossi. Ripristinare il PATH ed eseguire `check_checkout.ps1` della tappa 01 al termine dei controlli e prima di allegare il pacchetto. Qualsiasi modifica o operazione sospesa fa fallire il job.
- **Tag**. In `release.yml` accettare solo creazioni di tag di release `X.Y.Z` sullo storico di `main`, escludendo cancellazioni e riferimenti riservati. Risolvere il commit del tag e usare quello in tutti i job. Rieseguire le due suite previste anche quando il push su main è verde. La release non dipende da una ricerca di esecuzioni precedenti.
- **Bozza**. Dopo i due job riusciti richiamare lo script completo con `GITGUI_RELEASE_VERSION` dal tag. Solo il job che allega lo ZIP verificato alla GitHub Release in bozza può avere `contents: write`. Su riesecuzione aggiornare la sola bozza dello stesso tag, rifiutare una release già pubblicata. Verificare SHA-256 e metadati dopo il download. Nessuna pubblicazione pubblica automatica.

Riferimenti GitHub per [protezione di main](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches), [eventi PR](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows) e [filtri dei workflow](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax).

## Prove di accettazione

Verificare il controllo della PR e la protezione di `main` sul progetto. Per provare la sequenza di release prima dell’integrazione si può usare un repository GitHub di prova autorizzato con le stesse regole. Evitare tag di collaudo nello storico di release del progetto.

- Su PR di prova un’asserzione rossa blocca il merge. Correggerla, controllare che il nuovo SHA sia di nuovo valutato e integrabile solo a esito verde. Verificare che l’errore di compilazione del progetto remoto blocchi la PR senza avviare la suite.
- Verificare l’esclusione dei push di prova e il divieto di integrazione dei branch riservati. In una prova controllata fare fallire a turno le due suite di release e verificare l’assenza di ZIP pubblicato. Con entrambe verdi deve comparire un solo pacchetto.

**Prova sul pacchetto estratto** — Scaricare l’artefatto verde, confrontare l’inventario con la release locale dello stesso SHA e ripetere l’avvio di 01. Registrare nella PR le esecuzioni e la protezione verificata.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 02 dell’indice nello stesso cambiamento.
