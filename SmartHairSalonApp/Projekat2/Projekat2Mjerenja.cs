namespace SmartHairSalonApp.Projekat2
{
    /// <summary>
    /// Projekat 2: bira cija mjerenja se pokrecu.
    /// Pokretanje (iz glavnog foldera repozitorija):
    ///   dotnet run --project SmartHairSalonApp -- mjerenje aisa
    ///   (umjesto "aisa" moze: irma, dzelila, fatima)
    /// </summary>
    public static class Projekat2Mjerenja
    {
        public static void Pokreni(string ime)
        {
            switch (ime.ToLowerInvariant())
            {
                case "aisa":
                    MjerenjeAisa.Pokreni();
                    break;
                case "irma":
                    MjerenjeIrma.Pokreni();
                    break;
                case "dzelila":
                    MjerenjeDzelila.Pokreni();
                    break;
                case "fatima":
                    MjerenjeFatima.Pokreni();
                    break;
                default:
                    Console.WriteLine("Napisi: dotnet run --project SmartHairSalonApp -- mjerenje aisa  (ili irma, dzelila, fatima)");
                    break;
            }
        }
    }
}
