using System.Globalization;
using SmartHairSalonApp.Models;

namespace SmartHairSalonApp.Services
{
    /// <summary>
    /// Provjera termina rezervacije: format termina, radno vrijeme salona i da li je termin slobodan.
    /// Primjer ispravnog termina: "15.06.2026 u 14:00".
    /// </summary>
    public static class TerminServis
    {
        public const string FormatTermina = "dd.MM.yyyy 'u' HH:mm";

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

        /// <summary>
        /// Vraca datum i vrijeme termina, ili null ako termin nije u ispravnom formatu
        /// ili nije u radno vrijeme salona (nedjelja, praznik, prije 08:00, zavrsava poslije 20:00,
        /// ne pocinje na puni sat ili pola sata).
        /// </summary>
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

        /// <summary>Termin je u buducnosti samo ako je poslije trenutka "sada".</summary>
        public static bool JeUBuducnosti(DateTime termin, DateTime sada) => termin > sada;

        /// <summary>
        /// Termin je slobodan ako se ne preklapa ni sa jednom rezervacijom iste usluge koja zauzima termin.
        /// Preklapanje: razlika izmedju dva termina je manja od trajanja termina (60 min).
        /// Prazne rezervacije i rezervacije sa neispravnim terminom se preskacu.
        /// </summary>
        public static bool JeSlobodan(List<Rezervacija> rezervacije, int uslugaId, DateTime termin)
        {
            if (rezervacije == null || rezervacije.Count == 0)
            {
                return true;
            }

            foreach (var r in rezervacije)
            {
                if (r == null || r.UslugaId != uslugaId)
                {
                    continue;
                }

                if (!ZauzimaTermin(r.StatusRezervacije))
                {
                    continue;
                }

                DateTime? zauzet = Parsiraj(r.ZeljeniTermin);
                if (zauzet == null)
                {
                    continue;
                }

                double razlikaMin = Math.Abs((zauzet.Value - termin).TotalMinutes);
                if (razlikaMin < TrajanjeTerminaMin)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Odbijena rezervacija ne zauzima termin; u obradi i potvrdjena zauzimaju.</summary>
        public static bool ZauzimaTermin(StatusRezervacije status) =>
            status == StatusRezervacije.UObradi || status == StatusRezervacije.Potvrdjena;
    }
}
