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
    public partial class SiparisDetayFormu : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        int secilenid;

        public SiparisDetayFormu(int id)
        {
            InitializeComponent();
            secilenid = id;
        }

        private void SiparisDetayFormu_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.SiparisDetay.Where(x => x.SiparisID == secilenid).
                Select(x => new
                {
                    No=x.DetayID,
                    ÜrünAdı = x.Urunler.UrunAdi,
                    Miktar = x.Adet,
                    BirimFiyat = x.BirimFiyat,
                    ToplamFiyat = x.ToplamFiyat,
                    SiparişDurumu= x.Siparisler.SiparisDurumu,
                    İadeNedeni= x.IadeNedeni
                }).ToList();
        }
    }
}
