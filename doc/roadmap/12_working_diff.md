# 12 — Confronto affiancato delle modifiche

Aprire la diff di un file del working tree e navigare fra differenze e file dello stesso elenco.

## Requisiti da chiudere

[WT](../to_be/03_working_tree_e_commit.md) `WT-05`, `WT-06`, `WT-15`, `WT-16`, `WT-17`, `WT-25`

## Lavoro in ordine TDD

1. Aprire al doppio click una scheda centrale. Ottenere da Git la differenza tra HEAD e contenuto locale includendo quanto già in staging. Gestire anche file nuovi, untracked, rinomine, cancellazioni e assenza di HEAD. Costruire i due lati dal testo prodotto da `git diff`, che applica già la conversione dei fine riga, mai confrontando direttamente blob e disco.
2. Creare un modello di confronto condiviso. Con AvalonEdit mostrare prima a sinistra e dopo a destra, origini, numeri di riga e contesto allineato, aggiunte e rimozioni evidenziate. Lasciare vuoto il lato assente. Per binari mostrare tipo e dimensione di entrambe le versioni.
3. Contare le differenze, navigarle con F7 e Shift+F7, offrire file precedente e successivo e Ctrl+F. Applicare la soglia configurabile prima del caricamento grande e annullare letture superate.

## Prove di accettazione

- Provare più blocchi, lati di lunghezze diverse, staging parziale, testo non UTF-8, binario e rifiuto della conferma. Confrontare dati e righe con output Git reale, incluso il caso di file diversi con esito di confronto previsto.
- Con `core.autocrlf=true`, LF nell’indice e CRLF su disco modificare una sola riga. Deve comparire una sola differenza. Ripetere con `eol=crlf` in `.gitattributes` e con un file solo convertito, che non deve mostrarne nessuna.

**Prova sul pacchetto estratto** — Aprire un nuovo file e uno cancellato. Percorrere blocchi e file, cercare testo e controllare allineamento e lato vuoto.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 12 dell’indice nello stesso cambiamento.
