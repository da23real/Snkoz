using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Synkoz {
 internal sealed class ControllerLearnFilterR09 {
  readonly Dictionary<Tuple<int,int>,MidiNoiseR51> filters=new Dictionary<Tuple<int,int>,MidiNoiseR51>();
  internal bool Push(int channel,int cc,int value,double time,MidiNoiseSettingsR51 settings){
   var key=Tuple.Create(channel,cc);MidiNoiseR51 filter;bool first=!filters.TryGetValue(key,out filter);
   if(first)filters[key]=filter=new MidiNoiseR51();
   var active=UiR2.Copy(settings);active.Enabled=true;
   int accepted;bool moved=filter.Push(value,time,active,out accepted);return !first&&moved;
  }
  internal List<Tuple<int,int>> Flush(double time){
   var accepted=new List<Tuple<int,int>>();
   foreach(var pair in filters){int value;if(pair.Value.Flush(time,out value))accepted.Add(pair.Key);}
   return accepted;
  }
 }
 internal sealed class ControllerLearnR09:IDisposable {
  sealed class Target {internal ComboBox Selector;internal CheckBox Learn;}
  readonly Montage model;readonly Control owner;readonly List<Target> targets=new List<Target>();
  readonly ControllerLearnFilterR09 filter=new ControllerLearnFilterR09();
  readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer{Interval=30};
  readonly ToolTip tips=new ToolTip();ControllerInputR60 input;Target active;bool disposed;
  internal ControllerLearnR09(Montage m,Control lifetime){
   model=ProjectMidiR60.Owner(m);owner=lifetime;timer.Tick+=Tick;
   lifetime.Disposed+=delegate{Dispose();};
  }
  internal void Attach(ComboBox selector,CheckBox learn){
   var target=new Target{Selector=selector,Learn=learn};targets.Add(target);
   Action activate=()=>{if(learn.Checked)active=target;};
   selector.Enter+=delegate{activate();};selector.MouseDown+=delegate{activate();};
   learn.Enter+=delegate{activate();};learn.MouseDown+=delegate{activate();};
   learn.CheckedChanged+=delegate{if(learn.Checked)active=target;else if(active==target)active=null;};
   Synkoz.Language945.TipR15(tips,learn,"Learn : bouge un contrôleur pour le sélectionner dans cette liste. Les réglages de tolérance, saut et délai sont appliqués.");
   if(selector.Focused||learn.Focused)activate();
   if(!timer.Enabled)timer.Start();
  }
  void Tick(object sender,EventArgs e){
   if(disposed||owner.IsDisposed)return;
   try{
    if(input==null)input=new ControllerInputR60(ProjectMidiR60.Settings(model),false);
    input.Drain(Receive);
    foreach(var key in filter.Flush(ControllerInputR60.Now))Select(key.Item1,key.Item2);
   }catch(Exception ex){
    timer.Stop();if(input!=null){input.Dispose();input=null;}
    LogR9.Write(ex.ToString());ErrorR8.Show(owner,ex.Message,"Learn MIDI");
   }
  }
  void Receive(int channel,int cc,int value,double time){
   var settings=ProjectMidiR60.Settings(model).DeviceFilterR62();
   if(filter.Push(channel,cc,value,time,settings))Select(channel,cc);
  }
  void Select(int channel,int cc){
   var target=active;
   if(target==null||!target.Learn.Checked||target.Selector.IsDisposed)return;
   if(!ProjectMidiR60.SelectLearnedR09(target.Selector,channel,cc))
    throw new InvalidOperationException("Impossible de sélectionner ce contrôleur dans la liste.");
  }
  public void Dispose(){
   if(disposed)return;disposed=true;timer.Stop();timer.Dispose();tips.Dispose();
   if(input!=null){input.Dispose();input=null;}targets.Clear();active=null;
  }
 }
}
