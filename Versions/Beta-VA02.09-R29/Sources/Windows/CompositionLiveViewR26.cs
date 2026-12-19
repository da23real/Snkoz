using System;using System.Collections.Generic;using System.Drawing;using System.Linq;
namespace Synkoz {
 // Le rendu peut remplir ses index et modifier ses paramètres sans toucher à l'éditeur.
 public sealed partial class StudioLaneR49 {
  internal StudioLaneR49 LiveCopyR26(){
   var copy=(StudioLaneR49)MemberwiseClone();
   copy.InvalidateNoiseR51();
   copy.Points=Points==null?null:Points.Select(p=>new CcPointR49{Time=p.Time,Value=p.Value}).ToList();
   if(NoiseR51!=null)copy.NoiseR51=new MidiNoiseSettingsR51{Enabled=NoiseR51.Enabled,Tolerance=NoiseR51.Tolerance,Jump=NoiseR51.Jump,ConfirmMs=NoiseR51.ConfirmMs};
   return copy;
  }
 }
 public sealed partial class AttentionToolR66 {
  internal AttentionToolR66 LiveCopyR26(){return (AttentionToolR66)MemberwiseClone();}
 }
 public sealed partial class AttentionEventR66 {
  internal AttentionEventR66 LiveCopyR26(){
   var copy=(AttentionEventR66)MemberwiseClone();
   if(Tool!=null)copy.Tool=Tool.LiveCopyR26();
   return copy;
  }
 }
 public sealed partial class AttentionR66 {
  internal AttentionR66 LiveCopyR26(){
   var copy=(AttentionR66)MemberwiseClone();
   copy.compiledR78=null;
   copy.Tools=Tools.Select(t=>t.LiveCopyR26()).ToList();
   copy.FixedR67=FixedR67==null?null:FixedR67.Select(t=>t.LiveCopyR26()).ToList();
   copy.Events=Events.Select(e=>e.LiveCopyR26()).ToList();
   return copy;
  }
 }
 public sealed partial class SourceBindingR12 {
  internal SourceBindingR12 LiveCopyR26(){
   var copy=(SourceBindingR12)MemberwiseClone();
   copy.OriginR67=0;copy.CachedTakeR67=null;copy.CachedOriginR67=0;copy.ShiftedR67=null;
   copy.IndexedEventsR19=null;copy.IndexedInputR19=null;copy.IndexR19=null;copy.ReaderR18=null;copy.EventsR18=null;copy.TauR18=0;
   copy.Input=CompositionSettingsR21.CopyInputR26(Input);
   copy.TakeR67=TakeR67==null?null:TakeR67.ConvertAll(e=>e.Copy());
   copy.PointsR06=PointsR06==null?null:PointsR06.ConvertAll(p=>new AudioAutomationPointR06{Time=p.Time,Value=p.Value,ResetR06=p.ResetR06});
   return copy;
  }
 }
 public sealed partial class CompositionSettingsR21 {
  internal bool PreviewViewR26;
  // Les réglages de scènes sont lus sur le fil UI pendant Materialize, avant Task.Run.
  // Les données des images traitées en parallèle ont leurs propres listes et caches.
  internal CompositionSettingsR21 OverlayViewR26(){
   var view=(CompositionSettingsR21)MemberwiseClone();
   view.AttentionR66=LiveAttentionR26(AttentionR66);
   return view;
  }
  internal CompositionSettingsR21 LiveViewR26(){
   var view=new CompositionSettingsR21{
    PreviewViewR26=true,ThumbnailsLeft=ThumbnailsLeft,PreviewHeight=PreviewHeight,ThumbSizeR96=ThumbSizeR96,
    AttentionR66=LiveAttentionR26(AttentionR66),
    SourceFlagsR67=SourceFlagsR67==null?null:SourceFlagsR67.Select(f=>f==null?null:new SourceFlagsR67{Id=f.Id,Preview=f.Preview,Record=f.Record,RecordAudio=f.RecordAudio,PreviewXR77=f.PreviewXR77,PreviewYR77=f.PreviewYR77}).ToList(),
    RecordToolsR67=RecordToolsR67,RecordMarkersR95=RecordMarkersR95,RecordTextR95=RecordTextR95,RecordLayoutsR95=RecordLayoutsR95,
    WaveTracksR14=WaveTracksR14,LayoutsR91=LayoutSlotsViewR26(LayoutsR91),
    LayoutCallsR93=LayoutCallsR93==null?null:new List<LayoutCallR93>(LayoutCallsR93),
    StoredCcR97=StoredCcR97,LiveInputR77=LiveInputR77,MosaicHeightR77=MosaicHeightR77,
    Modifiers25=Modifiers25,ActiveLayoutR99=ActiveLayoutR99,FlagsRecordR99=FlagsRecordR99,
    TransportR99=TransportR99==null?null:TransportR99.Select(t=>t==null?null:new TransportAssignR99{Action=t.Action,Name=t.Name,Channel=t.Channel,CC=t.CC}).ToList()
   };
   view.Steps=new List<CompositionStepR21>(Steps==null?0:Steps.Count);
   if(Steps!=null)foreach(var step in Steps){
    if(step==null){view.Steps.Add(null);continue;}
    view.Steps.Add(new CompositionStepR21{Start=step.Start,TransitionR24=step.TransitionR24,TransitionSecondsR24=step.TransitionSecondsR24,TransitionElapsedR24=step.TransitionElapsedR24,MutedR26=step.MutedR26,Sources=CloneNodesR26(step.Sources),TransitionFromR24=CloneNodesR26(step.TransitionFromR24)});
   }
   return view;
  }
  static AttentionR66 LiveAttentionR26(AttentionR66 source){
   return source==null?null:source.LiveCopyR26();
  }
  List<LayoutSlotR91> LayoutSlotsViewR26(List<LayoutSlotR91> source){
   var list=new List<LayoutSlotR91>(source==null?0:source.Count);
   if(source!=null)foreach(var slot in source){
    if(slot==null){list.Add(null);continue;}
    list.Add(new LayoutSlotR91{Name=slot.Name,Sources=slot.Sources,Flags=slot.Flags,Initialized=slot.Initialized,Key=slot.Key,MidiNote=slot.MidiNote,MidiChannel=slot.MidiChannel});
   }
   while(list.Count<Synkoz.LayoutsR91.Count)list.Add(new LayoutSlotR91());
   return list;
  }
  internal static MidiSelectR4 CopyInputR26(MidiSelectR4 s){
   if(s==null)return null;
   return new MidiSelectR4{Origin=s.Origin,Kind=s.Kind,Channel=s.Channel,Track=s.Track,CC=s.CC,Note=s.Note,
    Notes=s.Notes==null?null:new List<int>(s.Notes),FilterR12=s.FilterR12==null?null:UiR2.Copy(s.FilterR12)};
  }
  internal static PlacementR4 CopyPlacementR26(PlacementR4 p){
   return p==null?null:new PlacementR4{AngleR19=p.AngleR19,X=p.X,Y=p.Y,Width=p.Width,Height=p.Height,Keep=p.Keep,Fill=p.Fill};
  }
  internal static List<GraphNode15> CloneNodesR26(List<GraphNode15> source){
   if(source==null)return null;
   var list=new List<GraphNode15>(source.Count);
   foreach(var node in source)list.Add(CloneNodeR26(node));
   return list;
  }
  static GraphNode15 CloneNodeR26(GraphNode15 source){
   if(source==null)return null;
   var node=source.RenderCopyR19();
   node.MidiOwnerR21=null;
   node.PlacementR4=CopyPlacementR26(source.PlacementR4);
   node.StudioLanesR49=source.StudioLanesR49==null?null:source.StudioLanesR49.ConvertAll(l=>l.LiveCopyR26());
   if(source.ControlsR12==null)node.ControlsR12=null;
   else{var controls=new List<SourceBindingR12>(source.ControlsR12.Count);foreach(var binding in source.ControlsR12)controls.Add(binding==null?null:binding.LiveCopyR26());node.ControlsR12=controls;}
   if(source.MaskPointsR21!=null)node.MaskPointsR21=new List<PointF>(source.MaskPointsR21);
   return node;
  }
 }
}
