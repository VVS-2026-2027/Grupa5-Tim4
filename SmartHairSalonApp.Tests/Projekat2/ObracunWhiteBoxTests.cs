using SmartHairSalonApp.Controllers;

namespace SmartHairSalonApp.Tests.Projekat2
{
    // Projekat 2 – Irma Bico: white box testovi za ProizvodController.PokreniAlgoritamObracuna.
    // Iznad SVAKOG testa komentar: koja white box tehnika i koji slucaj (oznake D1, D2... kao na grafu).
    [TestClass]
    public class ObracunWhiteBoxTests
    {
        // White box: obuhvat iskaza – D1 = true (korpa je null), vraca prazan obracun bez poklona
        [TestMethod]
        public void Obracun_KorpaJeNull_VracaPrazanObracun()
        {
            var obracun = ProizvodController.PokreniAlgoritamObracuna(null);

            Assert.AreEqual(0, obracun.Stavke.Count);
            Assert.AreEqual(string.Empty, obracun.PoklonPoruka);
        }

        // Dalje dodaj ostale testove po istom uzoru.
    }
}
