namespace YesilAdim.Core
{
    public class CevreElcisi : Kullanici
    {
        public override string RolAdiniGetir() { return "Çevre Elçisi"; }

        public CevreElcisi(string ad, string kullaniciAdi, string sifre)
            : base(ad, kullaniciAdi, sifre, "elci@yesiladim.org", "000 000 00 01")
        {
        }
    }
}

