# Design pattern e principi di implementazione

Questo documento definisce le regole obbligatorie per il codice di **Deprecabile Version Control GUI**. Ogni modifica va valutata rispetto a questi criteri. La struttura degli strati è descritta in [architettura.md](./architettura.md).

---

## 1. Composition over Inheritance

Il comportamento si riusa componendo piccoli oggetti, non estendendo classi base.

- Le classi sono `sealed` per impostazione predefinita.
- L'ereditarietà è ammessa solo per i tipi imposti da WPF (`Window`, `UserControl`) e per una classe base minima che implementa `INotifyPropertyChanged`.
- Niente classi base con logica condivisa, come `BaseService` o `BaseGitCommand`: la logica comune diventa un collaboratore.
- Le varianti di un comportamento, come le viste per testo e Markdown, sono implementazioni diverse di uno stesso contratto.
- Un'interfaccia si introduce quando esistono più implementazioni o quando separa il codice dal mondo esterno. Una classe interna con una sola implementazione non ne ha bisogno.

---

## 2. Single Source of Truth (SSOT)

Ogni dato e ogni regola hanno un solo proprietario.

| Informazione | Proprietario |
|---|---|
| Dati Git | repository su disco |
| Proiezione in memoria dei dati Git | stato della `RepositorySession` |
| Selezione, filtri, pannelli aperti | ViewModel della vista |
| Testo non ancora salvato | modello di modifica nella libreria |
| Preferenze utente | componente di configurazione |
| Comportamento atteso | `doc/to_be/` |

- I ViewModel leggono lo stato della sessione e non ne conservano copie modificabili.
- I valori derivabili si calcolano, non si memorizzano accanto ai dati da cui dipendono.
- Se una vista ha bisogno della selezione di un'altra, la riceve dal ViewModel proprietario.
- Formati di comando, regole di validazione e mapping degli stati Git sono definiti in un solo punto.

---

## 3. Visibilità minima

Ogni tipo e membro ha la visibilità più ristretta possibile.

- Si parte da `private`; i tipi della libreria sono `internal` finché l'app WPF non ne ha bisogno.
- Sono `public` solo i ViewModel, i modelli che espongono, i contratti implementati dall'app e la factory di composizione.
- `internal` protegge il confine tra libreria e app, **non quello tra gli strati** interni alla libreria, che è affidato al test di architettura.
- I progetti di test accedono ai tipi `internal` tramite `InternalsVisibleTo`. Un membro `private` non si espone per poterlo testare: se merita test propri, va estratto in un componente.
- Lo stato mutabile non si espone: si restituiscono `record` e collezioni in sola lettura.

---

## 4. Single Responsibility Principle (SRP)

Ogni classe ha una sola ragione per cambiare. Nel percorso di un'operazione Git le responsabilità sono separate:

1. costruzione degli argomenti;
2. esecuzione del processo;
3. parsing dell'output;
4. orchestrazione del caso d'uso;
5. logica di presentazione (ViewModel);
6. rendering (View).

- Un metodo che recupera, trasforma e aggiorna la UI va diviso.
- Il nome di una classe ne dichiara il perimetro: niente `GitHelper`, `Utils` o `Manager`.

---

## 5. MVVM

- Classe base osservabile e comandi sincroni e asincroni sono scritti nel progetto, senza librerie MVVM.
- Un ViewModel non conosce la propria View. Dialog, clipboard e thread UI passano da contratti.
- Un comando asincrono segnala quando è in esecuzione e non può essere avviato due volte insieme.
- Il code-behind è ammesso solo per aspetti grafici, come focus e scorrimento.

---

## 6. Dependency Injection

- Le dipendenze si ricevono dal costruttore e sono tutte obbligatorie.
- Gli oggetti si creano nella sola `Composition`, senza container.
- Sono vietati service locator, singleton statici e stato statico mutabile.
- L'ora corrente si ottiene da `TimeProvider`, mai da `DateTime.Now`.

---

## 7. Esiti ed eccezioni

| Situazione | Come si rappresenta |
|---|---|
| Fallimento previsto: `git` termina con errore, conflitto, remoto irraggiungibile | valore di ritorno tipizzato |
| Input dell'utente non valido | valore di ritorno tipizzato |
| Operazione annullata | `OperationCanceledException` |
| Errore di programmazione o condizione impossibile | eccezione |

- Le eccezioni del sistema operativo si convertono in esiti dentro `Infrastructure`, e solo quando il chiamante può gestirle.
- Un blocco `catch` generico è ammesso solo nel gestore globale dell'app.
- Un errore non si ignora mai in silenzio.

---

## 8. Codice asincrono

- Tutto l'I/O è asincrono e accetta un `CancellationToken`, che va propagato fino in fondo.
- Sono vietati `.Result`, `.Wait()` e `async void`, con la sola eccezione dei gestori di eventi WPF.
- Lo stato osservabile si aggiorna solo sul thread UI, tramite `IUiDispatcher`.

---

## 9. Lingua

- **Codice in inglese**: nomi di tipi, membri, variabili, file, namespace e test.
- **Commenti**: possono essere in italiano.
- **Testi dell'interfaccia**: solo in inglese, scritti direttamente nelle View e nei ViewModel. Non si introducono file di risorse né altri meccanismi di traduzione (i18n).

---

## 10. Colori e tema

- Tutti i colori sono definiti in **un solo file** di risorse dell'app WPF. Nessun altro file, XAML o C#, contiene valori di colore, comprese le parti disegnate con AvalonEdit e la vista Markdown.
- Il nome di un colore ne descrive **la funzione, non l'aspetto**.

| Corretto | Sbagliato |
|---|---|
| `ButtonConfirmBackground` | `ButtonGreen` |
| `DiffLineAddedBackground` | `LightGreen` |
| `TextSecondary` | `Gray400` |

- Due funzioni diverse hanno due nomi, anche se oggi il colore è lo stesso: potranno cambiare separatamente.

---

## 11. Dipendenze esterne

Nel codice di produzione sono ammesse solo:

| Libreria | Uso | Dove |
|---|---|---|
| Markdig | parsing del Markdown | libreria |
| AvalonEdit | editor di testo, diff, editor dei conflitti | app WPF |

Una nuova dipendenza è ammessa solo se riscrivere la funzionalità sarebbe irragionevole, se la licenza è compatibile con la GPLv3 e se il progetto è mantenuto. Va aggiunta a questa tabella nella stessa modifica che la introduce.
