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
            throw new NotImplementedException();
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
