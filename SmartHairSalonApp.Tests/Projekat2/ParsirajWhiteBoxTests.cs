using SmartHairSalonApp.Projekat2;
using SmartHairSalonApp.Services;

namespace SmartHairSalonApp.Tests.Projekat2
{
    // Projekat 2 – Aisa Becic: white box testovi za TerminServis.Parsiraj.
    // Oznake odluka su iste kao na kontrolnom grafu:
    // D1 prazan tekst, D2 neispravan format, D3 nedjelja, D4 petlja praznika,
    // D5 dan praznika, D6 mjesec praznika, D7 prije 08:00, D8 zavrsava poslije 20:00, D9 nije pun sat ili pola sata.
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

        // White box: obuhvat uslova – D1 = true za vrijednost null (drugi nacin da uslov bude tacan)
        [TestMethod]
        public void Parsiraj_TerminJeNull_VracaNull()
        {
            var rezultat = TerminServis.Parsiraj(null);

            Assert.IsNull(rezultat);
        }

        // White box: obuhvat iskaza – D1 = false, D2 = true (tekst nije u formatu), drugi "return null"
        [TestMethod]
        public void Parsiraj_TekstNijeUFormatu_VracaNull()
        {
            var rezultat = TerminServis.Parsiraj("abc");

            Assert.IsNull(rezultat);
        }

        // White box: obuhvat iskaza – D3 = true (14.06.2026 je nedjelja), treci "return null"
        [TestMethod]
        public void Parsiraj_Nedjelja_VracaNull()
        {
            var rezultat = TerminServis.Parsiraj("14.06.2026 u 10:00");

            Assert.IsNull(rezultat);
        }

        // White box: obuhvat iskaza – D5 = true i D6 = true (01.01. je praznik), "return null" u petlji;
        // obuhvat petlje – izlaz iz petlje u prvom prolazu
        [TestMethod]
        public void Parsiraj_NovaGodina_VracaNull()
        {
            var rezultat = TerminServis.Parsiraj("01.01.2027 u 10:00");

            Assert.IsNull(rezultat);
        }

        // White box: obuhvat iskaza – D7 = true (termin pocinje u 07:30, prije otvaranja)
        [TestMethod]
        public void Parsiraj_PrijeOtvaranja_VracaNull()
        {
            var rezultat = TerminServis.Parsiraj("15.06.2026 u 07:30");

            Assert.IsNull(rezultat);
        }

        // White box: obuhvat odluka – D7 = false, D8 = true (termin u 19:30 zavrsava u 20:30, poslije zatvaranja)
        [TestMethod]
        public void Parsiraj_ZavrsavaPoslijeZatvaranja_VracaNull()
        {
            var rezultat = TerminServis.Parsiraj("15.06.2026 u 19:30");

            Assert.IsNull(rezultat);
        }

        // White box: obuhvat iskaza – D9 = true (14:15 nije pun sat ni pola sata)
        [TestMethod]
        public void Parsiraj_NijeNaPunSatIliPola_VracaNull()
        {
            var rezultat = TerminServis.Parsiraj("15.06.2026 u 14:15");

            Assert.IsNull(rezultat);
        }

        // White box: obuhvat iskaza i odluka – sve odluke false (ispravan termin), izvrsava se "return vrijeme";
        // obuhvat petlje – svih 6 prolaza bez izlaza (15.06. nije praznik)
        [TestMethod]
        public void Parsiraj_IspravanTermin_VracaDatumIVrijeme()
        {
            var rezultat = TerminServis.Parsiraj("15.06.2026 u 14:00");

            Assert.AreEqual(new DateTime(2026, 6, 15, 14, 0, 0), rezultat);
        }

        // ---------- Obuhvat odluka: granice ----------

        // White box: obuhvat odluka – D7 = false na samoj granici (08:00 je prvi dozvoljeni termin)
        [TestMethod]
        public void Parsiraj_PrviTerminUDan_VracaDatumIVrijeme()
        {
            var rezultat = TerminServis.Parsiraj("15.06.2026 u 08:00");

            Assert.AreEqual(new DateTime(2026, 6, 15, 8, 0, 0), rezultat);
        }

        // White box: obuhvat odluka – D8 = false na samoj granici (19:00 + 60 min = tacno 20:00)
        [TestMethod]
        public void Parsiraj_ZadnjiTerminUDan_VracaDatumIVrijeme()
        {
            var rezultat = TerminServis.Parsiraj("15.06.2026 u 19:00");

            Assert.AreEqual(new DateTime(2026, 6, 15, 19, 0, 0), rezultat);
        }

        // ---------- Obuhvat uslova i visestrukih uslova (D5 && D6) ----------

        // White box: obuhvat uslova – D5 = true, D6 = false (dan 1 se poklapa sa 01.01., ali mjesec 6 ne), nije praznik
        [TestMethod]
        public void Parsiraj_DanSePoklapaAMjesecNe_VracaDatumIVrijeme()
        {
            var rezultat = TerminServis.Parsiraj("01.06.2026 u 10:00");

            Assert.AreEqual(new DateTime(2026, 6, 1, 10, 0, 0), rezultat);
        }

        // ---------- Obuhvat petlje (niz od 6 praznika) ----------

        // White box: obuhvat petlje – izlaz u sredini petlje (01.05. je 4. praznik u nizu)
        [TestMethod]
        public void Parsiraj_PraznikRada_VracaNull()
        {
            var rezultat = TerminServis.Parsiraj("01.05.2026 u 10:00");

            Assert.IsNull(rezultat);
        }

        // White box: obuhvat petlje – izlaz u zadnjem prolazu (25.11. je 6. praznik u nizu)
        [TestMethod]
        public void Parsiraj_DanDrzavnosti_VracaNull()
        {
            var rezultat = TerminServis.Parsiraj("25.11.2026 u 10:00");

            Assert.IsNull(rezultat);
        }

        // ---------- Provjera code tuninga i refaktoringa ----------

        // Nije white box tehnika: dokazuje da Parsiraj2, Parsiraj3, Parsiraj4 i Parsiraj5 vracaju isto
        // sto i pocetna Parsiraj, za ispravne termine, svaku vrstu neispravnog teksta i svako pravilo radnog vremena.
        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow("abc")]
        [DataRow("15.06.2026 14:00")]          // bez "u"
        [DataRow("15-06.2026 u 14:00")]        // pogresan separator
        [DataRow("1a.06.2026 u 14:00")]        // slovo umjesto cifre u danu
        [DataRow("15.13.2026 u 10:00")]        // mjesec 13
        [DataRow("00.06.2026 u 10:00")]        // dan 0
        [DataRow("31.02.2026 u 10:00")]        // nepostojeci datum
        [DataRow("29.02.2028 u 10:00")]        // prestupna godina, ispravan termin
        [DataRow("15.06.2026 u 24:00")]        // sat 24
        [DataRow("15.06.2026 u 12:60")]        // minuta 60
        [DataRow("15.06.2026 u 1a:00")]        // slovo umjesto cifre u satu
        [DataRow("14.06.2026 u 10:00")]        // nedjelja
        [DataRow("01.01.2027 u 10:00")]        // praznik, prvi u nizu
        [DataRow("25.11.2026 u 10:00")]        // praznik, zadnji u nizu
        [DataRow("15.06.2026 u 07:30")]        // prije otvaranja
        [DataRow("15.06.2026 u 19:30")]        // zavrsava poslije zatvaranja
        [DataRow("15.06.2026 u 14:15")]        // nije pun sat ni pola sata
        [DataRow("15.06.2026 u 14:00")]        // ispravan termin
        [DataRow("  16.06.2026 u 08:00 ")]     // ispravan termin sa razmacima
        public void SveVerzije_DajuIstiRezultatKaoPocetna(string termin)
        {
            DateTime? ocekivano = TerminServis.Parsiraj(termin);

            Assert.AreEqual(ocekivano, ParsirajVerzije.Parsiraj2(termin));
            Assert.AreEqual(ocekivano, ParsirajVerzije.Parsiraj3(termin));
            Assert.AreEqual(ocekivano, ParsirajVerzije.Parsiraj4(termin));
            Assert.AreEqual(ocekivano, ParsirajVerzije.Parsiraj5(termin));
        }
    }
}
