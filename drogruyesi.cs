namespace UniversitePersonelYonetimi
{
    // Sabit 130.000 TL + ders saati başına 1.000 TL
    public class drogruyesi : akademik
    {
        public drogruyesi(string ad, string soyad, int dersSaati)
            : base(ad, soyad, 130000m, dersSaati, 1000m)
        {
        }
    }
}