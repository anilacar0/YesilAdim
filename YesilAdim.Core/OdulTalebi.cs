namespace YesilAdim.Core
{
    public enum TalepDurumu
    {
        Bekliyor,
        Onaylandi
    }

    public class OdulTalebi
    {
        public Ogrenci Ogrenci { get; private set; }
        public Odul Odul { get; private set; }
        public TalepDurumu Durum { get; private set; }

        public OdulTalebi(Ogrenci ogrenci, Odul odul)
        {
            Ogrenci = ogrenci;
            Odul = odul;
            Durum = TalepDurumu.Bekliyor;
        }

        public void Onayla()
        {
            Durum = TalepDurumu.Onaylandi;
        }

        public void DurumuYukle(TalepDurumu durum) { Durum = durum; }
    }
}

