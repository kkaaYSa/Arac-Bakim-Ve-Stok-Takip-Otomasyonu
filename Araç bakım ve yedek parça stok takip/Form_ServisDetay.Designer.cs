namespace Araç_bakım_ve_yedek_parça_stok_takip
{
    partial class Form_ServisDetay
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblAracMarkaModel = new System.Windows.Forms.Label();
            this.lblMusteriAdSoyad = new System.Windows.Forms.Label();
            this.btnPlakaSorgula = new System.Windows.Forms.Button();
            this.txtPlaka = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTahminiCikisTarihi = new System.Windows.Forms.DateTimePicker();
            this.cmbServisDurumu = new System.Windows.Forms.ComboBox();
            this.txtYapilanIslemler = new System.Windows.Forms.TextBox();
            this.txtAracSikayeti = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnSeciliParcayiCikar = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvBuServistekiParcalar = new System.Windows.Forms.DataGridView();
            this.btnParcaEkle = new System.Windows.Forms.Button();
            this.cmbStoktakiParcalar = new System.Windows.Forms.ComboBox();
            this.nudParcaAdet = new System.Windows.Forms.NumericUpDown();
            this.lblToplamTutar = new System.Windows.Forms.Label();
            this.btnServisKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuServistekiParcalar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParcaAdet)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.lblAracMarkaModel);
            this.groupBox1.Controls.Add(this.lblMusteriAdSoyad);
            this.groupBox1.Controls.Add(this.btnPlakaSorgula);
            this.groupBox1.Controls.Add(this.txtPlaka);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox1.Location = new System.Drawing.Point(29, 17);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(320, 218);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
//            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(45, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 26);
            this.label1.TabIndex = 3;
            this.label1.Text = "PLAKA";
            // 
            // lblAracMarkaModel
            // 
            this.lblAracMarkaModel.BackColor = System.Drawing.Color.Black;
            this.lblAracMarkaModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAracMarkaModel.Location = new System.Drawing.Point(12, 165);
            this.lblAracMarkaModel.Name = "lblAracMarkaModel";
            this.lblAracMarkaModel.Size = new System.Drawing.Size(282, 21);
            this.lblAracMarkaModel.TabIndex = 2;
            this.lblAracMarkaModel.Text = "AracMarkaModel";
            // 
            // lblMusteriAdSoyad
            // 
            this.lblMusteriAdSoyad.BackColor = System.Drawing.Color.Black;
            this.lblMusteriAdSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMusteriAdSoyad.Location = new System.Drawing.Point(12, 129);
            this.lblMusteriAdSoyad.Name = "lblMusteriAdSoyad";
            this.lblMusteriAdSoyad.Size = new System.Drawing.Size(282, 26);
            this.lblMusteriAdSoyad.TabIndex = 2;
            this.lblMusteriAdSoyad.Text = "MusteriAdSoyad";
            // 
            // btnPlakaSorgula
            // 
            this.btnPlakaSorgula.BackColor = System.Drawing.Color.Black;
            this.btnPlakaSorgula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlakaSorgula.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPlakaSorgula.Location = new System.Drawing.Point(161, 57);
            this.btnPlakaSorgula.Name = "btnPlakaSorgula";
            this.btnPlakaSorgula.Size = new System.Drawing.Size(119, 31);
            this.btnPlakaSorgula.TabIndex = 1;
            this.btnPlakaSorgula.Text = "Plaka  Sorgula";
            this.btnPlakaSorgula.UseVisualStyleBackColor = false;
            this.btnPlakaSorgula.Click += new System.EventHandler(this.btnPlakaSorgula_Click_1);
            // 
            // txtPlaka
            // 
            this.txtPlaka.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPlaka.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtPlaka.Location = new System.Drawing.Point(17, 58);
            this.txtPlaka.Name = "txtPlaka";
            this.txtPlaka.Size = new System.Drawing.Size(119, 26);
            this.txtPlaka.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.dtpTahminiCikisTarihi);
            this.groupBox2.Controls.Add(this.cmbServisDurumu);
            this.groupBox2.Controls.Add(this.txtYapilanIslemler);
            this.groupBox2.Controls.Add(this.txtAracSikayeti);
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox2.Location = new System.Drawing.Point(29, 259);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(331, 308);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Black;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(95, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "İŞLEM DURUMU";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Black;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(81, 114);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(147, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "YAPILAN İŞLEMLER";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Black;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(95, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "ARAÇ ŞİKAYETİ";
            // 
            // dtpTahminiCikisTarihi
            // 
            this.dtpTahminiCikisTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpTahminiCikisTarihi.Location = new System.Drawing.Point(50, 257);
            this.dtpTahminiCikisTarihi.Name = "dtpTahminiCikisTarihi";
            this.dtpTahminiCikisTarihi.Size = new System.Drawing.Size(210, 22);
            this.dtpTahminiCikisTarihi.TabIndex = 2;
            // 
            // cmbServisDurumu
            // 
            this.cmbServisDurumu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbServisDurumu.FormattingEnabled = true;
            this.cmbServisDurumu.Location = new System.Drawing.Point(78, 211);
            this.cmbServisDurumu.Name = "cmbServisDurumu";
            this.cmbServisDurumu.Size = new System.Drawing.Size(157, 21);
            this.cmbServisDurumu.TabIndex = 1;
            // 
            // txtYapilanIslemler
            // 
            this.txtYapilanIslemler.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtYapilanIslemler.Location = new System.Drawing.Point(78, 133);
            this.txtYapilanIslemler.Multiline = true;
            this.txtYapilanIslemler.Name = "txtYapilanIslemler";
            this.txtYapilanIslemler.Size = new System.Drawing.Size(157, 31);
            this.txtYapilanIslemler.TabIndex = 0;
            // 
            // txtAracSikayeti
            // 
            this.txtAracSikayeti.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAracSikayeti.Location = new System.Drawing.Point(77, 59);
            this.txtAracSikayeti.Multiline = true;
            this.txtAracSikayeti.Name = "txtAracSikayeti";
            this.txtAracSikayeti.Size = new System.Drawing.Size(158, 30);
            this.txtAracSikayeti.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.btnSeciliParcayiCikar);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.dgvBuServistekiParcalar);
            this.groupBox3.Controls.Add(this.btnParcaEkle);
            this.groupBox3.Controls.Add(this.cmbStoktakiParcalar);
            this.groupBox3.Controls.Add(this.nudParcaAdet);
            this.groupBox3.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox3.Location = new System.Drawing.Point(391, 17);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(664, 316);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "groupBox3";
//            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(66, 255);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(108, 16);
            this.label6.TabIndex = 6;
            this.label6.Text = "PARÇA ADEDİ";
            // 
            // btnSeciliParcayiCikar
            // 
            this.btnSeciliParcayiCikar.BackColor = System.Drawing.Color.Black;
            this.btnSeciliParcayiCikar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeciliParcayiCikar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSeciliParcayiCikar.Location = new System.Drawing.Point(394, 242);
            this.btnSeciliParcayiCikar.Name = "btnSeciliParcayiCikar";
            this.btnSeciliParcayiCikar.Size = new System.Drawing.Size(130, 29);
            this.btnSeciliParcayiCikar.TabIndex = 4;
            this.btnSeciliParcayiCikar.Text = "SeciliParcayiCikar";
            this.btnSeciliParcayiCikar.UseVisualStyleBackColor = false;
            this.btnSeciliParcayiCikar.Click += new System.EventHandler(this.btnSeciliParcayiCikar_Click_1);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(66, 202);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 16);
            this.label5.TabIndex = 5;
            this.label5.Text = "PARÇA SEÇİN";
            // 
            // dgvBuServistekiParcalar
            // 
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvBuServistekiParcalar.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBuServistekiParcalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBuServistekiParcalar.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBuServistekiParcalar.Location = new System.Drawing.Point(59, 29);
            this.dgvBuServistekiParcalar.Name = "dgvBuServistekiParcalar";
            this.dgvBuServistekiParcalar.Size = new System.Drawing.Size(539, 136);
            this.dgvBuServistekiParcalar.TabIndex = 3;
            // 
            // btnParcaEkle
            // 
            this.btnParcaEkle.BackColor = System.Drawing.Color.Black;
            this.btnParcaEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnParcaEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnParcaEkle.Location = new System.Drawing.Point(394, 196);
            this.btnParcaEkle.Name = "btnParcaEkle";
            this.btnParcaEkle.Size = new System.Drawing.Size(130, 29);
            this.btnParcaEkle.TabIndex = 2;
            this.btnParcaEkle.Text = "ParcaEkle";
            this.btnParcaEkle.UseVisualStyleBackColor = false;
            this.btnParcaEkle.Click += new System.EventHandler(this.btnParcaEkle_Click_1);
            // 
            // cmbStoktakiParcalar
            // 
            this.cmbStoktakiParcalar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbStoktakiParcalar.FormattingEnabled = true;
            this.cmbStoktakiParcalar.Location = new System.Drawing.Point(187, 197);
            this.cmbStoktakiParcalar.Name = "cmbStoktakiParcalar";
            this.cmbStoktakiParcalar.Size = new System.Drawing.Size(130, 21);
            this.cmbStoktakiParcalar.TabIndex = 0;
           // this.cmbStoktakiParcalar.SelectedIndexChanged += new System.EventHandler(this.cmbStoktakiParcalar_SelectedIndexChanged);
            // 
            // nudParcaAdet
            // 
            this.nudParcaAdet.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nudParcaAdet.Location = new System.Drawing.Point(187, 248);
            this.nudParcaAdet.Name = "nudParcaAdet";
            this.nudParcaAdet.Size = new System.Drawing.Size(130, 20);
            this.nudParcaAdet.TabIndex = 1;
            // 
            // lblToplamTutar
            // 
            this.lblToplamTutar.BackColor = System.Drawing.Color.Transparent;
            this.lblToplamTutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamTutar.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblToplamTutar.Location = new System.Drawing.Point(413, 373);
            this.lblToplamTutar.Name = "lblToplamTutar";
            this.lblToplamTutar.Size = new System.Drawing.Size(185, 28);
            this.lblToplamTutar.TabIndex = 3;
            this.lblToplamTutar.Text = "ToplamTutar";
            // 
            // btnServisKaydet
            // 
            this.btnServisKaydet.BackColor = System.Drawing.Color.Transparent;
            this.btnServisKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServisKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnServisKaydet.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnServisKaydet.Location = new System.Drawing.Point(658, 367);
            this.btnServisKaydet.Name = "btnServisKaydet";
            this.btnServisKaydet.Size = new System.Drawing.Size(98, 43);
            this.btnServisKaydet.TabIndex = 4;
            this.btnServisKaydet.Text = "ServisKaydet";
            this.btnServisKaydet.UseVisualStyleBackColor = false;
            this.btnServisKaydet.Click += new System.EventHandler(this.btnServisKaydet_Click_1);
            // 
            // btnIptal
            // 
            this.btnIptal.BackColor = System.Drawing.Color.Transparent;
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIptal.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnIptal.Location = new System.Drawing.Point(822, 367);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(93, 43);
            this.btnIptal.TabIndex = 5;
            this.btnIptal.Text = "Iptal";
            this.btnIptal.UseVisualStyleBackColor = false;
//            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click_1);
            // 
            // Form_ServisDetay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BackgroundImage = global::Araç_bakım_ve_yedek_parça_stok_takip.Properties.Resources._1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1102, 719);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnServisKaydet);
            this.Controls.Add(this.lblToplamTutar);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.Name = "Form_ServisDetay";
            this.ShowIcon = false;
            this.Text = "Form_ServisDetay";
            this.Load += new System.EventHandler(this.Form_ServisDetay_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuServistekiParcalar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParcaAdet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblAracMarkaModel;
        private System.Windows.Forms.Label lblMusteriAdSoyad;
        private System.Windows.Forms.Button btnPlakaSorgula;
        private System.Windows.Forms.TextBox txtPlaka;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DateTimePicker dtpTahminiCikisTarihi;
        private System.Windows.Forms.ComboBox cmbServisDurumu;
        private System.Windows.Forms.TextBox txtYapilanIslemler;
        private System.Windows.Forms.TextBox txtAracSikayeti;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cmbStoktakiParcalar;
        private System.Windows.Forms.DataGridView dgvBuServistekiParcalar;
        private System.Windows.Forms.Button btnParcaEkle;
        private System.Windows.Forms.NumericUpDown nudParcaAdet;
        private System.Windows.Forms.Button btnSeciliParcayiCikar;
        private System.Windows.Forms.Label lblToplamTutar;
        private System.Windows.Forms.Button btnServisKaydet;
        private System.Windows.Forms.Button btnIptal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
    }
}