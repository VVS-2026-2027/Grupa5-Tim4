using SmartHairSalonApp.Controllers;
using SmartHairSalonApp.Models;
using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Projekat2
{
    /// <summary>Dzelila Hodzic – mjerenje verzija metode SkladisteServis.NedostajuciProizvodi.</summary>
    public static class MjerenjeDzelila
    {
        private const int BrojPoziva = 10_000;

        public static void Pokreni()
        {
            // Skladiste sa 1000 proizvoda
            var proizvodi = new List<Proizvod>();
            for (int id = 1; id <= 1000; id++)
            {
                proizvodi.Add(new Proizvod { Id = id, Naziv = "Proizvod " + id, Kolicina = id % 7 });
            }

            // Korpa sa 50 stavki razbacanih po skladistu (neke se ponavljaju)
            var korpa = new List<StavkaKorpeViewModel>();
            for (int n = 0; n < 50; n++)
            {
                int id = (n * 37) % 1000 + 1;
                korpa.Add(new StavkaKorpeViewModel { ProizvodId = id, Naziv = "Proizvod " + id, Cijena = 10, Kolicina = 1 + n % 4 });
            }
            korpa.Add(new StavkaKorpeViewModel { ProizvodId = 38, Naziv = "Proizvod 38", Cijena = 10, Kolicina = 2 });

            Mjerenje.Izmjeri("Nedostajuci (pocetna)", BrojPoziva, () => SkladisteServis.NedostajuciProizvodi(korpa, proizvodi));

            // Kad napravis novu verziju, obrisi // na pocetku njene linije:
            // Mjerenje.Izmjeri("Nedostajuci2", BrojPoziva, () => NedostajuciProizvodiVerzije.NedostajuciProizvodi2(korpa, proizvodi));
            // Mjerenje.Izmjeri("Nedostajuci3", BrojPoziva, () => NedostajuciProizvodiVerzije.NedostajuciProizvodi3(korpa, proizvodi));
            // Mjerenje.Izmjeri("Nedostajuci4", BrojPoziva, () => NedostajuciProizvodiVerzije.NedostajuciProizvodi4(korpa, proizvodi));
            // Mjerenje.Izmjeri("Nedostajuci5 (refaktoring)", BrojPoziva, () => NedostajuciProizvodiVerzije.NedostajuciProizvodi5(korpa, proizvodi));
        }
    }
}
