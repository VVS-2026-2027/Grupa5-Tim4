# Aiša Bečić – Projektni zadatak, II dio

VVS 2026/2027, Grupa 5, Tim 4

**Odabrana metoda:** `TerminServis.Parsiraj` (fajl `SmartHairSalonApp/Services/TerminServis.cs`)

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

![Kontrolni graf](slike/aisa_graf.png)

- Code Metrics (Visual Studio): ciklomatska kompleksnost = …, indeks održavanja = …, linije koda = …
- Poređenje ručnog izračuna i Code Metrics alata: …
- Diskusija kvaliteta koda kroz metrike: …

## 3. White box testiranje

Testovi su u `SmartHairSalonApp.Tests/Projekat2/ParsirajWhiteBoxTests.cs`.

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

![Testovi prolaze](slike/aisa_testovi.png)

## 4. Code tuning
Mjerenje: `dotnet run --project SmartHairSalonApp -- mjerenje aisa`, Debug, 1.000.000 poziva, srednja vrijednost od 3 pokretanja.

| Verzija | Tehnika | Vrijeme (ms) | Memorija (KB) | CC | MI |
|---|---|---|---|---|---|
| Parsiraj (početna) | – | 246 | 0 | 10 | |
| Parsiraj2 | Manje posla u petlji (Minimizing the work inside loops) | 217 | 0 | 10 | |
| Parsiraj3 | Tabela umjesto petlje (Substitute table lookups) | 160 | 0 | 8 | |
| Parsiraj4 | Oprez sa sistemskim rutinama (Be wary of system routines) | 93 | 0 | 23 | |

Pojedinačna mjerenja (ms):

| Verzija | 1. | 2. | 3. |
|---|---|---|---|
| Parsiraj (početna) | 271 | 246 | 246 |
| Parsiraj2 | 373 | 217 | 212 |
| Parsiraj3 | 207 | 160 | 155 |
| Parsiraj4 | 93 | 119 | 93 |

U prvom pokretanju Parsiraj2 je odstupio (373 ms), vjerovatno zato što je računar u tom trenutku radio nešto drugo. Zato se uzima srednja vrijednost, a ne jedno mjerenje.

**Parsiraj2 – manje posla u petlji.** `vrijeme.Day` i `vrijeme.Month` se računaju jednom, prije petlje, umjesto u svakom od 6 prolaza. Svaki poziv `Day` ili `Month` iznova računa datum iz broja tickova. U petlji se prvo poredi mjesec, jer se rjeđe poklapa, pa se drugi uslov rjeđe računa. Ubrzanje je oko 12%.

**Parsiraj3 – tabela umjesto petlje.** Praznici su unaprijed spremljeni u `HashSet<int>` kao broj mjesec·100 + dan (npr. 25.11. je 1125). Umjesto petlje kroz 6 praznika ide jedna provjera `Contains`. Ubrzanje je oko 26% u odnosu na Parsiraj2. Petlja i uslov `&&` nestaju, pa CC pada sa 10 na 8.

**Parsiraj4 – oprez sa sistemskim rutinama.** `DateTime.TryParseExact` je opšta metoda koja podržava mnogo formata i kultura, pa je spora. Naš format je uvijek isti (`dd.MM.yyyy u HH:mm`, 18 znakova), pa se termin čita ručno: provjeravaju se znakovi na fiksnim pozicijama i čitaju cifre. Ovo je najveće ubrzanje, oko 42% u odnosu na Parsiraj3, a ukupno 2,6 puta brže od početne verzije.

Memorija je u svim verzijama 0 KB, jer metoda ne pravi nove objekte na heapu: `DateTime` i `DateTime?` su strukture. Ni `Trim()` ne pravi novi string kad tekst nema razmaka.

![Mjerenje](slike/aisa_mjerenje.png)

**McCabe i indeks održavanja prije i poslije code tuninga.** Parsiraj2 ima isti CC kao početna (10), jer je promijenjeno samo mjesto računanja, ne broj odluka. Parsiraj3 ima CC 8, jer su petlja i jedan `&&` zamijenjeni jednom provjerom. Parsiraj4 je najbrža, ali ima CC 23, jer ručno čitanje ima mnogo uslova (dužina, separatori, opsezi cifara). To pokazuje da code tuning često ubrzava kod, ali ga čini težim za čitanje i održavanje. Zato slijedi refaktoring (Parsiraj5). Indeks održavanja (MI) iz Code Metrics: …

## 5. Refaktoring

| Promjena | Stavka checkliste za refaktoring | Uticaj na metrike |
|---|---|---|
| … | … | … |

| Verzija | CC | MI | Linije koda |
|---|---|---|---|
| Parsiraj4 (prije refaktoringa) | | | |
| Parsiraj5 (poslije refaktoringa) | | | |

![Code Metrics](slike/aisa_codemetrics.png)

## 6. Zaključak

…
