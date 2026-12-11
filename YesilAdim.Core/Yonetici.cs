namespace YesilAdim.Core
{
    // Yönetici de ortak Kullanici sınıfından türetilir.
    public class Yonetici : Kullanici
    {
        public override string RolAdiniGetir() { return "Yönetici"; }

        public Yonetici(string adSoyad, string kullaniciAdi, string sifre)
            : base(adSoyad, kullaniciAdi, sifre, "yonetici@yesiladim.org", "000 000 00 00")
        {
        }
    }
}

