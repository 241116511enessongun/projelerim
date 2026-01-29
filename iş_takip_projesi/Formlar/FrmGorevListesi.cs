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
using iş_takip_projesi.Entity;
namespace iş_takip_projesi.Formlar
{
    public partial class FrmGorevListesi : Form
    {
        public FrmGorevListesi()
        {
            InitializeComponent();
        }
        DBis_TakipEntities2 db = new DBis_TakipEntities2();
        private void FrmGorevListesi_Load(object sender, EventArgs e)
        {
            gridControl1.DataSource = (from x in db.TblGörevler
                                       select new
                                       {
                                           
                                           x.Açıklama
                                       }).ToList();
            LblAktifGorevSayısı.Text = db.TblGörevler.Where(x => x.Durum == true).Count().ToString();
            LblPasifGorevSayısı.Text = db.TblGörevler.Where(x => x.Durum == false).Count().ToString();
            LblToplamdepartman.Text = db.TblDepartmanlar.Count().ToString();


            chartControl1.Series["Durum"].Points.AddPoint("Aktif Görevler", int.Parse(LblAktifGorevSayısı.Text));
            chartControl1.Series["Durum"].Points.AddPoint("Pasif Gorevler", int.Parse(LblPasifGorevSayısı.Text));
            LblToplamdepartman.Text = db.TblDepartmanlar.Count().ToString();
           
        }

        private void pictureEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}
