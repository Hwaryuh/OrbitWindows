using System.Text;

namespace Orbit.Core.Typing;

public enum SwapResult
{
    Refused,
    Done,
    Unanswered,
}

public readonly record struct TextSwap(nint Window, string Removed, string Text)
{
    public static TextSwap? From(nint window, string word, IReadOnlyList<FieldEdit> edits)
    {
        int kept = word.Length;
        var text = new StringBuilder();
        foreach (var edit in edits)
        {
            for (int i = 0; i < edit.Deletes; i++)
            {
                if (text.Length > 0) text.Length -= LastCodePoint(text.ToString());
                else if (kept > 0) kept -= LastCodePoint(word.AsSpan(0, kept));
                else return null;
            }
            text.Append(edit.Text);
        }
        return new TextSwap(window, word[kept..], text.ToString());
    }

    private static int LastCodePoint(ReadOnlySpan<char> text)
    {
        Rune.DecodeLastFromUtf16(text, out _, out int units);
        return units;
    }
}
