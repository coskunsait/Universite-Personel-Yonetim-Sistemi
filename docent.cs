namespace UniversitePersonelYonetimi
{
    // Sabit 160.000 TL + ders saati başına 2.000 TL
    public class docent : akademik
    {
        public docent(string ad, string soyad, int dersSaati)
            : base(ad, soyad, 160000m, dersSaati, 2000m)
        {
        }
    }
}