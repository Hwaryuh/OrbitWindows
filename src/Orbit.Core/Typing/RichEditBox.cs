using Windows.Win32.Foundation;

namespace Orbit.Core.Typing;

public static class RichEditBox
{
    private const string NotepadClass = "RichEditD2DPT";
    private const int LimitMs = 50;
    private const uint GetSelection = 0x00B0, SetSelection = 0x00B1, ReplaceSelection = 0x00C2;
    private const nuint CanUndo = 1;

    public static bool Is(nint window) => NativeWindow.ClassName((HWND)window) == NotepadClass;

    public static unsafe SwapResult Replace(TextSwap swap)
    {
        var window = (HWND)swap.Window;
        if (!Is(swap.Window) || ImeMode.FocusWindow(out _) != window) return SwapResult.Refused;

        int start = -1, end = -1;
        if (!Ask(window, GetSelection, (nuint)(&start), (nint)(&end))) return SwapResult.Refused;
        if (start != end || start < swap.Removed.Length) return SwapResult.Refused;

        bool replaced = Ask(window, SetSelection, (nuint)(start - swap.Removed.Length), start);
        if (replaced)
        {
            fixed (char* text = swap.Text) replaced = Ask(window, ReplaceSelection, CanUndo, (nint)text);
        }
        if (replaced) return SwapResult.Done;
        Log.Warn("Typing got no answer from the box while replacing a word");
        return SwapResult.Unanswered;
    }

    private static bool Ask(HWND window, uint message, nuint first, nint second) =>
        NativeWindow.Ask(window, message, first, second, LimitMs) is not null;
}
