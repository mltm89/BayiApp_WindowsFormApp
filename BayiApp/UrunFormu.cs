using BayiApp.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace BayiApp
{
    public partial class UrunFormu : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        int secilenID;
        string secilenDosyaYolu = "";
        public UrunFormu()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            btn_duzenle.Visible = false;
        }



        private void UrunFormu_Load(object sender, EventArgs e)
        {
            var bayiler = db.Bayiler.Select(x => new { x.BayiID, x.FirmaAdi }).ToList();
            cbb_bayiAdi.DataSource = bayiler;
            cbb_bayiAdi.DisplayMember = "FirmaAdi";
            cbb_bayiAdi.ValueMember = "BayiID";
            cbb_bayiAdi.SelectedIndex = -1;
            var kategoriler = db.Kategoriler.Select(x => new { x.KategoriID, x.KategoriAd }).ToList();
            cbb_kategoriAdi.DataSource = kategoriler;
            cbb_kategoriAdi.DisplayMember = "KategoriAd";
            cbb_kategoriAdi.ValueMember = "KategoriID";
            cbb_kategoriAdi.SelectedIndex = -1;
            var tedarikciler = db.Tedarikciler.Select(x => new { x.TedarikciID, x.FirmaAdi }).ToList();
            cbb_tedarikciAdi.DataSource = tedarikciler;
            cbb_tedarikciAdi.DisplayMember = "FirmaAdi";
            cbb_tedarikciAdi.ValueMember = "TedarikciID";
            cbb_tedarikciAdi.SelectedIndex = -1;
            UrunListesi();


        }
        private void UrunListesi()
        {
            dataGridView1.DataSource = db.Urunler.Select(x => new
            {
                No = x.UrunID,
                ÜrünAdı = x.UrunAdi,
                Bayi = x.Bayiler.FirmaAdi,
                Kategori = x.Kategoriler.KategoriAd,
                TedarikçiFirma = x.Tedarikciler.FirmaAdi,
                ÜrünAçıklama = x.Aciklama,
                Stok = x.StokAdedi,
                AlışFiyatı = x.AlisFiyati,
                SatışFiyatı = x.SatisFiyati,
                BayiFiyatı = x.BayiOzelFiyat,
                ÜrünResmi = x.AnaResim,
                Tarih = x.EklenmeTarihi,
                Durum = x.Durum
            }).ToList();
        }
        private void Temizle()
        {
            tb_urunNo.Clear();
            tb_urunadi.Clear();
            tb_aciklama.Clear();
            tb_stok.Clear();
            tb_alisFiyati.Clear();
            tb_satisfiyati.Clear();
            pb_urunresmi.Image=null;
            tb_bayiOzelFiyat.Clear();
            dtp_eklenmetarihi.Checked = false;
            cbb_bayiAdi.SelectedIndex = -1;
            cbb_kategoriAdi.SelectedIndex = -1;
            cbb_tedarikciAdi.SelectedIndex = -1;
            cb_aktif.Checked = false;
            secilenID = -1;
            btn_ekle.Visible = true;
            btn_duzenle.Visible = false;
        }
        private void JsonGuncelle()
        {
            try
            {
                var urunListesi = db.Urunler.Select(x => new
                {
                    x.UrunID,
                    x.UrunAdi,
                    x.SatisFiyati,
                    x.StokAdedi,
                    x.Aciklama,
                    x.AnaResim,
                    Kategori = x.Kategoriler != null ? x.Kategoriler.KategoriAd : "",
                    Bayi = x.Bayiler != null ? x.Bayiler.FirmaAdi : ""
                }).ToList();

                string jsonVeri = JsonConvert.SerializeObject(
                    urunListesi,
                    Formatting.Indented
                );

                string projeDizini = @"D:\JsonVeriAktarimiBayiWeb";
                string veriKlasoru = Path.Combine(projeDizini, "Veriler");
                string arsivKlasoru = Path.Combine(veriKlasoru, "Arsiv");

                Directory.CreateDirectory(veriKlasoru);
                Directory.CreateDirectory(arsivKlasoru);

                string aktifDosya = Path.Combine(veriKlasoru, "B2W_urunler.json");
                File.WriteAllText(aktifDosya, jsonVeri, Encoding.UTF8);

                string tarihDamgasi = DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss");
                string arsivDosya = Path.Combine(
                    arsivKlasoru,
                    $"B2W_urunler_{tarihDamgasi}.json"
                );

                File.WriteAllText(arsivDosya, jsonVeri, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                File.AppendAllText(
                    @"D:\JsonVeriAktarimiBayiWeb\error_log.txt",
                    $"{DateTime.Now} - {ex}\n"
                );
            }
        }

        private void dataGridView1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                foreach (DataGridViewRow item in dataGridView1.SelectedRows)//seçili satırları tek tek dolaşıyoruz
                {
                    item.Selected=false;//seçili satırları tek tek dolaşıyoruz ve seçimi kaldırıyoruz
                }
                var hit = dataGridView1.HitTest(e.X, e.Y);//sağ tıklanan noktanın hangi satır ve sütuna denk geldiğini verir
                if (hit.RowIndex !=-1)//boş alan kontrolü yapıyoruz, eğer -1 ise boş alana tıklanmıştır
                {
                    dataGridView1.Rows[hit.RowIndex].Selected = true;//sağ tıklanan satırı seçili hale getiriyoruz
                    contextMenuStrip1.Show(dataGridView1, new Point(e.X, e.Y));//sağ tıklanan noktada context menüyü gösteriyoruz
                    secilenID = Convert.ToInt32(dataGridView1.Rows[hit.RowIndex].Cells[0].Value);//seçilen satırın ilk hücresindeki değeri yani ürün ID'sini alıyoruz
                }
            }
        }
        private void btn_resimsec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                secilenDosyaYolu = ofd.FileName; // Tam yolu hafızaya al
                pb_urunresmi.ImageLocation = secilenDosyaYolu; // Ekranda göster
            }
        }
        private void btn_ekle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tb_urunadi.Text))
            {
                if (!string.IsNullOrEmpty(cbb_bayiAdi.Text))
                {
                    Urunler u = new Urunler();
                    u.UrunAdi = tb_urunadi.Text;
                    u.Aciklama = tb_aciklama.Text;
                    u.StokAdedi = Convert.ToInt32(tb_stok.Text);
                    u.AlisFiyati = Convert.ToDecimal(tb_alisFiyati.Text);
                    u.SatisFiyati = Convert.ToDecimal(tb_satisfiyati.Text);
                    if (!string.IsNullOrEmpty(secilenDosyaYolu))
                    {
                        string uzanti = Path.GetExtension(secilenDosyaYolu);
                        string yeniIsim = Guid.NewGuid().ToString() + uzanti;

                        string projeDizini = Directory.GetParent(Application.StartupPath).Parent.FullName;
                        string klasorYolu = Path.Combine(projeDizini, "Resimler");
                        if (!Directory.Exists(klasorYolu))
                        {
                            Directory.CreateDirectory(klasorYolu);
                        }

                        string hedefYol = Path.Combine(klasorYolu, yeniIsim);

                        // Dosyayı fiziksel olarak klasöre kopyala
                        File.Copy(secilenDosyaYolu, hedefYol, true);

                        // Veritabanına sadece dosya adını kaydet
                        u.AnaResim = yeniIsim;
                    }
                    else
                    {
                        u.AnaResim = "none.jpg";
                    }

                    u.BayiOzelFiyat = Convert.ToDecimal(tb_bayiOzelFiyat.Text);
                    if (dtp_eklenmetarihi.Checked)
                    {
                        u.EklenmeTarihi = dtp_eklenmetarihi.Value;
                    }
                    u.BayiID = Convert.ToInt32(cbb_bayiAdi.SelectedValue);
                    u.KategoriID = Convert.ToInt32(cbb_kategoriAdi.SelectedValue);
                    u.TedarikciID = Convert.ToInt32(cbb_tedarikciAdi.SelectedValue);
                    u.Durum = cb_aktif.Checked;
                    db.Urunler.Add(u);
                    if (db.SaveChanges()> 0)
                    {
                        MessageBox.Show("Ürün başarıyla eklendi.");
                        JsonGuncelle();
                        Temizle();
                        UrunListesi();
                    }
                    else
                    {
                        MessageBox.Show("Ürün eklenirken bir hata oluştu.");
                    }

                }
                else
                {
                    MessageBox.Show("Lütfen bayi adını seçiniz.");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Lütfen ürün adını boş bırakmayınız.");
                return;
            }
        }

        private void TSMI_duzenle_Click(object sender, EventArgs e)
        {
            if (secilenID!=0)
            {
                Urunler u = db.Urunler.Find(secilenID);
                if (u!=null)
                {
                    tb_urunNo.Text = u.UrunID.ToString();
                    tb_urunadi.Text = u.UrunAdi;
                    tb_aciklama.Text = u.Aciklama;
                    tb_stok.Text = u.StokAdedi.ToString();
                    tb_alisFiyati.Text = u.AlisFiyati.ToString();
                    tb_satisfiyati.Text = u.SatisFiyati.ToString();
                    if (!string.IsNullOrEmpty(u.AnaResim))
                    {
                        string projeDizini = Directory.GetParent(Application.StartupPath).Parent.FullName;
                        string resimYolu = Path.Combine(projeDizini, "Resimler", u.AnaResim);
                        if (File.Exists(resimYolu))
                        {
                            pb_urunresmi.ImageLocation = resimYolu;
                        }
                        else
                        {
                            pb_urunresmi.ImageLocation = Path.Combine(projeDizini, "Resimler", "none.jpg");
                        }
                    }
                    else
                    {
                        pb_urunresmi.ImageLocation = Path.Combine(Directory.GetParent(Application.StartupPath).Parent.FullName, "Resimler", "none.jpg");
                    }
                    tb_bayiOzelFiyat.Text = u.BayiOzelFiyat.ToString();
                    if (u.EklenmeTarihi.HasValue)
                    {
                        dtp_eklenmetarihi.Value = u.EklenmeTarihi.Value;
                        dtp_eklenmetarihi.Checked = true;
                    }
                    else
                    {
                        dtp_eklenmetarihi.Checked = false;
                    }
                    cbb_bayiAdi.SelectedValue = u.BayiID;
                    cbb_kategoriAdi.SelectedValue = u.KategoriID;
                    cbb_tedarikciAdi.SelectedValue = u.TedarikciID;
                    cb_aktif.Checked = u.Durum ?? false;
                    btn_ekle.Visible=false;
                    btn_duzenle.Visible=true;
                }

            }
        }

        private void btn_duzenle_Click(object sender, EventArgs e)
        {
            Urunler u = db.Urunler.Find(secilenID);
            u.UrunAdi = tb_urunadi.Text;
            u.Aciklama = tb_aciklama.Text;
            u.StokAdedi = Convert.ToInt32(tb_stok.Text);
            u.AlisFiyati = Convert.ToDecimal(tb_alisFiyati.Text);
            u.SatisFiyati = Convert.ToDecimal(tb_satisfiyati.Text);

            if (!string.IsNullOrEmpty(secilenDosyaYolu))
            {
                string uzanti = Path.GetExtension(secilenDosyaYolu);
                string yeniIsim = Guid.NewGuid().ToString() + uzanti;
                string projeDizini = Directory.GetParent(Application.StartupPath).Parent.FullName;
                string klasorYolu = Path.Combine(projeDizini, "Resimler");
                if (!Directory.Exists(klasorYolu))
                {
                    Directory.CreateDirectory(klasorYolu);
                }
                string hedefYol = Path.Combine(klasorYolu, yeniIsim);
                File.Copy(secilenDosyaYolu, hedefYol, true);
                u.AnaResim = yeniIsim;
            }
            else
            {
                u.AnaResim = "none.jpg";
            }
            u.BayiOzelFiyat = Convert.ToDecimal(tb_bayiOzelFiyat.Text);
            if (dtp_eklenmetarihi.Checked)
            {
                u.EklenmeTarihi = dtp_eklenmetarihi.Value;
            }
            u.BayiID = Convert.ToInt32(cbb_bayiAdi.SelectedValue);
            u.KategoriID = Convert.ToInt32(cbb_kategoriAdi.SelectedValue);
            u.TedarikciID = Convert.ToInt32(cbb_tedarikciAdi.SelectedValue);
            u.Durum = cb_aktif.Checked;
            if (MessageBox.Show("Ürün güncellenecek. Onaylıyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (db.SaveChanges()>0)
                {
                    MessageBox.Show("Ürün başarıyla güncellendi.");
                    JsonGuncelle();
                    Temizle();
                    UrunListesi();
                }
                else
                {
                    MessageBox.Show("Ürün güncellenirken bir hata oluştu.");
                }

            }
            else
            {
                MessageBox.Show("Kategori güncelleme işlemi iptal edildi.");
                Temizle();
                UrunListesi();
                btn_duzenle.Visible = false;
                btn_ekle.Visible = true;
            }
        }

        private void TSMI_sil_Click(object sender, EventArgs e)
        {
            Urunler u = db.Urunler.Find(secilenID);
            if (u != null)
            {
                var bagliTalepler = db.SatinalmaTalepleri.Where(x => x.UrunID == secilenID);
                db.SatinalmaTalepleri.RemoveRange(bagliTalepler);

                if (MessageBox.Show("Ürün silinecek. Onaylıyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    db.Urunler.Remove(u);
                    if (db.SaveChanges() > 0)
                    {
                        MessageBox.Show("Ürün başarıyla silindi.");
                        JsonGuncelle();
                        Temizle();
                        UrunListesi();
                    }
                    else
                    {
                        MessageBox.Show("Ürün silinirken bir hata oluştu.");
                    }
                }
                else
                {
                    MessageBox.Show("Ürün silme işlemi iptal edildi.");
                    Temizle();
                    UrunListesi();
                }
            }
        }

        private void TSMI_urunlerigoster_Click(object sender, EventArgs e)
        {
            UrunleriGoster frm = new UrunleriGoster(secilenID);
            frm.ShowDialog();
        }

        private void btn_takewebjsondata_Click(object sender, EventArgs e)
        {
            WebdenUrunleriOku();
            UrunListesi();
        }

        private void WebdenUrunleriOku()
        {
            try
            {
                string dosyaYolu = @"D:\JsonVeriAktarimiBayiWeb\Veriler\W2B_urunler.json";

                if (!File.Exists(dosyaYolu))
                {
                    MessageBox.Show("Website JSON dosyası bulunamadı.");
                    return;
                }

                string jsonVeri = File.ReadAllText(dosyaYolu, Encoding.UTF8);

                List<W2BUrunDto> webUrunleri =
                    JsonConvert.DeserializeObject<List<W2BUrunDto>>(jsonVeri);

                if (webUrunleri == null || !webUrunleri.Any())
                {
                    MessageBox.Show("JSON dosyası boş.");
                    return;
                }

                foreach (var webUrun in webUrunleri)
                {
                    var mevcutUrun = db.Urunler
                        .FirstOrDefault(x => x.UrunID == webUrun.UrunID);

                    if (mevcutUrun != null)
                    {
                        // Güncelle
                        mevcutUrun.UrunAdi = webUrun.UrunAdi;
                        mevcutUrun.Aciklama = webUrun.Aciklama;
                        mevcutUrun.SatisFiyati = webUrun.SatisFiyati;
                        mevcutUrun.StokAdedi = webUrun.StokAdedi;
                        mevcutUrun.KategoriID = webUrun.KategoriID;
                        mevcutUrun.BayiID = webUrun.BayiID;
                        mevcutUrun.AnaResim = webUrun.AnaResim;
                        mevcutUrun.Durum = webUrun.Durum;
                    }
                    else
                    {
                        // Yoksa Ekle
                        Urunler yeniUrun = new Urunler
                        {
                            UrunID = webUrun.UrunID,
                            UrunAdi = webUrun.UrunAdi,
                            Aciklama = webUrun.Aciklama,
                            SatisFiyati = webUrun.SatisFiyati,
                            StokAdedi = webUrun.StokAdedi,
                            KategoriID = webUrun.KategoriID,
                            BayiID = webUrun.BayiID,
                            AnaResim = webUrun.AnaResim,
                            Durum = webUrun.Durum
                        };

                        db.Urunler.Add(yeniUrun);
                    }
                }

                db.SaveChanges();

                MessageBox.Show("Website verileri başarıyla alındı.");
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                foreach (var entityValidationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in entityValidationErrors.ValidationErrors)
                    {
                        MessageBox.Show(
                            "Property: " + validationError.PropertyName +
                            "\nHata: " + validationError.ErrorMessage
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Genel Hata: " + ex.Message);
            }
        }
    }
}
