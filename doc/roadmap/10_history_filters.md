# 10 — Filtri combinabili del Log

Trovare un commit anche fuori dalle pagine già caricate e tornare alla cronologia completa.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-23`, `LOG-24`

## Lavoro in ordine TDD

1. Aggiungere sopra la lista ricerca per testo o hash e filtri Branch, User, Date e Paths. Comporli con il riferimento selezionato e offrire azzeramento completo.
2. Per testo abilitare regex e distinzione maiuscole. Invalidare le pagine precedenti a ogni modifica, annullare la lettura sostituita e spiegare espressioni errate senza perdere i controlli.

## Prove di accettazione

- Incrociare autore, data, percorso con spazi e branch su commit vecchi. Provare prefisso di hash, maiuscole, regex invalida, nessun risultato e ripristino mentre è in corso una lettura.

**Prova sul pacchetto estratto** — Raggiungere un commit oltre la prima pagina usando più filtri. Azzerarli e verificare che la lista torni a comprendere tutte le ref.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 10 dell’indice nello stesso cambiamento.
