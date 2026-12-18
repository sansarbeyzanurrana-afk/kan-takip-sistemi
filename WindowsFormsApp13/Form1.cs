using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    /// <summary>Yeni donör (kan bağışçısı) kayıt ekranı.</summary>
    public partial class Donor_kayit : Form
    {
        string connectionString = Veritabani.BaglantiCumlesi;

        public Donor_kayit()
        {
            InitializeComponent();
            Tema.Uygula(this, "Donör Kayıt", "Yeni bir kan bağışçısını sisteme ekleyin");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lstKan.Items.Clear();
            lstKan.Items.AddRange(Tema.KanGruplari);

            lstSehir.Items.Clear();
            lstSehir.Items.AddRange(Tema.Iller);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text)
                || lstKan.SelectedItem == null || lstSehir.SelectedItem == null)
            {
                MessageBox.Show("Lütfen ad, soyad, kan grubu ve şehir alanlarını doldurun.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                try
                {
                    string sorgu = "INSERT INTO donor (Ad, Soyad, KanGrubu, Telefon, Sehir) VALUES (@Ad, @Soyad, @KanGrubu, @Telefon, @Sehir)";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                    komut.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                    komut.Parameters.AddWithValue("@KanGrubu", lstKan.SelectedItem.ToString());
                    komut.Parameters.AddWithValue("@Telefon", mtbTelefon.Text);
                    komut.Parameters.AddWithValue("@Sehir", lstSehir.SelectedItem.ToString());

                    baglanti.Open();
                    komut.ExecuteNonQuery();

                    MessageBox.Show("Kayıt başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtAd.Clear();
                    txtSoyad.Clear();
                    mtbTelefon.Clear();
                    lstKan.SelectedIndex = -1;
                    lstSehir.SelectedIndex = -1;
                    txtAd.Focus();
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 bagisciBilgileri = new Form2();
            bagisciBilgileri.Show();
            this.Hide();
        }
    }
}
