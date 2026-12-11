namespace YesilAdim.Core
{
    // Öğrenci sınıfı Kullanici sınıfından kalıtım alır.
    public class Ogrenci : Kullanici
    {
        public int Puan { get; private set; }
        public decimal AylikHedefKg { get; private set; } = 10;

        public override string RolAdiniGetir() { return "Öğrenci"; }

        public Ogrenci(string adSoyad, string kullaniciAdi, string sifre, string eposta, string telefon)
            : base(adSoyad, kullaniciAdi, sifre, eposta, telefon)
        {
            Puan = 0;
        }

        public void PuanEkle(int miktar)
        {
            if (miktar > 0) Puan += miktar;
        }

        public bool PuanHarca(int miktar)
        {
            if (miktar <= 0 || Puan < miktar) return false;

            Puan -= miktar;
            return true;
        }

        public void AylikHedefBelirle(decimal hedefKg)
        {
            if (hedefKg > 0 && hedefKg <= 500) AylikHedefKg = hedefKg;
        }
    }
}

