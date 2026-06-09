using Avalonia;
using PasswordManager.Data;

namespace PasswordManager
{
    internal sealed class Program
    {
        [System.STAThread]
        public static void Main(string[] args)
        {
            AppDatabase.Initialize();
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithInterFont()
                .LogToTrace();
    }
}