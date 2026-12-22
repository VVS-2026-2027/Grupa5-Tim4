using SmartHairSalonApp.Models;
using SmartHairSalonApp.Projekat2;
using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Tests.Projekat2
{
    // Projekat 2 – Fatima El Karim: white box testovi za TerminServis.JeSlobodan.
    // Iznad SVAKOG testa komentar: koja white box tehnika i koji slucaj (oznake D1, D2... kao na grafu).
    //
    // Odluke (V(G) = 8 + 1 = 9):
    //   D1 rezervacije == null        D2 rezervacije.Count == 0
    //   D3 foreach (var r in ...)     D4 r == null               D5 r.UslugaId != uslugaId
    //   D6 !ZauzimaTermin(status)     D7 zauzet == null          D8 razlikaMin < 60
    //
    // Svuda je novi termin subota 15.06.2030 u 14:00 i usluga 1
    // (subota u 14:00 prolazi sva pravila radnog vremena iz Parsiraj).
    [TestClass]
    public class JeSlobodanWhiteBoxTests
    {
        private static readonly DateTime Termin = new DateTime(2030, 6, 15, 14, 0, 0);
        private const int Usluga = 1;

        private static Rezervacija Rez(string termin, StatusRezervacije status = StatusRezervacije.Potvrdjena, int uslugaId = Usluga)
        {
            return new Rezervacija { UslugaId = uslugaId, ZeljeniTermin = termin, StatusRezervacije = status };
        }

        // ---------- D1, D2: lista rezervacija ----------

        // White box: obuhvat odluka – D1 = true (lista rezervacija je null), metoda odmah vraca true
        // White box: obuhvat uslova i visestrukih uslova (D1 || D2) – kombinacija D1 = true (D2 se ne racuna)
        // White box: osnovni put P1 (1-2-4-13)
        [TestMethod]
        public void JeSlobodan_ListaJeNull_VracaTrue()
        {
            var rezultat = TerminServis.JeSlobodan(null, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        // White box: obuhvat odluka – D2 = true (lista je prazna), izlaz prije petlje
        // White box: obuhvat uslova i visestrukih uslova (D1 || D2) – kombinacija D1 = false, D2 = true
        // White box: obuhvat petlji – 0 prolaza kroz petlju NIJE MOGUCE: prazna lista izlazi vec na D2
        // White box: osnovni put P2 (1-2-3-4-13)
        [TestMethod]
        public void JeSlobodan_PraznaLista_VracaTrue()
        {
            var rezultat = TerminServis.JeSlobodan(new List<Rezervacija>(), Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        // ---------- D4, D5: prazna rezervacija i druga usluga ----------

        // White box: obuhvat iskaza – izvrsava se "continue" u redu 91 i "return true" poslije petlje
        // White box: obuhvat uslova i visestrukih uslova (D4 || D5) – kombinacija D4 = true (D5 se ne racuna)
        // White box: obuhvat uslova (D1 || D2) – kombinacija D1 = false, D2 = false
        // White box: obuhvat petlji – 1 prolaz, petlja se zavrsi normalno
        // White box: osnovni put P3 (1-2-3-5-6-5-12-13)
        [TestMethod]
        public void JeSlobodan_ListaSaNullRezervacijom_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { null! };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        // White box: obuhvat odluka – D5 = true (rezervacija je za drugu uslugu, isto vrijeme)
        // White box: obuhvat uslova i visestrukih uslova (D4 || D5) – kombinacija D4 = false, D5 = true
        // White box: osnovni put P4 (...5-6-7-5-12-13)
        [TestMethod]
        public void JeSlobodan_DrugaUslugaIstoVrijeme_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 14:00", uslugaId: 2) };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        // ---------- D6: status rezervacije ----------

        // White box: obuhvat odluka – D6 = true (odbijena rezervacija ne zauzima termin)
        // White box: osnovni put P5 (...7-8-5-12-13)
        [TestMethod]
        public void JeSlobodan_OdbijenaIstoVrijeme_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 14:00", StatusRezervacije.Odbijena) };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        // White box: obuhvat odluka i uslova – D6 za sva tri statusa: UObradi i Potvrdjena zauzimaju termin (D6 = false),
        // Odbijena ne zauzima (D6 = true). Uslov "||" unutar ZauzimaTermin je u posebnoj metodi i ne broji se u V(G).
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

        // ---------- D7: neispravan termin ----------

        // White box: obuhvat odluka – D7 = true (tekst termina se ne moze parsirati, rezervacija se preskace)
        // White box: osnovni put P6 (...8-9-5-12-13)
        [TestMethod]
        public void JeSlobodan_NeispravanTerminRezervacije_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { Rez("abc") };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        // ---------- D8: preklapanje termina ----------

        // White box: obuhvat iskaza – izvrsava se "return false" u redu 108
        // White box: obuhvat odluka – D8 = true (isto vrijeme, razlika 0 minuta)
        // White box: obuhvat petlji – izlaz iz petlje u 1. prolazu
        // White box: osnovni put P8 (...9-10-11-13)
        [TestMethod]
        public void JeSlobodan_PotvrdjenaUIstoVrijeme_VracaFalse()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 14:00") };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsFalse(rezultat);
        }

        // White box: obuhvat odluka – D8 = false (razlika je tacno 60 minuta, granica: termini se ne preklapaju)
        // White box: osnovni put P7 (...9-10-5-12-13)
        [TestMethod]
        public void JeSlobodan_PotvrdjenaSatKasnije_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 15:00") };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        // White box: obuhvat odluka – D8 = false sa druge strane granice (postojeca rezervacija sat ranije, razlika 60)
        [TestMethod]
        public void JeSlobodan_PotvrdjenaSatRanije_VracaTrue()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 13:00") };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsTrue(rezultat);
        }

        // White box: obuhvat odluka – D8 = true kad se termini djelimicno preklapaju (UObradi u 13:30, razlika 30 minuta)
        [TestMethod]
        public void JeSlobodan_UObradiPolaSataRanije_VracaFalse()
        {
            var rezervacije = new List<Rezervacija> { Rez("15.06.2030 u 13:30", StatusRezervacije.UObradi) };

            var rezultat = TerminServis.JeSlobodan(rezervacije, Usluga, Termin);

            Assert.IsFalse(rezultat);
        }

        // ---------- Petlja: vise prolaza ----------

        // White box: obuhvat petlji – 2 prolaza: prvi se preskace (druga usluga), u drugom se nadje preklapanje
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

        // White box: osnovni put P9 – dva prolaza: prvi ide do D8 = false i vraca se u petlju, drugi zavrsava sa D8 = true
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

        // White box: obuhvat petlji – n prolaza (5 rezervacija), zauzeta je tek zadnja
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

        // White box: obuhvat petlji – n prolaza (5 rezervacija) bez izlaza, petlja se zavrsi normalno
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

        // ---------- Verzije iz code tuninga i refaktoringa: isto ponasanje kao pocetna metoda ----------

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
