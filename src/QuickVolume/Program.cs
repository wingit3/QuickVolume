using System;
using System.Threading;
using System.Windows.Forms;

namespace QuickVolume
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "QuickVolume.SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                AppSettings.Load();
                Application.Run(new TrayAppContext());
            }
        }
    }
}
