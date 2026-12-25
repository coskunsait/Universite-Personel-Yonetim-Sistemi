namespace UniversitePersonelYonetimi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpEkle = new System.Windows.Forms.GroupBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.numDersSaati = new System.Windows.Forms.NumericUpDown();
            this.lblDersSaati = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.grpIslemler = new System.Windows.Forms.GroupBox();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSimulasyon = new System.Windows.Forms.Button();
            this.btnZamUygula = new System.Windows.Forms.Button();
            this.btnAylikGider = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.grpCikti = new System.Windows.Forms.GroupBox();
            this.rtbSonuc = new System.Windows.Forms.RichTextBox();
            this.grpEkle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDersSaati)).BeginInit();
            this.grpIslemler.SuspendLayout();
            this.grpCikti.SuspendLayout();
            this.SuspendLayout();

            // grpEkle
            this.grpEkle.Controls.Add(this.btnEkle);
            this.grpEkle.Controls.Add(this.numDersSaati);
            this.grpEkle.Controls.Add(this.lblDersSaati);
            this.grpEkle.Controls.Add(this.txtSoyad);
            this.grpEkle.Controls.Add(this.lblSoyad);
            this.grpEkle.Controls.Add(this.txtAd);
            this.grpEkle.Controls.Add(this.lblAd);
            this.grpEkle.Controls.Add(this.cmbTur);
            this.grpEkle.Controls.Add(this.lblTur);
            this.grpEkle.Location = new System.Drawing.Point(15, 15);
            this.grpEkle.Name = "grpEkle";
            this.grpEkle.Size = new System.Drawing.Size(290, 290);
            this.grpEkle.TabIndex = 0;
            this.grpEkle.TabStop = false;
            this.grpEkle.Text = "Yeni Çalışan Ekle";

            // lblTur
            this.lblTur.AutoSize = true;
            this.lblTur.Location = new System.Drawing.Point(15, 28);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(78, 13);
            this.lblTur.Text = "Personel Türü:";

            // cmbTur
            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTur.FormattingEnabled = true;
            this.cmbTur.Location = new System.Drawing.Point(15, 48);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Size = new System.Drawing.Size(255, 21);
            this.cmbTur.TabIndex = 0;
            this.cmbTur.SelectedIndexChanged += new System.EventHandler(this.cmbTur_SelectedIndexChanged);

            // lblAd
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(15, 82);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(23, 13);
            this.lblAd.Text = "Ad:";

            // txtAd
            this.txtAd.Location = new System.Drawing.Point(15, 102);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(255, 20);
            this.txtAd.TabIndex = 1;

            // lblSoyad
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(15, 136);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(40, 13);
            this.lblSoyad.Text = "Soyad:";

            // txtSoyad
            this.txtSoyad.Location = new System.Drawing.Point(15, 156);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(255, 20);
            this.txtSoyad.TabIndex = 2;

            // lblDersSaati
            this.lblDersSaati.AutoSize = true;
            this.lblDersSaati.Location = new System.Drawing.Point(15, 190);
            this.lblDersSaati.Name = "lblDersSaati";
            this.lblDersSaati.Size = new System.Drawing.Size(87, 13);
            this.lblDersSaati.Text = "Aylık Ders Saati:";

            // numDersSaati
            this.numDersSaati.Location = new System.Drawing.Point(15, 210);
            this.numDersSaati.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.numDersSaati.Name = "numDersSaati";
            this.numDersSaati.Size = new System.Drawing.Size(255, 20);
            this.numDersSaati.TabIndex = 3;
            this.numDersSaati.Value = new decimal(new int[] { 8, 0, 0, 0 });

            // btnEkle
            this.btnEkle.Location = new System.Drawing.Point(15, 244);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(255, 32);
            this.btnEkle.TabIndex = 4;
            this.btnEkle.Text = "Çalışan Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            // grpIslemler
            this.grpIslemler.Controls.Add(this.btnTemizle);
            this.grpIslemler.Controls.Add(this.btnSimulasyon);
            this.grpIslemler.Controls.Add(this.btnZamUygula);
            this.grpIslemler.Controls.Add(this.btnAylikGider);
            this.grpIslemler.Controls.Add(this.btnListele);
            this.grpIslemler.Location = new System.Drawing.Point(15, 315);
            this.grpIslemler.Name = "grpIslemler";
            this.grpIslemler.Size = new System.Drawing.Size(290, 290);
            this.grpIslemler.TabIndex = 1;
            this.grpIslemler.TabStop = false;
            this.grpIslemler.Text = "Yönetim İşlemleri";

            // btnListele
            this.btnListele.Location = new System.Drawing.Point(15, 30);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(255, 42);
            this.btnListele.TabIndex = 0;
            this.btnListele.Text = "Tüm Çalışanları Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            // btnAylikGider
            this.btnAylikGider.Location = new System.Drawing.Point(15, 82);
            this.btnAylikGider.Name = "btnAylikGider";
            this.btnAylikGider.Size = new System.Drawing.Size(255, 42);
            this.btnAylikGider.TabIndex = 1;
            this.btnAylikGider.Text = "Aylık Toplam Gideri Hesapla";
            this.btnAylikGider.UseVisualStyleBackColor = true;
            this.btnAylikGider.Click += new System.EventHandler(this.btnAylikGider_Click);

            // btnZamUygula
            this.btnZamUygula.Location = new System.Drawing.Point(15, 134);
            this.btnZamUygula.Name = "btnZamUygula";
            this.btnZamUygula.Size = new System.Drawing.Size(255, 42);
            this.btnZamUygula.TabIndex = 2;
            this.btnZamUygula.Text = "Haziran Zammını Uygula";
            this.btnZamUygula.UseVisualStyleBackColor = true;
            this.btnZamUygula.Click += new System.EventHandler(this.btnZamUygula_Click);

            // btnSimulasyon
            this.btnSimulasyon.Location = new System.Drawing.Point(15, 186);
            this.btnSimulasyon.Name = "btnSimulasyon";
            this.btnSimulasyon.Size = new System.Drawing.Size(255, 42);
            this.btnSimulasyon.TabIndex = 3;
            this.btnSimulasyon.Text = "12 Aylık Maaş Simülasyonu";
            this.btnSimulasyon.UseVisualStyleBackColor = true;
            this.btnSimulasyon.Click += new System.EventHandler(this.btnSimulasyon_Click);

            // btnTemizle
            this.btnTemizle.Location = new System.Drawing.Point(15, 238);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(255, 36);
            this.btnTemizle.TabIndex = 4;
            this.btnTemizle.Text = "Ekranı Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            // grpCikti
            this.grpCikti.Controls.Add(this.rtbSonuc);
            this.grpCikti.Location = new System.Drawing.Point(320, 15);
            this.grpCikti.Name = "grpCikti";
            this.grpCikti.Size = new System.Drawing.Size(585, 590);
            this.grpCikti.TabIndex = 2;
            this.grpCikti.TabStop = false;
            this.grpCikti.Text = "Sonuç ve Rapor Ekranı";

            // rtbSonuc
            this.rtbSonuc.BackColor = System.Drawing.Color.White;
            this.rtbSonuc.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rtbSonuc.Location = new System.Drawing.Point(12, 22);
            this.rtbSonuc.Name = "rtbSonuc";
            this.rtbSonuc.ReadOnly = true;
            this.rtbSonuc.Size = new System.Drawing.Size(560, 555);
            this.rtbSonuc.TabIndex = 0;
            this.rtbSonuc.Text = "";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 620);
            this.Controls.Add(this.grpCikti);
            this.Controls.Add(this.grpIslemler);
            this.Controls.Add(this.grpEkle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Üniversite Personel Yönetim Sistemi";
            this.grpEkle.ResumeLayout(false);
            this.grpEkle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDersSaati)).EndInit();
            this.grpIslemler.ResumeLayout(false);
            this.grpCikti.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpEkle;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.NumericUpDown numDersSaati;
        private System.Windows.Forms.Label lblDersSaati;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.GroupBox grpIslemler;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnSimulasyon;
        private System.Windows.Forms.Button btnZamUygula;
        private System.Windows.Forms.Button btnAylikGider;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.GroupBox grpCikti;
        private System.Windows.Forms.RichTextBox rtbSonuc;
    }
}