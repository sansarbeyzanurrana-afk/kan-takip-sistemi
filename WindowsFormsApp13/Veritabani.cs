using System.Configuration;

namespace WindowsFormsApp13
{
    /// <summary>
    /// Veritabanı bağlantı cümlesi tek yerden okunur (App.config → connectionStrings → KanTakipDB).
    /// Farklı bir bilgisayarda çalıştırmak için yalnızca App.config dosyasını düzenlemek yeterlidir.
    /// </summary>
    public static class Veritabani
    {
        private const string Varsayilan =
            @"Data Source=BEYZANUR02\SQLEXPRESS;Initial Catalog=KanTakipDB;Integrated Security=True;TrustServerCertificate=True;";

        public static string BaglantiCumlesi
        {
            get
            {
                var ayar = ConfigurationManager.ConnectionStrings["KanTakipDB"];
                return ayar != null ? ayar.ConnectionString : Varsayilan;
            }
        }
    }
}
