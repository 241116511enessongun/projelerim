using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace yurtkayıt2
{
    public partial class FrmBolumler : Form
    {
        public FrmBolumler()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        Sqlbaglantim bgl = new Sqlbaglantim();

        private void Frmbolumler_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'yurtotomasyonuDataSet.tbl_bolumler' table. You can move, or remove it, as needed.
            this.tbl_bolumlerTableAdapter.Fill(this.yurtotomasyonuDataSet.tbl_bolumler);

        }

        private void PcbBolumEkle_Click(object sender, EventArgs e)
        {
            try
            {
                
                SqlCommand komut1 = new SqlCommand("insert into tbl_bolumler (BolumAd) values (@p1)", bgl.baglanti());
                komut1.Parameters.AddWithValue("@p1", TxtBolumAd.Text);
                komut1.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("BÖLÜM BAŞARILI BİR ŞEKİLDE EKLENDİ");
                this.tbl_bolumlerTableAdapter.Fill(this.yurtotomasyonuDataSet.tbl_bolumler);
            }
            catch
            {
                MessageBox.Show("HATA OLUŞTU LÜTFEN YENİDEN DENEYİNİZ");
            }
        }

        private void PcbBolumSil_Click(object sender, EventArgs e)
        {
            try
            {
                
                SqlCommand komut2 = new SqlCommand("delete from tbl_bolumler where bolumid=@p1", bgl.baglanti());
                komut2.Parameters.AddWithValue("@p1", TxtBolumid.Text);
                komut2.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("SİLME İŞLEMİ BAŞARILI BİR ŞEKİLDE GERÇEKLEŞTİ");
                this.tbl_bolumlerTableAdapter.Fill(this.yurtotomasyonuDataSet.tbl_bolumler);
            }
            catch (Exception)
            {
               MessageBox.Show("HATA !!! İŞLEM BAŞARISIZ");
            }
        }
        int secilen;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string id, tbl_bolumad;
            secilen = dataGridView1.SelectedCells[0].RowIndex;
            id = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            tbl_bolumad = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            bgl.baglanti().Close();
            TxtBolumid.Text = id;
            TxtBolumAd.Text = tbl_bolumad;

        }

        private void PcbDüzenle_Click(object sender, EventArgs e)
        {
            try
            {
               
                SqlCommand komut3 = new SqlCommand("update tbl_bolumler set BolumAd=@p1 where Bolumid=@p2", bgl.baglanti());
                komut3.Parameters.AddWithValue("@p2", TxtBolumid.Text);
                komut3.Parameters.AddWithValue("@p1", TxtBolumAd.Text);
                komut3.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("DÜZENLEME İŞLEMİ BAŞARILI");
                this.tbl_bolumlerTableAdapter.Fill(this.yurtotomasyonuDataSet.tbl_bolumler);
            }
            catch
            {
                MessageBox.Show(" HATA!!! DÜZENLEME İŞLEMİ BAŞARISIZ ");
            }
                   
               

            

        }
    }
}
