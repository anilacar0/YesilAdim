using System;

namespace YesilAdim.Core
{
    public enum DonusumDurumu { OnayBekliyor, Onaylandi, Reddedildi }

    public class GeriDonusumKaydi : IPuanKazandirabilir
    {
        public Ogrenci Ogrenci { get; private set; }
        public string AtikTuru { get; private set; }
        public decimal Kilogram { get; private set; }
        public int KazanilanPuan { get; private set; }
        public DateTime Tarih { get; private set; }
        public DonusumDurumu Durum { get; private set; }
        public string RedNedeni { get; private set; }

        public GeriDonusumKaydi(Ogrenci ogrenci, string atikTuru, decimal kilogram, int kazanilanPuan)
        {
            Ogrenci = ogrenci;
            AtikTuru = atikTuru;
            Kilogram = kilogram;
            KazanilanPuan = kazanilanPuan;
            Tarih = DateTime.Now;
            Durum = DonusumDurumu.OnayBekliyor;
        }

        public void Onayla() { Durum = DonusumDurumu.Onaylandi; }

        public void PuanKazandir() { Ogrenci.PuanEkle(KazanilanPuan); }

        public void Reddet(string neden)
        {
            RedNedeni = neden;
            Durum = DonusumDurumu.Reddedildi;
        }

        public void DurumuYukle(DonusumDurumu durum, string redNedeni)
        {
            Durum = durum;
            RedNedeni = redNedeni;
        }

        public void TarihAyarla(DateTime tarih) { Tarih = tarih; }

        public override string ToString()
        {
            return Tarih.ToShortDateString() + "  •  " + AtikTuru + "  •  " +
                Kilogram.ToString("0.##") + " kg  •  " + KazanilanPuan + " puan  •  " +
                Durum + (string.IsNullOrWhiteSpace(RedNedeni) ? "" : " • Neden: " + RedNedeni);
        }
    }
}

