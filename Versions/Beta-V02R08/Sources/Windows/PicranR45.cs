using System;using System.IO;using System.Linq;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;using System.Threading;using System.Threading.Tasks;using UrbanKaoz.DisplayRecorder;
namespace Synkoz {
 public sealed partial class Track {public bool CalculateAfterTransferR45;public int PicranFpsR45=10;public int PicranSkinR65;public bool PicranCleanR65;}
 public static class PicranR45 {
  public static bool Is(Track t){return t!=null&&t.Video!=null&&!string.IsNullOrEmpty(t.Video.TextSource);}
  public static string Output(string log){return Path.ChangeExtension(log,".mp4");}
  public static void CloseCapture(Capture c){
   lock(c.Gate){
    if(c.Closed)return;if(c.PreviewOnly){c.Closed=true;return;}
    long end=Math.Max(c.TextLast201,(long)Math.Max(1,((c.StopRequested?c.TextEnd935:Engine.Epoch())-c.EpochBase)*1000));
    c.Duration=end/1000.0;
    if(c.TextLog!=null){c.TextLog.WriteLine(end.ToString("D10")+"|END831");c.TextLog.Dispose();c.TextLog=null;}
    c.Closed=true;c.Valid=false;c.PrepareStageR4="Journal Raspberry écran prêt · calcul manuel";c.PreparePercentR4=100;
   }
  }
  // A single encoder, a single cached frame; MP4 has no classic AVI 2 GB index ceiling.
  public static void Render(string log,string output,string screen,int fps,CancellationToken cancel,Action<string,int> progress,int scale=1,int outputHeight=0,int skin=0,bool clean=false,Action<string> warning=null){
   if(!Enum.IsDefined(typeof(DisplaySkin),skin))throw new ArgumentOutOfRangeException("skin");
   if(fps<1||fps>60)throw new ArgumentOutOfRangeException("fps");
   bool ep=screen=="EP";int width=(ep?640:1280)*Math.Max(1,Math.Min(3,scale)),height=(ep?240:120)*Math.Max(1,Math.Min(3,scale));
   if(outputHeight>0){height=outputHeight;width=ep?height*8/3:height*32/3;if(width%2!=0||height%2!=0||height<60||height>720)throw new ArgumentException("Résolution écran invalide.");}
   long duration=Recording.Duration(log),total=Math.Max(1,(long)Math.Ceiling(duration*fps/1000.0));
   string temp=output+".calcul.mp4",journal=output+".log";
   // Re-running replaces only the requested derived movie, never its event log.
   string args="-hide_banner -loglevel warning -y -f rawvideo -pixel_format bgr24 -video_size "+width+"x"+height+" -framerate "+fps+" -i pipe:0 -an -c:v libx264 -preset veryfast -crf 18 -pix_fmt yuv420p -movflags +faststart "+Engine.Q(temp);
   try{using(var p=Engine.Create(Engine.FF,args)){
    p.Start();var errors=p.StandardError.ReadToEndAsync();var stdout=p.StandardOutput.ReadToEndAsync();
    using(cancel.Register(()=>{try{if(!p.HasExited)p.Kill();}catch{}})){
     try{var state=new CaptureState();string signature=null;byte[] pixels=null;
      using(var events=Recording.Events(log).GetEnumerator()){
       bool next=events.MoveNext();for(long i=0;i<total;i++){
        cancel.ThrowIfCancellationRequested();while(next&&events.Current.Time<=i*1000/fps){state.Apply(events.Current.Packet);next=events.MoveNext();}
        string current=ep?string.Join("\n",state.Screens.Lines[0]):string.Join("\n",state.Screens.Lines.Skip(1).SelectMany(x=>x));
        current+="|"+string.Join(";",state.Screens.Glyphs.OrderBy(x=>x.Key).Select(x=>((int)x.Key)+":"+BitConverter.ToString(x.Value)));if(current!=signature){using(var frame=ep?LcdRenderer.RenderSingle(state.Screens.Lines[0],20,width,height,(DisplaySkin)skin,true,state.Screens.Glyphs,clean):LcdRenderer.RenderStrip(state.Screens,width,height,(DisplaySkin)skin,true,clean)){
         var data=frame.LockBits(new Rectangle(0,0,width,height),ImageLockMode.ReadOnly,PixelFormat.Format24bppRgb);
         try{pixels=new byte[width*height*3];for(int y=0;y<height;y++)Marshal.Copy(IntPtr.Add(data.Scan0,y*data.Stride),pixels,y*width*3,width*3);}finally{frame.UnlockBits(data);}
        }signature=current;}
        p.StandardInput.BaseStream.Write(pixels,0,pixels.Length);
        if(i%fps==0)progress(Path.GetFileName(output),Math.Min(99,(int)(i*100/total)));
       }
      }
      p.StandardInput.Close();while(!p.WaitForExit(100))cancel.ThrowIfCancellationRequested();cancel.ThrowIfCancellationRequested();
      Task.WaitAll(errors,stdout);File.WriteAllText(journal,errors.Result);if(p.ExitCode!=0)throw new IOException("Calcul Raspberry écran échoué : "+errors.Result);
     }catch{try{if(!p.HasExited)p.Kill();p.WaitForExit();}catch{}try{File.WriteAllText(journal,errors.GetAwaiter().GetResult());}catch{}cancel.ThrowIfCancellationRequested();throw;}
    }
   }
   var info=Engine.ProbeMedia(temp);MediaDurationR02.Check(output,info,total/(double)fps,true,false,Math.Max(.05,2.0/fps),journal,warning);
   if(File.Exists(output))File.Replace(temp,output,null);else File.Move(temp,output);progress(Path.GetFileName(output),100);
   }catch(Exception ex){File.AppendAllText(journal,Environment.NewLine+ex);throw;}finally{if(File.Exists(temp))File.Delete(temp);}
  }
 }
}
