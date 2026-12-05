using System;

namespace automat_biletowy
{
    /// <summary>
    /// Karta płatnicza klienta.
    /// </summary>
    public class Karta
    {
        public string Numer { get; set; }
        public decimal Saldo { get; set; }

        public void Obciaz(decimal kwota)
        {
            throw new NotImplementedException();
        }
    }
}
