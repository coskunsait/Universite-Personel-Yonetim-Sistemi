using System;
using System.Windows.Forms;

namespace UniversitePersonelYonetimi
{
    public partial class Form1 : Form
    {
        private UniversiteYonetimi yonetim;

        public Form1()
        {
            InitializeComponent();
            yonetim = new UniversiteYonetimi();

            cmbTur.Items.AddRange(new object[] {
                "Profesör",
                "Doçent",
                "Dr. Öğretim Üyesi",
                "Araştırma Görevlisi",
                "Memur",
                "Teknik Personel",
                "Kısmi Zamanlı Öğrenci"
            });
            cmbTur.SelectedIndex = 0;

            // Program açıldığında mevcut 13 kişilik kadroyu ekranda göster
            rtbSonuc.Text = yonetim.TumPersonelleriListeleMetin();
        }

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Sadece Prof, Doç ve Dr. Öğr. Üyesi için ders saati kutusunu aktif et
            bool dersSaatiGerekli = cmbTur.SelectedIndex <= 2;
            numDersSaati.Enabled = dersSaatiGerekli;
            if (!dersSaatiGerekli)
            {
                numDersSaati.Value = 0;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();

            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(soyad))
            {
                MessageBox.Show("Lütfen ad ve soyad alanlarını doldurun.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int dersSaati = (int)numDersSaati.Value;

            try
            {
                personel yeni = null;

                switch (cmbTur.SelectedIndex)
                {
                    case 0: yeni = new professor(ad, soyad, dersSaati); break;
                    case 1: yeni = new docent(ad, soyad, dersSaati); break;
                    case 2: yeni = new drogruyesi(ad, soyad, dersSaati); break;
                    case 3: yeni = new arasgor(ad, soyad); break;
                    case 4: yeni = new memur(ad, soyad); break;
                    case 5: yeni = new teknikPersonel(ad, soyad); break;
                    case 6: yeni = new ogrenci(ad, soyad); break;
                }

                if (yonetim.HaziranZammiUygulandi && yeni is IZamYapilabilir zamliYeni)
                {
                    zamliYeni.ZamUygula();
                }

                yonetim.PersonelEkle(yeni);

                txtAd.Clear();
                txtSoyad.Clear();
                rtbSonuc.Text = yonetim.TumPersonelleriListeleMetin();

                MessageBox.Show("Yeni çalışan eklendi:\n" + yeni.BilgiGetir(), "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Sınır Aşıldı",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            rtbSonuc.Text = yonetim.TumPersonelleriListeleMetin();
        }

        private void btnAylikGider_Click(object sender, EventArgs e)
        {
            decimal gider = yonetim.AylikToplamGiderHesapla();
            rtbSonuc.Text = $"Güncel Aylık Toplam Maaş Gideri: {gider:N2} TL\n" +
                            $"Toplam Personel Sayısı: {yonetim.TumPersoneller.Count}";
        }

        private void btnZamUygula_Click(object sender, EventArgs e)
        {
            string mesaj = yonetim.HaziranZammiUygula();
            MessageBox.Show(mesaj, "Haziran Zammı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            rtbSonuc.Text = yonetim.TumPersonelleriListeleMetin();
        }

        private void btnSimulasyon_Click(object sender, EventArgs e)
        {
            rtbSonuc.Text = yonetim.OnIkiAylikSimulasyonMetni();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            rtbSonuc.Clear();
        }
    }
}