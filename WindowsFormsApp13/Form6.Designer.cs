namespace WindowsFormsApp13
{
    partial class Form6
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
            this.label4 = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbKan = new System.Windows.Forms.ComboBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.lblIpucu = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnlKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            //
            // pnlKart
            //
            this.pnlKart.Controls.Add(this.label4);
            this.pnlKart.Controls.Add(this.txtId);
            this.pnlKart.Controls.Add(this.label1);
            this.pnlKart.Controls.Add(this.txtAd);
            this.pnlKart.Controls.Add(this.label2);
            this.pnlKart.Controls.Add(this.txtSoyad);
            this.pnlKart.Controls.Add(this.label3);
            this.pnlKart.Controls.Add(this.cmbKan);
            this.pnlKart.Controls.Add(this.button2);
            this.pnlKart.Controls.Add(this.button3);
            this.pnlKart.Location = new System.Drawing.Point(30, 92);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(300, 450);
            this.pnlKart.TabIndex = 0;
            this.pnlKart.Tag = "kart";
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 20);
            this.label4.Name = "label4";
            this.label4.Text = "Kayıt No (Id)";
            //
            // txtId
            //
            this.txtId.Location = new System.Drawing.Point(22, 44);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(255, 22);
            this.txtId.TabIndex = 0;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 86);
            this.label1.Name = "label1";
            this.label1.Text = "Ad";
            //
            // txtAd
            //
            this.txtAd.Location = new System.Drawing.Point(22, 110);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(255, 22);
            this.txtAd.TabIndex = 1;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 152);
            this.label2.Name = "label2";
            this.label2.Text = "Soyad";
            //
            // txtSoyad
            //
            this.txtSoyad.Location = new System.Drawing.Point(22, 176);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(255, 22);
            this.txtSoyad.TabIndex = 2;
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
            this.cmbKan.Size = new System.Drawing.Size(255, 24);
            this.cmbKan.TabIndex = 3;
            //
            // button2
            //
            this.button2.Location = new System.Drawing.Point(22, 320);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(255, 44);
            this.button2.TabIndex = 4;
            this.button2.Text = "Güncelle";
            this.button2.Click += new System.EventHandler(this.button2_Click);
            //
            // button3
            //
            this.button3.Location = new System.Drawing.Point(22, 376);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(255, 44);
            this.button3.TabIndex = 5;
            this.button3.Tag = "ikincil";
            this.button3.Text = "Sil";
            this.button3.Click += new System.EventHandler(this.button3_Click);
            //
            // button1
            //
            this.button1.Location = new System.Drawing.Point(350, 92);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(180, 38);
            this.button1.TabIndex = 6;
            this.button1.Text = "Soyada Göre Ara";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // button4
            //
            this.button4.Location = new System.Drawing.Point(542, 92);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(160, 38);
            this.button4.TabIndex = 7;
            this.button4.Tag = "ikincil";
            this.button4.Text = "Tümünü Listele";
            this.button4.Click += new System.EventHandler(this.button4_Click);
            //
            // lblIpucu
            //
            this.lblIpucu.AutoSize = true;
            this.lblIpucu.Location = new System.Drawing.Point(348, 142);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Tag = "soluk";
            this.lblIpucu.Text = "Düzenlemek için tablodan bir satıra tıklayın.";
            //
            // dataGridView1
            //
            this.dataGridView1.Location = new System.Drawing.Point(350, 168);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(620, 374);
            this.dataGridView1.TabIndex = 8;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            //
            // Form6
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 570);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblIpucu);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pnlKart);
            this.Name = "Form6";
            this.Text = "Güncelleme ve Silme";
            this.Load += new System.EventHandler(this.Form6_Load);
            this.pnlKart.ResumeLayout(false);
            this.pnlKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlKart;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.ComboBox cmbKan;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblIpucu;
    }
}
