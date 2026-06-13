using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BayiApp.Model
{
    public partial class YoneticiFormu : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        int secilenid;
        int bayiid;
        public YoneticiFormu()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            btn_duzenle.Visible = false;
        }

        private void YoneticiFormu_Load(object sender, EventArgs e)
        {
            cmb_bayiadi.DataSource = db.Bayiler.Select(x => new
            {
                x.BayiID,
                x.FirmaAdi
            }).ToList();
            cmb_bayiadi.DisplayMember = "FirmaAdi";
            cmb_bayiadi.ValueMember = "BayiID";
            YoneticiListesi();
        }

        private void YoneticiListesi()
        {
            dataGridView1.DataSource = db.Yoneticiler.Select(x => new
            {
                No = x.YoneticiID,
                BayiAdı = x.Bayiler.FirmaAdi,
                AdSoyad = x.AdSoyad,
                Email = x.Email,
                KullaniciAdi = x.KullaniciAdi,
                Sifre = x.Sifre,
                Tarih = x.SonGirisTarihi,
                Durum = x.Durum
            }).ToList();
        }
        private void Temizle()
        {
            tb_yöneticino.Clear();
            tb_adsoyad.Clear();
            tb_sifre.Clear();
            tb_kullaniciad.Clear();
            tb_email.Clear();
            cmb_bayiadi.SelectedIndex = -1;
            cb_aktif.Checked = false;
            dtp_giristarihi.Checked = false;
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            Yoneticiler y = new Yoneticiler();
            y.AdSoyad = tb_adsoyad.Text;
            y.Email = tb_email.Text;
            y.KullaniciAdi = tb_kullaniciad.Text;
            y.Sifre = tb_sifre.Text;
            y.SonGirisTarihi = dtp_giristarihi.Value;
            y.Durum = cb_aktif.Checked;
            y.BayiID = (int)cmb_bayiadi.SelectedValue;
            db.Yoneticiler.Add(y);
            if (db.SaveChanges() > 0)
            {
                MessageBox.Show("Yönetici Başarıyla Kaydedildi.");
                YoneticiListesi();
                Temizle();
            }
            else
            {
                MessageBox.Show("Yönetici kaydedilemedi.");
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
                if (hit.RowIndex!=-1)
                {
                    dataGridView1.Rows[hit.RowIndex].Selected=true;
                    contextMenuStrip1.Show(dataGridView1, new Point(e.X, e.Y));
                    secilenid = (int)dataGridView1.Rows[hit.RowIndex].Cells["No"].Value;
                }
            }
        }

        private void TSMI_duzenle_Click(object sender, EventArgs e)
        {
            if (secilenid!=0)
            {
                Yoneticiler y = db.Yoneticiler.Find(secilenid);
                if (y!=null)
                {
                    tb_yöneticino.Text = y.YoneticiID.ToString();
                    tb_adsoyad.Text = y.AdSoyad;
                    tb_email.Text = y.Email;
                    tb_kullaniciad.Text = y.KullaniciAdi;
                    tb_sifre.Text = y.Sifre;
                    cmb_bayiadi.SelectedValue = y.BayiID;
                    cb_aktif.Checked =y.Durum.HasValue ? y.Durum.Value : false;
                    if (y.SonGirisTarihi!=null)
                    {
                        dtp_giristarihi.Value = (DateTime)y.SonGirisTarihi;
                        dtp_giristarihi.Checked = true;
                    }
                    else
                    {
                        dtp_giristarihi.Checked = false;
                    }
                    btn_duzenle.Visible = true;
                    btn_kaydet.Visible = false;
                }
            }
        }

        private void btn_duzenle_Click(object sender, EventArgs e)
        {
            Yoneticiler y=db.Yoneticiler.Find(secilenid);
            if (y!=null)
            {
                y.AdSoyad = tb_adsoyad.Text;
                y.Email = tb_email.Text;
                y.KullaniciAdi = tb_kullaniciad.Text;
                y.Sifre = tb_sifre.Text;
                y.SonGirisTarihi = dtp_giristarihi.Value;
                y.Durum = cb_aktif.Checked;
                y.BayiID = (int)cmb_bayiadi.SelectedValue;
                if (db.SaveChanges()>0)
                {
                    MessageBox.Show("Yönetici Başarıyla Güncellendi.");
                    YoneticiListesi();
                    Temizle();
                    btn_duzenle.Visible = false;
                    btn_kaydet.Visible = true;
                }
                else
                {
                    MessageBox.Show("Yönetici güncellenemedi.");
                }
            }
        }

        private void TSMI_sil_Click(object sender, EventArgs e)
        {
            if (secilenid!=0)
            {
                Yoneticiler y = db.Yoneticiler.Find(secilenid);
                if (y!=null)
                {
                    if (MessageBox.Show("Bu yöneticiyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        db.Yoneticiler.Remove(y);
                        if (db.SaveChanges() > 0)
                        {
                            MessageBox.Show("Yönetici başarıyla silindi.");
                            YoneticiListesi();
                            Temizle();
                            btn_duzenle.Visible = false;
                            btn_kaydet.Visible = true;
                        }
                        else
                        {
                            MessageBox.Show("Yönetici silinemedi.");
                        }
                    }
                }
            }
        }
    }
}
