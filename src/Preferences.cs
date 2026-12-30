using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace KeyFlip;

public sealed class Preferences
{
    static string FileName => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KeyFlip", "settings.json");
    public bool En { get; set; }
    public bool Dark { get; set; }
    public bool Tray { get; set; } = true;
    public bool Switch { get; set; }
    public bool Preview { get; set; } = true;
    public Options Rules { get; set; } = new();
    public string Exclusions { get; set; } = "";
    public string[] Keys { get; set; } = ["Ctrl+Alt+K", "Ctrl+Alt+F", "Ctrl+Alt+E", "Ctrl+Alt+Z", "Ctrl+Alt+O"];
    public bool Excluded(string process) => Exclusions.Split([',', ';', '\n', '\r'], StringSplitOptions.TrimEntries)
        .Any(s => s.Equals(process, StringComparison.OrdinalIgnoreCase) || s.Equals(process + ".exe", StringComparison.OrdinalIgnoreCase));

    public static Preferences Load()
    {
        try
        {
            var p = JsonSerializer.Deserialize<Preferences>(File.ReadAllText(FileName));
            if (p is { Keys.Length: 5, Rules.Words: not null, Exclusions: not null } && p.Keys.All(k => k != null)) return p;
        }
        catch (Exception) { }
        return new();
    }
    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FileName)!);
        File.WriteAllText(FileName + ".tmp", JsonSerializer.Serialize(this));
        File.Move(FileName + ".tmp", FileName, true);
    }
    const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public static bool AutoStart
    {
        get { using var key = Registry.CurrentUser.OpenSubKey(Run); return key?.GetValue("KeyFlip") != null; }
    }
    public static void SetStartup(bool start)
    {
        using var key = Registry.CurrentUser.CreateSubKey(Run);
        if (start) key.SetValue("KeyFlip", $"\"{Environment.ProcessPath}\" --tray");
        else key.DeleteValue("KeyFlip", false);
    }
}
