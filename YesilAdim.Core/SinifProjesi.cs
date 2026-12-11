using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace YesilAdim.Core
{
    // Üyelik, puan ve ödül işlemlerini yöneten basit sınıf.
    public class SinifProjesi
    {
        private readonly List<Kullanici> kullanicilar;
        private readonly List<OdulTalebi> odulTalepleri;
        private readonly List<GeriDonusumKaydi> donusumKayitlari;
        private readonly List<Odul> oduller;
        private readonly string veriDosyasi;

        public SinifProjesi()
        {
            kullanicilar = new List<Kullanici>();
            odulTalepleri = new List<OdulTalebi>();
            donusumKayitlari = new List<GeriDonusumKaydi>();
            oduller = new List<Odul>();
            veriDosyasi = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yesiladim_veri.json");

            oduller.Add(new Odul("Bez Çanta", 100, 8));
            oduller.Add(new Odul("Matara", 200, 6));
            oduller.Add(new Odul("Mini Saksı ve Tohum Seti", 300, 4));
            oduller.Add(new Odul("Doğa Kitapları Seti", 400, 3));

            // Sabit yönetici hesabı.
            kullanicilar.Add(new Yonetici("Sınıf Yöneticisi", "admin", "1234"));
            kullanicilar.Add(new CevreElcisi("Çevre Elçisi", "elci", "5678"));
            VerileriYukle();
        }

        public bool UyeOl(string adSoyad, string kullaniciAdi, string sifre, string eposta, string telefon)
        {
            if (string.IsNullOrWhiteSpace(adSoyad) ||
                string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(sifre) ||
                string.IsNullOrWhiteSpace(eposta) ||
                string.IsNullOrWhiteSpace(telefon))
            {
                return false;
            }

            foreach (Kullanici kisi in kullanicilar) if (kisi.KullaniciAdi.Equals(kullaniciAdi, StringComparison.OrdinalIgnoreCase)) return false;

            kullanicilar.Add(new Ogrenci(adSoyad, kullaniciAdi, sifre, eposta, telefon));
            VerileriKaydet();
            return true;
        }

        public Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            foreach (Kullanici kisi in kullanicilar) if (kisi.KullaniciAdi == kullaniciAdi && kisi.Sifre == sifre) return kisi;

            return null;
        }

        public int KilogramBasinaPuan(string atikTuru)
        {
            foreach (AtikTuru tur in AtikTuru.TurleriGetir())
                if (tur.Ad == atikTuru) return tur.PuanKilogram;
            return 0;
        }

        public int PuanHesapla(string atikTuru, decimal kilogram)
        {
            decimal puan = KilogramBasinaPuan(atikTuru) * kilogram;
            return (int)decimal.Round(puan, MidpointRounding.AwayFromZero);
        }

        public GeriDonusumKaydi DonusumEkle(Ogrenci ogrenci, string atikTuru, decimal kilogram)
        {
            if (ogrenci == null || kilogram <= 0 || kilogram > 100 || KilogramBasinaPuan(atikTuru) == 0) return null;

            int puan = PuanHesapla(atikTuru, kilogram);
            GeriDonusumKaydi kayit = new GeriDonusumKaydi(ogrenci, atikTuru, kilogram, puan);
            donusumKayitlari.Add(kayit);
            VerileriKaydet();
            return kayit;
        }

        public bool DonusumuOnayla(GeriDonusumKaydi kayit)
        {
            if (kayit == null || kayit.Durum != DonusumDurumu.OnayBekliyor) return false;
            kayit.Onayla();
            IPuanKazandirabilir puanIslemi = kayit;
            puanIslemi.PuanKazandir();
            VerileriKaydet();
            return true;
        }

        public bool DonusumuReddet(GeriDonusumKaydi kayit, string neden)
        {
            if (kayit == null || kayit.Durum != DonusumDurumu.OnayBekliyor || string.IsNullOrWhiteSpace(neden)) return false;
            kayit.Reddet(neden);
            VerileriKaydet();
            return true;
        }

        public bool UyeBilgileriniGuncelle(Ogrenci ogrenci, string eposta, string telefon)
        {
            if (ogrenci == null || string.IsNullOrWhiteSpace(eposta) || string.IsNullOrWhiteSpace(telefon)) return false;
            ogrenci.BilgileriGuncelle(eposta, telefon);
            VerileriKaydet();
            return true;
        }

        public List<Odul> OdulleriGetir() { return new List<Odul>(oduller); }

        public bool StokGuncelle(Odul odul, int yeniStok)
        {
            if (odul == null || yeniStok < 0) return false;
            odul.StokAyarla(yeniStok);
            VerileriKaydet();
            return true;
        }

        public List<Ogrenci> SiralamayiGetir()
        {
            return kullanicilar.OfType<Ogrenci>().OrderByDescending(kisi => kisi.Puan).ToList();
        }

        public decimal SinifToplamKilogram()
        {
            decimal toplam = 0;
            foreach (GeriDonusumKaydi kayit in donusumKayitlari)
                if (kayit.Durum == DonusumDurumu.Onaylandi) toplam += kayit.Kilogram;
            return toplam;
        }

        public decimal BuAyToplamKilogram(Ogrenci ogrenci)
        {
            decimal toplam = 0;
            foreach (GeriDonusumKaydi kayit in donusumKayitlari)
                if (kayit.Ogrenci == ogrenci && kayit.Durum == DonusumDurumu.Onaylandi && kayit.Tarih.Month == DateTime.Now.Month && kayit.Tarih.Year == DateTime.Now.Year) toplam += kayit.Kilogram;
            return toplam;
        }

        public List<string> AtikTurlerineGoreOzet(Ogrenci ogrenci)
        {
            List<string> ozet = new List<string>();
            string[] turler = { "Kağıt", "Plastik", "Cam", "Metal" };
            foreach (string tur in turler)
            {
                decimal toplam = 0;
                foreach (GeriDonusumKaydi kayit in donusumKayitlari)
                    if (kayit.Ogrenci == ogrenci && kayit.AtikTuru == tur && kayit.Durum == DonusumDurumu.Onaylandi) toplam += kayit.Kilogram;
                ozet.Add(tur + "  " + toplam.ToString("0.#") + " kg  " + new string('■', (int)Math.Min(20, toplam)));
            }
            return ozet;
        }

        public List<string> RozetleriGetir(Ogrenci ogrenci)
        {
            decimal kilo = ToplamKilogram(ogrenci);
            List<string> rozetler = new List<string>();
            BasariRozeti[] rozetTanimlari = {
                new BasariRozeti("♻ İlk Adım", 5), new BasariRozeti("🌿 Geri Dönüşüm Dostu", 20),
                new BasariRozeti("🌳 Doğa Koruyucusu", 50)
            };
            foreach (BasariRozeti rozet in rozetTanimlari)
                if (rozet.KazanildiMi(kilo)) rozetler.Add(rozet.Ad);
            if (rozetler.Count == 0) rozetler.Add("İlk rozet için 5 kg geri dönüşüm hedefle.");
            return rozetler;
        }

        public bool AylikHedefiKaydet(Ogrenci ogrenci, decimal hedef)
        {
            if (ogrenci == null || hedef <= 0 || hedef > 500) return false;
            ogrenci.AylikHedefBelirle(hedef);
            VerileriKaydet();
            return true;
        }

        public List<GeriDonusumKaydi> KayitlariGetir(Ogrenci ogrenci)
        {
            List<GeriDonusumKaydi> sonuc = new List<GeriDonusumKaydi>();
            foreach (GeriDonusumKaydi kayit in donusumKayitlari) if (kayit.Ogrenci == ogrenci) sonuc.Add(kayit);
            sonuc.Reverse();
            return sonuc;
        }

        public List<GeriDonusumKaydi> ButunKayitlariGetir()
        {
            List<GeriDonusumKaydi> sonuc = new List<GeriDonusumKaydi>();
            foreach (GeriDonusumKaydi kayit in donusumKayitlari)
                if (kayit.Durum == DonusumDurumu.OnayBekliyor) sonuc.Add(kayit);
            return sonuc;
        }

        public decimal ToplamKilogram(Ogrenci ogrenci)
        {
            decimal toplam = 0;
            foreach (GeriDonusumKaydi kayit in donusumKayitlari) if (kayit.Ogrenci == ogrenci && kayit.Durum == DonusumDurumu.Onaylandi) toplam += kayit.Kilogram;
            return toplam;
        }

        public bool OdulIste(Ogrenci ogrenci, Odul odul)
        {
            if (ogrenci == null || odul == null || odul.Stok <= 0 || ogrenci.Puan < odul.GerekliPuan) return false;

            foreach (OdulTalebi talep in odulTalepleri) if (talep.Ogrenci == ogrenci && talep.Durum == TalepDurumu.Bekliyor) return false;

            odulTalepleri.Add(new OdulTalebi(ogrenci, odul));
            VerileriKaydet();
            return true;
        }

        public List<OdulTalebi> TalepleriGetir()
        {
            return new List<OdulTalebi>(odulTalepleri);
        }

        public OdulTalebi SonTalebiGetir(Ogrenci ogrenci)
        {
            for (int i = odulTalepleri.Count - 1; i >= 0; i--) if (odulTalepleri[i].Ogrenci == ogrenci) return odulTalepleri[i];

            return null;
        }

        public bool TalebiOnayla(OdulTalebi talep)
        {
            if (talep == null || talep.Durum != TalepDurumu.Bekliyor || talep.Odul.Stok <= 0) return false;

            if (!talep.Ogrenci.PuanHarca(talep.Odul.GerekliPuan)) return false;

            talep.Onayla();
            talep.Odul.StokAzalt();
            VerileriKaydet();
            return true;
        }

        private void VerileriKaydet()
        {
            KayitPaketi paket = new KayitPaketi();
            foreach (Kullanici kisi in kullanicilar)
            {
                Ogrenci ogrenci = kisi as Ogrenci;
                paket.Uyeler.Add(new UyeVerisi { AdSoyad = kisi.AdSoyad, KullaniciAdi = kisi.KullaniciAdi,
                    Sifre = kisi.Sifre, Eposta = kisi.Eposta, Telefon = kisi.Telefon,
                    Rol = ogrenci == null ? (kisi is Yonetici ? "Yonetici" : "Elci") : "Ogrenci",
                    Puan = ogrenci == null ? 0 : ogrenci.Puan, AylikHedefKg = ogrenci == null ? 10 : ogrenci.AylikHedefKg });
            }
            foreach (GeriDonusumKaydi kayit in donusumKayitlari)
                paket.Kayitlar.Add(new KayitVerisi { KullaniciAdi = kayit.Ogrenci.KullaniciAdi,
                    AtikTuru = kayit.AtikTuru, Kilogram = kayit.Kilogram, Puan = kayit.KazanilanPuan,
                    Tarih = kayit.Tarih, Durum = kayit.Durum, RedNedeni = kayit.RedNedeni });
            foreach (Odul odul in oduller)
                paket.Oduller.Add(new OdulVerisi { Ad = odul.Ad, Puan = odul.GerekliPuan, Stok = odul.Stok });
            foreach (OdulTalebi talep in odulTalepleri)
                paket.Talepler.Add(new TalepVerisi { KullaniciAdi = talep.Ogrenci.KullaniciAdi,
                    OdulAdi = talep.Odul.Ad, Durum = talep.Durum });
            File.WriteAllText(veriDosyasi, JsonSerializer.Serialize(paket, new JsonSerializerOptions { WriteIndented = true }));
        }

        private void VerileriYukle()
        {
            if (!File.Exists(veriDosyasi)) return;
            try
            {
                KayitPaketi paket = JsonSerializer.Deserialize<KayitPaketi>(File.ReadAllText(veriDosyasi));
                if (paket == null) return;
                kullanicilar.Clear(); odulTalepleri.Clear(); donusumKayitlari.Clear();
                foreach (UyeVerisi uye in paket.Uyeler)
                {
                    Kullanici kisi;
                    if (uye.Rol == "Yonetici") kisi = new Yonetici(uye.AdSoyad, uye.KullaniciAdi, uye.Sifre);
                    else if (uye.Rol == "Elci") kisi = new CevreElcisi(uye.AdSoyad, uye.KullaniciAdi, uye.Sifre);
                    else
                    {
                        Ogrenci yeniOgrenci = new Ogrenci(uye.AdSoyad, uye.KullaniciAdi, uye.Sifre, uye.Eposta, uye.Telefon);
                        yeniOgrenci.PuanEkle(uye.Puan);
                        yeniOgrenci.AylikHedefBelirle(uye.AylikHedefKg);
                        kisi = yeniOgrenci;
                    }
                    kullanicilar.Add(kisi);
                }
                if (kullanicilar.All(kisi => !(kisi is Yonetici))) kullanicilar.Add(new Yonetici("Sınıf Yöneticisi", "admin", "1234"));
                if (kullanicilar.All(kisi => !(kisi is CevreElcisi))) kullanicilar.Add(new CevreElcisi("Çevre Elçisi", "elci", "5678"));
                oduller.Clear();
                foreach (OdulVerisi odul in paket.Oduller) oduller.Add(new Odul(odul.Ad, odul.Puan, odul.Stok));
                foreach (KayitVerisi kayit in paket.Kayitlar)
                {
                    Ogrenci ogrenci = kullanicilar.OfType<Ogrenci>().FirstOrDefault(kisi => kisi.KullaniciAdi == kayit.KullaniciAdi);
                    if (ogrenci != null)
                    {
                        GeriDonusumKaydi yeniKayit = new GeriDonusumKaydi(ogrenci, kayit.AtikTuru, kayit.Kilogram, kayit.Puan);
                        yeniKayit.TarihAyarla(kayit.Tarih);
                        yeniKayit.DurumuYukle(kayit.Durum, kayit.RedNedeni);
                        donusumKayitlari.Add(yeniKayit);
                    }
                }
                foreach (TalepVerisi talep in paket.Talepler)
                {
                    Ogrenci ogrenci = kullanicilar.OfType<Ogrenci>().FirstOrDefault(kisi => kisi.KullaniciAdi == talep.KullaniciAdi);
                    Odul odul = oduller.FirstOrDefault(item => item.Ad == talep.OdulAdi);
                    if (ogrenci != null && odul != null)
                    {
                        OdulTalebi yeniTalep = new OdulTalebi(ogrenci, odul);
                        yeniTalep.DurumuYukle(talep.Durum);
                        odulTalepleri.Add(yeniTalep);
                    }
                }
            }
            catch { /* Bozuk veri dosyası varsa uygulama varsayılan hesaplarla açılır. */ }
        }

        public class KayitPaketi
        {
            public List<UyeVerisi> Uyeler { get; set; } = new List<UyeVerisi>();
            public List<KayitVerisi> Kayitlar { get; set; } = new List<KayitVerisi>();
            public List<OdulVerisi> Oduller { get; set; } = new List<OdulVerisi>();
            public List<TalepVerisi> Talepler { get; set; } = new List<TalepVerisi>();
        }
        public class UyeVerisi { public string AdSoyad { get; set; } public string KullaniciAdi { get; set; } public string Sifre { get; set; } public string Eposta { get; set; } public string Telefon { get; set; } public string Rol { get; set; } public int Puan { get; set; } public decimal AylikHedefKg { get; set; } = 10; }
        public class KayitVerisi { public string KullaniciAdi { get; set; } public string AtikTuru { get; set; } public decimal Kilogram { get; set; } public int Puan { get; set; } public DateTime Tarih { get; set; } public DonusumDurumu Durum { get; set; } public string RedNedeni { get; set; } }
        public class OdulVerisi { public string Ad { get; set; } public int Puan { get; set; } public int Stok { get; set; } }
        public class TalepVerisi { public string KullaniciAdi { get; set; } public string OdulAdi { get; set; } public TalepDurumu Durum { get; set; } }
    }
}

