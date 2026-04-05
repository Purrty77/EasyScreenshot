namespace EasyScreenshot.Setup;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new SetupForm(args));
    }
}
