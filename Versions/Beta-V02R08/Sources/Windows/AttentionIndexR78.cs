using System;using System.Linq;using System.Collections.Generic;
namespace Synkoz {
 public sealed partial class AttentionR66 {
  internal OccurrencesR78<AttentionEventR66> compiledR78;
  internal void CompileR78(){var index=new OccurrencesR78<AttentionEventR66>();var states=new Dictionary<string,OccurrenceR78<AttentionEventR66>>();int order=0;foreach(var e in Events.OrderBy(e=>e.Time)){string key=e.InstanceR67??"slot:"+e.Slot;OccurrenceR78<AttentionEventR66> previous;states.TryGetValue(key,out previous);if(previous!=null)previous.End=e.Time;if(!e.Active){states.Remove(key);continue;}var state=UiR2.Copy(e);state.Tool=e.Tool??(previous==null?AllToolsR67().FirstOrDefault(t=>t.Slot==e.Slot):previous.Value.Tool);if(e.Tool==null&&previous!=null)state.Age=previous.Value.Age+e.Time-previous.Value.Time;var next=new OccurrenceR78<AttentionEventR66>{Start=e.Time,End=double.PositiveInfinity,Order=order++,Value=state};index.Items.Add(next);states[key]=next;}index.Index();compiledR78=index;}
 }
}
