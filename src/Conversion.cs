using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace KeyFlip;

public enum Direction { Auto, ToPersian, ToEnglish }
public record Options(bool Standard = true, bool Links = true, bool Numbers = false,
                      bool English = false, string Words = "", bool PeAliases = true);
public record Result(string Text, Direction Direction, bool Ambiguous, int Latin, int Persian);

public static class Conversion
{
    // US scan-code order, followed by the same positions with Shift.
    public const string Us = "`1234567890-=qwertyuiop[]\\asdfghjkl;'zxcvbnm,./ " +
                             "~!@#$%^&*()_+QWERTYUIOP{}|ASDFGHJKL:\"ZXCVBNM<>?";
    const string Fa = "÷1234567890-=ضصثقفغعهخحجچپشسیبلاتنمکگظطزرذدئو./ " +
                      "×!@#$%^&*)(_+ًٌٍ\uFFFF،؛,][\\}{|َُِّۀآـ«»:\"ةيژؤإأء<>؟";
    const string Standard = "\u200d۱۲۳۴۵۶۷۸۹۰-=ضصثقفغعهخحجچ\\شسیبلاتنمکگظطزرذدپو./ " +
                            "\u200d!٬٫\uFFFF٪×،*)(ـ+ًٌٍَُِّْ][}{|ؤئيإأآة»«:؛كطژٰ\u200cٔء><؟";
    sealed class Map
    {
        public readonly Dictionary<char, string> Forward = new();
        public readonly Dictionary<char, char> Back = new();
        public readonly string Rial;
        public Map(string layout, string rial)
        {
            Rial = rial;
            if (layout.Length != Us.Length) throw new InvalidOperationException();
            for (int i = 0; i < Us.Length; i++)
            {
                char c = layout[i];
                Forward.Add(Us[i], c == '\uFFFF' ? rial : c.ToString());
                if (c != '\uFFFF') Back.TryAdd(c, Us[i]);
            }
        }
    }
    static readonly Map Classic = new(Fa, "ريال"), Modern = new(Standard, "ریال");
    static readonly Regex Web = Pattern(@"(?:https?://|ftp://|www\.)[^\s<>""“”]+|[a-z0-9._%+\-]+@(?:[a-z0-9\-]+\.)+[a-z]{2,}|(?:[a-z0-9\-]+\.)+[a-z]{2,}(?:/[^\s<>""“”]*)?");
    static readonly Regex Num = Pattern(@"\p{Nd}+(?:[.,:/\-٬٫]\p{Nd}+)*");
    static readonly Regex Word = Pattern(@"[a-z]+(?:['\-][a-z]+)*");
    static Regex Pattern(string pattern) => new(pattern, RegexOptions.NonBacktracking |
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    static readonly HashSet<string> Common = new(("a an the and or on for this that is are am was were " +
        "be been of at have has in to from with my your as can will you we i me he she it they us all do " +
        "how what when where why who good morning night day today tomorrow time no yes not ok test hello hi " +
        "world welcome thank thanks please help here there text file copy paste new open close save send name " +
        "email link address phone work team meeting project code app home page data user keyboard language " +
        "change error message password windows microsoft office excel word telegram chrome google gmail github " +
        "keyflip openai chatgpt python javascript english persian iran tehran new york love happy birthday best " +
        "regards dear friend see soon later call free download install version update online offline").Split(' '),
        StringComparer.OrdinalIgnoreCase);

    public static Result Flip(string input, Direction mode, Options opt) => Process(input, mode, opt, false);
    public static Result Analyze(string input, Options opt) => Process(input, Direction.Auto, opt, true);
    static Result Process(string input, Direction mode, Options opt, bool detectOnly)
    {
        Map map = opt.Standard ? Modern : Classic;
        var skip = new bool[input.Length];
        void Protect(Regex rx, HashSet<string>? custom = null)
        {
            foreach (var m in rx.EnumerateMatches(input))
            {
                if (custom != null)
                {
                    var token = input.Substring(m.Index, m.Length);
                    if (!Common.Contains(token) && !custom.Contains(token)) continue;
                }
                Array.Fill(skip, true, m.Index, m.Length);
            }
        }
        if (opt.Links) Protect(Web);
        if (opt.Numbers) Protect(Num);
        if (opt.English)
            Protect(Word, new HashSet<string>(opt.Words.Split(new[] { ' ', ',', '\n', '\r', ';' }, StringSplitOptions.RemoveEmptyEntries), StringComparer.OrdinalIgnoreCase));
        int en = 0, fa = 0, usOnly = 0, faOnly = 0;
        for (int i = 0; i < input.Length; i++)
        {
            if (skip[i]) continue;
            char c = input[i];
            if (char.IsAsciiLetter(c)) en++;
            else if (c is >= '\u0600' and <= '\u06ff' && char.IsLetter(c)) fa++;
            else if (map.Back.ContainsKey(c) && !map.Forward.ContainsKey(c)) faOnly++;
            else if (map.Forward.ContainsKey(c) && !map.Back.ContainsKey(c)) usOnly++;
        }
        var dir = mode != Direction.Auto ? mode :
            (fa > en || (fa == en && faOnly > usOnly)) ? Direction.ToEnglish : Direction.ToPersian;
        bool onlyPeKeys = opt.PeAliases && input.Trim() is "\\" or "`";
        bool ambiguous = (fa > 0 && en > 0) || (fa + en == 0 && !onlyPeKeys);
        if (detectOnly) return new("", dir, ambiguous, en, fa);
        var output = new StringBuilder(input.Length);
        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];
            if (skip[i]) { output.Append(c); continue; }
            if (dir == Direction.ToPersian)
            {
                if (opt.PeAliases && c is '\\' or '`') output.Append('پ');
                else if (opt.PeAliases && c == 'm') output.Append('ئ');
                else if (map.Forward.TryGetValue(c, out var value)) output.Append(value);
                else output.Append(c);
            }
            else if (opt.PeAliases && c == 'ئ') output.Append('m');
            else if (opt.PeAliases && c == 'پ') output.Append('\\');
            else if (c == 'ر' && input.AsSpan(i).StartsWith(map.Rial, StringComparison.Ordinal))
            {
                output.Append(opt.Standard ? '$' : 'R');
                i += map.Rial.Length - 1;
            }
            else output.Append(map.Back.GetValueOrDefault(c, c));
        }
        return new(output.ToString(), dir, ambiguous, en, fa);
    }
}
