# 13 — Diff dei file dei commit selezionati

Dal Log confrontare lo stato di un file prima e dopo i commit selezionati senza toccare i file locali.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-04`, `LOG-28`

## Lavoro in ordine TDD

1. Collegare il doppio click sull’albero dei dettagli alla diff centrale sopra Log. Per ogni file dell’unione di LOG-26 individuare nella storia il primo e l’ultimo commit selezionato che lo modificano. Usare la selezione del ViewModel del Log senza dipendere dall’ordine dei click.
2. Confrontare direttamente il primo genitore del primo commit con l’ultimo commit, anche se fra loro ci sono commit non selezionati. Risolvere i percorsi ai due estremi anche per le rinomine. Per la radice mostrare il lato sinistro vuoto. Prima del confronto verificare con Git che i commit selezionati che modificano il file siano tutti in un’unica linea di discendenza. Se si trovano su rami paralleli non aprire la diff combinata di quel file e spiegarne il motivo.
3. Riutilizzare la diff della tappa 12 con hash delle due versioni, navigazione nell’elenco storico, binari e limite dimensionale. Se le modifiche si annullano, mantenere il file nell’unione e mostrare zero differenze.

## Prove di accettazione

- Con GitTests confrontare radice, modifica, rinomina e cancellazione con working tree diverso dal commit. Controllare che la diff mostri solo versioni storiche e non alteri indice o file.
- Nella storia lineare `P → A → B → C` modificare lo stesso file a ogni passo. Selezionare B e A in entrambi gli ordini e verificare il confronto P → B. Selezionare solo A e C e verificare P → C, compresi gli effetti di B. Selezionare solo B e verificare A → B.
- Da `P` far partire due rami, `P → A` e `P → B`, che modificano lo stesso file, e unirli. Selezionando A e B la diff combinata del file non è disponibile e il motivo è visibile. Un altro file, modificato solo da A, deve restare apribile. Selezionando A e il merge il confronto è disponibile.
- Provare due modifiche inverse e un merge con genitori diversi. Controllare rispettivamente il risultato vuoto e l’hash del primo genitore a sinistra.

**Prova sul pacchetto estratto** — Selezionare due commit che modificano lo stesso file. Aprire la sua unica voce, verificare gli hash prima del primo e dopo il secondo e cambiare file senza perdere la selezione.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 13 dell’indice nello stesso cambiamento.
