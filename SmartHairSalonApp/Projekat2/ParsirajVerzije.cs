using System.Collections.Concurrent;
using System.Globalization;
using SmartHairSalonApp.Controllers;
using SmartHairSalonApp.Models;
using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Projekat2
{
    /// <summary>
    /// Aisa Becic – verzije metode TerminServis.Parsiraj (projekat 2).
    /// Parsiraj2 = tuning tehnika 1, Parsiraj3 = tehnika 2, Parsiraj4 = tehnika 3, Parsiraj5 = refaktoring.
    /// Svaka nova verzija je kopija prethodne + JEDNA izmjena.
    /// Pocetna verzija ostaje u Services/TerminServis.cs.
    /// </summary>
    public static class ParsirajVerzije
    {
        // =====================================================================
        // Parsiraj2 – tehnika 1: manje posla u petlji (Minimizing the work inside loops)
        // Izmjena: vrijeme.Day i vrijeme.Month se racunaju JEDNOM, prije petlje.
        // U pocetnoj verziji se racunaju u svakom prolazu (6 puta), a svaki put
        // se datum iznova izracunava iz broja tickova. U petlji se prvo poredi mjesec,
        // jer se rjedje poklapa, pa se drugi uslov rjedje racuna.
        // =====================================================================
        public static DateTime? Parsiraj2(string termin)
        {
            if (string.IsNullOrWhiteSpace(termin))
            {
                return null;
            }

            bool ispravan = DateTime.TryParseExact(termin.Trim(), TerminServis.FormatTermina,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime vrijeme);
            if (!ispravan)
            {
                return null;
            }

            if (vrijeme.DayOfWeek == DayOfWeek.Sunday)
            {
                return null;
            }

            int dan = vrijeme.Day;          // NOVO: izracunato jednom
            int mjesec = vrijeme.Month;     // NOVO: izracunato jednom
            foreach (var praznik in TerminServis.Praznici)
            {
                if (mjesec == praznik.Mjesec && dan == praznik.Dan)
                {
                    return null;
                }
            }

            int pocetakMin = vrijeme.Hour * 60 + vrijeme.Minute;
            if (pocetakMin < TerminServis.PocetakRadaMin || pocetakMin + TerminServis.TrajanjeTerminaMin > TerminServis.KrajRadaMin)
            {
                return null;
            }

            if (pocetakMin % TerminServis.KorakTerminaMin != 0)
            {
                return null;
            }

            return vrijeme;
        }

        // =====================================================================
        // Parsiraj3 – tehnika 2: tabela umjesto petlje (Substitute table lookups)
        // Izmjena: praznici su unaprijed spremljeni u HashSet kao broj mjesec*100 + dan
        // (npr. 25.11. = 1125). Umjesto petlje kroz 6 praznika ide jedna provjera Contains.
        // Petlja i uslov && nestaju, pa V(G) pada sa 10 na 8.
        // =====================================================================
        private static readonly HashSet<int> PrazniciKljucevi = new() { 101, 102, 301, 501, 502, 1125 };

        public static DateTime? Parsiraj3(string termin)
        {
            if (string.IsNullOrWhiteSpace(termin))
            {
                return null;
            }

            bool ispravan = DateTime.TryParseExact(termin.Trim(), TerminServis.FormatTermina,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime vrijeme);
            if (!ispravan)
            {
                return null;
            }

            if (vrijeme.DayOfWeek == DayOfWeek.Sunday)
            {
                return null;
            }

            int dan = vrijeme.Day;
            int mjesec = vrijeme.Month;
            if (PrazniciKljucevi.Contains(mjesec * 100 + dan))   // NOVO: umjesto petlje
            {
                return null;
            }

            int pocetakMin = vrijeme.Hour * 60 + vrijeme.Minute;
            if (pocetakMin < TerminServis.PocetakRadaMin || pocetakMin + TerminServis.TrajanjeTerminaMin > TerminServis.KrajRadaMin)
            {
                return null;
            }

            if (pocetakMin % TerminServis.KorakTerminaMin != 0)
            {
                return null;
            }

            return vrijeme;
        }

        // =====================================================================
        // Parsiraj4 – tehnika 3: oprez sa sistemskim rutinama (Be wary of system routines)
        // Izmjena: DateTime.TryParseExact je opsta i spora metoda (podrzava mnogo formata i kultura).
        // Nas format je uvijek isti, "dd.MM.yyyy u HH:mm" (18 znakova), pa se termin cita rucno:
        // provjere se znakovi na fiksnim pozicijama i procitaju cifre. Brze je, ali ima vise uslova,
        // pa je V(G) veci, a indeks odrzavanja manji. To se popravlja refaktoringom (Parsiraj5).
        // =====================================================================
        public static DateTime? Parsiraj4(string termin)
        {
            if (string.IsNullOrWhiteSpace(termin))
            {
                return null;
            }

            // NOVO: rucno citanje umjesto TryParseExact
            string s = termin.Trim();
            if (s.Length != 18 || s[2] != '.' || s[5] != '.' || s[10] != ' ' || s[11] != 'u' || s[12] != ' ' || s[15] != ':')
            {
                return null;
            }

            int dan = Broj(s, 0, 2), mjesec = Broj(s, 3, 2), godina = Broj(s, 6, 4);
            int sat = Broj(s, 13, 2), minuta = Broj(s, 16, 2);
            if (mjesec < 1 || mjesec > 12 || godina < 1 || dan < 1 || dan > DateTime.DaysInMonth(godina, mjesec)
                || sat < 0 || sat > 23 || minuta < 0 || minuta > 59)
            {
                return null;
            }

            var vrijeme = new DateTime(godina, mjesec, dan, sat, minuta, 0);

            if (vrijeme.DayOfWeek == DayOfWeek.Sunday)
            {
                return null;
            }

            if (PrazniciKljucevi.Contains(mjesec * 100 + dan))
            {
                return null;
            }

            int pocetakMin = sat * 60 + minuta;
            if (pocetakMin < TerminServis.PocetakRadaMin || pocetakMin + TerminServis.TrajanjeTerminaMin > TerminServis.KrajRadaMin)
            {
                return null;
            }

            if (pocetakMin % TerminServis.KorakTerminaMin != 0)
            {
                return null;
            }

            return vrijeme;
        }

        // Pomocna metoda za Parsiraj4: broj od "duzina" cifara pocevsi od pozicije "od",
        // ili -1 ako neki znak nije cifra.
        private static int Broj(string s, int od, int duzina)
        {
            int rezultat = 0;
            for (int i = od; i < od + duzina; i++)
            {
                if (s[i] < '0' || s[i] > '9')
                {
                    return -1;
                }
                rezultat = rezultat * 10 + (s[i] - '0');
            }
            return rezultat;
        }

        // =====================================================================
        // Parsiraj5 – REFAKTORING verzije Parsiraj4 (Korak 4)
        // Ponasanje je isto kao u Parsiraj4, samo je kod podijeljen na male metode sa jasnim imenima:
        //   ProcitajTermin         – izdvajanje metode (rucno citanje teksta)
        //   ImaIspravneSeparatore  – slozen algoritam zamijenjen jednostavnijim (tabela pozicija)
        //   JeIspravanDatum,
        //   JeIspravnoVrijeme,
        //   JeRadniDan,
        //   JeURadnomVremenu       – slozeni uslovi premjesteni u bool metode sa jasnim imenom
        //   konstante umjesto brojeva 18, 2, 5, 10, 13, 16, 60 – magicni broj u imenovanu konstantu
        // =====================================================================
        private const string ObrazacTermina = "00.00.0000 u 00:00";        // izgled ispravnog termina
        private static readonly int[] PozicijeSeparatora = { 2, 5, 10, 11, 12, 15 };
        private const int PozicijaDana = 0;
        private const int PozicijaMjeseca = 3;
        private const int PozicijaGodine = 6;
        private const int PozicijaSata = 13;
        private const int PozicijaMinute = 16;
        private const int MinutaUSatu = 60;

        public static DateTime? Parsiraj5(string termin)
        {
            DateTime? vrijeme = ProcitajTermin(termin);
            if (vrijeme == null || !JeRadniDan(vrijeme.Value) || !JeURadnomVremenu(vrijeme.Value))
            {
                return null;
            }

            return vrijeme;
        }

        // Cita tekst "dd.MM.yyyy u HH:mm" i vraca datum, ili null ako tekst nije ispravan.
        private static DateTime? ProcitajTermin(string termin)
        {
            if (string.IsNullOrWhiteSpace(termin))
            {
                return null;
            }

            string s = termin.Trim();
            if (!ImaIspravneSeparatore(s))
            {
                return null;
            }

            int dan = Broj(s, PozicijaDana, 2);
            int mjesec = Broj(s, PozicijaMjeseca, 2);
            int godina = Broj(s, PozicijaGodine, 4);
            int sat = Broj(s, PozicijaSata, 2);
            int minuta = Broj(s, PozicijaMinute, 2);
            if (!JeIspravanDatum(dan, mjesec, godina) || !JeIspravnoVrijeme(sat, minuta))
            {
                return null;
            }

            return new DateTime(godina, mjesec, dan, sat, minuta, 0);
        }

        // Tekst mora imati 18 znakova, a tacke, razmaci, "u" i dvotacka moraju biti na mjestu kao u obrascu.
        private static bool ImaIspravneSeparatore(string s)
        {
            if (s.Length != ObrazacTermina.Length)
            {
                return false;
            }

            foreach (int pozicija in PozicijeSeparatora)
            {
                if (s[pozicija] != ObrazacTermina[pozicija])
                {
                    return false;
                }
            }

            return true;
        }

        private static bool JeIspravanDatum(int dan, int mjesec, int godina) =>
            mjesec >= 1 && mjesec <= 12 && godina >= 1 && dan >= 1 && dan <= DateTime.DaysInMonth(godina, mjesec);

        private static bool JeIspravnoVrijeme(int sat, int minuta) =>
            sat >= 0 && sat <= 23 && minuta >= 0 && minuta <= 59;

        // Salon ne radi nedjeljom i na praznike.
        private static bool JeRadniDan(DateTime vrijeme) =>
            vrijeme.DayOfWeek != DayOfWeek.Sunday && !PrazniciKljucevi.Contains(vrijeme.Month * 100 + vrijeme.Day);

        // Termin pocinje od 08:00, zavrsava do 20:00 i pocinje na pun sat ili pola sata.
        private static bool JeURadnomVremenu(DateTime vrijeme)
        {
            int pocetakMin = vrijeme.Hour * MinutaUSatu + vrijeme.Minute;
            return pocetakMin >= TerminServis.PocetakRadaMin
                && pocetakMin + TerminServis.TrajanjeTerminaMin <= TerminServis.KrajRadaMin
                && pocetakMin % TerminServis.KorakTerminaMin == 0;
        }
    }
}
