# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Aiša Bečić
* **Broj indeksa:** 19511
* **Tim / Grupa:** Grupa 5, Tim 4
* **Analizirana metoda:** `TerminServis.Parsiraj()`

---

## 0. Proširenje metode

**Razlog odabira.** Metodu `Parsiraj` sam napisala kroz TDD ciklus 3 u 1. dijelu projekta, pa je dobro poznajem. Ne zavisi od baze podataka, pa se može pozvati veliki broj puta za mjerenje vremena i memorije. Najkompleksnije metode aplikacije (`RezervacijaController.Edit`, `OznaciSveKaoProcitane`) nemaju petlje ni računanje i rade sa bazom, pa nisu pogodne.

**Kakva je bila prije.** Početna metoda je imala V(G) = 3: provjeravala je samo da li je tekst prazan i da li je u formatu `dd.MM.yyyy u HH:mm`. Zato je prihvatala i termin u nedjelju u 03:00.

**Šta sam dodala.** Termin sada mora biti i u radno vrijeme salona, inače metoda vraća `null`:

- nedjeljom salon ne radi,
- na državne praznike BiH (1. i 2. 1., 1. 3., 1. i 2. 5., 25. 11.) salon ne radi; praznici su u nizu `Praznici` i provjeravaju se **petljom**,
- termin počinje najranije u 08:00 i mora završiti do 20:00, jer traje 60 minuta (**računanje** `pocetakMin = sat * 60 + minuta`),
- termin počinje na pun sat ili pola sata (**računanje** `pocetakMin % 30`).

Svih 248 testova iz 1. dijela i dalje prolazi. Konstante koje metoda koristi:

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

Proširena metoda (oznake D1–D9 su odluke iz poglavlja 1):

```csharp
public static DateTime? Parsiraj(string termin)
{
    if (string.IsNullOrWhiteSpace(termin))                       // D1
    {
        return null;
    }

    bool ispravan = DateTime.TryParseExact(termin.Trim(), FormatTermina,
        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime vrijeme);
    if (!ispravan)                                                // D2
    {
        return null;
    }

    if (vrijeme.DayOfWeek == DayOfWeek.Sunday)                    // D3
    {
        return null;
    }

    foreach (var praznik in Praznici)                             // D4
    {
        if (vrijeme.Day == praznik.Dan && vrijeme.Month == praznik.Mjesec)   // D5, D6
        {
            return null;
        }
    }

    int pocetakMin = vrijeme.Hour * 60 + vrijeme.Minute;
    if (pocetakMin < PocetakRadaMin || pocetakMin + TrajanjeTerminaMin > KrajRadaMin)   // D7, D8
    {
        return null;
    }

    if (pocetakMin % KorakTerminaMin != 0)                        // D9
    {
        return null;
    }

    return vrijeme;
}
```

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** 12ec9d4

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 10 | 10 | Identično |
| **Broj linija koda (LOC)** | - | 45 (izvršnih 16) | - |
| **Indeks održavanja (MI)** | - | 54 | - |
| **Dubina nasljeđivanja / Coupling** | - | Coupling 8 | Dubina nasljeđivanja se ne računa za metodu |

Ručni proračun: E − N + 2 = 25 − 17 + 2 = 10; broj odluka + 1 = 9 + 1 = 10; broj regija = 10.

| Oznaka | Odluka |
|---|---|
| D1 | `string.IsNullOrWhiteSpace(termin)` |
| D2 | `!ispravan` |
| D3 | `vrijeme.DayOfWeek == DayOfWeek.Sunday` |
| D4 | `foreach (var praznik in Praznici)` |
| D5, D6 | `vrijeme.Day == praznik.Dan`, `vrijeme.Month == praznik.Mjesec` |
| D7, D8 | `pocetakMin < PocetakRadaMin`, `pocetakMin + TrajanjeTerminaMin > KrajRadaMin` |
| D9 | `pocetakMin % KorakTerminaMin != 0` |

### 1.2. Kontrolni graf i IDE Code Metrics

* **Rukom nacrtan kontrolni graf (CFG):**

![Kontrolni graf](../dodatak_izvjestaju/aisa_becic/aisa_graf.png)

* **Screenshot IDE Code Metrics alata:**

![Code Metrics prije](../dodatak_izvjestaju/aisa_becic/aisa_metrics_prije.png)

* **Raspisane putanje u kontrolom grafu:**

Petlja ima stalno 6 prolaza (niz od 6 praznika), pa je naveden skup od V(G) = 10 nezavisnih puteva. Zapis `[7 → 8]×6` znači 6 prolaza petlje u kojima se dan ne poklapa ni sa jednim praznikom.

| Put | Čvorovi |
|---|---|
| P1 | 1 → 2 → 17 |
| P2 | 1 → 3 → 4 → 17 |
| P3 | 1 → 3 → 5 → 6 → 17 |
| P4 | 1 → 3 → 5 → 7 → 8 → 9 → 10 → 17 |
| P5 | 1 → 3 → 5 → 7 → 8 → 9 → 7 → 8 → 7 → 8 → 9 → 7 → 8 → 9 → 7 → 8 → 7 → 8 → 7 → 11 → 12 → 14 → 16 → 17 |
| P6 | 1 → 3 → 5 → [7 → 8]×5 → 7 → 8 → 9 → 10 → 17 |
| P7 | 1 → 3 → 5 → [7 → 8]×6 → 7 → 11 → 13 → 17 |
| P8 | 1 → 3 → 5 → [7 → 8]×6 → 7 → 11 → 12 → 13 → 17 |
| P9 | 1 → 3 → 5 → [7 → 8]×6 → 7 → 11 → 12 → 14 → 15 → 17 |
| P10 | 1 → 3 → 5 → [7 → 8]×6 → 7 → 11 → 12 → 14 → 16 → 17 |

Put 7 → 11 bez ijednog prolaza petlje nije moguć, jer niz `Praznici` uvijek ima 6 elemenata.

### 1.3. Diskusija kvaliteta koda

V(G) = 10 je na granici koju McCabe preporučuje za jednu metodu, pa je za osnovne puteve potrebno 10 testnih slučajeva. MI = 54 je u zelenom rasponu, ali ga snižavaju broj odluka i dužina metode (45 linija). Metoda je dobro testabilna jer je statička, ne koristi bazu i rezultat zavisi samo od ulaznog teksta.

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** e9ca9dc

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

Testovi su u fajlu `SmartHairSalonApp.Tests/Projekat2/ParsirajWhiteBoxTests.cs`. U tabeli je izostavljen prefiks `Parsiraj_` iz naziva testova.

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / | PrazanTekst_VracaNull, TekstNijeUFormatu_VracaNull, Nedjelja_VracaNull, NovaGodina_VracaNull, PrijeOtvaranja_VracaNull, NijeNaPunSatIliPola_VracaNull, IspravanTermin_VracaDatumIVrijeme |
| **Branch (Decision) coverage** | Da | / | sve iznad + ZavrsavaPoslijeZatvaranja_VracaNull, PrviTerminUDan_VracaDatumIVrijeme, ZadnjiTerminUDan_VracaDatumIVrijeme |
| **Condition coverage** | Da | Primijenjeno na D1, D5/D6 i D7/D8 | TerminJeNull_VracaNull, PrazanTekst_VracaNull, DanSePoklapaAMjesecNe_VracaDatumIVrijeme, NovaGodina_VracaNull, PrijeOtvaranja_VracaNull, ZavrsavaPoslijeZatvaranja_VracaNull, IspravanTermin_VracaDatumIVrijeme |
| **MCDC coverage** | Da | Kombinacije koje kratkospojna evaluacija (&& i \|\|) preskače nisu izvodive | D5/D6: NovaGodina (T,T), DanSePoklapaAMjesecNe (T,F), IspravanTermin (F,–). D7/D8: PrijeOtvaranja (T,–), ZavrsavaPoslijeZatvaranja (F,T), IspravanTermin (F,F) |
| **Loop coverage** | Da | Niz ima stalno 6 praznika, pa 0 prolaza nije moguće | NovaGodina (izlaz u 1. prolazu), PraznikRada_VracaNull (4. prolaz), DanDrzavnosti_VracaNull (6. prolaz), IspravanTermin (svih 6 prolaza) |
| **Data flow coverage** | Da | Pokriveni svi def-use parovi za `termin`, `ispravan`, `vrijeme`, `praznik` i `pocetakMin` | TekstNijeUFormatu (`ispravan`), Nedjelja i NovaGodina (`vrijeme`, `praznik`), PrijeOtvaranja, ZavrsavaPoslijeZatvaranja, NijeNaPunSatIliPola (`pocetakMin`), IspravanTermin (`vrijeme` u `return`) |
| **Path coverage** | Da (osnovni putevi) | Potpuna pokrivenost puteva nije praktična zbog petlje; pokriveno svih 10 osnovnih puteva | TC-01, TC-03, TC-04, TC-05, TC-12, TC-14, TC-06, TC-07, TC-08, TC-09 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Parsiraj_PrazanTekst_VracaNull` | `""` | `null` | `1 -> 2 -> 17` (P1) |
| **TC-02** | `Parsiraj_TerminJeNull_VracaNull` | `null` | `null` | `1 -> 2 -> 17` (P1) |
| **TC-03** | `Parsiraj_TekstNijeUFormatu_VracaNull` | `"abc"` | `null` | `1 -> 3 -> 4 -> 17` (P2) |
| **TC-04** | `Parsiraj_Nedjelja_VracaNull` | `"14.06.2026 u 10:00"` | `null` | `1 -> 3 -> 5 -> 6 -> 17` (P3) |
| **TC-05** | `Parsiraj_NovaGodina_VracaNull` | `"01.01.2027 u 10:00"` | `null` | `1 -> 3 -> 5 -> 7 -> 8 -> 9 -> 10 -> 17` (P4) |
| **TC-06** | `Parsiraj_PrijeOtvaranja_VracaNull` | `"15.06.2026 u 07:30"` | `null` | `1 -> 3 -> 5 -> [7 -> 8]×6 -> 7 -> 11 -> 13 -> 17` (P7) |
| **TC-07** | `Parsiraj_ZavrsavaPoslijeZatvaranja_VracaNull` | `"15.06.2026 u 19:30"` | `null` | `1 -> 3 -> 5 -> [7 -> 8]×6 -> 7 -> 11 -> 12 -> 13 -> 17` (P8) |
| **TC-08** | `Parsiraj_NijeNaPunSatIliPola_VracaNull` | `"15.06.2026 u 14:15"` | `null` | `1 -> 3 -> 5 -> [7 -> 8]×6 -> 7 -> 11 -> 12 -> 14 -> 15 -> 17` (P9) |
| **TC-09** | `Parsiraj_IspravanTermin_VracaDatumIVrijeme` | `"15.06.2026 u 14:00"` | `15.06.2026 14:00` | `1 -> 3 -> 5 -> [7 -> 8]×6 -> 7 -> 11 -> 12 -> 14 -> 16 -> 17` (P10) |
| **TC-10** | `Parsiraj_PrviTerminUDan_VracaDatumIVrijeme` | `"15.06.2026 u 08:00"` | `15.06.2026 08:00` | kao P10, D7 netačno na granici |
| **TC-11** | `Parsiraj_ZadnjiTerminUDan_VracaDatumIVrijeme` | `"15.06.2026 u 19:00"` | `15.06.2026 19:00` | kao P10, D8 netačno na granici |
| **TC-12** | `Parsiraj_DanSePoklapaAMjesecNe_VracaDatumIVrijeme` | `"01.06.2026 u 10:00"` | `01.06.2026 10:00` | P5 (D5 tačno, D6 netačno) |
| **TC-13** | `Parsiraj_PraznikRada_VracaNull` | `"01.05.2026 u 10:00"` | `null` | `1 -> 3 -> 5 -> 7 -> 8 -> 9 -> 7 -> 8 -> 7 -> 8 -> 9 -> 7 -> 8 -> 9 -> 10 -> 17` |
| **TC-14** | `Parsiraj_DanDrzavnosti_VracaNull` | `"25.11.2026 u 10:00"` | `null` | P6 (izlaz u 6. prolazu) |

Zapis `[7 -> 8]×6` znači 6 prolaza petlje u kojima se dan ne poklapa ni sa jednim praznikom.

Test `SveVerzije_DajuIstiRezultatKaoPocetna` (21 ulaz) dodatno provjerava da `Parsiraj2`–`Parsiraj5` vraćaju isti rezultat kao početna metoda (test je dodan u commitu 0359c07).

### 2.3. Dokaz izvršavanja i pokrivenosti

Svih 14 white box testova prolazi, zajedno sa svim testovima iz 1. dijela. Prema Fine Code Coverage, klasa `TerminServis`, u kojoj je metoda `Parsiraj`, ima 100% pokrivenost linija (56/56) i 100% pokrivenost grana (36/36). Klasa `ParsirajVerzije` (Parsiraj2–Parsiraj5) ima 100% pokrivenost linija (144/144) i 99,1% pokrivenost grana (121/122).

**Screenshot Test Runner-a i Code Coverage alata:**

![Testovi](../dodatak_izvjestaju/aisa_becic/aisa_testovi.png)

![Code Coverage](../dodatak_izvjestaju/aisa_becic/aisa_coverage.png)

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** vlastita funkcija `Mjerenje.Izmjeri` (Stopwatch i `GC.GetAllocatedBytesForCurrentThread`), 1.000.000 poziva po verziji, Debug; prikazana je srednja vrijednost od 3 pokretanja.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | 12ec9d4 | Početno stanje metode | 246 ms | 0 KB | 10 | 54 |
| **1. Manje posla u petlji** | 1468869 | `vrijeme.Day` i `vrijeme.Month` se računaju jednom prije petlje, a ne u svakom od 6 prolaza. | 217 ms | 0 KB | 10 | 53 |
| **2. Tabela umjesto petlje** | 1468869 | Petlja kroz praznike zamijenjena je provjerom u `HashSet<int>` (ključ mjesec·100 + dan). | 160 ms | 0 KB | 8 | 54 |
| **3. Oprez sa sistemskim rutinama** | 1468869 | `DateTime.TryParseExact` zamijenjen je ručnim čitanjem cifara na fiksnim pozicijama. | 93 ms | 0 KB | 23 | 47 |

Sve tri verzije (`Parsiraj2`, `Parsiraj3`, `Parsiraj4`) su posebne metode u `SmartHairSalonApp/Projekat2/ParsirajVerzije.cs`, dodane u istom commitu.

| Verzija | 1. (ms) | 2. (ms) | 3. (ms) |
|---|---|---|---|
| Parsiraj (početna) | 271 | 246 | 246 |
| Parsiraj2 | 373 | 217 | 212 |
| Parsiraj3 | 207 | 160 | 155 |
| Parsiraj4 | 93 | 119 | 93 |

![Mjerenje](../dodatak_izvjestaju/aisa_becic/aisa_mjerenje.png)

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** 1468869

Tuningom je vrijeme smanjeno s 246 ms na 93 ms, odnosno metoda je oko 2,6 puta brža. Memorija je u svim verzijama 0 KB, jer su `DateTime` i `DateTime?` strukture, pa metoda ne pravi objekte na heapu. V(G) ostaje 10 u Parsiraj2, pada na 8 u Parsiraj3 jer nestaju petlja i jedan `&&`, a raste na 23 u Parsiraj4 jer ručno čitanje teksta uvodi mnogo uslova. MI pada s 54 na 47 u Parsiraj4, jer najbrži kod ima najviše provjera i najteže se čita.

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** 2530d29

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Routine Level, stavka 1 – Extract a routine (razlog: A routine is too long) | Ručno čitanje teksta izdvojeno u `ProcitajTermin` |
| **2.** | Decompose Conditional | Statement Level, stavka 2 – Move a complex boolean expression into a well-named boolean function | Uvedene metode `JeIspravanDatum`, `JeIspravnoVrijeme`, `JeRadniDan` i `JeURadnomVremenu` |
| **3.** | Substitute Algorithm | Routine Level, stavka 4 – Substitute a simple algorithm for a complex algorithm (razlog: Code is duplicated) | Šest ponovljenih provjera znakova zamijenjeno obrascem `"00.00.0000 u 00:00"` i petljom u `ImaIspravneSeparatore` |
| **4.** | Replace Magic Number with Symbolic Constant | Data Level, stavka 1 – Replace a magic number with a named constant | Pozicije 0, 3, 6, 13, 16 i broj 60 postaju konstante (`PozicijaDana`, …, `MinutaUSatu`) |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 23 | 4 | −19 |
| **Broj linija koda (LOC)** | 54 | 10 | −44 |
| **Indeks održavanja (MI)** | 47 | 73 | +26 |

Ručni proračun V(G) se poklapa s Code Metrics za sve verzije. Pomoćne metode (V(G), MI): `ProcitajTermin` (5, 57), `ImaIspravneSeparatore` (4, 69), `JeIspravanDatum` (5, 86), `JeIspravnoVrijeme` (4, 88), `JeRadniDan` (2, 86), `JeURadnomVremenu` (3, 78), `Broj` (4, 66).

**Screenshot finalnog stanja Code Metrics alata:**

![Code Metrics poslije](../dodatak_izvjestaju/aisa_becic/aisa_metrics_poslije.png)

Vrijeme poslije refaktoringa (1.000.000 poziva, 3 pokretanja):

| Verzija | 1. (ms) | 2. (ms) | 3. (ms) | Srednja (ms) | Memorija (KB) |
| :--- | :---: | :---: | :---: | :---: | :---: |
| Parsiraj4 | 105 | 93 | 93 | 93 | 0 |
| Parsiraj5 | 175 | 132 | 132 | 132 | 0 |

### 4.3. Zaključak o refaktoringu

Refaktoringom je glavna metoda postala kratka i čitljiva, jer pomoćne metode imenom objašnjavaju šta provjeravaju. Njen V(G) je pao s 23 na 4, a MI porastao s 47 na 73. Parsiraj5 je oko 40% sporija od Parsiraj4 zbog poziva više malih metoda, ali je i dalje oko 1,9 puta brža od početne verzije.
