using System;using System.Linq;using System.Collections.Generic;
namespace Synkoz {
 public sealed partial class StudioLaneR49 {
  public MidiNoiseSettingsR51 NoiseR51=new MidiNoiseSettingsR51();
  object sourceR51;int countR51=-1,signatureR51;List<CcPointR49> filteredR51;
  public void InvalidateNoiseR51(){sourceR51=null;filteredR51=null;}
  IEnumerable<CcPointR49> FilteredR51(IEnumerable<GraphEvent15> events){if(NoiseR51==null)NoiseR51=new MidiNoiseSettingsR51();var collection=events as ICollection<GraphEvent15>;int count=collection==null?-1:collection.Count;int signature=(((Channel*128+CC)*2+(NoiseR51.Enabled?1:0))*17+NoiseR51.Tolerance)*128*251+NoiseR51.Jump*251+NoiseR51.ConfirmMs;
   if(filteredR51==null||sourceR51!=events||count!=countR51||signature!=signatureR51||count<0){var raw=events.Where(x=>x.Kind=="CC"&&x.Value>=0&&MidiChannelR9.Number(x)==Channel&&x.CC==CC).Select(x=>new CcPointR49{Time=x.Time,Value=(int)x.Value});filteredR51=NoiseR51.Enabled?MidiNoiseR51.Filter(raw,NoiseR51):raw.OrderBy(x=>x.Time).ToList();sourceR51=events;countR51=count;signatureR51=signature;}return filteredR51;
  }
 }
}
