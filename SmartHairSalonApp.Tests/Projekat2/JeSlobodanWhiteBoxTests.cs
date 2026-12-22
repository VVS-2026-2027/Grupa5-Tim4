using SmartHairSalonApp.Models;
using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Tests.Projekat2
{
    // Projekat 2 – Fatima El Karim: white box testovi za TerminServis.JeSlobodan.
    // Iznad SVAKOG testa komentar: koja white box tehnika i koji slucaj (oznake D1, D2... kao na grafu).
    [TestClass]
    public class JeSlobodanWhiteBoxTests
    {
        // White box: obuhvat odluka – D1 = true (lista rezervacija je null), metoda odmah vraca true
        [TestMethod]
        public void JeSlobodan_ListaJeNull_VracaTrue()
        {
            var rezultat = TerminServis.JeSlobodan(null, 1, new DateTime(2030, 6, 15, 14, 0, 0));

            Assert.IsTrue(rezultat);
        }

        // Dalje dodaj ostale testove po istom uzoru.
    }
}
