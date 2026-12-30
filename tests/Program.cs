using KeyFlip;
using System.Text.Json;
using System.Text;
using static KeyFlip.Direction;
Console.OutputEncoding = Encoding.UTF8;
int count = 0;
void Check(string expected, string actual)
{
    if (expected != actual) throw new Exception($"Expected [{expected}] but got [{actual}]");
    count++;
}
string Flip(string s, Direction d = Auto, Options o = null) => Conversion.Flip(s, d, o ?? new()).Text;
var rows = JsonSerializer.Deserialize<string[][]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "keys.json")));
foreach (bool standard in new[] { false, true })
{
    var compat = new Options(standard);
    foreach (string key in new[] { "\\", "`" })
    {
        Check("پ", Flip(key, Auto, compat));
        Check("پ", Flip(key, ToPersian, compat));
        Check("پدر", Flip(key + "nv", Auto, compat));
        Check("False", Conversion.Flip(key, Auto, compat).Ambiguous.ToString());
    }
    Check("m", Flip("ئ", Auto, compat));
    Check("ئ", Flip("m", Auto, compat));
    Check("ئ", Flip("m", ToPersian, compat));
    Check("m", Flip("ئ", ToEnglish, compat));
    Check("مسئله", Flip("lsmgi", Auto, compat));
    Check("lsmgi", Flip("مسئله", Auto, compat));
    Check("پئپ", Flip("\\m`", Auto, compat));
    Check("s", Flip("س", Auto, compat));
    Check("س", Flip("s", Auto, compat));
    Check("ء", Flip("M", Auto, compat));
    Check("\\", Flip("پ", Auto, compat));
    Check("https://example.com ئ", Flip("https://example.com m", Auto, compat));
    var o = new Options(standard, false, PeAliases: false);
    var us = rows[0]; var fa = rows[standard ? 2 : 1];
    for (int i = 0; i < 96; i++)
    {
        if (i != 95) Check(fa[i], Flip(us[i], ToPersian, o));
        Check(us[Array.IndexOf(fa, fa[i])], Flip(fa[i], ToEnglish, o));
    }
    Console.WriteLine($"{(standard ? "Standard" : "Classic")}: 95 forward + 96 canonical reverse positions passed.");
    foreach (var (from, to) in new[] { ("sghl", "سلام"), ("sghl hdlhk", "سلام ایمان"), ("اثممخ", "hello") })
    {
        Check(to, Flip(from, Auto, o));
        Console.WriteLine($"{from} -> {to}");
    }
    string[] words = ("hello world keyboard today help morning good night friend tea phone book file open text " +
        "please welcome test apple window tree red green blue black white color time water mother father " +
        "family rain sky happy birthday home paper cat dog team work meeting love future yesterday tomorrow " +
        "computer mouse desk iran tehran english persian hello user space python quick brown fox jump run " +
        "key flip fast offline code word app screen chair air sun sea star moon ready text note food lunch " +
        "school learn write listen read name place start end english visit house keep go back nice day thank " +
        "you now new old message coffee music garden city street car bike train country bookshop store smile").Split(' ');
    string[] faWords = "سلام ایمان خوبی صبح شب دوست امروز فردا دیروز باران خانه کار زندگی زیبا کتاب زبان نرم افزار خوش دنیا کلید متن کلمه جمله شما ما من هوا وقت خیر خوب باشد دوست دارم دیدار خوشحال شهر ماشین زمین سبز ایران تهران پنجره رنگ سفر مدرسه خورشید ماه موسیقی گل پاییز تابستان زمستان بهار".Split();
    var random = new Random(953);
    for (int i = 0; i < 500; i++)
    {
        var set = i % 2 == 0 ? words : faWords;
        string sentence = string.Join(i % 3 == 0 ? "  " : " ", Enumerable.Range(0, random.Next(3, 14)).Select(_ => set[random.Next(set.Length)]));
        var input = i % 2 == 0 ? us : fa;
        var output = i % 2 == 0 ? fa : us;
        string expected = string.Concat(sentence.Select(c => output[Array.IndexOf(input, c.ToString())]));
        Check(expected, Flip(sentence, Auto, o));
        Check(sentence, Flip(expected, Auto, o));
    }
    Console.WriteLine("500 generated sentences checked in both directions.");
}
Check("سلام\r\n\r\n  ایمان\t🙂", Flip("sghl\r\n\r\n  hdlhk\t🙂"));
Check("سلام https://foo.com/a?q=1 test@example.org", Flip("sghl https://foo.com/a?q=1 test@example.org"));
Check("سلام 12.35", Flip("sghl 12.35", Auto, new(Numbers: true)));
Check("سلام ۱۲۳", Flip("sghl 123"));
Check("سلام Hello World KeyFlip Custom", Flip("sghl Hello World KeyFlip Custom", Auto, new(English: true, Words: "Custom")));
Check("True", Conversion.Flip("sghl سلام", Auto, new()).Ambiguous.ToString());
Check("True", Conversion.Flip("123", Auto, new()).Ambiguous.ToString());
Check("سلام سلام", Flip("sghl سلام", ToPersian));
Check("sghl sghl", Flip("sghl سلام", ToEnglish));
Check("", Flip(""));
Check("hello", Flip("اثممخ"));
Check("سلام", Flip("sghl"));
// Distinct single tokens derived independently from the reference positions.
string[] first = "book room key home coffee task work light night screen rain snow road tea air sun sea code note time data english mouse phone shop".Split();
string[] second = "board case desk light house line time room shop star day place page paper phone fall work code book view".Split();
foreach (var a in first)
    foreach (var b in second)
    {
        string example = a + b;
        var mapped = string.Concat(example.Select(c => c == 'm' ? "ئ" : rows[2][Array.IndexOf(rows[0], c.ToString())]));
        Check(mapped, Flip(example));
        Check(example, Flip(mapped));
    }
Console.WriteLine("500 generated single tokens checked in both directions.");
Check("a", Flip("ش", ToEnglish));
Check("B", Flip("\u200c", ToEnglish));
Check("R", Flip("ريال", ToEnglish, new Options(false)));
Check("$", Flip("ریال", ToEnglish));
Check("سلام ۱۲۳", Flip("sghl ۱۲۳", ToPersian, new Options(Numbers: true)));
Check("سلام\t🙂\n\n", Flip("sghl\t🙂\n\n"));
Check("سلام", Conversion.Analyze("sghl", new()).Direction == ToPersian ? Flip("sghl") : "");
var large = string.Concat(Enumerable.Repeat("sghl\n", 20000));
Check(string.Concat(Enumerable.Repeat("سلام\n", 20000)), Flip(large));
Console.WriteLine($"PASS: {count} assertions");
