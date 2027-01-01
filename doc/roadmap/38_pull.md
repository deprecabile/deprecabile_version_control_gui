# 38 — Pull con scelta fra merge e rebase

Aggiornare il branch corrente scegliendo come gestire una divergenza, con annullamento limitato alla fase di rete.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-04`, `BR-05`, `BR-14`, `BR-15`, `BR-16`, `BR-24`, `BR-33`, `BR-34`

[UI](../to_be/01_ui_e_navigazione.md) `UI-16`, `UI-23`

## Lavoro in ordine TDD

1. Completare la barra superiore con selettore, Fetch, Pull e Push. In detached HEAD mostrare avviso evidente e hash, disabilitare Pull, Push e Commit and Push... anche da tastiera. Verificare che il commit locale resti disponibile alle condizioni di WT-19. Con Ctrl+T o Pull chiedere quale branch collegare se manca upstream.
2. Gestire i buffer aperti. In una sola mutazione eseguire fetch annullabile e integrazione locale separata, senza invocare direttamente git pull. Rivalutare lo stato tra le fasi. Se già aggiornato preservare i commit locali. Se solo indietro avanzare in fast-forward.
3. Su divergenza chiedere Merge, Rebase o rinuncia. Usare il merge di 37. Per rebase esigere file tracciati puliti, senza autostash. Segnalare i percorsi a rischio. Trattare conflitti e aggiornare tutte le viste anche dopo rinuncia o errore.
4. Completare la verifica di UI-23 per contesto e focus. Globali Ctrl+K, Ctrl+Shift+K, Ctrl+T e F5. Ctrl+S/Z/Y nei due editor, Ctrl+F in testo e diff, F7 e Shift+F7 in diff e conflitti, Ctrl+C per gli hash nella lista. Ctrl+H è riservato alla 44.

## Prove di accettazione

- Con secondo clone provare assenza di upstream, fetch annullato, locale avanti, fast-forward e le tre scelte sulla divergenza. Verificare che nessuna seconda mutazione si inserisca durante la domanda e che la rinuncia mantenga HEAD, indice e lavoro locale.
- Se lo staging blocca l’integrazione o il rebase richiede file tracciati puliti, terminare il tentativo e offrire lo [stash selettivo](./36a_selective_stash.md). Provare stash di B, nuovo Pull che aggiorna A, poi **Pop stash**. Verificare che A resti aggiornato, che le modifiche di B tornino solo in locale con lo staging originale e che la voce di B sia rimossa. Controllare dal secondo clone che il remoto sia invariato.
- Provare rebase con modifiche tracciate anche solo staged, conflitto ripetuto e HEAD detached. Verificare comandi da tastiera disabilitati negli stessi casi dei pulsanti.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Eseguire Ctrl+T su una divergenza, rinunciare, ripetere scegliendo rebase e controllare il Log. Provare la matrice di scorciatoie nelle viste indicate.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 38 dell’indice nello stesso cambiamento.
