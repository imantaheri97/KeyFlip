using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Automation;

namespace KeyFlip;

internal static class Ui
{
    public static SolidColorBrush Hex(string color) => new((Color)ColorConverter.ConvertFromString(color));
    public static Brush B(string name) => (Brush)Application.Current.Resources[name];
    public static void ColorsFor(bool dark)
    {
        void Color(string name, string light, string night) => Application.Current.Resources[name] = Hex(dark ? night : light);
        Color("Bg", "#F4F6FC", "#111524"); Color("Ink", "#192240", "#F4F5FF");
        Color("Muted", "#606B88", "#A8B1CA"); Color("Stroke", "#DEE3F1", "#343B54");
        Color("Card", "#FFFFFF", "#1E2439"); Color("Tint", "#EBEDFF", "#31355E");
        Color("Accent", "#5149E3", "#B2ADFF"); Color("Solid", "#574FEC", "#635CF1");
        Color("Hover", "#18605EBD", "#22C2C5FF"); Color("Green", "#0B886F", "#61DBBB");
        Color("Mint", "#E0F7F1", "#193F42"); Color("Red", "#BD3559", "#FF8EA7");
    }
    public static TextBlock T(string s, double size = 14, string color = "Ink", bool bold = false) =>
        new()
        {
            Text = s,
            FontFamily = (FontFamily)Application.Current.Resources["InterfaceFont"],
            FontSize = size < 20 ? size + 2 : size + 1,
            Foreground = B(color),
            FontWeight = FontWeights.Normal,
            VerticalAlignment = VerticalAlignment.Center
        };
    public static TextBlock Icon(string glyph, double size = 16, string color = "Muted")
    {
        var t = T(glyph, size, color);
        t.FontSize = size;
        t.FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");
        t.FlowDirection = FlowDirection.LeftToRight;
        return t;
    }
    public static StackPanel Row(params UIElement[] children)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        foreach (var c in children) panel.Children.Add(c);
        return panel;
    }
    public static Border Gap(double width = 10, double height = 1) => new() { Width = width, Height = height };
    public static Border Box(UIElement content, string color = "Card", double radius = 12, double padding = 0, bool line = false) =>
        new()
        {
            Child = content,
            Background = B(color),
            CornerRadius = new(radius),
            Padding = new(padding),
            BorderBrush = B("Stroke"),
            BorderThickness = new(line ? 1 : 0)
        };
    public static Button Btn(string name, string glyph, Action action, string kind = "", bool only = false)
    {
        string color = kind == "accent" ? "Accent" : kind == "main" ? "Card" : kind == "muted" ? "Muted" : "Ink";
        var icon = Icon(glyph, only ? 17 : 16, color);
        var text = T(name, kind == "main" ? 16 : 14, color, kind == "main" || kind == "accent");
        if (kind == "main") text.Foreground = icon.Foreground = Brushes.White;
        var btn = new Button { Content = only ? icon : glyph.Length > 0 ? Row(icon, Gap(8), text) : text };
        if (only) { btn.Padding = new(0); btn.Width = 38; btn.ToolTip = name; }
        if (kind == "main") { btn.Background = B("Solid"); btn.Height = 46; btn.Padding = new(28, 4, 28, 4); btn.Effect = Shadow(0.18); }
        if (kind == "line") { btn.Background = B("Card"); btn.BorderBrush = B("Stroke"); }
        if (kind == "accent") btn.Background = B("Tint");
        btn.Click += (_, _) => action();
        AutomationProperties.SetName(btn, name);
        return btn;
    }
    public static DropShadowEffect Shadow(double alpha = .07) => new() { Color = Color.FromRgb(37, 44, 117), BlurRadius = 20, Direction = 270, ShadowDepth = 5, Opacity = alpha };
    public static Grid GridOf(string rows, string cols)
    {
        GridLength Len(string s) => s == "*" ? new(1, GridUnitType.Star) : s == "a" ? GridLength.Auto : new(double.Parse(s));
        var g = new Grid();
        foreach (var s in rows.Split()) g.RowDefinitions.Add(new() { Height = Len(s) });
        foreach (var s in cols.Split()) g.ColumnDefinitions.Add(new() { Width = Len(s) });
        return g;
    }
    public static void Place(this Grid g, UIElement c, int row = 0, int col = 0, int span = 1)
    { Grid.SetRow(c, row); Grid.SetColumn(c, col); Grid.SetColumnSpan(c, span); g.Children.Add(c); }
    public static void Fade(FrameworkElement element)
    {
#if !CAPTURE
        if (SystemParameters.ClientAreaAnimation) element.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(.25, 1, TimeSpan.FromMilliseconds(210)));
#endif
    }
    public static UIElement KeyArt()
    {
        var canvas = new Canvas { Width = 244, Height = 116, FlowDirection = FlowDirection.LeftToRight };
        void Draw(UIElement child, double x, double y)
        { Canvas.SetLeft(child, x); Canvas.SetTop(child, y); canvas.Children.Add(child); }
        void Key(string s, bool purple, double x, double y, double angle)
        {
            var g = new Grid { Width = 72, Height = 77, RenderTransformOrigin = new(.5, .5), RenderTransform = new RotateTransform(angle), Effect = Shadow(.17) };
            var side = new Border { Background = Hex(purple ? "#443ABA" : "#C0C7E9"), CornerRadius = new(19) };
            var face = new Border
            {
                Background = new LinearGradientBrush(purple ? Color.FromRgb(135, 130, 255) : Colors.White,
                purple ? Color.FromRgb(84, 74, 236) : Color.FromRgb(232, 235, 255), 70),
                CornerRadius = new(18),
                Margin = new(1, 0, 1, 8),
                BorderThickness = new(1.6),
                BorderBrush = Hex(purple ? "#A59DFF" : "#FFFFFF")
            };
            var label = T(s, purple ? 42 : 40, "Ink", true); label.Foreground = purple ? Brushes.White : Hex("#534Ce1");
            label.HorizontalAlignment = HorizontalAlignment.Center; label.Margin = new(0, 0, 0, 7);
            g.Children.Add(side); g.Children.Add(face); g.Children.Add(label); Draw(g, x, y);
        }
        void Shape(string path, double x, double y, string color, bool filled = false)
        {
            Draw(new Path
            {
                Data = Geometry.Parse(path),
                Fill = filled ? Hex(color) : null,
                Stroke = Hex(color),
                StrokeThickness = 1.8,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round
            }, x, y);
        }
        Shape("M0,19 Q22,-6 54,9 M45,0 L55,9 L43,13", 79, 6, "#9694F8");
        Shape("M0,19 Q22,-6 54,9 M45,0 L55,9 L43,13", 0, 0, "#9694F8");
        canvas.Children[^1].RenderTransform = new MatrixTransform(-1, 0, 0, -1, 165, 110);
        Key("A", false, 40, 23, -12); Key("ف", true, 132, 18, 11);
        const string star = "M0,8 Q7,7 8,0 Q9,7 16,8 Q9,9 8,16 Q7,9 0,8";
        Shape(star, 12, 23, "#8A81FF", true); Shape(star, 213, 67, "#5AC4B4", true);
        Draw(new Ellipse { Width = 6, Height = 6, Fill = Hex("#BDB7FF") }, 204, 12);
        Draw(new Ellipse { Width = 5, Height = 5, Fill = Hex("#65D5C8") }, 26, 81);
        return new Viewbox { Child = canvas, Height = 108 };
    }
}
