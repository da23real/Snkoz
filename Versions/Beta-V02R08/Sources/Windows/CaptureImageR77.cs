using System;using System.Drawing;using System.Text.RegularExpressions;
namespace Synkoz {
 internal static class CaptureImageR77 {
  static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Capture,Dimensions> dimensions=new System.Runtime.CompilerServices.ConditionalWeakTable<Capture,Dimensions>();
  sealed class Dimensions{internal int Width,Height;}
  internal static void Observe(Capture c,string line){if(!c.Track.LivePreviewR77||!line.Contains("Parsed_showinfo"))return;var m=Regex.Match(line,@"\bs:(\d+)x(\d+)\b");int w,h;if(m.Success&&int.TryParse(m.Groups[1].Value,out w)&&int.TryParse(m.Groups[2].Value,out h)&&w>0&&h>0){var d=dimensions.GetOrCreateValue(c);d.Width=w;d.Height=h;}}
  internal static Bitmap Read(Capture c){using(var image=c.Image()){if(image==null)return null;Dimensions d;if(!dimensions.TryGetValue(c,out d)||d.Width<1||d.Height<1)return new Bitmap(image);double scale=Math.Min(image.Width/(double)d.Width,image.Height/(double)d.Height);int w=Math.Max(1,Math.Min(image.Width,(int)Math.Round(d.Width*scale))),h=Math.Max(1,Math.Min(image.Height,(int)Math.Round(d.Height*scale)));return image.Clone(new Rectangle((image.Width-w)/2,(image.Height-h)/2,w,h),System.Drawing.Imaging.PixelFormat.Format32bppArgb);}}
 }
}
