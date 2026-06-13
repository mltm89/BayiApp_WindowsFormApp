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
    public partial class UrunleriGoster : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        int secilenID;
        public UrunleriGoster(int id)
        {
            InitializeComponent();
            secilenID = id;
        }

        private void UrunleriGoster_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = db.Urunler.Where(x => x.KategoriID == secilenID).
                Select(x => new
                {
                    UrunNo = x.UrunID,
                    UrunAd = x.UrunAdi,
                    KategoriAdı= x.Kategoriler.KategoriAd,
                    SatışFiyat = x.SatisFiyati,
                    Kar=x.SatisFiyati-x.AlisFiyati,
                    Stok = x.StokAdedi
                }).ToList();
        }
    }
}
