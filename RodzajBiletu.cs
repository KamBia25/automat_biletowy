namespace automat_biletowy
{
    /// <summary>
    /// Pozycja w cenniku, np. N75 - normalny 75-minutowy - 4,50 zł.
    /// </summary>
    public class RodzajBiletu
    {
        public string Kod { get; set; }
        public string Nazwa { get; set; }
        public decimal Cena { get; set; }
        public int CzasWaznosciMin { get; set; }
    }
}
