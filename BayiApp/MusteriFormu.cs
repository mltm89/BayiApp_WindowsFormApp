using BayiApp.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BayiApp
{
    public partial class MusteriFormu : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        int secilenid;
        public MusteriFormu()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            btn_duzenle.Visible = false;
        }

        private void MusteriFormu_Load(object sender, EventArgs e)
        {
            MusteriListesi();

        }
        private void MusteriListesi()
        {
            dataGridView1.DataSource = db.Musteriler.Select(x => new
            {
                No = x.MusteriID,
                AdSoyad = x.Ad + " " + x.Soyad,
                Telefon = x.Telefon,
                Adres = x.Adres,
                Email = x.Eposta,
                KayıtTarihi = x.KayitTarihi,
                Durum = x.Durum
            }).ToList();
        }
        private void Temizle()
        {
            tb_musterino.Clear();
            tb_ad.Clear();
            tb_soyad.Clear();
            mtb_telefon.Clear();
            tb_adres.Clear();
            mtb_email.Clear();
            dtp_kayittarihi.Checked = false;
            cb_aktif.Checked = false;
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            Musteriler m = new Musteriler();
            m.Ad = tb_ad.Text;
            m.Soyad = tb_soyad.Text;
            m.Telefon = mtb_telefon.Text;
            m.Adres = tb_adres.Text;
            m.Eposta = mtb_email.Text;
            m.KayitTarihi = DateTime.Now;
            m.Durum = cb_aktif.Checked;
            db.Musteriler.Add(m);
            if (db.SaveChanges()>0)
            {
                MessageBox.Show("Müşteri başarıyla kaydedildi.");
                MusteriListesi();
                Temizle();
            }
            else
            {
                MessageBox.Show("Müşteri kaydedilirken bir hata oluştu.");

            }
        }

        private void TSMI_duzenle_Click(object sender, EventArgs e)
        {
            if (secilenid!=0)
            {
                Musteriler m = db.Musteriler.Find(secilenid);
                if (m!=null)
                {
                    tb_musterino.Text = m.MusteriID.ToString();
                    tb_ad.Text = m.Ad;
                    tb_soyad.Text = m.Soyad;
                    mtb_telefon.Text = m.Telefon;
                    tb_adres.Text = m.Adres;
                    mtb_email.Text = m.Eposta;
                    if (m.KayitTarihi.HasValue)
                    {
                        dtp_kayittarihi.Value = m.KayitTarihi.Value;
                        dtp_kayittarihi.Checked = true;
                    }
                    else
                    {
                        dtp_kayittarihi.Checked = false;
                    }
                    cb_aktif.Checked = m.Durum.HasValue && m.Durum.Value;//Durum null değilse ve true ise cb_aktif'i işaretle
                    btn_kaydet.Visible = false;
                    btn_duzenle.Visible = true;
                }

            }
        }

        private void btn_duzenle_Click(object sender, EventArgs e)
        {
            Musteriler m = db.Musteriler.Find(secilenid);
            if (m != null)
            {
                m.Ad = tb_ad.Text;
                m.Soyad = tb_soyad.Text;
                m.Telefon = mtb_telefon.Text;
                m.Adres = tb_adres.Text;
                m.Eposta = mtb_email.Text;
                m.KayitTarihi = dtp_kayittarihi.Checked ? (DateTime?)dtp_kayittarihi.Value : null;
                m.Durum = cb_aktif.Checked;
                if (db.SaveChanges() > 0)
                {
                    MessageBox.Show("Müşteri başarıyla güncellendi.");
                    MusteriListesi();
                    Temizle();
                    btn_kaydet.Visible = true;
                    btn_duzenle.Visible = false;
                }
                else
                {
                    MessageBox.Show("Müşteri güncellenirken bir hata oluştu.");
                }
            }
        }

        private void TSMI_sil_Click(object sender, EventArgs e)
        {
            if (secilenid!=0)
            {
                Musteriler m = db.Musteriler.Find(secilenid);
                if (m!=null)
                {
                    if (MessageBox.Show("Bu müşteriyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        db.Musteriler.Remove(m);
                        if (db.SaveChanges()>0)
                        {
                            MessageBox.Show("Müşteri başarıyla silindi.");
                            MusteriListesi();
                            Temizle();
                        }
                        else
                        {
                            MessageBox.Show("Müşteri silinirken bir hata oluştu.");
                        }
                    }
                }

            }
        }

        private void dataGridView1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button==MouseButtons.Right)
            {
                foreach (DataGridViewRow item in dataGridView1.SelectedRows)
                {
                    item.Selected=false;
                }
                var hit = dataGridView1.HitTest(e.X, e.Y);
                if (hit.RowIndex>=0)
                {
                    dataGridView1.Rows[hit.RowIndex].Selected=true;
                    contextMenuStrip1.Show(dataGridView1, new Point(e.X, e.Y));
                    secilenid = Convert.ToInt32(dataGridView1.Rows[hit.RowIndex].Cells[0].Value);
                }
            }
        }
    }
}
