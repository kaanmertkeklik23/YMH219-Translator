using System;
using System.Linq;
using System.Windows.Forms;

namespace YMH219_Translator
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();

            bool screenshotMode = args.Any(a => string.Equals(a, "--screenshot", StringComparison.OrdinalIgnoreCase));
            if (screenshotMode)
            {
                using (var form = new MainForm(loadExistingHistory: false))
                {
                    form.Shown += async (_, __) =>
                    {
                        try
                        {
                            await form.CaptureScreenshotsAsync();
                        }
                        catch (Exception ex)
                        {
                            System.IO.File.WriteAllText("screenshot_error.log", ex.ToString());
                            Environment.ExitCode = 1;
                        }
                        finally
                        {
                            form.Close();
                        }
                    };
                    Application.Run(form);
                }
                return;
            }

            Application.Run(new MainForm());
        }
    }
}
