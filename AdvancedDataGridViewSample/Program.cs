using System;
using System.Configuration;
using System.Windows.Forms;

namespace AdvancedDataGridViewSample
{
    static class Program
    {
        /// <summary>
        /// Enable high DPI
        /// </summary>
        static readonly bool HighDPIEnabled = true;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Was a user32!SetProcessDPIAware P/Invoke guarded by an OSVersion check. That check reads
            // as "Vista or later" but Environment.OSVersion reports the Darwin/Linux kernel version off
            // Windows, so it passed and the DllImport threw. SetHighDpiMode is the managed equivalent.
            if (HighDPIEnabled)
                Application.SetHighDpiMode(HighDpiMode.SystemAware);

            Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetDefaultFont (new System.Drawing.Font ("Microsoft Sans Serif", 8.25f));
            Application.SetCompatibleTextRenderingDefault(false);

            if (!String.IsNullOrEmpty(ConfigurationManager.AppSettings["culture"]))
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(ConfigurationManager.AppSettings["culture"]);
                System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(ConfigurationManager.AppSettings["culture"]);
            }

            FormMain formMain = new FormMain();
            if (HighDPIEnabled)
                formMain.AutoScaleMode = AutoScaleMode.Dpi;
            Application.Run(formMain);
        }
    }
}
