# 18 — Esplorazione del repository

Navigare l’intera cartella del repository e riconoscere lo stato dei file, compresi ignorati e binari.

## Requisiti da chiudere

[FILE](../to_be/05_esplora_file_e_viewer.md) `FILE-01`, `FILE-13`, `FILE-14`, `FILE-15`, `FILE-16`, `FILE-24`

## Lavoro in ordine TDD

1. Alternare Files e Commit tramite le icone sinistre. Mostrare nome e percorso della radice, gerarchia espandibile e comprimibile per intero. Includere elementi nascosti e ignorati. Escludere solo la cartella .git.
2. Attenuare gli ignorati, condividere il mapping degli stati di Commit e rileggere l’albero su aggiornamenti esterni e comandi Git. Evitare scansioni bloccanti e cicli nei collegamenti.
3. Per i binari aprire al doppio click una scheda con tipo e dimensione. Rispettare la soglia configurabile prima di caricare contenuti grandi.

## Prove di accettazione

- Creare elementi nascosti, ignorati, tracked, untracked, binari e directory annidate. Verificare che un cambio esterno e un Rollback modifichino l’albero e che i colori coincidano con Commit.

**Prova sul pacchetto estratto** — Espandere e comprimere l’albero, aprire un binario e controllarne tipo e dimensione. Alternare i pannelli mantenendo la scheda.

Applicare la [chiusura obbligatoria](./indice_roadmap.md#chiusura-obbligatoria) e aggiornare la riga 18 dell’indice nello stesso cambiamento.
