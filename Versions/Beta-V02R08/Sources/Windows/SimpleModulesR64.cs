using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
namespace Synkoz {
 internal static class AutoCcR64 {
  // Only called by the Auto button. Values use the renderer's normalized units.
  internal static bool Fit(Binding15 binding,IEnumerable<GraphEvent15> events){
   if(binding.MidiR4==null||binding.MidiR4.Kind!="CC")return false;
   var values=events.Where(binding.MidiR4.Matches).Select(TboSignal15.Normalize).Where(v=>!double.IsNaN(v)&&!double.IsInfinity(v)).OrderBy(v=>v).ToArray();
   if(values.Length<2)return false;
   double low=values[(int)Math.Floor((values.Length-1)*.02)],high=values[(int)Math.Ceiling((values.Length-1)*.98)];
   if(high-low<1.0/127)return false;
   binding.InputMinR4=low;binding.InputMaxR4=high;binding.InputCenterR19=Math.Max(low,Math.Min(high,values.Average()));binding.ClampR4=true;
   return true;
  }
 }
 public sealed partial class EffectsForm936 {
  readonly HashSet<string> advancedR64=new HashSet<string>();internal Action<bool> AdvancedChangedR64;
  internal bool AdvancedR64 {get{return true;}}
  Button SimpleButtonR64(string text,Action action){var b=new Button{Text=text,AutoSize=true};b.Click+=delegate{try{action();}catch(Exception ex){LogR9.Write(ex.ToString());ErrorR8.Show(windowOwnerR12??this,ex.Message);}};editor.Controls.Add(b);return b;}
  bool SimpleModuleFieldsR64(Effect936 e){return false;}
  void SimpleInputR64(MidiSelectR4 value,Action<MidiSelectR4> changed,bool cc){
   var selection=value??new MidiSelectR4{Kind=cc?"CC":"Note"};
   var mode=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};mode.Items.AddRange(new object[]{"Tous les canaux","Canal","Piste"});mode.SelectedIndex=selection.Track>=0?2:selection.Channel>=0?1:0;
   var number=UiR2.Number(selection.Track>=0?(selection.Track<16?selection.Track+1:selection.Track):selection.Channel>=0?selection.Channel+1:1,1,32,0);number.Enabled=mode.SelectedIndex>0;
   Action update=()=>{var next=UiR2.Copy(selection);next.Channel=mode.SelectedIndex==1?(int)number.Value-1:-1;next.Track=mode.SelectedIndex==2?((int)number.Value<=16?(int)number.Value-1:(int)number.Value):-1;
    // Existing complex filters are retained until the user explicitly changes this selector.
    next.FilterR12=null;selection=next;changed(next);};
   mode.SelectedIndexChanged+=delegate{number.Enabled=mode.SelectedIndex>0;update();};number.ValueChanged+=delegate{update();};Field("Piste / canal de la source connectée",mode);Field("Numéro",number);
   if(cc){var control=UiR2.Number(Math.Max(0,selection.CC),0,127,0);control.ValueChanged+=delegate{var next=UiR2.Copy(selection);next.CC=(int)control.Value;selection=next;changed(next);};Field("CC",control);}
   if(!cc){var note=UiR2.Number(selection.Note,-1,127,0);note.ValueChanged+=delegate{var next=UiR2.Copy(selection);next.Note=(int)note.Value;next.Notes.Clear();next.FilterR12=null;selection=next;changed(next);};Field("Note (−1 = toutes)",note);}
   if(selection.FilterR12!=null)editor.Controls.Add(new Label{AutoSize=true,Text="Filtre avancé conservé ; choisir ici une piste ou un canal le remplace."});
  }
  internal void PlaceSimpleR64(Effect936 e){using(var background=ReferenceImageR19())using(var dialog=new PlacementR2(background,model,e)){WindowAccentR64.Apply(dialog);if(dialog.ShowDialog(windowOwnerR12??this)==DialogResult.OK){if(editedR14!=null)editedR14();ShowEffect();}}}
 }
}
