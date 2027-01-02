# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Client Git desktop per Windows (.NET, WPF) che delega ogni operazione all'eseguibile `git` nel `PATH`.

Le regole del progetto stanno in `doc/` e sono vincolanti. Questo file dice solo dove trovarle: se una regola cambia, si aggiorna il documento proprietario, non questo file.

## Dove guardare

| Quando | Leggere |
|---|---|
| Inizio di ogni sessione di sviluppo: stato, prossima tappa, regole di lavoro | [doc/roadmap/indice_roadmap.md](doc/roadmap/indice_roadmap.md), poi la scheda della tappa |
| Chiudere una tappa | [Chiusura obbligatoria](doc/roadmap/indice_roadmap.md#chiusura-obbligatoria) |
| Capire o cambiare un comportamento visibile all'utente | [doc/to_be/README.md](doc/to_be/README.md): regole di manutenzione e indice delle specifiche |
| Scrivere qualsiasi codice | [doc/design_patterns.md](doc/design_patterns.md): visibilità, MVVM, esiti ed eccezioni, async, lingua, colori, dipendenze ammesse |
| Scegliere dove mettere un tipo, dipendenze tra strati | [doc/architettura.md](doc/architettura.md) §2 |
| Aggiungere o modificare un comando `git` | [doc/architettura.md](doc/architettura.md) §3 e la [tabella delle opzioni forzate](doc/roadmap/03_git_startup.md#opzioni-forzate), unico elenco |
| Stato del repository, concorrenza, singole operazioni (push, commit, squash, stash…) | [doc/architettura.md](doc/architettura.md) §4–5 |
| Salvataggio dei file, editor, conflitti | [doc/architettura.md](doc/architettura.md) §6 |
| Errori e file di configurazione dell'app | [doc/architettura.md](doc/architettura.md) §7–8 |
| Scrivere test: ciclo TDD, scelta della suite, `[Requirement]`, nomi e fake | [doc/metodologia_tdd.md](doc/metodologia_tdd.md) |
| CI, protezione di `main`, PR, pubblicazione di una release | [doc/architettura.md](doc/architettura.md) §9 |

I documenti descrivono il **target**: molti tipi e cartelle che nominano non esistono ancora. Che cosa è già realizzato lo dice la colonna Stato dell'indice della roadmap.

## Comandi

Serve esattamente l'SDK .NET indicato in `global.json`. I test usano Microsoft.Testing.Platform, quindi il progetto si passa con `--project`.

```powershell
dotnet build Deprecabile.GitGui.slnx
dotnet run --project src/Deprecabile.GitGui.App

dotnet test --project test/Deprecabile.GitGui.Tests        # veloce, senza git: a ogni ciclo TDD
dotnet test --project test/Deprecabile.GitGui.GitTests     # con git reale

# Un solo test, una classe, un requisito
dotnet test --project test/Deprecabile.GitGui.Tests --filter "Name=FindUsage_CommentedAttribute_IsIgnored"
dotnet test --project test/Deprecabile.GitGui.Tests --filter "FullyQualifiedName~StartupOptionsTests"
dotnet test --project test/Deprecabile.GitGui.Tests --filter "TestCategory=UI-05"

.\build_release.ps1 --testOnly      # Release: compila tutto, RemoteTests compresi, ed esegue Tests
.\build_release.ps1 --gitTestOnly   # Release: esegue GitTests
.\build_release.ps1                 # entrambe le suite, poi pacchetto verificato in release\ e artifacts\
.\measure_release.ps1               # avvio e memoria del pacchetto
.\check_checkout.ps1                # fallisce se il checkout non è pulito
```

Non c'è un linter separato: ogni avviso del compilatore è un errore (`Directory.Build.props`).

`test/Deprecabile.GitGui.RemoteTests` **scrive sul remoto GitHub di questo repository**: non lanciarlo se l'utente non lo chiede. È fuori dalla solution, quindi `dotnet build` e `dotnet test` dalla radice non lo toccano.

## Struttura in breve

- `src/Deprecabile.GitGui`: libreria senza WPF, con tutta la logica e i ViewModel. L'assembly si chiama `Deprecabile.GitGui.Core`.
- `src/Deprecabile.GitGui.App`: guscio WPF senza logica. Riceve gli oggetti da `ViewModelFactory`, in `Composition`.
- `test/Deprecabile.GitGui.Tests/Rules`: controlli sui sorgenti, che fanno fallire la suite se si violano le dipendenze tra strati, se compare un colore fuori da `Theme/Theme.xaml` o se un test cita un ID di requisito inesistente.

## Da sapere

- Gli script `.ps1` devono funzionare anche in Windows PowerShell 5.1 e contengono accenti: vanno salvati in UTF-8 **con BOM**.
- Messaggi di commit, PR e documentazione sono in italiano.
