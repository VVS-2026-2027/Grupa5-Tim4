# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Dželila Hodžić
* **Broj indeksa:** 19500
* **Tim / Grupa:** Grupa 5, Tim 4
* **Analizirana metoda:** `SkladisteServis.NedostajuciProizvodi()`

> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

**Razlog odabira.** Metodu `NedostajuciProizvodi` sam napisala kroz TDD ciklus 2 u 1. dijelu projekta, pa je dobro poznajem. Ne zavisi od baze podataka, jer korpu i proizvode prima kroz parametre, pa se može pozvati veliki broj puta za mjerenje vremena i memorije.

**Kakva je bila prije.** Metoda, koju poziva `ZavrsiNarudzbu`, svaku je stavku korpe zasebno poredila sa zalihom. Ako se isti proizvod u korpi pojavio dva puta (2 + 2 komada, a na stanju 3), javljala je da je sve u redu.

**Šta sam dodala:**

- LINQ upit sam zamijenila petljom `foreach` i dodala provjeru `korpa == null`,
- unutrašnju petlju koja za svaku stavku sabira količinu istog proizvoda iz cijele korpe,
- preskakanje praznih stavki i stavki s količinom 0 ili manje,
- dodavanje naziva u listu ako proizvod ne postoji ili je zbir veći od zalihe.

Pomoćna metoda `ImaNaStanju` više nije bila potrebna, pa je obrisana. Rezultat je i dalje lista naziva, pa stari testovi i dalje prolaze.

Proširena metoda (oznake D1–D9 su odluke iz poglavlja 1):

```csharp
public static List<string> NedostajuciProizvodi(
    List<StavkaKorpeViewModel> korpa, List<Proizvod> proizvodi)
{
    var nedostaju = new List<string>();
    if (korpa == null)                                            // D1
    {
        return nedostaju;
    }

    foreach (var stavka in korpa)                                 // D2
    {
        if (stavka == null || stavka.Kolicina <= 0)               // D3, D4
        {
            continue;
        }

        // ukupna kolicina istog proizvoda u cijeloj korpi
        int trazeno = 0;
        foreach (var s in korpa)                                  // D5
        {
            if (s != null && s.ProizvodId == stavka.ProizvodId)   // D6, D7
            {
                trazeno += s.Kolicina;
            }
        }

        var proizvod = proizvodi.FirstOrDefault(p => p.Id == stavka.ProizvodId);
        if (proizvod == null || trazeno > proizvod.Kolicina)      // D8, D9
        {
            nedostaju.Add(stavka.Naziv);
        }
    }

    return nedostaju;
}
```

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** 12ec9d4

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 10 | 10 | Identično |
| **Broj linija koda (LOC)** | - | 41 (izvršnih 15) | - |
| **Indeks održavanja (MI)** | - | 55 | - |
| **Dubina nasljeđivanja / Coupling** | - | Coupling 6 | Dubina nasljeđivanja se ne računa za metodu |

Ručni proračun: E − N + 2 = 25 − 17 + 2 = 10; broj odluka + 1 = 9 + 1 = 10; broj regija = 10.

| Oznaka | Odluka |
|---|---|
| D1 | `korpa == null` |
| D2 | vanjski `foreach` |
| D3, D4 | `stavka == null`, `stavka.Kolicina <= 0` |
| D5 | unutrašnji `foreach` |
| D6, D7 | `s != null`, `s.ProizvodId == stavka.ProizvodId` |
| D8, D9 | `proizvod == null`, `trazeno > proizvod.Kolicina` |

### 1.2. Kontrolni graf i IDE Code Metrics

* **Rukom nacrtan kontrolni graf (CFG):**

![Kontrolni graf](../dodatak_izvjestaju/dzelila_hodzic/dzelila_graf.png)

* **Screenshot IDE Code Metrics alata:**

![Code Metrics prije](../dodatak_izvjestaju/dzelila_hodzic/dzelila_metrics_prije.png)

* **Raspisane putanje u kontrolom grafu:**

Zbog petlji je ukupan broj puteva neograničen, pa je naveden skup od V(G) = 10 nezavisnih puteva.

| Put | Čvorovi |
|---|---|
| P1 | 1-2-3-17 |
| P2 | 1-2-4-16-17 |
| P3 | 1-2-4-5-4-16-17 |
| P4 | 1-2-4-5-6-4-16-17 |
| P5 | 1-2-4-5-6-7-8-9-10-11-8-12-13-15-4-16-17 |
| P6 | 1-2-4-5-6-7-8-9-10-11-8-12-13-14-15-4-16-17 |
| P7 | 1-2-4-5-6-7-8-9-10-11-8-12-13-14-4-16-17 |
| P8 | 1-2-4-5-4-5-6-7-8-9-8-9-10-11-8-12-13-14-4-16-17 |
| P9 | 1-2-4-5-6-7-8-9-10-11-8-9-10-8-12-13-14-4-5-6-7-8-9-10-8-9-10-11-8-12-13-14-4-16-17 |
| P10 | 1-2-4-5-6-7-8-9-10-11-8-9-10-11-8-12-13-14-15-4-5-6-7-8-9-10-11-8-9-10-11-8-12-13-14-15-4-16-17 |

Put 7-8-12 (unutrašnja petlja bez ijednog prolaza) nije moguć, jer korpa tada sadrži barem stavku koja se trenutno obrađuje.

### 1.3. Diskusija kvaliteta koda

V(G) = 10 pokazuje da metoda ima umjereno visoku složenost i da je za osnovne puteve potrebno 10 testnih slučajeva. MI = 55 je u zelenom rasponu, ali ga snižavaju ugniježđene petlje i složeni uslovi. Metoda je testabilna jer je statička i sve podatke prima kroz parametre.

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** efcf97e

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

Testovi su u fajlu `NedostajuciProizvodiWhiteBoxTests.cs`. `KorpaNull` u tabelama označava test `NedostajuciProizvodi_KorpaJeNull_VracaPraznuListu`.

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / | KorpaNull, WB_KolicinaNula, WB_NemaProizvoda |
| **Branch (Decision) coverage** | Da | / | KorpaNull, WB_StavkaNull, WB_KolicinaNula, WB_NullUzIspravnu, WB_DvaRazlicita, WB_NemaProizvoda, WB_DovoljnoNaStanju |
| **Condition coverage** | Da | Primijenjeno na D3/D4, D6/D7 i D8/D9 | WB_StavkaNull, WB_KolicinaNula, WB_NullUzIspravnu, WB_DvaRazlicita, WB_NemaProizvoda, WB_PremaloNaStanju, WB_DovoljnoNaStanju |
| **MCDC coverage** | Da | Kombinacije koje kratkospojna evaluacija (\|\| i &&) preskače nisu izvodive | WB_StavkaNull, WB_KolicinaNula, WB_NullUzIspravnu, WB_DvaRazlicita, WB_NemaProizvoda, WB_PremaloNaStanju, WB_DovoljnoNaStanju |
| **Loop coverage** | Da | Vanjska petlja: 0, 1, 2 i 5 prolaza. Unutrašnja: 1, 2 i 5; 0 prolaza nije moguće | WB_PraznaKorpa, WB_NemaProizvoda, WB_DvaRazlicita, WB_PetStavki |
| **Data flow coverage** | Da | Parovi za `trazeno`: 7→11, 11→11, 11→14. Par 7→14 nije izvodiv | WB_Duplikat, WB_DvaRazlicita, WB_PremaloNaStanju |
| **Path coverage** | Da (osnovni putevi) | Potpuna pokrivenost puteva nije moguća zbog petlji | TC-01 do TC-10 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

Stanje zaliha u testovima: Sampon (Id 1) = 2 komada, Gel (Id 2) = 5 komada.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `NedostajuciProizvodi_KorpaJeNull_VracaPraznuListu` | `korpa: null` | `prazna lista` | `1 -> 2 -> 3 -> 17` |
| **TC-02** | `WB_PraznaKorpa` | `korpa: []` | `prazna lista` | `1 -> 2 -> 4 -> 16 -> 17` |
| **TC-03** | `WB_StavkaNull` | `korpa: [null]` | `prazna lista` | `1 -> 2 -> 4 -> 5 -> 4 -> 16 -> 17` |
| **TC-04** | `WB_KolicinaNula` | `korpa: [Sampon 0]` | `prazna lista` | `1 -> 2 -> 4 -> 5 -> 6 -> 4 -> 16 -> 17` |
| **TC-05** | `WB_NemaProizvoda` | `korpa: [Maska (Id 99) 1]` | `["Maska"]` | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 8 -> 12 -> 13 -> 15 -> 4 -> 16 -> 17` |
| **TC-06** | `WB_PremaloNaStanju` | `korpa: [Sampon 3]` | `["Sampon"]` | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 8 -> 12 -> 13 -> 14 -> 15 -> 4 -> 16 -> 17` |
| **TC-07** | `WB_DovoljnoNaStanju` | `korpa: [Sampon 2]` | `prazna lista` | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 8 -> 12 -> 13 -> 14 -> 4 -> 16 -> 17` |
| **TC-08** | `WB_NullUzIspravnu` | `korpa: [null, Sampon 1]` | `prazna lista` | `1 -> 2 -> 4 -> 5 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 8 -> 9 -> 10 -> 11 -> 8 -> 12 -> 13 -> 14 -> 4 -> 16 -> 17` |
| **TC-09** | `WB_DvaRazlicita` | `korpa: [Sampon 1, Gel 1]` | `prazna lista` | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 8 -> 9 -> 10 -> 8 -> 12 -> 13 -> 14 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 8 -> 9 -> 10 -> 11 -> 8 -> 12 -> 13 -> 14 -> 4 -> 16 -> 17` |
| **TC-10** | `WB_Duplikat` | `korpa: [Sampon 2, Sampon 2]` | `["Sampon", "Sampon"]` | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 8 -> 9 -> 10 -> 11 -> 8 -> 12 -> 13 -> 14 -> 15 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 8 -> 9 -> 10 -> 11 -> 8 -> 12 -> 13 -> 14 -> 15 -> 4 -> 16 -> 17` |
| **TC-11** | `WB_PetStavki` | `korpa: 5 × [Gel 1]` | `prazna lista` | `vanjska i unutrašnja petlja po 5 prolaza` |

Test `SveVerzije_DajuIstiRezultat` dodatno provjerava da verzije 2–5 vraćaju isti rezultat kao početna metoda.

### 2.3. Dokaz izvršavanja i pokrivenosti

Nakon dodavanja white box testova prolazilo je svih 262 testa, a `SkladisteServis` ima 100% pokrivenost blokova i linija.

**Screenshot Test Runner-a i Code Coverage alata:**

![Test Explorer](../dodatak_izvjestaju/dzelila_hodzic/dzelila_testovi.png)

![Code Coverage](../dodatak_izvjestaju/dzelila_hodzic/dzelila_coverage.png)

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** vlastita funkcija `Mjerenje.Izmjeri`, 10 000 poziva po verziji; prikazan je prosjek vremena iz 3 pokretanja. Skladište ima 1000 proizvoda, a korpa 51 stavku.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline** | 12ec9d4 | Početno stanje metode | 1642 | 49 765 | 10 | 55 |
| **1. Pomoćni indeks** | 4f1a3d6 | Pretraga liste zamijenjena rječnikom Id → količina. | 370 | 222 656 | 11 | 54 |
| **2. Unaprijed izračunati rezultati** | 4f1a3d6 | Zbir po proizvodu računa se jednom, pa je uklonjena unutrašnja petlja. | 231 | 255 859 | 10 | 53 |
| **3. Lijeno izračunavanje** | 4f1a3d6 | U rječnik stanja ulaze samo proizvodi iz korpe. | 154 | 51 953 | 11 | 52 |

![Mjerenje](../dodatak_izvjestaju/dzelila_hodzic/dzelila_mjerenje.png)

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** 4f1a3d6

Tuningom je vrijeme smanjeno s 1642 ms na 154 ms, odnosno metoda je oko 10,7 puta brža. Verzije 2 i 3 troše znatno više memorije jer pri svakom pozivu prave rječnik sa svih 1000 proizvoda, dok verzija 4 troši približno kao početna. V(G) se mijenja između 10 i 11 jer se dodaju petlje i uslovi za izgradnju rječnika, a uklanja unutrašnja petlja. MI je pao s 55 na 52 jer ubrzanje donosi više koda i pomoćnih struktura.

## 4. Refaktoring

**Finalni Git commit hash:** 1a2f450

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Stavka 2 – A routine is too long | Sabiranje količina izdvojeno u `SaberiPoProizvodu` |
| **2.** | Extract Method | Stavka 2 – A routine is too long | Izgradnja rječnika stanja izdvojena u `NapraviIndeksStanja` |
| **3.** | Decompose Conditional | Stavka 2 – A routine is too long (složen uslov izdvojen iz metode) | Uvedena metoda `JeIspravnaStavka` |
| **4.** | Rename Variable | Nije izričito na listi (lista je otvorena); cilj je jasnije ime varijable | U pomoćnim metodama `s` i `p` postaju `stavkaKorpe` i `proizvod` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 11 | 6 | −5 |
| **Broj linija koda (LOC)** | 43 | 29 | −14 |
| **Indeks održavanja (MI)** | 52 | 59 | +7 |

Pomoćne metode: `SaberiPoProizvodu` (V(G) 3, MI 68), `NapraviIndeksStanja` (V(G) 3, MI 71), `JeIspravnaStavka` (V(G) 2, MI 89).

**Screenshot finalnog stanja Code Metrics alata:**

![Code Metrics poslije](../dodatak_izvjestaju/dzelila_hodzic/dzelila_metrics_poslije.png)

Vrijeme poslije refaktoringa (10 000 poziva, 3 naknadna pokretanja, u kojima su obje verzije mjerene zajedno):

| Verzija | 1. (ms) | 2. (ms) | 3. (ms) | Srednja (ms) | Memorija (KB) |
| :--- | :---: | :---: | :---: | :---: | :---: |
| NedostajuciProizvodi4 | 150 | 148 | 151 | 150 | 51 953 |
| NedostajuciProizvodi5 | 164 | 147 | 154 | 155 | 51 953 |

Razlika od 5 ms je unutar odstupanja između pokretanja, a memorija je ista.

![Mjerenje s verzijom 5](../dodatak_izvjestaju/dzelila_hodzic/dzelila_mjerenje_v5.png)

### 4.3. Zaključak o refaktoringu

Refaktoringom je glavna metoda postala kraća i čitljivija jer pomoćne metode imenom objašnjavaju šta rade. Njen V(G) je pao s 11 na 6, a MI porastao s 52 na 59. Ukupna složenost nije nestala, nego je raspoređena u manje dijelove koje je lakše razumjeti i održavati.
