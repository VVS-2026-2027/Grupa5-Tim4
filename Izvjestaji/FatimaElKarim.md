# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Fatima El Karim
* **Broj indeksa:** 19525
* **Tim / Grupa:** Grupa 5, Tim 4
* **Analizirana metoda:** `TerminServis.JeSlobodan()`

---

## 0. Proširenje metode

Metodu `JeSlobodan` sam napravila u TDD ciklusu 4 u 1. dijelu projekta. Ona odgovara na pitanje da li je za neku uslugu slobodan traženi termin. Metoda je statička i ne koristi bazu (prima listu rezervacija i vraća `true` ili `false`), pa se može pozvati 100.000 puta za mjerenje vremena i memorije.

Početna verzija je imala V(G) = 3: jedan LINQ `Any` je tražio rezervaciju za istu uslugu u **potpuno isto vrijeme**. Zato je termin u 14:30 bio „slobodan” i kad je neko već rezervisao 14:00, iako tretman traje 60 minuta. Proširenje:

- `Any` je zamijenjen **petljom** `foreach`,
- termin je zauzet kad je razlika manja od 60 minuta (**računanje** `Math.Abs((zauzet - termin).TotalMinutes)`),
- u obzir ulaze samo rezervacije iste usluge sa statusom „U obradi” ili „Potvrđena”,
- `null` lista, `null` rezervacija i neispravan tekst termina se preskaču umjesto da bace izuzetak.

Svi testovi iz 1. dijela i dalje prolaze.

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
```

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** 12ec9d4

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 9 | 9 | Identično |
| **Broj linija koda (LOC)** | - | 39 (izvršnih 14) | - |
| **Indeks održavanja (MI)** | - | 57 | - |
| **Dubina nasljeđivanja / Coupling** | - | Coupling 7 | Dubina nasljeđivanja se ne računa za metodu |

Ručni proračun: E − N + 2 = 20 − 13 + 2 = 9; broj odluka + 1 = 8 + 1 = 9; broj regija = 8 zatvorenih + 1 vanjska = 9. Uslov sa `||` u metodi `ZauzimaTermin` se ne broji, jer je to posebna metoda (Code Metrics joj daje CC 2).

| Oznaka | Odluka |
|---|---|
| D1, D2 | `rezervacije == null`, `rezervacije.Count == 0` |
| D3 | `foreach (var r in rezervacije)` |
| D4, D5 | `r == null`, `r.UslugaId != uslugaId` |
| D6 | `!ZauzimaTermin(r.StatusRezervacije)` |
| D7 | `zauzet == null` |
| D8 | `razlikaMin < TrajanjeTerminaMin` |

### 1.2. Kontrolni graf i IDE Code Metrics

* **Rukom nacrtan kontrolni graf (CFG):**

![Kontrolni graf](../dodatak_izvjestaju/fatima_el_karim/fatima_graf.png)

Čvorovi: 1 početak, 2 D1, 3 D2, 4 `return true`, 5 D3 (`foreach`), 6 D4, 7 D5, 8 D6, 9 D7, 10 D8, 11 `return false`, 12 `return true` poslije petlje, 13 kraj.

* **Screenshot IDE Code Metrics alata:**

![Code Metrics prije](../dodatak_izvjestaju/fatima_el_karim/fatima_metrics_prije.png)

* **Raspisane putanje u kontrolnom grafu:**

| Put | Čvorovi | Opis |
|---|---|---|
| P1 | 1 → 2 → 4 → 13 | lista je `null` |
| P2 | 1 → 2 → 3 → 4 → 13 | lista je prazna |
| P3 | 1 → 2 → 3 → 5 → 6 → 5 → 12 → 13 | rezervacija je `null` |
| P4 | 1 → 2 → 3 → 5 → 6 → 7 → 5 → 12 → 13 | druga usluga |
| P5 | 1 → 2 → 3 → 5 → 6 → 7 → 8 → 5 → 12 → 13 | odbijena rezervacija |
| P6 | 1 → 2 → 3 → 5 → 6 → 7 → 8 → 9 → 5 → 12 → 13 | neispravan tekst termina |
| P7 | 1 → 2 → 3 → 5 → 6 → 7 → 8 → 9 → 10 → 5 → 12 → 13 | razlika 60 min ili više |
| P8 | 1 → 2 → 3 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 13 | preklapanje u prvoj rezervaciji |
| P9 | 1 → 2 → 3 → [5 → 6 → 7 → 8 → 9 → 10] → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 13 | prva ne smeta, druga se preklapa |

Put 1 → 2 → 3 → 5 → 12 → 13 (petlja bez prolaza) nije moguć, jer prazna lista izlazi već na D2.

### 1.3. Diskusija kvaliteta koda

V(G) = 9 je ispod McCabeove granice od 10, ali za osnovne puteve treba 9 testnih slučajeva, a najviše kompleksnosti donose četiri `continue` izlaza iz petlje. MI = 57 je u zelenom rasponu, ali je znatno niži od jednostavnih metoda iste klase (`ZauzimaTermin` ima 91). Metoda je dobro testabilna jer je statička, ne koristi bazu i rezultat zavisi samo od ulaznih parametara.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** 8e8c3f0

Testovi su u `SmartHairSalonApp.Tests/Projekat2/JeSlobodanWhiteBoxTests.cs`. Traženi termin je svuda subota 15.06.2030 u 14:00, usluga 1; pomoćna metoda `Rez(termin, status, uslugaId)` pravi rezervaciju.

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / | ListaJeNull_VracaTrue, ListaSaNullRezervacijom_VracaTrue, PotvrdjenaUIstoVrijeme_VracaFalse |
| **Branch (Decision) coverage** | Da | / | ListaJeNull, PraznaLista, ListaSaNullRezervacijom, DrugaUslugaIstoVrijeme, OdbijenaIstoVrijeme, NeispravanTerminRezervacije, PotvrdjenaSatKasnije, PotvrdjenaUIstoVrijeme |
| **Condition coverage** | Da | Primijenjeno na D1/D2, D4/D5 i uslove u `ZauzimaTermin` | ListaJeNull, PraznaLista, ListaSaNullRezervacijom, DrugaUslugaIstoVrijeme, PotvrdjenaUIstoVrijeme, IstoVrijemeRazliciteStatusi_ZavisiOdStatusa (UObradi, Potvrđena, Odbijena) |
| **MCDC coverage** | Da | Kombinacije (T,T) i (T,F) kod `\|\|` se ne izvršavaju zbog kratkospojne evaluacije | D1/D2: ListaJeNull (T,–), PraznaLista (F,T), PotvrdjenaUIstoVrijeme (F,F). D4/D5: ListaSaNullRezervacijom (T,–), DrugaUslugaIstoVrijeme (F,T), PotvrdjenaUIstoVrijeme (F,F) |
| **Loop coverage** | Da | 0 prolaza nije moguće, jer prazna lista izlazi na D2 | ListaSaNullRezervacijom (1 prolaz), DvaProlazaZauzetaDruga i PrvaSatKasnijeDrugaIstoVrijeme (2 prolaza), PetRezervacijaZauzetaZadnja (n, izlaz u zadnjem), PetRezervacijaNijednaNeSmeta (n, bez izlaza) |
| **Data flow coverage** | Da | Pokriveni def-use parovi za `zauzet` i `razlikaMin` | NeispravanTerminRezervacije (`zauzet` → D7 tačno), PotvrdjenaUIstoVrijeme (`zauzet` → `razlikaMin` → D8 tačno), PotvrdjenaSatKasnije (`razlikaMin` → D8 netačno) |
| **Path coverage** | Da (osnovni putevi) | Potpuna pokrivenost puteva nije moguća, jer petlja daje beskonačno puteva; pokriveno svih 9 osnovnih | TC-01, TC-02, TC-03, TC-04, TC-05, TC-07, TC-09, TC-08, TC-13 |

Granične vrijednosti za D8 su pokrivene posebno: razlika tačno 60 minuta (15:00 i 13:00, slobodno) i 30 minuta (13:30, zauzeto).

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `JeSlobodan_ListaJeNull_VracaTrue` | lista `null` | `true` | P1: 1 → 2 → 4 → 13 |
| **TC-02** | `JeSlobodan_PraznaLista_VracaTrue` | prazna lista | `true` | P2: 1 → 2 → 3 → 4 → 13 |
| **TC-03** | `JeSlobodan_ListaSaNullRezervacijom_VracaTrue` | `[null]` | `true` | P3: … 5 → 6 → 5 → 12 → 13 |
| **TC-04** | `JeSlobodan_DrugaUslugaIstoVrijeme_VracaTrue` | usluga 2 u 14:00 | `true` | P4: … 6 → 7 → 5 → 12 → 13 |
| **TC-05** | `JeSlobodan_OdbijenaIstoVrijeme_VracaTrue` | Odbijena u 14:00 | `true` | P5: … 7 → 8 → 5 → 12 → 13 |
| **TC-06** | `JeSlobodan_IstoVrijemeRazliciteStatusi_ZavisiOdStatusa` | UObradi / Potvrđena / Odbijena u 14:00 | `false` / `false` / `true` | D6 netačno / netačno / tačno |
| **TC-07** | `JeSlobodan_NeispravanTerminRezervacije_VracaTrue` | termin `"abc"` | `true` | P6: … 8 → 9 → 5 → 12 → 13 |
| **TC-08** | `JeSlobodan_PotvrdjenaUIstoVrijeme_VracaFalse` | Potvrđena u 14:00 | `false` | P8: … 9 → 10 → 11 → 13 |
| **TC-09** | `JeSlobodan_PotvrdjenaSatKasnije_VracaTrue` | Potvrđena u 15:00 | `true` | P7: … 9 → 10 → 5 → 12 → 13 |
| **TC-10** | `JeSlobodan_PotvrdjenaSatRanije_VracaTrue` | Potvrđena u 13:00 | `true` | D8 netačno (granica −60) |
| **TC-11** | `JeSlobodan_UObradiPolaSataRanije_VracaFalse` | UObradi u 13:30 | `false` | D8 tačno (razlika 30) |
| **TC-12** | `JeSlobodan_DvaProlazaZauzetaDruga_VracaFalse` | [usluga 2 u 14:00, Potvrđena u 14:00] | `false` | petlja, 2 prolaza |
| **TC-13** | `JeSlobodan_PrvaSatKasnijeDrugaIstoVrijeme_VracaFalse` | [Potvrđena u 15:00, Potvrđena u 14:00] | `false` | P9 |
| **TC-14** | `JeSlobodan_PetRezervacijaZauzetaZadnja_VracaFalse` | 5 rezervacija, zauzeta zadnja | `false` | petlja, n prolaza, izlaz u zadnjem |
| **TC-15** | `JeSlobodan_PetRezervacijaNijednaNeSmeta_VracaTrue` | 5 rezervacija bez preklapanja | `true` | petlja, n prolaza bez izlaza |
| **TC-16** | `JeSlobodanVerzija_*` (DataRow 2–5) | isti ulazi za JeSlobodan2–5 | isto kao početna metoda | nije white box tehnika: provjera da tuning i refaktoring nisu promijenili ponašanje |

### 2.3. Dokaz izvršavanja i pokrivenosti

Svi white box testovi prolaze, zajedno sa svim testovima iz 1. dijela. Prema Fine Code Coverage, klasa `TerminServis`, u kojoj je metoda `JeSlobodan`, ima 100% pokrivenost linija (56/56) i 100% pokrivenost grana (36/36). Klasa `JeSlobodanVerzije` (verzije iz poglavlja 3 i 4) ima 94,5% linija i 88% grana.

**Screenshot Test Runner-a i Code Coverage alata:**

![Testovi prolaze](../dodatak_izvjestaju/fatima_el_karim/fatima_testovi.png)

![Code Coverage](../dodatak_izvjestaju/fatima_el_karim/fatima_coverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** vlastita funkcija `Mjerenje.Izmjeri` (Stopwatch i `GC.GetAllocatedBytesForCurrentThread`), 100.000 poziva po verziji nad listom od 210 rezervacija, Debug; prikazana je srednja vrijednost od 3 pokretanja.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | 12ec9d4 | Početno stanje metode | 3.237 ms | 0 KB | 9 | 57 |
| **1. Order tests by frequency** | 6e64b0e | Prije skupog parsiranja tekst termina se poredi s datumom (`StartsWith`), pa se parsiraju samo rezervacije istog dana. | 900 ms | 4.687 KB | 11 | 53 |
| **2. Use caching** | 6e64b0e | Rezultat parsiranja teksta termina čuva se u `ConcurrentDictionary` i ne računa ponovo. | 689 ms | 4.687 KB | 11 | 53 |
| **3. Izbjegavanje alokacije (stackalloc)** | 6e64b0e | Datum je niz od 10 znakova na steku (`Span<char>`) umjesto novog stringa na heapu. | 707 ms | 0 KB | 11 | 52 |

Sve tri verzije (`JeSlobodan2`, `JeSlobodan3`, `JeSlobodan4`) su posebne metode u `SmartHairSalonApp/Projekat2/JeSlobodanVerzije.cs`, dodane u istom commitu.

| Verzija | 1. (ms) | 2. (ms) | 3. (ms) |
|---|---|---|---|
| JeSlobodan (početna) | 3.157 | 3.385 | 3.170 |
| JeSlobodan2 | 901 | 895 | 905 |
| JeSlobodan3 | 657 | 693 | 716 |
| JeSlobodan4 | 702 | 701 | 718 |

![Mjerenje](../dodatak_izvjestaju/fatima_el_karim/fatima_mjerenje.png)

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** 6e64b0e

Tuningom je vrijeme smanjeno s 3.237 ms na oko 700 ms (oko 4,6 puta brže), najviše zato što se parsira samo 15 od 210 rezervacija, onih istog dana. Memorija je u verzijama 2 i 3 porasla na 4.687 KB zbog novog stringa datuma u svakom pozivu (48 B × 100.000), a `stackalloc` u verziji 4 vratio ju je na 0 KB. V(G) je porastao s 9 na 11, jer je dodana provjera datuma sa dva uslova. MI pada s 57 na 52, jer `Span`, `stackalloc` i keš čine kod bržim, ali težim za čitanje.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** 7d02269

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Decompose Conditional | Statement Level, stavka 2 – Move a complex boolean expression into a well-named boolean function | Tri uslova za preskakanje (`null`, druga usluga, status) izdvojena u `JeRelevantna` |
| **2.** | Decompose Conditional | Statement Level, stavka 2 – Move a complex boolean expression into a well-named boolean function | Provjera `null` i `StartsWith` izdvojena u `JeIstogDana` |
| **3.** | Extract Method | Routine Level, stavka 1 – Extract a routine | Provjera preklapanja (razlika manja od 60 min) izdvojena u `SePreklapa` |
| **4.** | Replace Magic Number with Symbolic Constant | Data Level, stavka 1 – Replace a magic number with a named constant | `10` i `"dd.MM.yyyy"` postaju konstante `DuzinaDatuma` i `FormatDatuma` |
| **5.** | Rename Variable | Data Level, stavka 2 – Rename a variable with a clearer or more informative name | Varijabla `r` preimenovana u `rezervacija` |
| **6.** | Remove redundant condition | – (dodatno pojednostavljenje) | Uklonjen uslov `Count == 0`, jer prazna lista ionako ne ulazi u petlju i vraća `true` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 11 | 6 | −5 |
| **Broj linija koda (LOC)** | 47 | 30 | −17 |
| **Indeks održavanja (MI)** | 52 | 60 | +8 |

Ručni proračun V(G) se poklapa s Code Metrics za sve verzije. Pomoćne metode (V(G), MI): `JeRelevantna` (3, 88), `JeIstogDana` (2, 88), `SePreklapa` (2, 88).

**Screenshot finalnog stanja Code Metrics alata:**

![Code Metrics poslije](../dodatak_izvjestaju/fatima_el_karim/fatima_metrics_poslije.png)

Vrijeme poslije refaktoringa (100.000 poziva):

| Verzija | Debug, 3 pokretanja (ms) | Debug, srednja (ms) | Release (ms) | Memorija (KB) |
| :--- | :---: | :---: | :---: | :---: |
| JeSlobodan (početna) | 3.157 / 3.385 / 3.170 | 3.237 | 1.035 | 0 |
| JeSlobodan4 | 702 / 701 / 718 | 707 | 50 | 0 |
| JeSlobodan5 | 972 / 862 / 1.022 | 952 | 47 | 0 |

![Mjerenje Release](../dodatak_izvjestaju/fatima_el_karim/fatima_mjerenje_release.png)

### 4.3. Zaključak o refaktoringu

Refaktoringom je glavna metoda spuštena s V(G) 11 na 6 i MI je porastao s 52 na 60, jer se uslovi sada čitaju kroz imena pomoćnih metoda. U Debug buildu JeSlobodan5 je sporija od JeSlobodan4 (952 prema 707 ms), jer se pozivi malih metoda ne ugrađuju (inlining). U Release buildu, gdje JIT ugrađuje male metode, JeSlobodan5 je najbrža verzija (47 ms), pa refaktoring u stvarnoj aplikaciji ne košta brzinu.
