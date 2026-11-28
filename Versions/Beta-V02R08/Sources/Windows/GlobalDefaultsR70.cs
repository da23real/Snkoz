using System;using System.Windows.Forms;
namespace Synkoz {
 internal static class GlobalDefaultsR70 {
  static Length936 duration;static bool ready;
  internal static Length936 Duration {get{if(!ready)Reload();return duration;}}
  internal static void Reload(){var p=Preferences936.Load();duration=Enum.IsDefined(typeof(Length936),p.EffectLengthR70)?p.EffectLengthR70:Length936.Double_croche;ready=true;}
  internal static Action<Preferences936> Add(TabControl tabs,Preferences936 prefs){
   var page=new TabPage("Effets et médias");var flow=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(12)};page.Controls.Add(flow);tabs.TabPages.Add(page);
   flow.Controls.Add(new Label{Text="Durée initiale des nouveaux effets",AutoSize=true});var length=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=260,DataSource=Enum.GetValues(typeof(Length936))};length.SelectedItem=prefs.EffectLengthR70;flow.Controls.Add(length);
   var thumbs=new CheckBox{Text="Afficher les vignettes dans le navigateur de fichiers",AutoSize=true,Checked=prefs.AnimationThumbnailsR70};flow.Controls.Add(thumbs);
   var pidi=new CheckBox{Text="Prise MIDI par Pidi (sorties finales après modulation)",AutoSize=true,Checked=prefs.MidiCaptureSourceR55!="Teensy4.1"};flow.Controls.Add(pidi);
   flow.Controls.Add(new Label{Text="Ces choix sont communs à tous les projets. Les effets existants conservent leur durée.",AutoSize=true});
   return p=>{p.EffectLengthR70=(Length936)length.SelectedItem;p.AnimationThumbnailsR70=thumbs.Checked;p.MidiCaptureSourceR55=pidi.Checked?"Raspberry":"Teensy4.1";p.FinalMidiR51=pidi.Checked;duration=p.EffectLengthR70;ready=true;};
  }
 }
}
