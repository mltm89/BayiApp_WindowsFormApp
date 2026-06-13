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
    public partial class GorevListesi : Form
    {
        BayiAppEntities db = new BayiAppEntities();
        string secilen;
        public GorevListesi(string gorev)
        {
            InitializeComponent();
            secilen = gorev;
            this.Text = "Aranan Görev: " + secilen;
        }

        private void GorevListesi_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = db.Personeller.Where(x => x.Gorev.Trim().ToLower().Contains(secilen)).Select(x => new
            {
                No = x.PersonelID,
                Görev=x.Gorev,
                AdSoyad = x.AdSoyad,
                Telefon = x.Telefon,
                MesaiSaati=x.Aciklama,
                Durum = x.Durum
            }).ToList();
        }
    }
}
