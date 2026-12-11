namespace YesilAdim.Core
{
    public class Odul
    {
        public string Ad { get; private set; }
        public int GerekliPuan { get; private set; }
        public int Stok { get; private set; }
        public string Aciklama { get; private set; }
        public string GorunenAd
        {
            get { return Ad + " - " + GerekliPuan + " puan | " + Aciklama + " | stok: " + Stok; }
        }

        public Odul(string ad, int gerekliPuan, int stok = 5)
        {
            Ad = ad;
            GerekliPuan = gerekliPuan;
            Stok = stok;
            if (ad == "Bez Çanta") Aciklama = "Yeniden kullanılabilir alışveriş çantası";
            else if (ad == "Matara") Aciklama = "Tek kullanımlık şişelere alternatif";
            else if (ad == "Mini Saksı ve Tohum Seti") Aciklama = "Kendi bitkini yetiştir";
            else Aciklama = "Çevre temalı okuma seti";
        }

        public void StokAzalt() { if (Stok > 0) Stok--; }
        public void StokAyarla(int miktar) { if (miktar >= 0) Stok = miktar; }
    }
}

