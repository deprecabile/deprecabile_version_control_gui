# 09 — Cronologia navigabile con grafo

Scorrere la storia di tutte le ref e individuare provenienza e contenuto di un commit.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-01`, `LOG-02`, `LOG-15`, `LOG-16`, `LOG-18`, `LOG-19`, `LOG-20`, `LOG-21`, `LOG-42`

## Lavoro in ordine TDD

1. Creare Log in basso con riferimenti a sinistra, lista centrale virtualizzata e dettagli a destra. Mostrare branch corrente e gruppi Local, Remote e Tags ricercabili. Alla selezione limitare la storia ai raggiungibili. Senza selezione includere tutti i gruppi.
2. Caricare pagine allo scorrimento. Disegnare grafo e raccordi tra pagine, prima riga del messaggio, etichette, autore e data. Usare TimeProvider per date relative, oggi, ieri e data con ora per le altre.
3. Mostrare messaggio completo, hash opaco, autore, email, data e branch contenenti il commit. Scartare pagine e dettagli tardivi al cambio di selezione o snapshot.

## Prove di accettazione

- Costruire una storia ramificata con merge al cambio pagina, tag isolato e ref remota locale. Verificare raggiungibilità, assenza di doppioni, cambio di giorno, repository vuoto e hash a 64 caratteri.

**Prova sul pacchetto estratto** — Scorrere più pagine, cercare un tag, selezionare un commit condiviso e confrontare grafo, etichette e dettagli con Git.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 09 dell’indice nello stesso cambiamento.
