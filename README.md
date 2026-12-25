# Üniversite Personel Yönetim Sistemi

Muğla Sıtkı Koçman Üniversitesi Fethiye İşletme Fakültesi Yönetim Bilişim Sistemleri Bölümü **Nesne Tabanlı Programlama** dersi kapsamında, 4 kişilik ekiple geliştirilen **C# (.NET Framework 4.7.2)** ve **Windows Forms** tabanlı masaüstü personel ve maaş yönetim uygulaması.

## Özellikler
- **Varsayılan Kadro:** Açılışta 13 kişilik örnek kadro (1 Profesör, 2 Doçent, 3 Dr. Öğr. Üyesi, 2 Araştırma Görevlisi, 2 Memur, 1 Teknik Personel, 2 Kısmi Zamanlı Öğrenci) otomatik yüklenir.
- **Dinamik Personel Ekleme:** ComboBox üzerinden seçilen unvana göre ders saati girişi yalnızca Prof., Doç. ve Dr. Öğr. Üyesi için aktifleşir; geçersiz/eksik girişler doğrulanır.
- **Kısıt Yönetimi:** Dönemsel maksimum 2 kısmi zamanlı öğrenci sınırı `ogrenci` sınıfı içinde `InvalidOperationException` ile korunur ve arayüzde `try-catch` ile yakalanır.
- **Haziran Zammı & Mükerrer Zam Koruması:** Akademik kadroda sabit +%20 ve ders saati +%50, idari kadroda +%30 zam uygulanır; öğrencilere zam yapılmaz.
- **12 Aylık Maaş Simülasyonu:** Ocak–Aralık dönemi için kategori bazlı aylık ve yıllık gider dökümü üretilir; 6. ayda zam otomatik devreye alınır.

## Mimari ve NYP (OOP) İlkeleri
Proje iş mantığını kullanıcı arayüzünden (`Form1`) ayıran 15 adet C# kaynak dosyasından oluşur:
- **Soyutlama (`abstract`):** `personel`, `akademik` ve `idari` sınıfları ile `MaasHesapla()` metodu.
- **Kalıtım (`Inheritance`):** 3 katmanlı sınıf hiyerarşisi (`personel` → `akademik` / `idari` → somut unvanlar).
- **Arayüz (`Interface`):** Zam yeteneği yalnızca `akademik` ve `idari` kadrolara `IZamYapilabilir` arayüzüyle uygulanır.
- **Çok Biçimlilik (`Polymorphism`):** Tüm çalışanlar tek `List<personel>` koleksiyonunda tutulur; maaş ve zam çağrıları çalışma zamanında nesnenin gerçek türüne göre yürütülür.
- **Kapsülleme (`Encapsulation`):** Ücret alanları `protected set` ile, öğrenci sayacı `private static` ile dış müdahaleye kapatılır.

## Başlangıç Kadrosu Bütçe Özeti
| Dönem | Akademik | İdari | Öğrenci | Aylık Toplam | Dönem Toplamı |
| :--- | ---: | ---: | ---: | ---: | ---: |
| Ocak – Mayıs (5 Ay) | 1.204.000,00 TL | 276.000,00 TL | 60.000,00 TL | 1.540.000,00 TL | 7.700.000,00 TL |
| Haziran – Aralık (7 Ay) | 1.473.000,00 TL | 358.800,00 TL | 60.000,00 TL | 1.891.800,00 TL | 13.242.600,00 TL |
| **12 Ay Genel Toplam** | **16.331.000,00 TL** | **3.891.600,00 TL** | **720.000,00 TL** | **—** | **20.942.600,00 TL** |

## Proje Yönetimi ve Dokümantasyon
Süreç 6 iş paketine (WBS: Çekirdek Mimari, Akademik Modül, İdari & Simülasyon Motoru, Windows Forms UI, UML & Rapor, Entegrasyon & Test) bölünerek 4 ekip üyesi arasında paylaştırılmıştır. **UML Use Case, Sınıf (Class) ve Sıralama (Sequence)** diyagramları, arayüz tanıtımları ve test senaryoları repo içindeki proje raporunda yer almaktadır.

## Çalıştırma
1. Repoyu klonlayın veya yeşil **Code → Download ZIP** butonuyla indirin.
2. Visual Studio ile çözüm dosyasını (`.sln` / `.slnx`) açın.
3. `Ctrl + Shift + B` ile derleyip `F5` ile çalıştırın (.NET Framework 4.7.2 gereklidir).

## Geliştirme Ekibi
- **Sait Murat Coşkun** (Ekip Lideri) — Çekirdek Mimari, UML & Entegrasyon
- 4 kişilik Yönetim Bilişim Sistemleri proje ekibi
