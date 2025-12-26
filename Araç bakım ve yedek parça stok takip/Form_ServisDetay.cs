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
    public partial class Form_ServisDetay : Form
    {
        public Form_ServisDetay()
        {
            InitializeComponent();
        }


        SqlConnection conn = new SqlConnection("Data Source=001EMRE\\SQLEXPRESS; Initial Catalog=takip_arac; Integrated Security=True;");

        public int GelenServisID = 0;
        int bulunanAracID = 0;
        decimal toplamTutar = 0;
        DataTable dtSepet;

        private void Form_ServisDetay_Load(object sender, EventArgs e)
        {

            cmbServisDurumu.Items.Add("Kabul Edildi");
            cmbServisDurumu.Items.Add("İşlemde");
            cmbServisDurumu.Items.Add("Parça Bekleniyor");
            cmbServisDurumu.Items.Add("Tamamlandı");
            cmbServisDurumu.SelectedIndex = 0;

            ParcalariGetir();

            SepetTablosunuOlustur();

            lblToplamTutar.Text = "0.00 TL";

            if (GelenServisID > 0)
            {
                ServisBilgileriniGetir();

                btnServisKaydet.Text = "Güncelle";
            }
        }

        void ServisBilgileriniGetir()
        {
            conn.Open();

            string sorgu = "SELECT S.*, A.Plaka FROM ServisKayitlari S JOIN Araclar A ON S.AracID = A.AracID WHERE S.ServisID = " + GelenServisID;
            SqlCommand com = new SqlCommand(sorgu, conn);
            SqlDataReader dr = com.ExecuteReader();

            if (dr.Read())
            {
                txtPlaka.Text = dr["Plaka"].ToString();
                txtAracSikayeti.Text = dr["AracSikayeti"].ToString();
                txtYapilanIslemler.Text = dr["YapilanIslemAciklamasi"].ToString();
                cmbServisDurumu.Text = dr["Durum"].ToString();
                dtpTahminiCikisTarihi.Value = Convert.ToDateTime(dr["TahminiCikisTarihi"]);

                bulunanAracID = Convert.ToInt32(dr["AracID"]);

                toplamTutar = 0;
            }
            dr.Close();

            string parcaSorgu = "SELECT KP.ParcaID, P.ParcaAdi, KP.KullanilanAdet, KP.PracaBrimFiyati " + "FROM KullanilanParcalar KP " + "JOIN Parcalar P ON KP.ParcaID = P.ParcaID " + "WHERE KP.ServisID = " + GelenServisID;

            SqlCommand comParca = new SqlCommand(parcaSorgu, conn);
            SqlDataReader drParca = comParca.ExecuteReader();

            while (drParca.Read())
            {
                int pID = Convert.ToInt32(drParca["ParcaID"]);
                string pAdi = drParca["ParcaAdi"].ToString();
                int pAdet = Convert.ToInt32(drParca["KullanilanAdet"]);
                decimal pFiyat = Convert.ToDecimal(drParca["PracaBrimFiyati"]);
                decimal satirToplami = pAdet * pFiyat;

                dtSepet.Rows.Add(pID, pAdi, pAdet, pFiyat, satirToplami);

                toplamTutar += satirToplami;
            }
            drParca.Close();

            lblToplamTutar.Text = toplamTutar.ToString() + " TL";

            conn.Close();
        }
        void ParcalariGetir()
        {
            conn.Open();

            SqlDataAdapter da = new SqlDataAdapter("SELECT ParcaID, ParcaAdi FROM Parcalar WHERE StokAdedi > 0", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbStoktakiParcalar.DisplayMember = "ParcaAdi";
            cmbStoktakiParcalar.ValueMember = "ParcaID";
            cmbStoktakiParcalar.DataSource = dt;
            conn.Close();
        }

        void SepetTablosunuOlustur()
        {

            dtSepet = new DataTable();
            dtSepet.Columns.Add("ParcaID", typeof(int));
            dtSepet.Columns.Add("ParcaAdi", typeof(string));
            dtSepet.Columns.Add("Adet", typeof(int));
            dtSepet.Columns.Add("BirimFiyat", typeof(decimal));
            dtSepet.Columns.Add("Toplam", typeof(decimal));

            dgvBuServistekiParcalar.DataSource = dtSepet;

        }

        private void btnPlakaSorgula_Click_1(object sender, EventArgs e)
        {
            if (txtPlaka.Text == "")
            {
                MessageBox.Show("Lütfen bir plaka girin.", "Uyarı");
                return;
            }

            conn.Open();

            string sorgu = "SELECT A.AracID, A.Marka, A.Model, M.Ad, M.Soyad " + "FROM Araclar A " + "INNER JOIN Musteriler M ON A.MusteriID = M.MusteriID " + "WHERE A.Plaka = '" + txtPlaka.Text + "'";

            SqlCommand com = new SqlCommand(sorgu, conn);
            SqlDataReader dr = com.ExecuteReader();

            if (dr.Read())
            {
                bulunanAracID = Convert.ToInt32(dr["AracID"]);
                lblAracMarkaModel.Text = dr["Marka"].ToString() + " - " + dr["Model"].ToString();
                lblMusteriAdSoyad.Text = dr["Ad"].ToString() + " " + dr["Soyad"].ToString();
                lblAracMarkaModel.ForeColor = Color.Green;
            }
            else
            {
                MessageBox.Show("Bu plakaya ait araç bulunamadı!", "Hata");
                bulunanAracID = 0;
                lblAracMarkaModel.Text = "Bulunamadı";
                lblMusteriAdSoyad.Text = "-";
                lblAracMarkaModel.ForeColor = Color.Red;
            }
            conn.Close();
        }

        private void btnParcaEkle_Click_1(object sender, EventArgs e)
        {
            if (cmbStoktakiParcalar.SelectedValue == null) return;

            int seciliParcaID = (int)cmbStoktakiParcalar.SelectedValue;
            string seciliParcaAdi = cmbStoktakiParcalar.Text;
            int adet = (int)nudParcaAdet.Value;

            if (adet <= 0)
            {
                MessageBox.Show("Lütfen en az 1 adet seçin.", "Uyarı");
                return;
            }

            conn.Open();
            SqlCommand com = new SqlCommand("SELECT BrimFiyat" + "" + " FROM Parcalar WHERE ParcaID=" + seciliParcaID, conn);

            decimal fiyat = Convert.ToDecimal(com.ExecuteScalar());
            conn.Close();

            decimal satirToplami = fiyat * adet;

            dtSepet.Rows.Add(seciliParcaID, seciliParcaAdi, adet, fiyat, satirToplami);

            toplamTutar += satirToplami;
            lblToplamTutar.Text = toplamTutar.ToString() + " TL";
        }

        private void btnSeciliParcayiCikar_Click_1(object sender, EventArgs e)
        {
            if (dgvBuServistekiParcalar.SelectedRows.Count > 0)
            {
                decimal silinecekTutar = Convert.ToDecimal(dgvBuServistekiParcalar.SelectedRows[0].Cells["Toplam"].Value);
                toplamTutar -= silinecekTutar;
                lblToplamTutar.Text = toplamTutar.ToString() + " TL";

                dgvBuServistekiParcalar.Rows.RemoveAt(dgvBuServistekiParcalar.SelectedRows[0].Index);
            }
        }

        private void btnServisKaydet_Click_1(object sender, EventArgs e)
        {
            if (bulunanAracID == 0 && GelenServisID == 0)
            {
                MessageBox.Show("Lütfen geçerli bir plaka sorgulayın.", "Uyarı");
                return;
            }

            conn.Open();
            string tarihSql = dtpTahminiCikisTarihi.Value.ToString("yyyy-MM-dd");
            string tutarSql = toplamTutar.ToString().Replace(",", ".");

            if (GelenServisID == 0)
            {

                int yeniServisID = 1;
                SqlCommand comID = new SqlCommand("SELECT MAX(ServisID) FROM ServisKayitlari", conn);
                object maxIDResult = comID.ExecuteScalar();
                if (maxIDResult != DBNull.Value) yeniServisID = Convert.ToInt32(maxIDResult) + 1;

                string servisInsert = "INSERT INTO ServisKayitlari (ServisID, AracID, GelisTarihi, TahminiCikisTarihi, AracSikayeti, YapilanIslemAciklamasi, Durum, ToplamTutar, KayitAcanAdminID) VALUES ("
                + yeniServisID + ", " + bulunanAracID + ", GETDATE(), '" + tarihSql + "', '" + txtAracSikayeti.Text + "', '" + txtYapilanIslemler.Text + "', '" + cmbServisDurumu.Text + "', " + tutarSql + ", 1)";

                SqlCommand comServis = new SqlCommand(servisInsert, conn);
                comServis.ExecuteNonQuery();

                int parcaKayitID = 1;
                SqlCommand comParcaID = new SqlCommand("SELECT MAX(ID) FROM KullanilanParcalar", conn);
                object maxParcaID = comParcaID.ExecuteScalar();

                if (maxParcaID != DBNull.Value)
                {
                    parcaKayitID = Convert.ToInt32(maxParcaID);
                }

                foreach (DataRow satir in dtSepet.Rows)
                {

                    parcaKayitID++;

                    int pID = (int)satir["ParcaID"];
                    int pAdet = (int)satir["Adet"];
                    string pFiyat = satir["BirimFiyat"].ToString().Replace(",", ".");

                    string parcaInsert = "INSERT INTO KullanilanParcalar (ID, ServisID, ParcaID, KullanilanAdet, PracaBrimFiyati) VALUES (" + parcaKayitID + ", " + yeniServisID + ", " + pID + ", " + pAdet + ", " + pFiyat + ")";

                    SqlCommand comParca = new SqlCommand(parcaInsert, conn);
                    comParca.ExecuteNonQuery();

                    string stokDusur = "UPDATE Parcalar SET StokAdedi = StokAdedi - " + pAdet + " WHERE ParcaID=" + pID;
                    SqlCommand comStok = new SqlCommand(stokDusur, conn);
                    comStok.ExecuteNonQuery();
                }


                MessageBox.Show("Kayıt Oluşturuldu.", "Başarılı");
            }
            else
            {
                SqlCommand comEskiParcalar = new SqlCommand("SELECT ParcaID, KullanilanAdet FROM KullanilanParcalar WHERE ServisID=" + GelenServisID, conn);
                SqlDataReader drEski = comEskiParcalar.ExecuteReader();
                DataTable dtEski = new DataTable();
                dtEski.Load(drEski);

                foreach (DataRow row in dtEski.Rows)
                {
                    string stokIade = "UPDATE Parcalar SET StokAdedi = StokAdedi + " + row["KullanilanAdet"] + " WHERE ParcaID=" + row["ParcaID"];
                    SqlCommand comIade = new SqlCommand(stokIade, conn);
                    comIade.ExecuteNonQuery();
                }


                SqlCommand comTemizle = new SqlCommand("DELETE FROM KullanilanParcalar WHERE ServisID=" + GelenServisID, conn);
                comTemizle.ExecuteNonQuery();


                string updateSorgu = "UPDATE ServisKayitlari SET " + "AracSikayeti = '" + txtAracSikayeti.Text + "', " + "YapilanIslemAciklamasi = '" + txtYapilanIslemler.Text + "', " +
                        "Durum = '" + cmbServisDurumu.Text + "', " + "TahminiCikisTarihi = '" + tarihSql + "', " + "ToplamTutar = " + tutarSql + " " + "WHERE ServisID = " + GelenServisID;

                SqlCommand comUpdate = new SqlCommand(updateSorgu, conn);
                comUpdate.ExecuteNonQuery();


                int parcaKayitID = 1;
                SqlCommand comParcaID = new SqlCommand("SELECT MAX(ID) FROM KullanilanParcalar", conn);
                object maxParcaID = comParcaID.ExecuteScalar();
                if (maxParcaID != DBNull.Value) parcaKayitID = Convert.ToInt32(maxParcaID);

                foreach (DataRow satir in dtSepet.Rows)
                {
                    parcaKayitID++;

                    int pID = (int)satir["ParcaID"];
                    int pAdet = (int)satir["Adet"];
                    string pFiyat = satir["BirimFiyat"].ToString().Replace(",", ".");

                    string parcaInsert = "INSERT INTO KullanilanParcalar (ID, ServisID, ParcaID, KullanilanAdet, PracaBrimFiyati) VALUES (" + parcaKayitID + ", " + GelenServisID + ", " + pID + ", " + pAdet + ", " + pFiyat + ")";

                    SqlCommand comParca = new SqlCommand(parcaInsert, conn);
                    comParca.ExecuteNonQuery();

                    string stokDusur = "UPDATE Parcalar SET StokAdedi = StokAdedi - " + pAdet + " WHERE ParcaID=" + pID;
                    SqlCommand comStok = new SqlCommand(stokDusur, conn);
                    comStok.ExecuteNonQuery();
                }

                MessageBox.Show("Servis kaydı ve parça listesi güncellendi.", "Başarılı");
            }

            conn.Close();
            this.Close();
        }
    }
}