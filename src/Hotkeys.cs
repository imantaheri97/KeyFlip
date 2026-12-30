using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Input;

namespace KeyFlip;

internal sealed class Hotkeys(nint handle) : IDisposable
{
    [DllImport("user32.dll")] static extern bool RegisterHotKey(nint wnd, int id, uint modifiers, uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(nint wnd, int id);

    public static string Format(ModifierKeys mod, Key key)
    {
        if (mod == ModifierKeys.Control && key is Key.V or Key.C or Key.X or Key.Q) return "";
        if ((mod & (ModifierKeys.Alt | ModifierKeys.Control)) == 0 || mod.HasFlag(ModifierKeys.Windows)
            || !(key is >= Key.A and <= Key.Z or >= Key.F1 and <= Key.F11 or >= Key.D0 and <= Key.D9)) return "";
        return (mod.HasFlag(ModifierKeys.Control) ? "Ctrl+" : "") +
               (mod.HasFlag(ModifierKeys.Alt) ? "Alt+" : "") +
               (mod.HasFlag(ModifierKeys.Shift) ? "Shift+" : "") + key;
    }
    public int Bind(string[] shortcuts)
    {
        Dispose();
        for (int i = 0; i < shortcuts.Length; i++)
        {
            string s = shortcuts[i];
            var mod = (s.Contains("Alt+") ? ModifierKeys.Alt : 0) | (s.Contains("Ctrl+") ? ModifierKeys.Control : 0) |
                    (s.Contains("Shift+") ? ModifierKeys.Shift : 0);
            if (!Enum.TryParse<Key>(s.Split('+').Last(), out var k) || Format(mod, k) != s || s.Length == 0 ||
               shortcuts.Take(i).Contains(s) || !RegisterHotKey(handle, 100 + i, 0x4000 | (uint)mod, (uint)KeyInterop.VirtualKeyFromKey(k)))
                return i;
        }
        return -1;
    }
    public void Dispose()
    {
        for (int i = 0; i < 5; i++) UnregisterHotKey(handle, 100 + i);
    }
}
