using System;using System.IO;using System.Collections.Generic;
namespace Synkoz {
 internal static class CutPreferenceR61 {
  static readonly Dictionary<string,Tuple<long,long,MediaInfo>> cache=new Dictionary<string,Tuple<long,long,MediaInfo>>(StringComparer.OrdinalIgnoreCase);
  static readonly HashSet<string> noticesR02=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  internal static bool Available(Montage m,MediaBlock b,bool video){if(string.IsNullOrEmpty(b.RawFile)||string.IsNullOrEmpty(b.File)||string.Equals(b.RawFile,b.File,StringComparison.OrdinalIgnoreCase))return false;string path=Store934.MediaPath(m.Folder,b.File);var file=new FileInfo(path);if(!file.Exists)return false;MediaInfo info;lock(cache){Tuple<long,long,MediaInfo> item;if(!cache.TryGetValue(path,out item)||item.Item1!=file.Length||item.Item2!=file.LastWriteTimeUtc.Ticks){try{info=Engine.ProbeMedia(path);}catch(Exception ex){LogR9.Write(ex.ToString());return false;}if(cache.Count>=256)cache.Clear();cache[path]=Tuple.Create(file.Length,file.LastWriteTimeUtc.Ticks,info);}else info=item.Item3;}double required=b.MediaOffset939+b.Duration,available=MediaDurationR02.Length(info,video);bool usable=(video?info.Video:info.Audio)&&b.MediaOffset939>=0&&required<=available+MediaDurationR02.Tolerance(info,video);if(required>available+.04){string key=path+"|"+file.Length+"|"+file.LastWriteTimeUtc.Ticks+"|"+video+"|"+required.ToString("R",Engine.Inv);bool first;lock(cache){if(noticesR02.Count>=256)noticesR02.Clear();first=noticesR02.Add(key);}if(first)LogR9.Write((usable?"Avertissement de fin de découpe : ":"Découpe trop courte, lecture du brut : ")+path+" ; demandé="+required.ToString("F6",Engine.Inv)+"s ; "+MediaDurationR02.Describe(info));}return usable;}
 }
}

