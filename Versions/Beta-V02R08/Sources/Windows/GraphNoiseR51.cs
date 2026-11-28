using System;using System.Linq;using System.Collections.Generic;
namespace Synkoz {
 public sealed partial class MidiFilterR4 {public MidiNoiseSettingsR51 NoiseR51=new MidiNoiseSettingsR51();}
 internal static class GraphNoiseR51 {
  internal static List<GraphEvent15> Apply(List<GraphEvent15> events,MidiNoiseSettingsR51 settings){if(settings==null||!settings.Enabled)return events;var result=events.Where(x=>x.Kind!="CC"||x.Bits>7).ToList();foreach(var group in events.Where(x=>x.Kind=="CC"&&x.Bits<=7).GroupBy(x=>new{x.Origin,x.Channel,x.Track,x.CC,x.PortR34})){var template=group.First();var filtered=MidiNoiseR51.Filter(group.Select(x=>new CcPointR49{Time=x.Time,Value=(int)x.Value}),settings);int i=0;foreach(var p in filtered){var e=template.Copy();e.Time=e.End=p.Time;e.Value=p.Value;e.Identity=template.Identity+"/filtered/"+(i++);result.Add(e);}}return result.OrderBy(x=>x.Time).ToList();}
 }
}
