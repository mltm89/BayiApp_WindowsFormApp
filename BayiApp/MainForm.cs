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
    public partial class MainForm : Form
    {
        BayiAppEntities db = new BayiAppEntities(); 
        public MainForm()
        {
            InitializeComponent();
            //uygulama açıldığında ilk olarak giriş formunu açıyoruz. kullanıcı giriş yapmadan diğer formlara erişemesin diye.
            //GirisFormu girisFormu = new GirisFormu();
            //girisFormu.ShowDialog();

        }


        private void MainForm_Load(object sender, EventArgs e)
        {
            this.WindowState=FormWindowState.Maximized;
            //TSSL_bayi.Text = "Kullanıcı = " + OturumYoneticisi.GirisYapanKullanici.AdSoyad;
            //this.Text = "Bayi Uygulaması -  Bayi = " + OturumYoneticisi.GirisYapanBayi.FirmaAdi;

        }
        private void TSMI_kapat_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
        //bu methodun amacı açmak istediğimiz formun açık olup olmadığını kontrol etmek. açık ise o formu aktif yapmak, açık değilse açmak.
        private void FormOpen(Form frm)
        {
            //açık olan formları kontrol ediyoruz. açmak istediğimiz form açık mı diye.
            Form[] acikFormlar = this.MdiChildren;
            bool acikMi = false;
            foreach (Form item in acikFormlar)
            {
                if (item.GetType()==frm.GetType())
                {
                    acikMi=true;
                    item.Activate();
                }
            }
            if (!acikMi)//açmak istediğimiz form açık değilse açıyoruz.
            {
                frm.MdiParent=this;//açmak istediğimiz formun MdiParent'ını bu form yapıyoruz.
                frm.Show();
            }

        }


        #region Form Metotları

        //bu metotların amacı açmak istediğimiz her formun açılma butonuna tıklanıldığında çağıracağımız methodla istediğimiz formu açmak. 

        private void TSMI_kategori_Click(object sender, EventArgs e)
        {
            FormOpen(new KategoriForm());
        }

        private void TSM_urun_Click(object sender, EventArgs e)
        {
            FormOpen(new UrunFormu());
        }

        private void TSMI_musteri_Click(object sender, EventArgs e)
        {
            FormOpen(new MusteriFormu());
        }

        private void TSMI_tedarikci_Click(object sender, EventArgs e)
        {
            FormOpen(new TedarikciForm());
        }

        private void TSMI_satinalmatalebi_Click(object sender, EventArgs e)
        {
            FormOpen(new SatinAlmaTalepFormu());
        }

        private void TSMI_personel_Click(object sender, EventArgs e)
        {
            FormOpen(new PersonelForm());
        }

        private void TSMI_onlinesiparis_Click(object sender, EventArgs e)
        {
            FormOpen(new OnlineSiparisFormu());
        }

        private void TSMI_magazaicisiparis_Click(object sender, EventArgs e)
        {
            FormOpen(new MagazaIciSiparisFormu());
        }

        private void TMSI_kullanici_Click(object sender, EventArgs e)
        {
            FormOpen(new YoneticiFormu());
        }

        #endregion


    }
}
