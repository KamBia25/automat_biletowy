using System;

namespace automat_biletowy
{
    /// <summary>
    /// Dane przekazywane razem z eventem BladWystapil.
    /// </summary>
    public class BladEventArgs : EventArgs
    {
        public Exception Wyjatek { get; set; }
        public DateTime Czas { get; set; }

        public BladEventArgs(Exception wyjatek)
        {
            Wyjatek = wyjatek;
            Czas = DateTime.Now;
        }
    }
}
