using SmartHairSalonApp.Models;
using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Tests.Projekat2
{
    // Projekat 2 – Dzelila Hodzic: white box testovi za SkladisteServis.NedostajuciProizvodi.
    // Iznad SVAKOG testa komentar: koja white box tehnika i koji slucaj (oznake D1, D2... kao na grafu).
    [TestClass]
    public class NedostajuciProizvodiWhiteBoxTests
    {
        // White box: obuhvat iskaza – D1 = true (korpa je null), vraca praznu listu
        [TestMethod]
        public void NedostajuciProizvodi_KorpaJeNull_VracaPraznuListu()
        {
            var rezultat = SkladisteServis.NedostajuciProizvodi(null, new List<Proizvod>());

            Assert.AreEqual(0, rezultat.Count);
        }

        // Dalje dodaj ostale testove po istom uzoru.
    }
}
