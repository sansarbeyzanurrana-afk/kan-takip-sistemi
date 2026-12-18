using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    /// <summary>Kayıt güncelleme ve silme ekranı.</summary>
    public partial class Form6 : Form
    {
        string connectionString = Veritabani.BaglantiCumlesi;

        public Form6()
        {
            InitializeComponent();
            Tema.Uygula(this, "Güncelle ve Sil", "Listeden bir kayıt seçin, düzenleyin veya silin");
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            cmbKan.Items.Clear();
            cmbKan.Items.AddRange(Tema.KanGruplari);
            Listele();
        }

        /// <summary>Tüm kayıtları soyada göre sıralı listeler.</summary>
        public void Listele()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Kisiler ORDER BY Soyad ASC", baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıtlar listelenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tablodan satır seçilince alanları doldur
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.CurrentRow == null) return;

            DataGridViewRow satir = dataGridView1.CurrentRow;
            txtId.Text = Deger(satir, "Id");
            txtAd.Text = Deger(satir, "Ad");
            txtSoyad.Text = Deger(satir, "Soyad");

            string kan = Deger(satir, "KanGrubu");
            cmbKan.SelectedIndex = cmbKan.Items.IndexOf(kan);
        }

        private string Deger(DataGridViewRow satir, string sutun)
        {
            if (!dataGridView1.Columns.Contains(sutun)) return "";
            object v = satir.Cells[sutun].Value;
            return v == null || v == DBNull.Value ? "" : v.ToString();
        }

        // Soyada göre ara
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Aramak için Soyad alanını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Kisiler WHERE Soyad = @soyad", baglanti);
                    da.SelectCommand.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Veritabanı hatası oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmedik bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tümünü listele
        private void button4_Click(object sender, EventArgs e)
        {
            Listele();
        }

        // Güncelle
        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen tablodan bir kayıt seçin ya da geçerli bir Id girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    // Kan grubu seçildiyse o da güncellenir
                    string sorgu = cmbKan.SelectedItem != null
                        ? "UPDATE Kisiler SET Ad=@Ad, Soyad=@Soyad, KanGrubu=@KanGrubu WHERE Id=@Id"
                        : "UPDATE Kisiler SET Ad=@Ad, Soyad=@Soyad WHERE Id=@Id";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                    komut.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                    komut.Parameters.AddWithValue("@Id", id);
                    if (cmbKan.SelectedItem != null)
                        komut.Parameters.AddWithValue("@KanGrubu", cmbKan.Text);

                    baglanti.Open();
                    int etkilenen = komut.ExecuteNonQuery();

                    MessageBox.Show(etkilenen > 0 ? "Kayıt güncellendi." : "Bu Id ile kayıt bulunamadı.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sil
        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Lütfen tablodan bir kayıt seçin ya da geçerli bir Id girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cevap = MessageBox.Show(id + " numaralı kaydı silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    SqlCommand komut = new SqlCommand("DELETE FROM Kisiler WHERE Id=@Id", baglanti);
                    komut.Parameters.AddWithValue("@Id", id);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Kayıt silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtId.Clear();
                txtAd.Clear();
                txtSoyad.Clear();
                cmbKan.SelectedIndex = -1;
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
