using System;
using System.Collections.Generic;
using System.Linq;

namespace automat_biletowy
{
    /// <summary>
    /// Zestawienia sprzedaży realizowane zapytaniami LINQ.
    /// </summary>
    public class RaportSprzedazy
    {
        private List<Transakcja> transakcje;

        public Dictionary<RodzajBiletu, int> IloscWgRodzaju(DateTime dataOd, DateTime dataDo)
        {
            throw new NotImplementedException();
        }

        public int LiczbaTransakcjiPowyzej(decimal x)
        {
            throw new NotImplementedException();
        }

        public Dictionary<RodzajBiletu, decimal> KwotaWgRodzaju()
        {
            throw new NotImplementedException();
        }
    }
}
