using SmartHairSalonApp.Models;
using SmartHairSalonApp.Projekat2;
using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Tests.Projekat2
{
    [TestClass]
    public class JeSlobodanWhiteBoxTests
    {
        private static readonly DateTime Termin = new DateTime(2030, 6, 15, 14, 0, 0);
        private const int Usluga = 1;

        private static Rezervacija Rez(string termin, StatusRezervacije status = StatusRezervacije.Potvrdjena, int uslugaId = Usluga)
        {
            return new Rezervacija { UslugaId = uslugaId, ZeljeniTermin = termin, StatusRezervacije = status };
        }

        [TestMethod]
        public void JeSlobodan_ListaJeNull_VracaTrue()
        {
            var rezultat = TerminServis.JeSlobodan(null, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        [TestMethod]
        public void JeSlobodan_PraznaLista_VracaTrue()
        {
            var rezultat = TerminServis.JeSlobodan(new List<Rezervacija>(), Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

    
        [TestMethod]
        public void JeSlobodan_ListaSaNullRezervacijom_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { null! };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        [TestMethod]
        public void JeSlobodan_DrugaUslugaIstoVrijeme_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 14:00", uslugaId: 2) };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        [TestMethod]
        public void JeSlobodan_OdbijenaIstoVrijeme_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 14:00", StatusRezervacije.Odbijena) };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        [TestMethod]
        [DataRow(StatusRezervacije.UObradi, false)]
        [DataRow(StatusRezervacije.Potvrdjena, false)]
        [DataRow(StatusRezervacije.Odbijena, true)]
        public void JeSlobodan_IstoVrijemeRazliciteStatusi_ZavisiOdStatusa(StatusRezervacije status, bool ocekivano)
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 14:00", status) };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.AreEqual(ocekivano, rezultat);
        }

        [TestMethod]
        public void JeSlobodan_NeispravanTerminRezervacije_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { Rez("abc") };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        [TestMethod]
        public void JeSlobodan_PotvrdjenaUIstoVrijeme_VracaFalse()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 14:00") };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsFalse(rezultat);
        }

        [TestMethod]
        public void JeSlobodan_PotvrdjenaSatKasnije_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 15:00") };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        [TestMethod]
        public void JeSlobodan_PotvrdjenaSatRanije_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 13:00") };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        [TestMethod]
        public void JeSlobodan_UObradiPolaSataRanije_VracaFalse()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 13:30", StatusRezervacije.UObradi) };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsFalse(rezultat);
        }

        [TestMethod]
        public void JeSlobodan_DvaProlazaZauzetaDruga_VracaFalse()
        {
            var rezervacije = new List<Rezervacija>
            {
                Rez("15.06.2030 u 14:00", uslugaId: 2),
                Rez("15.06.2030 u 14:00")
            };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsFalse(rezultat);
        }

        [TestMethod]
        public void JeSlobodan_PrvaSatKasnijeDrugaIstoVrijeme_VracaFalse()
        {
            var rezervacije = new List<Rezervacija>
            {
                Rez("15.06.2030 u 15:00"),
                Rez("15.06.2030 u 14:00")
            };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsFalse(rezultat);
        }

        [TestMethod]
        public void JeSlobodan_PetRezervacijaZauzetaZadnja_VracaFalse()
        {
            var rezervacije = new List<Rezervacija>
            {
                null!,
                Rez("15.06.2030 u 14:00", uslugaId: 2),
                Rez("15.06.2030 u 14:00", StatusRezervacije.Odbijena),
                Rez("abc"),
                Rez("15.06.2030 u 14:00")
            };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsFalse(rezultat);
        }

        [TestMethod]
        public void JeSlobodan_PetRezervacijaNijednaNeSmeta_VracaTrue()
        {
            var rezervacije = new List<Rezervacija>
            {
                Rez("15.06.2030 u 10:00"),
                Rez("15.06.2030 u 12:00"),
                Rez("15.06.2030 u 15:00"),
                Rez("15.06.2030 u 17:00"),
                Rez("17.06.2030 u 14:00")
            };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }
        private static Func<List<Rezervacija>, int, DateTime, bool> Verzija(int broj) => broj switch
        {
            2 => JeSlobodanVerzije.JeSlobodan2,
            3 => JeSlobodanVerzije.JeSlobodan3,
            4 => JeSlobodanVerzije.JeSlobodan4,
            5 => JeSlobodanVerzije.JeSlobodan5,
            _ => TerminServis.JeSlobodan
        };

        // Provjera code tuninga – verzija mora vratiti isto sto i pocetna: zauzet termin u isto vrijeme
        [TestMethod]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        public void JeSlobodanVerzija_PotvrdjenaUIstoVrijeme_VracaFalse(int verzija)
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 14:00") };

            Assert.IsFalse(Verzija(verzija)(rezervacije, Usluga, Termin));
        }

        // Provjera code tuninga – rezervacija drugog dana, odbijena, druga usluga i neispravan termin ne smetaju
        [TestMethod]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        public void JeSlobodanVerzija_NistaNeSmeta_VracaTrue(int verzija)
        {
            var rezervacije = new List<Rezervacija>
            {
                null!,
                Rez("16.06.2030 u 14:00"),
                Rez("15.06.2030 u 14:00", StatusRezervacije.Odbijena),
                Rez("15.06.2030 u 14:00", uslugaId: 2),
                Rez("abc"),
                Rez("15.06.2030 u 15:00")
            };

            Assert.IsTrue(Verzija(verzija)(rezervacije, Usluga, Termin));
        }

        // Provjera code tuninga – djelimicno preklapanje (razlika 30 minuta) i prazna lista
        [TestMethod]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        public void JeSlobodanVerzija_PreklapanjeIPraznaLista_KaoPocetna(int verzija)
        {
            var preklapanje = new List<Rezervacija> { Rez("15.06.2030 u 13:30", StatusRezervacije.UObradi) };

            Assert.IsFalse(Verzija(verzija)(preklapanje, Usluga, Termin));
            Assert.IsTrue(Verzija(verzija)(new List<Rezervacija>(), Usluga, Termin));
            Assert.IsTrue(Verzija(verzija)(null!, Usluga, Termin));
        }
    }
}
