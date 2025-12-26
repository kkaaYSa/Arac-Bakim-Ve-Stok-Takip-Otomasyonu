namespace Araç_bakım_ve_yedek_parça_stok_takip
{
    partial class Form_AdminPaneli
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnServisSil = new System.Windows.Forms.Button();
            this.dgvServisKayitlari = new System.Windows.Forms.DataGridView();
            this.txtPlakaAra = new System.Windows.Forms.TextBox();
            this.cmbDurumFiltresi = new System.Windows.Forms.ComboBox();
            this.btnServisGuncelle = new System.Windows.Forms.Button();
            this.btnYeniServisKaydi = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnParcaSil = new System.Windows.Forms.Button();
            this.btnParcaGuncelle = new System.Windows.Forms.Button();
            this.nudMinStokSeviyesi_Stok = new System.Windows.Forms.NumericUpDown();
            this.nudStokAdedi_Stok = new System.Windows.Forms.NumericUpDown();
            this.txtBrimFiyati_Stok = new System.Windows.Forms.TextBox();
            this.txtParcaAdi_Stok = new System.Windows.Forms.TextBox();
            this.txtParcaKodu_Stok = new System.Windows.Forms.TextBox();
            this.txtParcaID_Stok = new System.Windows.Forms.TextBox();
            this.btnEksikParcayiSepeteEkle = new System.Windows.Forms.Button();
            this.btnYeniParcaEkle = new System.Windows.Forms.Button();
            this.dgvStokDurumu = new System.Windows.Forms.DataGridView();
            this.txtParcaAra = new System.Windows.Forms.TextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnListeyiYazdir = new System.Windows.Forms.Button();
            this.btnSiparisiOnayla = new System.Windows.Forms.Button();
            this.btnSepettenCikar = new System.Windows.Forms.Button();
            this.dgvSiparisSepeti = new System.Windows.Forms.DataGridView();
            this.tabControl.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServisKayitlari)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinStokSeviyesi_Stok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStokAdedi_Stok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokDurumu)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisSepeti)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikisYap.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikisYap.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnCikisYap.Location = new System.Drawing.Point(760, 628);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(121, 38);
            this.btnCikisYap.TabIndex = 1;
            this.btnCikisYap.Text = "cikis yap";
            this.btnCikisYap.UseVisualStyleBackColor = true;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPage1);
            this.tabControl.Controls.Add(this.tabPage2);
            this.tabControl.Controls.Add(this.tabPage3);
            this.tabControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabControl.Location = new System.Drawing.Point(24, 26);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(861, 582);
            this.tabControl.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Black;
            this.tabPage1.BackgroundImage = global::Araç_bakım_ve_yedek_parça_stok_takip.Properties.Resources._1;
            this.tabPage1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tabPage1.Controls.Add(this.btnServisSil);
            this.tabPage1.Controls.Add(this.dgvServisKayitlari);
            this.tabPage1.Controls.Add(this.txtPlakaAra);
            this.tabPage1.Controls.Add(this.cmbDurumFiltresi);
            this.tabPage1.Controls.Add(this.btnServisGuncelle);
            this.tabPage1.Controls.Add(this.btnYeniServisKaydi);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(853, 556);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "SERVİS KAYDI";
            // 
            // btnServisSil
            // 
            this.btnServisSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServisSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnServisSil.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnServisSil.Location = new System.Drawing.Point(595, 422);
            this.btnServisSil.Name = "btnServisSil";
            this.btnServisSil.Size = new System.Drawing.Size(198, 36);
            this.btnServisSil.TabIndex = 4;
            this.btnServisSil.Text = "Seçili Servisi Sil";
            this.btnServisSil.UseVisualStyleBackColor = true;
            this.btnServisSil.Click += new System.EventHandler(this.btnServisSil_Click);
            // 
            // dgvServisKayitlari
            // 
            this.dgvServisKayitlari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServisKayitlari.Location = new System.Drawing.Point(52, 153);
            this.dgvServisKayitlari.Name = "dgvServisKayitlari";
            this.dgvServisKayitlari.RowHeadersWidth = 51;
            this.dgvServisKayitlari.Size = new System.Drawing.Size(741, 237);
            this.dgvServisKayitlari.TabIndex = 3;
            // 
            // txtPlakaAra
            // 
            this.txtPlakaAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPlakaAra.Location = new System.Drawing.Point(451, 102);
            this.txtPlakaAra.Name = "txtPlakaAra";
            this.txtPlakaAra.Size = new System.Drawing.Size(176, 20);
            this.txtPlakaAra.TabIndex = 2;
            this.txtPlakaAra.Text = "PlakaAra";
            this.txtPlakaAra.TextChanged += new System.EventHandler(this.txtPlakaAra_TextChanged);
            // 
            // cmbDurumFiltresi
            // 
            this.cmbDurumFiltresi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbDurumFiltresi.FormattingEnabled = true;
            this.cmbDurumFiltresi.Location = new System.Drawing.Point(215, 102);
            this.cmbDurumFiltresi.Name = "cmbDurumFiltresi";
            this.cmbDurumFiltresi.Size = new System.Drawing.Size(176, 21);
            this.cmbDurumFiltresi.TabIndex = 1;
            this.cmbDurumFiltresi.Text = "DurumFiltresi";
            this.cmbDurumFiltresi.SelectedIndexChanged += new System.EventHandler(this.cmbDurumFiltresi_SelectedIndexChanged);
            // 
            // btnServisGuncelle
            // 
            this.btnServisGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServisGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnServisGuncelle.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnServisGuncelle.Location = new System.Drawing.Point(321, 422);
            this.btnServisGuncelle.Name = "btnServisGuncelle";
            this.btnServisGuncelle.Size = new System.Drawing.Size(198, 36);
            this.btnServisGuncelle.TabIndex = 0;
            this.btnServisGuncelle.Text = "ServisGuncelle";
            this.btnServisGuncelle.UseVisualStyleBackColor = true;
            this.btnServisGuncelle.Click += new System.EventHandler(this.btnServisGuncelle_Click);
            // 
            // btnYeniServisKaydi
            // 
            this.btnYeniServisKaydi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniServisKaydi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYeniServisKaydi.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnYeniServisKaydi.Location = new System.Drawing.Point(52, 422);
            this.btnYeniServisKaydi.Name = "btnYeniServisKaydi";
            this.btnYeniServisKaydi.Size = new System.Drawing.Size(198, 36);
            this.btnYeniServisKaydi.TabIndex = 0;
            this.btnYeniServisKaydi.Text = "YeniServisKaydi";
            this.btnYeniServisKaydi.UseVisualStyleBackColor = true;
            this.btnYeniServisKaydi.Click += new System.EventHandler(this.btnYeniServisKaydi_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Black;
            this.tabPage2.BackgroundImage = global::Araç_bakım_ve_yedek_parça_stok_takip.Properties.Resources._1;
            this.tabPage2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.btnParcaSil);
            this.tabPage2.Controls.Add(this.btnParcaGuncelle);
            this.tabPage2.Controls.Add(this.nudMinStokSeviyesi_Stok);
            this.tabPage2.Controls.Add(this.nudStokAdedi_Stok);
            this.tabPage2.Controls.Add(this.txtBrimFiyati_Stok);
            this.tabPage2.Controls.Add(this.txtParcaAdi_Stok);
            this.tabPage2.Controls.Add(this.txtParcaKodu_Stok);
            this.tabPage2.Controls.Add(this.txtParcaID_Stok);
            this.tabPage2.Controls.Add(this.btnEksikParcayiSepeteEkle);
            this.tabPage2.Controls.Add(this.btnYeniParcaEkle);
            this.tabPage2.Controls.Add(this.dgvStokDurumu);
            this.tabPage2.Controls.Add(this.txtParcaAra);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(853, 556);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "PARÇA TAKİP";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label7.Location = new System.Drawing.Point(270, 374);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(118, 15);
            this.label7.TabIndex = 14;
            this.label7.Text = "MİN STOK ADEDİ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label6.Location = new System.Drawing.Point(459, 373);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 15);
            this.label6.TabIndex = 13;
            this.label6.Text = "STOK ADEDİ";
//            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label5.Location = new System.Drawing.Point(612, 283);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 15);
            this.label5.TabIndex = 12;
            this.label5.Text = "PARÇA BRİM FİYATI";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label4.Location = new System.Drawing.Point(463, 290);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 15);
            this.label4.TabIndex = 11;
            this.label4.Text = "PARÇA ADI";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label3.Location = new System.Drawing.Point(276, 289);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 15);
            this.label3.TabIndex = 10;
            this.label3.Text = "PARÇA KODU";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(107, 288);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 15);
            this.label2.TabIndex = 9;
            this.label2.Text = "PARÇA ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(326, 36);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(169, 15);
            this.label1.TabIndex = 8;
            this.label1.Text = "PARÇA KODU İLE ARAMA";
            // 
            // btnParcaSil
            // 
            this.btnParcaSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnParcaSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnParcaSil.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnParcaSil.Location = new System.Drawing.Point(417, 460);
            this.btnParcaSil.Margin = new System.Windows.Forms.Padding(2);
            this.btnParcaSil.Name = "btnParcaSil";
            this.btnParcaSil.Size = new System.Drawing.Size(163, 38);
            this.btnParcaSil.TabIndex = 7;
            this.btnParcaSil.Text = "ParcaSil";
            this.btnParcaSil.UseVisualStyleBackColor = true;
            this.btnParcaSil.Click += new System.EventHandler(this.btnParcaSil_Click);
            // 
            // btnParcaGuncelle
            // 
            this.btnParcaGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnParcaGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnParcaGuncelle.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnParcaGuncelle.Location = new System.Drawing.Point(238, 462);
            this.btnParcaGuncelle.Margin = new System.Windows.Forms.Padding(2);
            this.btnParcaGuncelle.Name = "btnParcaGuncelle";
            this.btnParcaGuncelle.Size = new System.Drawing.Size(163, 36);
            this.btnParcaGuncelle.TabIndex = 6;
            this.btnParcaGuncelle.Text = "ParcaGuncelle";
            this.btnParcaGuncelle.UseVisualStyleBackColor = true;
            this.btnParcaGuncelle.Click += new System.EventHandler(this.btnParcaGuncelle_Click);
            // 
            // nudMinStokSeviyesi_Stok
            // 
            this.nudMinStokSeviyesi_Stok.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nudMinStokSeviyesi_Stok.Location = new System.Drawing.Point(245, 399);
            this.nudMinStokSeviyesi_Stok.Margin = new System.Windows.Forms.Padding(2);
            this.nudMinStokSeviyesi_Stok.Name = "nudMinStokSeviyesi_Stok";
            this.nudMinStokSeviyesi_Stok.Size = new System.Drawing.Size(163, 20);
            this.nudMinStokSeviyesi_Stok.TabIndex = 5;
            // 
            // nudStokAdedi_Stok
            // 
            this.nudStokAdedi_Stok.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nudStokAdedi_Stok.Location = new System.Drawing.Point(417, 399);
            this.nudStokAdedi_Stok.Margin = new System.Windows.Forms.Padding(2);
            this.nudStokAdedi_Stok.Name = "nudStokAdedi_Stok";
            this.nudStokAdedi_Stok.Size = new System.Drawing.Size(163, 20);
            this.nudStokAdedi_Stok.TabIndex = 5;
            // 
            // txtBrimFiyati_Stok
            // 
            this.txtBrimFiyati_Stok.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtBrimFiyati_Stok.Location = new System.Drawing.Point(602, 314);
            this.txtBrimFiyati_Stok.Margin = new System.Windows.Forms.Padding(2);
            this.txtBrimFiyati_Stok.Name = "txtBrimFiyati_Stok";
            this.txtBrimFiyati_Stok.Size = new System.Drawing.Size(156, 20);
            this.txtBrimFiyati_Stok.TabIndex = 4;
            // 
            // txtParcaAdi_Stok
            // 
            this.txtParcaAdi_Stok.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtParcaAdi_Stok.Location = new System.Drawing.Point(424, 314);
            this.txtParcaAdi_Stok.Margin = new System.Windows.Forms.Padding(2);
            this.txtParcaAdi_Stok.Name = "txtParcaAdi_Stok";
            this.txtParcaAdi_Stok.Size = new System.Drawing.Size(156, 20);
            this.txtParcaAdi_Stok.TabIndex = 4;
            // 
            // txtParcaKodu_Stok
            // 
            this.txtParcaKodu_Stok.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtParcaKodu_Stok.Location = new System.Drawing.Point(245, 314);
            this.txtParcaKodu_Stok.Margin = new System.Windows.Forms.Padding(2);
            this.txtParcaKodu_Stok.Name = "txtParcaKodu_Stok";
            this.txtParcaKodu_Stok.Size = new System.Drawing.Size(156, 20);
            this.txtParcaKodu_Stok.TabIndex = 4;
//            this.txtParcaKodu_Stok.TextChanged += new System.EventHandler(this.txtParcaKodu_Stok_TextChanged);
            // 
            // txtParcaID_Stok
            // 
            this.txtParcaID_Stok.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtParcaID_Stok.Location = new System.Drawing.Point(68, 314);
            this.txtParcaID_Stok.Margin = new System.Windows.Forms.Padding(2);
            this.txtParcaID_Stok.Name = "txtParcaID_Stok";
            this.txtParcaID_Stok.Size = new System.Drawing.Size(156, 20);
            this.txtParcaID_Stok.TabIndex = 4;
            // 
            // btnEksikParcayiSepeteEkle
            // 
            this.btnEksikParcayiSepeteEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEksikParcayiSepeteEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEksikParcayiSepeteEkle.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnEksikParcayiSepeteEkle.Location = new System.Drawing.Point(595, 460);
            this.btnEksikParcayiSepeteEkle.Name = "btnEksikParcayiSepeteEkle";
            this.btnEksikParcayiSepeteEkle.Size = new System.Drawing.Size(163, 38);
            this.btnEksikParcayiSepeteEkle.TabIndex = 3;
            this.btnEksikParcayiSepeteEkle.Text = "EksikParcayiSepeteEkle";
            this.btnEksikParcayiSepeteEkle.UseVisualStyleBackColor = true;
            this.btnEksikParcayiSepeteEkle.Click += new System.EventHandler(this.btnEksikParcayiSepeteEkle_Click);
            // 
            // btnYeniParcaEkle
            // 
            this.btnYeniParcaEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniParcaEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYeniParcaEkle.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnYeniParcaEkle.Location = new System.Drawing.Point(61, 462);
            this.btnYeniParcaEkle.Name = "btnYeniParcaEkle";
            this.btnYeniParcaEkle.Size = new System.Drawing.Size(163, 36);
            this.btnYeniParcaEkle.TabIndex = 2;
            this.btnYeniParcaEkle.Text = "YeniParcaEkle";
            this.btnYeniParcaEkle.UseVisualStyleBackColor = true;
            this.btnYeniParcaEkle.Click += new System.EventHandler(this.btnYeniParcaEkle_Click);
            // 
            // dgvStokDurumu
            // 
            this.dgvStokDurumu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStokDurumu.Location = new System.Drawing.Point(68, 80);
            this.dgvStokDurumu.Name = "dgvStokDurumu";
            this.dgvStokDurumu.RowHeadersWidth = 51;
            this.dgvStokDurumu.Size = new System.Drawing.Size(690, 189);
            this.dgvStokDurumu.TabIndex = 1;
            this.dgvStokDurumu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStokDurumu_CellClick);
            // 
            // txtParcaAra
            // 
            this.txtParcaAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtParcaAra.Location = new System.Drawing.Point(329, 54);
            this.txtParcaAra.Name = "txtParcaAra";
            this.txtParcaAra.Size = new System.Drawing.Size(166, 20);
            this.txtParcaAra.TabIndex = 0;
            this.txtParcaAra.TextChanged += new System.EventHandler(this.txtParcaAra_TextChanged);
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.Transparent;
            this.tabPage3.BackgroundImage = global::Araç_bakım_ve_yedek_parça_stok_takip.Properties.Resources._1;
            this.tabPage3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tabPage3.Controls.Add(this.btnListeyiYazdir);
            this.tabPage3.Controls.Add(this.btnSiparisiOnayla);
            this.tabPage3.Controls.Add(this.btnSepettenCikar);
            this.tabPage3.Controls.Add(this.dgvSiparisSepeti);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(853, 556);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "SEPET";
            // 
            // btnListeyiYazdir
            // 
            this.btnListeyiYazdir.BackColor = System.Drawing.Color.Black;
            this.btnListeyiYazdir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnListeyiYazdir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListeyiYazdir.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnListeyiYazdir.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnListeyiYazdir.Location = new System.Drawing.Point(360, 365);
            this.btnListeyiYazdir.Name = "btnListeyiYazdir";
            this.btnListeyiYazdir.Size = new System.Drawing.Size(117, 43);
            this.btnListeyiYazdir.TabIndex = 1;
            this.btnListeyiYazdir.Text = "ListeyiYazdir";
            this.btnListeyiYazdir.UseVisualStyleBackColor = false;
            // 
            // btnSiparisiOnayla
            // 
            this.btnSiparisiOnayla.BackColor = System.Drawing.Color.Black;
            this.btnSiparisiOnayla.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnSiparisiOnayla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiparisiOnayla.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisiOnayla.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnSiparisiOnayla.Location = new System.Drawing.Point(493, 365);
            this.btnSiparisiOnayla.Name = "btnSiparisiOnayla";
            this.btnSiparisiOnayla.Size = new System.Drawing.Size(117, 43);
            this.btnSiparisiOnayla.TabIndex = 1;
            this.btnSiparisiOnayla.Text = "SiparisiOnayla";
            this.btnSiparisiOnayla.UseVisualStyleBackColor = false;
            // 
            // btnSepettenCikar
            // 
            this.btnSepettenCikar.BackColor = System.Drawing.Color.Black;
            this.btnSepettenCikar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnSepettenCikar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSepettenCikar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSepettenCikar.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnSepettenCikar.Location = new System.Drawing.Point(222, 365);
            this.btnSepettenCikar.Name = "btnSepettenCikar";
            this.btnSepettenCikar.Size = new System.Drawing.Size(117, 43);
            this.btnSepettenCikar.TabIndex = 1;
            this.btnSepettenCikar.Text = "SepettenCikar";
            this.btnSepettenCikar.UseVisualStyleBackColor = false;
            this.btnSepettenCikar.Click += new System.EventHandler(this.btnSepettenCikar_Click);
            // 
            // dgvSiparisSepeti
            // 
            this.dgvSiparisSepeti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSiparisSepeti.Location = new System.Drawing.Point(147, 73);
            this.dgvSiparisSepeti.Name = "dgvSiparisSepeti";
            this.dgvSiparisSepeti.RowHeadersWidth = 51;
            this.dgvSiparisSepeti.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSiparisSepeti.Size = new System.Drawing.Size(547, 275);
            this.dgvSiparisSepeti.TabIndex = 0;
            // 
            // Form_AdminPaneli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(908, 684);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btnCikisYap);
            this.DoubleBuffered = true;
            this.Name = "Form_AdminPaneli";
            this.ShowIcon = false;
            this.Text = "Form_AdminPaneli";
            this.Load += new System.EventHandler(this.Form_AdminPaneli_Load);
            this.tabControl.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServisKayitlari)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinStokSeviyesi_Stok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStokAdedi_Stok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokDurumu)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisSepeti)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btnServisGuncelle;
        private System.Windows.Forms.Button btnYeniServisKaydi;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvServisKayitlari;
        private System.Windows.Forms.TextBox txtPlakaAra;
        private System.Windows.Forms.ComboBox cmbDurumFiltresi;
        private System.Windows.Forms.Button btnEksikParcayiSepeteEkle;
        private System.Windows.Forms.Button btnYeniParcaEkle;
        private System.Windows.Forms.DataGridView dgvStokDurumu;
        private System.Windows.Forms.TextBox txtParcaAra;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btnListeyiYazdir;
        private System.Windows.Forms.Button btnSiparisiOnayla;
        private System.Windows.Forms.Button btnSepettenCikar;
        private System.Windows.Forms.DataGridView dgvSiparisSepeti;
        private System.Windows.Forms.Button btnParcaSil;
        private System.Windows.Forms.Button btnParcaGuncelle;
        private System.Windows.Forms.NumericUpDown nudMinStokSeviyesi_Stok;
        private System.Windows.Forms.NumericUpDown nudStokAdedi_Stok;
        private System.Windows.Forms.TextBox txtBrimFiyati_Stok;
        private System.Windows.Forms.TextBox txtParcaAdi_Stok;
        private System.Windows.Forms.TextBox txtParcaKodu_Stok;
        private System.Windows.Forms.TextBox txtParcaID_Stok;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnServisSil;
    }
}