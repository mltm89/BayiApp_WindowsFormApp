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
    public partial class TalebinDurumuFormu : Form
    {
        BayiAppEntities db = new BayiAppEntities();

        public TalebinDurumuFormu()
        {
            InitializeComponent();

        }

        private void TalebinDurumuFormu_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns=true;
            dataGridView2.AutoGenerateColumns=true;
            //burada tedarikçi tarafından onaylanmış ve kargoya verilmiş taleplerin durumunu göstermek istiyoruz. 
            dataGridView1.DataSource = db.SatinalmaTalepleri.Where(x => x.Durum == "Kargoya Verildi").Select(x => new
            {
                No = x.TalepID,
                TalepEdenBayi = x.Bayiler.FirmaAdi,
                TalepTarihi = x.TalepTarihi,
                TahminiTeslimTarihi=x.TahminiVarisTarihi,
                Durum = x.Durum
            }).ToList();
            //biz bu listedede teslim almış olduğumuz talepleri göstermek istiyoruz.
            dataGridView2.DataSource = db.SatinalmaTalepleri.Where(x => x.Durum == "Teslim Alındı").
                    Select(x => new
                    {
                        No = x.TalepID,
                        TalepEdenBayi = x.Bayiler.FirmaAdi,
                        TalepTarihi = x.TalepTarihi,
                        Durum = x.Durum
                    }).ToList();

        }
    }
}
