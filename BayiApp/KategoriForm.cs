using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BayiApp.Model;


namespace BayiApp
{
    public partial class KategoriForm : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        int secilenID = -1;
        public KategoriForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            btn_kategoriDuzenle.Visible= false;
        }

        private void KategoriForm_load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Kategoriler.Select(x => new {
                No = x.KategoriID,
                KategoriAdı = x.KategoriAd,
                Açıklama = x.Aciklama,
                Durum = x.Durum
            }).ToList();
        }

        private void btn_kategoriEkle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtb_kategoriAdi.Text))
            {
                Kategoriler k = new Kategoriler();
                k.KategoriAd = txtb_kategoriAdi.Text;
                k.Aciklama = txtb_aciklama.Text;
                k.Durum = cb_aktif.Checked;
                db.Kategoriler.Add(k);
                db.SaveChanges();
                MessageBox.Show("Kategori başarıyla eklendi.");
                Temizle();
                dataGridView1.DataSource = db.Kategoriler.ToList();
            }
            else
            {
                MessageBox.Show("Lütfen kategori adını boş bırakmayınız.");

            }
        }
        private void Temizle()
        {
            txtb_kategorino.Clear();
            txtb_kategoriAdi.Clear();
            txtb_aciklama.Clear();
            cb_aktif.Checked = false;
            secilenID = -1;
            btn_kategoriEkle.Visible = true;
            btn_kategoriDuzenle.Visible = false;
        }

        private void dataGridView1_MouseClick(object sender, MouseEventArgs e)
        {/*sağ tıklandığında menu açılacak ve tüm satır seçilmiş olacak.Ayrica sadece listede menu açılacak*/
            if (e.Button==MouseButtons.Right)
            {
                foreach (DataGridViewRow item in dataGridView1.SelectedRows)
                {
                    item.Selected=false;
                }
                var test = dataGridView1.HitTest(e.X, e.Y);
                if (test.RowIndex != -1)
                {
                    contextMenuStrip1.Show(dataGridView1, new Point(e.X, e.Y));
                    dataGridView1.Rows[test.RowIndex].Selected = true;
                    secilenID=Convert.ToInt32(dataGridView1.Rows[test.RowIndex].Cells[0].Value);
                }
            }
        }
        private void TSMI_duzenle_Click(object sender, EventArgs e)
        {
            if (secilenID!=0)
            {
                Kategoriler k = db.Kategoriler.Find(secilenID);
                if (k != null)
                {
                    txtb_kategorino.Text = k.KategoriID.ToString();
                    txtb_kategoriAdi.Text = k.KategoriAd;
                    txtb_aciklama.Text = k.Aciklama;
                    cb_aktif.Checked = k.Durum ?? false;
                    btn_kategoriEkle.Visible = false;
                    btn_kategoriDuzenle.Visible = true;
                }
            }

        }
        private void btn_kategoriDuzenle_Click(object sender, EventArgs e)
        {
            Kategoriler k = db.Kategoriler.Find(secilenID);
            k.KategoriID = secilenID;
            k.KategoriAd = txtb_kategoriAdi.Text;
            k.Aciklama = txtb_aciklama.Text;
            k.Durum = cb_aktif.Checked;
            if (string.IsNullOrEmpty(txtb_kategoriAdi.Text))
            {
                MessageBox.Show("Lütfen kategori adını boş bırakmayınız.");
                return;
            }
            if (MessageBox.Show("Kategori güncellenecek. Onaylıyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (db.SaveChanges() > 0)
                {
                    MessageBox.Show("Kategori başarıyla güncellendi.");
                    Temizle();
                    dataGridView1.DataSource = db.Kategoriler.ToList();
                    btn_kategoriDuzenle.Visible = false;
                    btn_kategoriEkle.Visible = true;
                } 
                else
                {
                    MessageBox.Show("Kategori güncellenirken bir hata oluştu.");
                }
            }
            else
            {
                MessageBox.Show("Kategori güncelleme işlemi iptal edildi.");
                Temizle();
                dataGridView1.DataSource = db.Kategoriler.ToList();
                btn_kategoriDuzenle.Visible = false;
                btn_kategoriEkle.Visible = true;
            }
        }

        private void TSMI_sil_Click(object sender, EventArgs e)
        {
            Kategoriler k= db.Kategoriler.Find(secilenID);
            if (MessageBox.Show("Kategori silinecek. Onaylıyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                db.Kategoriler.Remove(k);
                if (db.SaveChanges() > 0)
                {
                    MessageBox.Show("Kategori başarıyla silindi.");
                    Temizle();
                    dataGridView1.DataSource = db.Kategoriler.ToList();
                }
                else
                {
                    MessageBox.Show("Kategori silinirken bir hata oluştu.");
                }
            }
            else
            {
                MessageBox.Show("Kategori silme işlemi iptal edildi.");
                Temizle();
                dataGridView1.DataSource = db.Kategoriler.ToList();
            }  
        }

        private void TSMI_urunlerigoster_Click(object sender, EventArgs e)
        {
            KategoriUrunleriniGoster form = new KategoriUrunleriniGoster(secilenID);
            form.ShowDialog();
        }
    }
}
