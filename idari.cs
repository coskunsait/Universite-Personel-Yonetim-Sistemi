namespace UniversitePersonelYonetimi
{
    // İdari personellerin ortak özelliklerini ve Haziran zammını tanımlayan soyut ara sınıf
    public abstract class idari : personel, IZamYapilabilir
    {
        protected idari(string ad, string soyad, decimal sabitUcret)
            : base(ad, soyad, sabitUcret)
        {
        }

        public override decimal MaasHesapla()
        {
            return SabitUcret;
        }

        // İdari kadro Haziran zammı: %30 zam
        public virtual void ZamUygula()
        {
            SabitUcret += SabitUcret * 0.30m;
        }
    }
}