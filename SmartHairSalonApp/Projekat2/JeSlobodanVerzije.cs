using System.Collections.Concurrent;
using System.Globalization;
using SmartHairSalonApp.Controllers;
using SmartHairSalonApp.Models;
using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Projekat2
{
    /// <summary>
    /// Fatima El Karim – verzije metode TerminServis.JeSlobodan (projekat 2).
    /// JeSlobodan2 = tuning tehnika 1, JeSlobodan3 = tehnika 2, JeSlobodan4 = tehnika 3, JeSlobodan5 = refaktoring.
    /// Svaka nova verzija je kopija prethodne + JEDNA izmjena.
    /// Pocetna verzija ostaje u Services/TerminServis.cs.
    /// </summary>
    public static class JeSlobodanVerzije
    {
        // ===== Verzija 2 – tehnika 1: jeftin test prije skupog (Order tests by frequency) =====
        // Parsiranje teksta (TryParseExact) je skupo, a vecina rezervacija je drugog dana.
        // Zato se prvo uporedi samo datum kao tekst, a parsiraju se samo rezervacije istog dana.
        // Ispravno je jer termin ne prelazi ponoc (salon radi od 08 do 20).
        public static bool JeSlobodan2(List<Rezervacija> rezervacije, int uslugaId, DateTime termin)
        {
            if (rezervacije == null || rezervacije.Count == 0)
            {
                return true;
            }

            string datum = termin.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture); // NOVO

            foreach (var r in rezervacije)
            {
                if (r == null || r.UslugaId != uslugaId)
                {
                    continue;
                }

                if (!TerminServis.ZauzimaTermin(r.StatusRezervacije))
                {
                    continue;
                }

                // NOVO: rezervacija drugog dana se preskace bez parsiranja
                if (r.ZeljeniTermin == null || !r.ZeljeniTermin.TrimStart().StartsWith(datum, StringComparison.Ordinal))
                {
                    continue;
                }

                DateTime? zauzet = TerminServis.Parsiraj(r.ZeljeniTermin);
                if (zauzet == null)
                {
                    continue;
                }

                double razlikaMin = Math.Abs((zauzet.Value - termin).TotalMinutes);
                if (razlikaMin < TerminServis.TrajanjeTerminaMin)
                {
                    return false;
                }
            }

            return true;
        }

        // ===== Verzija 3 – tehnika 2: kesiranje (Use caching) =====
        // Isti tekst termina se parsira samo prvi put, a poslije se rezultat uzima iz kesa.
        // ConcurrentDictionary jer aplikaciju koristi vise ljudi u isto vrijeme.
        private static readonly ConcurrentDictionary<string, DateTime?> KesTermina = new();

        public static bool JeSlobodan3(List<Rezervacija> rezervacije, int uslugaId, DateTime termin)
        {
            if (rezervacije == null || rezervacije.Count == 0)
            {
                return true;
            }

            string datum = termin.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

            foreach (var r in rezervacije)
            {
                if (r == null || r.UslugaId != uslugaId)
                {
                    continue;
                }

                if (!TerminServis.ZauzimaTermin(r.StatusRezervacije))
                {
                    continue;
                }

                if (r.ZeljeniTermin == null || !r.ZeljeniTermin.TrimStart().StartsWith(datum, StringComparison.Ordinal))
                {
                    continue;
                }

                DateTime? zauzet = KesTermina.GetOrAdd(r.ZeljeniTermin, TerminServis.Parsiraj); // NOVO
                if (zauzet == null)
                {
                    continue;
                }

                double razlikaMin = Math.Abs((zauzet.Value - termin).TotalMinutes);
                if (razlikaMin < TerminServis.TrajanjeTerminaMin)
                {
                    return false;
                }
            }

            return true;
        }

        // ===== Verzija 4 – tehnika 3: bez nove memorije (datum na steku) =====
        // Isti posao kao u verziji 3, ali datum vise nije novi string na heapu,
        // nego niz od 10 znakova na steku (stackalloc), pa poziv ne alocira memoriju.
        public static bool JeSlobodan4(List<Rezervacija> rezervacije, int uslugaId, DateTime termin)
        {
            if (rezervacije == null || rezervacije.Count == 0)
            {
                return true;
            }

            Span<char> datum = stackalloc char[10]; // NOVO
            termin.TryFormat(datum, out _, "dd.MM.yyyy", CultureInfo.InvariantCulture);
            ReadOnlySpan<char> datumTekst = datum;

            foreach (var r in rezervacije)
            {
                if (r == null || r.UslugaId != uslugaId)
                {
                    continue;
                }

                if (!TerminServis.ZauzimaTermin(r.StatusRezervacije))
                {
                    continue;
                }

                // NOVO: poredjenje preko Span-a, bez pravljenja novih stringova
                if (r.ZeljeniTermin == null || !r.ZeljeniTermin.AsSpan().TrimStart().StartsWith(datumTekst, StringComparison.Ordinal))
                {
                    continue;
                }

                DateTime? zauzet = KesTermina.GetOrAdd(r.ZeljeniTermin, TerminServis.Parsiraj);
                if (zauzet == null)
                {
                    continue;
                }

                double razlikaMin = Math.Abs((zauzet.Value - termin).TotalMinutes);
                if (razlikaMin < TerminServis.TrajanjeTerminaMin)
                {
                    return false;
                }
            }

            return true;
        }

        // JeSlobodan5 (refaktoring) dolazi u Koraku 4.
    }
}
