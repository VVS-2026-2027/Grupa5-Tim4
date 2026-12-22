using System.Globalization;
using SmartHairSalonApp.Models;
using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Projekat2
{
    /// <summary>Fatima El Karim – mjerenje verzija metode TerminServis.JeSlobodan.</summary>
    public static class MjerenjeFatima
    {
        private const int BrojPoziva = 100_000;

        public static void Pokreni()
        {
            // 210 rezervacija: 14 dana (od 10.06.2030), 15 termina dnevno, 5 usluga, sva tri statusa
            var rezervacije = new List<Rezervacija>();
            var prviDan = new DateTime(2030, 6, 10, 8, 0, 0);
            for (int dan = 0; dan < 14; dan++)
            {
                for (int k = 0; k < 15; k++)
                {
                    DateTime vrijeme = prviDan.AddDays(dan).AddMinutes(k * 30);
                    rezervacije.Add(new Rezervacija
                    {
                        UslugaId = (dan + k) % 5 + 1,
                        StatusRezervacije = (StatusRezervacije)(k % 3),
                        ZeljeniTermin = vrijeme.ToString("dd.MM.yyyy 'u' HH:mm", CultureInfo.InvariantCulture)
                    });
                }
            }

            // Termin koji je slobodan, pa metoda mora proci kroz cijelu listu (najgori slucaj)
            var termin = new DateTime(2030, 6, 10, 7, 0, 0);

            Mjerenje.Izmjeri("JeSlobodan (pocetna)", BrojPoziva, () => TerminServis.JeSlobodan(rezervacije, 1, termin));

            // Kad napravis novu verziju, obrisi // na pocetku njene linije:
            // Mjerenje.Izmjeri("JeSlobodan2", BrojPoziva, () => JeSlobodanVerzije.JeSlobodan2(rezervacije, 1, termin));
            // Mjerenje.Izmjeri("JeSlobodan3", BrojPoziva, () => JeSlobodanVerzije.JeSlobodan3(rezervacije, 1, termin));
            // Mjerenje.Izmjeri("JeSlobodan4", BrojPoziva, () => JeSlobodanVerzije.JeSlobodan4(rezervacije, 1, termin));
            // Mjerenje.Izmjeri("JeSlobodan5 (refaktoring)", BrojPoziva, () => JeSlobodanVerzije.JeSlobodan5(rezervacije, 1, termin));
        }
    }
}
