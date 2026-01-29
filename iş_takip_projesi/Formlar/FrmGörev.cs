using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using iş_takip_projesi;
using iş_takip_projesi.Entity;

namespace iş_takip_projesi.Formlar
{
    public partial class FrmGörev : Form
    {
        public FrmGörev()
        {
            InitializeComponent();
        }
        DBis_TakipEntities2 db = new DBis_TakipEntities2();
        private void FrmGörev_Load(object sender, EventArgs e)
        {
            var degerler = (from x in db.TblPersonel
                                select new
                                {
                                    x.ID,
                                   adsoyad = x.Ad +""+ x.Soyad
                                }).ToList();
            lookUpEdit1.Properties.ValueMember = "ID";
            lookUpEdit1.Properties.DisplayMember = "adsoyad";
            lookUpEdit1.Properties.DataSource = degerler;
        }

        private void labelControl1_Click(object sender, EventArgs e)
        {

        }

        private void pictureEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void BtnVazgeç_Click(object sender, EventArgs e)
        {
            this.Close();
        }
       
        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            TblGörevler t = new TblGörevler();
            t.Açıklama = TxtAcıklama.Text;
            t.Durum = true;
            t.Görev_Alan = int.Parse(lookUpEdit1.EditValue.ToString());
            t.Tarih = DateTime.Parse(TxtTarih.Text);
            t.Görev_Veren = int.Parse(TxtGörevVeren.Text);
            db.TblGörevler.Add(t);
            db.SaveChanges();
            XtraMessageBox.Show("Görev Başarılı Bir Şekilde Tanımlandı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
