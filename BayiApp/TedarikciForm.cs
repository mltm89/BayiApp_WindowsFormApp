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
    public partial class TedarikciForm : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        int secilenID;
        int secilenbayiID;

        public TedarikciForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            btn_duzenle.Visible = false;
        }

        private void TedarikciForm_Load(object sender, EventArgs e)
        {
            TedarikciListesi();

        }
        private void Temizle()
        {
            tb_tedarikcino.Clear();
            tb_firmaadi.Clear();
            mtb_telefon.Clear();
            tb_adres.Clear();
            mtb_email.Clear();
            tb_yetkilikisi.Clear();
            dtp_kayittarihi.Checked = false;
            cb_aktif.Checked = false;
        }
        private void TedarikciListesi()
        {
            dataGridView1.DataSource = db.Tedarikciler.Select(x => new
            {
                No = x.TedarikciID,
                FirmaAdı = x.FirmaAdi,
                YetkiliKisi = x.YetkiliKisi,
                Telefon = x.Telefon,
                Adres = x.Adres,
                Email = x.Eposta,
                KayıtTarihi = x.KayitTarihi,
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
                    secilenID = Convert.ToInt32(dataGridView1.Rows[hit.RowIndex].Cells[0].Value);

                }

            }
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            Tedarikciler t = new Tedarikciler();
            t.FirmaAdi = tb_firmaadi.Text;
            t.YetkiliKisi = tb_yetkilikisi.Text;
            t.Telefon = mtb_telefon.Text;
            t.Adres = tb_adres.Text;
            t.Eposta = mtb_email.Text;
            t.KayitTarihi = dtp_kayittarihi.Value;
            t.Durum = cb_aktif.Checked;
            db.Tedarikciler.Add(t);
            if (db.SaveChanges()>0)
            {
                MessageBox.Show("Tedarikçi başarıyla kaydedildi.");
                TedarikciListesi();
                Temizle();
            }
            else
            {
                MessageBox.Show("Tedarikçi kaydedilirken bir hata oluştu.");
            }
        }

        private void TSMI_duzenle_Click(object sender, EventArgs e)
        {
            if (secilenID!=0)
            {
                Tedarikciler t = db.Tedarikciler.Find(secilenID);
                if (t!=null)
                {
                    tb_tedarikcino.Text = t.TedarikciID.ToString();
                    tb_firmaadi.Text = t.FirmaAdi;
                    tb_yetkilikisi.Text = t.YetkiliKisi;
                    mtb_telefon.Text = t.Telefon;
                    tb_adres.Text = t.Adres;
                    mtb_email.Text = t.Eposta;
                    dtp_kayittarihi.Value = t.KayitTarihi.Value;
                    cb_aktif.Checked = t.Durum.Value;
                    btn_kaydet.Visible = false;
                    btn_duzenle.Visible = true;
                }
            }
        }

        private void btn_duzenle_Click(object sender, EventArgs e)
        {
            Tedarikciler t = db.Tedarikciler.Find(secilenID);
            if (t!=null)
            {
                t.FirmaAdi = tb_firmaadi.Text;
                t.YetkiliKisi = tb_yetkilikisi.Text;
                t.Telefon = mtb_telefon.Text;
                t.Adres = tb_adres.Text;
                t.Eposta = mtb_email.Text;
                t.KayitTarihi = dtp_kayittarihi.Value;
                t.Durum = cb_aktif.Checked;
                if (db.SaveChanges()>0)
                {
                    MessageBox.Show("Tedarikçi başarıyla güncellendi.");
                    TedarikciListesi();
                    Temizle();
                    btn_kaydet.Visible = true;
                    btn_duzenle.Visible = false;
                }
                else
                {
                    MessageBox.Show("Tedarikçi güncellenirken bir hata oluştu.");
                }
            }
        }

        private void TSMI_sil_Click(object sender, EventArgs e)
        {
            if (secilenID!=0)
            {
                Tedarikciler t = db.Tedarikciler.Find(secilenID);
                if (t!=null)
                {
                    if (MessageBox.Show("Tedarikçi silinecek. Onaylıyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        db.Tedarikciler.Remove(t);
                        if (db.SaveChanges() > 0)
                        {
                            MessageBox.Show("Tedarikçi başarıyla silindi.");
                            TedarikciListesi();
                            Temizle();
                        }
                        else
                        {
                            MessageBox.Show("Tedarikçi silinirken bir hata oluştu.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Tedarikçi silme işlemi iptal edildi.");
                        TedarikciListesi();
                        Temizle();
                    }
                }

            }
        }

       
    }
}
