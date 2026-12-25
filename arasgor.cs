namespace UniversitePersonelYonetimi
{
    // Sabit 100.000 TL (ders ücreti yok)
    public class arasgor : akademik
    {
        public arasgor(string ad, string soyad)
            : base(ad, soyad, 100000m, 0, 0m)
        {
        }
    }
}