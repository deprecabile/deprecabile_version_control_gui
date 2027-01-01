# 21 — Selettore e cambio di branch

Passare a un branch locale, creare un branch dal corrente o iniziare a seguire un branch remoto già noto.

## Requisiti da chiudere

[BR](../to_be/02_branch_e_remotes.md) `BR-02`, `BR-03`, `BR-26`, `BR-27`, `BR-28`, `BR-29`

## Lavoro in ordine TDD

1. Aprire il selettore dall’indicatore superiore. Mostrare gruppi Local e Remote e filtro immediato. Riutilizzare le azioni nel menu dei branch del Log a partire da questa tappa.
2. Passare al locale scelto. Per un remoto senza controparte creare il locale collegato e passarvi. Consentire creazione con passaggio dal branch corrente o, in HEAD detached, dal commit corrente. Validare nome e collisioni senza contattare la rete.
3. Prima di cambiare i file gestire i buffer aperti, poi rileggere il disco. Mantenere modifiche estranee, elencare quelle che impediscono lo switch e lasciare intatti branch, indice e lavoro se bloccato. Niente stash automatico. Riutilizzare questa protezione in ogni azione successiva.

## Prove di accettazione

- Creare ref di tracking locali in GitTests. Provare switch, creazione da HEAD detached, upstream, creazione, nome invalido, modifiche compatibili e sovrapposte, rifiuto di scartare il buffer e configurazione Git avversa. Controllare anche il reflog degli stash se presente.

**Prova sul pacchetto estratto** — Filtrare, cambiare branch e crearne uno. Controllare indicatore, Log, Files e buffer aperto. Ripetere con una modifica incompatibile.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 21 dell’indice nello stesso cambiamento.
