namespace UniversitePersonelYonetimi
{
    // Sabit 200.000 TL + ders saati başına 3.000 TL
    public class professor : akademik
    {
        public professor(string ad, string soyad, int dersSaati)
            : base(ad, soyad, 200000m, dersSaati, 3000m)
        {
        }
    }
}