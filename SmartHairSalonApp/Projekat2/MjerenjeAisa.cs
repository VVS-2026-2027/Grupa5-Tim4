using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Projekat2
{
    /// <summary>Aisa Becic – mjerenje verzija metode TerminServis.Parsiraj.</summary>
    public static class MjerenjeAisa
    {
        private const int BrojPoziva = 1_000_000;

        public static void Pokreni()
        {
            // Isti ulazi za sve verzije: ispravni termini, nedjelja, praznik, prerano, ne na pola sata, neispravan tekst
            string[] termini =
            {
                "15.06.2026 u 14:00", "16.06.2026 u 09:30", "17.06.2026 u 18:00", "18.06.2026 u 11:30",
                "14.06.2026 u 10:00", "25.11.2026 u 12:00", "15.06.2026 u 07:00", "15.06.2026 u 14:15",
                "nije termin", ""
            };
            int i = 0;

            Mjerenje.Izmjeri("Parsiraj (pocetna)", BrojPoziva, () => TerminServis.Parsiraj(termini[i++ % termini.Length]));

            // Kad napravis novu verziju, obrisi // na pocetku njene linije:
            // i = 0; Mjerenje.Izmjeri("Parsiraj2", BrojPoziva, () => ParsirajVerzije.Parsiraj2(termini[i++ % termini.Length]));
            // i = 0; Mjerenje.Izmjeri("Parsiraj3", BrojPoziva, () => ParsirajVerzije.Parsiraj3(termini[i++ % termini.Length]));
            // i = 0; Mjerenje.Izmjeri("Parsiraj4", BrojPoziva, () => ParsirajVerzije.Parsiraj4(termini[i++ % termini.Length]));
            // i = 0; Mjerenje.Izmjeri("Parsiraj5 (refaktoring)", BrojPoziva, () => ParsirajVerzije.Parsiraj5(termini[i++ % termini.Length]));
        }
    }
}
