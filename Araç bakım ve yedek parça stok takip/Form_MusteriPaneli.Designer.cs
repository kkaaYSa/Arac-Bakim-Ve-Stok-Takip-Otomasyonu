namespace Araç_bakım_ve_yedek_parça_stok_takip
{
    partial class Form_MusteriPaneli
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblMusteriBilgi = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.cmbAraclarim = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblYapilanIslem = new System.Windows.Forms.Label();
            this.lblAracSikayeti = new System.Windows.Forms.Label();
            this.lblAracDurumu = new System.Windows.Forms.Label();
            this.lblAracDurumuBaslik = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvKullanilanParcalar = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanilanParcalar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMusteriBilgi
            // 
            this.lblMusteriBilgi.AutoSize = true;
            this.lblMusteriBilgi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMusteriBilgi.Location = new System.Drawing.Point(422, 78);
            this.lblMusteriBilgi.Name = "lblMusteriBilgi";
            this.lblMusteriBilgi.Size = new System.Drawing.Size(0, 24);
            this.lblMusteriBilgi.TabIndex = 0;
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label.Location = new System.Drawing.Point(422, 112);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(0, 24);
            this.label.TabIndex = 0;
            // 
            // cmbAraclarim
            // 
            this.cmbAraclarim.FormattingEnabled = true;
            this.cmbAraclarim.Location = new System.Drawing.Point(426, 160);
            this.cmbAraclarim.Name = "cmbAraclarim";
            this.cmbAraclarim.Size = new System.Drawing.Size(114, 21);
            this.cmbAraclarim.TabIndex = 1;
            this.cmbAraclarim.SelectedIndexChanged += new System.EventHandler(this.cmbAraclarim_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.lblYapilanIslem);
            this.groupBox1.Controls.Add(this.lblAracSikayeti);
            this.groupBox1.Controls.Add(this.lblAracDurumu);
            this.groupBox1.Controls.Add(this.lblAracDurumuBaslik);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox1.Location = new System.Drawing.Point(34, 36);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(301, 236);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // lblYapilanIslem
            // 
            this.lblYapilanIslem.AutoSize = true;
            this.lblYapilanIslem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYapilanIslem.Location = new System.Drawing.Point(21, 145);
            this.lblYapilanIslem.Name = "lblYapilanIslem";
            this.lblYapilanIslem.Size = new System.Drawing.Size(0, 20);
            this.lblYapilanIslem.TabIndex = 0;
            // 
            // lblAracSikayeti
            // 
            this.lblAracSikayeti.AutoSize = true;
            this.lblAracSikayeti.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAracSikayeti.Location = new System.Drawing.Point(21, 113);
            this.lblAracSikayeti.Name = "lblAracSikayeti";
            this.lblAracSikayeti.Size = new System.Drawing.Size(0, 20);
            this.lblAracSikayeti.TabIndex = 0;
            // 
            // lblAracDurumu
            // 
            this.lblAracDurumu.AutoSize = true;
            this.lblAracDurumu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAracDurumu.Location = new System.Drawing.Point(21, 79);
            this.lblAracDurumu.Name = "lblAracDurumu";
            this.lblAracDurumu.Size = new System.Drawing.Size(0, 20);
            this.lblAracDurumu.TabIndex = 0;
            // 
            // lblAracDurumuBaslik
            // 
            this.lblAracDurumuBaslik.AutoSize = true;
            this.lblAracDurumuBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAracDurumuBaslik.Location = new System.Drawing.Point(21, 31);
            this.lblAracDurumuBaslik.Name = "lblAracDurumuBaslik";
            this.lblAracDurumuBaslik.Size = new System.Drawing.Size(200, 20);
            this.lblAracDurumuBaslik.TabIndex = 0;
            this.lblAracDurumuBaslik.Text = "ARAÇ DURUM BİLGİSİ";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.dgvKullanilanParcalar);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox2.Location = new System.Drawing.Point(34, 278);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(301, 235);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // dgvKullanilanParcalar
            // 
            this.dgvKullanilanParcalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvKullanilanParcalar.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvKullanilanParcalar.Location = new System.Drawing.Point(20, 31);
            this.dgvKullanilanParcalar.Name = "dgvKullanilanParcalar";
            this.dgvKullanilanParcalar.Size = new System.Drawing.Size(242, 163);
            this.dgvKullanilanParcalar.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(414, 397);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(111, 41);
            this.button1.TabIndex = 4;
            this.button1.Text = "Çıkış yap";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button2_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button2.Location = new System.Drawing.Point(414, 309);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(111, 41);
            this.button2.TabIndex = 5;
            this.button2.Text = "Arac Ekle";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form_MusteriPaneli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Araç_bakım_ve_yedek_parça_stok_takip.Properties.Resources.araba;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(871, 557);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cmbAraclarim);
            this.Controls.Add(this.label);
            this.Controls.Add(this.lblMusteriBilgi);
            this.DoubleBuffered = true;
            this.Name = "Form_MusteriPaneli";
            this.ShowIcon = false;
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form_MusteriPaneli_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanilanParcalar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMusteriBilgi;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.ComboBox cmbAraclarim;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblYapilanIslem;
        private System.Windows.Forms.Label lblAracSikayeti;
        private System.Windows.Forms.Label lblAracDurumu;
        private System.Windows.Forms.Label lblAracDurumuBaslik;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvKullanilanParcalar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}