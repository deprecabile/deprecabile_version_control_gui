# 39 — Cherry-pick di uno o più commit

Applicare sul branch corrente i commit scelti dal Log, dal più vecchio al più recente.

## Requisiti da chiudere

[LOG](../to_be/04_git_log.md) `LOG-37`

## Lavoro in ordine TDD

1. Validare l’intera selezione e disabilitare l’azione se include merge commit. Determinare l’ordine indipendentemente dall’ordine dei click. Controllare modifiche non salvate e file a rischio sull’intera sequenza prima di iniziare.
2. Preservare i cambi locali compatibili senza stash automatico. Se Git blocca l’avvio per modifiche locali, offrire lo [stash selettivo](./36a_selective_stash.md). Impedire il salvataggio durante l’operazione e integrare ripresa, messaggio, avanzamento e annullamento delle tappe 33–36. Aggiornare Log e selezione.

## Prove di accettazione

- Selezionare in ordine inverso commit dipendenti, includere un merge non valido e provare una modifica locale incompatibile solo con l’ultimo passaggio. Verificare risultati, arresti ripetuti e ritorno allo stato iniziale dopo abort.
- Con B già in staging e commit da applicare su A, provare blocco, stash di B e nuovo tentativo. Controllare che B non entri nei commit e si possa riapplicare solo dopo completamento o abort.
- Eseguire anche gli scenari di `RemoteTests` a mano secondo le [regole di isolamento](../metodologia_tdd.md).

**Prova sul pacchetto estratto** — Applicare due commit di un altro branch e verificarne l’ordine nel Log. Ripetere su un conflitto e completare dall’editor.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 39 dell’indice nello stesso cambiamento.
