# 22 — Rinomina ed eliminazione di branch locali

Gestire branch locali dai due punti di accesso senza eliminare accidentalmente lavoro non integrato.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-30`, `BR-31`

## Lavoro in ordine TDD

1. Condividere tra selettore e Log le azioni di rinomina e cancellazione. Validare nomi e collisioni. Dopo la rinomina aggiornare riferimenti e branch attivo.
2. Vietare l’eliminazione del corrente. Per gli altri richiedere conferma esplicita, rilevare commit non uniti altrove e segnalarli prima della decisione. Ricontrollare il riferimento prima di applicare la scelta.

## Prove di accettazione

- Provare rinomina del corrente, nome occupato, branch già unito e branch con commit esclusivo. Annullando, verificare gli hash di tutte le ref. Riprovare dopo una modifica esterna.

**Prova sul pacchetto estratto** — Rinominare dal selettore e controllare il Log. Dal Log richiedere la cancellazione di un branch di prova non integrato, leggere l’avviso e annullare.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 22 dell’indice nello stesso cambiamento.
