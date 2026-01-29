using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors.Filtering.Templates;
using iş_takip_projesi;
using iş_takip_projesi.Entity;



namespace iş_takip_projesi.Formlar
{
    public partial class FrmPesonelİstatistik : Form
    {
        public FrmPesonelİstatistik()
        {
            InitializeComponent();
        }
        DBis_TakipEntities2 db = new DBis_TakipEntities2();
        private void FrmPesonelİstatistik_Load(object sender, EventArgs e)
        {
            lblToplamDepartman.Text = db.TblDepartmanlar.Count().ToString();
            LblToplamFirma.Text = db.TblFirmalar.Count().ToString();
            LblToplamPersonel.Text = db.TblPersonel.Count().ToString();
            LblAktifİş.Text = db.TblGörevler.Count(x => x.Durum == true).ToString();
            LblPasifiş.Text = db.TblGörevler.Count(x => x.Durum == false).ToString();
            LblSonGorev.Text = db.TblGörevler.OrderByDescending(x=>x.ID).Select(x => x.Açıklama).FirstOrDefault();
            LblSonGorevDetay.Text = db.TblGörevler.OrderByDescending(x => x.ID).Select(x => x.Tarih).FirstOrDefault().ToString();
            LblşehirSayısı.Text = db.TblFirmalar.Select(x=>x.il).Distinct().Count().ToString();
            LblSektor.Text = db.TblFirmalar.Select(x => x.Sektor).Distinct().Count().ToString();
            DateTime bugun = DateTime.Today;
            LblBugünAcilanGörevler.Text = db.TblGörevler.Count(x => x.Tarih == bugun).ToString();
            var D1 = db.TblGörevler.GroupBy(x => x.Görev_Alan).OrderByDescending(z => z.Count())
                .Select(y => y.Key).FirstOrDefault();
            LblAyınPersoneli.Text = db.TblPersonel.Where(x=>x.ID == D1).Select(y => y.Ad +""+y.Soyad).FirstOrDefault().ToString();
            LblAyınDepartmanı.Text = db.TblDepartmanlar.Where(x => x.ID == db.TblPersonel.Where(t=>t.ID==D1).Select(z=>z.Departman).FirstOrDefault()).Select(y => y.Ad).FirstOrDefault().ToString();

        }
    }
}