using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Diagnostics;using System.Threading;using System.Threading.Tasks;using System.Windows.Forms;
namespace Synkoz {
 public sealed class Cut36 {public string Source,Name;public double Begin,Length;public bool Video;}
 public static class Cuts36 {
  public static List<Cut36> Plan(Montage m,int segment=0){var jobs=new List<Cut36>();int n=0;foreach(var b in m.Blocks){
   if((segment!=0&&b.Segment!=segment)||string.IsNullOrEmpty(b.File)||b.Duration<=0)continue;
   int outputNumber=++n;string source=Store934.MediaPath(m.Folder,string.IsNullOrEmpty(b.RawFile)?b.File:b.RawFile);if(!File.Exists(source))continue;
   double begin=(b.Video?b.RawVideoZero:b.RawAudioZero)??b.MediaOffset939;double length=b.Duration;
   if(begin<0){length+=begin;begin=0;}if(b.RawDuration>0)length=Math.Min(length,b.RawDuration-begin);if(length<=0||double.IsNaN(length)||double.IsInfinity(length))continue;
   jobs.Add(new Cut36{Source=source,Begin=begin,Length=length,Video=b.Video,Name=string.Format("{0:D3}_Piste_{1:D2}_Segment_{2:D4}{3}",outputNumber,b.Track+1,b.Segment,b.Video?".mp4":".mp3")});
  }return jobs;}
  public static string NewFolder(string root){string path=Path.Combine(root,"Decoupes_"+DateTime.Now.ToString("yyyyMMdd_HHmmss"));int n=1;string basePath=path;while(Directory.Exists(path))path=basePath+"_"+n++;Directory.CreateDirectory(path);return path;}
  static bool Encode(Cut36 j,string path,bool gpu,CancellationToken token,Func<bool> abandon){string ff=gpu?Engine.EncodingFF("nvenc"):Engine.FF;
   string args="-nostdin -n -hide_banner -ss "+j.Begin.ToString("F9",Engine.Inv)+" -i "+Engine.Q(j.Source)+" -t "+j.Length.ToString("F9",Engine.Inv)+(j.Video?" -map 0:v:0 -map 0:a? "+(gpu?"-c:v h264_nvenc -preset p4 -rc vbr -cq 18 -b:v 0":"-c:v libx264 -preset ultrafast -crf 18")+" -c:a aac -b:a 192k -movflags +faststart":" -map 0:a:0 -c:a libmp3lame -q:a 2")+" "+Engine.Q(path);
   using(var p=new Process{StartInfo=new ProcessStartInfo(ff,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true}}){using(var log=new StreamWriter(path+(gpu?".gpu.log":".log"))){p.ErrorDataReceived+=(s,e)=>{if(e.Data!=null)lock(log)log.WriteLine(e.Data);};p.Start();p.BeginErrorReadLine();while(!p.WaitForExit(100)){if(token.IsCancellationRequested||(abandon!=null&&abandon())){try{p.Kill();}catch{}p.WaitForExit();throw new OperationCanceledException();}}p.WaitForExit();return p.ExitCode==0&&File.Exists(path)&&new FileInfo(path).Length>0;}}
  }
  public static int Run(List<Cut36> jobs,string folder,CancellationToken token,Action<string,int> progress,Func<bool> abandon=null){int done=0;var report=new List<string>{"Découpes sans effets, résolutions d'origine. Sources et projet inchangés."};foreach(var j in jobs){token.ThrowIfCancellationRequested();string dest=Path.Combine(folder,j.Name);progress(j.Name,100*done/Math.Max(1,jobs.Count));try{
    bool gpu=j.Video&&File.Exists(Engine.EncodingFF("nvenc"));bool ok=Encode(j,dest,gpu,token,abandon);if(!ok&&gpu){if(File.Exists(dest))File.Delete(dest);ok=Encode(j,dest,false,token,abandon);}if(!ok)throw new IOException("Encodage échoué");done++;report.Add(j.Name+" : début="+j.Begin.ToString("F6",Engine.Inv)+" durée="+j.Length.ToString("F6",Engine.Inv));
   }catch(OperationCanceledException){if(File.Exists(dest))File.Delete(dest);throw;}catch(Exception e){if(File.Exists(dest))File.Delete(dest);report.Add(j.Name+" : ÉCHEC "+e.Message);File.AppendAllText(Path.Combine(folder,"erreurs.log"),e+Environment.NewLine);}finally{File.WriteAllLines(Path.Combine(folder,"Decoupes.txt"),report);}}
   progress("Découpes terminées : "+done+" / "+jobs.Count,100);return done;
  }
 }
 public sealed partial class MontagePanel {
  async void CutAvailable36(){if(Current==null)return;var jobs=Cuts36.Plan(Current);if(jobs.Count==0){status.Text="Aucun média disponible à découper.";return;}using(var d=new FolderDialog08{SelectedPath=Current.Folder}){if(d.ShowDialog(FindForm())!=DialogResult.OK)return;string dest=Cuts36.NewFolder(d.SelectedPath);try{var job=new RenderJob941("Découper les médias disponibles");await job.Run((token,progress)=>Task.Run(()=>Cuts36.Run(jobs,dest,token,progress)));status.Text="Découpes : "+dest;}catch(Exception e){File.AppendAllText(Path.Combine(dest,"erreurs.log"),e.ToString());status.Text="Découpes : "+e.Message;}}}
 }
}
