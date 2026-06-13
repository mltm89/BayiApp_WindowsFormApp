namespace BayiApp
{
    partial class UrunFormu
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
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_resimsec = new System.Windows.Forms.Button();
            this.pb_urunresmi = new System.Windows.Forms.PictureBox();
            this.btn_duzenle = new System.Windows.Forms.Button();
            this.btn_ekle = new System.Windows.Forms.Button();
            this.cb_aktif = new System.Windows.Forms.CheckBox();
            this.dtp_eklenmetarihi = new System.Windows.Forms.DateTimePicker();
            this.cbb_tedarikciAdi = new System.Windows.Forms.ComboBox();
            this.cbb_kategoriAdi = new System.Windows.Forms.ComboBox();
            this.cbb_bayiAdi = new System.Windows.Forms.ComboBox();
            this.tb_aciklama = new System.Windows.Forms.TextBox();
            this.tb_alisFiyati = new System.Windows.Forms.TextBox();
            this.tb_satisfiyati = new System.Windows.Forms.TextBox();
            this.tb_stok = new System.Windows.Forms.TextBox();
            this.tb_bayiOzelFiyat = new System.Windows.Forms.TextBox();
            this.tb_urunadi = new System.Windows.Forms.TextBox();
            this.tb_urunNo = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.TSMI_duzenle = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_sil = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TSMI_urunlerigoster = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_takewebjsondata = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_urunresmi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.btn_takewebjsondata);
            this.groupBox1.Controls.Add(this.btn_resimsec);
            this.groupBox1.Controls.Add(this.pb_urunresmi);
            this.groupBox1.Controls.Add(this.btn_duzenle);
            this.groupBox1.Controls.Add(this.btn_ekle);
            this.groupBox1.Controls.Add(this.cb_aktif);
            this.groupBox1.Controls.Add(this.dtp_eklenmetarihi);
            this.groupBox1.Controls.Add(this.cbb_tedarikciAdi);
            this.groupBox1.Controls.Add(this.cbb_kategoriAdi);
            this.groupBox1.Controls.Add(this.cbb_bayiAdi);
            this.groupBox1.Controls.Add(this.tb_aciklama);
            this.groupBox1.Controls.Add(this.tb_alisFiyati);
            this.groupBox1.Controls.Add(this.tb_satisfiyati);
            this.groupBox1.Controls.Add(this.tb_stok);
            this.groupBox1.Controls.Add(this.tb_bayiOzelFiyat);
            this.groupBox1.Controls.Add(this.tb_urunadi);
            this.groupBox1.Controls.Add(this.tb_urunNo);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1077, 238);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ürün Bilgileri";
            // 
            // btn_resimsec
            // 
            this.btn_resimsec.Location = new System.Drawing.Point(750, 88);
            this.btn_resimsec.Name = "btn_resimsec";
            this.btn_resimsec.Size = new System.Drawing.Size(72, 31);
            this.btn_resimsec.TabIndex = 8;
            this.btn_resimsec.Text = "Resim Seç";
            this.btn_resimsec.UseVisualStyleBackColor = true;
            this.btn_resimsec.Click += new System.EventHandler(this.btn_resimsec_Click);
            // 
            // pb_urunresmi
            // 
            this.pb_urunresmi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_urunresmi.Location = new System.Drawing.Point(628, 50);
            this.pb_urunresmi.Name = "pb_urunresmi";
            this.pb_urunresmi.Size = new System.Drawing.Size(115, 80);
            this.pb_urunresmi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_urunresmi.TabIndex = 7;
            this.pb_urunresmi.TabStop = false;
            // 
            // btn_duzenle
            // 
            this.btn_duzenle.Location = new System.Drawing.Point(881, 125);
            this.btn_duzenle.Name = "btn_duzenle";
            this.btn_duzenle.Size = new System.Drawing.Size(102, 32);
            this.btn_duzenle.TabIndex = 5;
            this.btn_duzenle.Text = "Ürün Düzenle";
            this.btn_duzenle.UseVisualStyleBackColor = true;
            this.btn_duzenle.Click += new System.EventHandler(this.btn_duzenle_Click);
            // 
            // btn_ekle
            // 
            this.btn_ekle.Location = new System.Drawing.Point(881, 53);
            this.btn_ekle.Name = "btn_ekle";
            this.btn_ekle.Size = new System.Drawing.Size(96, 32);
            this.btn_ekle.TabIndex = 5;
            this.btn_ekle.Text = "Ürün Ekle";
            this.btn_ekle.UseVisualStyleBackColor = true;
            this.btn_ekle.Click += new System.EventHandler(this.btn_ekle_Click);
            // 
            // cb_aktif
            // 
            this.cb_aktif.AutoSize = true;
            this.cb_aktif.Location = new System.Drawing.Point(630, 180);
            this.cb_aktif.Name = "cb_aktif";
            this.cb_aktif.Size = new System.Drawing.Size(47, 17);
            this.cb_aktif.TabIndex = 4;
            this.cb_aktif.Text = "Aktif";
            this.cb_aktif.UseVisualStyleBackColor = true;
            // 
            // dtp_eklenmetarihi
            // 
            this.dtp_eklenmetarihi.Location = new System.Drawing.Point(628, 143);
            this.dtp_eklenmetarihi.Name = "dtp_eklenmetarihi";
            this.dtp_eklenmetarihi.Size = new System.Drawing.Size(194, 20);
            this.dtp_eklenmetarihi.TabIndex = 3;
            // 
            // cbb_tedarikciAdi
            // 
            this.cbb_tedarikciAdi.FormattingEnabled = true;
            this.cbb_tedarikciAdi.Location = new System.Drawing.Point(74, 176);
            this.cbb_tedarikciAdi.Name = "cbb_tedarikciAdi";
            this.cbb_tedarikciAdi.Size = new System.Drawing.Size(171, 21);
            this.cbb_tedarikciAdi.TabIndex = 2;
            // 
            // cbb_kategoriAdi
            // 
            this.cbb_kategoriAdi.FormattingEnabled = true;
            this.cbb_kategoriAdi.Location = new System.Drawing.Point(74, 136);
            this.cbb_kategoriAdi.Name = "cbb_kategoriAdi";
            this.cbb_kategoriAdi.Size = new System.Drawing.Size(171, 21);
            this.cbb_kategoriAdi.TabIndex = 2;
            // 
            // cbb_bayiAdi
            // 
            this.cbb_bayiAdi.FormattingEnabled = true;
            this.cbb_bayiAdi.Location = new System.Drawing.Point(74, 99);
            this.cbb_bayiAdi.Name = "cbb_bayiAdi";
            this.cbb_bayiAdi.Size = new System.Drawing.Size(171, 21);
            this.cbb_bayiAdi.TabIndex = 2;
            // 
            // tb_aciklama
            // 
            this.tb_aciklama.Location = new System.Drawing.Point(344, 20);
            this.tb_aciklama.Multiline = true;
            this.tb_aciklama.Name = "tb_aciklama";
            this.tb_aciklama.Size = new System.Drawing.Size(175, 67);
            this.tb_aciklama.TabIndex = 1;
            // 
            // tb_alisFiyati
            // 
            this.tb_alisFiyati.Location = new System.Drawing.Point(344, 104);
            this.tb_alisFiyati.Name = "tb_alisFiyati";
            this.tb_alisFiyati.Size = new System.Drawing.Size(172, 20);
            this.tb_alisFiyati.TabIndex = 1;
            // 
            // tb_satisfiyati
            // 
            this.tb_satisfiyati.Location = new System.Drawing.Point(344, 139);
            this.tb_satisfiyati.Name = "tb_satisfiyati";
            this.tb_satisfiyati.Size = new System.Drawing.Size(172, 20);
            this.tb_satisfiyati.TabIndex = 1;
            // 
            // tb_stok
            // 
            this.tb_stok.Location = new System.Drawing.Point(628, 24);
            this.tb_stok.Name = "tb_stok";
            this.tb_stok.Size = new System.Drawing.Size(194, 20);
            this.tb_stok.TabIndex = 1;
            // 
            // tb_bayiOzelFiyat
            // 
            this.tb_bayiOzelFiyat.Location = new System.Drawing.Point(344, 173);
            this.tb_bayiOzelFiyat.Name = "tb_bayiOzelFiyat";
            this.tb_bayiOzelFiyat.Size = new System.Drawing.Size(172, 20);
            this.tb_bayiOzelFiyat.TabIndex = 1;
            // 
            // tb_urunadi
            // 
            this.tb_urunadi.Location = new System.Drawing.Point(74, 59);
            this.tb_urunadi.Name = "tb_urunadi";
            this.tb_urunadi.Size = new System.Drawing.Size(171, 20);
            this.tb_urunadi.TabIndex = 1;
            // 
            // tb_urunNo
            // 
            this.tb_urunNo.Location = new System.Drawing.Point(74, 22);
            this.tb_urunNo.Name = "tb_urunNo";
            this.tb_urunNo.ReadOnly = true;
            this.tb_urunNo.Size = new System.Drawing.Size(171, 20);
            this.tb_urunNo.TabIndex = 1;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(546, 149);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(77, 13);
            this.label12.TabIndex = 0;
            this.label12.Text = "Eklenme Tarihi";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(262, 179);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(76, 13);
            this.label11.TabIndex = 0;
            this.label11.Text = "Bayi Özel Fiyat";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(566, 27);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(29, 13);
            this.label10.TabIndex = 0;
            this.label10.Text = "Stok";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(553, 68);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 13);
            this.label9.TabIndex = 0;
            this.label9.Text = "Ürün Resmi";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(276, 144);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(57, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "Satış Fiyatı";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(281, 110);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(50, 13);
            this.label7.TabIndex = 0;
            this.label7.Text = "Alış Fiyatı";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(276, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Açıklama";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 63);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Ürün Adı";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(2, 182);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Tedarikçi Adı";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 142);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Kategori Adı";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Bayi Adı";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ürün No";
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 233);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1077, 217);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMI_duzenle,
            this.TSMI_sil,
            this.toolStripSeparator1,
            this.TSMI_urunlerigoster});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(154, 76);
            // 
            // TSMI_duzenle
            // 
            this.TSMI_duzenle.Name = "TSMI_duzenle";
            this.TSMI_duzenle.Size = new System.Drawing.Size(153, 22);
            this.TSMI_duzenle.Text = "Düzenle";
            this.TSMI_duzenle.Click += new System.EventHandler(this.TSMI_duzenle_Click);
            // 
            // TSMI_sil
            // 
            this.TSMI_sil.Name = "TSMI_sil";
            this.TSMI_sil.Size = new System.Drawing.Size(153, 22);
            this.TSMI_sil.Text = "Sil";
            this.TSMI_sil.Click += new System.EventHandler(this.TSMI_sil_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(150, 6);
            // 
            // TSMI_urunlerigoster
            // 
            this.TSMI_urunlerigoster.Name = "TSMI_urunlerigoster";
            this.TSMI_urunlerigoster.Size = new System.Drawing.Size(153, 22);
            this.TSMI_urunlerigoster.Text = "Ürünleri Göster";
            this.TSMI_urunlerigoster.Click += new System.EventHandler(this.TSMI_urunlerigoster_Click);
            // 
            // btn_takewebjsondata
            // 
            this.btn_takewebjsondata.BackColor = System.Drawing.Color.Gold;
            this.btn_takewebjsondata.Location = new System.Drawing.Point(693, 177);
            this.btn_takewebjsondata.Name = "btn_takewebjsondata";
            this.btn_takewebjsondata.Size = new System.Drawing.Size(109, 33);
            this.btn_takewebjsondata.TabIndex = 9;
            this.btn_takewebjsondata.Text = "TakeWebJsonData";
            this.btn_takewebjsondata.UseVisualStyleBackColor = false;
            this.btn_takewebjsondata.Click += new System.EventHandler(this.btn_takewebjsondata_Click);
            // 
            // UrunFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1077, 450);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox1);
            this.Name = "UrunFormu";
            this.Text = "UrunFormu";
            this.Load += new System.EventHandler(this.UrunFormu_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_urunresmi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tb_aciklama;
        private System.Windows.Forms.TextBox tb_bayiOzelFiyat;
        private System.Windows.Forms.TextBox tb_urunadi;
        private System.Windows.Forms.TextBox tb_urunNo;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbb_tedarikciAdi;
        private System.Windows.Forms.ComboBox cbb_kategoriAdi;
        private System.Windows.Forms.ComboBox cbb_bayiAdi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_alisFiyati;
        private System.Windows.Forms.TextBox tb_satisfiyati;
        private System.Windows.Forms.TextBox tb_stok;
        private System.Windows.Forms.CheckBox cb_aktif;
        private System.Windows.Forms.Button btn_duzenle;
        private System.Windows.Forms.Button btn_ekle;
        private System.Windows.Forms.DateTimePicker dtp_eklenmetarihi;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem TSMI_duzenle;
        private System.Windows.Forms.ToolStripMenuItem TSMI_sil;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem TSMI_urunlerigoster;
        private System.Windows.Forms.PictureBox pb_urunresmi;
        private System.Windows.Forms.Button btn_resimsec;
        private System.Windows.Forms.Button btn_takewebjsondata;
    }
}