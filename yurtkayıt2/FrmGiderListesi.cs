using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace yurtkayıt2
{
    public partial class FrmGiderListesi : Form
    {
        public FrmGiderListesi()
        {
            InitializeComponent();
        }

        private void FrmGiderListesi_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'yurtotomasyonuDataSet4.tbl_odemeler' table. You can move, or remove it, as needed.
            this.tbl_odemelerTableAdapter.Fill(this.yurtotomasyonuDataSet4.tbl_odemeler);

        }
        

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen;
            FrmGiderGüncelle frg = new FrmGiderGüncelle();
            secilen = dataGridView1.SelectedCells[0].RowIndex;
            frg.elektrik = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            frg.su = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            frg.doğalgaz = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            frg.internet = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            frg.gıda = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            frg.personel = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            frg.diğer= dataGridView1.Rows[secilen].Cells[6].Value.ToString();
            frg.Show();


        }
    }
}
