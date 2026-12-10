using System;
using System.Configuration;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace OOAD
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            const string appId = "OOAD_SingleInstance_v1";
            bool isNew;

            using (var mutex = new Mutex(true, appId, out isNew))
            {
                if (!isNew)
                {
                    MessageBox.Show(
                        "Subin Management System is already running.",
                        "Already Running",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                Application.ThreadException += OnThreadException;
                AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

                var cs = ConfigurationManager.ConnectionStrings["OOADConnection"];
                if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                {
                    MessageBox.Show(
                        "Configuration error: connection string 'OOADConnection' is missing.\n\n" +
                        "Please check the file: Subin Management System.exe.config",
                        "Configuration Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new LoginForm());
            }
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            HandleFatal(e.Exception);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            HandleFatal(e.ExceptionObject as Exception);
        }

        private static void HandleFatal(Exception ex)
        {
            try
            {
                string logPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "crash.log");

                File.AppendAllText(logPath,
                    "=== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===\r\n" +
                    ex + "\r\n\r\n");
            }
            catch
            {
                // logging must never throw
            }

            MessageBox.Show(
                "An unexpected error occurred.\n\n" +
                "Details have been saved to crash.log.\n\n" +
                "Message: " + (ex == null ? "(unknown)" : ex.Message),
                "Application Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}