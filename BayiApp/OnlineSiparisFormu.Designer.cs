namespace BayiApp
{
    partial class OnlineSiparisFormu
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
            this.btn_iptallistesi = new System.Windows.Forms.Button();
            this.btn_kargolistesi = new System.Windows.Forms.Button();
            this.btn_teslimlistesi = new System.Windows.Forms.Button();
            this.btn_duzenle = new System.Windows.Forms.Button();
            this.dtp_siparistarihi = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.cmb_siparisdurumu = new System.Windows.Forms.ComboBox();
            this.cmb_odemetipi = new System.Windows.Forms.ComboBox();
            this.tb_toplamtutar = new System.Windows.Forms.TextBox();
            this.tb_adsoyad = new System.Windows.Forms.TextBox();
            this.tb_bayiadi = new System.Windows.Forms.TextBox();
            this.tb_siparisno = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.TSMI_duzenle = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_siparisdetay = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TSMI_siparislistesi = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_beklemede = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_teslimedildi = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_iptaledildi = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.dataGridView1, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_iptallistesi);
            this.groupBox1.Controls.Add(this.btn_kargolistesi);
            this.groupBox1.Controls.Add(this.btn_teslimlistesi);
            this.groupBox1.Controls.Add(this.btn_duzenle);
            this.groupBox1.Controls.Add(this.dtp_siparistarihi);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cmb_siparisdurumu);
            this.groupBox1.Controls.Add(this.cmb_odemetipi);
            this.groupBox1.Controls.Add(this.tb_toplamtutar);
            this.groupBox1.Controls.Add(this.tb_adsoyad);
            this.groupBox1.Controls.Add(this.tb_bayiadi);
            this.groupBox1.Controls.Add(this.tb_siparisno);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(394, 444);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Sipariş Bilgileri";
            // 
            // btn_iptallistesi
            // 
            this.btn_iptallistesi.BackColor = System.Drawing.Color.Red;
            this.btn_iptallistesi.Location = new System.Drawing.Point(132, 401);
            this.btn_iptallistesi.Name = "btn_iptallistesi";
            this.btn_iptallistesi.Size = new System.Drawing.Size(159, 23);
            this.btn_iptallistesi.TabIndex = 7;
            this.btn_iptallistesi.Text = "İptal Edilen Siparişler";
            this.btn_iptallistesi.UseVisualStyleBackColor = false;
            this.btn_iptallistesi.Click += new System.EventHandler(this.btn_iptallistesi_Click);
            // 
            // btn_kargolistesi
            // 
            this.btn_kargolistesi.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_kargolistesi.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_kargolistesi.Location = new System.Drawing.Point(132, 345);
            this.btn_kargolistesi.Name = "btn_kargolistesi";
            this.btn_kargolistesi.Size = new System.Drawing.Size(159, 23);
            this.btn_kargolistesi.TabIndex = 7;
            this.btn_kargolistesi.Text = "Kargoda Olan Siparişler";
            this.btn_kargolistesi.UseVisualStyleBackColor = false;
            this.btn_kargolistesi.Click += new System.EventHandler(this.btn_kargolistesi_Click);
            // 
            // btn_teslimlistesi
            // 
            this.btn_teslimlistesi.BackColor = System.Drawing.Color.YellowGreen;
            this.btn_teslimlistesi.Location = new System.Drawing.Point(132, 372);
            this.btn_teslimlistesi.Name = "btn_teslimlistesi";
            this.btn_teslimlistesi.Size = new System.Drawing.Size(159, 23);
            this.btn_teslimlistesi.TabIndex = 7;
            this.btn_teslimlistesi.Text = "Teslim Edilen Siparişler";
            this.btn_teslimlistesi.UseVisualStyleBackColor = false;
            this.btn_teslimlistesi.Click += new System.EventHandler(this.btn_teslimlistesi_Click);
            // 
            // btn_duzenle
            // 
            this.btn_duzenle.Location = new System.Drawing.Point(132, 316);
            this.btn_duzenle.Name = "btn_duzenle";
            this.btn_duzenle.Size = new System.Drawing.Size(159, 23);
            this.btn_duzenle.TabIndex = 6;
            this.btn_duzenle.Text = "Düzenle";
            this.btn_duzenle.UseVisualStyleBackColor = true;
            this.btn_duzenle.Click += new System.EventHandler(this.btn_duzenle_Click);
            // 
            // dtp_siparistarihi
            // 
            this.dtp_siparistarihi.Location = new System.Drawing.Point(132, 240);
            this.dtp_siparistarihi.Name = "dtp_siparistarihi";
            this.dtp_siparistarihi.Size = new System.Drawing.Size(159, 20);
            this.dtp_siparistarihi.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(58, 244);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Sipariş Tarihi";
            // 
            // cmb_siparisdurumu
            // 
            this.cmb_siparisdurumu.FormattingEnabled = true;
            this.cmb_siparisdurumu.Items.AddRange(new object[] {
            "Beklemede",
            "Hazırlanıyor",
            "Kargoya Verildi",
            "Teslim Edildi",
            "İptal Edildi / İade Edildi"});
            this.cmb_siparisdurumu.Location = new System.Drawing.Point(132, 276);
            this.cmb_siparisdurumu.Name = "cmb_siparisdurumu";
            this.cmb_siparisdurumu.Size = new System.Drawing.Size(159, 21);
            this.cmb_siparisdurumu.TabIndex = 2;
            // 
            // cmb_odemetipi
            // 
            this.cmb_odemetipi.FormattingEnabled = true;
            this.cmb_odemetipi.Items.AddRange(new object[] {
            "Kredi Kartı / Banka Kartı",
            "Havale / EFT",
            "Kapıda Ödeme (Nakit)",
            "Kapıda Ödeme (Kart)"});
            this.cmb_odemetipi.Location = new System.Drawing.Point(132, 207);
            this.cmb_odemetipi.Name = "cmb_odemetipi";
            this.cmb_odemetipi.Size = new System.Drawing.Size(159, 21);
            this.cmb_odemetipi.TabIndex = 2;
            // 
            // tb_toplamtutar
            // 
            this.tb_toplamtutar.Location = new System.Drawing.Point(132, 171);
            this.tb_toplamtutar.Name = "tb_toplamtutar";
            this.tb_toplamtutar.Size = new System.Drawing.Size(159, 20);
            this.tb_toplamtutar.TabIndex = 1;
            // 
            // tb_adsoyad
            // 
            this.tb_adsoyad.Location = new System.Drawing.Point(132, 133);
            this.tb_adsoyad.Name = "tb_adsoyad";
            this.tb_adsoyad.Size = new System.Drawing.Size(159, 20);
            this.tb_adsoyad.TabIndex = 1;
            // 
            // tb_bayiadi
            // 
            this.tb_bayiadi.Location = new System.Drawing.Point(132, 99);
            this.tb_bayiadi.Name = "tb_bayiadi";
            this.tb_bayiadi.Size = new System.Drawing.Size(159, 20);
            this.tb_bayiadi.TabIndex = 1;
            // 
            // tb_siparisno
            // 
            this.tb_siparisno.Location = new System.Drawing.Point(132, 68);
            this.tb_siparisno.Name = "tb_siparisno";
            this.tb_siparisno.Size = new System.Drawing.Size(159, 20);
            this.tb_siparisno.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(40, 279);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(78, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "Sipariş Durumu";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(65, 215);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 13);
            this.label7.TabIndex = 0;
            this.label7.Text = "Ödeme Tipi";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(56, 178);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Toplam Tutar";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(36, 140);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Müşteri Ad Soyad";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(81, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Bayi Adı";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(71, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Sipariş No";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(403, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(394, 444);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMI_duzenle,
            this.TSMI_siparisdetay,
            this.toolStripSeparator1,
            this.TSMI_siparislistesi});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(145, 76);
            // 
            // TSMI_duzenle
            // 
            this.TSMI_duzenle.Name = "TSMI_duzenle";
            this.TSMI_duzenle.Size = new System.Drawing.Size(144, 22);
            this.TSMI_duzenle.Text = "Düzenle";
            this.TSMI_duzenle.Click += new System.EventHandler(this.TSMI_duzenle_Click);
            // 
            // TSMI_siparisdetay
            // 
            this.TSMI_siparisdetay.Name = "TSMI_siparisdetay";
            this.TSMI_siparisdetay.Size = new System.Drawing.Size(144, 22);
            this.TSMI_siparisdetay.Text = "Sipariş Detayı";
            this.TSMI_siparisdetay.Click += new System.EventHandler(this.TSMI_siparisdetay_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(141, 6);
            // 
            // TSMI_siparislistesi
            // 
            this.TSMI_siparislistesi.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMI_beklemede,
            this.TSMI_teslimedildi,
            this.TSMI_iptaledildi});
            this.TSMI_siparislistesi.Name = "TSMI_siparislistesi";
            this.TSMI_siparislistesi.Size = new System.Drawing.Size(144, 22);
            this.TSMI_siparislistesi.Text = "Sipariş Listesi";
            // 
            // TSMI_beklemede
            // 
            this.TSMI_beklemede.Name = "TSMI_beklemede";
            this.TSMI_beklemede.Size = new System.Drawing.Size(139, 22);
            this.TSMI_beklemede.Text = "Beklemede";
            // 
            // TSMI_teslimedildi
            // 
            this.TSMI_teslimedildi.Name = "TSMI_teslimedildi";
            this.TSMI_teslimedildi.Size = new System.Drawing.Size(139, 22);
            this.TSMI_teslimedildi.Text = "Teslim Edildi";
            // 
            // TSMI_iptaledildi
            // 
            this.TSMI_iptaledildi.Name = "TSMI_iptaledildi";
            this.TSMI_iptaledildi.Size = new System.Drawing.Size(139, 22);
            this.TSMI_iptaledildi.Text = "İptal Edildi";
            // 
            // OnlineSiparisFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "OnlineSiparisFormu";
            this.Load += new System.EventHandler(this.OnlineSiparisFormu_Load);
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
        private System.Windows.Forms.TextBox tb_siparisno;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_duzenle;
        private System.Windows.Forms.DateTimePicker dtp_siparistarihi;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmb_odemetipi;
        private System.Windows.Forms.TextBox tb_toplamtutar;
        private System.Windows.Forms.TextBox tb_adsoyad;
        private System.Windows.Forms.TextBox tb_bayiadi;
        private System.Windows.Forms.ComboBox cmb_siparisdurumu;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem TSMI_siparisdetay;
        private System.Windows.Forms.ToolStripMenuItem TSMI_siparislistesi;
        private System.Windows.Forms.ToolStripMenuItem TSMI_teslimedildi;
        private System.Windows.Forms.ToolStripMenuItem TSMI_beklemede;
        private System.Windows.Forms.ToolStripMenuItem TSMI_iptaledildi;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem TSMI_duzenle;
        private System.Windows.Forms.Button btn_iptallistesi;
        private System.Windows.Forms.Button btn_teslimlistesi;
        private System.Windows.Forms.Button btn_kargolistesi;
    }
}