using System;
using System.Collections.Generic;

namespace automat_biletowy
{
    /// <summary>
    /// Przechowuje wszystkie transakcje oraz zapisuje je do pliku tekstowego
    /// i wczytuje z niego (jedna transakcja w jednej linii).
    /// </summary>
    public class BazaTransakcji
    {
        private string sciezka;
        private List<Transakcja> transakcje = new List<Transakcja>();

        public BazaTransakcji(string sciezka)
        {
            this.sciezka = sciezka;
        }

        public void Dodaj(Transakcja t)
        {
            transakcje.Add(t);
        }

        public List<Transakcja> PobierzWszystkie()
        {
            return transakcje;
        }

        public void WczytajZPliku()
        {
            throw new NotImplementedException();
        }

        public void ZapiszDoPliku()
        {
            throw new NotImplementedException();
        }
    }
}