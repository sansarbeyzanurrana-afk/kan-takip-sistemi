using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    /// <summary>Giriş ekranı.</summary>
    public partial class Form10 : Form
    {
        public Form10()
        {
            InitializeComponent();
            Tema.Uygula(this);
            BackColor = Color.White;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Şifreyi göster / gizle
            txtsifre.UseSystemPasswordChar = !chkgöster.Checked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullanici.Text) || string.IsNullOrWhiteSpace(txtsifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Donor_kayit donorEklemeFormu = new Donor_kayit();
            donorEklemeFormu.Show();
            this.Hide();
        }
    }
}
