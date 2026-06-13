namespace BayiApp
{
    partial class SatinAlmaTalepFormu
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmb_bayiAdi = new System.Windows.Forms.ComboBox();
            this.cbb_urunadi = new System.Windows.Forms.ComboBox();
            this.btn_duzenle = new System.Windows.Forms.Button();
            this.btn_kaydet = new System.Windows.Forms.Button();
            this.dtp_taleptarihi = new System.Windows.Forms.DateTimePicker();
            this.tb_talepadedi = new System.Windows.Forms.TextBox();
            this.tb_urunstok = new System.Windows.Forms.TextBox();
            this.tb_talepno = new System.Windows.Forms.TextBox();
            this.tb_toplamtutar = new System.Windows.Forms.TextBox();
            this.tb_birimfiyat = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.TSMI_duzenle = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_iptalet = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TSMI_talebindurumu = new System.Windows.Forms.ToolStripMenuItem();
            this.cmb_tedarikcifirma = new System.Windows.Forms.ComboBox();
            this.cmb_durum = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.dataGridView1, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(901, 450);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.cmb_durum);
            this.groupBox1.Controls.Add(this.cmb_tedarikcifirma);
            this.groupBox1.Controls.Add(this.cmb_bayiAdi);
            this.groupBox1.Controls.Add(this.cbb_urunadi);
            this.groupBox1.Controls.Add(this.btn_duzenle);
            this.groupBox1.Controls.Add(this.btn_kaydet);
            this.groupBox1.Controls.Add(this.dtp_taleptarihi);
            this.groupBox1.Controls.Add(this.tb_talepadedi);
            this.groupBox1.Controls.Add(this.tb_urunstok);
            this.groupBox1.Controls.Add(this.tb_talepno);
            this.groupBox1.Controls.Add(this.tb_toplamtutar);
            this.groupBox1.Controls.Add(this.tb_birimfiyat);
            this.groupBox1.Controls.Add(this.textBox3);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(354, 444);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Talep Oluşturma Formu";
            // 
            // cmb_bayiAdi
            // 
            this.cmb_bayiAdi.FormattingEnabled = true;
            this.cmb_bayiAdi.Location = new System.Drawing.Point(140, 58);
            this.cmb_bayiAdi.Name = "cmb_bayiAdi";
            this.cmb_bayiAdi.Size = new System.Drawing.Size(200, 21);
            this.cmb_bayiAdi.TabIndex = 6;
            // 
            // cbb_urunadi
            // 
            this.cbb_urunadi.FormattingEnabled = true;
            this.cbb_urunadi.Location = new System.Drawing.Point(140, 112);
            this.cbb_urunadi.Name = "cbb_urunadi";
            this.cbb_urunadi.Size = new System.Drawing.Size(200, 21);
            this.cbb_urunadi.TabIndex = 5;
            this.cbb_urunadi.SelectedIndexChanged += new System.EventHandler(this.cbb_urunadi_SelectedIndexChanged);
            // 
            // btn_duzenle
            // 
            this.btn_duzenle.Location = new System.Drawing.Point(198, 361);
            this.btn_duzenle.Name = "btn_duzenle";
            this.btn_duzenle.Size = new System.Drawing.Size(91, 32);
            this.btn_duzenle.TabIndex = 4;
            this.btn_duzenle.Text = "Düzenle";
            this.btn_duzenle.UseVisualStyleBackColor = true;
            this.btn_duzenle.Click += new System.EventHandler(this.btn_duzenle_Click);
            // 
            // btn_kaydet
            // 
            this.btn_kaydet.Location = new System.Drawing.Point(89, 361);
            this.btn_kaydet.Name = "btn_kaydet";
            this.btn_kaydet.Size = new System.Drawing.Size(87, 32);
            this.btn_kaydet.TabIndex = 4;
            this.btn_kaydet.Text = "Kaydet";
            this.btn_kaydet.UseVisualStyleBackColor = true;
            this.btn_kaydet.Click += new System.EventHandler(this.btn_kaydet_Click);
            // 
            // dtp_taleptarihi
            // 
            this.dtp_taleptarihi.Location = new System.Drawing.Point(140, 271);
            this.dtp_taleptarihi.Name = "dtp_taleptarihi";
            this.dtp_taleptarihi.Size = new System.Drawing.Size(200, 20);
            this.dtp_taleptarihi.TabIndex = 2;
            // 
            // tb_talepadedi
            // 
            this.tb_talepadedi.Location = new System.Drawing.Point(140, 172);
            this.tb_talepadedi.Name = "tb_talepadedi";
            this.tb_talepadedi.Size = new System.Drawing.Size(200, 20);
            this.tb_talepadedi.TabIndex = 1;
            this.tb_talepadedi.TextChanged += new System.EventHandler(this.tb_talepadedi_TextChanged);
            // 
            // tb_urunstok
            // 
            this.tb_urunstok.Location = new System.Drawing.Point(140, 140);
            this.tb_urunstok.Name = "tb_urunstok";
            this.tb_urunstok.ReadOnly = true;
            this.tb_urunstok.Size = new System.Drawing.Size(200, 20);
            this.tb_urunstok.TabIndex = 1;
            // 
            // tb_talepno
            // 
            this.tb_talepno.Location = new System.Drawing.Point(140, 30);
            this.tb_talepno.Name = "tb_talepno";
            this.tb_talepno.ReadOnly = true;
            this.tb_talepno.Size = new System.Drawing.Size(200, 20);
            this.tb_talepno.TabIndex = 1;
            // 
            // tb_toplamtutar
            // 
            this.tb_toplamtutar.Location = new System.Drawing.Point(140, 236);
            this.tb_toplamtutar.Name = "tb_toplamtutar";
            this.tb_toplamtutar.ReadOnly = true;
            this.tb_toplamtutar.Size = new System.Drawing.Size(200, 20);
            this.tb_toplamtutar.TabIndex = 1;
            // 
            // tb_birimfiyat
            // 
            this.tb_birimfiyat.Location = new System.Drawing.Point(140, 201);
            this.tb_birimfiyat.Name = "tb_birimfiyat";
            this.tb_birimfiyat.Size = new System.Drawing.Size(200, 20);
            this.tb_birimfiyat.TabIndex = 1;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(140, 169);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(200, 20);
            this.textBox3.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(50, 243);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "Toplam Tutar";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(65, 143);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(55, 13);
            this.label9.TabIndex = 0;
            this.label9.Text = "Ürün Stok";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(57, 277);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Talep Tarihi";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(66, 204);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Birim Fiyat";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(56, 175);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Talep Adedi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(72, 114);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Ürün Adı";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(41, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Tedarikçi Firma";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(70, 33);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(51, 13);
            this.label10.TabIndex = 0;
            this.label10.Text = "Talep No";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(76, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bayi Adı";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(363, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(535, 444);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMI_duzenle,
            this.TSMI_iptalet,
            this.toolStripSeparator1,
            this.TSMI_talebindurumu});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(159, 76);
            // 
            // TSMI_duzenle
            // 
            this.TSMI_duzenle.Name = "TSMI_duzenle";
            this.TSMI_duzenle.Size = new System.Drawing.Size(158, 22);
            this.TSMI_duzenle.Text = "Düzenle";
            this.TSMI_duzenle.Click += new System.EventHandler(this.TSMI_duzenle_Click);
            // 
            // TSMI_iptalet
            // 
            this.TSMI_iptalet.Name = "TSMI_iptalet";
            this.TSMI_iptalet.Size = new System.Drawing.Size(158, 22);
            this.TSMI_iptalet.Text = "İptal Et";
            this.TSMI_iptalet.Click += new System.EventHandler(this.TSMI_iptalet_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(155, 6);
            // 
            // TSMI_talebindurumu
            // 
            this.TSMI_talebindurumu.Name = "TSMI_talebindurumu";
            this.TSMI_talebindurumu.Size = new System.Drawing.Size(180, 22);
            this.TSMI_talebindurumu.Text = "Talebin Durumu";
            this.TSMI_talebindurumu.Click += new System.EventHandler(this.TSMI_talebindurumu_Click);
            // 
            // cmb_tedarikcifirma
            // 
            this.cmb_tedarikcifirma.FormattingEnabled = true;
            this.cmb_tedarikcifirma.Location = new System.Drawing.Point(140, 86);
            this.cmb_tedarikcifirma.Name = "cmb_tedarikcifirma";
            this.cmb_tedarikcifirma.Size = new System.Drawing.Size(200, 21);
            this.cmb_tedarikcifirma.TabIndex = 7;
            this.cmb_tedarikcifirma.SelectedIndexChanged += new System.EventHandler(this.cmb_tedarikcifirma_SelectedIndexChanged);
            // 
            // cmb_durum
            // 
            this.cmb_durum.FormattingEnabled = true;
            this.cmb_durum.Items.AddRange(new object[] {
            "Aktif",
            "Kargoya Verildi",
            "Teslim Alındı",
            "İptal Edildi",
            "Beklemede",
            "Pasif"});
            this.cmb_durum.Location = new System.Drawing.Point(140, 314);
            this.cmb_durum.Name = "cmb_durum";
            this.cmb_durum.Size = new System.Drawing.Size(200, 21);
            this.cmb_durum.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(82, 314);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(38, 13);
            this.label7.TabIndex = 9;
            this.label7.Text = "Durum";
            // 
            // SatinAlmaTalepFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(901, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "SatinAlmaTalepFormu";
            this.Text = "SatinAlmaTalepFormu";
            this.Load += new System.EventHandler(this.SatinAlmaTalepFormu_Load);
            this.Click += new System.EventHandler(this.TSMI_satinalmatalebi_Click);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_taleptarihi;
        private System.Windows.Forms.TextBox tb_talepadedi;
        private System.Windows.Forms.TextBox tb_urunstok;
        private System.Windows.Forms.TextBox tb_toplamtutar;
        private System.Windows.Forms.TextBox tb_birimfiyat;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btn_duzenle;
        private System.Windows.Forms.Button btn_kaydet;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem TSMI_duzenle;
        private System.Windows.Forms.ToolStripMenuItem TSMI_iptalet;
        private System.Windows.Forms.ToolStripMenuItem TSMI_talebindurumu;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.TextBox tb_talepno;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbb_urunadi;
        private System.Windows.Forms.ComboBox cmb_bayiAdi;
        private System.Windows.Forms.ComboBox cmb_tedarikcifirma;
        private System.Windows.Forms.ComboBox cmb_durum;
        private System.Windows.Forms.Label label7;
    }
}