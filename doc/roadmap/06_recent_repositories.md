# 06 — Repository recenti

Riaprire un progetto recente o rimuoverlo dall’elenco senza toccare la sua cartella.

## Requisiti da chiudere

[HOME](../to_be/07_schermata_iniziale_e_clone.md) `HOME-02`, `HOME-03`, `HOME-04`, `HOME-05`, `HOME-16`

## Lavoro in ordine TDD

1. Registrare ogni apertura riuscita per radice effettiva in `recent.json` accanto alle impostazioni. Riutilizzare le regole JSON e di scrittura sicura. Mostrare nome e percorso dal più recente, spostare in testa le riaperture, applicare il limite configurato.
2. Usare lo stesso flusso di apertura per la selezione in Home. Offrire rimozione esplicita, anche dopo aver segnalato una voce mancante. Aggiornare le altre Home aperte nel processo.

## Prove di accettazione

- Aprire undici radici, riaprire una sottocartella, ridurre il limite e riavviare. Verificare ordine, assenza di doppioni e contenuto invariato di settings.json durante le aperture.

**Prova sul pacchetto estratto** — Rimuovere una voce valida, verificare i file su disco e provare una voce la cui directory temporanea è stata spostata.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 06 dell’indice nello stesso cambiamento.
