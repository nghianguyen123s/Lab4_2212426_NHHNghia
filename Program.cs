using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4_2212426_NHHNghia
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Initialize database schema and seed data
            try { DbInitializer.EnsureSchema(); } catch { }
            // Restore sample data once per run (safe: DbInitializer checks for existing rows)
            try { DbInitializer.RestoreSampleData(); } catch { }
            // Start application with MainForm so it opens on launch
            Application.Run(new MainForm());
        }
    }
}
