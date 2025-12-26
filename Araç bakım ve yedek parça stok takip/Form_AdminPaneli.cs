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
    public partial class Form_AdminPaneli : Form
    {
        public Form_AdminPaneli()
        {
            InitializeComponent();
        }
        SqlConnection conn;
        SqlCommand com;


        private void Form_AdminPaneli_Load(object sender, EventArgs e)
        {

            StokListele("");

            SepetListele();

            cmbDurumFiltresi.Items.Clear();
            cmbDurumFiltresi.Items.Add("Tümü");
            cmbDurumFiltresi.Items.Add("Kabul Edildi");
            cmbDurumFiltresi.Items.Add("İşlemde");
            cmbDurumFiltresi.Items.Add("Parça Bekleniyor");
            cmbDurumFiltresi.Items.Add("Tamamlandı");
            cmbDurumFiltresi.SelectedIndex = 0;

            ServisListele();
        }

        void StokListele(string arananMetin)
        {
            conn = new SqlConnection("Data Source=001EMRE\\SQLEXPRESS; Initial Catalog=takip_arac; Integrated Security=True;");
            conn.Open();

            string sorgu = "SELECT ParcaID, ParcaKodu, ParcaAdi, StokAdedi, BrimFiyat, MinStokSeviyesi FROM Parcalar " + "WHERE ParcaAdi LIKE '%" + arananMetin + "%' OR ParcaKodu LIKE '%" + arananMetin + "%'";

            SqlDataAdapter adapter = new SqlDataAdapter(sorgu, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvStokDurumu.DataSource = dt;
            conn.Close();

            foreach (DataGridViewRow satir in dgvStokDurumu.Rows)
            {
                if (satir.IsNewRow)
                {
                    continue;
                }

                object stokValue = satir.Cells["StokAdedi"].Value;
                object minStokValue = satir.Cells["MinStokSeviyesi"].Value;

                int stokAdedi, minStok;

                bool stokCevrildi = int.TryParse(stokValue.ToString(), out stokAdedi);
                bool minStokCevrildi = int.TryParse(minStokValue.ToString(), out minStok);

                if (stokCevrildi && minStokCevrildi && stokAdedi < minStok)
                {
                    satir.DefaultCellStyle.BackColor = Color.Red;
                    satir.DefaultCellStyle.ForeColor = Color.White;
                }
                else
                {
                    satir.DefaultCellStyle.BackColor = Color.White;
                    satir.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }


        void SepetListele()
        {
            conn = new SqlConnection("Data Source=001EMRE\\SQLEXPRESS; Initial Catalog=takip_arac; Integrated Security=True;");
            conn.Open();

            string sorgu = "SELECT S.SepetID, P.ParcaAdi, S.SiparisAdedi, (A.Ad + ' ' + A.Soyad) AS EkleyenAdmin, S.SiparisDurumu " + "FROM SiparisSepeti S " +
              "INNER JOIN Parcalar P ON S.ParcaID = P.ParcaID " + "LEFT JOIN Adminler A ON S.EkleyenAdminID = A.AdminID " + "WHERE S.SiparisDurumu = 'Sepette'";

            SqlDataAdapter adapter = new SqlDataAdapter(sorgu, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            dgvSiparisSepeti.DataSource = dt;
            conn.Close();
        }


        private void dgvStokDurumu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow seciliSatir = dgvStokDurumu.Rows[e.RowIndex];


            txtParcaID_Stok.Text = seciliSatir.Cells["ParcaID"].Value.ToString();
            txtParcaKodu_Stok.Text = seciliSatir.Cells["ParcaKodu"].Value.ToString();
            txtParcaAdi_Stok.Text = seciliSatir.Cells["ParcaAdi"].Value.ToString();
            txtBrimFiyati_Stok.Text = seciliSatir.Cells["BrimFiyat"].Value.ToString();

            object stokValue = seciliSatir.Cells["StokAdedi"].Value;
            if (stokValue == DBNull.Value)
            {

            }
            else
            {

                nudStokAdedi_Stok.Value = Convert.ToDecimal(stokValue);
            }


            object minStokValue = seciliSatir.Cells["MinStokSeviyesi"].Value;
            if (minStokValue == DBNull.Value)
            {
                nudMinStokSeviyesi_Stok.Value = 0;
            }
            else
            {
                nudMinStokSeviyesi_Stok.Value = Convert.ToDecimal(minStokValue);
            }
        }


        private void btnParcaGuncelle_Click(object sender, EventArgs e)
        {
            if (txtParcaID_Stok.Text == "")
            {
                MessageBox.Show("Lütfen güncellemek için önce listeden bir parça seçin.", "Uyarı");
                return;
            }

            conn = new SqlConnection("Data Source=001EMRE\\SQLEXPRESS; Initial Catalog=takip_arac; Integrated Security=True;");
            conn.Open();

            string brimFiyatiSql = txtBrimFiyati_Stok.Text.Replace(",", ".");

            string updateSorgu = "UPDATE Parcalar SET " + " ParcaKodu = '" + txtParcaKodu_Stok.Text + "'," + " ParcaAdi = '" + txtParcaAdi_Stok.Text + "'," + " StokAdedi = " + nudStokAdedi_Stok.Value.ToString() + ","
                               + " BrimFiyat = " + brimFiyatiSql + "," + " MinStokSeviyesi = " + nudMinStokSeviyesi_Stok.Value.ToString() + " WHERE ParcaID = " + txtParcaID_Stok.Text;

            com = new SqlCommand(updateSorgu, conn);

            int etkilenenSatirSayisi = com.ExecuteNonQuery();

            conn.Close();

            if (etkilenenSatirSayisi > 0)
            {
                MessageBox.Show("Parça bilgileri başarıyla güncellendi.", "Başarılı");
                StokListele("");
            }
            else
            {
                MessageBox.Show("Güncelleme başarısız! Bu ID'de (" + txtParcaID_Stok.Text + ") bir parça bulunamadı.", "Hata");
            }
        }

        private void btnParcaSil_Click(object sender, EventArgs e)
        {
            if (txtParcaID_Stok.Text == "")
            {
                MessageBox.Show("Lütfen silmek için önce listeden bir parça seçin.", "Uyarı");
                return;
            }

            DialogResult eminMisin = MessageBox.Show("'" + txtParcaAdi_Stok.Text + "' adlı parçayı silmek istediğinizden emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (eminMisin == DialogResult.No)
            {
                return;
            }

            conn = new SqlConnection("Data Source=001EMRE\\SQLEXPRESS; Initial Catalog=takip_arac; Integrated Security=True;");
            conn.Open();

            string deleteSorgu = "DELETE FROM Parcalar WHERE ParcaID = " + txtParcaID_Stok.Text;

            com = new SqlCommand(deleteSorgu, conn);


            int etkilenenSatirSayisi = com.ExecuteNonQuery();

            conn.Close();


            if (etkilenenSatirSayisi > 0)
            {
                MessageBox.Show("Parça başarıyla silindi.", "Başarılı");
                StokListele("");

                txtParcaID_Stok.Text = "";
                txtParcaKodu_Stok.Text = "";
                txtParcaAdi_Stok.Text = "";
                txtBrimFiyati_Stok.Text = "";
                nudStokAdedi_Stok.Value = 0;
                nudMinStokSeviyesi_Stok.Value = 0;
            }
            else
            {
                MessageBox.Show("Silme başarısız! Bu ID'de (" + txtParcaID_Stok.Text + ") bir parça bulunamadı.", "Hata");
            }
        }

        private void btnYeniParcaEkle_Click(object sender, EventArgs e)
        {
            Form_ParcaEkle parcaEkleFormu = new Form_ParcaEkle();

            parcaEkleFormu.ShowDialog();

            StokListele("");
        }


        private void txtParcaAra_TextChanged(object sender, EventArgs e)
        {
            StokListele(txtParcaAra.Text);
        }

        private void btnSepettenCikar_Click(object sender, EventArgs e)
        {
            if (dgvSiparisSepeti.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen sepetten çıkarmak için önce listeden bir satır seçin.", "Uyarı");
                return;
            }

            string seciliSepetID = dgvSiparisSepeti.SelectedRows[0].Cells["SepetID"].Value.ToString();
            string seciliParcaAdi = dgvSiparisSepeti.SelectedRows[0].Cells["ParcaAdi"].Value.ToString();

            DialogResult eminMisin = MessageBox.Show(
                "'" + seciliParcaAdi + "' adlı parçayı sepetten silmek istediğinizden emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (eminMisin == DialogResult.No)
            {
                return;
            }

            conn = new SqlConnection("Data Source=001EMRE\\SQLEXPRESS; Initial Catalog=takip_arac; Integrated Security=True;");
            conn.Open();


            string deleteSorgu = "DELETE FROM SiparisSepeti WHERE SepetID = " + seciliSepetID;

            com = new SqlCommand();
            com.Connection = conn;
            com.CommandText = deleteSorgu;


            int etkilenenSatirSayisi = com.ExecuteNonQuery();

            conn.Close();


            if (etkilenenSatirSayisi > 0)
            {
                MessageBox.Show("Parça sepetten başarıyla silindi.", "Başarılı");


                SepetListele();
            }
            else
            {
                MessageBox.Show("Silme başarısız! Kayıt bulunamadı.", "Hata");
            }
        }

        private void btnEksikParcayiSepeteEkle_Click(object sender, EventArgs e)
        {
            if (txtParcaID_Stok.Text == "")
            {
                MessageBox.Show("Lütfen sepete eklemek için önce listeden bir parça seçin.", "Uyarı");
                return;
            }


            int stok = (int)nudStokAdedi_Stok.Value;
            int minStok = (int)nudMinStokSeviyesi_Stok.Value;


            if (stok >= minStok)
            {
                MessageBox.Show("Bu parçadan stokta yeterince var. Sepete eklemeye gerek yok.", "Bilgi");
                return;
            }


            int siparisAdedi = minStok - stok;
            int ekleyenAdminID = 1;

            conn = new SqlConnection("Data Source=001EMRE\\SQLEXPRESS; Initial Catalog=takip_arac; Integrated Security=True;");
            conn.Open();


            int yeniSepetID = 1;

            com = new SqlCommand("SELECT MAX(SepetID) FROM SiparisSepeti", conn);

            object maxIDResult = com.ExecuteScalar();

            if (maxIDResult != DBNull.Value)
            {

                yeniSepetID = Convert.ToInt32(maxIDResult) + 1;
            }

            string insertSorgu = "INSERT INTO SiparisSepeti (SepetID, ParcaID, SiparisAdedi, EkleyenAdminID, SiparisDurumu) VALUES ("
                              + yeniSepetID + "," + txtParcaID_Stok.Text + "," + siparisAdedi + "," + ekleyenAdminID + "," + "'Sepette')";

            com.CommandText = insertSorgu;
            com.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show(txtParcaAdi_Stok.Text + " adlı parçadan " + siparisAdedi + " adet sipariş sepetine eklendi.", "Başarılı");
            SepetListele();
        }

        void ServisListele()
        {
            conn = new SqlConnection("Data Source=001EMRE\\SQLEXPRESS; Initial Catalog=takip_arac; Integrated Security=True;");
            conn.Open();


            string sorgu = "SELECT S.ServisID, A.Plaka, (M.Ad + ' ' + M.Soyad) AS Musteri, S.GelisTarihi, S.Durum, S.TahminiCikisTarihi, S.ToplamTutar " +
                           "FROM ServisKayitlari S " + "LEFT JOIN Araclar A ON S.AracID = A.AracID " + "LEFT JOIN Musteriler M ON A.MusteriID = M.MusteriID " + "WHERE 1=1";

            if (txtPlakaAra.Text != "" && txtPlakaAra.Text != "PlakaAra")
            {
                sorgu += " AND A.Plaka LIKE '%" + txtPlakaAra.Text + "%'";
            }


            if (cmbDurumFiltresi.Text != "Tümü" && cmbDurumFiltresi.Text != "")
            {
                sorgu += " AND S.Durum = '" + cmbDurumFiltresi.Text + "'";
            }

            sorgu += " ORDER BY S.GelisTarihi DESC";

            SqlDataAdapter adapter = new SqlDataAdapter(sorgu, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            dgvServisKayitlari.DataSource = dt;

            conn.Close();
        }

        private void btnYeniServisKaydi_Click(object sender, EventArgs e)
        {


            Form_ServisDetay servisFormu = new Form_ServisDetay();


            servisFormu.ShowDialog();


            ServisListele();
        }

        private void btnServisGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvServisKayitlari.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz servisi listeden seçin.", "Uyarı");
                return;
            }


            int seciliID = Convert.ToInt32(dgvServisKayitlari.SelectedRows[0].Cells["ServisID"].Value);

            Form_ServisDetay servisFormu = new Form_ServisDetay();

            servisFormu.GelenServisID = seciliID;

            servisFormu.ShowDialog();
            ServisListele();
        }

        private void btnServisSil_Click(object sender, EventArgs e)
        {

            if (dgvServisKayitlari.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek servisi listeden seçin.", "Uyarı");
                return;
            }


            string seciliServisID = dgvServisKayitlari.SelectedRows[0].Cells["ServisID"].Value.ToString();


            DialogResult cevap = MessageBox.Show("Bu servis kaydını ve içindeki parça listesini silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (cevap == DialogResult.No) return;

            conn = new SqlConnection("Data Source=001EMRE\\SQLEXPRESS; Initial Catalog=takip_arac; Integrated Security=True;");
            conn.Open();

            SqlCommand comParcaSil = new SqlCommand("DELETE FROM KullanilanParcalar WHERE ServisID = " + seciliServisID, conn);
            comParcaSil.ExecuteNonQuery();

            SqlCommand comServisSil = new SqlCommand("DELETE FROM ServisKayitlari WHERE ServisID = " + seciliServisID, conn);
            comServisSil.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Servis kaydı başarıyla silindi.", "Başarılı");

            ServisListele();
        }
        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            Form_Giris giris = new Form_Giris();
            giris.Show();
            this.Close();
        }

        private void txtPlakaAra_TextChanged(object sender, EventArgs e)
        {
            ServisListele();
        }

        private void cmbDurumFiltresi_SelectedIndexChanged(object sender, EventArgs e)
        {
            ServisListele();
        }

    }
}
