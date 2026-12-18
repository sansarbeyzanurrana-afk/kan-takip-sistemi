namespace WindowsFormsApp13
{
    partial class Form10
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
            this.pnlGorsel = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtKullanici = new System.Windows.Forms.TextBox();
            this.txtsifre = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.chkgöster = new System.Windows.Forms.CheckBox();
            this.lblAltBilgi = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // pnlGorsel
            //
            this.pnlGorsel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.pnlGorsel.BackgroundImage = global::WindowsFormsApp13.Properties.Resources.pngtree_a_captivating_image_depicting_red_blood_cells_surrounded_by_vessels_showcasing_image_16453834;
            this.pnlGorsel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlGorsel.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlGorsel.Location = new System.Drawing.Point(0, 0);
            this.pnlGorsel.Name = "pnlGorsel";
            this.pnlGorsel.Size = new System.Drawing.Size(420, 520);
            this.pnlGorsel.TabIndex = 0;
            //
            // lblBaslik
            //
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new System.Drawing.Point(470, 60);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(260, 45);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Tag = "baslik";
            this.lblBaslik.Text = "Kan Takip Sistemi";
            //
            // lblAltBaslik
            //
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Location = new System.Drawing.Point(473, 112);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(220, 20);
            this.lblAltBaslik.TabIndex = 2;
            this.lblAltBaslik.Tag = "soluk";
            this.lblAltBaslik.Text = "Devam etmek için giriş yapın";
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(473, 170);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Kullanıcı Adı";
            //
            // txtKullanici
            //
            this.txtKullanici.Location = new System.Drawing.Point(475, 195);
            this.txtKullanici.Name = "txtKullanici";
            this.txtKullanici.Size = new System.Drawing.Size(370, 22);
            this.txtKullanici.TabIndex = 0;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(473, 245);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Şifre";
            //
            // txtsifre
            //
            this.txtsifre.Location = new System.Drawing.Point(475, 270);
            this.txtsifre.Name = "txtsifre";
            this.txtsifre.Size = new System.Drawing.Size(370, 22);
            this.txtsifre.TabIndex = 1;
            this.txtsifre.UseSystemPasswordChar = true;
            //
            // chkgöster
            //
            this.chkgöster.AutoSize = true;
            this.chkgöster.Location = new System.Drawing.Point(475, 315);
            this.chkgöster.Name = "chkgöster";
            this.chkgöster.Size = new System.Drawing.Size(118, 23);
            this.chkgöster.TabIndex = 2;
            this.chkgöster.Text = "Şifreyi göster";
            this.chkgöster.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            //
            // button1
            //
            this.button1.Location = new System.Drawing.Point(475, 360);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(370, 46);
            this.button1.TabIndex = 3;
            this.button1.Text = "Giriş Yap";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // lblAltBilgi
            //
            this.lblAltBilgi.AutoSize = true;
            this.lblAltBilgi.Location = new System.Drawing.Point(473, 470);
            this.lblAltBilgi.Name = "lblAltBilgi";
            this.lblAltBilgi.Size = new System.Drawing.Size(330, 20);
            this.lblAltBilgi.TabIndex = 5;
            this.lblAltBilgi.Tag = "soluk";
            this.lblAltBilgi.Text = "Bingöl Üniversitesi · Bilgisayar Programcılığı";
            //
            // Form10
            //
            this.AcceptButton = this.button1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 520);
            this.Controls.Add(this.lblAltBilgi);
            this.Controls.Add(this.chkgöster);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtsifre);
            this.Controls.Add(this.txtKullanici);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblAltBaslik);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.pnlGorsel);
            this.Name = "Form10";
            this.Text = "Kan Takip Sistemi — Giriş";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlGorsel;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtKullanici;
        private System.Windows.Forms.TextBox txtsifre;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox chkgöster;
        private System.Windows.Forms.Label lblAltBilgi;
    }
}
