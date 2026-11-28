using System;using System.Linq;using System.Collections.Generic;using System.Drawing;using System.Windows.Forms;
namespace Synkoz {
 public static class LayersR6 {
  public static List<GraphNode15> Sources(TrackFx936 fx,string id){var result=new List<GraphNode15>();var visited=new HashSet<string>();Action<string> walk=null;walk=x=>{if(!visited.Add(x))return;var n=fx.Graph15.Nodes.First(v=>v.Id==x);if(n.Kind==GraphKind15.Video||n.Kind==GraphKind15.Animation||n.Kind==GraphKind15.Text){result.Add(n);return;}foreach(var w in fx.Graph15.Wires.Where(w=>w.To==x&&(w.Port==GraphPort15.Video||w.Port==GraphPort15.VideoB)))walk(w.From);};walk(id);return result;}
  public static string Name(TrackFx936 fx,GraphNode15 n){if(!string.IsNullOrEmpty(n.Name))return n.Name;var e=fx.Effects.FirstOrDefault(v=>v.IdR8==n.EffectId);return e==null?GraphCanvas15.KindTitleTbo15(n.Kind):e.Kind.ToString();}
  public static string Label(TrackFx936 fx,GraphWire15 w){var source=Sources(fx,w.From);var end=fx.Graph15.Nodes.First(n=>n.Id==w.From);if(source.Count==0)return Name(fx,end);string name=Name(fx,source[0]);return name+(source.Count>1?" + "+(source.Count-1)+" sources":"")+(end.Id!=source[0].Id?" — "+Name(fx,end):"");}
  public static int Rank(TrackFx936 fx,GraphWire15 w){return Sources(fx,w.From).Select(n=>n.Kind==GraphKind15.Text?3:n.Kind==GraphKind15.Animation?2:!string.IsNullOrEmpty(n.ImageFileR6)?1:0).DefaultIfEmpty(0).Max();}
 }
 public sealed partial class Preview936 {public void DockCompactR6(bool compact){CompactMidiR11(!compact);CompactR9(compact);if(midiLayoutR11!=null)midiLayoutR11.RowStyles[1].Height=compact?0:170;}}
 public sealed partial class EffectsForm936 {
  Panel previewDockR6;
  void DockPreviewR6(){if(embedded942==null||model.DirectMode939)return;previewDockR6=new Panel{Width=440,Height=315,BorderStyle=BorderStyle.FixedSingle,BackColor=SystemColors.Control};var parent=previewHost942.Parent;parent.Controls.Remove(previewHost942);previewDockR6.Controls.Add(previewHost942);PreviewBarR12();graphCanvas15.Controls.Add(previewDockR6);Action place=()=>{previewDockR6.Width=Math.Min(440,Math.Max(280,graphCanvas15.Width/2));previewDockR6.Height=Math.Min(315,Math.Max(200,graphCanvas15.Height/2));previewDockR6.Left=Math.Max(0,graphCanvas15.Width-previewDockR6.Width-8);previewDockR6.Top=Math.Max(0,graphCanvas15.Height-previewDockR6.Height-8);};graphCanvas15.Resize+=delegate{place();};place();previewHost942.Visible=true;embedded942.DockCompactR6(true);embedded942.Show();}
  void OpenGraphPreview15(){if(model.DirectMode939)return;if(previewDockR6!=null){previewDockR6.Visible=true;previewDockR6.BringToFront();}embedded942.ReopenR4(model);}
 }
}
