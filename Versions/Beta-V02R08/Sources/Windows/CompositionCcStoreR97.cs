using System;using System.Linq;using System.Collections.Generic;
namespace Synkoz {
 public sealed class StoredCcR97 {public string Track;public string Parameter;public int Channel;public int CC;public bool LocalR67;public List<GraphEvent15> TakeR67=new List<GraphEvent15>();}
 public sealed partial class CompositionSettingsR21 {public List<StoredCcR97> StoredCcR97=new List<StoredCcR97>();}
 internal static class CompositionCcStoreR97 {
  internal static void Save(CompositionSettingsR21 s,GraphNode15 n){if(s==null||n==null)return;foreach(var b in n.ControlsR12){if(b.Input==null||b.Input.Kind!="CC")continue;var e=s.StoredCcR97.FirstOrDefault(x=>x.Track==n.MediaTrack&&x.Parameter==b.Parameter&&x.Channel==b.Input.Channel&&x.CC==b.Input.CC);if(e==null){e=new StoredCcR97{Track=n.MediaTrack,Parameter=b.Parameter,Channel=b.Input.Channel,CC=b.Input.CC};s.StoredCcR97.Add(e);}e.LocalR67=b.LocalR67;e.TakeR67=UiR2.Copy(b.TakeR67);}}
  internal static void Delete(CompositionSettingsR21 s,string track){if(s==null)return;s.StoredCcR97.RemoveAll(x=>x.Track==track);}
  internal static void Restore(CompositionSettingsR21 s,GraphNode15 n){if(s==null||n==null)return;foreach(var b in n.ControlsR12){if(b.Input==null||b.Input.Kind!="CC")continue;var e=s.StoredCcR97.FirstOrDefault(x=>x.Track==n.MediaTrack&&x.Parameter==b.Parameter&&x.Channel==b.Input.Channel&&x.CC==b.Input.CC);if(e==null)continue;s.StoredCcR97.Remove(e);b.LocalR67=e.LocalR67;b.TakeR67=UiR2.Copy(e.TakeR67);b.CachedTakeR67=null;}}
 }
}
