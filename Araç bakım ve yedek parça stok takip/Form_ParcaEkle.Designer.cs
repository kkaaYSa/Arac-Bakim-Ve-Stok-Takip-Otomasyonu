namespace Araç_bakım_ve_yedek_parça_stok_takip
{
    partial class Form_ParcaEkle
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
            this.txtParcaKodu = new System.Windows.Forms.TextBox();
            this.txtParcaAdi = new System.Windows.Forms.TextBox();
            this.txtBirimFiyat = new System.Windows.Forms.TextBox();
            this.nudStokAdedi = new System.Windows.Forms.NumericUpDown();
            this.nudMinStokSeviyesi = new System.Windows.Forms.NumericUpDown();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.txtParcaID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudStokAdedi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinStokSeviyesi)).BeginInit();
            this.SuspendLayout();
            // 
            // txtParcaKodu
            // 
            this.txtParcaKodu.Location = new System.Drawing.Point(365, 81);
            this.txtParcaKodu.Name = "txtParcaKodu";
            this.txtParcaKodu.Size = new System.Drawing.Size(179, 20);
            this.txtParcaKodu.TabIndex = 0;
            // 
            // txtParcaAdi
            // 
            this.txtParcaAdi.Location = new System.Drawing.Point(365, 123);
            this.txtParcaAdi.Name = "txtParcaAdi";
            this.txtParcaAdi.Size = new System.Drawing.Size(179, 20);
            this.txtParcaAdi.TabIndex = 0;
            // 
            // txtBirimFiyat
            // 
            this.txtBirimFiyat.Location = new System.Drawing.Point(365, 166);
            this.txtBirimFiyat.Name = "txtBirimFiyat";
            this.txtBirimFiyat.Size = new System.Drawing.Size(179, 20);
            this.txtBirimFiyat.TabIndex = 0;
            // 
            // nudStokAdedi
            // 
            this.nudStokAdedi.Location = new System.Drawing.Point(363, 240);
            this.nudStokAdedi.Name = "nudStokAdedi";
            this.nudStokAdedi.Size = new System.Drawing.Size(181, 20);
            this.nudStokAdedi.TabIndex = 1;
            // 
            // nudMinStokSeviyesi
            // 
            this.nudMinStokSeviyesi.Location = new System.Drawing.Point(363, 278);
            this.nudMinStokSeviyesi.Name = "nudMinStokSeviyesi";
            this.nudMinStokSeviyesi.Size = new System.Drawing.Size(181, 20);
            this.nudMinStokSeviyesi.TabIndex = 1;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.Black;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnKaydet.Location = new System.Drawing.Point(248, 341);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(127, 41);
            this.btnKaydet.TabIndex = 2;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.BackColor = System.Drawing.Color.Black;
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnIptal.Location = new System.Drawing.Point(417, 341);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(127, 41);
            this.btnIptal.TabIndex = 2;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = false;
//            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            // 
            // txtParcaID
            // 
            this.txtParcaID.Location = new System.Drawing.Point(365, 34);
            this.txtParcaID.Name = "txtParcaID";
            this.txtParcaID.Size = new System.Drawing.Size(179, 20);
            this.txtParcaID.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(245, 41);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "PARÇA ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(245, 88);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "PARÇA KODU";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label3.Location = new System.Drawing.Point(245, 130);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "PARÇA ADI";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label4.Location = new System.Drawing.Point(245, 173);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "PARÇA BRİM FİYATI";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label5.Location = new System.Drawing.Point(245, 247);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "STOK ADEDİ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label6.Location = new System.Drawing.Point(245, 285);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "MİN STOK ADEDİ";
            // 
            // Form_ParcaEkle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Araç_bakım_ve_yedek_parça_stok_takip.Properties.Resources._1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.nudMinStokSeviyesi);
            this.Controls.Add(this.nudStokAdedi);
            this.Controls.Add(this.txtParcaID);
            this.Controls.Add(this.txtBirimFiyat);
            this.Controls.Add(this.txtParcaAdi);
            this.Controls.Add(this.txtParcaKodu);
            this.DoubleBuffered = true;
            this.Name = "Form_ParcaEkle";
            this.ShowIcon = false;
            this.Text = "Form_ParcaEkle";
//            this.Load += new System.EventHandler(this.Form_ParcaEkle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudStokAdedi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinStokSeviyesi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtParcaKodu;
        private System.Windows.Forms.TextBox txtParcaAdi;
        private System.Windows.Forms.TextBox txtBirimFiyat;
        private System.Windows.Forms.NumericUpDown nudStokAdedi;
        private System.Windows.Forms.NumericUpDown nudMinStokSeviyesi;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnIptal;
        private System.Windows.Forms.TextBox txtParcaID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}