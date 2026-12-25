using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversitePersonelYonetimi
{
        // Tüm çalışanların türetileceği soyut (abstract) ana sınıf
        public abstract class personel
        {
            public string Ad { get; set; }
            public string Soyad { get; set; }
            public decimal SabitUcret { get; protected set; }

            // Alt sınıflar oluşturulurken ad, soyad ve sabit maaş bilgisini buraya gönderir
            protected personel(string ad, string soyad, decimal sabitUcret)
            {
                Ad = ad;
                Soyad = soyad;
                SabitUcret = sabitUcret;
            }

            // Her alt sınıfın kendi maaş kuralına göre dolduracağı (override) çok biçimli metot
            public abstract decimal MaasHesapla();

            // Listeleme ekranında personelin özet bilgisini döndürür
            public virtual string BilgiGetir()
            {
                return $"{GetType().Name.ToUpper()} | {Ad} {Soyad} | Aylık Maaş: {MaasHesapla():N2} TL";
            }
        }
}
