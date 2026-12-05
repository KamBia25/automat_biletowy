using System;
using System.Collections.Generic;

namespace automat_biletowy
{
    public class Automat
    {
        private string id;
        private string lokalizacja;
        private List<RodzajBiletu> cennik;
        private List<Transakcja> transakcje;
        private CzytnikKart czytnik;
        private PlikTransakcji plik;

        public event EventHandler<BladEventArgs> BladWystapil;

        public void DodajRodzajBiletu(RodzajBiletu r)
        {
            throw new NotImplementedException();
        }

        public Transakcja SprzedajBilety(string kod, int ilosc, Karta karta)
        {
            throw new NotImplementedException();
        }

        public void WczytajTransakcje()
        {
            throw new NotImplementedException();
        }

        public void ZapiszTransakcje()
        {
            throw new NotImplementedException();
        }

        public RaportSprzedazy UtworzRaport()
        {
            throw new NotImplementedException();
        }

        protected void OnBladWystapil(Exception ex)
        {
            throw new NotImplementedException();
        }
    }
}
