namespace BayiApp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.TSMI_anasayfa = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_kapat = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_islemler = new System.Windows.Forms.ToolStripMenuItem();
            this.TSM_kategori = new System.Windows.Forms.ToolStripMenuItem();
            this.TSM_urun = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TSMI_siparis = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_onlinesiparis = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_magazaicisiparis = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_musteri = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_tedarikci = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_satinalmatalebi = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_personel = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.TSSL_bayi = new System.Windows.Forms.ToolStripStatusLabel();
            this.TMSI_kullanici = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMI_anasayfa,
            this.TSMI_islemler,
            this.TSMI_musteri,
            this.TSMI_tedarikci,
            this.TSMI_personel,
            this.TMSI_kullanici});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // TSMI_anasayfa
            // 
            this.TSMI_anasayfa.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMI_kapat});
            this.TSMI_anasayfa.Name = "TSMI_anasayfa";
            this.TSMI_anasayfa.Size = new System.Drawing.Size(67, 20);
            this.TSMI_anasayfa.Text = "Anasayfa";
            // 
            // TSMI_kapat
            // 
            this.TSMI_kapat.Name = "TSMI_kapat";
            this.TSMI_kapat.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F4)));
            this.TSMI_kapat.Size = new System.Drawing.Size(150, 22);
            this.TSMI_kapat.Text = "Kapat";
            this.TSMI_kapat.Click += new System.EventHandler(this.TSMI_kapat_Click_1);
            // 
            // TSMI_islemler
            // 
            this.TSMI_islemler.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSM_kategori,
            this.TSM_urun,
            this.toolStripSeparator1,
            this.TSMI_siparis});
            this.TSMI_islemler.Name = "TSMI_islemler";
            this.TSMI_islemler.Size = new System.Drawing.Size(60, 20);
            this.TSMI_islemler.Text = "İşlemler";
            // 
            // TSM_kategori
            // 
            this.TSM_kategori.Name = "TSM_kategori";
            this.TSM_kategori.Size = new System.Drawing.Size(168, 22);
            this.TSM_kategori.Text = "Kategori İşlemleri";
            this.TSM_kategori.Click += new System.EventHandler(this.TSMI_kategori_Click);
            // 
            // TSM_urun
            // 
            this.TSM_urun.Name = "TSM_urun";
            this.TSM_urun.Size = new System.Drawing.Size(168, 22);
            this.TSM_urun.Text = "Ürün İşlemleri";
            this.TSM_urun.Click += new System.EventHandler(this.TSM_urun_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toolStripSeparator1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(165, 6);
            // 
            // TSMI_siparis
            // 
            this.TSMI_siparis.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMI_onlinesiparis,
            this.TSMI_magazaicisiparis});
            this.TSMI_siparis.Name = "TSMI_siparis";
            this.TSMI_siparis.Size = new System.Drawing.Size(168, 22);
            this.TSMI_siparis.Text = "Siparişler İşlemleri";
            // 
            // TSMI_onlinesiparis
            // 
            this.TSMI_onlinesiparis.Name = "TSMI_onlinesiparis";
            this.TSMI_onlinesiparis.Size = new System.Drawing.Size(180, 22);
            this.TSMI_onlinesiparis.Text = "Online Siparişler";
            this.TSMI_onlinesiparis.Click += new System.EventHandler(this.TSMI_onlinesiparis_Click);
            // 
            // TSMI_magazaicisiparis
            // 
            this.TSMI_magazaicisiparis.Name = "TSMI_magazaicisiparis";
            this.TSMI_magazaicisiparis.Size = new System.Drawing.Size(180, 22);
            this.TSMI_magazaicisiparis.Text = "Mağaza İçi Siparişler";
            this.TSMI_magazaicisiparis.Click += new System.EventHandler(this.TSMI_magazaicisiparis_Click);
            // 
            // TSMI_musteri
            // 
            this.TSMI_musteri.Name = "TSMI_musteri";
            this.TSMI_musteri.Size = new System.Drawing.Size(59, 20);
            this.TSMI_musteri.Text = "Müşteri";
            this.TSMI_musteri.Click += new System.EventHandler(this.TSMI_musteri_Click);
            // 
            // TSMI_tedarikci
            // 
            this.TSMI_tedarikci.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMI_satinalmatalebi});
            this.TSMI_tedarikci.Name = "TSMI_tedarikci";
            this.TSMI_tedarikci.Size = new System.Drawing.Size(65, 20);
            this.TSMI_tedarikci.Text = "Tedarikçi";
            this.TSMI_tedarikci.Click += new System.EventHandler(this.TSMI_tedarikci_Click);
            // 
            // TSMI_satinalmatalebi
            // 
            this.TSMI_satinalmatalebi.Name = "TSMI_satinalmatalebi";
            this.TSMI_satinalmatalebi.Size = new System.Drawing.Size(164, 22);
            this.TSMI_satinalmatalebi.Text = "Satın Alma Talebi";
            this.TSMI_satinalmatalebi.Click += new System.EventHandler(this.TSMI_satinalmatalebi_Click);
            // 
            // TSMI_personel
            // 
            this.TSMI_personel.Name = "TSMI_personel";
            this.TSMI_personel.Size = new System.Drawing.Size(64, 20);
            this.TSMI_personel.Text = "Personel";
            this.TSMI_personel.Click += new System.EventHandler(this.TSMI_personel_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSSL_bayi});
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // TSSL_bayi
            // 
            this.TSSL_bayi.Name = "TSSL_bayi";
            this.TSSL_bayi.Size = new System.Drawing.Size(63, 17);
            this.TSSL_bayi.Text = "Kullanıcı =";
            // 
            // TMSI_kullanici
            // 
            this.TMSI_kullanici.Name = "TMSI_kullanici";
            this.TMSI_kullanici.Size = new System.Drawing.Size(77, 20);
            this.TMSI_kullanici.Text = "Kullanıcılar";
            this.TMSI_kullanici.Click += new System.EventHandler(this.TMSI_kullanici_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "Bayi Uygulaması";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem TSMI_anasayfa;
        private System.Windows.Forms.ToolStripMenuItem TSMI_islemler;
        private System.Windows.Forms.ToolStripMenuItem TSM_kategori;
        private System.Windows.Forms.ToolStripMenuItem TSM_urun;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel TSSL_bayi;
        private System.Windows.Forms.ToolStripMenuItem TSMI_kapat;
        private System.Windows.Forms.ToolStripMenuItem TSMI_musteri;
        private System.Windows.Forms.ToolStripMenuItem TSMI_tedarikci;
        private System.Windows.Forms.ToolStripMenuItem TSMI_satinalmatalebi;
        private System.Windows.Forms.ToolStripMenuItem TSMI_personel;
        private System.Windows.Forms.ToolStripMenuItem TSMI_siparis;
        private System.Windows.Forms.ToolStripMenuItem TSMI_onlinesiparis;
        private System.Windows.Forms.ToolStripMenuItem TSMI_magazaicisiparis;
        private System.Windows.Forms.ToolStripMenuItem TMSI_kullanici;
    }
}