using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace KeyFlip;

// The clipboard stays locked across the version check and each write.
// Clipboard data is never read for input. Only the focused UIA selection is converted.
internal static class Paste
{
    [DllImport("user32")] static extern bool OpenClipboard(nint owner);
    [DllImport("user32")] static extern bool CloseClipboard();
    [DllImport("user32")] static extern nint GetClipboardOwner();
    [DllImport("user32")] static extern uint GetClipboardSequenceNumber();
    [DllImport("user32")] static extern bool EmptyClipboard();
    [DllImport("user32")] static extern uint EnumClipboardFormats(uint previous);
    [DllImport("user32")] static extern nint GetClipboardData(uint format);
    [DllImport("user32")] static extern nint SetClipboardData(uint format, nint value);
    [DllImport("user32", CharSet = CharSet.Unicode)] static extern uint RegisterClipboardFormat(string format);
    [DllImport("ole32")] static extern nint OleDuplicateData(nint data, uint format, uint flags);
    [DllImport("kernel32")] static extern nint GlobalAlloc(uint flags, nuint size);
    [DllImport("kernel32")] static extern nint GlobalFree(nint data);
    [DllImport("kernel32")] static extern nint GlobalLock(nint data);
    [DllImport("kernel32")] static extern bool GlobalUnlock(nint data);
    [DllImport("gdi32")] static extern bool DeleteObject(nint data);
    [DllImport("gdi32")] static extern bool DeleteEnhMetaFile(nint data);
    [DllImport("user32")] static extern uint SendInput(uint count, Input[] input, int size);
    [StructLayout(LayoutKind.Explicit, Size = 40)]
    struct Input
    {
        [FieldOffset(0)] public uint type;
        [FieldOffset(8)] public ushort key;

        [FieldOffset(12)] public uint flags;
        public Input(ushort k, bool up)
        {
            type = 1; key = k; flags = up ? 2u : 0;
        }
    }
    static nint Allocate(byte[] bytes)
    {
        nint mem = GlobalAlloc(0x42, (nuint)bytes.Length);
        nint addr = GlobalLock(mem);
        if (addr == 0) { GlobalFree(mem); return 0; }
        Marshal.Copy(bytes, 0, addr, bytes.Length);
        GlobalUnlock(mem);
        return mem;
    }
    static bool Put(uint format, byte[] buffer)
    {
        var handle = Allocate(buffer);
        if (handle == 0) return false;
        if (SetClipboardData(format, handle) != 0) return true;
        GlobalFree(handle);
        return false;
    }
    sealed class Snapshot : IDisposable
    {
        readonly Dictionary<uint, nint> copies = new();
        public bool Capture()
        {
            for (uint f = EnumClipboardFormats(0); f != 0; f = EnumClipboardFormats(f))
            {
                // Refuse private handles, owner-display and legacy metafile pictures.
                if (f is 3 or 0x80 or 0x83 or >= 0x200 and <= 0x3ff) return Fail("Private " + f);
                var data = GetClipboardData(f);
                if (data == 0) return Fail("Read " + f);
                var copy = OleDuplicateData(data, f, 0);
                if (copy == 0) return Fail("Duplicate " + f);
                copies.Add(f, copy);
            }
            return true;
        }
        public bool Restore()
        {
            if (!EmptyClipboard()) return false;
            foreach (var (f, data) in copies)
                if (SetClipboardData(f, data) != 0) copies[f] = 0;
            return System.Linq.Enumerable.All(copies.Values, h => h == 0);
        }
        public void Dispose()
        {
            foreach (var (f, h) in copies)
                if (h != 0)
                {
                    if (f is 2 or 9 or 0x82) DeleteObject(h);
                    else if (f is 14 or 0x8e) DeleteEnhMetaFile(h);
                    else GlobalFree(h);
                }
        }
    }
    static async Task<bool> Open(nint owner)
    {
        for (int i = 0; i < 25; i++)
        {
            if (OpenClipboard(owner)) return true;
            await Task.Delay(20);
        }
        return false;
    }
    public static string Error { get; private set; } = "";
    static bool Fail(string reason) { Error = reason; return false; }
    public static async Task<bool> Replace(nint owner, string value, Func<bool> valid)
    {
        Error = "";
        if (value.Length == 0 || value.Contains('\0')) return false;
        using var original = new Snapshot();
        uint before = GetClipboardSequenceNumber();
        if (!await Open(owner)) return Fail("Busy");
        uint version;
        try
        {
            if (before != GetClipboardSequenceNumber()) return Fail("Changed");
            if (!original.Capture()) return false;
            if (before != GetClipboardSequenceNumber()) return Fail("Rendered");
            if (!EmptyClipboard()) return Fail("Empty");
            if (!Put(RegisterClipboardFormat("ExcludeClipboardContentFromMonitorProcessing"), new byte[4]) ||
               !Put(RegisterClipboardFormat("CanUploadToCloudClipboard"), new byte[4]) ||
               !Put(13, Encoding.Unicode.GetBytes(value + "\0")))
            {
                original.Restore(); return Fail("Write");
            }

        }
        finally { CloseClipboard(); }
        // Windows synthesizes additional formats when CloseClipboard runs.
        version = GetClipboardSequenceNumber();
        if (GetClipboardOwner() != owner) return Fail("Changed");
        bool sent = false;
        try
        {
            Input[] paste = [new(17, false), new(86, false), new(86, true), new(17, true)];
            if (!valid()) return Fail("Focus");
            if (GetClipboardSequenceNumber() != version || GetClipboardOwner() != owner) return Fail("Race");
            sent = SendInput(4, paste, 40) == 4;
            if (sent) await Task.Delay(420);
        }
        finally
        {
            if (await Open(owner))
            {
                try
                {
                    if (GetClipboardOwner() == owner && version == GetClipboardSequenceNumber() && !original.Restore())
                        throw new InvalidOperationException("Clipboard restore");
                }
                finally { CloseClipboard(); }
            }
            else throw new InvalidOperationException("Clipboard busy");
        }
        return sent;
    }
}
