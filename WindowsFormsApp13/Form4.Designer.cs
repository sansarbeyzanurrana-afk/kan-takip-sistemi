namespace WindowsFormsApp13
{
    partial class Form4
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
            this.pnlKart = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTC = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.mtbTelefon = new System.Windows.Forms.MaskedTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbKanGrubu = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dtpDogumTarihi = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnlKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            //
            // pnlKart
            //
            this.pnlKart.Controls.Add(this.label1);
            this.pnlKart.Controls.Add(this.txtAd);
            this.pnlKart.Controls.Add(this.label2);
            this.pnlKart.Controls.Add(this.txtSoyad);
            this.pnlKart.Controls.Add(this.label3);
            this.pnlKart.Controls.Add(this.txtTC);
            this.pnlKart.Controls.Add(this.label4);
            this.pnlKart.Controls.Add(this.mtbTelefon);
            this.pnlKart.Controls.Add(this.label5);
            this.pnlKart.Controls.Add(this.txtAdres);
            this.pnlKart.Controls.Add(this.label6);
            this.pnlKart.Controls.Add(this.cmbKanGrubu);
            this.pnlKart.Controls.Add(this.label7);
            this.pnlKart.Controls.Add(this.dtpDogumTarihi);
            this.pnlKart.Controls.Add(this.button1);
            this.pnlKart.Location = new System.Drawing.Point(30, 92);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(940, 170);
            this.pnlKart.TabIndex = 0;
            this.pnlKart.Tag = "kart";
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 15);
            this.label1.Name = "label1";
            this.label1.Text = "Ad";
            //
            // txtAd
            //
            this.txtAd.Location = new System.Drawing.Point(22, 39);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(205, 22);
            this.txtAd.TabIndex = 0;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(248, 15);
            this.label2.Name = "label2";
            this.label2.Text = "Soyad";
            //
            // txtSoyad
            //
            this.txtSoyad.Location = new System.Drawing.Point(250, 39);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(205, 22);
            this.txtSoyad.TabIndex = 1;
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(476, 15);
            this.label3.Name = "label3";
            this.label3.Text = "TC Kimlik No";
            //
            // txtTC
            //
            this.txtTC.Location = new System.Drawing.Point(478, 39);
            this.txtTC.MaxLength = 11;
            this.txtTC.Name = "txtTC";
            this.txtTC.Size = new System.Drawing.Size(205, 22);
            this.txtTC.TabIndex = 2;
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(704, 15);
            this.label4.Name = "label4";
            this.label4.Text = "Telefon";
            //
            // mtbTelefon
            //
            this.mtbTelefon.Location = new System.Drawing.Point(706, 39);
            this.mtbTelefon.Mask = "(000) 000 00 00";
            this.mtbTelefon.Name = "mtbTelefon";
            this.mtbTelefon.Size = new System.Drawing.Size(210, 22);
            this.mtbTelefon.TabIndex = 3;
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 85);
            this.label5.Name = "label5";
            this.label5.Text = "Adres";
            //
            // txtAdres
            //
            this.txtAdres.Location = new System.Drawing.Point(22, 109);
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.Size = new System.Drawing.Size(205, 22);
            this.txtAdres.TabIndex = 4;
            //
            // label6
            //
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(248, 85);
            this.label6.Name = "label6";
            this.label6.Text = "Kan Grubu";
            //
            // cmbKanGrubu
            //
            this.cmbKanGrubu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKanGrubu.Location = new System.Drawing.Point(250, 109);
            this.cmbKanGrubu.Name = "cmbKanGrubu";
            this.cmbKanGrubu.Size = new System.Drawing.Size(205, 24);
            this.cmbKanGrubu.TabIndex = 5;
            //
            // label7
            //
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(476, 85);
            this.label7.Name = "label7";
            this.label7.Text = "Doğum Tarihi";
            //
            // dtpDogumTarihi
            //
            this.dtpDogumTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDogumTarihi.Location = new System.Drawing.Point(478, 109);
            this.dtpDogumTarihi.Name = "dtpDogumTarihi";
            this.dtpDogumTarihi.Size = new System.Drawing.Size(205, 22);
            this.dtpDogumTarihi.TabIndex = 6;
            //
            // button1
            //
            this.button1.Location = new System.Drawing.Point(706, 100);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(210, 42);
            this.button1.TabIndex = 7;
            this.button1.Text = "Hasta Ekle";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // button2
            //
            this.button2.Location = new System.Drawing.Point(30, 278);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(170, 40);
            this.button2.TabIndex = 8;
            this.button2.Text = "Hastaları Listele";
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            //
            // button3
            //
            this.button3.Location = new System.Drawing.Point(750, 278);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(220, 40);
            this.button3.TabIndex = 9;
            this.button3.Tag = "ikincil";
            this.button3.Text = "Kan Grubu Aramaya Geç  →";
            this.button3.Click += new System.EventHandler(this.button3_Click);
            //
            // dataGridView1
            //
            this.dataGridView1.Location = new System.Drawing.Point(30, 332);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(940, 290);
            this.dataGridView1.TabIndex = 10;
            //
            // Form4
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.pnlKart);
            this.Name = "Form4";
            this.Text = "Hastalar";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.pnlKart.ResumeLayout(false);
            this.pnlKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlKart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.MaskedTextBox mtbTelefon;
        private System.Windows.Forms.ComboBox cmbKanGrubu;
        private System.Windows.Forms.DateTimePicker dtpDogumTarihi;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtTC;
        private System.Windows.Forms.Button button3;
    }
}
