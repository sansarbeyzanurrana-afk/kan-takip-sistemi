using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    /// <summary>
    /// Uygulamadaki tüm formlara ortak, modern bir görünüm uygular.
    /// Renkler ve yazı tipleri tek bir yerden yönetilir.
    /// </summary>
    public static class Tema
    {
        // Renk paleti
        public static readonly Color Ana = Color.FromArgb(198, 40, 40);        // Kan kırmızısı
        public static readonly Color AnaKoyu = Color.FromArgb(142, 27, 27);
        public static readonly Color AnaAcik = Color.FromArgb(255, 235, 238);
        public static readonly Color Zemin = Color.FromArgb(246, 244, 245);
        public static readonly Color Kart = Color.White;
        public static readonly Color Yazi = Color.FromArgb(38, 38, 38);
        public static readonly Color YaziSoluk = Color.FromArgb(110, 110, 110);
        public static readonly Color Cizgi = Color.FromArgb(225, 220, 222);

        public static readonly Font Govde = new Font("Segoe UI", 10F);
        public static readonly Font Etiket = new Font("Segoe UI Semibold", 10F);
        public static readonly Font Giris = new Font("Segoe UI", 11F);
        public static readonly Font Dugme = new Font("Segoe UI Semibold", 10F);

        public const int BaslikYuksekligi = 72;

        /// <summary>
        /// Formu temaya göre biçimlendirir. baslik verilirse üstte kırmızı bir başlık şeridi eklenir.
        /// </summary>
        public static void Uygula(Form form, string baslik = null, string altBaslik = null)
        {
            form.BackgroundImage = null;
            form.BackColor = Zemin;
            form.Font = Govde;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;

            foreach (Control c in form.Controls)
                Bicimlendir(c);

            if (baslik != null)
            {
                form.Text = "Kan Takip Sistemi — " + baslik;
                form.Controls.Add(BaslikSeridi(baslik, altBaslik));
            }

            // Zincirdeki önceki formlar gizlendiği için, görünür form kalmayınca uygulamayı kapat.
            form.FormClosed += (s, e) =>
            {
                if (!Application.OpenForms.Cast<Form>().Any(f => f.Visible))
                    Application.Exit();
            };
        }

        private static Panel BaslikSeridi(string baslik, string altBaslik)
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = BaslikYuksekligi, BackColor = Ana };

            var ikon = new Label
            {
                Text = "🩸",
                Font = new Font("Segoe UI Emoji", 22F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(22, 14),
                BackColor = Color.Transparent
            };
            var lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI Semibold", 16F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(72, 10),
                BackColor = Color.Transparent
            };
            var lblAlt = new Label
            {
                Text = altBaslik ?? "",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(255, 205, 210),
                AutoSize = true,
                Location = new Point(74, 42),
                BackColor = Color.Transparent
            };
            panel.Controls.Add(ikon);
            panel.Controls.Add(lblBaslik);
            panel.Controls.Add(lblAlt);
            return panel;
        }

        /// <summary>Kontrolü ve içindeki alt kontrolleri türüne göre biçimlendirir.</summary>
        public static void Bicimlendir(Control c)
        {
            string etiket = c.Tag as string;

            if (c is Button)
            {
                DugmeBicimle((Button)c, etiket);
            }
            else if (c is DataGridView)
            {
                TabloBicimle((DataGridView)c);
            }
            else if (c is TextBoxBase)
            {
                var t = (TextBoxBase)c;
                t.BorderStyle = BorderStyle.FixedSingle;
                t.Font = Giris;
                t.BackColor = Color.White;
                t.ForeColor = Yazi;
            }
            else if (c is ComboBox)
            {
                var cb = (ComboBox)c;
                cb.Font = Giris;
                cb.FlatStyle = FlatStyle.Flat;
                cb.BackColor = Color.White;
            }
            else if (c is DateTimePicker)
            {
                c.Font = Giris;
            }
            else if (c is CheckBox)
            {
                c.Font = Govde;
                c.ForeColor = YaziSoluk;
                c.BackColor = Color.Transparent;
                c.Cursor = Cursors.Hand;
            }
            else if (c is Label)
            {
                var l = (Label)c;
                if (etiket == "baslik") { l.Font = new Font("Segoe UI Semibold", 20F); l.ForeColor = Ana; }
                else if (etiket == "soluk") { l.Font = new Font("Segoe UI", 9.5F); l.ForeColor = YaziSoluk; }
                else { l.Font = Etiket; l.ForeColor = Yazi; }
                l.BackColor = Color.Transparent;
            }
            else if (c is Panel && etiket == "kart")
            {
                var p = (Panel)c;
                p.BackColor = Kart;
                p.Paint += (s, e) =>
                {
                    using (var kalem = new Pen(Cizgi))
                        e.Graphics.DrawRectangle(kalem, 0, 0, p.Width - 1, p.Height - 1);
                };
            }

            foreach (Control alt in c.Controls)
                Bicimlendir(alt);
        }

        private static void DugmeBicimle(Button b, string tur)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.Font = Dugme;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;

            if (tur == "ikincil")
            {
                // Çerçeveli, beyaz zeminli gezinme düğmesi
                b.BackColor = Color.White;
                b.ForeColor = Ana;
                b.FlatAppearance.BorderColor = Ana;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.MouseOverBackColor = AnaAcik;
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 205, 210);
            }
            else
            {
                b.BackColor = Ana;
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = AnaKoyu;
                b.FlatAppearance.MouseDownBackColor = AnaKoyu;
            }
        }

        public static void TabloBicimle(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Cizgi;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Ana;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Ana;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            dgv.RowTemplate.Height = 32;
            dgv.DefaultCellStyle.Font = Govde;
            dgv.DefaultCellStyle.ForeColor = Yazi;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 205, 210);
            dgv.DefaultCellStyle.SelectionForeColor = Yazi;
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 247, 248);
        }

        /// <summary>Türkiye'nin 81 ili.</summary>
        public static readonly string[] Iller =
        {
            "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Aksaray", "Amasya", "Ankara", "Antalya", "Ardahan", "Artvin",
            "Aydın", "Balıkesir", "Bartın", "Batman", "Bayburt", "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur",
            "Bursa", "Çanakkale", "Çankırı", "Çorum", "Denizli", "Diyarbakır", "Düzce", "Edirne", "Elazığ", "Erzincan",
            "Erzurum", "Eskişehir", "Gaziantep", "Giresun", "Gümüşhane", "Hakkari", "Hatay", "Iğdır", "Isparta", "İstanbul",
            "İzmir", "Kahramanmaraş", "Karabük", "Karaman", "Kars", "Kastamonu", "Kayseri", "Kırıkkale", "Kırklareli", "Kırşehir",
            "Kilis", "Kocaeli", "Konya", "Kütahya", "Malatya", "Manisa", "Mardin", "Mersin", "Muğla", "Muş",
            "Nevşehir", "Niğde", "Ordu", "Osmaniye", "Rize", "Sakarya", "Samsun", "Siirt", "Sinop", "Sivas",
            "Şanlıurfa", "Şırnak", "Tekirdağ", "Tokat", "Trabzon", "Tunceli", "Uşak", "Van", "Yalova", "Yozgat", "Zonguldak"
        };

        /// <summary>Kan grupları.</summary>
        public static readonly string[] KanGruplari = { "A+", "A-", "B+", "B-", "AB+", "AB-", "0+", "0-" };
    }
}
