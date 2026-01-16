using System.Diagnostics;
namespace DesktopAssistant
{
    class WindowsSettingsLauncher
    {
        public static void Open(string Uri)
        {
            Process.Start(new ProcessStartInfo(Uri)
            {
                UseShellExecute = true
            });
        }
    }
}
