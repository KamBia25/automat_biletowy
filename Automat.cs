using System;

namespace automat_biletowy
{
    /// <summary>
    /// Klasa centralna: wydaje bilety, pobiera opłatę czytnikiem kart
    /// i zapisuje transakcje w bazie.
    /// </summary>
    public class Automat
    {
        private string id;
        private string lokalizacja;
        private CzytnikKart czytnik;
        private BazaTransakcji baza;


        public decimal PodajCene(RodzajBiletu rodzaj)
        {
            switch (rodzaj)
            {
                case RodzajBiletu.Normalny20: return 3.40m;
                case RodzajBiletu.Normalny75: return 4.50m;
                case RodzajBiletu.Ulgowy20: return 1.70m;
                case RodzajBiletu.Ulgowy75: return 2.25m;
                case RodzajBiletu.Dobowy: return 15.00m;
                default: throw new ArgumentException("Nieznany rodzaj biletu");
            }
        }

        public Transakcja SprzedajBilety(RodzajBiletu rodzaj, int ilosc, string numerKarty)
        {
            throw new NotImplementedException();
        }

        public RaportSprzedazy UtworzRaport()
        {
            throw new NotImplementedException();
        }

    }
}
