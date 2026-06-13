namespace BayiApp
{
    partial class KategoriForm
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
            this.btn_kategoriDuzenle = new System.Windows.Forms.Button();
            this.btn_kategoriEkle = new System.Windows.Forms.Button();
            this.cb_aktif = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_kategoriNo = new System.Windows.Forms.Label();
            this.txtb_aciklama = new System.Windows.Forms.TextBox();
            this.txtb_kategoriAdi = new System.Windows.Forms.TextBox();
            this.txtb_kategorino = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.TSMI_duzenle = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_sil = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMI_urunlerigoster = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.SystemColors.Menu;
            this.groupBox1.Controls.Add(this.btn_kategoriDuzenle);
            this.groupBox1.Controls.Add(this.btn_kategoriEkle);
            this.groupBox1.Controls.Add(this.cb_aktif);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lbl_kategoriNo);
            this.groupBox1.Controls.Add(this.txtb_aciklama);
            this.groupBox1.Controls.Add(this.txtb_kategoriAdi);
            this.groupBox1.Controls.Add(this.txtb_kategorino);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(2, 1);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(480, 447);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Kategori Bilgileri";
            // 
            // btn_kategoriDuzenle
            // 
            this.btn_kategoriDuzenle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btn_kategoriDuzenle.Location = new System.Drawing.Point(242, 344);
            this.btn_kategoriDuzenle.Name = "btn_kategoriDuzenle";
            this.btn_kategoriDuzenle.Size = new System.Drawing.Size(121, 35);
            this.btn_kategoriDuzenle.TabIndex = 7;
            this.btn_kategoriDuzenle.Text = "Kategori Düzenle";
            this.btn_kategoriDuzenle.UseVisualStyleBackColor = false;
            this.btn_kategoriDuzenle.Click += new System.EventHandler(this.btn_kategoriDuzenle_Click);
            // 
            // btn_kategoriEkle
            // 
            this.btn_kategoriEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btn_kategoriEkle.Location = new System.Drawing.Point(104, 344);
            this.btn_kategoriEkle.Name = "btn_kategoriEkle";
            this.btn_kategoriEkle.Size = new System.Drawing.Size(120, 35);
            this.btn_kategoriEkle.TabIndex = 7;
            this.btn_kategoriEkle.Text = "Kategori Ekle";
            this.btn_kategoriEkle.UseVisualStyleBackColor = false;
            this.btn_kategoriEkle.Click += new System.EventHandler(this.btn_kategoriEkle_Click);
            // 
            // cb_aktif
            // 
            this.cb_aktif.AutoSize = true;
            this.cb_aktif.Location = new System.Drawing.Point(104, 295);
            this.cb_aktif.Name = "cb_aktif";
            this.cb_aktif.Size = new System.Drawing.Size(54, 20);
            this.cb_aktif.TabIndex = 6;
            this.cb_aktif.Text = "Aktif";
            this.cb_aktif.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 116);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Kategori Adı";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 163);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "Açıklama";
            // 
            // lbl_kategoriNo
            // 
            this.lbl_kategoriNo.AutoSize = true;
            this.lbl_kategoriNo.Location = new System.Drawing.Point(24, 62);
            this.lbl_kategoriNo.Name = "lbl_kategoriNo";
            this.lbl_kategoriNo.Size = new System.Drawing.Size(74, 16);
            this.lbl_kategoriNo.TabIndex = 1;
            this.lbl_kategoriNo.Text = "Kategori No";
            // 
            // txtb_aciklama
            // 
            this.txtb_aciklama.Location = new System.Drawing.Point(104, 162);
            this.txtb_aciklama.Multiline = true;
            this.txtb_aciklama.Name = "txtb_aciklama";
            this.txtb_aciklama.Size = new System.Drawing.Size(238, 99);
            this.txtb_aciklama.TabIndex = 0;
            // 
            // txtb_kategoriAdi
            // 
            this.txtb_kategoriAdi.Location = new System.Drawing.Point(104, 112);
            this.txtb_kategoriAdi.Name = "txtb_kategoriAdi";
            this.txtb_kategoriAdi.Size = new System.Drawing.Size(238, 23);
            this.txtb_kategoriAdi.TabIndex = 0;
            // 
            // txtb_kategorino
            // 
            this.txtb_kategorino.Location = new System.Drawing.Point(104, 55);
            this.txtb_kategorino.Name = "txtb_kategorino";
            this.txtb_kategorino.ReadOnly = true;
            this.txtb_kategorino.Size = new System.Drawing.Size(238, 23);
            this.txtb_kategorino.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(488, 1);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(313, 447);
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
            this.TSMI_duzenle.Size = new System.Drawing.Size(180, 22);
            this.TSMI_duzenle.Text = "Düzenle";
            this.TSMI_duzenle.Click += new System.EventHandler(this.TSMI_duzenle_Click);
            // 
            // TSMI_sil
            // 
            this.TSMI_sil.Name = "TSMI_sil";
            this.TSMI_sil.Size = new System.Drawing.Size(180, 22);
            this.TSMI_sil.Text = "Sil";
            this.TSMI_sil.Click += new System.EventHandler(this.TSMI_sil_Click);
            // 
            // TSMI_urunlerigoster
            // 
            this.TSMI_urunlerigoster.Name = "TSMI_urunlerigoster";
            this.TSMI_urunlerigoster.Size = new System.Drawing.Size(180, 22);
            this.TSMI_urunlerigoster.Text = "Ürünleri Göster";
            this.TSMI_urunlerigoster.Click += new System.EventHandler(this.TSMI_urunlerigoster_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.BackColor = System.Drawing.SystemColors.Control;
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // KategoriForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox1);
            this.Name = "KategoriForm";
            this.Text = "KategoriForm";
            this.Load += new System.EventHandler(this.KategoriForm_load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtb_kategorino;
        private System.Windows.Forms.CheckBox cb_aktif;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl_kategoriNo;
        private System.Windows.Forms.TextBox txtb_aciklama;
        private System.Windows.Forms.TextBox txtb_kategoriAdi;
        private System.Windows.Forms.Button btn_kategoriDuzenle;
        private System.Windows.Forms.Button btn_kategoriEkle;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem TSMI_duzenle;
        private System.Windows.Forms.ToolStripMenuItem TSMI_sil;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem TSMI_urunlerigoster;
    }
}