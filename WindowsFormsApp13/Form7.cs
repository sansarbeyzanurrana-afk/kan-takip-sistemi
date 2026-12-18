using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    /// <summary>Kan grubuna göre arama ekranı.</summary>
    public partial class Form7 : Form
    {
        string connectionString = Veritabani.BaglantiCumlesi;

        public Form7()
        {
            InitializeComponent();
            Tema.Uygula(this, "Kan Grubuna Göre Arama", "Kayıtları kan grubuna göre filtreleyin");
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            cmbKanGrubu.Items.Clear();
            cmbKanGrubu.Items.AddRange(Tema.KanGruplari);
        }

        // Tümünü Listele
        private void button1_Click(object sender, EventArgs e)
        {
            Getir("SELECT * FROM Kisiler", null);
        }

        // Ara
        private void button2_Click(object sender, EventArgs e)
        {
            if (cmbKanGrubu.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir kan grubu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Getir("SELECT * FROM Kisiler WHERE KanGrubu=@KanGrubu", cmbKanGrubu.Text);
        }

        private void Getir(string sorgu, string kanGrubu)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    if (kanGrubu != null)
                        da.SelectCommand.Parameters.AddWithValue("@KanGrubu", kanGrubu);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    lblSonuc.Text = kanGrubu == null
                        ? dt.Rows.Count + " kayıt listelendi."
                        : kanGrubu + " kan grubunda " + dt.Rows.Count + " kayıt bulundu.";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Veritabanına bağlanırken bir hata oluştu: " + ex.Message, "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmedik bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form6 yeniform = new Form6();
            yeniform.Show();
            this.Hide();
        }
    }
}
