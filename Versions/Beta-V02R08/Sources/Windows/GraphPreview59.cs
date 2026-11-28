using System;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace UrbanKaoz.DisplayRecorder {
 internal sealed partial class Surface {
  internal bool GraphMode59;
  internal string GraphName59="NONE";
  readonly byte[] graphA59=new byte[128],graphB59=new byte[128];
  int graphNote59=-1,graphStart59=-1;
  internal bool AcceptGraph59(string packet){
   var p=packet.Split(',');int note,start;if(p.Length!=6||p[0]!="GRAPH59"||p[4].Length!=256||p[5].Length!=256||!int.TryParse(p[2],out note)||!int.TryParse(p[3],out start))return false;
   var a=new byte[128];var b=new byte[128];try{for(int i=0;i<128;i++){a[i]=Convert.ToByte(p[4].Substring(i*2,2),16);b[i]=Convert.ToByte(p[5].Substring(i*2,2),16);if((a[i]>63&&a[i]!=255)||(b[i]>63&&b[i]!=255))return false;}}catch(FormatException){return false;}
   Array.Copy(a,graphA59,128);Array.Copy(b,graphB59,128);GraphName59=p[1];graphNote59=note;graphStart59=start;Invalidate();return true;
  }
  internal Bitmap GraphBitmap59(){var bmp=new Bitmap(128,64);using(var g=Graphics.FromImage(bmp)){g.Clear(Color.Black);g.SmoothingMode=SmoothingMode.None;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;using(var f=new Font("Arial",8,GraphicsUnit.Pixel))g.DrawString(GraphName59=="NONE"?"QV ENV / LFO / ROL":GraphName59,f,Brushes.White,1,0);
   if(GraphName59!="NONE"){
    for(int i=1;i<128;i++){if(graphA59[i]<64&&graphA59[i-1]<64)g.DrawLine(Pens.White,i-1,graphA59[i-1],i,graphA59[i]);if(graphB59[i]<64&&graphB59[i-1]<64&&i%4<2)g.DrawLine(Pens.White,i-1,graphB59[i-1],i,graphB59[i]);}
    if(graphNote59>=0&&graphNote59<128)g.DrawLine(Pens.White,graphNote59,56,graphNote59,63);if(graphStart59>=0&&graphStart59<128)g.DrawRectangle(Pens.White,graphStart59,60,2,2);
   }}return bmp;
  }
  void PaintGraph59(Graphics g){using(var bmp=GraphBitmap59()){g.FillRectangle(Brushes.Black,558,108,680,195);var old=g.InterpolationMode;g.InterpolationMode=InterpolationMode.NearestNeighbor;g.DrawImage(bmp,new Rectangle(700,109,384,192),0,0,128,64,GraphicsUnit.Pixel);g.InterpolationMode=old;}}
 }
}
