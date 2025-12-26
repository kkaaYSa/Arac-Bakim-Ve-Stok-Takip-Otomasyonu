using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace Araç_bakım_ve_yedek_parça_stok_takip
{
    public partial class Form_Giris : Form
    {
        public static int AktifMusteriID = 0;
        public Form_Giris()
        {
            InitializeComponent();
        }
        SqlConnection conn;
        SqlCommand com;
        SqlDataReader dr;
        SqlCommand cors;
        SqlDataReader drs;



        private void button2_Click(object sender, EventArgs e)
        {
            Form_MusteriKayit yeniform = new Form_MusteriKayit();
            yeniform.Show();
            this.Hide();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("boş alanları doldurunuz");
                return;
            }

            using (conn = new SqlConnection("Data Source =001EMRE\\SQLEXPRESS; Initial Catalog = takip_arac; Integrated Security = True;"))
            {
                string email = textBox1.Text;
                string sifre = textBox2.Text;

                com = new SqlCommand();
                cors = new SqlCommand();

                conn.Open();
                cors.Connection = conn;
                com.Connection = conn;

                com.CommandText = "select * from Musteriler where email='" + textBox1.Text + "' and sifre='" + textBox2.Text + "'";
                dr = com.ExecuteReader();

                if (dr.Read())
                {
                    AktifMusteriID = Convert.ToInt32(dr["MusteriID"]);

                    MessageBox.Show("musteri giris basarılı");
                    Form_MusteriPaneli frm = new Form_MusteriPaneli();
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    dr.Close();
                    cors.CommandText = "select * from Adminler where email='" + textBox1.Text + "' and sifre='" + textBox2.Text + "'";
                    drs = cors.ExecuteReader();

                    if (drs.Read())
                    {
                        dr.Close();
                        MessageBox.Show("admin giris basarılı");
                        Form_AdminPaneli frm = new Form_AdminPaneli();
                        frm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("giris hatalı");
                    }
                }
            }
        }
    }
}
