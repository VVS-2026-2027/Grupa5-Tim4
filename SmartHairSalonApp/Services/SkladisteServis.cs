using SmartHairSalonApp.Controllers;
using SmartHairSalonApp.Models;

namespace SmartHairSalonApp.Services
{
    /// <summary>
    /// Provjere stanja proizvoda na skladistu (zalihe) za korpu i narudzbu.
    /// </summary>
    public static class SkladisteServis
    {
        /// <summary>
        /// Da li se u korpu moze dodati jos "kolicina" komada,
        /// a da ukupno u korpi ne bude vise nego sto ima na stanju.
        /// </summary>
        public static bool MozeSeDodati(int naStanju, int vecUKorpi, int kolicina)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kolicina);

            return vecUKorpi + kolicina <= naStanju;
        }

        /// <summary>
        /// Vraca nazive stavki iz korpe kojih nema dovoljno na stanju
        /// (ili ciji proizvod vise ne postoji u bazi).
        /// Projekat 2 (prosirenje): ako se isti proizvod u korpi pojavi vise puta, kolicine se sabiraju;
        /// prazne stavke i stavke sa kolicinom 0 ili manje se preskacu.
        /// </summary>
        public static List<string> NedostajuciProizvodi(
            List<StavkaKorpeViewModel> korpa, List<Proizvod> proizvodi)
        {
            var nedostaju = new List<string>();
            if (korpa == null)
            {
                return nedostaju;
            }

            foreach (var stavka in korpa)
            {
                if (stavka == null || stavka.Kolicina <= 0)
                {
                    continue;
                }

                // ukupna kolicina istog proizvoda u cijeloj korpi
                int trazeno = 0;
                foreach (var s in korpa)
                {
                    if (s != null && s.ProizvodId == stavka.ProizvodId)
                    {
                        trazeno += s.Kolicina;
                    }
                }

                var proizvod = proizvodi.FirstOrDefault(p => p.Id == stavka.ProizvodId);
                if (proizvod == null || trazeno > proizvod.Kolicina)
                {
                    nedostaju.Add(stavka.Naziv);
                }
            }

            return nedostaju;
        }
    }
}
