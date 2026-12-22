using SmartHairSalonApp.Controllers;
using SmartHairSalonApp.Models;

namespace SmartHairSalonApp.Projekat2
{
   
    public static class ObracunVerzije
    {
        // Tuning 1: spajanje petlji (jamming)
        public static KorpaObracunViewModel PokreniAlgoritamObracuna2(List<StavkaKorpeViewModel> osnovnaKorpa)
        {
            var obracun = new KorpaObracunViewModel();
            if (osnovnaKorpa == null)
            {
                return obracun;
            }

            double suma = 0;
            foreach (var stavka in osnovnaKorpa)
            {
                if (stavka == null || stavka.Kolicina <= 0 || stavka.Cijena < 0)
                {
                    continue;
                }

                if (stavka.Kolicina >= ProizvodController.PragPopust25)
                {
                    stavka.PopustProcenat = 25;
                }
                else if (stavka.Kolicina >= ProizvodController.PragPopust15)
                {
                    stavka.PopustProcenat = 15;
                }
                else
                {
                    stavka.PopustProcenat = 0;
                }

                obracun.Stavke.Add(stavka);
                suma += stavka.UkupnoStavka;
            }

            if (suma > ProizvodController.PragPoklon)
            {
                obracun.PoklonPoruka = ProizvodController.PorukaPoklon;
            }
            else
            {
                obracun.PoklonPoruka = string.Empty;
            }

            return obracun;
        }

        // Tuning 2: manje posla u petlji
        public static KorpaObracunViewModel PokreniAlgoritamObracuna3(List<StavkaKorpeViewModel> osnovnaKorpa)
        {
            var obracun = new KorpaObracunViewModel();
            if (osnovnaKorpa == null)
            {
                return obracun;
            }

            double suma = 0;
            foreach (var stavka in osnovnaKorpa)
            {
                if (stavka == null) continue;
                int kolicina = stavka.Kolicina;
                double cijena = stavka.Cijena;
                if (kolicina <= 0 || cijena < 0) continue;

                double faktor;
                if (kolicina >= ProizvodController.PragPopust25) { stavka.PopustProcenat = 25; faktor = 0.75; }
                else if (kolicina >= ProizvodController.PragPopust15) { stavka.PopustProcenat = 15; faktor = 0.85; }
                else { stavka.PopustProcenat = 0; faktor = 1.0; }

                obracun.Stavke.Add(stavka);
                suma += cijena * kolicina * faktor;
            }

            if (suma > ProizvodController.PragPoklon)
            {
                obracun.PoklonPoruka = ProizvodController.PorukaPoklon;
            }
            else
            {
                obracun.PoklonPoruka = string.Empty;
            }

            return obracun;
        }

        // Tuning 3: manje alokacija (lista sa unaprijed zadanim kapacitetom)
        public static KorpaObracunViewModel PokreniAlgoritamObracuna4(List<StavkaKorpeViewModel> osnovnaKorpa)
        {
            var obracun = new KorpaObracunViewModel();
            if (osnovnaKorpa == null)
            {
                return obracun;
            }
            obracun.Stavke = new List<StavkaKorpeViewModel>(osnovnaKorpa.Count);

            double suma = 0;
            foreach (var stavka in osnovnaKorpa)
            {
                if (stavka == null) continue;
                int kolicina = stavka.Kolicina;
                double cijena = stavka.Cijena;
                if (kolicina <= 0 || cijena < 0) continue;

                double faktor;
                if (kolicina >= ProizvodController.PragPopust25) { stavka.PopustProcenat = 25; faktor = 0.75; }
                else if (kolicina >= ProizvodController.PragPopust15) { stavka.PopustProcenat = 15; faktor = 0.85; }
                else { stavka.PopustProcenat = 0; faktor = 1.0; }

                obracun.Stavke.Add(stavka);
                suma += cijena * kolicina * faktor;
            }

            if (suma > ProizvodController.PragPoklon)
            {
                obracun.PoklonPoruka = ProizvodController.PorukaPoklon;
            }
            else
            {
                obracun.PoklonPoruka = string.Empty;
            }

            return obracun;
        }
	        // Refaktoring
        private const int Popust25 = 25;
        private const int Popust15 = 15;
        private const int BezPopusta = 0;

        public static KorpaObracunViewModel PokreniAlgoritamObracuna5(List<StavkaKorpeViewModel> osnovnaKorpa)
        {
            var obracun = new KorpaObracunViewModel();
            if (osnovnaKorpa == null)
            {
                return obracun;
            }
            obracun.Stavke = new List<StavkaKorpeViewModel>(osnovnaKorpa.Count);

            double suma = 0;
            foreach (var stavka in osnovnaKorpa)
            {
                if (!JeIspravnaStavka(stavka)) continue;

                stavka.PopustProcenat = PopustZaKolicinu(stavka.Kolicina);
                double faktor = 1 - stavka.PopustProcenat / 100.0;

                obracun.Stavke.Add(stavka);
                suma += stavka.Cijena * stavka.Kolicina * faktor;
            }

            obracun.PoklonPoruka = suma > ProizvodController.PragPoklon ? ProizvodController.PorukaPoklon : string.Empty;
            return obracun;
        }

        private static bool JeIspravnaStavka(StavkaKorpeViewModel stavka)
        {
            return stavka != null && stavka.Kolicina > 0 && stavka.Cijena >= 0;
        }

        private static int PopustZaKolicinu(int kolicina)
        {
            if (kolicina >= ProizvodController.PragPopust25) return Popust25;
            if (kolicina >= ProizvodController.PragPopust15) return Popust15;
            return BezPopusta;
        }
    }
}