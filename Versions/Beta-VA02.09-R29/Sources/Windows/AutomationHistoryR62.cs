using System;using System.Linq;using System.Collections.Generic;using System.Web.Script.Serialization;
namespace Synkoz {
 public sealed partial class Montage {[ScriptIgnore] internal AutomationHistoryR62 AutomationHistoryR62=new AutomationHistoryR62();}
 internal sealed class AutomationHistoryR62 {
  readonly List<Action> undo=new List<Action>();readonly List<Cc936> added=new List<Cc936>();readonly Dictionary<Cc936,int> changed=new Dictionary<Cc936,int>();bool pass,registered;
  List<Action> group28;internal void Remember(Action action){if(pass){if(group28!=null){group28.Add(action);return;}var group=group28=new List<Action>{action};action=()=>{for(int i=group.Count-1;i>=0;i--)group[i]();};}undo.Add(action);if(undo.Count>2)undo.RemoveAt(0);}
  internal void Begin(){End();pass=true;}
  internal void End(){group28=null;pass=false;registered=false;added.Clear();changed.Clear();}
  internal void Put(Montage model,int channel,int cc,int value,double at,bool paused){if(!pass)Begin();if(!registered){var newPoints=new List<Cc936>();var oldValues=new Dictionary<Cc936,int>();passAdded=newPoints;passChanged=oldValues;Remember(()=>{foreach(var point in newPoints)model.ControllerTakeR60.Remove(point);foreach(var pair in oldValues)pair.Key.Value=pair.Value;});registered=true;}
   var existing=paused?model.ControllerTakeR60.LastOrDefault(x=>(x.Track940>=17?x.Track940:x.Channel+1)==channel&&x.Number==cc&&Math.Abs(x.Time-at)<.000001):null;
   if(existing!=null){if(!passAdded.Contains(existing)&&!passChanged.ContainsKey(existing))passChanged[existing]=existing.Value;existing.Value=value;}else{var point=ProjectMidiR60.Event(channel,cc,value,at);model.ControllerTakeR60.Add(point);passAdded.Add(point);}
  }
  List<Cc936> passAdded;Dictionary<Cc936,int> passChanged;
  internal bool Undo(){End();if(undo.Count==0)return false;var action=undo.Last();undo.RemoveAt(undo.Count-1);action();return true;}
  internal void Clear(Montage m){End();var removed=m.ControllerTakeR60.ToArray();if(removed.Length==0)return;Remember(()=>m.ControllerTakeR60.AddRange(removed));m.ControllerTakeR60.Clear();}
 }
}
