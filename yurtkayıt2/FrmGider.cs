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


namespace yurtkayıt2
{
    public partial class FrmGider : Form
    {
        public FrmGider()
        {
            InitializeComponent();
        }
        Sqlbaglantim bgl = new Sqlbaglantim();

        private void TxtOgrAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand komut = new SqlCommand("insert into tbl_Odemeler (Elektrik,Su,DoğalGaz,İnternet,Gıda,Personel,Diğer) values (@p1,@p2,@p3,@p4,@p5,@p6,@p7)", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", TxtElektrik.Text);
                komut.Parameters.AddWithValue("@p2", TxtSu.Text);
                komut.Parameters.AddWithValue("@p3", Txtİnternet.Text);
                komut.Parameters.AddWithValue("@p4", TxtDogalGaz.Text);
                komut.Parameters.AddWithValue("@p5", TxtGıda.Text);
                komut.Parameters.AddWithValue("@p6", TxtPersonel.Text);
                komut.Parameters.AddWithValue("@p7", TxtDiger.Text);
                komut.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("KAYITLAR EKLENDİ");
            }
            catch (Exception)
            {

                MessageBox.Show("HATA!!! LÜTFEN TEKRAR DENEYİNİZ");
            }
            
        }

        private void FrmGider_Load(object sender, EventArgs e)
        {

        }
    }
}
