using System;
using System.IO;
using System.Windows.Forms;

namespace EnterprisePOS
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Ensure DB and config are present when running as single-file
            try
            {
                string baseDir = AppContext.BaseDirectory;
                string dbPath = Path.Combine(baseDir, "enterprise_pos.db");
                string configPath = Path.Combine(baseDir, "appsettings.json");

                if (!File.Exists(dbPath))
                {
                    // create an empty DB - Database.Init will create schema on first run
                    File.WriteAllBytes(dbPath, new byte[0]);
                }
                if (!File.Exists(configPath))
                {
                    File.WriteAllText(configPath, Properties.Resources.appsettings);
                }
            }
            catch { /* best-effort */ }

            Application.Run(new HomeForm(autoLogin: true));
        }
    }
}