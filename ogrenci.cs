using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversitePersonelYonetimi
{
        // Personel sınıfından türeyen ve maksimum 2 kişiyle sınırlı kısmi zamanlı öğrenci sınıfı
        public class ogrenci : personel
        {
            // Üniversite genelinde toplam kaç öğrenci oluşturulduğunu sayar
            private static int ogrenciSayisi = 0;

            public ogrenci(string ad, string soyad) : base(ad, soyad, 30000m)
            {
                if (ogrenciSayisi >= 2)
                {
                    throw new InvalidOperationException("Üniversitede dönemsel olarak maksimum 2 kısmi zamanlı öğrenci çalıştırılabilir.");
                }
                ogrenciSayisi++;
            }

            // Öğrencinin maaşı sabit 30.000 TL'dir
            public override decimal MaasHesapla()
            {
                return SabitUcret;
            }
        }
}
