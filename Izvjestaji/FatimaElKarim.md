# Fatima El Karim – Projektni zadatak, II dio

VVS 2026/2027, Grupa 5, Tim 4, broj indeksa 19525

**Odabrana metoda:** `TerminServis.JeSlobodan` (fajl `SmartHairSalonApp/Services/TerminServis.cs`)

## 1. Odabrana metoda i proširenje

**Razlog izbora.** Metodu `JeSlobodan` sam napravila kroz TDD ciklus 4 u 1. dijelu projekta. Ona odgovara na pitanje da li je frizer za neku uslugu slobodan u traženom terminu. Spec traži V(G) od najmanje 7, uz if iskaze, petlju i računanje. Metoda ne zavisi od baze podataka: prima listu rezervacija i vraća `true` ili `false`. Zato je mogu pozvati 100.000 puta zaredom i izmjeriti vrijeme i memoriju, što s metodama kontrolera nije moguće.

**Kakva je bila prije.** U 1. dijelu metoda je imala V(G) = 3. Sadržavala je jedan LINQ poziv `Any`, koji traži rezervaciju za istu uslugu u **potpuno isto vrijeme**. Takva provjera ima propust: ako je neko rezervisao 14:00, termin u 14:30 se smatrao slobodnim, iako tretman traje sat vremena i dva klijenta bi se preklopila.

**Šta sam dodala:**

- `Any` sam zamijenila **petljom** `foreach`, koja prolazi kroz sve rezervacije,
- termin se smatra zauzetim kad je razlika između dva termina manja od 60 minuta (**računanje** `Math.Abs((zauzet - termin).TotalMinutes)`), a ne samo kad su termini jednaki,
- rezervacija se uzima u obzir samo ako je za istu uslugu i ima status „U obradi” ili „Potvrđena” (odbijena ne zauzima termin),
- `null` lista, `null` rezervacija i rezervacija čiji tekst termina nije ispravan (`Parsiraj` vrati `null`) se preskaču, umjesto da bace izuzetak.

Testovi iz 1. dijela i dalje prolaze. Tamo su se termini ili poklapali tačno, ili su bili udaljeni više od sat vremena.

Proširena metoda (oznake D1–D8 su odluke iz poglavlja 2):

```csharp
public static bool JeSlobodan(List<Rezervacija> rezervacije, int uslugaId, DateTime termin)
{
    if (rezervacije == null || rezervacije.Count == 0)               // D1, D2
    {
        return true;
    }

    foreach (var r in rezervacije)                                     // D3
    {
        if (r == null || r.UslugaId != uslugaId)                       // D4, D5
        {
            continue;
        }

        if (!ZauzimaTermin(r.StatusRezervacije))                       // D6
        {
            continue;
        }

        DateTime? zauzet = Parsiraj(r.ZeljeniTermin);
        if (zauzet == null)                                            // D7
        {
            continue;
        }

        double razlikaMin = Math.Abs((zauzet.Value - termin).TotalMinutes);
        if (razlikaMin < TrajanjeTerminaMin)                           // D8
        {
            return false;
        }
    }

    return true;
}

public static bool ZauzimaTermin(StatusRezervacije status) =>
    status == StatusRezervacije.UObradi || status == StatusRezervacije.Potvrdjena;
```

## 2. McCabe metrika i kontrolni graf

Početno stanje koda: commit `12ec9d4`.

| Odluka | Uslov |
|---|---|
| D1 | `rezervacije == null` |
| D2 | `rezervacije.Count == 0` |
| D3 | `foreach` – ima li još rezervacija |
| D4 | `r == null` |
| D5 | `r.UslugaId != uslugaId` |
| D6 | `!ZauzimaTermin(r.StatusRezervacije)` |
| D7 | `zauzet == null` |
| D8 | `razlikaMin < TrajanjeTerminaMin` |

Izračun na tri načina:

- broj odluka + 1: 8 + 1 = **9**
- E − N + 2: graf ima 20 grana i 13 čvorova, pa je 20 − 13 + 2 = **9**
- broj regija: 8 zatvorenih + 1 vanjska = **9**

Rezultat je isti sva tri puta. Operator `||` u `ZauzimaTermin` nisam ubrojala, jer se taj uslov nalazi u posebnoj metodi, koja ima svoj CC (2).

Čvorovi grafa: 1 početak, 2 D1, 3 D2, 4 `return true`, 5 D3 (`foreach`), 6 D4, 7 D5, 8 D6, 9 `Parsiraj` i D7, 10 `razlikaMin` i D8, 11 `return false`, 12 `return true` nakon petlje, 13 kraj.

![Kontrolni graf](slike/fatima_graf.png)

Osnovni (bazni) putevi:

| Put | Čvorovi | Opis |
|---|---|---|
| P1 | 1-2-4-13 | lista je `null` |
| P2 | 1-2-3-4-13 | lista je prazna |
| P3 | 1-2-3-5-6-5-12-13 | rezervacija je `null` |
| P4 | 1-2-3-5-6-7-5-12-13 | druga usluga |
| P5 | 1-2-3-5-6-7-8-5-12-13 | odbijena rezervacija |
| P6 | 1-2-3-5-6-7-8-9-5-12-13 | neispravan tekst termina |
| P7 | 1-2-3-5-6-7-8-9-10-5-12-13 | razlika je 60 min ili više |
| P8 | 1-2-3-5-6-7-8-9-10-11-13 | preklapanje u prvoj rezervaciji |
| P9 | 1-2-3-5-…-10-5-6-…-10-11-13 | prva ne smeta, druga se preklapa |

Put u kojem petlja ima 0 prolaza (1-2-3-5-12-13) se ne može izvesti: prazna lista izlazi već na D2 i do petlje ne dolazi. Zato je deveti put P9, sa dva prolaza kroz petlju.

![Code Metrics – početna metoda](slike/fatima_codemetrics.png)

- Code Metrics (Visual Studio): ciklomatska kompleksnost = 9, indeks održavanja = 57, linije koda = 39 (izvršnih 14), class coupling = 7.
- Poređenje ručnog izračuna i Code Metrics alata: alat daje isti CC kao ručni izračun (9). I alat računa svaki jednostavni uslov u `||` kao posebnu odluku, a `foreach` kao jednu. `ZauzimaTermin` alat prikazuje odvojeno, sa CC 2, pa ni on taj `||` ne pripisuje metodi `JeSlobodan`.
- Diskusija kvaliteta koda: V(G) = 9 je ispod granice od 10, pa je metoda još pregledna. Ipak, za pokrivanje svih osnovnih puteva treba najmanje 9 testova. Najviše kompleksnosti dolazi od četiri `continue` izlaza unutar petlje: svaki je zaseban razlog da se rezervacija preskoči, a sva četiri su napisana jedan ispod drugog. Indeks održavanja 57 je u zelenom opsegu (20–100), dakle metoda je lako održiva, ali je primjetno niži od jednostavnih metoda u istoj klasi (npr. `ZauzimaTermin` ima 91). Coupling 7 znači da metoda zavisi od 7 drugih tipova (lista, model `Rezervacija`, `DateTime`, status rezervacije i drugi), što je umjereno za metodu ove veličine.

## 3. White box testiranje

Testovi su u `SmartHairSalonApp.Tests/Projekat2/JeSlobodanWhiteBoxTests.cs` (commit `8e8c3f0`). Svi koriste isti traženi termin, subotu 15.06.2030 u 14:00, i uslugu 1. Pomoćna metoda `Rez(termin, status, uslugaId)` pravi rezervaciju u jednom redu. Komentar iznad svakog testa navodi tehniku i odluku koju test pokriva.

| Tehnika | Testovi |
|---|---|
| Obuhvat iskaza | ListaJeNull (`return true` na početku), ListaSaNullRezervacijom (`continue` i `return true` na kraju), PotvrdjenaUIstoVrijeme (`return false`) |
| Obuhvat odluka (grana) | svaka od D1–D8 je i tačna i netačna: ListaJeNull, PraznaLista, ListaSaNullRezervacijom, DrugaUslugaIstoVrijeme, OdbijenaIstoVrijeme, NeispravanTerminRezervacije, PotvrdjenaSatKasnije, PotvrdjenaUIstoVrijeme |
| Obuhvat uslova | D1 i D2: ListaJeNull, PraznaLista, PotvrdjenaUIstoVrijeme; D4 i D5: ListaSaNullRezervacijom, DrugaUslugaIstoVrijeme, PotvrdjenaUIstoVrijeme; uslovi u `ZauzimaTermin`: IstoVrijemeRazliciteStatusi (DataRow UObradi, Potvrđena, Odbijena) |
| Granične vrijednosti za D8 | PotvrdjenaSatKasnije (15:00, razlika tačno 60 → slobodno), PotvrdjenaSatRanije (13:00, razlika −60 → slobodno), UObradiPolaSataRanije (13:30, razlika 30 → zauzeto) |
| MC/DC | `rezervacije == null \|\| Count == 0`: (T,–) ListaJeNull, (F,T) PraznaLista, (F,F) PotvrdjenaUIstoVrijeme. `r == null \|\| UslugaId != uslugaId`: (T,–) ListaSaNullRezervacijom, (F,T) DrugaUslugaIstoVrijeme, (F,F) PotvrdjenaUIstoVrijeme |
| Obuhvat petlji | 1 prolaz: ListaSaNullRezervacijom; 2 prolaza: DvaProlazaZauzetaDruga i PrvaSatKasnijeDrugaIstoVrijeme; n prolaza s izlazom u zadnjem: PetRezervacijaZauzetaZadnja; n prolaza bez izlaza: PetRezervacijaNijednaNeSmeta; izlaz u prvom prolazu: PotvrdjenaUIstoVrijeme |
| Tok podataka (data flow) | `zauzet` se definiše u `Parsiraj`, a koristi u D7 i u računanju razlike: NeispravanTerminRezervacije (def → D7 tačno), PotvrdjenaUIstoVrijeme (def → D7 netačno → upotreba). `razlikaMin` se definiše pa koristi u D8: PotvrdjenaUIstoVrijeme, PotvrdjenaSatKasnije |
| Obuhvat osnovnih puteva | 9 puteva = V(G): P1 ListaJeNull, P2 PraznaLista, P3 ListaSaNullRezervacijom, P4 DrugaUslugaIstoVrijeme, P5 OdbijenaIstoVrijeme, P6 NeispravanTerminRezervacije, P7 PotvrdjenaSatKasnije, P8 PotvrdjenaUIstoVrijeme, P9 PrvaSatKasnijeDrugaIstoVrijeme |

Šta nije moguće ili nije primjenjivo:

- **Petlja bez ijednog prolaza.** Do `foreach` se dolazi samo s listom koja ima bar jedan element, jer praznu listu zaustavlja D2.
- **Kombinacije (T,T) i (T,F) kod `||`.** C# ne računa drugi uslov kad je prvi tačan (short-circuit). Zato za MC/DC ostaju tri kombinacije, i one su dovoljne da se pokaže da svaki uslov sam mijenja ishod.
- **Svi putevi (path coverage).** Petlja se može ponoviti proizvoljan broj puta, pa puteva ima beskonačno mnogo. Pokrivenih je 9 osnovnih puteva.

Na kraju fajla su testovi `JeSlobodanVerzija_*` s `DataRow(2..5)`. Oni iste ulaze šalju verzijama iz poglavlja 4 i 5 i provjeravaju da daju isti rezultat kao početna metoda.

![Testovi prolaze](slike/fatima_testovi.png)

Pokrivenost je izmjerena alatom Fine Code Coverage nakon pokretanja svih 321 testa. Klasa `TerminServis`, u kojoj je `JeSlobodan`, ima **100%** pokrivenih linija (56/56) i **100%** pokrivenih grana (36/36). Klasa `JeSlobodanVerzije` (verzije iz poglavlja 4 i 5) ima 94,5% linija i 88% grana. Te verzije provjeravaju samo testovi `JeSlobodanVerzija_*`, koji služe da potvrde isto ponašanje, a ne da pokriju svaku granu.

![Code Coverage](slike/fatima_coverage.png)

## 4. Code tuning

Mjerenje: `dotnet run --project SmartHairSalonApp -- mjerenje fatima`, Debug build, 100.000 poziva nad listom od 210 rezervacija (od 10.06.2030), traženi termin 10.06.2030 u 07:00. Vrijeme mjeri `Stopwatch`, a memoriju `GC.GetAllocatedBytesForCurrentThread`. Svaku verziju sam pokrenula tri puta i uzela srednju vrijednost. Sve verzije su u `SmartHairSalonApp/Projekat2/JeSlobodanVerzije.cs` (commit `6e64b0e`).

| Verzija | Tehnika | Vrijeme (ms) | Memorija (KB) | CC | MI |
|---|---|---|---|---|---|
| JeSlobodan (početna) | – | 3.237 | 0 | 9 | 57 |
| JeSlobodan2 | Redoslijed provjera po učestalosti (Order tests by frequency) | 900 | 4.687 | 11 | 53 |
| JeSlobodan3 | Keširanje (Use caching) | 689 | 4.687 | 11 | 53 |
| JeSlobodan4 | Bez alokacije na heapu (`stackalloc` / `Span`) | 707 | 0 | 11 | 52 |

Sva tri pokretanja (ms):

| Verzija | 1. | 2. | 3. |
|---|---|---|---|
| JeSlobodan (početna) | 3.157 | 3.385 | 3.170 |
| JeSlobodan2 | 901 | 895 | 905 |
| JeSlobodan3 | 657 | 693 | 716 |
| JeSlobodan4 | 702 | 701 | 718 |

**Gdje se trošilo vrijeme.** U početnoj verziji svaka od 210 rezervacija ide kroz `Parsiraj`, a `Parsiraj` poziva `DateTime.TryParseExact`. Taj poziv je daleko najskuplji dio metode. Od 210 rezervacija samo 15 je istog dana kao traženi termin, pa je ostalih 195 parsiranja bilo nepotrebno.

**JeSlobodan2 – prvo jeftina provjera.** Na početku poziva traženi datum se jednom pretvori u tekst `"dd.MM.yyyy"`. Zatim se za svaku rezervaciju provjeri da li njen tekst počinje tim datumom (`StartsWith`), a parsira se samo ako počinje. Provjera koja najčešće odbacuje rezervaciju sada ide prije skupe. Vrijeme je palo sa 3.237 na 900 ms, oko 3,6 puta. Nedostatak: tekst datuma je novi string u svakom pozivu, pa se pojavilo 4.687 KB alokacija (48 B × 100.000 poziva).

**JeSlobodan3 – keširanje.** Isti tekst termina se parsira u svakom od 100.000 poziva. Zato se rezultat `Parsiraj` sprema u `ConcurrentDictionary<string, DateTime?>` (`GetOrAdd`). Svaki tekst se parsira samo prvi put, a kasnije se rezultat čita iz rječnika. To je donijelo još oko 23% (689 ms).

**JeSlobodan4 – datum na steku.** Tekst datuma više nije string, nego niz od 10 znakova napravljen sa `stackalloc`, koji `TryFormat` popunjava direktno. Poređenje se radi preko `ReadOnlySpan<char>`. Memorija je pala sa 4.687 KB na 0 KB. Vrijeme je ostalo praktično isto (707 ms, razlika je u granicama odstupanja između pokretanja).

![Mjerenje](slike/fatima_mjerenje.png)

**McCabe i MI kroz tuning.** Sve tri nove verzije imaju CC 11 umjesto 9, jer je dodan `if` sa dva uslova (`ZeljeniTermin == null || !StartsWith(...)`). Metoda je ukupno oko 4,6 puta brža i ne alocira memoriju, ali je teža za čitanje: pojavili su se `Span`, `stackalloc` i keš, za koje čitalac mora znati zašto postoje. To pokazuje i indeks održavanja iz Code Metrics: pao je sa 57 na 53 (verzije 2 i 3), pa na 52 (verzija 4). Svaka tehnika je dodala brzinu, a oduzela malo čitljivosti. Linije koda su porasle sa 39 na 46, 41 i 47.

## 5. Refaktoring

Refaktorisala sam JeSlobodan4, jer je najbrža bez alokacija, a ima i najveći CC. Rezultat je `JeSlobodan5` u istom fajlu (commit `7d02269`):

```csharp
private const int DuzinaDatuma = 10;
private const string FormatDatuma = "dd.MM.yyyy";

public static bool JeSlobodan5(List<Rezervacija> rezervacije, int uslugaId, DateTime termin)
{
    if (rezervacije == null) { return true; }

    Span<char> datum = stackalloc char[DuzinaDatuma];
    termin.TryFormat(datum, out _, FormatDatuma, CultureInfo.InvariantCulture);

    foreach (var rezervacija in rezervacije)
    {
        if (!JeRelevantna(rezervacija, uslugaId)) { continue; }
        if (!JeIstogDana(rezervacija.ZeljeniTermin, datum)) { continue; }
        if (SePreklapa(KesTermina.GetOrAdd(rezervacija.ZeljeniTermin, TerminServis.Parsiraj), termin))
        {
            return false;
        }
    }
    return true;
}
```

| Promjena | Stavka checkliste za refaktoring | Uticaj na metrike |
|---|---|---|
| Tri uslova za preskakanje (`null`, druga usluga, status) spojena u `JeRelevantna(rezervacija, uslugaId)` | Složen logički uslov u bool metodu sa jasnim imenom – nivo naredbe | dva `if` bloka i tri uslova postaju jedan poziv |
| Provjera `null` i `StartsWith` premještena u `JeIstogDana(zeljeniTermin, datum)` | Složen logički uslov u bool metodu sa jasnim imenom – nivo naredbe | ime kaže šta se provjerava, bez komentara |
| Provjera da je `zauzet` poznat i razlika manja od 60 min izdvojena u `SePreklapa(zauzet, termin)` | Izdvajanje metode (Extract method) – nivo metode | računanje razlike nije više u petlji glavne metode |
| `10` i `"dd.MM.yyyy"` zamijenjeni konstantama `DuzinaDatuma` i `FormatDatuma` | Magični broj u imenovanu konstantu – nivo podataka | CC se ne mijenja, ali je jasno šta broj 10 znači |
| `r` preimenovano u `rezervacija` | Ime varijable koje opisuje sadržaj – nivo podataka | bolja čitljivost |
| Uklonjen uslov `rezervacije.Count == 0` | Uklanjanje suvišnog koda – nivo naredbe | prazna lista ionako ne ulazi u petlju i vraća `true`; CC pada za 1 |

Ciklomatska kompleksnost (ručno izbrojano):

| Metoda | CC |
|---|---|
| JeSlobodan4 (prije refaktoringa) | 11 |
| **JeSlobodan5 (poslije refaktoringa)** | **6** |
| JeRelevantna | 3 |
| JeIstogDana | 2 |
| SePreklapa | 2 |

Glavna metoda sada ima samo `null` provjeru, petlju i tri jednostavna `if` bloka, pa se čita kao opis pravila: preskoči nebitne rezervacije, preskoči druge dane, vrati `false` ako se termini preklapaju. Logika nije nestala, nego je prebačena u tri male metode sa CC 2–3. Testovi `JeSlobodanVerzija_*` za verziju 5 prolaze, pa je ponašanje ostalo isto.

Code Metrics (Visual Studio):

| Verzija | CC | MI | Linije koda |
|---|---|---|---|
| JeSlobodan4 (prije refaktoringa) | 11 | 52 | 47 |
| JeSlobodan5 (poslije refaktoringa) | 6 | 60 | 30 |
| JeRelevantna | 3 | 88 | 5 |
| JeIstogDana | 2 | 88 | 4 |
| SePreklapa | 2 | 88 | 4 |

Code Metrics potvrđuje ručni izračun CC za sve četiri metode. Glavna metoda je dobila 8 poena MI (sa 52 na 60) i ima 17 linija manje, a sve tri pomoćne metode imaju MI 88. Class coupling je pao sa 16 na 11, jer je dio rada sa tipovima (računanje razlike, provjera statusa) prebačen u pomoćne metode.

![Code Metrics – poslije refaktoringa](slike/fatima_codemetrics_refaktoring.png)

Vrijeme poslije refaktoringa (Debug, 100.000 poziva):

| Verzija | 1. (ms) | 2. (ms) | 3. (ms) | Srednja (ms) | Memorija (KB) |
|---|---|---|---|---|---|
| JeSlobodan4 | 702 | 701 | 718 | 707 | 0 |
| JeSlobodan5 | 972 | 862 | 1.022 | 952 | 0 |

U Debug buildu JeSlobodan5 je oko 35% sporija od JeSlobodan4. U svakom prolazu kroz petlju poziva tri pomoćne metode, a u Debug režimu JIT kompajler male metode ne ugrađuje (inlining). Da to provjerim, pokrenula sam mjerenje i u Release buildu (`dotnet run -c Release --project SmartHairSalonApp -- mjerenje fatima`, jedno pokretanje):

| Verzija | početna | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| Release (ms) | 1.035 | 371 | 227 | 50 | **47** |

U Release buildu se pomoćne metode ugrađuju, pa je JeSlobodan5 najbrža od svih verzija. Refaktoring zato u stvarnoj aplikaciji ne košta brzinu.

![Mjerenje – Release](slike/fatima_mjerenje_release.png)

## 6. Zaključak

Metodu `TerminServis.JeSlobodan` sam proširila tako da prepoznaje i djelimično preklapanje termina, a ne samo tačno isto vrijeme. Uz to preskače odbijene, nevažeće i prazne rezervacije, pa je V(G) porastao sa 3 na 9. Formula broja odluka, formula E − N + 2 i broj regija na grafu daju isti rezultat. Testovima su pokrivene sve primjenjive white box tehnike i svih 9 osnovnih puteva. Petlja bez prolaza i neke kombinacije uslova se ne mogu izvesti, zbog provjere prazne liste i short-circuit evaluacije.

Mjerenje je pokazalo da skoro sve vrijeme troši parsiranje teksta termina. Zato je najviše pomogla tehnika koja parsiranje izbjegava kad nije potrebno (3,6 puta brže), a keširanje i `stackalloc` su dodali brzinu i uklonili alokacije. Cijena je bila veći CC (11) i manje čitljiv kod. Refaktoringom je glavna metoda spuštena na CC 6. U Debug buildu je izgubila dio brzine, ali je u Release buildu najbrža verzija (47 ms prema 50 ms za verziju 4). Iz ovoga zaključujem da se prije optimizacije treba izmjeriti gdje se troši vrijeme, a nakon optimizacije kod treba refaktoringom vratiti u čitljiv oblik.
