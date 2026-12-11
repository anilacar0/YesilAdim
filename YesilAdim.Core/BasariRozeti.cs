namespace YesilAdim.Core
{
    // Rozet adı ve kazanmak için gereken geri dönüşüm miktarı.
    public class BasariRozeti
    {
        public string Ad { get; private set; }
        public decimal GerekliKilogram { get; private set; }

        public BasariRozeti(string ad, decimal gerekliKilogram)
        {
            Ad = ad;
            GerekliKilogram = gerekliKilogram;
        }

        public bool KazanildiMi(decimal toplamKilogram)
        {
            return toplamKilogram >= GerekliKilogram;
        }
    }
}

