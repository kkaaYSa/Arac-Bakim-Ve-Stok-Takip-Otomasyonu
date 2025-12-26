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
    public partial class Form_MusteriKayit: Form
    {
        SqlConnection conn;
        SqlCommand com;
        public Form_MusteriKayit()
        {
            InitializeComponent();
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
             if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "" || textBox7.Text == "")
            {
                MessageBox.Show("boş alanları doldurunuz");
            }
            else
            {
                conn = new SqlConnection("Data Source =001EMRE\\SQLEXPRESS; Initial Catalog = takip_arac; Integrated Security = True;");
                conn.Open();
                com = new SqlCommand("insert into Musteriler(MusteriID,Sifre,Ad,Soyad,Telefon,Email,Adres) values (" + textBox7.Text + ",'" + textBox3.Text + "'," +
                                     "'" + textBox1.Text + "','" + textBox2.Text + "'," + textBox4.Text + ",'" + textBox5.Text + "','" + textBox6.Text + "')", conn);
                com.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("kayıt basarılı");
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form_Giris form = new Form_Giris();
            form.Show();
            this.Hide();

        }


        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
                MessageBox.Show("Bu alana sadece sayı girebilirsiniz.", "Uyarı"); 
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
                MessageBox.Show("Bu alana sadece sayı girebilirsiniz.", "Uyarı"); 
            }
        }
    }
}
