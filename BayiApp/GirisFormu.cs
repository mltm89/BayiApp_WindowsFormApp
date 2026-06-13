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
    public partial class GirisFormu : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        bool girisYapildiMi = false;
        public GirisFormu()
        {
            InitializeComponent();
        }

        private void GirisFormu_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btn_girisYap_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tb_kullaniciAdi.Text) && !string.IsNullOrEmpty(tb_sifre.Text))
            {
                Yoneticiler y = db.Yoneticiler.Include("Bayiler").FirstOrDefault(x => x.KullaniciAdi == tb_kullaniciAdi.Text && x.Sifre == tb_sifre.Text);
                if (y != null)
                {
                    if (y.YoneticiID!=0)
                    {
                        //giriş yapan kullanıcıyı oturum yöneticisine atama
                        OturumYoneticisi.GirisYapanKullanici = y;//
                        //giriş yapan bayiyi oturum yöneticisine atama
                        OturumYoneticisi.GirisYapanBayi = y.Bayiler;
                        girisYapildiMi = true;//giriş başarılı 
                        this.Close();// formu kapat
                    }
                    else
                    {
                        MessageBox.Show("Bu kullanıcı aktif değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre yanlış.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GirisFormu_FormClosed(object sender, FormClosedEventArgs e)
        {
            //giriş yapılmadıysa uygulamayı kapat
            if (!girisYapildiMi)
            {
                Application.Exit();
            }
        }

        private void btn_iptal_Click(object sender, EventArgs e)
        {
            //iptal butonuna tıklandığında uygulamayı kapat
            this.Close();
        }

        private void tb_sifre_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Enter tuşuna basıldığında giriş yap butonuna tıklanmış gibi davran
            if (e.KeyChar == (char)Keys.Enter)//Enter tuşuna basıldığında
            {
                btn_girisYap.PerformClick();//giriş yap butonuna tıkla
            }
        }
    }
}
