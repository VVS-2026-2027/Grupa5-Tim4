using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Tests.Projekat2
{
    // Projekat 2 – Aisa Becic: white box testovi za TerminServis.Parsiraj.
    // Iznad SVAKOG testa komentar: koja white box tehnika i koji slucaj (oznake D1, D2... kao na grafu).
    [TestClass]
    public class ParsirajWhiteBoxTests
    {
        // White box: obuhvat iskaza – D1 = true (prazan tekst), izvrsava se prvi "return null"
        [TestMethod]
        public void Parsiraj_PrazanTekst_VracaNull()
        {
            var rezultat = TerminServis.Parsiraj("");

            Assert.IsNull(rezultat);
        }

        // Dalje dodaj ostale testove po istom uzoru.
    }
}
