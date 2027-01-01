# 28 — Riconoscimento e annullamento delle operazioni sospese

Riaprire un repository in conflitto, capire quale operazione è ferma e poterla annullare.

## Requisiti da chiudere

[CONF](../to_be/06_conflitti.md) `CONF-01`, `CONF-03`, `CONF-17`

## Lavoro in ordine TDD

1. Ricavare dal disco merge, rebase, cherry-pick o revert, avanzamento e file non risolti. Rileggere anche su apertura, Refresh e dopo errori. Preparare gli stati con Git esterno in repository di prova.
2. Limitare le mutazioni a risoluzione, completamento e annullamento. Applicare la regola a pulsanti, menu e scorciatoie. Mantenere consultabili le viste. L’editor di testo continua a modificare e salvare i file non in conflitto. Quelli in conflitto vi si aprono in sola lettura, in attesa dell’editor dedicato della tappa 29.
3. Chiedere conferma e annullare l’intera operazione con il comando appropriato. Riallineare e verificare lo stato precedente, senza confondere abort con interruzione di un comando locale in esecuzione.

## Prove di accettazione

- Per ciascun tipo preparare un conflitto, riaprire, verificare comandi inibiti, rifiutare la conferma e poi accettare. Controllare HEAD, indice, file e assenza di operazione pendente. Se abort fallisce mantenere le protezioni.
- Con un merge sospeso modificare e salvare un file non in conflitto. Il salvataggio riesce, l’operazione resta sospesa e un file in conflitto non è modificabile.
- Durante un rebase sospeso HEAD è detached. Verificare che l’annullamento resti disponibile.

**Prova sul pacchetto estratto** — Aprire una copia temporanea già in conflitto. Controllare elenco, comandi bloccati e ritorno allo stato iniziale dopo conferma.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 28 dell’indice nello stesso cambiamento.
