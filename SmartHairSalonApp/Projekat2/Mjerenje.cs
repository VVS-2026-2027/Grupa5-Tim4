using System.Diagnostics;

namespace SmartHairSalonApp.Projekat2
{
    /// <summary>
    /// Projekat 2: mjerenje vremena izvrsavanja i alocirane memorije
    /// za veliki broj poziva jedne metode (vlastita funkcija umjesto Diagnostic Toola).
    /// </summary>
    public static class Mjerenje
    {
        public static void Izmjeri(string naziv, int brojPoziva, Action poziv)
        {
            poziv(); // prvi poziv (zagrijavanje) se ne mjeri

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            long memorijaPrije = GC.GetAllocatedBytesForCurrentThread();
            var stoperica = Stopwatch.StartNew();

            for (int i = 0; i < brojPoziva; i++)
            {
                poziv();
            }

            stoperica.Stop();
            long memorija = GC.GetAllocatedBytesForCurrentThread() - memorijaPrije;

            Console.WriteLine($"{naziv,-28} | {brojPoziva,9:N0} poziva | {stoperica.ElapsedMilliseconds,7:N0} ms | {memorija / 1024,10:N0} KB");
        }
    }
}
