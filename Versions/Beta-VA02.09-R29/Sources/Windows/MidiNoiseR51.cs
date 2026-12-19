using System;using System.Linq;using System.Collections.Generic;using System.Windows.Forms;
namespace Synkoz {
 public sealed class MidiNoiseSettingsR51 {public bool Enabled;public int Tolerance=2,Jump=24,ConfirmMs=50;}
 public sealed class MidiNoiseR51 {
  int value,candidate;bool initialized,pending;double due;
  public bool Flush(double time,out int accepted){accepted=value;if(!pending||time<due)return false;pending=false;value=candidate;accepted=value;return true;}
  public bool Push(int input,double time,MidiNoiseSettingsR51 s,out int accepted){accepted=value;if(!s.Enabled||!initialized){initialized=true;pending=false;accepted=value=input;return true;}
   if(Math.Abs(input-value)<=s.Tolerance){pending=false;return false;}
   if(Math.Abs(input-value)<s.Jump||s.ConfirmMs==0){pending=false;accepted=value=input;return true;}
   if(!pending){pending=true;due=time+s.ConfirmMs/1000.0;}candidate=input;return false;
  }
  public static List<CcPointR49> Filter(IEnumerable<CcPointR49> input,MidiNoiseSettingsR51 settings){var result=new List<CcPointR49>();var state=new MidiNoiseR51();foreach(var p in input.OrderBy(x=>x.Time)){int value;double at=state.due;if(state.Flush(p.Time,out value))result.Add(new CcPointR49{Time=at,Value=value});if(state.Push(p.Value,p.Time,settings,out value))result.Add(new CcPointR49{Time=p.Time,Value=value});}int tail;double end=state.due;if(state.Flush(double.PositiveInfinity,out tail))result.Add(new CcPointR49{Time=end,Value=tail});return result;}
  internal static void Edit(IWin32Window owner,MidiNoiseSettingsR51 settings){var draft=UiR2.Copy(settings);using(var f=new Form{Text="Filtre antiparasite MIDI",ClientSize=new System.Drawing.Size(610,280),StartPosition=FormStartPosition.CenterParent,AutoScaleMode=AutoScaleMode.None}){f.Controls.Add(new NoisePanelR61(draft));var apply=new Synkoz.RoundedButtonR15{Text="Appliquer",Dock=DockStyle.Bottom,Height=32,DialogResult=DialogResult.OK};f.Controls.Add(apply);if(Synkoz.DialogsR15.Show(f, owner)==DialogResult.OK){settings.Enabled=draft.Enabled;settings.Tolerance=draft.Tolerance;settings.Jump=draft.Jump;settings.ConfirmMs=draft.ConfirmMs;}}}
 }
}
