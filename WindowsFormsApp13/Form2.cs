using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    /// <summary>Bağışçı ekleme ve listeleme ekranı.</summary>
    public partial class Form2 : Form
    {
        string connectionString = Veritabani.BaglantiCumlesi;

        public Form2()
        {
            InitializeComponent();
            Tema.Uygula(this, "Bağışçılar", "Bağışçı ekleyin ve kayıtlı bağışçıları görüntüleyin");
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            listBoxSehir.Items.Clear();
            listBoxSehir.Items.AddRange(Tema.Iller);

            cmbKan.Items.Clear();
            cmbKan.Items.AddRange(Tema.KanGruplari);

            Listele(mesajGoster: false);
        }

        // Bağışçı Ekle
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text)
                || cmbKan.SelectedItem == null || listBoxSehir.SelectedItem == null)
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
                    komut.Parameters.AddWithValue("@KanGrubu", cmbKan.Text);
                    komut.Parameters.AddWithValue("@Telefon", mtbTelefon.Text);
                    komut.Parameters.AddWithValue("@Sehir", listBoxSehir.SelectedItem.ToString());

                    baglanti.Open();
                    komut.ExecuteNonQuery();

                    MessageBox.Show("Kayıt başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtAd.Clear();
                    txtSoyad.Clear();
                    mtbTelefon.Clear();
                    cmbKan.SelectedIndex = -1;
                    listBoxSehir.SelectedIndex = -1;

                    Listele(mesajGoster: false);
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Listele
        private void button1_Click_1(object sender, EventArgs e)
        {
            Listele(mesajGoster: true);
        }

        private void Listele(bool mesajGoster)
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM donor", baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (mesajGoster)
                        MessageBox.Show(dt.Rows.Count + " kayıt listelendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    if (mesajGoster)
                        MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 saglikFormu = new Form4();
            saglikFormu.Show();
            this.Hide();
        }
    }
}
