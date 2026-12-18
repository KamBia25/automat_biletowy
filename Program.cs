using System;

namespace automat_biletowy
{
    /// <summary>
    /// Klasa nadrzędna - punkt startowy programu.
    /// </summary>
    public class Program
    {
        private static Automat automat;

        private static void Main(string[] args)
        {
            automat = new Automat("A01", "Przystanek Dworzec Główny");

            Transakcja t1 = automat.SprzedajBilety(RodzajBiletu.Normalny75, 2, "4000123412341234");
            Transakcja t2 = automat.SprzedajBilety(RodzajBiletu.Ulgowy20, 3, "5100987698769876");
            Transakcja t3 = automat.SprzedajBilety(RodzajBiletu.Dobowy, 0, "4000123412341234");

            Console.WriteLine();
            Console.WriteLine($"Transakcja {t1.Id}: {t1.Bilety.Count} bilety, {t1.Kwota} zł");
            Console.WriteLine($"Transakcja {t2.Id}: {t2.Bilety.Count} bilety, {t2.Kwota} zł");
            Console.WriteLine("Transakcja 3 udana? " + (t3 != null));
        }
    }
}