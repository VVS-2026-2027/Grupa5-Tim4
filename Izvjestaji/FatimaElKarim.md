# Fatima El Karim – Projektni zadatak, II dio

VVS 2026/2027, Grupa 5, Tim 4

**Odabrana metoda:** `TerminServis.JeSlobodan` (fajl `SmartHairSalonApp/Services/TerminServis.cs`)

## 1. Odabrana metoda i proširenje

- Zašto baš ova metoda: …
- Šta je prošireno i zašto (obrazloženje): …
- Kod metode nakon proširenja:

```csharp
// ovdje zalijepi metodu
```

## 2. McCabe metrika i kontrolni graf

- Odluke u kodu: D1 …, D2 …, …
- V(G) = broj odluka + 1 = …
- V(G) = E − N + 2 = … (E = … grana, N = … čvorova)
- Broj regija na grafu = …

![Kontrolni graf](slike/fatima_graf.png)

- Code Metrics (Visual Studio): ciklomatska kompleksnost = …, indeks održavanja = …, linije koda = …
- Poređenje ručnog izračuna i Code Metrics alata: …
- Diskusija kvaliteta koda kroz metrike: …

## 3. White box testiranje

Testovi su u `SmartHairSalonApp.Tests/Projekat2/JeSlobodanWhiteBoxTests.cs`.

| Tehnika | Testovi (slučajevi) |
|---|---|
| Obuhvat iskaza | … |
| Obuhvat odluka (grana) | … |
| Obuhvat uslova | … |
| Obuhvat odluka i uslova | … |
| Obuhvat višestrukih uslova | … |
| Obuhvat petlji | … |
| Obuhvat osnovnih (baznih) puteva | … |

Neprimjenjive tehnike ili kombinacije i zašto: …

![Testovi prolaze](slike/fatima_testovi.png)

## 4. Code tuning

Mjerenje: `dotnet run --project SmartHairSalonApp -- mjerenje fatima`, Debug, … poziva, srednja vrijednost od 3 pokretanja.

| Verzija | Tehnika | Vrijeme (ms) | Memorija (KB) | CC | MI |
|---|---|---|---|---|---|
| JeSlobodan (početna) | – | | | | |
| JeSlobodan2 | … | | | | |
| JeSlobodan3 | … | | | | |
| JeSlobodan4 | … | | | | |

Za svaku tehniku: šta je promijenjeno u kodu i zašto je (ili nije) brže.

![Mjerenje](slike/fatima_mjerenje.png)

McCabe i indeks održavanja prije i poslije code tuninga: …

## 5. Refaktoring

| Promjena | Stavka checkliste za refaktoring | Uticaj na metrike |
|---|---|---|
| … | … | … |

| Verzija | CC | MI | Linije koda |
|---|---|---|---|
| JeSlobodan4 (prije refaktoringa) | | | |
| JeSlobodan5 (poslije refaktoringa) | | | |

![Code Metrics](slike/fatima_codemetrics.png)

## 6. Zaključak

…
