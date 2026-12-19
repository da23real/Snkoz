using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Threading;
namespace Synkoz {
 public sealed class ProxyProgressR87 {public string[] Tracks;public int Height,Percent,TotalPercent,Completed,Failed,Warnings;public string Text;public bool Final,Running,Error,Warning,Ready;}
 public static partial class ProxyR29 {
  public static bool SourceReady(Montage m,string source,int height){return File.Exists(source)&&(Ready(PathFor(m,source,height),source,height)||ReadParts27(PathFor(m,source,height))!=null);}
  public static bool TrackFullyReady(Montage m,int track,int height){var s=Sources(m,track).ToArray();return s.Length>0&&s.All(x=>SourceReady(m,x,height));}
  public static bool TrackFullyReadyKey(Montage m,string trackKey,int height){int i=m.Tracks.FindIndex(t=>t.SourceKey15==trackKey);return i>=0&&TrackFullyReady(m,i,height);}
  public static IEnumerable<int> VideoTracks(Montage m){for(int i=0;i<m.Tracks.Count;i++)if(Sources(m,i).Any())yield return i;}
  public static bool ContextApplicable(Montage m,IEnumerable<int> tracks){return tracks!=null&&tracks.Distinct().Any(t=>t>=0&&t<m.Tracks.Count&&Sources(m,t).Any());}
  public static bool ContextReady(Montage m,IEnumerable<int> tracks,int height){if(tracks==null)return false;var list=tracks.Distinct().Where(t=>t>=0&&t<m.Tracks.Count&&Sources(m,t).Any()).ToArray();return list.Length>0&&list.All(t=>TrackFullyReady(m,t,height));}
  public static bool ContextMissing(Montage m,IEnumerable<int> tracks,int height){return tracks!=null&&tracks.Distinct().Where(t=>t>=0&&t<m.Tracks.Count&&Sources(m,t).Any()).Any(t=>!TrackFullyReady(m,t,height));}
  public static string[] TrackSources(Montage m,int track){return Sources(m,track).ToArray();}
  internal static string WarningFor(Montage m,string source,int height){try{string path=PathFor(m,source,height);return Ready(path,source,height)?Store934.Load<ProxyStampR29>(path+".json").WarningR02:null;}catch{return null;}}
  internal static string TrackWarning(Montage m,string key,int height){int i=m.Tracks.FindIndex(t=>t.SourceKey15==key);return i<0?null:string.Join("\n",Sources(m,i).Select(s=>WarningFor(m,s,height)).Where(x=>!string.IsNullOrEmpty(x)).Distinct());}
  sealed class GenR87 {public string Source;public int Height;public List<string> Tracks=new List<string>();}
  public static void GenerateR87(Montage m,ProxySettingsR29 settings,CancellationToken token,Action<ProxyProgressR87> report){if(!Monitor.TryEnter(generation))throw new InvalidOperationException("Une préparation de caches est déjà en cours.");try{GenerateCellsR87(m,settings,token,report);}finally{Monitor.Exit(generation);}}
  static void GenerateCellsR87(Montage m,ProxySettingsR29 settings,CancellationToken token,Action<ProxyProgressR87> report){
   var jobs=new List<GenR87>();var cells=new Dictionary<string,List<GenR87>>(StringComparer.OrdinalIgnoreCase);
   for(int i=0;i<m.Tracks.Count;i++){var track=m.Tracks[i];var sel=settings.Tracks.FirstOrDefault(t=>t.Track==track.SourceKey15);if(sel==null)continue;foreach(int h in sel.Heights.Where(Qualities.Contains).Distinct())foreach(string source in Sources(m,i)){
    var job=jobs.FirstOrDefault(j=>j.Height==h&&j.Source.Equals(source,StringComparison.OrdinalIgnoreCase));if(job==null){job=new GenR87{Source=source,Height=h};jobs.Add(job);}if(!job.Tracks.Contains(track.SourceKey15))job.Tracks.Add(track.SourceKey15);
    string key=track.SourceKey15+"#"+h;List<GenR87> list;if(!cells.TryGetValue(key,out list))cells[key]=list=new List<GenR87>();if(!list.Contains(job))list.Add(job);
   }}
   string journal=Path.Combine(ProjectStorageR11.Cache(m,"Proxies"),"preparation.log");int completed=0,failed=0,warnings=0;var percentages=new Dictionary<GenR87,int>();var failures=new Dictionary<GenR87,string>();var notices=new Dictionary<GenR87,string>();
   Action<GenR87,bool,string> emit=(job,running,text)=>{foreach(string track in job.Tracks){var list=cells[track+"#"+job.Height];bool error=list.Any(failures.ContainsKey),warning=list.Any(notices.ContainsKey);int percent=(int)list.Average(j=>percentages.ContainsKey(j)?percentages[j]:0);bool ready=list.All(j=>percentages.ContainsKey(j)&&percentages[j]==100&&!failures.ContainsKey(j));
    report(new ProxyProgressR87{Tracks=new[]{track},Height=job.Height,Percent=percent,TotalPercent=Math.Min(100,(int)(100.0*(completed+(running&&percentages.ContainsKey(job)?percentages[job]/100.0:0))/Math.Max(1,jobs.Count))),Running=running,Error=error,Warning=warning,Ready=ready,Completed=completed,Failed=failed,Warnings=warnings,Text=text});
   }};
   MediaDurationR02.Write(journal,"Début préparation : "+jobs.Count+" conversion(s).");
   foreach(var job in jobs){token.ThrowIfCancellationRequested();string pending=null;string label=Path.GetFileName(job.Source)+" · "+job.Height+"p";
    try{
     string path=PathFor(m,job.Source,job.Height);if(m.Grid27==null&&Ready(path,job.Source,job.Height)){string oldWarning=WarningFor(m,job.Source,job.Height);if(!string.IsNullOrEmpty(oldWarning)){notices[job]=oldWarning;warnings++;}percentages[job]=100;completed++;emit(job,false,"Déjà prêt : "+label);continue;}
     var sourceInfo=Engine.ProbeMedia(job.Source);double expected=MediaDurationR02.Length(sourceInfo,true);if(!sourceInfo.Video||!MediaDurationR02.Positive(expected))throw new IOException("Source vidéo illisible ou durée inconnue : "+job.Source);
     if(m.Grid27!=null){GenerateParts27(m,job.Source,job.Height,expected,path,token,p=>{percentages[job]=p;emit(job,true,label);},journal);percentages[job]=100;completed++;emit(job,false,"Sections prêtes • "+label);continue;}var original=new FileInfo(job.Source);long length=original.Length,ticks=original.LastWriteTimeUtc.Ticks;Directory.CreateDirectory(Path.GetDirectoryName(path));pending=Path.Combine(Path.GetDirectoryName(path),Guid.NewGuid().ToString("N")+".mkv");percentages[job]=0;emit(job,true,label);
     MediaDurationR02.Write(journal,"SOURCE : "+job.Source+" ; "+MediaDurationR02.Describe(sourceInfo));
     RenderRangeR3.Run("-v error -y -i "+Engine.Q(job.Source)+" -map 0:v:0 -an -sn -dn -map_metadata -1 -vf "+Engine.Q("setpts=PTS-STARTPTS,scale=-2:min(ih\\,"+job.Height+"),fps=30,format=bgra")+" -c:v ffv1 -level 3 -g 1 -threads 2 "+Engine.Q(pending),token,seconds=>{percentages[job]=Math.Max(0,Math.Min(99,(int)(100*seconds/expected)));emit(job,true,label);});
     token.ThrowIfCancellationRequested();var check=Engine.ProbeMedia(pending);original.Refresh();if(original.Length!=length||original.LastWriteTimeUtc.Ticks!=ticks)throw new IOException("Source modifiée pendant la préparation : "+job.Source);
     var duration=MediaDurationR02.Check(job.Source+" → cache "+job.Height+"p",check,expected,true,false,MediaDurationR02.Tolerance(sourceInfo,true),journal);
     if(duration.Warning){notices[job]=duration.Detail;warnings++;}
     if(File.Exists(path))File.Replace(pending,path,null);else File.Move(pending,path);pending=null;
     Store934.Save(path+".json",new ProxyStampR29{Source=original.FullName,Length=length,Ticks=ticks,Height=job.Height,Duration=MediaDurationR02.Length(check,true),WarningR02=duration.Warning?duration.Detail:null});percentages[job]=100;completed++;emit(job,false,(duration.Warning?"Prêt avec avertissement : ":"Prêt : ")+label);
    }catch(OperationCanceledException){MediaDurationR02.Write(journal,"Annulation demandée ; caches terminés conservés.");throw;}
    catch(Exception ex){failed++;completed++;failures[job]=ex.Message;percentages[job]=0;string text="Échec : "+label+" — "+ex.Message;MediaDurationR02.Write(journal,text+Environment.NewLine+ex);LogR9.Write(text);emit(job,false,text);}
    finally{if(pending!=null&&File.Exists(pending)){try{File.Delete(pending);}catch(Exception ex){MediaDurationR02.Write(journal,"Nettoyage temporaire : "+ex.Message);}}}
   }
   string summary=string.Format("Terminé : {0} prêt(s), {1} avertissement(s), {2} échec(s). Journal : {3}",completed-failed,warnings,failed,journal);MediaDurationR02.Write(journal,summary);report(new ProxyProgressR87{Final=true,Percent=100,TotalPercent=100,Completed=completed,Failed=failed,Warnings=warnings,Text=summary});
  }
 }
}
