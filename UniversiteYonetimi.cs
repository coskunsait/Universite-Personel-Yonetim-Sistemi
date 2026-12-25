using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UniversitePersonelYonetimi
{
    public class UniversiteYonetimi
    {
        public List<personel> TumPersoneller { get; private set; }
        public bool HaziranZammiUygulandi { get; private set; }

        public UniversiteYonetimi()
        {
            TumPersoneller = new List<personel>();
            HaziranZammiUygulandi = false;
            VarsayilanKadroyuYukle();
        }

        private void VarsayilanKadroyuYukle()
        {
            TumPersoneller.Add(new professor("Ahmet", "Yılmaz", 10));

            TumPersoneller.Add(new docent("Ayşe", "Kaya", 8));
            TumPersoneller.Add(new docent("Murat", "Demir", 12));

            TumPersoneller.Add(new drogruyesi("Elif", "Çelik", 10));
            TumPersoneller.Add(new drogruyesi("Emre", "Şahin", 6));
            TumPersoneller.Add(new drogruyesi("Zeynep", "Arslan", 8));

            TumPersoneller.Add(new arasgor("Burak", "Öztürk"));
            TumPersoneller.Add(new arasgor("Selin", "Aydın"));

            TumPersoneller.Add(new memur("Mehmet", "Yıldız"));
            TumPersoneller.Add(new memur("Fatma", "Koç"));

            TumPersoneller.Add(new teknikPersonel("Can", "Aksoy"));

            TumPersoneller.Add(new ogrenci("Ece", "Korkmaz"));
            TumPersoneller.Add(new ogrenci("Deniz", "Güneş"));
        }

        public void PersonelEkle(personel yeniPersonel)
        {
            TumPersoneller.Add(yeniPersonel);
        }

        public string TumPersonelleriListeleMetin()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine("              ÜNİVERSİTE PERSONEL LİSTESİ");
            sb.AppendLine("============================================================");

            for (int i = 0; i < TumPersoneller.Count; i++)
            {
                sb.AppendLine($"{i + 1,2}. {TumPersoneller[i].BilgiGetir()}");
            }

            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine($"Toplam Çalışan Sayısı : {TumPersoneller.Count}");
            sb.AppendLine($"Aylık Toplam Gider    : {AylikToplamGiderHesapla():N2} TL");
            return sb.ToString();
        }

        public decimal AylikToplamGiderHesapla()
        {
            decimal toplam = 0m;
            foreach (personel p in TumPersoneller)
            {
                toplam += p.MaasHesapla();
            }
            return toplam;
        }

        public string HaziranZammiUygula()
        {
            if (HaziranZammiUygulandi)
            {
                return "Haziran zammı daha önce uygulanmış!";
            }

            foreach (personel p in TumPersoneller)
            {
                if (p is IZamYapilabilir zamliPersonel)
                {
                    zamliPersonel.ZamUygula();
                }
            }

            HaziranZammiUygulandi = true;
            return "Haziran zammı uygulandı!\n(Akademik: +%20 sabit / +%50 ders saati, İdari: +%30)";
        }

        public string OnIkiAylikSimulasyonMetni()
        {
            string[] aylar = {
                "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran",
                "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık"
            };

            StringBuilder sb = new StringBuilder();
            decimal yillikToplamGider = 0m;

            sb.AppendLine("============================================================");
            sb.AppendLine("            12 AYLIK MAAŞ VE GİDER SİMÜLASYONU");
            sb.AppendLine("============================================================");

            if (HaziranZammiUygulandi)
            {
                sb.AppendLine("(Not: Haziran zammı daha önce uygulandığı için güncel maaşlarla hesaplandı.)");
            }

            for (int ay = 1; ay <= 12; ay++)
            {
                if (ay == 6 && !HaziranZammiUygulandi)
                {
                    sb.AppendLine("\n>>> HAZİRAN AYI ZAMMI OTOMATİK UYGULANIYOR... <<<");
                    sb.AppendLine(HaziranZammiUygula());
                }

                decimal akademikToplam = TumPersoneller.Where(p => p is akademik).Sum(p => p.MaasHesapla());
                decimal idariToplam = TumPersoneller.Where(p => p is idari).Sum(p => p.MaasHesapla());
                decimal ogrenciToplam = TumPersoneller.Where(p => p is ogrenci).Sum(p => p.MaasHesapla());
                decimal aylikToplam = akademikToplam + idariToplam + ogrenciToplam;

                yillikToplamGider += aylikToplam;

                sb.AppendLine($"\n[{ay}. Ay - {aylar[ay - 1]}]");
                sb.AppendLine($"  Akademik Kadro Gideri : {akademikToplam,15:N2} TL");
                sb.AppendLine($"  İdari Kadro Gideri    : {idariToplam,15:N2} TL");
                sb.AppendLine($"  Öğrenci Gideri        : {ogrenciToplam,15:N2} TL");
                sb.AppendLine($"  AYLIK TOPLAM GİDER    : {aylikToplam,15:N2} TL");
            }

            sb.AppendLine("\n============================================================");
            sb.AppendLine($"12 AY SONUNDA TOPLAM GİDER: {yillikToplamGider:N2} TL");
            sb.AppendLine("============================================================");

            return sb.ToString();
        }
    }
}