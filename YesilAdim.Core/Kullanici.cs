using System;

namespace YesilAdim.Core
{
    // Ortak kullanıcı bilgileri bu sınıfta tutulur.
    public abstract class Kullanici
    {
        public string AdSoyad { get; private set; }
        public string KullaniciAdi { get; private set; }
        public string Sifre { get; private set; }
        public string Eposta { get; private set; }
        public string Telefon { get; private set; }

        // Türetilen sınıflar rol adını kendi ihtiyacına göre değiştirebilir.
        public virtual string RolAdiniGetir()
        {
            return "Kullanıcı";
        }

        public void BilgileriGuncelle(string eposta, string telefon)
        {
            if (!string.IsNullOrWhiteSpace(eposta) && !string.IsNullOrWhiteSpace(telefon))
            {
                Eposta = eposta;
                Telefon = telefon;
            }
        }

        protected Kullanici(string adSoyad, string kullaniciAdi, string sifre, string eposta, string telefon)
        {
            AdSoyad = adSoyad;
            KullaniciAdi = kullaniciAdi;
            Sifre = sifre;
            Eposta = eposta;
            Telefon = telefon;
        }
    }
}

