using iş_takip_projesi.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iş_takip_projesi;

namespace iş_takip_projesi.Formlar
{
    public partial class FrmAnaform : Form
    {
        public FrmAnaform()
        {
            InitializeComponent();
        }
        DBis_TakipEntities2 db = new DBis_TakipEntities2();
        private void FrmAnaform_Load(object sender, EventArgs e)
        {
            gridControl1.DataSource = (from x in db.TblGörevler
                                       select new
                                       {
                                           x.Açıklama,
                                          Personel = x.TblPersonel.Ad + " " + x.TblPersonel.Soyad,
                                       x.Durum
                                       }).Where(y=>y.Durum==true).ToList();
            gridView1.Columns["Durum"].Visible = false;
            
            //bugün yapılan görevler
            DateTime bugun = DateTime.Parse(DateTime.Now.ToShortDateString());
            gridControl2.DataSource = (from x in db.TblGörevDetaylar
                                       select new
                                       {
                                           Görev = x.TblGörevler,
                                           x.Aciklama,
                                           x.Tarih
                                       }).Where(x => x.Tarih == bugun).ToList();

            // Aktif Çağrı Listesi
            gridControl3.DataSource = (from x in db.TblCagrilar
                                       select new
                                       {
                                           x.TblFirmalar.Ad,
                                           x.Konu,
                                           x.Tarih,
                                           x.Durum
                                       }).Where(x => x.Durum == true).ToList();
            gridView1.Columns["Durum"].Visible = false;

            //fihrist Komutları
            gridControl4.DataSource = (from x in db.TblFirmalar
                                       select new
                                       {
                                           x.Ad,
                                           x.Telefon,
                                           x.Mail
                                       }).ToList();
            //Çağrı Grafikleri
           int Aktif_cagrilar = db.TblCagrilar.Where(x => x.Durum == true).Count();
           int Pasif_cagrilar = db.TblCagrilar
                .Where(x => x.Durum == false).Count();
           


            chartControl1.Series["Series 1"].Points.AddPoint("Aktif Çağrılar", Aktif_cagrilar);
            chartControl1.Series["Series 1"].Points.AddPoint("Pasif Çağrılar", Pasif_cagrilar);
          

        }
    }
}
