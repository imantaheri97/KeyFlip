global using System;
global using System.Linq;
global using System.Windows;
global using System.Windows.Controls;
global using System.Windows.Media;
global using System.Windows.Input;
global using static KeyFlip.Ui;
using System.Threading;
using System.Windows.Interop;

namespace KeyFlip;

public partial class App : Application
{
    Mutex? instance = null;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
#if CAPTURE
        ColorsFor(false);
        new Main(new Preferences()).Capture(e.Args[0]);
        Shutdown();
#else
        instance = new Mutex(true, @"Local\KeyFlip.Application.1", out bool first);
        if (!first) { KeyFlip.Main.ShowExisting(); Shutdown(); return; }
        var p = Preferences.Load();
        ColorsFor(p.Dark);
        var window = new Main(p);
        MainWindow = window;
        new WindowInteropHelper(window).EnsureHandle();
        if (!e.Args.Contains("--tray") || !p.Tray || window.Conflict) window.Show();
#endif
    }
    protected override void OnExit(ExitEventArgs e)
    {
        instance?.Dispose(); base.OnExit(e);
    }
}
