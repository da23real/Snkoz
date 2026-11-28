using System;using System.Collections.Generic;using System.Linq;using System.Windows.Forms;using System.IO;
namespace Synkoz {
 internal static class MidiCatalogueR58 {
  // Keep every property read by availability, value conditions and patch labels.
  // This catalogue is private to the UI: never use it for playback or rendering.
  internal static List<GraphEvent15> Compact(IEnumerable<GraphEvent15> events){
   return events.GroupBy(e=>new {e.Kind,e.Channel,e.Track,e.CC,e.Note,e.Bits,e.Value}).Select(g=>g.First()).ToList();
  }
  internal static void Fill(CheckedListBox box,int[] values,List<int> selected){
   bool same=box.Items.Count==values.Length;
   if(same)for(int i=0;i<values.Length;i++)if((int)box.Items[i]!=values[i]){same=false;break;}
   box.BeginUpdate();try{
    if(!same){int top=box.TopIndex;object current=box.SelectedItem;box.Items.Clear();foreach(int n in values)box.Items.Add(n,selected.Contains(n));if(current!=null&&box.Items.Contains(current))box.SelectedItem=current;if(box.Items.Count>0)box.TopIndex=Math.Min(top,box.Items.Count-1);}
    else for(int i=0;i<values.Length;i++){bool check=selected.Contains(values[i]);if(box.GetItemChecked(i)!=check)box.SetItemChecked(i,check);}
   }finally{box.EndUpdate();}
  }
 }
 public sealed partial class EffectsForm936 {
  readonly Dictionary<string,string> thumbnailKeysR58=new Dictionary<string,string>();
  bool ThumbnailChangedR58(GraphNode15 n){
   var e=draft.Effects.FirstOrDefault(x=>x.IdR8==n.EffectId);
   string asset=e==null?null:e.BanksR16.Enabled?e.BanksR16.Items.Select(b=>b.Asset).FirstOrDefault(a=>!string.IsNullOrWhiteSpace(a)):e.Asset;
   string key=n.Kind+"|"+n.MediaTrack+"|"+model.EditorOriginTbo15.ToString("R",Engine.Inv)+"|"+n.ImageFileR6+"|"+asset+"|"+(e==null?"":TextExcerptTbo15(e));
   foreach(string path in new[]{n.ImageFileR6,asset})if(!string.IsNullOrEmpty(path)){var file=new FileInfo(Store934.MediaPath(model.Folder,path));key+="|"+file.Exists;if(file.Exists)key+="|"+file.Length+"|"+file.LastWriteTimeUtc.Ticks;}
   if(e!=null&&e.DrumR52.Enabled)key+="|"+new System.Web.Script.Serialization.JavaScriptSerializer{MaxJsonLength=int.MaxValue}.Serialize(e.DrumR52);
   // Video thumbnails depend on track/block placement and calibration as well.
   // Keep the existing invalidation for video until that dependency is versioned.
   string old;bool changed=n.Kind==GraphKind15.Video||!thumbnailKeysR58.TryGetValue(n.Id,out old)||old!=key;
   thumbnailKeysR58[n.Id]=key;return changed;
  }
 }
}
