using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Shell;
using Forms = System.Windows.Forms;

namespace KeyFlip;

internal sealed partial class Main : Window
{
    Preferences p;
    readonly Forms.NotifyIcon tray = new();
    readonly System.Drawing.Icon appIcon;
    readonly TextBox input = new(), output = new();
    TextBlock destination = null!, countIn = null!, countOut = null!, hintIn = null!, hintOut = null!, status = null!, detected = null!;
    Button copy = null!, undo = null!, convert = null!, clear = null!, direction = null!;
    Direction mode;
    (string Source, string Target)? previous;
    Hotkeys keys = null!;
    SelectionService service = null!;
    bool quitting, busy, dialog, updating;
    public bool Conflict { get; private set; }
    static readonly uint wake = RegisterWindowMessage("KeyFlip.Wake.1.0");
    [DllImport("user32", CharSet = CharSet.Unicode)] static extern uint RegisterWindowMessage(string name);
    [DllImport("user32")] static extern bool PostMessage(nint hwnd, uint msg, nint wp, nint lp);
    public static void ShowExisting() => PostMessage(0xffff, wake, 0, 0);
    string L(string fa, string en) => p.En ? en : fa;
    FlowDirection Flow => p.En ? FlowDirection.LeftToRight : FlowDirection.RightToLeft;
    public Main(Preferences preferences)
    {
        p = preferences;
        FontFamily = (FontFamily)FindResource("InterfaceFont");
        Title = "زبان اشتباهی | KeyFlip";
        Width = 960; Height = 614; MinWidth = 780; MinHeight = 544;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        WindowChrome.SetWindowChrome(this, new() { CaptionHeight = 48, ResizeBorderThickness = new(6), GlassFrameThickness = new(0), UseAeroCaptionButtons = false });
        using var ico = Application.GetResourceStream(new Uri("pack://application:,,,/Assets/KeyFlip.ico")).Stream;
        appIcon = new System.Drawing.Icon(ico, 32, 32);
        tray.Icon = appIcon; tray.Text = Title; tray.DoubleClick += (_, _) => Reveal();
        input.TextChanged += (_, _) => { if (!updating) { output.Clear(); previous = null; Refresh(); } };
        output.IsReadOnly = true;
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Q && Keyboard.Modifiers == ModifierKeys.Control && !busy) { quitting = true; Close(); e.Handled = true; }
            if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control) { ConvertText(); e.Handled = true; }
        };
        SourceInitialized += (_, _) =>
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            HwndSource.FromHwnd(hwnd).AddHook(Hook);
            keys = new(hwnd); service = new(hwnd);
            Rebind(); Build();
        };
        StateChanged += (_, _) => Adjust();
    }
    void Adjust() => Padding = WindowState == WindowState.Maximized ? new(8) : new(0);
    void Reveal()
    {
        if (dialog) return;
        Show(); if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate(); input.Focus();
    }
    void Rebind()
    {
        Conflict = keys.Bind(p.Keys) >= 0;
        if (Conflict) keys.Dispose();
    }
    nint Hook(nint handle, int msg, nint wp, nint lp, ref bool handled)
    {
        if (msg == wake) { handled = true; Dispatcher.InvokeAsync(Reveal); }
        if (msg == 0x312 && (int)wp is >= 100 and <= 104)
        {
            handled = true;
            int cmd = (int)wp - 100;
            if (!dialog && !busy) Dispatcher.InvokeAsync(() => Run(cmd));
        }
        return 0;
    }
    async void Run(int cmd)
    {
        if (busy || dialog) return;
        if (cmd == 4) { Reveal(); return; }
        if (IsActive)
        {
            if (cmd == 3) Undo(); else { mode = (Direction)cmd; ConvertText(); }
            return;
        }
        busy = true;
        try
        {
            var warning = await service.Execute(cmd, p, Preview);
            if (warning != null) Notify(warning);
        }
        catch (Exception) { Notify(L("دسترسی امن به انتخاب یا کلیپ بورد ممکن نشد.", "Could not safely access the selection or clipboard.")); }
        finally { busy = false; }
    }
    void Notify(string msg)
    {
        status.Text = msg;
        tray.ShowBalloonTip(2200, "KeyFlip", msg, Forms.ToolTipIcon.Info);
    }
    protected override void OnClosing(CancelEventArgs e)
    {
        if (busy || dialog) e.Cancel = true;
        else if (p.Tray && !quitting) { e.Cancel = true; Hide(); }
        base.OnClosing(e);
    }
    protected override void OnClosed(EventArgs e)
    {
        keys.Dispose(); tray.Visible = false; tray.ContextMenuStrip?.Dispose(); tray.Dispose(); appIcon.Dispose();
        base.OnClosed(e); Application.Current.Shutdown();
    }
    void Build()
    {
        ColorsFor(p.Dark);
        tray.ContextMenuStrip?.Dispose();
        var menu = new Forms.ContextMenuStrip { RightToLeft = p.En ? Forms.RightToLeft.No : Forms.RightToLeft.Yes };
        menu.Items.Add(L("باز کردن", "Open"), null, (_, _) => Reveal());
        menu.Items.Add(L("تنظیمات", "Settings"), null, (_, _) => { Reveal(); Settings(); });
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(L("خروج", "Exit"), null, (_, _) => { if (!busy && !dialog) { quitting = true; Close(); } });
        tray.ContextMenuStrip = menu;
#if !CAPTURE
        tray.Visible = true;
#endif
        foreach (var box in new[] { input, output })
            if (box.Parent is Panel old) old.Children.Remove(box);
        var root = GridOf("64 * 54", "*");
        root.Background = B("Bg");
        Content = root;
        var header = GridOf("*", "a * a");
        header.FlowDirection = Flow; header.Margin = new(24, 0, 18, 0);
        var brand = T("KeyFlip", 21, "Ink", true); brand.FlowDirection = FlowDirection.LeftToRight;
        var logo = new Image { Source = System.Windows.Media.Imaging.BitmapDecoder.Create(new Uri("pack://application:,,,/Assets/KeyFlip.ico"), System.Windows.Media.Imaging.BitmapCreateOptions.None, System.Windows.Media.Imaging.BitmapCacheOption.OnLoad).Frames.OrderByDescending(f => f.Width).First(), Width = 36, Height = 36, FlowDirection = FlowDirection.LeftToRight };
        Border Separator() => new() { Height = 20, Width = 1, Background = B("Stroke"), Margin = new(12, 0, 12, 0) };
        header.Place(Row(logo, Gap(10), brand, Separator(), T(L("زبان اشتباهی", "Keyboard layout fixer"), 14, "Muted")));
        var actions = Row(Btn(L("تغییر پوسته", "Toggle theme"), p.Dark ? "\uE706" : "\uE708", ToggleTheme, "muted", true), Gap(3),
            Btn(L("تنظیمات", "Settings"), "\uE713", Settings, "muted", true), Separator(),
            Btn(L("کوچک کردن", "Minimize"), "\uE921", () => WindowState = WindowState.Minimized, "muted", true),
            Btn(L("بستن", "Close"), "\uE8BB", Close, "muted", true));
        actions.FlowDirection = FlowDirection.LeftToRight;
        if (!p.En) { actions.Children.Insert(0, RemoveAt(actions, 5)); actions.Children.Insert(1, RemoveAt(actions, 5)); actions.Children.Insert(2, RemoveAt(actions, 5)); }
        WindowChrome.SetIsHitTestVisibleInChrome(actions, true);
        header.Place(actions, 0, 2);
        root.Place(new Border { Background = B("Card"), BorderBrush = B("Stroke"), BorderThickness = new(0, 0, 0, 1), Child = header });
        var body = GridOf("132 * 90", "*"); body.Margin = new(34, 0, 34, 0); body.FlowDirection = Flow;
        root.Place(body, 1);
        var intro = GridOf("*", "* a");
        var heading = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        heading.Children.Add(T(L("اصلاح زبان کیبورد", "Fix keyboard layout"), 28, "Ink", true));
        heading.Children.Add(Gap(1, 3));
        heading.Children.Add(T(L("متن را اینجا وارد کنید یا در هر برنامه آن را انتخاب کنید و میانبر را بزنید.",
            "Enter text here or select it in another app and use the shortcut."), 14, "Muted"));
        intro.Place(heading); intro.Place(KeyArt(), 0, 1);
        body.Place(intro);
        var editors = GridOf("*", "* 26 *");
        editors.Place(Editor(false)); editors.Place(Editor(true), 0, 2);
        var swap = Btn(L("جابجایی جهت", "Swap direction"), "\uE8AB", Swap, "line", true);
        swap.Width = swap.Height = 44; swap.Foreground = B("Accent"); swap.Effect = Shadow(.14);
        ((TextBlock)swap.Content).Foreground = B("Accent");
        editors.Place(swap, 0, 0, 3);
        body.Place(editors, 1);
        var commands = GridOf("*", "a * a"); body.Place(commands, 2);
        convert = Btn(L("تبدیل متن", "Convert text"), "\uE945", ConvertText, "main");
        convert.ToolTip = "Ctrl + Enter";
        undo = Btn(L("بازگردانی", "Undo"), "\uE7A7", Undo, "line"); undo.Height = 46;
        commands.Place(Row(convert, Gap(12), undo));
        status = T("", 13, "Muted"); status.TextTrimming = TextTrimming.CharacterEllipsis; status.Margin = new(12, 0, 12, 0);
        commands.Place(status, 0, 1);
        direction = Btn("", "\uE9D9", NextDirection, "accent"); direction.Height = 42;
        commands.Place(direction, 0, 2);
        var footer = GridOf("*", "a * a"); footer.Margin = new(34, 0, 34, 0); footer.FlowDirection = Flow;
        var chips = Row(); chips.FlowDirection = FlowDirection.LeftToRight;
        foreach (string key in p.Keys[0].Split('+'))
        {
            if (chips.Children.Count > 0) chips.Children.Add(T("  +  ", 12, "Muted"));
            var cap = Box(T(key, 12, "Muted", true), "Bg", 6, 0, true); cap.Padding = new(8, 2, 8, 2); chips.Children.Add(cap);
        }
        footer.Place(Row(new Border { Background = B(Conflict ? "Red" : "Green"), CornerRadius = new(5), Height = 8, Width = 8 }, Gap(8),
            T(Conflict ? L("تداخل میانبرها • تنظیمات را باز کنید", "Shortcut conflict • Open settings") : L("میانبر فعال", "Shortcut active"), 13, Conflict ? "Red" : "Muted"), Gap(12), chips));
        footer.Place(Row(Icon("\uE72E", 14, "Green"), Gap(7), T(L("کاملا آفلاین", "Fully offline"), 13, "Muted")), 0, 2);
        root.Place(new Border { Background = B("Card"), BorderBrush = B("Stroke"), BorderThickness = new(0, 1, 0, 0), Child = footer }, 2);
        Refresh(); Fade(body);
    }
    static UIElement RemoveAt(Panel row, int i) { var c = row.Children[i]; row.Children.RemoveAt(i); return c; }
    Border Editor(bool target)
    {
        var g = GridOf("62 * 54", "*"); g.Margin = new(20, 0, 20, 0);
        var head = GridOf("*", "a * a");
        var badge = Box(Icon(target ? "\uE73E" : "\uE70F", 15, target ? "Green" : "Accent"), target ? "Mint" : "Tint", 9, 8);
        badge.VerticalAlignment = VerticalAlignment.Center;
        head.Place(Row(badge, Gap(), T(target ? L("متن تبدیل شده", "Converted text") : L("متن اولیه", "Original text"), 16, "Ink", true)));
        if (!target) { detected = T("", 13, "Muted"); head.Place(detected, 0, 2); }
        else { destination = T("", 13, "Muted"); head.Place(destination, 0, 2); }
        g.Place(head);
        var editor = target ? output : input;
        editor.AcceptsReturn = true; editor.AcceptsTab = true; editor.TextWrapping = TextWrapping.Wrap;
        editor.VerticalScrollBarVisibility = ScrollBarVisibility.Auto; editor.FontSize = 22;
        editor.VerticalContentAlignment = VerticalAlignment.Top; editor.Padding = new(0, 12, 0, 0);
        editor.BorderThickness = new(0); editor.Background = Brushes.Transparent;
        editor.Margin = new(2, 0, 2, 0); editor.IsUndoEnabled = false;
        System.Windows.Automation.AutomationProperties.SetName(editor, target ? "Output" : "Input");
        var content = GridOf("*", "*");
        var help = T(target ? L("نتیجه اینجا نمایش داده می شود", "Converted text will appear here") : L("متن را تایپ یا جایگذاری کنید", "Type or paste text here"), 16, "Muted");
        help.Margin = new(5, 14, 0, 0); help.Opacity = .75; help.VerticalAlignment = VerticalAlignment.Top; help.IsHitTestVisible = false;
        content.Place(editor); content.Place(help);
        if (target) hintOut = help; else hintIn = help;
        g.Place(new Border { Child = content, BorderThickness = new(0, 1, 0, 1), BorderBrush = B("Stroke") }, 1);
        var bottom = GridOf("*", "a * a"); var count = T("", 13, "Muted");
        bottom.Place(count);
        if (target) { countOut = count; copy = Btn(L("کپی", "Copy"), "\uE8C8", Copy, "accent"); copy.Height = 33; bottom.Place(copy, 0, 2); }
        else { countIn = count; clear = Btn(L("پاک کردن", "Clear"), "\uE74D", ClearText, "muted"); bottom.Place(clear, 0, 2); }
        g.Place(bottom, 2);
        var card = Box(g, "Card", 18, 0, true); card.Effect = Shadow();
        card.IsKeyboardFocusWithinChanged += (_, _) => card.BorderBrush = B(card.IsKeyboardFocusWithin ? "Accent" : "Stroke");
        return card;
    }
    void ToggleTheme()
    {
        p.Dark = !p.Dark; Build();
        try { p.Save(); } catch { Notify(L("پوسته ذخیره نشد.", "Theme was not saved.")); }
    }
    void Refresh()
    {
        if (countIn == null) return;
        var result = Conversion.Analyze(input.Text, p.Rules);
        string Count(string s) => new StringInfo(s).LengthInTextElements + L(" نویسه", " characters");
        countIn.Text = Count(input.Text); countOut.Text = Count(output.Text);
        detected.Text = (result.Latin > 0 && result.Persian > 0) ? L("ترکیبی", "Mixed") : result.Persian > 0 ? L("فارسی", "Persian") : result.Latin > 0 ? L("انگلیسی", "English") : "";
        hintIn.Visibility = input.Text.Length > 0 ? Visibility.Collapsed : Visibility.Visible;
        hintOut.Visibility = output.Text.Length > 0 ? Visibility.Collapsed : Visibility.Visible;
        input.FlowDirection = result.Direction == Direction.ToEnglish ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        bool toPersian = (mode == Direction.Auto ? result.Direction : mode) == Direction.ToPersian;
        destination.Text = toPersian ? p.Rules.Standard ? L("فارسی استاندارد", "Persian Standard") : L("فارسی", "Persian") : L("انگلیسی آمریکا", "English US");
        output.FlowDirection = toPersian ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        undo.IsEnabled = previous != null; clear.IsEnabled = input.Text.Length + output.Text.Length > 0;
        copy.IsEnabled = output.Text.Length > 0; convert.IsEnabled = !string.IsNullOrWhiteSpace(input.Text);
        string label = mode switch { Direction.Auto => L("تشخیص خودکار", "Auto detect"), Direction.ToPersian => L("انگلیسی به فارسی", "English to Persian"), _ => L("فارسی به انگلیسی", "Persian to English") };
        direction.Content = Row(Icon("\uE9D9", 15, "Accent"), Gap(), T(label, 14, "Accent", true), Gap(), Icon("\uE70D", 11, "Accent"));
        System.Windows.Automation.AutomationProperties.SetName(direction, label);
        status.Text = "";
    }
    void NextDirection()
    {
        var menu = new ContextMenu { FlowDirection = Flow, FontFamily = FontFamily, FontSize = 16, Background = B("Card"), Foreground = B("Ink") };
        string[] labels = [L("تشخیص خودکار", "Auto detect"), L("انگلیسی به فارسی", "English to Persian"), L("فارسی به انگلیسی", "Persian to English")];
        foreach (var d in Enum.GetValues<Direction>())
        {
            var item = new MenuItem { Header = labels[(int)d], IsChecked = mode == d, Padding = new(10, 6, 10, 6) };
            item.Click += (_, _) => { mode = d; if (output.Text.Length > 0) ConvertText(); else Refresh(); };
            menu.Items.Add(item);
        }
        menu.PlacementTarget = direction; menu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom; menu.IsOpen = true;
    }
    void Set(string a, string b)
    {
        updating = true; input.Text = a; output.Text = b; updating = false; Refresh();
    }
    void ConvertText()
    {
        if (!convert.IsEnabled) return;
        var result = Conversion.Flip(input.Text, mode, p.Rules);
        if (output.Text != result.Text) previous = (input.Text, output.Text);
        Set(input.Text, result.Text); Fade(output);
        status.Text = mode == Direction.Auto && result.Ambiguous ? L("جهت تبدیل را بررسی کنید.", "Check the direction.") : L("تبدیل انجام شد", "Converted");
    }
    void Swap()
    {
        var source = mode == Direction.Auto ? Conversion.Flip(input.Text, mode, p.Rules).Direction : mode;
        mode = source == Direction.ToPersian ? Direction.ToEnglish : Direction.ToPersian;
        if (output.Text.Length > 0) { previous = (input.Text, output.Text); Set(output.Text, input.Text); }
        else Refresh();
        Fade(direction);
    }
    void ClearText() { previous = (input.Text, output.Text); Set("", ""); service?.Forget(); input.Focus(); }
    void Undo() { if (previous is { } old) { previous = null; mode = Direction.Auto; Set(old.Source, old.Target); } }
    void Copy()
    {
        try { Clipboard.SetText(output.Text); status.Text = L("متن کپی شد", "Copied"); }
        catch { status.Text = L("کلیپ بورد مشغول است", "Clipboard is busy"); }
    }
}

