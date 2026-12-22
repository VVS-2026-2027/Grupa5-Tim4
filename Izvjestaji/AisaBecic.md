# Aiša Bečić – Projektni zadatak, II dio

VVS 2026/2027, Grupa 5, Tim 4

**Odabrana metoda:** `TerminServis.Parsiraj` (fajl `SmartHairSalonApp/Services/TerminServis.cs`)

## 1. Odabrana metoda i proširenje

**Zašto baš ova metoda.** `Parsiraj` sam napisala u 1. dijelu projekta, u TDD ciklusu 3 (provjera termina rezervacije), pa je poznajem najbolje. Spec traži metodu sa V(G) najmanje 7, sa if iskazima, petljama i računanjem. Najkompleksnije metode u aplikaciji (`RezervacijaController.Edit` i `ProizvodController.OznaciSveKaoProcitane`, V(G) oko 10) nemaju ni petlje ni računanje i rade sa bazom podataka. Takve metode se ne mogu pozvati milion puta za mjerenje vremena i memorije. Zato sam izabrala metodu bez baze i proširila je, što spec dozvoljava uz obrazloženje.

**Početna metoda (iz 1. dijela)** je imala V(G) = 3: provjeravala je samo da li je tekst prazan i da li je u formatu `dd.MM.yyyy u HH:mm`. Zato je prihvatala i termin u nedjelju u 03:00.

**Šta je prošireno i zašto.** Termin sada mora biti i u radno vrijeme salona, inače metoda vraća `null`:

- nedjeljom salon ne radi,
- na državne praznike BiH (1. i 2. 1., 1. 3., 1. i 2. 5., 25. 11.) salon ne radi; praznici su u nizu `Praznici` i provjeravaju se **petljom**,
- termin počinje najranije u 08:00 i mora završiti do 20:00, jer jedan termin traje 60 minuta (**računanje** `pocetakMin = sat * 60 + minuta`),
- termin počinje na pun sat ili pola sata (**računanje** `pocetakMin % 30`).

Svih 248 testova iz 1. dijela i dalje prolazi, jer su njihovi termini bili ispravni radni dani u radno vrijeme.

Konstante koje metoda koristi:

```csharp
// Projekat 2 (prosirenje): pravila radnog vremena salona
public const int PocetakRadaMin = 8 * 60;   // salon otvara u 08:00
public const int KrajRadaMin = 20 * 60;     // salon zatvara u 20:00
public const int KorakTerminaMin = 30;      // termin pocinje na puni sat ili pola sata
public const int TrajanjeTerminaMin = 60;   // jedan termin traje 60 minuta

// Drzavni praznici u BiH kada salon ne radi: (dan, mjesec)
public static readonly (int Dan, int Mjesec)[] Praznici =
{
    (1, 1), (2, 1), (1, 3), (1, 5), (2, 5), (25, 11)
};
```

Kod metode nakon proširenja:

```csharp
public static DateTime? Parsiraj(string termin)
{
    if (string.IsNullOrWhiteSpace(termin))
    {
        return null;
    }

    bool ispravan = DateTime.TryParseExact(termin.Trim(), FormatTermina,
        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime vrijeme);
    if (!ispravan)
    {
        return null;
    }

    if (vrijeme.DayOfWeek == DayOfWeek.Sunday)
    {
        return null;
    }

    foreach (var praznik in Praznici)
    {
        if (vrijeme.Day == praznik.Dan && vrijeme.Month == praznik.Mjesec)
        {
            return null;
        }
    }

    int pocetakMin = vrijeme.Hour * 60 + vrijeme.Minute;
    if (pocetakMin < PocetakRadaMin || pocetakMin + TrajanjeTerminaMin > KrajRadaMin)
    {
        return null;
    }

    if (pocetakMin % KorakTerminaMin != 0)
    {
        return null;
    }

    return vrijeme;
}
```

## 2. McCabe metrika i kontrolni graf

Odluke u kodu (svaki jednostavni uslov je posebna odluka):

| Oznaka | Uslov u kodu |
|---|---|
| D1 | `string.IsNullOrWhiteSpace(termin)` |
| D2 | `!ispravan` |
| D3 | `vrijeme.DayOfWeek == DayOfWeek.Sunday` |
| D4 | `foreach (var praznik in Praznici)` |
| D5 | `vrijeme.Day == praznik.Dan` |
| D6 | `vrijeme.Month == praznik.Mjesec` |
| D7 | `pocetakMin < PocetakRadaMin` |
| D8 | `pocetakMin + TrajanjeTerminaMin > KrajRadaMin` |
| D9 | `pocetakMin % KorakTerminaMin != 0` |

- V(G) = broj odluka + 1 = 9 + 1 = **10**
- V(G) = E − N + 2 = 25 − 17 + 2 = **10** (E = 25 grana, N = 17 čvorova)
- Broj regija na grafu = **10**

Sva tri načina daju isti rezultat. Uslovi sa `&&` (D5, D6) i `||` (D7, D8) su na grafu rastavljeni na po dva čvora, jer je svaki jednostavni uslov posebna odluka.

![Kontrolni graf](slike/aisa_graf.png)

- Code Metrics (Visual Studio): ciklomatska kompleksnost = …, indeks održavanja = …, linije koda = …
- Poređenje ručnog izračuna i Code Metrics alata: …
- Diskusija kvaliteta koda kroz metrike: V(G) = 10 je na granici koju McCabe preporučuje kao gornju za jednu metodu. Metoda je još razumljiva, jer su sve odluke jedna ispod druge i svaka odmah vraća `null`. Ali svaka nova provjera bi je gurnula preko granice, pa bi je tada trebalo podijeliti na manje metode. …

## 3. White box testiranje

Testovi su u `SmartHairSalonApp.Tests/Projekat2/ParsirajWhiteBoxTests.cs` (14 testova). Iznad svakog testa je komentar sa tehnikom i odlukom koja se testira.

| Tehnika | Testovi (slučajevi) |
|---|---|
| Obuhvat iskaza | PrazanTekst, TekstNijeUFormatu, Nedjelja, NovaGodina, PrijeOtvaranja, NijeNaPunSatIliPola, IspravanTermin (svih 7 `return` iskaza) |
| Obuhvat odluka (grana) | sve iznad + ZavrsavaPoslijeZatvaranja (D8 tačno), PrviTerminUDan i ZadnjiTerminUDan (D7 i D8 netačno na granici) |
| Obuhvat uslova | TerminJeNull i PrazanTekst (D1); DanSePoklapaAMjesecNe i NovaGodina (D5, D6); PrijeOtvaranja i ZavrsavaPoslijeZatvaranja (D7, D8) |
| Obuhvat odluka i uslova | kombinacija gornja dva reda: svaka odluka i svaki uslov su bili i tačni i netačni |
| Obuhvat višestrukih uslova | D5 i D6: (T,T) NovaGodina, (T,F) DanSePoklapaAMjesecNe, (F,–) IspravanTermin. D7 i D8: (T,–) PrijeOtvaranja, (F,T) ZavrsavaPoslijeZatvaranja, (F,F) IspravanTermin |
| Obuhvat petlji | izlaz u 1. prolazu: NovaGodina (01.01.); izlaz u sredini: PraznikRada (01.05., 4. prolaz); izlaz u zadnjem prolazu: DanDrzavnosti (25.11., 6. prolaz); svih 6 prolaza bez izlaza: IspravanTermin |
| Obuhvat osnovnih (baznih) puteva | 10 puteva = V(G): PrazanTekst, TekstNijeUFormatu, Nedjelja, NovaGodina, DanSePoklapaAMjesecNe, DanDrzavnosti, PrijeOtvaranja, ZavrsavaPoslijeZatvaranja, NijeNaPunSatIliPola, IspravanTermin |

Neprimjenjive tehnike ili kombinacije i zašto:

- **Petlja sa 0 prolaza** nije moguća, jer niz `Praznici` uvijek ima 6 elemenata (konstantan je).
- **Kombinacije (F,T) za `&&` i (T,T) za `||`** se ne izvršavaju, jer C# koristi kratko spajanje (short-circuit): kod `&&` se drugi uslov ne računa ako je prvi netačan, a kod `||` ako je prvi tačan. Zato višestruki uslovi imaju 3, a ne 4 kombinacije.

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

Refaktoring je urađen nad najbržom verzijom, Parsiraj4, jer ona ima najveći CC (23) i najteže se čita. Rezultat je metoda `Parsiraj5` u `SmartHairSalonApp/Projekat2/ParsirajVerzije.cs`. Ponašanje je isto kao u Parsiraj4: sve verzije su provjerene na istim ulazima i vraćaju isti rezultat.

| Promjena | Stavka checkliste za refaktoring | Uticaj na metrike |
|---|---|---|
| Ručno čitanje teksta premješteno u novu metodu `ProcitajTermin(string)` | Izdvajanje metode (Extract method) – nivo metode | glavna metoda gubi 17 odluka; CC se dijeli na manje metode |
| Provjera 7 znakova (`s.Length != 18 \|\| s[2] != '.' \|\| ...`) zamijenjena obrascem `"00.00.0000 u 00:00"` i nizom pozicija u metodi `ImaIspravneSeparatore` | Zamjena složenog algoritma jednostavnijim (Substitute a simple algorithm for a complex algorithm) – nivo metode | 7 uslova postaje jedna petlja; CC te provjere pada sa 7 na 4 |
| Uslovi za datum i vrijeme premješteni u `JeIspravanDatum` i `JeIspravnoVrijeme` | Složen logički uslov u bool metodu sa jasnim imenom – nivo naredbe | uslov od 9 dijelova postaje dva poziva sa jasnim imenima |
| Nedjelja i praznik premješteni u `JeRadniDan`, a provjere sata u `JeURadnomVremenu` | Složen logički uslov u bool metodu sa jasnim imenom – nivo naredbe | tri odvojena `if` bloka postaju jedan uslov u Parsiraj5 |
| Brojevi 18, 2, 5, 10, 11, 12, 15 (pozicije), 0, 3, 6, 13, 16 i 60 zamijenjeni konstantama (`ObrazacTermina`, `PozicijeSeparatora`, `PozicijaDana`…, `MinutaUSatu`) | Magični broj u imenovanu konstantu – nivo podataka | ne mijenja CC, ali povećava čitljivost; brojevi više nisu „rasuti” po kodu |

Ciklomatska kompleksnost (ručno izbrojano):

| Metoda | CC |
|---|---|
| Parsiraj4 (prije refaktoringa) | 23 |
| **Parsiraj5 (poslije refaktoringa)** | **4** |
| ProcitajTermin | 5 |
| ImaIspravneSeparatore | 4 |
| JeIspravanDatum | 5 |
| JeIspravnoVrijeme | 4 |
| JeRadniDan | 2 |
| JeURadnomVremenu | 3 |
| Broj (pomoćna, ista kao u Parsiraj4) | 4 |

Glavna metoda ima CC 4 umjesto 23, a nijedna nova metoda nema CC veći od 5. Ukupan broj odluka nije manji (logika je ista), ali je raspoređen u male metode koje se mogu čitati i testirati posebno. Svaka mala metoda ima ime koje kaže šta provjerava, pa komentari skoro nisu potrebni.

Code Metrics (Visual Studio):

| Verzija | CC | MI | Linije koda |
|---|---|---|---|
| Parsiraj4 (prije refaktoringa) | | | |
| Parsiraj5 (poslije refaktoringa) | | | |

![Code Metrics](slike/aisa_codemetrics.png)

Vrijeme izvršavanja poslije refaktoringa (1.000.000 poziva, srednja vrijednost od 3 pokretanja):

| Verzija | 1. (ms) | 2. (ms) | 3. (ms) | Srednja (ms) | Memorija (KB) |
|---|---|---|---|---|---|
| Parsiraj4 | 105 | 93 | 93 | 93 | 0 |
| Parsiraj5 | 175 | 132 | 132 | 132 | 0 |

Parsiraj5 je oko 40% sporija od Parsiraj4, jer umjesto jedne metode poziva nekoliko malih (u Debug režimu se pozivi ne „ugrađuju” automatski). I dalje je oko 1,9 puta brža od početne verzije (246 ms). To je namjerna razmjena: malo brzine za mnogo bolju čitljivost i lakše održavanje.

## 6. Zaključak

Metoda `TerminServis.Parsiraj` je proširena pravilima radnog vremena salona i dobila V(G) = 10. Kontrolni graf i dvije formule (E − N + 2 i broj odluka + 1) daju isti rezultat. Sa 14 white box testova pokrivene su sve primjenjive tehnike, od obuhvata iskaza do baznih puteva. Neke kombinacije uslova i petlja sa 0 prolaza nisu izvodljive, zbog kratkog spajanja u C# i stalnog niza praznika.

Code tuning je dao najveće ubrzanje kad je zamijenjena skupa sistemska rutina (`TryParseExact`): Parsiraj4 je 2,6 puta brža od početne verzije. Ali CC je porastao na 23. Refaktoringom (Parsiraj5) glavna metoda je spuštena na CC 4, a nijedna pomoćna metoda nema CC veći od 5, uz mali gubitak brzine. Brzina i čitljivost se često „vuku” u suprotnim smjerovima. Zato se prvo mjeri, pa se optimizuje samo ono što stvarno troši vrijeme, a onda se kod refaktoringom vrati u čitljiv oblik.
