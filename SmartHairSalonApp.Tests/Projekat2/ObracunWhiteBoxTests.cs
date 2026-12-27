using SmartHairSalonApp.Controllers;
using System.Collections.Generic;
using SmartHairSalonApp.Models;
using SmartHairSalonApp.Projekat2;

namespace SmartHairSalonApp.Tests.Projekat2
{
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
        private static StavkaKorpeViewModel WbStavka(int kolicina, double cijena = 10)
        {
            return new StavkaKorpeViewModel { ProizvodId = 1, Naziv = "Sampon", Cijena = cijena, Kolicina = kolicina };
        }

        private static KorpaObracunViewModel WbObracun(params StavkaKorpeViewModel[] stavke)
        {
            return ProizvodController.PokreniAlgoritamObracuna(new List<StavkaKorpeViewModel>(stavke));
        }

        // White box: iskazi, odluke, put 1 – D1 = true (korpa je null)
        [TestMethod]
        public void WB_KorpaNull_VracaPrazanObracun()
        {
            var r = ProizvodController.PokreniAlgoritamObracuna(null);
            Assert.AreEqual(0, r.Stavke.Count);
            Assert.IsTrue(string.IsNullOrEmpty(r.PoklonPoruka));
        }

        // White box: petlje (0 prolaza), put 2 – prazna korpa
        [TestMethod]
        public void WB_PraznaKorpa_NemaStavki()
        {
            var r = WbObracun();
            Assert.AreEqual(0, r.Stavke.Count);
            Assert.IsTrue(string.IsNullOrEmpty(r.PoklonPoruka));
        }

        // White box: uslovi, put 3 – D3 = true (stavka je null)
        [TestMethod]
        public void WB_NullStavka_Preskace()
        {
            var r = WbObracun(new StavkaKorpeViewModel[] { null });
            Assert.AreEqual(0, r.Stavke.Count);
        }

        // White box: uslovi, put 4 – D3 = false, D4 = true (kolicina 0)
        [TestMethod]
        public void WB_KolicinaNula_Preskace()
        {
            Assert.AreEqual(0, WbObracun(WbStavka(0)).Stavke.Count);
        }

        // White box: uslovi, put 5 – D3 = false, D4 = false, D5 = true (negativna cijena)
        [TestMethod]
        public void WB_NegativnaCijena_Preskace()
        {
            Assert.AreEqual(0, WbObracun(WbStavka(1, -5)).Stavke.Count);
        }

        // White box: odluke, put 6 – D6 = true (granica 10 komada)
        [TestMethod]
        public void WB_DesetKomada_Popust25()
        {
            var r = WbObracun(WbStavka(10));
            Assert.AreEqual(25, r.Stavke[0].PopustProcenat);
            Assert.AreEqual(75.0, r.Stavke[0].UkupnoStavka, 0.001);
        }

        // White box: granice – D6 = false (9 komada)
        [TestMethod]
        public void WB_DevetKomada_Popust15()
        {
            Assert.AreEqual(15, WbObracun(WbStavka(9)).Stavke[0].PopustProcenat);
        }

        // White box: odluke, put 7 – D7 = true (granica 3 komada)
        [TestMethod]
        public void WB_TriKomada_Popust15()
        {
            Assert.AreEqual(15, WbObracun(WbStavka(3)).Stavke[0].PopustProcenat);
        }

        // White box: granice – D7 = false (2 komada)
        [TestMethod]
        public void WB_DvaKomada_BezPopusta()
        {
            Assert.AreEqual(0, WbObracun(WbStavka(2)).Stavke[0].PopustProcenat);
        }

        // White box: petlje (1 prolaz), put 8 – D7 = false, D9 = false
        [TestMethod]
        public void WB_JedanKomad_BezPopustaIPoklona()
        {
            var r = WbObracun(WbStavka(1));
            Assert.AreEqual(0, r.Stavke[0].PopustProcenat);
            Assert.IsTrue(string.IsNullOrEmpty(r.PoklonPoruka));
        }

        // White box: odluke, put 9 – D9 = true (suma 153)
        [TestMethod]
        public void WB_SumaPrekoPraga_ImaPoklon()
        {
            var r = WbObracun(WbStavka(3, 60));
            Assert.AreEqual(153.0, r.Stavke[0].UkupnoStavka, 0.001);
            Assert.IsFalse(string.IsNullOrEmpty(r.PoklonPoruka));
        }

        // White box: granice – D9 = false (suma tacno 150)
        [TestMethod]
        public void WB_Suma150_NemaPoklona()
        {
            Assert.IsTrue(string.IsNullOrEmpty(WbObracun(WbStavka(1, 150)).PoklonPoruka));
        }

        // White box: granice – D9 = true (suma 151)
        [TestMethod]
        public void WB_Suma151_ImaPoklon()
        {
            Assert.IsFalse(string.IsNullOrEmpty(WbObracun(WbStavka(1, 151)).PoklonPoruka));
        }

        // White box: petlje (2 prolaza), put 10 – dvije ispravne stavke
        [TestMethod]
        public void WB_DvijeStavke_ObjeUlaze()
        {
            Assert.AreEqual(2, WbObracun(WbStavka(1), WbStavka(3)).Stavke.Count);
        }

        // White box: petlje (n prolaza) – pet stavki
        [TestMethod]
        public void WB_PetStavki_SveUlaze()
        {
            var r = WbObracun(WbStavka(1), WbStavka(2), WbStavka(3), WbStavka(9), WbStavka(10));
            Assert.AreEqual(5, r.Stavke.Count);
            Assert.IsFalse(string.IsNullOrEmpty(r.PoklonPoruka));
        }

        // White box: petlje – prva petlja radi, druga ima 0 prolaza
        [TestMethod]
        public void WB_SveNeispravne_DrugaPetljaPrazna()
        {
            var r = WbObracun(null, WbStavka(0), WbStavka(1, -5));
            Assert.AreEqual(0, r.Stavke.Count);
        }


        // Provjera da tuning i refaktoring daju isti rezultat (suma 153, popust 15, poklon)
        [TestMethod]
        public void Verzije_DajuIstiRezultat()
        {
            var verzije = new[]
            {
                ObracunVerzije.PokreniAlgoritamObracuna2(new() { WbStavka(3, 60), null }),
                ObracunVerzije.PokreniAlgoritamObracuna3(new() { WbStavka(3, 60), null }),
                ObracunVerzije.PokreniAlgoritamObracuna4(new() { WbStavka(3, 60), null }),
                ObracunVerzije.PokreniAlgoritamObracuna5(new() { WbStavka(3, 60), null })
            };
            var ocekivano = WbObracun(WbStavka(3, 60), null);

            foreach (var r in verzije)
            {
                Assert.AreEqual(ocekivano.Stavke.Count, r.Stavke.Count);
                Assert.AreEqual(ocekivano.Stavke[0].PopustProcenat, r.Stavke[0].PopustProcenat);
                Assert.AreEqual(ocekivano.PoklonPoruka, r.PoklonPoruka);
            }
        }
        // White box: obuhvat odluka za verzije 2-5, rezultat isti kao kod pocetne metode
        [TestMethod]
        public void Verzije_SveGrane_IsteKaoPocetna()
        {
            System.Func<List<StavkaKorpeViewModel>, KorpaObracunViewModel>[] verzije =
            {
                ObracunVerzije.PokreniAlgoritamObracuna2,
                ObracunVerzije.PokreniAlgoritamObracuna3,
                ObracunVerzije.PokreniAlgoritamObracuna4,
                ObracunVerzije.PokreniAlgoritamObracuna5
            };
            System.Func<List<StavkaKorpeViewModel>>[] ulazi =
            {
                () => null,
                () => new() { null, WbStavka(0), WbStavka(1, -5), WbStavka(1), WbStavka(3), WbStavka(10) },
                () => new() { WbStavka(3, 60) }
            };

            foreach (var ulaz in ulazi)
            {
                var ocekivano = ProizvodController.PokreniAlgoritamObracuna(ulaz());
                foreach (var verzija in verzije)
                {
                    var r = verzija(ulaz());
                    Assert.AreEqual(ocekivano.Stavke.Count, r.Stavke.Count);
                    Assert.AreEqual(ocekivano.PoklonPoruka, r.PoklonPoruka);
                    for (int i = 0; i < r.Stavke.Count; i++)
                    {
                        Assert.AreEqual(ocekivano.Stavke[i].PopustProcenat, r.Stavke[i].PopustProcenat);
                    }
                }
            }
        }
             }
}
