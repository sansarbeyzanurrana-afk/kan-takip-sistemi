using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Beklenmeyen hataları yakala: ekranda göster ve hata.txt dosyasına yaz.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => HataGoster(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => HataGoster(e.ExceptionObject as Exception);

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form10());
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private static void HataGoster(Exception ex)
        {
            string metin = ex == null ? "Bilinmeyen hata" : ex.ToString();
            try
            {
                File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hata.txt"),
                    DateTime.Now + Environment.NewLine + metin);
            }
            catch { }
            MessageBox.Show(metin, "Beklenmeyen Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
