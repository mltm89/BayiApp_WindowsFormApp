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
    public partial class PersonelForm : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        int secilenID;
        public PersonelForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            btn_duzenle.Visible = false;
        }

        private void PersonelForm_Load(object sender, EventArgs e)
        {
            cbb_bayiadi.DataSource = db.Bayiler.ToList();
            cbb_bayiadi.DisplayMember = "BayiAd";
            cbb_bayiadi.ValueMember = "BayiID";
            PersonelListesi();
        }
        private void Temizle()
        {
            cbb_bayiadi.SelectedIndex = -1;
            tb_personelno.Clear();
            tb_adsoyad.Clear();
            mtb_telefon.Clear();
            tb_aciklama.Clear();
            tb_gorev.Clear();
            tb_maas.Clear();
            cb_aktif.Checked = false;
            dtp_isegiristarih.Checked = false;
        }
        private void PersonelListesi()
        {
            dataGridView1.DataSource = db.Personeller.Select(x => new
            {
                BayiAdı = x.Bayiler.FirmaAdi,
                No = x.PersonelID,
                AdSoyad = x.AdSoyad,
                Telefon = x.Telefon,
                Açıklama = x.Aciklama,
                Görev = x.Gorev,
                Maaş = x.Maas,
                Durum = x.Durum
            }).ToList();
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
                    secilenID=Convert.ToInt32(dataGridView1.Rows[hit.RowIndex].Cells[1].Value);
                }
            }
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            Personeller p = new Personeller();
            p.BayiID = Convert.ToInt32(cbb_bayiadi.SelectedValue);
            p.AdSoyad = tb_adsoyad.Text;
            p.Telefon = mtb_telefon.Text;
            p.Aciklama = tb_aciklama.Text;
            p.Gorev = tb_gorev.Text;
            p.Maas = Convert.ToDecimal(tb_maas.Text);
            p.Durum = cb_aktif.Checked;
            if (dtp_isegiristarih.Checked)
            {
                p.IseGirisTarihi = dtp_isegiristarih.Value;
            }
            db.Personeller.Add(p);
            if (db.SaveChanges()>0)
            {
                MessageBox.Show("Personel Başarıyla Kaydedildi");
                PersonelListesi();
                Temizle();
            }
            else
            {
                MessageBox.Show("Personel Kaydederken Hata Oluştu");
            }
        }

        private void TSMI_duzenle_Click(object sender, EventArgs e)
        {
            if (secilenID!=0)
            {
                Personeller p = db.Personeller.Find(secilenID);
                if (p!=null)
                {
                    cbb_bayiadi.SelectedValue = p.BayiID;
                    tb_personelno.Text = p.PersonelID.ToString();
                    tb_adsoyad.Text = p.AdSoyad;
                    mtb_telefon.Text = p.Telefon;
                    tb_aciklama.Text = p.Aciklama;
                    tb_gorev.Text = p.Gorev;
                    tb_maas.Text = p.Maas.ToString();
                    cb_aktif.Checked = p.Durum.Value;
                    if (p.IseGirisTarihi.HasValue)
                    {
                        dtp_isegiristarih.Value = p.IseGirisTarihi.Value;
                        dtp_isegiristarih.Checked = true;
                    }
                    else
                    {
                        dtp_isegiristarih.Checked = false;
                    }
                    btn_kaydet.Visible = false;
                    btn_duzenle.Visible = true;
                }
            }
        }

        private void btn_duzenle_Click(object sender, EventArgs e)
        {
            Personeller p = db.Personeller.Find(secilenID);
            if (p != null)
            {
                p.BayiID = Convert.ToInt32(cbb_bayiadi.SelectedValue);
                p.AdSoyad = tb_adsoyad.Text;
                p.Telefon = mtb_telefon.Text;
                p.Aciklama = tb_aciklama.Text;
                p.Gorev = tb_gorev.Text;
                p.Maas = Convert.ToDecimal(tb_maas.Text);
                p.Durum = cb_aktif.Checked;
                if (dtp_isegiristarih.Checked)
                {
                    p.IseGirisTarihi = dtp_isegiristarih.Value;
                }
                else
                {
                    p.IseGirisTarihi = null;
                }
                if (db.SaveChanges() > 0)
                {
                    MessageBox.Show("Personel Başarıyla Güncellendi");
                    PersonelListesi();
                    Temizle();
                    btn_kaydet.Visible = true;
                    btn_duzenle.Visible = false;
                }
                else
                {
                    MessageBox.Show("Personel Güncellerken Hata Oluştu");
                }
            }
        }

        private void TSMI_sil_Click(object sender, EventArgs e)
        {
            if (secilenID!=0)
            {
                Personeller p = db.Personeller.Find(secilenID);
                if (p!=null)
                {
                    if (MessageBox.Show("Personel silinecek. Onaylıyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        db.Personeller.Remove(p);
                        if (db.SaveChanges() > 0)
                        {
                            MessageBox.Show("Personel başarıyla silindi.");
                            PersonelListesi();
                            Temizle();
                        }
                        else
                        {
                            MessageBox.Show("Personel silinirken bir hata oluştu.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Personel silme işlemi iptal edildi.");
                        PersonelListesi();
                        Temizle();
                    }
                }
            }
        }

        private void TSMI_gorevlistesi_Click(object sender, EventArgs e)
        {
            GorevListesi frm = new GorevListesi(tb_gorev.Text.Trim().ToLower());
            frm.ShowDialog();
        }
    }
}
