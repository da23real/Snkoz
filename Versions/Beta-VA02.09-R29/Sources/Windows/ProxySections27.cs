using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
namespace Synkoz {
 public sealed partial class Montage {
  internal double[] Grid27;
  internal Dictionary<string,ProxyParts27> Parts27;
 }
 public sealed class ProxyParts27 {
  internal string Folder;public string[] Files;
  public double[] Starts;
  public double Duration;
  internal bool Valid(string path){
   if(Files==null||Starts==null||Files.Length==0||Files.Length!=Starts.Length||Starts[0]!=0||!(Duration>0))return false;
   for(int i=0;i<Files.Length;i++){
    if(i>0&&!(Starts[i]>Starts[i-1])||!(Starts[i]<Duration)||string.IsNullOrEmpty(Files[i])||Path.GetFileName(Files[i])!=Files[i]||!Files[i].EndsWith(".mkv")||!File.Exists(Path.Combine(Path.GetDirectoryName(path),Files[i])))return false;
   }return true;
  }
 }
 public static partial class ProxyR29 {
  internal static ProxyParts27 ReadParts27(string path){
   if(!File.Exists(path+".parts.json"))return null;
   try{var meta=Store934.Load<ProxyParts27>(path+".parts.json");if(meta.Valid(path))return meta;}catch(Exception e){LogR9.Write(e.ToString());}
   return null;
  }
  internal static double[] Cuts27(Montage m,string source,double length){
   var cuts=new SortedSet<double>{0};
   foreach(var b in Enumerable.Range(0,m.Tracks.Count).SelectMany(track=>PrerollR4.Blocks(m,track,true)).Where(b=>b.Video&&!string.IsNullOrEmpty(b.File)&&string.Equals(Store934.MediaPath(m.Folder,b.File),source,StringComparison.OrdinalIgnoreCase))){
    double shift=m.Tracks[b.Track].Fx.Shift,zero=b.RawVideoZero??0;
    foreach(double t in m.Grid27){
     double local=t-b.Start-shift;
     if(local<0||local>b.Duration)continue;
     double cut=Math.Round((local+zero)*30)/30;
     if(cut>.001&&cut<length-.034)cuts.Add(cut);
    }
   }
   return cuts.ToArray();
  }
  internal static void GenerateParts27(Montage m,string source,int height,double length,string path,CancellationToken token,Action<int> progress,string journal){
   var cuts=Cuts27(m,source,length);var previous=ReadParts27(path);
   if(previous!=null&&previous.Starts.SequenceEqual(cuts)){progress(100);return;}
   var parts=new ProxyParts27{Files=new string[cuts.Length],Starts=cuts,Duration=length};
   var folder=Path.GetDirectoryName(path);Directory.CreateDirectory(folder);
   for(int i=0;i<cuts.Length;i++){
    token.ThrowIfCancellationRequested();
    double from=cuts[i],duration=(i+1<cuts.Length?cuts[i+1]:length)-from;
    string name=Path.GetFileNameWithoutExtension(path)+"-"+Math.Round(from*30)+"-"+Math.Round(duration*30)+".mkv";
    parts.Files[i]=name;string file=Path.Combine(folder,name);
    if(!File.Exists(file)){
     string temp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".mkv");
     try{
      RenderRangeR3.Run("-v error -y -ss "+from.ToString("R",Engine.Inv)+" -i "+Engine.Q(source)+" -t "+duration.ToString("R",Engine.Inv)+" -map 0:v:0 -an -sn -dn -map_metadata -1 -vf "+Engine.Q("setpts=PTS-STARTPTS,scale=-2:min(ih\\,"+height+"),fps=30,format=bgra")+" -c:v ffv1 -level 3 -g 1 -threads 2 "+Engine.Q(temp),token,sec=>progress(Math.Min(99,(int)((from+sec)*100/length))));
      token.ThrowIfCancellationRequested();
      MediaDurationR02.Check(name,Engine.ProbeMedia(temp),duration,true,false,.08,journal);
      File.Move(temp,file);
     }finally{if(File.Exists(temp))File.Delete(temp);}
    }
    progress((int)((from+duration)*100/length));
   }
   token.ThrowIfCancellationRequested();if(PathFor(m,source,height)!=path)throw new IOException("Source modifiée pendant la préparation.");
   Store934.Save(path+".parts.json",parts);
  }
  internal static string Resolve27(Montage m,int track,string source,ref double offset){
   ProxyParts27 parts;string key=Key(m.Tracks[track].SourceKey15,source);
   if(m.Parts27!=null&&m.Parts27.TryGetValue(key,out parts)&&offset>=0&&offset<parts.Duration){
    int i=Array.BinarySearch(parts.Starts,offset);if(i<0)i=~i-1;
    string file=Path.Combine(parts.Folder,parts.Files[i]);
    if(File.Exists(file)){offset-=parts.Starts[i];return file;}
    return source;
   }
   return m.Parts27!=null&&m.Parts27.ContainsKey(key)?source:Resolve(m,track,source);
  }
 }
}
