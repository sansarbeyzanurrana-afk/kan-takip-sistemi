namespace WindowsFormsApp13
{
    partial class Form2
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
            this.label4 = new System.Windows.Forms.Label();
            this.mtbTelefon = new System.Windows.Forms.MaskedTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbKan = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.listBoxSehir = new System.Windows.Forms.ComboBox();
            this.kaydet = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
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
            this.pnlKart.Controls.Add(this.label4);
            this.pnlKart.Controls.Add(this.mtbTelefon);
            this.pnlKart.Controls.Add(this.label3);
            this.pnlKart.Controls.Add(this.cmbKan);
            this.pnlKart.Controls.Add(this.label5);
            this.pnlKart.Controls.Add(this.listBoxSehir);
            this.pnlKart.Controls.Add(this.kaydet);
            this.pnlKart.Location = new System.Drawing.Point(30, 92);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(320, 500);
            this.pnlKart.TabIndex = 0;
            this.pnlKart.Tag = "kart";
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Text = "Ad";
            //
            // txtAd
            //
            this.txtAd.Location = new System.Drawing.Point(22, 44);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(275, 22);
            this.txtAd.TabIndex = 0;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 86);
            this.label2.Name = "label2";
            this.label2.Text = "Soyad";
            //
            // txtSoyad
            //
            this.txtSoyad.Location = new System.Drawing.Point(22, 110);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(275, 22);
            this.txtSoyad.TabIndex = 1;
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 152);
            this.label4.Name = "label4";
            this.label4.Text = "Telefon";
            //
            // mtbTelefon
            //
            this.mtbTelefon.Location = new System.Drawing.Point(22, 176);
            this.mtbTelefon.Mask = "(000) 000 00 00";
            this.mtbTelefon.Name = "mtbTelefon";
            this.mtbTelefon.Size = new System.Drawing.Size(275, 22);
            this.mtbTelefon.TabIndex = 2;
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 218);
            this.label3.Name = "label3";
            this.label3.Text = "Kan Grubu";
            //
            // cmbKan
            //
            this.cmbKan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKan.Location = new System.Drawing.Point(22, 242);
            this.cmbKan.Name = "cmbKan";
            this.cmbKan.Size = new System.Drawing.Size(275, 24);
            this.cmbKan.TabIndex = 3;
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 284);
            this.label5.Name = "label5";
            this.label5.Text = "Şehir";
            //
            // listBoxSehir
            //
            this.listBoxSehir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.listBoxSehir.Location = new System.Drawing.Point(22, 308);
            this.listBoxSehir.MaxDropDownItems = 12;
            this.listBoxSehir.Name = "listBoxSehir";
            this.listBoxSehir.Size = new System.Drawing.Size(275, 24);
            this.listBoxSehir.TabIndex = 4;
            //
            // kaydet
            //
            this.kaydet.Location = new System.Drawing.Point(22, 420);
            this.kaydet.Name = "kaydet";
            this.kaydet.Size = new System.Drawing.Size(275, 46);
            this.kaydet.TabIndex = 5;
            this.kaydet.Text = "Bağışçı Ekle";
            this.kaydet.Click += new System.EventHandler(this.button1_Click);
            //
            // button1
            //
            this.button1.Location = new System.Drawing.Point(370, 92);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(170, 40);
            this.button1.TabIndex = 6;
            this.button1.Text = "Bağışçıları Listele";
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            //
            // button2
            //
            this.button2.Location = new System.Drawing.Point(780, 92);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(190, 40);
            this.button2.TabIndex = 7;
            this.button2.Tag = "ikincil";
            this.button2.Text = "Hastalara Geç  →";
            this.button2.Click += new System.EventHandler(this.button2_Click);
            //
            // dataGridView1
            //
            this.dataGridView1.Location = new System.Drawing.Point(370, 145);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(600, 447);
            this.dataGridView1.TabIndex = 8;
            //
            // Form2
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pnlKart);
            this.Name = "Form2";
            this.Text = "Bağışçılar";
            this.Load += new System.EventHandler(this.Form2_Load);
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
        private System.Windows.Forms.Button kaydet;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.ComboBox cmbKan;
        private System.Windows.Forms.MaskedTextBox mtbTelefon;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox listBoxSehir;
        private System.Windows.Forms.Button button2;
    }
}
