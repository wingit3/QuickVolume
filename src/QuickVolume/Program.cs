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
            using (Mutex mutex = new Mutex(false, "QuickVolume.SingleInstance"))
            {
                try
                {
                    if (!mutex.WaitOne(0, false)) return;
                }
                catch (AbandonedMutexException)
                {
                    // A previous instance crashed; WaitOne still granted ownership.
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += delegate(object sender, ThreadExceptionEventArgs e)
                {
                    MessageBox.Show("QuickVolume ran into a problem:\n\n" + e.Exception.Message,
                        "QuickVolume", MessageBoxButtons.OK, MessageBoxIcon.Error);
                };
                AppSettings.Load();
                Application.Run(new TrayAppContext());
            }
        }
    }
}
