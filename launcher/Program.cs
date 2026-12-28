using System;
using System.IO;
using System.Windows.Forms;

namespace VexClient;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            Application.SetUnhandledExceptionMode(
                UnhandledExceptionMode.CatchException);

            Application.ThreadException += HandleThreadException;
            AppDomain.CurrentDomain.UnhandledException +=
                HandleUnhandledException;

            using MainForm mainForm = new MainForm();
            Application.Run(mainForm);
        }
        catch (Exception error)
        {
            ShowFatalError(error);
        }
    }

    private static void HandleThreadException(
        object sender,
        ThreadExceptionEventArgs arguments)
    {
        ShowFatalError(arguments.Exception);
    }

    private static void HandleUnhandledException(
        object sender,
        UnhandledExceptionEventArgs arguments)
    {
        if (arguments.ExceptionObject is Exception error)
            ShowFatalError(error);
    }

    private static void ShowFatalError(Exception error)
    {
        string logDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "VexClient");

        Directory.CreateDirectory(logDirectory);

        string logPath = Path.Combine(
            logDirectory,
            "error.log");

        string message =
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
            Environment.NewLine +
            error;

        File.WriteAllText(logPath, message);

        MessageBox.Show(
            "Vex Client nie może się uruchomić.\n\n" +
            error.Message +
            "\n\nLog błędu zapisano tutaj:\n" +
            logPath,
            "Błąd Vex Client",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
