// Compiled only with -p:Capture=true. Render the real WPF tree with synthetic inputs.
using System.IO;
using System.Windows.Media.Imaging;

namespace KeyFlip;
internal sealed partial class Main
{
    internal void Capture(string directory)
    {
        Directory.CreateDirectory(directory);
        foreach (var (name,en,dark) in new[]{("light",false,false),("dark",false,true),("english",true,false)})
        {
            p.En=en; p.Dark=dark;
            Build();
            input.Text=en ? "اثممخ صخقمی!" : "sghl hdlhk!\r\nhlv,c phgj o,fi?";
            ConvertText();
            var root=(FrameworkElement)Content;
            root.Measure(new Size(Width,Height));
            root.Arrange(new Rect(0,0,Width,Height));
            root.UpdateLayout();
            var bitmap=new RenderTargetBitmap(1440,921,144,144,PixelFormats.Pbgra32);
            bitmap.Render(root);
            var encoder=new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using var file=File.Create(Path.Combine(directory,name+".png"));
            encoder.Save(file);
        }
        tray.Dispose();appIcon.Dispose();
    }
}
