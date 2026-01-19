using System;
using System.IO;
using System.Windows.Forms;

namespace StockSalesApp.Utilities
{
    public static class AppLogger
    {
        private static readonly object _lock = new object();

        // Log dosyası uygulamanın çalıştığı klasörde oluşur
        private static string LogPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error.log");

        public static void Log(Exception ex, string context = null)
        {
            try
            {
                string entry =
                    "==============================" + Environment.NewLine +
                    "Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + Environment.NewLine +
                    "Context: " + (context ?? "-") + Environment.NewLine +
                    "Exception: " + ex.GetType().FullName + Environment.NewLine +
                    "Message: " + ex.Message + Environment.NewLine +
                    "StackTrace:" + Environment.NewLine + ex.StackTrace + Environment.NewLine;

                // InnerException varsa ekle
                if (ex.InnerException != null)
                {
                    entry +=
                        "InnerException: " + ex.InnerException.GetType().FullName + Environment.NewLine +
                        "InnerMessage: " + ex.InnerException.Message + Environment.NewLine +
                        "InnerStackTrace:" + Environment.NewLine + ex.InnerException.StackTrace + Environment.NewLine;
                }

                lock (_lock)
                {
                    File.AppendAllText(LogPath, entry + Environment.NewLine);
                }
            }
            catch
            {
                // Log yazılamazsa uygulamayı bozmayalım
            }
        }

        public static void LogAndShow(Exception ex, string userMessage, string context = null)
        {
            Log(ex, context);
            MessageBox.Show(userMessage, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
