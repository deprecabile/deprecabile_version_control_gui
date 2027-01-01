# Documentazione `to_be` — Deprecabile Version Control GUI

## Scopo di questa cartella

Questa cartella contiene la specifica funzionale dello **stato target** (*to-be*) di **Deprecabile Version Control GUI**: descrive come deve comportarsi l'applicativo finito.

### Regole di manutenzione
- **Solo il target attuale**: i documenti qui presenti riflettono esclusivamente il comportamento desiderato al momento corrente.
- **Nessuno storico nei documenti**: quando una decisione cambia, il documento viene aggiornato direttamente al nuovo target senza conservare sezioni di changelog o descrizioni di comportamenti deprecati (la storia delle modifiche è demandata a Git).
- **ID stabili**: ogni requisito verificabile inizia con un ID in grassetto (es. **LOG-04**), che non viene mai rinumerato né riutilizzato. I principi generali non hanno ID. Eventuali aspetti ancora da decidere si elencano in una sezione "Punti da dettagliare", senza ID, finché non diventano requisiti.
- **Esclusioni esplicite**: ciò che si è deciso di non realizzare è elencato nella sezione "Fuori dal perimetro" del documento interessato.
- **Base per il TDD**: i test della suite vengono derivati direttamente da queste specifiche (vedi [../metodologia_tdd.md](../metodologia_tdd.md)).

---

## Visione in breve

**Deprecabile Version Control GUI** è un client Git desktop per **Windows** sviluppato in **WPF**, distribuito in formato **portable**.

Nasce per sostituire l'uso di IntelliJ IDEA quando quest'ultimo viene aperto solo per le operazioni Git, offrendo:
- **Leggerezza e avvio rapido**, con consumo di memoria contenuto.
- **Git CLI sotto il cofano**: delega le operazioni a `git` cercandolo nel `PATH` di sistema.
- **UX ispirata a IntelliJ IDEA** per le operazioni Git quotidiane (branch, pull, push, merge, commit, log, diff, squash, ispezione commit, copia rapida hash).
- **Esplorazione del repository**: albero dei file nel pannello di sinistra, editor per i file di testo e vista non modificabile del Markdown renderizzato.

---

## Indice dei documenti `to_be`

1. [01_ui_e_navigazione.md](./01_ui_e_navigazione.md) — Impostazione generale della UI, aree applicative e navigazione.
2. [02_branch_e_remotes.md](./02_branch_e_remotes.md) — Gestione branch, switch, pull, push e merge.
3. [03_working_tree_e_commit.md](./03_working_tree_e_commit.md) — Stato file nel working tree, diff e creazione commit.
4. [04_git_log.md](./04_git_log.md) — Cronologia commit, file coinvolti, copia rapida hash e squash dei commit selezionati.
5. [05_esplora_file_e_viewer.md](./05_esplora_file_e_viewer.md) — Esplora risorse del repository, editor di testo, viewer Markdown e ricerca in tutti i file.
6. [06_conflitti.md](./06_conflitti.md) — Risoluzione dei conflitti di merge, rebase, cherry-pick e revert con editor a tre pannelli.
7. [07_schermata_iniziale_e_clone.md](./07_schermata_iniziale_e_clone.md) — Schermata iniziale, repository recenti, apertura e clone.

---

## Documentazione tecnica di riferimento (`doc/`)

- [architettura.md](../architettura.md) — Architettura dell'applicazione, stratificazione e integrazione con `git` CLI.
- [design_patterns.md](../design_patterns.md) — Principi e pattern obbligatori (Composition over Inheritance, SSOT, Visibilità minima, SRP).
- [metodologia_tdd.md](../metodologia_tdd.md) — Processo TDD guidato da `doc/to_be/`.
