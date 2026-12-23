using SmartHairSalonApp.Controllers;
using SmartHairSalonApp.Models;
using SmartHairSalonApp.Services;
using SmartHairSalonApp.Projekat2;

namespace SmartHairSalonApp.Tests.Projekat2
{
    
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

        private static StavkaKorpeViewModel S(int id, string naziv, int kom) =>
    new() { ProizvodId = id, Naziv = naziv, Cijena = 10, Kolicina = kom };

        private static void Provjeri(List<StavkaKorpeViewModel> korpa, params string[] ocekivano)
        {
            var proizvodi = new List<Proizvod>
            {
                new Proizvod { Id = 1, Naziv = "Sampon", Kolicina = 2 },
                new Proizvod { Id = 2, Naziv = "Gel", Kolicina = 5 }
            };
            CollectionAssert.AreEqual(ocekivano, SkladisteServis.NedostajuciProizvodi(korpa, proizvodi));
        }

        // White box: obuhvat petlji - vanjska petlja 0 prolaza
        [TestMethod]
        public void WB_PraznaKorpa() => Provjeri(new() { });

        // White box: obuhvat uslova - D3 = true; unutrasnja petlja nije dosegnuta
        [TestMethod]
        public void WB_StavkaNull() => Provjeri(new() { null });

        // White box: obuhvat uslova - D3 = false, D4 = true
        [TestMethod]
        public void WB_KolicinaNula() => Provjeri(new() { S(1, "Sampon", 0) });

        // White box: visestruki uslovi - D8 = true (proizvod ne postoji), 1 prolaz
        [TestMethod]
        public void WB_NemaProizvoda() => Provjeri(new() { S(99, "Maska", 1) }, "Maska");

        // White box: visestruki uslovi - D8 = false, D9 = true
        [TestMethod]
        public void WB_PremaloNaStanju() => Provjeri(new() { S(1, "Sampon", 3) }, "Sampon");

        // White box: visestruki uslovi - D8 = false, D9 = false
        [TestMethod]
        public void WB_DovoljnoNaStanju() => Provjeri(new() { S(1, "Sampon", 2) });

        // White box: visestruki uslovi - D6 = false (null u unutrasnjoj petlji)
        [TestMethod]
        public void WB_NullUzIspravnu() => Provjeri(new() { null, S(1, "Sampon", 1) });

        // White box: visestruki uslovi - D6 = true, D7 = false (drugi proizvod), 2 prolaza
        [TestMethod]
        public void WB_DvaRazlicita() => Provjeri(new() { S(1, "Sampon", 1), S(2, "Gel", 1) });

        // White box: obuhvat petlji - duplikat se sabira (2 + 2 > 2)
        [TestMethod]
        public void WB_Duplikat() =>
            Provjeri(new() { S(1, "Sampon", 2), S(1, "Sampon", 2) }, "Sampon", "Sampon");

        // White box: obuhvat petlji - n prolaza (5 stavki)
        [TestMethod]
        public void WB_PetStavki() => Provjeri(new()
        {
            S(2, "Gel", 1), S(2, "Gel", 1), S(2, "Gel", 1), S(2, "Gel", 1), S(2, "Gel", 1)
        });
        // Provjera da tuning i refaktoring nisu promijenili ponasanje metode
        [TestMethod]
        public void SveVerzije_DajuIstiRezultat()
        {
            var korpa = new List<StavkaKorpeViewModel>
            {
                null, S(1, "Sampon", 2), S(1, "Sampon", 2), S(99, "Maska", 1), S(2, "Gel", 0)
            };
            var proizvodi = new List<Proizvod>
            {
                new Proizvod { Id = 1, Naziv = "Sampon", Kolicina = 3 },
                new Proizvod { Id = 2, Naziv = "Gel", Kolicina = 5 }
            };
            var ocekivano = SkladisteServis.NedostajuciProizvodi(korpa, proizvodi);

            CollectionAssert.AreEqual(ocekivano, NedostajuciProizvodiVerzije.NedostajuciProizvodi2(korpa, proizvodi));
            CollectionAssert.AreEqual(ocekivano, NedostajuciProizvodiVerzije.NedostajuciProizvodi3(korpa, proizvodi));
            CollectionAssert.AreEqual(ocekivano, NedostajuciProizvodiVerzije.NedostajuciProizvodi4(korpa, proizvodi));
            CollectionAssert.AreEqual(ocekivano, NedostajuciProizvodiVerzije.NedostajuciProizvodi5(korpa, proizvodi));
        }
    }
}
