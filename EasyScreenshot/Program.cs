namespace EasyScreenshot;

static class Program
{
    private const string SingleInstanceMutexName = "EasyScreenshot.SingleInstance";

    [STAThread]
    static void Main()
    {
        using var mutex = new System.Threading.Mutex(true, SingleInstanceMutexName, out var isFirstInstance);
        if (!isFirstInstance)
        {
            ApplicationConfiguration.Initialize();
            using var toast = StartupToastForm.CreateAlreadyRunningToast();
            toast.ShowDialog();
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new ScreenshotApplicationContext());
    }
}
