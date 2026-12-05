using System;

namespace automat_biletowy
{
    /// <summary>
    /// Jedna sprzedaż = jedna linia w pliku tekstowym.
    /// </summary>
    public class Transakcja
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public string KodBiletu { get; set; }
        public int Ilosc { get; set; }
        public decimal Kwota { get; set; }
        public string NumerKarty { get; set; }

        public string DoLinii()
        {
            throw new NotImplementedException();
        }

        public static Transakcja ZLinii(string linia)
        {
            throw new NotImplementedException();
        }
    }
}
