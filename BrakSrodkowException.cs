using System;

namespace automat_biletowy
{
    public class BrakSrodkowException : Exception
    {
        public BrakSrodkowException(string komunikat) : base(komunikat)
        {
        }
    }
}
