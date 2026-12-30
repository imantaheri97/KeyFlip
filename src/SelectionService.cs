using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Windows.Automation.Text;

namespace KeyFlip;

internal sealed class SelectionService(nint owner)
{
    [DllImport("user32")] static extern nint GetForegroundWindow();
    [DllImport("user32")] static extern bool SetForegroundWindow(nint hwnd);
    [DllImport("user32")] static extern uint GetWindowThreadProcessId(nint hwnd, out int pid);
    [DllImport("user32")] static extern short GetAsyncKeyState(int vk);
    [DllImport("user32")] static extern int GetKeyboardLayoutList(int count, [Out] nint[] list);
    [DllImport("user32")] static extern bool PostMessage(nint hwnd, uint msg, nint wp, nint lp);
    [DllImport("user32")] static extern nint GetKeyboardLayout(uint thread);

    record Field(AutomationElement Element, TextPatternRange Range, string Text);
    record Previous(nint Window, int Pid, int[] Id, string Original, string Converted);
    Previous? last;
    public void Forget() => last = null;
    static bool Released() => new[] { 16, 17, 18, 91, 92 }.All(k => GetAsyncKeyState(k) >= 0);
    static async Task<bool> Ready(nint window)
    {
        for (int i = 0; i < 80; i++)
        {
            if (GetForegroundWindow() != window) return false;
            if (Released()) return true;
            await Task.Delay(20);
        }
        return false;
    }
    const int Limit = 100000;
    static Field? Read(int pid)
    {
        var e = AutomationElement.FocusedElement;
        if (e == null || e.Current.ProcessId != pid || e.Current.IsPassword ||
            !e.Current.IsEnabled || e.Current.IsOffscreen) return null;
        if (!e.TryGetCurrentPattern(TextPattern.Pattern, out var obj)) return null;
        var type = e.Current.ControlType;
        if (type != ControlType.Edit && type != ControlType.Document && type != ControlType.Custom) return null;
        if (e.TryGetCurrentPattern(ValuePattern.Pattern, out var value) && ((ValuePattern)value).Current.IsReadOnly) return null;
        var selection = ((TextPattern)obj).GetSelection();
        if (selection.Length != 1) return null;
        var range = selection[0];
        if (range.GetAttributeValue(TextPattern.IsReadOnlyAttribute) is true) return null;
        string text = range.GetText(Limit + 1);
        return text.Length > Limit ? null : new(e, range, text);
    }
    static bool Same(Field? f, int[] id, string text) =>
        f != null && f.Text == text && f.Element.GetRuntimeId().SequenceEqual(id);
    static bool ChangeLayout(nint window, Direction direction, bool standard)
    {
        var list = new nint[64];
        int n = GetKeyboardLayoutList(list.Length, list);
        long target = direction == Direction.ToEnglish ? 0x04090409 : standard ? 0xf03a0429 : 0x04290429;
        foreach (nint h in list.Take(n))
            if ((h.ToInt64() & 0xffffffff) == target)
                return GetKeyboardLayout(GetWindowThreadProcessId(window, out _)) == h ||
                    PostMessage(window, 0x0050, 0, h);
        return false;
    }
    public async Task<string?> Execute(int command, Preferences p, Func<string, Result, string?> preview)
    {
        string L(string fa, string en) => p.En ? en : fa;
        string unavailable = L("متن قابل ویرایش را انتخاب کنید. اگر انتخاب قابل تشخیص نیست از پنجره برنامه استفاده کنید.",
                             "Select editable text. If your app hides selections, use the KeyFlip window.");
        string changed = L("انتخاب یا پنجره تغییر کرد. دوباره تلاش کنید.", "The selection or window changed. Try again.");
        string failure = L("تبدیل انجام نشد. دسترسی به ورودی یا کلیپ بورد ممکن نیست.", "Input or clipboard access unavailable.");
        nint window = GetForegroundWindow();
        if (window == 0 || window == owner) return null;
        GetWindowThreadProcessId(window, out int pid);
        if (pid == Environment.ProcessId) return null;
        using var proc = Process.GetProcessById(pid);
        if (p.Excluded(proc.ProcessName)) return L("تبدیل در این برنامه غیرفعال است.", "This app is excluded.");
        if (!await Ready(window)) return changed;
        var field = await Task.Run(() => Read(pid));
        if (field == null) return unavailable;
        var id = field.Element.GetRuntimeId();
        string original = field.Text, output;
        Direction dir = Direction.Auto;
        if (command == 3)
        {
            string mismatch = L("آخرین متن تبدیل شده را دوباره در همان کادر انتخاب کنید.", "Select the last converted text in the same field.");
            var undo = last;
            if (undo == null || undo.Window != window || undo.Pid != pid || !id.SequenceEqual(undo.Id)) return mismatch;
            if (original.Length == 0 && GetForegroundWindow() == window)
            {
                var r = field.Range.Clone();
                r.MoveEndpointByUnit(TextPatternRangeEndpoint.Start, TextUnit.Character, -undo.Converted.Length);
                if (r.GetText(Limit + 1) != undo.Converted || GetForegroundWindow() != window) return mismatch;
                r.Select();
                original = undo.Converted;
            }
            if (original != undo.Converted) return mismatch;
            output = undo.Original;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(original)) return unavailable;
            var res = Conversion.Flip(original, (Direction)command, p.Rules);
            dir = res.Direction;
            output = res.Text;
            if (command == 0 && p.Preview && res.Ambiguous)
            {
                if (GetForegroundWindow() != window) return changed;
                var choice = preview(original, res);
                if (choice == null) return null;
                if (choice != output) dir = dir == Direction.ToEnglish ? Direction.ToPersian : Direction.ToEnglish;
                output = choice;
                SetForegroundWindow(window);
                await Task.Delay(150);
            }
            if (output == original) return L("تغییری لازم نبود.", "No changes needed.");
        }
        bool Valid() => GetForegroundWindow() == window && Released() &&
            Same(Read(pid), id, original) && GetForegroundWindow() == window;
        if (!await Ready(window)) return changed;
        if (!await Paste.Replace(owner, output, Valid)) return Paste.Error switch
        {
            "Focus" => changed,
            "Changed" or "Race" or "Rendered" => L("کلیپ بورد تغییر کرد. دوباره تلاش کنید.", "Clipboard changed. Try again."),
            _ => failure
        };
        last = command == 3 ? null : new(window, pid, id, original, output);
        if (p.Switch && dir != Direction.Auto && GetForegroundWindow() == window &&
            !ChangeLayout(window, dir, p.Rules.Standard))
            return L("چیدمان مقصد در ویندوز فعال نیست.", "Target layout is unavailable in Windows.");
        return null;
    }
}
