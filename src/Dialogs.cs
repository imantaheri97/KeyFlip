using System.Windows.Interop;

namespace KeyFlip;

internal sealed partial class Main
{
    Window Dialog(string title, int width, int height)
    {
        var w = new Window
        {
            Title = title + "  |  KeyFlip",
            Width = width,
            Height = Math.Min(height, SystemParameters.WorkArea.Height - 20),
            ResizeMode = ResizeMode.NoResize,
            FlowDirection = Flow,
            ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.CenterScreen
        };
        if (IsVisible && IsActive) { w.Owner = this; w.WindowStartupLocation = WindowStartupLocation.CenterOwner; }
        return w;
    }
    void Present(Window window)
    {
        dialog = true;
        try { window.ShowDialog(); }
        finally { dialog = false; }
    }
    string? Preview(string original, Result initial)
    {
        var w = Dialog(L("پیش نمایش", "Preview"), 580, 490);
        w.Topmost = true;
        var grid = GridOf("a * 54 * 66", "*"); grid.Margin = new(24, 18, 24, 0); w.Content = grid;
        var title = T(L("جهت تبدیل را بررسی کنید", "Check the conversion direction"), 20, "Ink", true); title.Margin = new(0, 0, 0, 12);
        grid.Place(title);
        TextBox ReadOnly(string s) => new()
        {
            Text = s,
            IsReadOnly = true,
            TextWrapping = TextWrapping.Wrap,
            FontSize = 17,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalContentAlignment = VerticalAlignment.Top,
            IsUndoEnabled = false
        };
        var source = ReadOnly(original);
        source.FlowDirection = initial.Direction == Direction.ToPersian ? FlowDirection.LeftToRight : FlowDirection.RightToLeft;
        var result = ReadOnly("");
        grid.Place(source, 1); grid.Place(result, 3);
        var dir = initial.Direction;
        var label = T("", 14, "Accent", true);
        void Reload()
        {
            label.Text = dir == Direction.ToPersian ? L("انگلیسی به فارسی", "English to Persian") : L("فارسی به انگلیسی", "Persian to English");
            result.FlowDirection = dir == Direction.ToPersian ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            result.Text = Conversion.Flip(original, dir, p.Rules).Text;
        }
        Reload();
        grid.Place(Row(Btn(L("تغییر جهت", "Reverse"), "\uE8AB", () => { dir = dir == Direction.ToPersian ? Direction.ToEnglish : Direction.ToPersian; Reload(); }, "accent", true), Gap(), label), 2);
        string? choice = null;
        var cancel = Btn(L("انصراف", "Cancel"), "", w.Close); cancel.IsCancel = true;
        grid.Place(Row(Btn(L("جایگزینی", "Replace"), "\uE73E", () => { choice = result.Text; w.Close(); }, "main"), Gap(), cancel), 4);
        Present(w); return choice;
    }
    void Settings()
    {
        if (dialog || busy) return;
        var w = Dialog(L("تنظیمات", "Settings"), 586, 700);
        var shell = GridOf("a * a a", "*"); shell.Margin = new(24, 14, 24, 12); w.Content = shell;
        var heading = T(L("تنظیمات", "Settings"), 24, "Ink", true); heading.Margin = new(0, 0, 0, 12); shell.Place(heading);
        var body = new StackPanel { Margin = new(0, 0, 12, 0) };
        var scroll = new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }; shell.Place(scroll, 1);
        void TitleOf(string s)
        {
            var t = T(s, 16, "Accent", true); t.Margin = new(0, 12, 0, 6); body.Children.Add(t);
        }
        CheckBox Toggle(string fa, string en, bool state)
        {
            var toggle = new CheckBox { Content = L(fa, en), IsChecked = state }; body.Children.Add(toggle); return toggle;
        }
        TextBox Field(string caption, string value)
        {
            var t = T(caption, 13, "Muted"); t.Margin = new(0, 6, 0, 5); body.Children.Add(t);
            var box = new TextBox { Text = value, FlowDirection = FlowDirection.LeftToRight, Height = 37 };
            body.Children.Add(box); return box;
        }
        var en = Toggle("رابط انگلیسی  /  English", "English interface  /  رابط انگلیسی", p.En);
        var trayMode = Toggle("ادامه کار کنار ساعت پس از بستن پنجره", "Keep running in the tray on close", p.Tray);
        bool auto = Preferences.AutoStart;
        var startup = Toggle("اجرا هنگام ورود به ویندوز", "Launch at sign-in", auto);
        var sw = Toggle("تغییر زبان پنجره مقصد پس از تبدیل", "Switch the target keyboard after conversion", p.Switch);
        var preview = Toggle("پیش نمایش متن ترکیبی یا مبهم", "Preview mixed or ambiguous selections", p.Preview);
        TitleOf(L("چیدمان و محافظت از متن", "Layout and protection"));
        var standard = Toggle("فارسی استاندارد (خاموش برای فارسی معمولی)", "Persian Standard (off for Persian)", p.Rules.Standard);
        var pe = Toggle("تبدیل بک اسلش و بک تیک به «پ»", "Map backslash and backtick to پ", p.Rules.PeAliases);
        var links = Toggle("حفظ لینک ها و نشانی های ایمیل", "Preserve links and email addresses", p.Rules.Links);
        var numbers = Toggle("حفظ اعداد", "Preserve numbers", p.Rules.Numbers);
        var english = Toggle("حفظ واژه های رایج انگلیسی و فهرست شخصی", "Preserve common English words and custom words", p.Rules.English);
        var words = Field(L("واژه های انگلیسی دلخواه، با فاصله جدا کنید", "Extra English words, separated by spaces"), p.Rules.Words);
        var exclusions = Field(L("برنامه های مستثنا، مانند  chrome.exe, WINWORD.exe", "Excluded processes, e.g. chrome.exe, WINWORD.exe"), p.Exclusions);
        TitleOf(L("میانبرهای سراسری", "Global shortcuts"));
        var note = T(L("روی کادر بزنید و ترکیب جدید را با Ctrl یا Alt فشار دهید.", "Focus a box and press a new combination with Ctrl or Alt."), 13, "Muted"); body.Children.Add(note);
        string[] labels = [L("تبدیل هوشمند", "Smart conversion"), L("انگلیسی به فارسی", "English to Persian"), L("فارسی به انگلیسی", "Persian to English"), L("بازگردانی آخرین تبدیل", "Undo last conversion"), L("نمایش پنجره", "Show window")];
        var fields = new TextBox[5];
        for (int i = 0; i < 5; i++)
        {
            var line = GridOf("46", "* 185");
            line.Place(T(labels[i]));
            var key = fields[i] = new TextBox { Text = p.Keys[i], FlowDirection = FlowDirection.LeftToRight, Height = 36, IsReadOnly = true };
            key.PreviewKeyDown += (_, e) =>
            {
                if (e.Key is Key.Tab or Key.Escape) return;
                e.Handled = true;
                var s = Hotkeys.Format(Keyboard.Modifiers, e.Key == Key.System ? e.SystemKey : e.Key);
                if (s != "") key.Text = s;
            };
            line.Place(key, 0, 1); body.Children.Add(line);
        }
        body.Children.Add(Btn(L("میانبرهای پیش فرض", "Reset shortcuts"), "\uE777", () =>
        {
            var defaults = new Preferences();
            for (int i = 0; i < 5; i++) fields[i].Text = defaults.Keys[i];
        }, "accent"));
        var error = T("", 13, "Red"); error.TextWrapping = TextWrapping.Wrap; error.Margin = new(0, 8, 0, 6); shell.Place(error, 2);
        var cancel = Btn(L("انصراف", "Cancel"), "", w.Close); cancel.IsCancel = true;
        keys.Dispose();
        void Save()
        {
            var candidate = fields.Select(f => f.Text).ToArray();
            int bad = keys.Bind(candidate);
            keys.Dispose();
            if (bad >= 0)
            {
                error.Text = L("میانبر تکراری یا در حال استفاده است. ", "Duplicate or unavailable shortcut. ") + candidate[bad];
                fields[bad].Focus(); fields[bad].BringIntoView(); return;
            }
            bool On(CheckBox c) => c.IsChecked == true;
            bool newAuto = On(startup);
            var draft = new Preferences
            {
                En = On(en),
                Tray = On(trayMode),
                Switch = On(sw),
                Preview = On(preview),
                Dark = p.Dark,
                Rules = new(On(standard), On(links), On(numbers), On(english), words.Text, On(pe)),
                Keys = candidate,
                Exclusions = exclusions.Text
            };
            try
            {
                if (newAuto != auto) Preferences.SetStartup(newAuto);
                draft.Save();
            }
            catch
            {
                try { if (newAuto != auto) Preferences.SetStartup(auto); } catch { }
                error.Text = L("ذخیره تنظیمات ممکن نیست.", "Settings could not be saved."); return;
            }
            p = draft;
            w.DialogResult = true;
        }
        shell.Place(Row(Btn(L("ذخیره تغییرات", "Save changes"), "\uE73E", Save, "main"), Gap(), cancel), 3);
        try { Present(w); }
        finally { Rebind(); }
        if (w.DialogResult == true) { output.Clear(); previous = null; service.Forget(); Build(); }
        else Refresh();
    }
}
