using System;

namespace automat_biletowy
{
    /// <summary>
    /// Czytnik kart wbudowany w automat - pobiera opłatę z karty.
    /// </summary>
    public class CzytnikKart
    {
        public bool PobierzOplate(string numerKarty, decimal kwota)
        {
            if (string.IsNullOrWhiteSpace(numerKarty) || kwota <= 0)
            {
                return false;
            }

            Console.WriteLine($"Pobrano {kwota} zł z karty {numerKarty}");
            return true;
        }
    }
}