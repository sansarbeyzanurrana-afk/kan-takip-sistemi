using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    /// <summary>Hasta ekleme ve listeleme ekranı.</summary>
    public partial class Form4 : Form
    {
        string connectionString = Veritabani.BaglantiCumlesi;

        public Form4()
        {
            InitializeComponent();
            Tema.Uygula(this, "Hastalar", "Kan ihtiyacı olan hastaları kaydedin ve listeleyin");
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            cmbKanGrubu.Items.Clear();
            cmbKanGrubu.Items.AddRange(Tema.KanGruplari);
            dtpDogumTarihi.MaxDate = DateTime.Today;

            Listele(hataGoster: false);
        }

        // Hasta Ekle
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text)
                || cmbKanGrubu.SelectedItem == null)
            {
                MessageBox.Show("Lütfen ad, soyad ve kan grubu alanlarını doldurun.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtTC.Text.Length != 11 || !txtTC.Text.All(char.IsDigit))
            {
                MessageBox.Show("TC Kimlik No 11 haneli ve yalnızca rakamlardan oluşmalıdır.", "Geçersiz TC",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand komut = new SqlCommand(
                        "INSERT INTO Hastalar (Ad,Soyad,TC,Telefon,DogumTarihi,KanGrubu,Adres) VALUES (@Ad,@Soyad,@TC,@Telefon,@DogumTarihi,@KanGrubu,@Adres)",
                        baglanti);

                    komut.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                    komut.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                    komut.Parameters.AddWithValue("@TC", txtTC.Text);
                    komut.Parameters.AddWithValue("@Telefon", mtbTelefon.Text);
                    komut.Parameters.AddWithValue("@DogumTarihi", dtpDogumTarihi.Value.Date);
                    komut.Parameters.AddWithValue("@KanGrubu", cmbKanGrubu.Text);
                    komut.Parameters.AddWithValue("@Adres", txtAdres.Text.Trim());

                    baglanti.Open();
                    komut.ExecuteNonQuery();

                    MessageBox.Show("Hasta başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtAd.Clear();
                    txtSoyad.Clear();
                    txtTC.Clear();
                    mtbTelefon.Clear();
                    txtAdres.Clear();
                    cmbKanGrubu.SelectedIndex = -1;

                    Listele(hataGoster: false);
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Listele
        private void button2_Click_1(object sender, EventArgs e)
        {
            Listele(hataGoster: true);
        }

        private void Listele(bool hataGoster)
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Hastalar", baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception hata)
                {
                    if (hataGoster)
                        MessageBox.Show("Hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form7 yeniform = new Form7();
            yeniform.Show();
            this.Hide();
        }
    }
}
