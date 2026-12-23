using System.Collections.Concurrent;
using System.Globalization;
using SmartHairSalonApp.Controllers;
using SmartHairSalonApp.Models;
using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Projekat2
{
  
    public static class NedostajuciProizvodiVerzije
    {
        // Tehnika 1: pomocni indeks (Use supplementary indexes)
        public static List<string> NedostajuciProizvodi2(
            List<StavkaKorpeViewModel> korpa, List<Proizvod> proizvodi)
        {
            var nedostaju = new List<string>();
            if (korpa == null)
            {
                return nedostaju;
            }

            var stanje = new Dictionary<int, int>(proizvodi.Count);
            foreach (var p in proizvodi)
            {
                stanje.TryAdd(p.Id, p.Kolicina);
            }

            foreach (var stavka in korpa)
            {
                if (stavka == null || stavka.Kolicina <= 0)
                {
                    continue;
                }

                int trazeno = 0;
                foreach (var s in korpa)
                {
                    if (s != null && s.ProizvodId == stavka.ProizvodId)
                    {
                        trazeno += s.Kolicina;
                    }
                }

                if (!stanje.TryGetValue(stavka.ProizvodId, out int naStanju) || trazeno > naStanju)
                {
                    nedostaju.Add(stavka.Naziv);
                }
            }

            return nedostaju;
        }

        // Tehnika 2: unaprijed izracunati rezultati (Precompute results)
        public static List<string> NedostajuciProizvodi3(
            List<StavkaKorpeViewModel> korpa, List<Proizvod> proizvodi)
        {
            var nedostaju = new List<string>();
            if (korpa == null)
            {
                return nedostaju;
            }

            var stanje = new Dictionary<int, int>(proizvodi.Count);
            foreach (var p in proizvodi)
            {
                stanje.TryAdd(p.Id, p.Kolicina);
            }

            var trazenoPoProizvodu = new Dictionary<int, int>();
            foreach (var s in korpa)
            {
                if (s == null) continue;
                trazenoPoProizvodu.TryGetValue(s.ProizvodId, out int dosad);
                trazenoPoProizvodu[s.ProizvodId] = dosad + s.Kolicina;
            }

            foreach (var stavka in korpa)
            {
                if (stavka == null || stavka.Kolicina <= 0)
                {
                    continue;
                }

                int trazeno = trazenoPoProizvodu[stavka.ProizvodId];
                if (!stanje.TryGetValue(stavka.ProizvodId, out int naStanju) || trazeno > naStanju)
                {
                    nedostaju.Add(stavka.Naziv);
                }
            }

            return nedostaju;
        }

        // Tehnika 3: lijeno izracunavanje (Lazy evaluation)
        public static List<string> NedostajuciProizvodi4(
            List<StavkaKorpeViewModel> korpa, List<Proizvod> proizvodi)
        {
            var nedostaju = new List<string>();
            if (korpa == null)
            {
                return nedostaju;
            }

            var trazenoPoProizvodu = new Dictionary<int, int>();
            foreach (var s in korpa)
            {
                if (s == null) continue;
                trazenoPoProizvodu.TryGetValue(s.ProizvodId, out int dosad);
                trazenoPoProizvodu[s.ProizvodId] = dosad + s.Kolicina;
            }

            var stanje = new Dictionary<int, int>(trazenoPoProizvodu.Count);
            foreach (var p in proizvodi)
            {
                if (trazenoPoProizvodu.ContainsKey(p.Id))
                {
                    stanje.TryAdd(p.Id, p.Kolicina);
                }
            }

            foreach (var stavka in korpa)
            {
                if (stavka == null || stavka.Kolicina <= 0)
                {
                    continue;
                }

                int trazeno = trazenoPoProizvodu[stavka.ProizvodId];
                if (!stanje.TryGetValue(stavka.ProizvodId, out int naStanju) || trazeno > naStanju)
                {
                    nedostaju.Add(stavka.Naziv);
                }
            }

            return nedostaju;
        }
        // Refaktoring verzije 4
        public static List<string> NedostajuciProizvodi5(
            List<StavkaKorpeViewModel> korpa, List<Proizvod> proizvodi)
        {
            var nedostaju = new List<string>();
            if (korpa == null)
            {
                return nedostaju;
            }

            var trazenoPoProizvodu = SaberiPoProizvodu(korpa);
            var stanje = NapraviIndeksStanja(proizvodi, trazenoPoProizvodu);

            foreach (var stavka in korpa)
            {
                if (!JeIspravnaStavka(stavka))
                {
                    continue;
                }

                int trazeno = trazenoPoProizvodu[stavka.ProizvodId];
                if (!stanje.TryGetValue(stavka.ProizvodId, out int naStanju) || trazeno > naStanju)
                {
                    nedostaju.Add(stavka.Naziv);
                }
            }

            return nedostaju;
        }

        private static Dictionary<int, int> SaberiPoProizvodu(List<StavkaKorpeViewModel> korpa)
        {
            var zbir = new Dictionary<int, int>();
            foreach (var stavkaKorpe in korpa)
            {
                if (stavkaKorpe == null) continue;
                zbir.TryGetValue(stavkaKorpe.ProizvodId, out int dosad);
                zbir[stavkaKorpe.ProizvodId] = dosad + stavkaKorpe.Kolicina;
            }
            return zbir;
        }

        private static Dictionary<int, int> NapraviIndeksStanja(
            List<Proizvod> proizvodi, Dictionary<int, int> trazeni)
        {
            var stanje = new Dictionary<int, int>(trazeni.Count);
            foreach (var proizvod in proizvodi)
            {
                if (trazeni.ContainsKey(proizvod.Id))
                {
                    stanje.TryAdd(proizvod.Id, proizvod.Kolicina);
                }
            }
            return stanje;
        }

        private static bool JeIspravnaStavka(StavkaKorpeViewModel stavka)
        {
            return stavka != null && stavka.Kolicina > 0;
        }
    }
}