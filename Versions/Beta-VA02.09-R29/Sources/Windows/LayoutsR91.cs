using System;using System.Linq;using System.Collections.Generic;
namespace Synkoz {
 // Agencement mémorisé (S1..S5) : sources de l'étape courante + drapeaux, avec affectation touche / note MIDI.
 public sealed class LayoutSlotR91 {public string Name;public List<GraphNode15> Sources=new List<GraphNode15>();public List<SourceFlagsR67> Flags=new List<SourceFlagsR67>();public bool Initialized;public int Key;public int MidiNote=-1;public int MidiChannel;}
 // Appel d'agencement enregistré (événement déclencheur rejoué et effacé avec les données MIDI).
 public sealed class LayoutCallR93 {public double Time;public int Slot,Transition25;}
 public sealed partial class CompositionSettingsR21 {public List<LayoutSlotR91> LayoutsR91=new List<LayoutSlotR91>();public List<LayoutCallR93> LayoutCallsR93=new List<LayoutCallR93>();}
 internal static class LayoutsR91 {
  internal const int Count=5;
  internal static LayoutSlotR91 Clipboard;
  internal static void Ensure(CompositionSettingsR21 s){
   if(s.LayoutsR91==null)s.LayoutsR91=new List<LayoutSlotR91>();
   while(s.LayoutsR91.Count<Count){int n=s.LayoutsR91.Count+1;s.LayoutsR91.Add(new LayoutSlotR91{Name="S"+n});}
   foreach(var slot in s.LayoutsR91)if(slot!=null&&!slot.Initialized&&slot.Sources!=null&&slot.Sources.Count>0)slot.Initialized=true;
   if(s.LayoutCallsR93==null)s.LayoutCallsR93=new List<LayoutCallR93>();
   if(s.ActiveLayoutR99<0||s.ActiveLayoutR99>=Count)s.ActiveLayoutR99=0;
   if(!s.FlagsRecordR99){if(s.SourceFlagsR67!=null)foreach(var flag in s.SourceFlagsR67)if(flag!=null)flag.Record=true;s.FlagsRecordR99=true;}
   TransportMidiR99.Ensure(s);
  }
  internal static int ActiveSlotR99(CompositionSettingsR21 s){Ensure(s);return s.ActiveLayoutR99;}
  internal static void PasteInto(CompositionSettingsR21 s,int i,LayoutSlotR91 source){
   if(source==null)return;
   var slot=Slot(s,i);
   slot.Sources=UiR2.Copy(source.Sources??new List<GraphNode15>());
   foreach(var n in slot.Sources)foreach(var b in n.ControlsR12){b.LocalR67=false;b.TakeR67=new List<GraphEvent15>();b.CachedTakeR67=null;}
   slot.Flags=source.Flags==null?UiR2.Copy(s.SourceFlagsR67):UiR2.Copy(source.Flags);
   slot.Initialized=slot.Sources.Count>0;
  }
  internal static LayoutSlotR91 Slot(CompositionSettingsR21 s,int i){Ensure(s);if(i<0)i=0;if(i>=s.LayoutsR91.Count)i=s.LayoutsR91.Count-1;return s.LayoutsR91[i];}
  internal static bool Has(LayoutSlotR91 slot){return slot!=null&&slot.Initialized;}
  internal static bool Has(CompositionSettingsR21 s,int i){Ensure(s);return i>=0&&i<s.LayoutsR91.Count&&Has(s.LayoutsR91[i]);}
  internal static void InitializeDefaults(CompositionSettingsR21 s,IEnumerable<GraphNode15> sources){Ensure(s);var defaults=UiR2.Copy((sources??Enumerable.Empty<GraphNode15>()).ToList());for(int i=0;i<Count;i++)if(!Has(s,i))Capture(s,i,defaults);}
  internal static void Capture(CompositionSettingsR21 s,int i,IEnumerable<GraphNode15> sources){var slot=Slot(s,i);slot.Sources=UiR2.Copy(sources.ToList());foreach(var n in slot.Sources)foreach(var b in n.ControlsR12){b.LocalR67=false;b.TakeR67=new List<GraphEvent15>();b.CachedTakeR67=null;}slot.Flags=UiR2.Copy(s.SourceFlagsR67);slot.Initialized=true;}
  internal static void ApplyLayout(CompositionSettingsR21 s,LayoutSlotR91 slot,List<GraphNode15> target){if(!Has(slot)||target==null)return;foreach(var n in target){var src=slot.Sources.FirstOrDefault(x=>x.Id==n.Id)??slot.Sources.FirstOrDefault(x=>!string.IsNullOrEmpty(n.MediaTrack)&&x.MediaTrack==n.MediaTrack);if(src==null)continue;n.PlacementR4=s.PreviewViewR26?CompositionSettingsR21.CopyPlacementR26(src.PlacementR4):UiR2.Copy(src.PlacementR4);n.MirrorXR21=src.MirrorXR21;n.MirrorYR21=src.MirrorYR21;n.MaskShapeR21=src.MaskShapeR21;n.MaskXR21=src.MaskXR21;n.MaskYR21=src.MaskYR21;n.MaskWidthR21=src.MaskWidthR21;n.MaskHeightR21=src.MaskHeightR21;n.MaskPointsR21=s.PreviewViewR26&&src.MaskPointsR21!=null?new List<System.Drawing.PointF>(src.MaskPointsR21):UiR2.Copy(src.MaskPointsR21);n.ImageOpacityR6=src.ImageOpacityR6;n.MutedR4=src.MutedR4;foreach(var b in n.ControlsR12){var sb=src.ControlsR12.FirstOrDefault(x=>x.Parameter==b.Parameter);if(sb==null)continue;b.Input=s.PreviewViewR26?CompositionSettingsR21.CopyInputR26(sb.Input):sb.Input==null?null:UiR2.Copy(sb.Input);b.CenterR19=sb.CenterR19;b.AmplitudeR19=sb.AmplitudeR19;b.InputCenterR19=sb.InputCenterR19;b.OutputCenterR19=sb.OutputCenterR19;}var sf=slot.Flags==null?null:slot.Flags.FirstOrDefault(x=>x.Id==src.Id);if(sf!=null){var f=s.FlagsR67(n.Id);f.Preview=sf.Preview;f.Record=sf.Record;f.PreviewXR77=sf.PreviewXR77;f.PreviewYR77=sf.PreviewYR77;}}var order=slot.Sources.Select(x=>x.Id).ToList();var ordered=target.OrderBy(n=>{int k=order.IndexOf(n.Id);return k<0?int.MaxValue:k;}).ToList();target.Clear();target.AddRange(ordered);}
  internal static void ApplyTo(CompositionSettingsR21 s,LayoutSlotR91 slot,List<GraphNode15> target){ApplyLayout(s,slot,target);}
  internal static void ApplyTo(CompositionSettingsR21 s,int i,List<GraphNode15> target){Ensure(s);if(i>=0&&i<s.LayoutsR91.Count)ApplyTo(s,s.LayoutsR91[i],target);}
  internal static void ApplyStep(CompositionSettingsR21 s,int i,double at){Ensure(s);if(!Has(s,i))return;var slot=s.LayoutsR91[i];var step=s.At(Math.Max(0,at));ApplyTo(s,slot,step.Sources);}
  internal static LayoutSlotR91 CopyOf(LayoutSlotR91 source){return source==null?null:UiR2.Copy(source);}
  internal static string Signature(IEnumerable<GraphNode15> sources){if(sources==null)return "";return string.Join("|",sources.Select(n=>n.Id+":"+n.PlacementR4.X.ToString("R")+","+n.PlacementR4.Y.ToString("R")+","+n.PlacementR4.Width.ToString("R")+","+n.PlacementR4.Height.ToString("R")+","+n.MutedR4+","+n.ImageOpacityR6+","+n.MaskShapeR21+","+n.MaskXR21.ToString("R")+","+n.MaskYR21.ToString("R")+","+n.MaskWidthR21.ToString("R")+","+n.MaskHeightR21.ToString("R")).ToArray());}
  // --- Appels d'agencement (evenements declencheurs, rejoues et effaces avec les donnees MIDI) ---
  internal static void RecordCall(CompositionSettingsR21 s,int slot,double at,int transition=0){Ensure(s);s.LayoutCallsR93.RemoveAll(c=>Math.Abs(c.Time-at)<1e-4);s.LayoutCallsR93.Add(new LayoutCallR93{Time=Math.Max(0,at),Slot=slot,Transition25=transition});}
  internal static void ClearCalls(CompositionSettingsR21 s){if(s.LayoutCallsR93!=null)s.LayoutCallsR93.Clear();}
  internal static void EraseCalls(CompositionSettingsR21 s,double a,double z){if(s.LayoutCallsR93!=null)s.LayoutCallsR93.RemoveAll(c=>c.Time>=a-1e-9&&c.Time<=z+1e-9);}
  // Materialise les appels en etapes sur une COPIE de travail (rejeu lecture/rendu) sans toucher au projet.
  internal static void Materialize(CompositionSettingsR21 s){if(s==null||s.LayoutCallsR93==null||s.LayoutCallsR93.Count==0)return;if(s.Steps==null||s.Steps.Count==0)return;foreach(var call in s.LayoutCallsR93.OrderBy(c=>c.Time).ToArray()){if(!Has(s,call.Slot))continue;var baseStep=s.Steps.LastOrDefault(st=>st.Start<call.Time-1e-9)??s.Steps[0];var copy=s.PreviewViewR26?CompositionSettingsR21.CloneNodesR26(baseStep.Sources):UiR2.Copy(baseStep.Sources);ApplyLayout(s,s.LayoutsR91[call.Slot],copy);var at=s.Steps.FirstOrDefault(st=>Math.Abs(st.Start-call.Time)<1e-6);if(at!=null){at.Sources=copy;}else{at=new CompositionStepR21{Start=Math.Max(0,call.Time),Sources=copy};s.Steps.Add(at);s.Steps.Sort((x,y)=>x.Start.CompareTo(y.Start));}Transitions25.Resolve(s,at,call.Transition25);}}
  internal static CompositionSettingsR21 WithCalls(CompositionSettingsR21 s){if(s==null||s.LayoutCallsR93==null||s.LayoutCallsR93.Count==0)return s;var copy=UiR2.Copy(s);Materialize(copy);return copy;}
 }
}
