namespace UniversitePersonelYonetimi
{
    // Akademik personellerin ortak özelliklerini ve Haziran zammını tanımlayan soyut ara sınıf
    public abstract class akademik : personel, IZamYapilabilir
    {
        public int DersSaati { get; set; }
        public decimal DersSaatiUcreti { get; protected set; }

        protected akademik(string ad, string soyad, decimal sabitUcret, int dersSaati, decimal dersSaatiUcreti)
            : base(ad, soyad, sabitUcret)
        {
            DersSaati = dersSaati;
            DersSaatiUcreti = dersSaatiUcreti;
        }

        public override decimal MaasHesapla()
        {
            return SabitUcret + (DersSaati * DersSaatiUcreti);
        }

        // Akademik kadro Haziran zammı: Sabit ücrete %20, ders saati ücretine %50 zam
        public virtual void ZamUygula()
        {
            SabitUcret += SabitUcret * 0.20m;
            DersSaatiUcreti += DersSaatiUcreti * 0.50m;
        }

        public override string BilgiGetir()
        {
            if (DersSaati > 0)
            {
                return $"{GetType().Name.ToUpper()} | {Ad} {Soyad} | Ders Saati: {DersSaati} | Aylık Maaş: {MaasHesapla():N2} TL";
            }
            return base.BilgiGetir();
        }
    }
}