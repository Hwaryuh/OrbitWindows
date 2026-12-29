using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.WindowsAndMessaging;

namespace Orbit.Core;

public static class NativeWindow
{
    public static string ClassName(HWND window)
    {
        Span<char> name = stackalloc char[64];
        return new string(name[..PInvoke.GetClassName(window, name)]);
    }

    public static bool IsChromium(string className) => className.StartsWith("Chrome_WidgetWin_", StringComparison.Ordinal);

    public static unsafe nuint? Ask(HWND window, uint message, nuint first, nint second, uint limitMs)
    {
        nuint result = 0;
        var answered = PInvoke.SendMessageTimeout(window, message, first, second,
            SEND_MESSAGE_TIMEOUT_FLAGS.SMTO_ABORTIFHUNG, limitMs, &result);
        return answered.Value != 0 ? result : null;
    }
}
