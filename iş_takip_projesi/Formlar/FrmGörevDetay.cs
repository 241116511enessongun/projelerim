using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iş_takip_projesi.Entity;


namespace iş_takip_projesi.Formlar
{
    public partial class FrmGörevDetay : Form
    {
        public FrmGörevDetay()
        {
            InitializeComponent();
        }
        DBis_TakipEntities2 db = new DBis_TakipEntities2();

        private void FrmGörevDetay_Load(object sender, EventArgs e)
        {
            db.TblGörevDetaylar.Load();
            bindingSource1.DataSource = db.TblGörevDetaylar.Local;

        }

        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            db.SaveChanges();

        }

        private void gorevDetaySilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bindingSource1.RemoveCurrent();
            db.SaveChanges();
        }
    }
}
