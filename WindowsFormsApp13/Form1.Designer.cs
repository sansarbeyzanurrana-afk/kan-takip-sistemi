namespace WindowsFormsApp13
{
    partial class Donor_kayit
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
            this.label2 = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lstKan = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.mtbTelefon = new System.Windows.Forms.MaskedTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.lstSehir = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.pbGorsel = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            this.pnlKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGorsel)).BeginInit();
            this.SuspendLayout();
            //
            // pnlKart
            //
            this.pnlKart.Controls.Add(this.label2);
            this.pnlKart.Controls.Add(this.txtAd);
            this.pnlKart.Controls.Add(this.label6);
            this.pnlKart.Controls.Add(this.txtSoyad);
            this.pnlKart.Controls.Add(this.label5);
            this.pnlKart.Controls.Add(this.lstKan);
            this.pnlKart.Controls.Add(this.label4);
            this.pnlKart.Controls.Add(this.mtbTelefon);
            this.pnlKart.Controls.Add(this.label7);
            this.pnlKart.Controls.Add(this.lstSehir);
            this.pnlKart.Controls.Add(this.button1);
            this.pnlKart.Location = new System.Drawing.Point(30, 92);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(420, 430);
            this.pnlKart.TabIndex = 0;
            this.pnlKart.Tag = "kart";
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 20);
            this.label2.Text = "Ad";
            //
            // txtAd
            //
            this.txtAd.Location = new System.Drawing.Point(27, 46);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(365, 22);
            this.txtAd.TabIndex = 0;
            //
            // label6
            //
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(25, 86);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 20);
            this.label6.Text = "Soyad";
            //
            // txtSoyad
            //
            this.txtSoyad.Location = new System.Drawing.Point(27, 110);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(365, 22);
            this.txtSoyad.TabIndex = 1;
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(25, 150);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 20);
            this.label5.Text = "Kan Grubu";
            //
            // lstKan
            //
            this.lstKan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lstKan.Location = new System.Drawing.Point(27, 174);
            this.lstKan.Name = "lstKan";
            this.lstKan.Size = new System.Drawing.Size(170, 24);
            this.lstKan.TabIndex = 2;
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(220, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 20);
            this.label4.Text = "Telefon";
            //
            // mtbTelefon
            //
            this.mtbTelefon.Location = new System.Drawing.Point(222, 174);
            this.mtbTelefon.Mask = "(000) 000 00 00";
            this.mtbTelefon.Name = "mtbTelefon";
            this.mtbTelefon.Size = new System.Drawing.Size(170, 22);
            this.mtbTelefon.TabIndex = 3;
            //
            // label7
            //
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(25, 214);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(42, 20);
            this.label7.Text = "Şehir";
            //
            // lstSehir
            //
            this.lstSehir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lstSehir.Location = new System.Drawing.Point(27, 238);
            this.lstSehir.MaxDropDownItems = 12;
            this.lstSehir.Name = "lstSehir";
            this.lstSehir.Size = new System.Drawing.Size(365, 24);
            this.lstSehir.TabIndex = 4;
            //
            // button1
            //
            this.button1.Location = new System.Drawing.Point(27, 350);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(365, 46);
            this.button1.TabIndex = 5;
            this.button1.Text = "Donörü Kaydet";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // pbGorsel
            //
            this.pbGorsel.BackColor = System.Drawing.Color.White;
            this.pbGorsel.Image = global::WindowsFormsApp13.Properties.Resources.istockphoto_1078217402_612x612;
            this.pbGorsel.Location = new System.Drawing.Point(480, 92);
            this.pbGorsel.Name = "pbGorsel";
            this.pbGorsel.Size = new System.Drawing.Size(390, 366);
            this.pbGorsel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbGorsel.TabStop = false;
            //
            // button2
            //
            this.button2.Location = new System.Drawing.Point(480, 476);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(390, 46);
            this.button2.TabIndex = 6;
            this.button2.Tag = "ikincil";
            this.button2.Text = "Bağışçı Listesine Geç  →";
            this.button2.Click += new System.EventHandler(this.button2_Click);
            //
            // Donor_kayit
            //
            this.AcceptButton = this.button1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.pbGorsel);
            this.Controls.Add(this.pnlKart);
            this.Name = "Donor_kayit";
            this.Text = "Donör Kayıt";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlKart.ResumeLayout(false);
            this.pnlKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGorsel)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlKart;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox lstKan;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MaskedTextBox mtbTelefon;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox lstSehir;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pbGorsel;
        private System.Windows.Forms.Button button2;
    }
}
