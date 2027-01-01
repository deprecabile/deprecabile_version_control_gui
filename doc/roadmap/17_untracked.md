# 17 — Gestione dei file untracked

Eliminare esplicitamente file non tracciati oppure conservarli e ignorarli.

## Requisiti da chiudere

[WT](../to_be/03_working_tree_e_commit.md) `WT-23`, `WT-24`

## Lavoro in ordine TDD

1. Offrire **Delete** e **Add to .gitignore** solo per untracked. Prima di eliminare elencare i percorsi e richiedere conferma. Ricontrollare che ciascun file sia ancora non tracciato e interno alla radice.
2. Aggiungere voci puntuali al .gitignore della radice, rispettare il contenuto esistente e i caratteri speciali dei pattern. Riallineare l’elenco e spiegare errori di accesso.

## Prove di accettazione

- In una cartella temporanea confrontare annullamento e conferma, file diventato tracked e file omonimo altrove. Verificare con Git i pattern per nomi con spazi, parentesi quadre e prefisso di controllo.

**Prova sul pacchetto estratto** — Ignorare un file e aprire la diff di .gitignore. Eliminare un altro untracked e verificare che il primo sia ancora sul disco.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 17 dell’indice nello stesso cambiamento.
