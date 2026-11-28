using System;using System.Linq;
namespace Synkoz {
 internal sealed partial class CompositionLiveR60 {
  internal bool CanNavR96{get{return !PlaybackOnlyR86&&!playing&&!preparing&&!BusyInputR77&&!finalizingR77;}}
  internal int CompositionStepsCountR96(){return composition.Steps.Count;}
  internal void CutHereR96(){if(PlaybackOnlyR86||!(recording||modeR67>0))return;double at=Math.Round((Position-begin)*30)/30;if(at<=0||at>=end-begin-1e-8)return;var prior=composition.Steps.ToArray();new CompositionEditR24(composition,end-begin).Insert(at);var added=composition.Steps.FirstOrDefault(st=>!prior.Contains(st));if(added!=null)owner.AutomationHistoryR62.Remember(()=>composition.Steps.Remove(added));pendingEvents.Clear();filters.Clear();revision++;lastDraw=-1;if(changed!=null)changed();}
  internal void SeekMeasureR96(int direction){if(!CanNavR96||direction==0)return;double originBeat=MusicalTimeR11.Beat(model,begin);double current=MusicalTimeR11.Beat(model,Position)-originBeat;double bar=Math.Floor(current/4+1e-9);double targetBar=direction>0?bar+1:bar-1;if(direction<0&&Math.Abs(current-bar*4)<1e-6)targetBar=bar-1;double target=MusicalTimeR11.Time(model,originBeat+targetBar*4);Seek(Math.Max(begin,Math.Min(end-.001,target)));}
  internal void SeekBlockR96(int direction){if(!CanNavR96||direction==0)return;double at=Position-begin;var starts=composition.Steps.Select(s=>s.Start).Distinct().OrderBy(x=>x).ToArray();double target=double.NaN;if(direction>0){foreach(var s in starts)if(s>at+1e-6){target=s;break;}}else{for(int i=starts.Length-1;i>=0;i--)if(starts[i]<at-1e-6){target=starts[i];break;}}if(!double.IsNaN(target))Seek(Math.Max(begin,Math.Min(end-.001,begin+target)));}
 }
}
