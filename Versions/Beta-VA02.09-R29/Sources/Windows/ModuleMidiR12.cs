using System;
using System.Collections.Generic;
using System.Linq;

namespace Synkoz {
 internal static class ModuleMidiR12 {
  internal static MidiFilterR4 TriggerFilter(TrackFx936 fx,GraphNode15 node){
   if(fx==null||fx.Graph15==null||node==null)return null;
   var filters=fx.Graph15.Wires.Where(w=>w.To==node.Id&&w.Port==GraphPort15.Trigger)
    .Select(w=>fx.Graph15.Nodes.FirstOrDefault(n=>n.Id==w.From))
    .Where(n=>n!=null&&n.Kind==GraphKind15.Trigger&&n.MidiR4!=null).Select(n=>n.MidiR4).ToArray();
   if(filters.Length==0)return null;
   var result=new MidiFilterR4();
   foreach(var filter in filters){result.ChannelsR9.AddRange(filter.ChannelsR9);result.KindsR12.AddRange(filter.KindsR12);result.CcsR12.AddRange(filter.CcsR12);result.NotesR12.AddRange(filter.NotesR12);}
   result.ChannelsR9=result.ChannelsR9.Distinct().ToList();result.KindsR12=result.KindsR12.Distinct().ToList();result.CcsR12=result.CcsR12.Distinct().ToList();result.NotesR12=result.NotesR12.Distinct().ToList();
   return result;
  }

  internal static bool Allows(MidiFilterR4 filter,MidiSelectR4 select){
   if(filter==null||select==null)return true;
   string kind=select.Kind=="Vélocité"||select.Kind=="Hauteur"?"Note":select.Kind;
   if(filter.KindsR12.Count>0&&(kind=="Any"||!filter.KindsR12.Contains(kind)))return false;
   if(select.Channel>=0&&filter.ChannelsR9.Count>0&&!filter.ChannelsR9.Contains(select.Channel+1))return false;
   if(select.Track>=17&&filter.ChannelsR9.Count>0&&!filter.ChannelsR9.Contains(select.Track))return false;
   if(select.CC>=0&&filter.CcsR12.Count>0&&!filter.CcsR12.Contains(select.CC))return false;
   if(select.Note>=0&&filter.NotesR12.Count>0&&!filter.NotesR12.Contains(select.Note))return false;
   if(select.Notes.Count>0&&filter.NotesR12.Count>0&&select.Notes.Any(n=>!filter.NotesR12.Contains(n)))return false;
   return true;
  }

  internal static bool Capability(GraphNode15 node,MidiSelectR4 select){
   if(node==null||select==null)return true;
   if((node.DetachedSourceR12||!string.IsNullOrEmpty(node.DetachedModuleR12))&&select.Kind!="CC")return false;
   return true;
  }

  internal static List<MidiSelectR4> Choices(TrackFx936 fx,GraphNode15 node,IEnumerable<MidiSelectR4> choices){
   if(choices==null)return new List<MidiSelectR4>();
   var filter=TriggerFilter(fx,node);
   return choices.Where(s=>Allows(filter,s)&&Capability(node,s)).ToList();
  }

  internal static void Validate(TrackFx936 fx,GraphNode15 node){
   var filter=TriggerFilter(fx,node);if(filter==null||node==null)return;
   foreach(var control in node.ControlsR12)if(control.Input!=null&&(!Allows(filter,control.Input)||!Capability(node,control.Input)))throw new Exception("Le filtre MIDI du module n’autorise pas ce contrôle.");
   foreach(var lane in node.StudioLanesR49){var select=new MidiSelectR4{Kind="CC",Channel=lane.Channel-1,CC=lane.CC};if(!Allows(filter,select)||!Capability(node,select))throw new Exception("Le filtre MIDI du module n’autorise pas cette automation CC.");}
   if(node.Kind!=GraphKind15.Video&&node.ActivationR4!=null&&(!Allows(filter,node.ActivationR4)||!Capability(node,node.ActivationR4)))throw new Exception("Le filtre MIDI du module n’autorise pas son déclenchement.");
  }
 }
}
