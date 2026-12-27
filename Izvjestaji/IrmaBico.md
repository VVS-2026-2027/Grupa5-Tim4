# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Irma Bičo
* **Broj indeksa:** 19575
* **Tim / Grupa:** Grupa 5, Tim 4
* **Analizirana metoda:** `ProizvodController.PokreniAlgoritamObracuna()`

---

## 0. Proširenje metode

U slučaju da je kompleksnost odabrane metode manja od 7, potrebno je proširiti i obrazložiti na koji je način to urađeno. Metoda mora da se kompajlira.

**Razlog odabira.** Metodu `PokreniAlgoritamObracuna` (algoritam popusta) sam testirala u 1. dijelu projekta, pa je dobro poznajem. Ima petlju i računanje i može se pozvati veliki broj puta za mjerenje vremena i memorije.

**Šta je dodano:**

- popust ima dva nivoa: od 3 komada 15%, od 10 komada 25%,
- neispravne stavke (`null`, količina 0 ili manje, negativna cijena) ne ulaze u obračun,
- suma se računa petljom, a za iznos veći od 150 KM kupac dobija poklon.

Nakon proširenja metoda ima V(G) = 10. Metoda je `public static` da bi se mogla direktno testirati. Testovi iz 1. dijela i dalje prolaze.

```csharp
public static KorpaObracunViewModel PokreniAlgoritamObracuna(List<StavkaKorpeViewModel> osnovnaKorpa)
{
    var obracun = new KorpaObracunViewModel();
    if (osnovnaKorpa == null)                                   // D1
    {
        return obracun;
    }

    foreach (var stavka in osnovnaKorpa)                        // D2
    {
        // neispravna stavka (prazna, kolicina 0 ili manje, negativna cijena) ne ulazi u obracun
        if (stavka == null || stavka.Kolicina <= 0 || stavka.Cijena < 0)   // D3, D4, D5
        {
            continue;
        }

        if (stavka.Kolicina >= PragPopust25)                    // D6
        {
            stavka.PopustProcenat = 25;
        }
        else if (stavka.Kolicina >= PragPopust15)               // D7
        {
            stavka.PopustProcenat = 15;
        }
        else
        {
            stavka.PopustProcenat = 0;
        }

        obracun.Stavke.Add(stavka);
    }

    double suma = 0;
    foreach (var stavka in obracun.Stavke)                      // D8
    {
        suma += stavka.UkupnoStavka;
    }

    if (suma > PragPoklon)                                      // D9
    {
        obracun.PoklonPoruka = PorukaPoklon;
    }
    else
    {
        obracun.PoklonPoruka = string.Empty;
    }

    return obracun;
}
```

---

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `12ec9d4`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 10 | 10 | Identično ručnom proračunu |
| **Broj linija koda (LOC)** | - | 54 (izvršnih 19) | - |
| **Indeks održavanja (MI)** | - | 52 | - |
| **Dubina nasljeđivanja / Coupling** | - | coupling 3 (dubina se ne računa za metodu) | - |

Odluke: D1 `osnovnaKorpa == null`, D2 prva petlja, D3 `stavka == null`, D4 `Kolicina <= 0`, D5 `Cijena < 0`, D6 `Kolicina >= PragPopust25`, D7 `Kolicina >= PragPopust15`, D8 druga petlja, D9 `suma > PragPoklon`.

V(G) = 9 + 1 = 10; V(G) = E − N + 2 = 27 − 19 + 2 = 10; broj regija = 10.

### 1.2. Kontrolni graf i IDE Code Metrics

* **Kontrolni graf (CFG):**

<!-- >>>>> SLIKA 1: ovdje ide irma_graf.png = graf nacrtan rukom (slikan telefonom) <<<<< -->
![Kontrolni graf](../dodatak_izvjestaju/irma_bico/irma_graf.png)

* **Screenshot IDE Code Metrics alata:**

<!-- >>>>> SLIKA 2: ovdje ide irma_metrics.png = Code Metrics, ProizvodController (red PokreniAlgoritamObracuna) <<<<< -->
![Code Metrics](../dodatak_izvjestaju/irma_bico/irma_metrics.png)

* **Putanje u kontrolnom grafu** (zbog petlji ih ima beskonačno, pa su navedene karakteristične):

| Put | Čvorovi |
| :--- | :--- |
| P1 (korpa null) | 1-2-18 |
| P2 (prazna korpa) | 1-2-3-12a-13-15-17-18 |
| P3 (stavka null) | 1-2-3-4-3-12a-13-15-17-18 |
| P4 (količina 0) | 1-2-3-4-5-3-12a-13-15-17-18 |
| P5 (negativna cijena) | 1-2-3-4-5-6-3-12a-13-15-17-18 |
| P6 (popust 25) | 1-2-3-4-5-6-7-8-12-3-12a-13-14-13-15-17-18 |
| P7 (popust 15) | 1-2-3-4-5-6-7-9-10-12-3-12a-13-14-13-15-17-18 |
| P8 (bez popusta) | 1-2-3-4-5-6-7-9-11-12-3-12a-13-14-13-15-17-18 |
| P9 (popust 15 i poklon) | 1-2-3-4-5-6-7-9-10-12-3-12a-13-14-13-15-16-18 |
| P10 (dvije stavke) | 1-2-3-4-5-6-7-9-11-12-3-4-5-6-7-9-10-12-3-12a-13-14-13-14-13-15-17-18 |

Iako je V(G) = 10, izvodivih linearno nezavisnih puteva je najviše 9, jer druga petlja prolazi onoliko puta koliko je stavki dodano u prvoj.

### 1.3. Diskusija kvaliteta koda

**Kratka analiza:** V(G) = 10 pokazuje da metoda ima mnogo grananja i da za dobru pokrivenost traži veći broj testova. Ona istovremeno provjerava stavke, bira popust, računa sumu i određuje poruku. Indeks održavanja 52 alat označava zelenom zonom, ali je zbog dužine i grananja metoda dobar kandidat za izdvajanje manjih metoda.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `3e4790a`

Testovi: `SmartHairSalonApp.Tests/Projekat2/ObracunWhiteBoxTests.cs`

### 2.1. Primijenjene tehnike i pokrivenost

| Tehnika testiranja | Primjenjiva? | Obrazloženje | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | / | WB_KorpaNull_VracaPrazanObracun, WB_NullStavka_Preskace, WB_DesetKomada_Popust25, WB_TriKomada_Popust15, WB_JedanKomad_BezPopustaIPoklona, WB_SumaPrekoPraga_ImaPoklon |
| **Branch (Decision) coverage** | Da | / | Testovi iz prethodnog reda (D9 netačno: WB_JedanKomad_BezPopustaIPoklona) |
| **Condition coverage** | Da | Složen uslov D3 \|\| D4 \|\| D5 | WB_NullStavka_Preskace, WB_KolicinaNula_Preskace, WB_NegativnaCijena_Preskace, WB_JedanKomad_BezPopustaIPoklona |
| **MCDC coverage** | Da | Zbog short-circuit evaluacije: T, FT, FFT, FFF | Isti testovi kao za Condition coverage |
| **Loop coverage** | Da | 0, 1, 2 i više prolaza | WB_PraznaKorpa_NemaStavki, WB_JedanKomad_BezPopustaIPoklona, WB_DvijeStavke_ObjeUlaze, WB_PetStavki_SveUlaze, WB_SveNeispravne_DrugaPetljaPrazna |
| **Data flow coverage** | Da | def-use parovi za `suma` i `PopustProcenat` | WB_PraznaKorpa_NemaStavki, WB_JedanKomad_BezPopustaIPoklona, WB_DvijeStavke_ObjeUlaze, WB_DesetKomada_Popust25, WB_TriKomada_Popust15 |
| **Path coverage** | Ne | Zbog petlji postoji beskonačan broj puteva; pokriveni su karakteristični (bazni) putevi | / |

### 2.2. Dizajnirani testni slučajevi

Cijena je 10 KM ako nije navedeno drugačije.

| ID | Naziv metode | Ulaz | Očekivani izlaz | Putanja |
| :--- | :--- | :--- | :--- | :--- |
| TC-01 | Obracun_KorpaJeNull_VracaPrazanObracun | null | 0 stavki, prazna poruka | P1 |
| TC-02 | WB_KorpaNull_VracaPrazanObracun | null | 0 stavki, bez poklona | P1 |
| TC-03 | WB_PraznaKorpa_NemaStavki | prazna lista | 0 stavki, bez poklona | P2 |
| TC-04 | WB_NullStavka_Preskace | [null] | 0 stavki | P3 |
| TC-05 | WB_KolicinaNula_Preskace | 0 kom | 0 stavki | P4 |
| TC-06 | WB_NegativnaCijena_Preskace | 1 kom, −5 KM | 0 stavki | P5 |
| TC-07 | WB_DesetKomada_Popust25 | 10 kom | popust 25, ukupno 75 | P6 |
| TC-08 | WB_DevetKomada_Popust15 | 9 kom | popust 15 | P7 |
| TC-09 | WB_TriKomada_Popust15 | 3 kom | popust 15 | P7 |
| TC-10 | WB_DvaKomada_BezPopusta | 2 kom | popust 0 | P8 |
| TC-11 | WB_JedanKomad_BezPopustaIPoklona | 1 kom | popust 0, bez poklona | P8 |
| TC-12 | WB_SumaPrekoPraga_ImaPoklon | 3 kom, 60 KM | ukupno 153, poklon | P9 |
| TC-13 | WB_Suma150_NemaPoklona | 1 kom, 150 KM | bez poklona | P8 |
| TC-14 | WB_Suma151_ImaPoklon | 1 kom, 151 KM | poklon | 1-2-3-4-5-6-7-9-11-12-3-12a-13-14-13-15-16-18 |
| TC-15 | WB_DvijeStavke_ObjeUlaze | 1 kom i 3 kom | 2 stavke | P10 |
| TC-16 | WB_PetStavki_SveUlaze | 1, 2, 3, 9, 10 kom | 5 stavki, poklon | pet prolaza obje petlje |
| TC-17 | WB_SveNeispravne_DrugaPetljaPrazna | [null, 0 kom, −5 KM] | 0 stavki | 1-2-3-4-3-4-5-3-4-5-6-3-12a-13-15-17-18 |
| TC-18 | Verzije_DajuIstiRezultat | 3 kom, 60 KM i null | verzije 2–5 daju isti rezultat kao početna | provjera verzija |
| TC-19 | Verzije_SveGrane_IsteKaoPocetna | null; [null, 0, 1 (−5 KM), 1, 3, 10 kom]; 3 kom po 60 KM | verzije 2–5 daju isti rezultat kao početna | sve grane verzija 2–5 |

### 2.3. Dokaz izvršavanja i pokrivenosti

Svi testovi prolaze (343 od 343). Metoda `PokreniAlgoritamObracuna` ima **100% Line coverage i 100% Branch coverage** (alati `dotnet-coverage` i `ReportGenerator`). Ručno izračunata ciklomatska kompleksnost metode je 10 (9 prostih uslova + 1). Alat za pokrivenost za nju prikazuje 18, jer kompleksnost ne računa iz izvornog koda, nego iz grananja u prevedenom (IL) kodu. Broj 18 odgovara broju ishoda za 9 uslova (9 × 2).

<!-- >>>>> SLIKA 3: ovdje ide irma_testovi_343.png = cmd, Test summary: total 343, failed 0 <<<<< -->
![Testovi](../dodatak_izvjestaju/irma_bico/irma_testovi_343.png)

<!-- >>>>> SLIKA 4: ovdje ide irma_coverage.png = Code Coverage, tabela Metrics <<<<< -->
![Code Coverage](../dodatak_izvjestaju/irma_bico/irma_coverage.png)

Pregled po klasama (Fine Code Coverage) prikazuje cijele klase, a ne samo analiziranu metodu: `ProizvodController` ima 99,6% linija i 94,4% grana, a `ObracunVerzije` 100% linija i 100% grana, jer test `Verzije_SveGrane_IsteKaoPocetna` šalje verzijama 2–5 ulaze koji prolaze kroz sve grane.

![Code Coverage po klasama](../dodatak_izvjestaju/irma_bico/irma_coverage_100.png)

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** vlastita funkcija `Mjerenje.Izmjeri`, 200.000 poziva, korpa od 50 stavki, Debug, srednja vrijednost 3 pokretanja.

### 3.1. Tehnike i rezultati mjerenja

V(G) i MI su iz Code Metrics alata.

| Faza / Tehnika | Git Commit Hash | Opis izmjene | Vrijeme (ms) | Memorija (KB) | V(G) | MI |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline** | `12ec9d4` | Početno stanje metode | 1001 | 229.687 | 10 | 52 |
| **1. Spajanje petlji (jamming)** | `77a09d0` | Sumiranje prebačeno u prvu petlju. | 858 | 229.687 | 9 | 53 |
| **2. Manje posla u petlji** | `77a09d0` | Količina i cijena čitaju se jednom, a faktor se postavlja uz popust. | 546 | 229.687 | 9 | 50 |
| **3. Manje alokacija** | `77a09d0` | Lista odmah dobija potreban kapacitet. | 501 | 101.562 | 9 | 50 |

<!-- >>>>> SLIKA 5: ovdje ide irma_mjerenje.png = cmd, 5 redova mjerenja <<<<< -->
![Mjerenje](../dodatak_izvjestaju/irma_bico/irma_mjerenje.png)

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `77a09d0`

**Kratka analiza:** Vrijeme je smanjeno sa 1001 na 501 ms, najviše kada je uklonjeno ponovno računanje preko `UkupnoStavka`. Memorija je pala za oko 56% jer lista više ne pravi nove nizove dok raste. V(G) je pao sa 10 na 9 uklanjanjem druge petlje. MI je prvo porastao sa 52 na 53 (manje koda), a zatim pao na 50 zbog novih lokalnih varijabli i direktno upisanih konstanti.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `5e0c6a3`

### 4.1. Refaktoring koraci po checklisti

| Redni br. | Naziv refactoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu|
| :---: | :--- | :--- | :--- |
| 1 | Izdvajanje logičkog izraza u bool metodu | Statement Level: Move a complex boolean expression into a well-named boolean function | Uslovi D3, D4, D5 izdvojeni u `JeIspravnaStavka` |
| 2 | Izdvajanje metode | Routine Level: Extract a routine | Izbor popusta izdvojen u `PopustZaKolicinu` |
| 3 | Zamjena magičnog broja konstantom | Data Level: Replace a magic number with a named constant | Uvedene konstante `Popust25`, `Popust15`, `BezPopusta`; faktor se računa iz popusta |
| 4 | Objedinjavanje ponovljenog dijela uslova | Statement Level: Consolidate fragments that are duplicated within different parts of a conditional | Dodjela `PoklonPoruka` iz obje grane spojena u jednu naredbu s ternarnim operatorom |

### 4.2. Poređenje metrika

| Metrika | Poslije Code Tuninga | Poslije Refaktoringa | Promjena (Δ) |
| :--- | :---: | :---: | :---: |
| **V(G)** (glavna metoda) | 9 | 5 | −4 |
| **LOC** | 38 | 24 | −14 |
| **MI** | 50 | 57 | +7 |

<!-- >>>>> SLIKA 6: ovdje ide irma_metrics_verzije.png = Code Metrics, ObracunVerzije (verzije 2-5) <<<<< -->
![Code Metrics svih verzija](../dodatak_izvjestaju/irma_bico/irma_metrics_verzije.png)

### 4.3. Zaključak o refaktoringu

**Kratka analiza:** Glavna metoda je kraća i čitljivija, V(G) joj je pao sa 9 na 5, a MI porastao sa 50 na 57 (pomoćne metode: V(G) 3, MI 87 i 78). Vrijeme je poraslo sa 501 na 800 ms, vjerovatno zbog dodatnih poziva metoda, ponovnog čitanja svojstava i dijeljenja pri računanju faktora. Memorija je ostala ista, pa je to kompromis između čitljivosti i brzine.
