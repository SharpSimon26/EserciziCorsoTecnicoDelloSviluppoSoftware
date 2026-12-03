# MiniShop - Design Pattern essenziali in C#

Un'applicazione console didattica, completamente simulata, che illustra:

- Strategy: calcolo dei costi di spedizione
- Factory Method: generazione di ricevute di formati diversi
- Adapter: utilizzo di un POS legacy che lavora in centesimi
- Decorator: aggiunta di logging alle notifiche
- Observer: evento emesso dopo il completamento dell'ordine

## Requisiti

SDK .NET 10 (LTS). Non servono database, pacchetti NuGet, chiavi API o internet.

## Avvio

```bash
cd MiniShop
dotnet run
```

Scegli `standard` oppure `express`, e poi `testo` oppure `html`.
La demo usa un ordine simulato da 45 EUR: standard costa 5 EUR,
express costa 10 EUR.

## Esercizi per gli studenti

1. Strategy: aggiungi `PickupShipping` che restituisce sempre 0 EUR.
2. Factory Method: aggiungi `CompactReceipt` e `CompactReceiptCreator`.
3. Adapter: rimuovi temporaneamente il controllo in `Pay`, poi ripristinalo e verifica i casi `Pay(-1m)` e `Pay(2.345m)`.
4. Decorator: aggiungi `PrefixNotifier`, che antepone `[MiniShop] ` al messaggio.
5. Observer: commenta la seconda sottoscrizione all'evento e osserva cosa cambia.

La guida Word del docente contiene spiegazioni e soluzioni di riferimento.

## Note di correttezza

`LegacyPos`, `EmailNotifier` e `HtmlReceipt` sono semplificazioni didattiche.
In particolare, non elaborano pagamenti, non inviano email e non garantiscono
sanitizzazione HTML. Il caso non è destinato alla produzione.

## Fonti

- https://refactoring.guru/design-patterns
- https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/
- https://learn.microsoft.com/en-us/dotnet/core/tutorials/with-visual-studio-code
