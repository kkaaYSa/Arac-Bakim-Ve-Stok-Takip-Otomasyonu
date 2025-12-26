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

namespace Araç_bakım_ve_yedek_parça_stok_takip
{
    public partial class Form_MusteriPaneli : Form
    {
        public Form_MusteriPaneli()
        {
            InitializeComponent();
        }

        
        SqlConnection conn = new SqlConnection("Data Source=001EMRE\\SQLEXPRESS; Initial Catalog=takip_arac; Integrated Security=True;");

        private void Form_MusteriPaneli_Load(object sender, EventArgs e)
        {
          
            int musteriID = Form_Giris.AktifMusteriID;

            if (musteriID == 0)
            {
                lblMusteriBilgi.Text = "Hoşgeldiniz (Test Modu)";
                return;
            }

            conn.Open();

            
            SqlCommand comAd = new SqlCommand("SELECT Ad, Soyad FROM Musteriler WHERE MusteriID=" + musteriID, conn);
            SqlDataReader drAd = comAd.ExecuteReader();
            if (drAd.Read())
            {
                lblMusteriBilgi.Text = "Hoşgeldiniz, Sayın " + drAd["Ad"].ToString() + " " + drAd["Soyad"].ToString();
            }
            drAd.Close();

            SqlDataAdapter da = new SqlDataAdapter("SELECT AracID, Plaka FROM Araclar WHERE MusteriID=" + musteriID, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbAraclarim.DisplayMember = "Plaka";
            cmbAraclarim.ValueMember = "AracID";    
            cmbAraclarim.DataSource = dt;

            conn.Close();

            
            Temizle();
        }

        
        private void cmbAraclarim_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (cmbAraclarim.SelectedValue == null) return;
            if (cmbAraclarim.SelectedValue is DataRowView) return;

            int seciliAracID = Convert.ToInt32(cmbAraclarim.SelectedValue);

            
            GetirAracDurumu(seciliAracID);
        }

        void GetirAracDurumu(int aracID)
        {
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }

            string servisSorgu = "SELECT TOP 1 ServisID, Durum, ToplamTutar, AracSikayeti, YapilanIslemAciklamasi " +
                                 "FROM ServisKayitlari WHERE AracID=" + aracID + " ORDER BY GelisTarihi DESC";

            SqlCommand com = new SqlCommand(servisSorgu, conn);
            SqlDataReader dr = com.ExecuteReader();

            if (dr.Read())
            {
                int servisID = Convert.ToInt32(dr["ServisID"]);

                string durum = dr["Durum"].ToString();
                string tutar = dr["ToplamTutar"].ToString();

                lblAracDurumu.Text = durum + " (Tutar: " + tutar + " TL)";
                lblAracSikayeti.Text = "Şikayet: " + dr["AracSikayeti"].ToString();
                lblYapilanIslem.Text = "İşlem: " + dr["YapilanIslemAciklamasi"].ToString();

              
                if (durum == "Tamamlandı") lblAracDurumu.ForeColor = Color.Green;
                else lblAracDurumu.ForeColor = Color.OrangeRed;

                dr.Close(); 
                string parcaSorgu = "SELECT P.ParcaAdi, KP.KullanilanAdet " +"FROM KullanilanParcalar KP " +
                                    "JOIN Parcalar P ON KP.ParcaID = P.ParcaID " +"WHERE KP.ServisID = " + servisID;

                SqlDataAdapter da = new SqlDataAdapter(parcaSorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvKullanilanParcalar.DataSource = dt;
            }
            else
            {
                Temizle();
                lblAracDurumu.Text = "Bu araç için servis kaydı bulunamadı.";
                dr.Close();
            }

            conn.Close();
        }

        void Temizle()
        {
            lblAracDurumu.Text = "...";
            lblAracSikayeti.Text = "...";
            lblYapilanIslem.Text = "...";
            lblAracDurumu.ForeColor = Color.Black;
            dgvKullanilanParcalar.DataSource = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form_Giris giris = new Form_Giris();
            giris.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Yeni araç kaydı için lütfen servisimizi arayınız veya ofise geliniz.", "Bilgilendirme");
        }
    }
}