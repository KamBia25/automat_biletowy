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

        public Automat(string id, string lokalizacja)
        {
            this.id = id;
            this.lokalizacja = lokalizacja;
            czytnik = new CzytnikKart();
            baza = new BazaTransakcji("transakcje.txt");
        }

        public static decimal PodajCene(RodzajBiletu rodzaj)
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
            if (ilosc <= 0)
            {
                Console.WriteLine("Niepoprawna liczba biletów.");
                return null;
            }

            Transakcja t = new Transakcja();
            t.Id = baza.PobierzWszystkie().Count + 1;
            t.Data = DateTime.Now;
            t.NumerKarty = numerKarty;

            for (int i = 0; i < ilosc; i++)
            {
                t.DodajBilet(rodzaj);
            }

            t.Kwota = t.ObliczKwote();

            if (!czytnik.PobierzOplate(numerKarty, t.Kwota))
            {
                Console.WriteLine("Płatność odrzucona - bilety nie zostały wydane.");
                return null;
            }

            baza.Dodaj(t);
            return t;
        }

        public RaportSprzedazy UtworzRaport()
        {
            throw new NotImplementedException();
        }
    }
}