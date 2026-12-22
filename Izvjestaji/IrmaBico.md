# Irma Bičo – Projektni zadatak, II dio

VVS 2026/2027, Grupa 5, Tim 4

**Odabrana metoda:** `ProizvodController.PokreniAlgoritamObracuna` (fajl `SmartHairSalonApp/Controllers/ProizvodController.cs`)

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

![Kontrolni graf](slike/irma_graf.png)

- Code Metrics (Visual Studio): ciklomatska kompleksnost = …, indeks održavanja = …, linije koda = …
- Poređenje ručnog izračuna i Code Metrics alata: …
- Diskusija kvaliteta koda kroz metrike: …

## 3. White box testiranje

Testovi su u `SmartHairSalonApp.Tests/Projekat2/ObracunWhiteBoxTests.cs`.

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

![Testovi prolaze](slike/irma_testovi.png)

## 4. Code tuning

Mjerenje: `dotnet run --project SmartHairSalonApp -- mjerenje irma`, Debug, … poziva, srednja vrijednost od 3 pokretanja.

| Verzija | Tehnika | Vrijeme (ms) | Memorija (KB) | CC | MI |
|---|---|---|---|---|---|
| PokreniAlgoritamObracuna (početna) | – | | | | |
| PokreniAlgoritamObracuna2 | … | | | | |
| PokreniAlgoritamObracuna3 | … | | | | |
| PokreniAlgoritamObracuna4 | … | | | | |

Za svaku tehniku: šta je promijenjeno u kodu i zašto je (ili nije) brže.

![Mjerenje](slike/irma_mjerenje.png)

McCabe i indeks održavanja prije i poslije code tuninga: …

## 5. Refaktoring

| Promjena | Stavka checkliste za refaktoring | Uticaj na metrike |
|---|---|---|
| … | … | … |

| Verzija | CC | MI | Linije koda |
|---|---|---|---|
| PokreniAlgoritamObracuna4 (prije refaktoringa) | | | |
| PokreniAlgoritamObracuna5 (poslije refaktoringa) | | | |

![Code Metrics](slike/irma_codemetrics.png)

## 6. Zaključak

…
