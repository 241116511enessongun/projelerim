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
using System.Security.Cryptography;

namespace yurtkayıt2
{
    public partial class FrmGiderGüncelle : Form
    {
        public FrmGiderGüncelle()
        {
            InitializeComponent();
        }
        Sqlbaglantim bgl = new Sqlbaglantim();
        public string elektrik, su, doğalgaz, gıda, internet, diğer, personel, id;

        

        private void FrmGiderGüncelle_Load(object sender, EventArgs e)
        {
            TxtGiderid.Text = id;
            TxtElektrik.Text = elektrik;
            TxtGıda.Text = gıda;
            TxtSu.Text = su;
            TxtPersonel.Text = personel;
            Txtİnternet.Text = internet;
            TxtDogalGaz.Text = doğalgaz;
            TxtDiger.Text = diğer;

        }
        private void BtnGüncelle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand komut = new SqlCommand("update tbl_odemeler set Elektrik=@p1,Su=@p2,Doğalgaz=@p3,İnternet=@p4,Gıda=@p5,Personel=@p6,Diğer=@p7 where Odemeid=@p1", bgl.baglanti());
                komut.Parameters.AddWithValue("@p8", TxtGiderid.Text);
                komut.Parameters.AddWithValue("@p1", TxtElektrik.Text);
                komut.Parameters.AddWithValue("@p2", TxtSu.Text);
                komut.Parameters.AddWithValue("@p3", Txtİnternet.Text);
                komut.Parameters.AddWithValue("@p4", TxtDogalGaz.Text);
                komut.Parameters.AddWithValue("@p5", TxtGıda.Text);
                komut.Parameters.AddWithValue("@p6", TxtPersonel.Text);
                komut.Parameters.AddWithValue("@p7", TxtDiger.Text);
                komut.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("GÜNCELLEME BAŞARILI");
            }
            catch (Exception)
            {

                MessageBox.Show("HATA!!! GÜNCELLEME BAŞARISIZ");


            }
        }
    }

}