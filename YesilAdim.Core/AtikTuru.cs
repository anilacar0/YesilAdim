using System.Collections.Generic;

namespace YesilAdim.Core
{
    // Atık adı ve kilogram başına puanını birlikte tutar.
    public class AtikTuru
    {
        public string Ad { get; private set; }
        public int PuanKilogram { get; private set; }

        public AtikTuru(string ad, int puanKilogram)
        {
            Ad = ad;
            PuanKilogram = puanKilogram;
        }

        public static List<AtikTuru> TurleriGetir()
        {
            return new List<AtikTuru>
            {
                new AtikTuru("Kağıt", 10), new AtikTuru("Plastik", 20),
                new AtikTuru("Cam", 15), new AtikTuru("Metal", 30)
            };
        }
    }
}

