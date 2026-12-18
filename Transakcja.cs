using System;
using System.Collections.Generic;

namespace automat_biletowy
{
    /// <summary>
    /// Jedna sprzedaż: lista wydanych biletów i numer karty, którą zapłacono.
    /// W pliku zapisywana jako jedna linia.
    /// </summary>
    public class Transakcja
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public List<RodzajBiletu> Bilety { get; set; } = new List<RodzajBiletu>();
        public string NumerKarty { get; set; }
        public decimal Kwota { get; set; }

        public void DodajBilet(RodzajBiletu rodzaj)
        {
            Bilety.Add(rodzaj);
        }

        public decimal ObliczKwote()
        {
            decimal suma = 0;
            foreach (RodzajBiletu b in Bilety)
            {
                suma += Automat.PodajCene(b);
            }
            return suma;
        }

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