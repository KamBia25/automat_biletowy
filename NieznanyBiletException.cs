using System;

namespace automat_biletowy
{
    public class NieznanyBiletException : Exception
    {
        public NieznanyBiletException(string komunikat) : base(komunikat)
        {
        }
    }
}
