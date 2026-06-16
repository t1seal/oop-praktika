using System.Diagnostics;

namespace oopPraktika.Helpers;

public static class BrowserHelper
{
    public static void OpenUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return;

        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            // ігноруємо помилки відкриття браузера
        }
    }
}
