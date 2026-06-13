using BayiApp.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BayiApp
{
    public partial class OnlineSiparisFormu : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        int secilenid;
        public OnlineSiparisFormu()
        {
            InitializeComponent();
            this.WindowState=FormWindowState.Maximized;
        }

        private void OnlineSiparisFormu_Load(object sender, EventArgs e)
        {
           // SiparisleriIceriAktar();
            SiparisListesi();
        }
        private void SiparisListesi()
        {
            dataGridView1.DataSource = db.Siparisler.Select(x => new
            {
                No = x.SiparisID,
                BayiAdı = x.Bayiler.FirmaAdi,
                Müşteri = x.Musteriler.Ad+" "+x.Musteriler.Soyad,
                ToplamFiyat = x.SiparisDetay.Sum(y => y.ToplamFiyat),
                SiparişTarihi = x.SiparisTarihi,
                ÖdemeTipi = x.OdemeTipi,
                SiparişDurumu = x.SiparisDurumu,
            }).ToList();
        }

        private void Temizle()
        {
            tb_siparisno.Clear();
            tb_adsoyad.Clear();
            tb_bayiadi.Clear();
            tb_toplamtutar.Clear();
            cmb_odemetipi.SelectedIndex = -1;
            cmb_siparisdurumu.SelectedIndex = -1;
            dtp_siparistarihi.Checked= false;
        }

        private void dataGridView1_MouseClick(object sender, MouseEventArgs e)
        {
            //sağ tıklandığında yapılacak işlemler
            if (e.Button==MouseButtons.Right)//sağ tıklandığında
            {

                foreach (DataGridViewRow item in dataGridView1.SelectedRows)//seçili satırları tek tek dolaşıyoruz.
                {
                    //seçili satırları seçilmemiş hale getiriyoruz.
                    item.Selected=false;
                }
                //tıklanan noktanın hangi satır ve sütuna denk geldiğini buluyoruz.
                var hit = dataGridView1.HitTest(e.X, e.Y);

                if (hit.RowIndex!=-1)//tıklanan nokta bir satırın içindeyse
                {
                    //seçilen satırı seçili hale getiriyoruz.
                    dataGridView1.Rows[hit.RowIndex].Selected=true;
                    //sağ tıklandığında context menüyü gösteriyoruz.
                    contextMenuStrip1.Show(dataGridView1, new Point(e.X, e.Y));
                    //seçilen satırdaki No hücresinin değerini secilenid değişkenine atıyoruz.
                    secilenid = Convert.ToInt32(dataGridView1.Rows[hit.RowIndex].Cells["No"].Value);
                }
            }
        }

        private void btn_duzenle_Click(object sender, EventArgs e)
        {
            if (secilenid!=0)
            {
                Siparisler s = db.Siparisler.Find(secilenid);
                if (s!=null)
                {
                    s.OdemeTipi = cmb_odemetipi.Text;
                    s.SiparisDurumu = cmb_siparisdurumu.Text;
                    if (dtp_siparistarihi.Checked)
                    {
                        s.SiparisTarihi = dtp_siparistarihi.Value;
                    }
                    if (db.SaveChanges()>0)
                    {
                        MessageBox.Show("Sipariş güncellendi.");
                        SiparisListesi();
                        Temizle();
                    }
                    else
                    {
                        MessageBox.Show("Sipariş güncellenemedi.");
                    }

                }
            }
        }

        private void TSMI_siparisdetay_Click(object sender, EventArgs e)
        {
            SiparisDetayFormu frm = new SiparisDetayFormu(secilenid);
            frm.ShowDialog();
        }

        private void TSMI_duzenle_Click(object sender, EventArgs e)
        {
            if (secilenid!=0)
            {
                Siparisler s = db.Siparisler.Find(secilenid);
                if (s!=null)
                {
                    tb_siparisno.Text = s.SiparisID.ToString();
                    tb_bayiadi.Text = s.Bayiler.FirmaAdi;
                    tb_adsoyad.Text = s.Musteriler.Ad + " " + s.Musteriler.Soyad;
                    tb_toplamtutar.Text = s.SiparisDetay.Sum(x => x.ToplamFiyat).ToString();
                    cmb_odemetipi.Text = s.OdemeTipi;
                    cmb_siparisdurumu.Text = s.SiparisDurumu;
                    if (s.SiparisTarihi!=null)
                    {
                        dtp_siparistarihi.Value = s.SiparisTarihi.Value;
                        dtp_siparistarihi.Checked = true;
                    }
                    else
                    {
                        dtp_siparistarihi.Checked = false;
                    }


                }
            }
        }

        private void SiparisleriIceriAktar()
        {
            
            string anaYol = @"D:\JsonVeriAktarimiBayiWeb\Veriler";
            string arsivYol = Path.Combine(anaYol, "Arsiv");

            if (!Directory.Exists(anaYol)) { return;}
            if (!Directory.Exists(arsivYol)) { Directory.CreateDirectory(arsivYol); }

            //anayol daki W2B_siparis_ isimli dosyayı getir
            string[] dosyalar = Directory.GetFiles(anaYol, "W2B_siparis_*.json");

            //dosyadaki herbir 
            foreach (string dosyaPath in dosyalar)//
            {
                try
                {
                    string json = File.ReadAllText(dosyaPath);
                    // Direkt modelini kullanarak deserilize ediyorsun
                    var gelenVeri = JsonConvert.DeserializeObject<Siparisler>(json);

                    if (gelenVeri != null)
                    {
                        var yeniSiparis = new Siparisler
                        {
                            MusteriID = gelenVeri.MusteriID,
                            BayiID = gelenVeri.BayiID,
                            SiparisTarihi = gelenVeri.SiparisTarihi,
                            OdemeTipi = gelenVeri.OdemeTipi,
                            SiparisDurumu = "Beklemede",
                            ToplamTutar = gelenVeri.ToplamTutar,

                            // Detayları eklerken d.Siparisler kısmına ihtiyacın yok!
                            SiparisDetay = gelenVeri.SiparisDetay.Select(d => new SiparisDetay
                            {
                                UrunID = d.UrunID,
                                Adet = d.Adet,
                                BirimFiyat = d.BirimFiyat,
                                ToplamFiyat = d.Adet * d.BirimFiyat
                            }).ToList()
                        };

                        db.Siparisler.Add(yeniSiparis);

                        if (db.SaveChanges() > 0)
                        {
                            string dosyaAdi = Path.GetFileName(dosyaPath);
                            string hedefPath = Path.Combine(arsivYol, "Islendi_" + DateTime.Now.ToString("HHmm_") + dosyaAdi);

                            // Eğer arşivde aynı isimde dosya varsa üzerine yazmamak için:
                            if (File.Exists(hedefPath)) { File.Delete(hedefPath); }

                            File.Move(dosyaPath, hedefPath);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Dosya işlenirken hata ({Path.GetFileName(dosyaPath)}): " + ex.Message);
                }
            }
            SiparisListesi();
        }

        private void btn_kargolistesi_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource=db.Siparisler.Where(x=>x.SiparisDurumu=="Kargoya Verildi").Select(x=> new
            {
                No = x.SiparisID,
                BayiAdı = x.Bayiler.FirmaAdi,
                Müşteri = x.Musteriler.Ad + " " + x.Musteriler.Soyad,
                ToplamFiyat = x.SiparisDetay.Sum(y => y.ToplamFiyat),
                SiparişTarihi = x.SiparisTarihi,
                ÖdemeTipi = x.OdemeTipi,
                SiparişDurumu = x.SiparisDurumu,
            }).ToList();
        }

        private void btn_teslimlistesi_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Siparisler.Where(x => x.SiparisDurumu == "Teslim Edildi").Select(x => new
            {
                No = x.SiparisID,
                BayiAdı = x.Bayiler.FirmaAdi,
                Müşteri = x.Musteriler.Ad + " " + x.Musteriler.Soyad,
                ToplamFiyat = x.SiparisDetay.Sum(y => y.ToplamFiyat),
                SiparişTarihi = x.SiparisTarihi,
                ÖdemeTipi = x.OdemeTipi,
                SiparişDurumu = x.SiparisDurumu,
            }).ToList();
        }

        private void btn_iptallistesi_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Siparisler.Where(x => x.SiparisDurumu == "İptal Edildi").Select(x => new
            {
                No = x.SiparisID,
                BayiAdı = x.Bayiler.FirmaAdi,
                Müşteri = x.Musteriler.Ad + " " + x.Musteriler.Soyad,
                ToplamFiyat = x.SiparisDetay.Sum(y => y.ToplamFiyat),
                SiparişTarihi = x.SiparisTarihi,
                ÖdemeTipi = x.OdemeTipi,
                SiparişDurumu = x.SiparisDurumu,
            }).ToList();
        }
    }
}
