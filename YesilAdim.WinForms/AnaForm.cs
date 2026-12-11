using System;
using System.Collections.Generic;
using System.Windows.Forms;
using YesilAdim.Core;

namespace YesilAdim.WinForms
{
    public partial class AnaForm : Form
    {
        private readonly SinifProjesi sinifProjesi;
        private Ogrenci girisYapanOgrenci;

        public AnaForm()
        {
            InitializeComponent();
            sinifProjesi = new SinifProjesi();

            comboBox1.Items.Add("Kağıt");
            comboBox1.Items.Add("Plastik");
            comboBox1.Items.Add("Cam");
            comboBox1.Items.Add("Metal");
            comboBox1.SelectedIndex = 0;
            comboBox2.DataSource = sinifProjesi.OdulleriGetir();
            comboBox2.DisplayMember = "GorunenAd";
            comboBox3.DataSource = sinifProjesi.OdulleriGetir();
            comboBox3.DisplayMember = "GorunenAd";
            comboBox3.SelectedIndexChanged += cmbStokOdulu_SelectedIndexChanged;

            tabPage3.Enabled = false;
            tabPage4.Enabled = false;
            tabPage5.Enabled = false;
            PuanOnizlemesiniGoster();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            bool kayitOlustu = sinifProjesi.UyeOl(
                textBox3.Text.Trim(),
                textBox4.Text.Trim(),
                textBox5.Text,
                textBox6.Text.Trim(),
                textBox7.Text.Trim());

            if (kayitOlustu)
            {
                MessageBox.Show("Üyelik oluşturuldu. Şimdi giriş yapabilirsin.", "Yeşil Adım");
                textBox1.Text = textBox4.Text.Trim();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                textBox6.Clear();
                textBox7.Clear();
                tabControl1.SelectedTab = tabPage1;
            }
            else MessageBox.Show("Bilgileri kontrol et. Kullanıcı adı daha önce alınmış olabilir.", "Üyelik oluşturulamadı");
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = textBox1.Text.Trim();
            Kullanici kullanici = sinifProjesi.GirisYap(kullaniciAdi, textBox2.Text);

            if (kullanici is Ogrenci)
            {
                girisYapanOgrenci = (Ogrenci)kullanici;
                textBox9.Text = girisYapanOgrenci.Eposta;
                textBox10.Text = girisYapanOgrenci.Telefon;
                OdulKatalogunuGoster();
                tabPage3.Enabled = true;
                tabPage4.Enabled = false;
                tabPage5.Enabled = false;
                label17.Text = "Merhaba, " + kullanici.AdSoyad + " • " + kullanici.RolAdiniGetir() + "!";
                OgrenciBilgileriniGoster();
                tabControl1.SelectedTab = tabPage3;
            }
            else if (kullanici is CevreElcisi)
            {
                girisYapanOgrenci = null;
                tabPage3.Enabled = false;
                tabPage4.Enabled = true;
                tabPage5.Enabled = false;
                label40.Text = kullanici.RolAdiniGetir() + " • Kayıt Kontrolü";
                BekleyenKayitlariGoster();
                tabControl1.SelectedTab = tabPage4;
            }
            else if (kullanici is Yonetici)
            {
                girisYapanOgrenci = null;
                tabPage3.Enabled = false;
                tabPage4.Enabled = false;
                tabPage5.Enabled = true;
                label36.Text = kullanici.RolAdiniGetir() + " • ödül onayları";
                OdulTalepleriniGoster();
                StokBilgisiniGoster();
                tabControl1.SelectedTab = tabPage5;
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş yapılamadı");
            }
        }

        private void cmbAtikTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            PuanOnizlemesiniGoster();
        }

        private void nudKilogram_ValueChanged(object sender, EventArgs e)
        {
            PuanOnizlemesiniGoster();
        }

        private void PuanOnizlemesiniGoster()
        {
            if (comboBox1.SelectedItem == null) return;
            string atikTuru = comboBox1.SelectedItem.ToString();
            int puan = sinifProjesi == null ? 0 : sinifProjesi.PuanHesapla(atikTuru, numericUpDown1.Value);
            label27.Text = "Bu kayıtla kazanacağın puan: " + puan;
        }

        private void btnDonusumEkle_Click(object sender, EventArgs e)
        {
            if (girisYapanOgrenci == null) return;

            string atikTuru = comboBox1.SelectedItem.ToString();
            decimal kilogram = numericUpDown1.Value;
            GeriDonusumKaydi kayit = sinifProjesi.DonusumEkle(girisYapanOgrenci, atikTuru, kilogram);

            if (kayit == null)
            {
                label31.Text = "Kilo miktarını ve atık türünü kontrol et.";
                return;
            }

            OgrenciBilgileriniGoster();
            label31.Text = "Kayıt elçi onayına gönderildi. Onaylanınca +" + kayit.KazanilanPuan + " puan kazanacaksın.";
        }

        private void btnOdulTalepEt_Click(object sender, EventArgs e)
        {
            if (girisYapanOgrenci == null) return;

            Odul secilenOdul = comboBox2.SelectedItem as Odul;
            if (secilenOdul == null) return;

            bool istekOlustu = sinifProjesi.OdulIste(girisYapanOgrenci, secilenOdul);
            if (istekOlustu) label31.Text = secilenOdul.Ad + " talebin yönetici onayına gönderildi.";
            else if (girisYapanOgrenci.Puan < secilenOdul.GerekliPuan) label31.Text = "Bu ödül için " + secilenOdul.GerekliPuan + " puana ulaşmalısın.";
            else if (secilenOdul.Stok <= 0) label31.Text = "Bu ödül şu anda stokta yok.";
            else label31.Text = "Bekleyen bir ödül talebin var. Önce yönetici onayını bekle.";
        }

        private void btnOdulOnayla_Click(object sender, EventArgs e)
        {
            List<OdulTalebi> talepler = sinifProjesi.TalepleriGetir();
            int seciliSira = listBox3.SelectedIndex;

            if (seciliSira < 0 || seciliSira >= talepler.Count)
            {
                MessageBox.Show("Önce listeden bir talep seç.", "Talep seçilmedi");
                return;
            }

            bool onaylandi = sinifProjesi.TalebiOnayla(talepler[seciliSira]);
            if (onaylandi) label38.Text = "Talep onaylandı; öğrencinin puanı ödül için düşüldü.";
            else label38.Text = "Talep daha önce onaylanmış veya öğrencinin puanı yetmiyor.";

            OdulTalepleriniGoster();
            StokBilgisiniGoster();
        }

        private void btnKayitOnayla_Click(object sender, EventArgs e)
        {
            List<GeriDonusumKaydi> kayitlar = sinifProjesi.ButunKayitlariGetir();
            int secim = listBox4.SelectedIndex;
            if (secim < 0 || secim >= kayitlar.Count)
            {
                MessageBox.Show("Onaylamak için bekleyen bir kayıt seç.", "Kayıt seçilmedi");
                return;
            }
            bool onaylandi = sinifProjesi.DonusumuOnayla(kayitlar[secim]);
            label42.Text = onaylandi ? "Kayıt onaylandı; puan öğrenciye eklendi." : "Bu kayıt daha önce onaylanmış.";
            BekleyenKayitlariGoster();
        }

        private void btnKaydiReddet_Click(object sender, EventArgs e)
        {
            List<GeriDonusumKaydi> kayitlar = sinifProjesi.ButunKayitlariGetir();
            int secim = listBox4.SelectedIndex;
            if (secim < 0 || secim >= kayitlar.Count)
            {
                MessageBox.Show("Reddetmek için bekleyen bir kayıt seç.", "Kayıt seçilmedi");
                return;
            }
            bool reddedildi = sinifProjesi.DonusumuReddet(kayitlar[secim], textBox8.Text.Trim());
            label42.Text = reddedildi ? "Kayıt gerekçesiyle reddedildi." : "Kısa bir red gerekçesi yaz.";
            textBox8.Clear();
            BekleyenKayitlariGoster();
        }

        private void btnProfilKaydet_Click(object sender, EventArgs e)
        {
            bool guncellendi = sinifProjesi.UyeBilgileriniGuncelle(girisYapanOgrenci,
                textBox9.Text.Trim(), textBox10.Text.Trim());
            label31.Text = guncellendi ? "İletişim bilgilerin kaydedildi." : "E-posta ve telefon alanlarını doldur.";
        }

        private void cmbStokOdulu_SelectedIndexChanged(object sender, EventArgs e)
        {
            Odul odul = comboBox3.SelectedItem as Odul;
            if (odul != null) numericUpDown2.Value = Math.Min(numericUpDown2.Maximum, odul.Stok);
        }

        private void btnStokGuncelle_Click(object sender, EventArgs e)
        {
            Odul odul = comboBox3.SelectedItem as Odul;
            if (sinifProjesi.StokGuncelle(odul, (int)numericUpDown2.Value))
            {
                StokBilgisiniGoster();
                label38.Text = "Ödül stoğu güncellendi.";
            }
        }

        private void StokBilgisiniGoster()
        {
            int secim = comboBox3.SelectedIndex;
            comboBox3.DataSource = null;
            comboBox3.DataSource = sinifProjesi.OdulleriGetir();
            comboBox3.DisplayMember = "GorunenAd";
            if (secim >= 0 && secim < comboBox3.Items.Count) comboBox3.SelectedIndex = secim;
        }

        private void OdulKatalogunuGoster()
        {
            comboBox2.DataSource = null;
            comboBox2.DataSource = sinifProjesi.OdulleriGetir();
            comboBox2.DisplayMember = "GorunenAd";
        }

        private void BekleyenKayitlariGoster()
        {
            listBox4.Items.Clear();
            List<GeriDonusumKaydi> kayitlar = sinifProjesi.ButunKayitlariGetir();
            string arama = textBox11.Text.Trim();
            string atikFiltresi = comboBox4.SelectedItem == null ? "Tüm atıklar" : comboBox4.SelectedItem.ToString();
            int eslesen = 0;
            foreach (GeriDonusumKaydi kayit in kayitlar)
            {
                if (!kayit.Ogrenci.AdSoyad.Contains(arama, StringComparison.OrdinalIgnoreCase)) continue;
                if (atikFiltresi != "Tüm atıklar" && kayit.AtikTuru != atikFiltresi) continue;
                listBox4.Items.Add(kayit.Ogrenci.AdSoyad + " • " + kayit.AtikTuru + " • " +
                    kayit.Kilogram + " kg • +" + kayit.KazanilanPuan + " puan • " + kayit.Durum);
                eslesen++;
            }
            if (eslesen == 0) listBox4.Items.Add("Filtreye uygun bekleyen kayıt yok.");
        }

        private void FiltreDegisti(object sender, EventArgs e) { BekleyenKayitlariGoster(); }

        private void btnHedefKaydet_Click(object sender, EventArgs e)
        {
            if (girisYapanOgrenci == null) return;
            sinifProjesi.AylikHedefiKaydet(girisYapanOgrenci, numericUpDown3.Value);
            OgrenciBilgileriniGoster();
        }

        private void OgrenciBilgileriniGoster()
        {
            label19.Text = girisYapanOgrenci.Puan.ToString();
            label21.Text = sinifProjesi.ToplamKilogram(girisYapanOgrenci).ToString("0.##") + " kg";
            numericUpDown3.Value = Math.Max(numericUpDown3.Minimum, Math.Min(numericUpDown3.Maximum, girisYapanOgrenci.AylikHedefKg));
            decimal buAy = sinifProjesi.BuAyToplamKilogram(girisYapanOgrenci);
            label48.Text = "Bu ay: " + buAy.ToString("0.#") + " / " + girisYapanOgrenci.AylikHedefKg.ToString("0.#") + " kg";
            label47.Text = "Sınıf toplamı: " + sinifProjesi.SinifToplamKilogram().ToString("0.#") + " kg";
            listBox6.Items.Clear();
            foreach (string satir in sinifProjesi.AtikTurlerineGoreOzet(girisYapanOgrenci)) listBox6.Items.Add(satir);
            listBox7.Items.Clear();
            foreach (string rozet in sinifProjesi.RozetleriGetir(girisYapanOgrenci)) listBox7.Items.Add(rozet);
            listBox1.Items.Clear();
            List<GeriDonusumKaydi> kayitlar = sinifProjesi.KayitlariGetir(girisYapanOgrenci);

            foreach (GeriDonusumKaydi kayit in kayitlar) listBox1.Items.Add(kayit);

            if (kayitlar.Count == 0) listBox1.Items.Add("İlk geri dönüşüm kaydını ekleyerek başlayabilirsin.");

            listBox2.Items.Clear();
            List<OdulTalebi> talepler = sinifProjesi.TalepleriGetir();
            foreach (OdulTalebi talep in talepler) if (talep.Ogrenci == girisYapanOgrenci && talep.Durum == TalepDurumu.Onaylandi) listBox2.Items.Add(talep.Odul.Ad + "  •  " + talep.Odul.GerekliPuan + " puan");
            if (listBox2.Items.Count == 0) listBox2.Items.Add("Henüz onaylanan ödül yok.");
            listBox5.Items.Clear();
            List<Ogrenci> siralama = sinifProjesi.SiralamayiGetir();
            for (int i = 0; i < siralama.Count; i++) listBox5.Items.Add((i + 1) + ". " + siralama[i].AdSoyad + " • " + siralama[i].Puan + " puan");
        }

        private void OdulTalepleriniGoster()
        {
            listBox3.Items.Clear();
            List<OdulTalebi> talepler = sinifProjesi.TalepleriGetir();

            foreach (OdulTalebi talep in talepler)
            {
                string satir = talep.Ogrenci.AdSoyad + " (" + talep.Ogrenci.KullaniciAdi + ")  •  " +
                    talep.Odul.Ad + " - " + talep.Odul.GerekliPuan + " puan  •  " + talep.Durum;
                listBox3.Items.Add(satir);
            }

            if (talepler.Count == 0) listBox3.Items.Add("Henüz ödül talebi yok.");
        }
    }
}



