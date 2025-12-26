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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Araç_bakım_ve_yedek_parça_stok_takip
{
    public partial class Form_ParcaEkle : Form
    {
        public Form_ParcaEkle()
        {
            InitializeComponent();
        }
        SqlConnection conn;
        SqlCommand cors;
        SqlCommand com;
        SqlDataReader dr;
        SqlDataReader drs;



        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtParcaID.Text == "" || txtParcaKodu.Text == "" || txtParcaAdi.Text == "" || txtBirimFiyat.Text == "")
            {
                MessageBox.Show("Parça ID, Parça Kodu, Adı ve Fiyat alanları boş bırakılamaz!", "Uyarı");
                return;
            }

            conn = new SqlConnection("Data Source=001EMRE\\SQLEXPRESS; Initial Catalog=takip_arac; Integrated Security=True;");
            conn.Open();

            com = new SqlCommand();
            com.Connection = conn;
            com.CommandText = "SELECT * FROM Parcalar WHERE ParcaID=" + txtParcaID.Text;
            dr = com.ExecuteReader();

            if (dr.Read())
            {
                MessageBox.Show("Bu Parça ID (" + txtParcaID.Text + ") zaten kayıtlı!", "Kayıt Hatası");
                dr.Close();
                conn.Close();
                return;
            }
            dr.Close();

            com.CommandText = "SELECT * FROM Parcalar WHERE ParcaKodu='" + txtParcaKodu.Text + "'";
            dr = com.ExecuteReader();

            if (dr.Read())
            {
                MessageBox.Show("Bu Parça Kodu (" + txtParcaKodu.Text + ") zaten kayıtlı!", "Kayıt Hatası");
                dr.Close();
                conn.Close();
                return;
            }
            dr.Close();

            string brimFiyatiSql = txtBirimFiyat.Text.Replace(",", ".");

            string insertSorgu = "INSERT INTO Parcalar (ParcaID, ParcaKodu, ParcaAdi, StokAdedi, BrimFiyat, MinStokSeviyesi) VALUES ("+ txtParcaID.Text + ",'"
            + txtParcaKodu.Text + "','"+ txtParcaAdi.Text + "',"+ nudStokAdedi.Value.ToString() + ","+ brimFiyatiSql + ","+ nudMinStokSeviyesi.Value.ToString() + ")";

            com.CommandText = insertSorgu;
            com.ExecuteNonQuery();

            conn.Close();
            MessageBox.Show("Yeni parça başarıyla eklendi.", "Başarılı");
            this.Close();
        }
        
    }
}
