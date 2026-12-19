using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Security.Cryptography;using System.Text;using System.Threading;using System.Windows.Forms;using System.Drawing;using System.Web.Script.Serialization;
namespace Synkoz {
 public sealed class ProxyTrackR29 {public string Track;public List<int> Heights=new List<int>();}
 public sealed class ProxySettingsR29 {public int QuickHeight=360;public int ThumbnailHeight=144;public List<ProxyTrackR29> Tracks=new List<ProxyTrackR29>();}
 public sealed class ProxyStampR29 {public string Source;public long Length,Ticks;public int Height;public double Duration;public string WarningR02;}
 public sealed partial class Montage {internal Montage ProxyViewR29(){return (Montage)MemberwiseClone();}[ScriptIgnore]public Dictionary<string,string> ProxyFilesR29;[ScriptIgnore]public int ProxyHeightR29;}
 public static partial class ProxyR29 {
  public static readonly int[] Qualities={72,96,144,240,360,480,540,720,1080};
  static string SettingsPath(Montage m){return Path.Combine(ProjectStorageR11.Root(m),"Cache","proxies-r29.json");}
  public static ProxySettingsR29 Settings(Montage m){string path=SettingsPath(m);return File.Exists(path)?Store934.Load<ProxySettingsR29>(path):new ProxySettingsR29();}
  public static void Save(Montage m,ProxySettingsR29 settings){Store934.Save(SettingsPath(m),settings);}
  public static string Key(string track,string source){return track+"|"+Path.GetFullPath(source).ToUpperInvariant();}
  public static string PathFor(Montage m,string source,int height){var f=new FileInfo(source);string text=f.FullName.ToUpperInvariant()+"|"+f.Length+"|"+f.LastWriteTimeUtc.Ticks+"|"+height+"|ffv1-bgra-30-v1";string hash;using(var sha=SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-","");return Path.Combine(ProjectStorageR11.Cache(m,"Proxies"),height.ToString(),hash+".mkv");}
  public static IEnumerable<string> Sources(Montage m,int track){return m.Blocks.Where(b=>b.Track==track&&b.Video&&!b.TransparentR7&&!b.Sprite942&&!string.IsNullOrWhiteSpace(b.File)).Select(b=>Store934.MediaPath(m.Folder,b.File)).Where(p=>!new[]{".png",".jpg",".jpeg",".bmp",".gif"}.Contains(Path.GetExtension(p).ToLowerInvariant())).Distinct(StringComparer.OrdinalIgnoreCase);}
  static bool Ready(string proxy,string source,int height){if(!File.Exists(proxy)||!File.Exists(proxy+".json"))return false;try{var s=Store934.Load<ProxyStampR29>(proxy+".json");var f=new FileInfo(source);return s.Height==height&&s.Length==f.Length&&s.Ticks==f.LastWriteTimeUtc.Ticks&&s.Source.Equals(f.FullName,StringComparison.OrdinalIgnoreCase)&&s.Duration>0;}catch{return false;}}
  public static void Enable(Montage m,int height){m.Parts27=new Dictionary<string,ProxyParts27>(StringComparer.OrdinalIgnoreCase);m.ProxyHeightR29=height;m.ProxyFilesR29=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);if(height<=0)return;var settings=Settings(m);for(int i=0;i<m.Tracks.Count;i++){var track=m.Tracks[i];if(!settings.Tracks.Any(t=>t.Track==track.SourceKey15&&t.Heights.Contains(height)))continue;foreach(string source in Sources(m,i)){if(!File.Exists(source))continue;string path=PathFor(m,source,height);var parts=ReadParts27(path);if(parts!=null){parts.Folder=Path.GetDirectoryName(path);m.Parts27[Key(track.SourceKey15,source)]=parts;}if(Ready(path,source,height))m.ProxyFilesR29[Key(track.SourceKey15,source)]=path;}}}
  public static string Resolve(Montage m,int track,string source){string proxy;return m.ProxyFilesR29!=null&&m.ProxyFilesR29.TryGetValue(Key(m.Tracks[track].SourceKey15,source),out proxy)?proxy:source;}
  public static string Quick(Montage m,int track,string source){var settings=Settings(m);int height=settings.QuickHeight;if(!File.Exists(source)||!settings.Tracks.Any(t=>t.Track==m.Tracks[track].SourceKey15&&t.Heights.Contains(height)))return source;string path=PathFor(m,source,height);return Ready(path,source,height)?path:source;} public static string Signature(Montage m){return m.ProxyFilesR29==null?"original":string.Join(";",m.ProxyFilesR29.OrderBy(x=>x.Key).Select(x=>x.Key+"="+x.Value));}
  static readonly object generation=new object();
 public static void Generate(Montage m,ProxySettingsR29 settings,CancellationToken token,Action<string,int> report){GenerateR87(m,settings,token,r=>report(r.Text,r.TotalPercent));}
 }
}

