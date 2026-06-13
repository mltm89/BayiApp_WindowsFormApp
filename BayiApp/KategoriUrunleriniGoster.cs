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
    public partial class KategoriUrunleriniGoster : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        int secilenID;
        public KategoriUrunleriniGoster(int id)
        {
            InitializeComponent();
            secilenID=id;
        }

        private void KategoriUrunleriniGoster_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns=true;
            dataGridView1.DataSource = db.Urunler.Where(x => x.KategoriID == secilenID).
                Select(x=> new { kategoriNo=x.Kategoriler.KategoriID,
                    KategoriAdı =x.Kategoriler.KategoriAd,
                    UrunAd=x.UrunAdi, 
                    Fiyat=x.SatisFiyati, 
                    Stok=x.StokAdedi}).ToList();
        }
    }
}
