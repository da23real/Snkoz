using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Synkoz {
 public sealed partial class MontagePanel {
  sealed class ThumbA01 {public double Time;public Bitmap Image;}
  readonly Dictionary<string,List<ThumbA01>> thumbsA01=new Dictionary<string,List<ThumbA01>>(StringComparer.OrdinalIgnoreCase);
  readonly HashSet<string> thumbsPendingA01=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  readonly CheckBox showThumbsA01=new CheckBox{Text="Vignettes",Checked=false,AutoSize=true};CancellationTokenSource thumbsCancelA01=new CancellationTokenSource();int thumbGenerationA01;
  void ResetThumbsA01(){CancelVideo28();errors28.Clear();wavesR7.Clear();wavesPendingR7.Clear();++thumbGenerationA01;thumbsCancelA01.Cancel();thumbsCancelA01.Dispose();thumbsCancelA01=new CancellationTokenSource();foreach(var list in thumbsA01.Values)foreach(var t in list)t.Image.Dispose();thumbsA01.Clear();thumbsPendingA01.Clear();}
  string ThumbFileA01(MediaBlock b){return string.IsNullOrEmpty(b.RawFile)?b.File:b.RawFile;}
  static List<ThumbA01> ReadThumbsA01(string path,int cap,CancellationToken token,double[] sampleTimes=null,string cacheRoot=null){var result=new List<ThumbA01>();token.ThrowIfCancellationRequested();bool single=cap==1&&sampleTimes!=null&&sampleTimes.Length==1;double step=single?2:Math.Max(2,Engine.ProbeMedia(path).Duration/Math.Max(1,cap-1));string filter="select='isnan(prev_selected_t)+gte(t-prev_selected_t,"+step.ToString("F6",Engine.Inv)+")',scale=96:54:force_original_aspect_ratio=decrease,pad=96:54:(ow-iw)/2:(oh-ih)/2,format=bgra,showinfo";
   string filterPath=null;try{if(sampleTimes!=null&&!single){filter="select='isnan(prev_selected_t)"+BalancedSelectR12(sampleTimes.Where(t=>t>0).Select(t=>"gte(t,"+t.ToString("F6",Engine.Inv)+")*lt(prev_selected_t,"+t.ToString("F6",Engine.Inv)+")").ToArray())+"',scale=96:54:force_original_aspect_ratio=decrease,pad=96:54:(ow-iw)/2:(oh-ih)/2,format=bgra,showinfo";Directory.CreateDirectory(cacheRoot);filterPath=Path.Combine(cacheRoot,Guid.NewGuid().ToString("N")+".filter");File.WriteAllText(filterPath,filter);}using(var p=Engine.Create(Engine.FF,"-hide_banner -loglevel info "+(single?"-threads 1 -filter_threads 1 -ss "+sampleTimes[0].ToString("F6",Engine.Inv)+" ":"")+"-i "+Engine.Q(path)+" -an "+(filterPath==null?"-vf "+Engine.Q(filter):"-/filter:v "+Engine.Q(filterPath))+" -fps_mode passthrough -frames:v "+cap+" -pix_fmt bgra -f rawvideo pipe:1")){p.Start();var errors=p.StandardError.ReadToEndAsync();using(token.Register(()=>{try{p.Kill();}catch{}}))using(var buffer=new MemoryStream()){p.StandardOutput.BaseStream.CopyTo(buffer);p.WaitForExit();token.ThrowIfCancellationRequested();string log=errors.GetAwaiter().GetResult();if(p.ExitCode!=0)throw new Exception("Décodage impossible : "+log.Substring(Math.Max(0,log.Length-2400)));var times=Regex.Matches(log,@"\bn:\s*\d+\s+pts:\s*-?\d+\s+pts_time:([-+0-9.eE]+)").Cast<Match>().Select(m=>double.Parse(m.Groups[1].Value,Engine.Inv)).ToArray();byte[] data=buffer.ToArray();int size=96*54*4,count=data.Length/size;if(times.Length<count)throw new Exception("Horodatages manquants");try{for(int i=0;i<count;i++){var image=new Bitmap(96,54,PixelFormat.Format32bppArgb);var bits=image.LockBits(new Rectangle(0,0,96,54),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);try{Marshal.Copy(data,i*size,bits.Scan0,size);}finally{image.UnlockBits(bits);}result.Add(new ThumbA01{Time=times[i],Image=image});}}catch{foreach(var t in result)t.Image.Dispose();throw;}}}return result;}finally{if(filterPath!=null&&File.Exists(filterPath))File.Delete(filterPath);}
  }

 }
}
