# 32 — Push fino al commit selezionato

Pubblicare una parte della storia del branch corrente mantenendo i commit successivi solo in locale.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-34`, `LOG-35`

## Lavoro in ordine TDD

1. Offrire **Push all up to here** solo per un commit non pubblicato del branch corrente. Spiegare l’indisponibilità negli altri casi. Rivalutare al cambio della destinazione.
2. Riutilizzare l’anteprima della tappa 26 limitata al commit incluso, senza opzione di force push. Verificare BR-37 sulla punta locale e confermare la raggiungibilità del commit scelto. Usare `<hash-selezionato>:refs/heads/<branch>`, mantenendo distinta la punta locale dall’hash da pubblicare. Lasciare intatto il branch locale.

## Prove di accettazione

- Su tre commit in uscita inviare fino al secondo. Verificare dal secondo clone la punta remota e localmente HEAD e il commit residuo. Provare ref estranea, già pubblicata, annullamento e rifiuto per divergenza.
- Aggiungere un quarto commit prima della conferma. Richiedere una nuova anteprima anche se il secondo è ancora raggiungibile. Dopo la nuova conferma inviare solo fino al secondo.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Controllare l’elenco ridotto e l’assenza di force push. Dopo l’invio aprire l’anteprima ordinaria per vedere il solo commit rimasto.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 32 dell’indice nello stesso cambiamento.
