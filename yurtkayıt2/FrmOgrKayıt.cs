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
    public partial class FrmOgrKayıt : Form
    {
        public FrmOgrKayıt()
        {
            InitializeComponent();
        }
        Sqlbaglantim bgl = new Sqlbaglantim();

       private void FrmOgrKayıt_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'yurtotomasyonuDataSet3.tbl_ogrenci' table. You can move, or remove it, as needed.
           

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            //bölümleri listeleme komutları
           
            SqlCommand komut = new SqlCommand("SELECT BolumAd FROM tbl_bolumler",bgl.baglanti());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                CmbBolum.Items.Add(oku[0].ToString());
            }
            bgl.baglanti().Close();
            //boş odaları listeleme komutları
           
            SqlCommand komut2 = new SqlCommand("SELECT OdaNo FROM tbl_odalar where OdaKapasite != OdaAktif ", bgl.baglanti());
            SqlDataReader oku2 = komut2.ExecuteReader();
            while(oku2.Read())
            {
                CmbOdaNo.Items.Add(oku2[0].ToString());
            }
            bgl.baglanti().Close();
        }



        private void BtnKaydet_Click(object sender, EventArgs e)

        {

            {

            }
            try
            {
                SqlCommand komutkaydet = new SqlCommand("insert into tbl_ogrenci(OgrAd,OgrSoyad,OgrTc,OgrTelefon,OgrDogum,OgrBolum,OgrMail,OgrOdano,OgrVeliAdSoyad,OgrVeliTelefon,OgrVeliAdres) values (@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11)", bgl.baglanti());
                komutkaydet.Parameters.AddWithValue("@p1", TxtOgrAd.Text);
                komutkaydet.Parameters.AddWithValue("@p2", TxtOgrSoyad.Text);
                komutkaydet.Parameters.AddWithValue("@p3", MskTC.Text);
                komutkaydet.Parameters.AddWithValue("@p4", MskTelefon.Text);
                komutkaydet.Parameters.AddWithValue("@p5", MskDogumTarihi.Text);
                komutkaydet.Parameters.AddWithValue("@p6", CmbBolum.Text);
                komutkaydet.Parameters.AddWithValue("@p7", TxtMail.Text);
                komutkaydet.Parameters.AddWithValue("@p8", CmbOdaNo.Text);
                komutkaydet.Parameters.AddWithValue("@p9", TxtVeliAdSoyad.Text);
                komutkaydet.Parameters.AddWithValue("@p10", MskVeliTelefon.Text);
                komutkaydet.Parameters.AddWithValue("@p11", RchAdres.Text);
                komutkaydet.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("KAYIT BAŞARILI BİR ŞEKİLDE EKLENDİ");

                //öğrenci id yi label a çekme
                SqlCommand komut = new SqlCommand("select Ogrid from ogrenci", bgl.baglanti());
                SqlDataReader oku = komut.ExecuteReader();
                while (oku.Read())
                {
                    label12.Text = oku[0].ToString();
                }
                bgl.baglanti().Close();










                //öğrenci borç alanı oluşturma
                SqlCommand komutkaydet2 = new SqlCommand("insert into tbl_borclar(Ogrid,OgrAd,OgrSoyad) values (@b1,@b2,@b3)", bgl.baglanti());
                komutkaydet2.Parameters.AddWithValue("@b1", label12.Text);
                komutkaydet2.Parameters.AddWithValue("@b1", TxtOgrAd.Text);
                komutkaydet2.Parameters.AddWithValue("@b3", TxtOgrSoyad.Text);
                komutkaydet2.ExecuteNonQuery();
                bgl.baglanti().Close();

            }
            catch (Exception)
            {

                MessageBox.Show("HATA!!! LÜTFEN TEKRAR DENEYİNİZ");
            }

            //öğrenci oda kontenjanı azaltma

            SqlCommand komutoda = new SqlCommand("update tbl_odalar set OdaAktif=OdaAktif+1 where OdaNo=@oda1", bgl.baglanti());
            komutoda.Parameters.AddWithValue("@oda1", CmbOdaNo.Text);
            komutoda.ExecuteNonQuery();
            bgl.baglanti().Close();
            
        }
    }
}
//Data Source = ENESS\SQLEXPRESS05; Initial Catalog = Yurtotomasyonu; Integrated Security = True; Encrypt = True; Trust Server Certificate=True
