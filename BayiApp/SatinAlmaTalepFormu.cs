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
    public partial class SatinAlmaTalepFormu : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        int secilenid;
        public SatinAlmaTalepFormu()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            btn_duzenle.Visible = false;
        }
        private void TSMI_satinalmatalebi_Click(object sender, EventArgs e)
        {

        }
        private void Temizle()
        {
            cbb_urunadi.SelectedIndex = -1;
            cmb_bayiAdi.SelectedIndex = -1;
            cmb_tedarikcifirma.SelectedIndex = -1;
            tb_urunstok.Clear();
            tb_birimfiyat.Clear();
            tb_talepadedi.Clear();
            tb_toplamtutar.Clear();
            cmb_durum.SelectedIndex = -1;
            dtp_taleptarihi.Checked = false;
        }
        private void TalepListesi()
        {
            // Tedarikçi ve bayi bazında talep listesini getiriyoruz
            dataGridView1.DataSource = db.SatinalmaTalepleri.Select(x => new
            {
                No = x.TalepID,
                Bayi = x.Bayiler.FirmaAdi,
                TedarikçiFirma = x.Tedarikciler.FirmaAdi,
                ÜrünAdı = x.Urunler.UrunAdi,
                ÜrünStok = x.Urunler.StokAdedi,
                Adet = x.TalepAdedi,
                BirimFiyat = x.BirimMaliyet,
                TalepTarihi = x.TalepTarihi,
                ToplamTutar = x.TalepAdedi * x.BirimMaliyet,
                Durum = x.Durum
            }).ToList();

            // Seçilen bayi adını comboBox'a yazdır
            cmb_bayiAdi.DataSource = db.Bayiler.Select(x => new { x.BayiID, x.FirmaAdi }).ToList();
            cmb_bayiAdi.DisplayMember = "FirmaAdi";
            cmb_bayiAdi.ValueMember = "BayiID";
            cmb_bayiAdi.SelectedIndex = -1;
            //seçilen tedarikçi adını comboboxa yazdır
            cmb_tedarikcifirma.DataSource = db.Tedarikciler.Select(x => new { x.TedarikciID, x.FirmaAdi }).ToList();
            cmb_tedarikcifirma.DisplayMember="FirmaAdi";
            cmb_tedarikcifirma.ValueMember="TedarikciID";
            cmb_tedarikcifirma.SelectedIndex = -1;
        }
        private void SatinAlmaTalepFormu_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            TalepListesi();//Talep listesini yükle
        }

        private void cbb_urunadi_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Seçilen ürünün stok adedi ve alış fiyatını textbox'lara yazdırıyoruz
            if (cbb_urunadi.SelectedIndex!=-1)//boş seçim kontrolü
            {
                dynamic secilen = cbb_urunadi.SelectedItem;
                tb_urunstok.Text = secilen.StokAdedi.ToString();
                tb_birimfiyat.Text = secilen.AlisFiyati.ToString();
                // Talep adedi dolu mu ve sayı mı kontrol ediyoruz
                if (!string.IsNullOrEmpty(tb_talepadedi.Text))
                {
                    if (int.TryParse(tb_talepadedi.Text, out int adet))
                    {
                        decimal birimFiyat = secilen.AlisFiyati;
                        tb_toplamtutar.Text = (adet * birimFiyat).ToString("C2");
                    }
                }
                else
                {
                    tb_toplamtutar.Text = "0,00 ₺";
                }
            }

        }
        private void ToplamTutarHesapla()
        {
            // TryParse kullanarak boş veya hatalı girişlerde programın çökmesini engelliyoruz
            if (int.TryParse(tb_talepadedi.Text, out int adet) &&
                decimal.TryParse(tb_birimfiyat.Text, out decimal fiyat))
            {
                tb_toplamtutar.Text = (adet * fiyat).ToString("N2"); // N2: Sayı formatı, C2: Para birimi
            }
            else
            {
                tb_toplamtutar.Text = "0.00";
            }
        }

        private void tb_talepadedi_TextChanged(object sender, EventArgs e)
        {
            // Talep adedi değiştiğinde toplam tutarı yeniden hesaplıyoruz
            ToplamTutarHesapla();
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            // Ürün seçimi ve talep adedi kontrolü yapıyoruz
            if (cbb_urunadi.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(tb_talepadedi.Text))
            {
                SatinalmaTalepleri st = new SatinalmaTalepleri();
                st.UrunID = (int)cbb_urunadi.SelectedValue;
                st.TedarikciID = (int)cmb_tedarikcifirma.SelectedValue; // TedarikciID'yi comboBox'tan alıyoruz
                st.BayiID = (int)cmb_bayiAdi.SelectedValue; // BayiID'yi comboBox'tan alıyoruz
                // Talep adedi sadece sayı olmalı, TryParse ile kontrol ediyoruz
                if (int.TryParse(tb_talepadedi.Text, out int adet))
                {
                    st.TalepAdedi = adet;
                }
                else
                {
                    MessageBox.Show("Talep adedi sadece sayı olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
         
                // Birim maliyeti sadece sayı ve ondalık olmalı, TryParse ile kontrol ediyoruz
                st.BirimMaliyet = decimal.Parse(tb_birimfiyat.Text.Replace("₺", "").Trim());

                st.TalepTarihi = dtp_taleptarihi.Value;
                st.Durum = st.Durum =cmb_durum.SelectedItem.ToString(); // Durumu comboBox'tan alıyoruz

                db.SatinalmaTalepleri.Add(st);

                if (db.SaveChanges() > 0)
                {
                    MessageBox.Show("Satın alma talebi başarıyla kaydedildi.");
                    TalepListesi();
                    Temizle();
                }
                else
                {
                    MessageBox.Show("Satın alma talebi kaydedilirken bir hata oluştu.");
                }
            }
            else
            {
                MessageBox.Show("Lütfen ürün seçin ve bir adet girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Hata varsa burada dur, aşağıya inme! demektir.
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
                if (hit.RowIndex!=-1)//boş alan kontrolü
                {
                    dataGridView1.Rows[hit.RowIndex].Selected=true;
                    contextMenuStrip1.Show(dataGridView1, new Point(e.X, e.Y));//Sağ tıklanan satırı seçili hale getiriyoruz
                    secilenid = (int)dataGridView1.Rows[hit.RowIndex].Cells[0].Value; // TalepID'yi alıyoruz
                }
            }
        }

        private void TSMI_duzenle_Click(object sender, EventArgs e)
        {
            if (secilenid!=0)
            {
                SatinalmaTalepleri st = db.SatinalmaTalepleri.Find(secilenid);
                if (st!=null)
                {
                    tb_talepno.Text = st.TalepID.ToString();
                    cmb_bayiAdi.SelectedValue = st.BayiID;
                    cmb_tedarikcifirma.SelectedValue = st.TedarikciID;
                    cbb_urunadi.SelectedValue = st.UrunID;
                    tb_urunstok.Text = st.Urunler.StokAdedi.ToString();
                    tb_birimfiyat.Text = st.BirimMaliyet.ToString();
                    tb_talepadedi.Text = st.TalepAdedi.ToString();
                    dtp_taleptarihi.Value = st.TalepTarihi ?? DateTime.Now;
                    cmb_durum.SelectedItem = st.Durum;
                    ToplamTutarHesapla();
                    btn_duzenle.Visible = true;
                    btn_kaydet.Visible = false;
                }
            }
        }

        private void btn_duzenle_Click(object sender, EventArgs e)
        {
            SatinalmaTalepleri st = db.SatinalmaTalepleri.Find(secilenid);
            if (st != null)
            {
                st.UrunID = (int)cbb_urunadi.SelectedValue;
                st.TalepAdedi = int.Parse(tb_talepadedi.Text);
                st.BirimMaliyet = decimal.Parse(tb_birimfiyat.Text.Replace("₺", "").Trim());
                st.TalepTarihi = dtp_taleptarihi.Value;
                st.Durum = cmb_durum.SelectedItem.ToString();
                if (db.SaveChanges() > 0)
                {
                    MessageBox.Show("Satın alma talebi başarıyla güncellendi.");
                    TalepListesi();
                    Temizle();
                    tb_talepno.Text="";

                    btn_kaydet.Visible = true;
                    btn_duzenle.Visible = false;
                }
                else
                {
                    MessageBox.Show("Satın alma talebi güncellenirken bir hata oluştu.");
                }
            }
        }

        private void TSMI_iptalet_Click(object sender, EventArgs e)
        {
            SatinalmaTalepleri st = db.SatinalmaTalepleri.Find(secilenid);
            if (st != null)
            {
                if (MessageBox.Show("Ürün Talebi silinecek. Onaylıyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    db.SatinalmaTalepleri.Remove(st);

                    if (db.SaveChanges() > 0)
                    {
                        MessageBox.Show("Satın alma talebi iptal edildi.");
                        TalepListesi();
                        Temizle();
                        secilenid = 0;
                    }
                    else
                    {
                        MessageBox.Show("Satın alma talebi iptal edilirken bir hata oluştu.");
                    }
                }
            }
        }

        private void cmb_tedarikcifirma_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Tedarikçi firma seçildiğinde ürün listesini filtreliyoruz
            if (cmb_tedarikcifirma.SelectedIndex!=-1)
            {
                // Seçilen tedarikçi ID'sini alıyoruz ve ürünleri filtreliyoruz
                if (cmb_tedarikcifirma.SelectedValue != null && int.TryParse(cmb_tedarikcifirma.SelectedValue.ToString(), out int tedarikciID))
                {
                    cbb_urunadi.DataSource = db.Urunler.Where(x => x.TedarikciID == tedarikciID).
                    Select(x => new { x.UrunID, x.UrunAdi, x.StokAdedi, x.AlisFiyati }).ToList();

                    cbb_urunadi.DisplayMember = "UrunAdi";
                    cbb_urunadi.ValueMember = "UrunID";
                    cbb_urunadi.SelectedIndex = -1;
                }

            }
        }

        private void TSMI_talebindurumu_Click(object sender, EventArgs e)
        {
            TalebinDurumuFormu tdf = new TalebinDurumuFormu();
            tdf.ShowDialog();
        }
    }
}
