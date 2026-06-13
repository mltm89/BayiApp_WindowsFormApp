using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BayiApp.Model
{
    public class W2BUrunDto
    {
        // Eşleştirme ve Kimlik Bilgileri
        public int UrunID { get; set; }
        public string UrunAdi { get; set; }
        public decimal SatisFiyati { get; set; }
        public int StokAdedi { get; set; }
        public string Aciklama { get; set; }
        public string AnaResim { get; set; }

        public string Kategori { get; set; }
        public int KategoriID { get; set; }
        public int BayiID { get; set; }//Tedarikçi yapmalıyımmı
        public string BayiAdi { get; set; }
        public bool Durum { get; set; }
    }
}
