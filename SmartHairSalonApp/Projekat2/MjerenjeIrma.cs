using SmartHairSalonApp.Controllers;

namespace SmartHairSalonApp.Projekat2
{
    /// <summary>Irma Bico – mjerenje verzija metode ProizvodController.PokreniAlgoritamObracuna.</summary>
    public static class MjerenjeIrma
    {
        private const int BrojPoziva = 200_000;

        public static void Pokreni()
        {
            // Korpa sa 50 stavki: vecina 1-2 komada, neke 4 komada (15%), neke 12 komada (25%)
            var korpa = new List<StavkaKorpeViewModel>();
            for (int n = 0; n < 50; n++)
            {
                int kolicina = n % 10 == 0 ? 12 : (n % 4 == 0 ? 4 : 1 + n % 2);
                korpa.Add(new StavkaKorpeViewModel
                {
                    ProizvodId = n + 1,
                    Naziv = "Proizvod " + (n + 1),
                    Cijena = 5 + n % 20,
                    Kolicina = kolicina
                });
            }

            Mjerenje.Izmjeri("Obracun (pocetna)", BrojPoziva, () => ProizvodController.PokreniAlgoritamObracuna(korpa));

            // Kad napravis novu verziju, obrisi // na pocetku njene linije:
            // Mjerenje.Izmjeri("Obracun2", BrojPoziva, () => ObracunVerzije.PokreniAlgoritamObracuna2(korpa));
            // Mjerenje.Izmjeri("Obracun3", BrojPoziva, () => ObracunVerzije.PokreniAlgoritamObracuna3(korpa));
            // Mjerenje.Izmjeri("Obracun4", BrojPoziva, () => ObracunVerzije.PokreniAlgoritamObracuna4(korpa));
            // Mjerenje.Izmjeri("Obracun5 (refaktoring)", BrojPoziva, () => ObracunVerzije.PokreniAlgoritamObracuna5(korpa));
        }
    }
}
