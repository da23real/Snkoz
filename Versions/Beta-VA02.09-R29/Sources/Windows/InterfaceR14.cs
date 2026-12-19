using System;using System.Linq;using System.Drawing;using System.Windows.Forms;
namespace Synkoz {
 public sealed partial class AudioFormR2 {
  void FitAudioSlidersR14(){int width=Math.Max(110,Math.Min(180,fields.ClientSize.Width-fields.Padding.Horizontal-20));foreach(var s in fields.Controls.OfType<SliderR3>()){if(s.Width!=width)s.Width=width;s.CompactSizeR15();}foreach(var label in fields.Controls.OfType<Label>())label.MaximumSize=new Size(width,0);}
  void InstallCompactSlidersR14(){fields.SizeChanged+=delegate{FitAudioSlidersR14();};Shown+=delegate{FitAudioSlidersR14();};FitAudioSlidersR14();}
 }
 internal sealed partial class TransportAssignDialogR99 {
  internal static Control InlineR14(Montage model,CompositionSettingsR21 settings,Action commit){return VisualR15(model,settings,commit);}

 }
 internal static class CutReminderR14 {
  internal static Label Create(CompositionSettingsR21 settings){var cut=settings.AttentionR66.AllToolsR67().FirstOrDefault(t=>t.Kind=="Coupure");string key=cut==null||cut.Key==0?"non assignée":((Keys)cut.Key).ToString();string note=cut==null||cut.MidiNote<0?"non assignée":cut.MidiNote.ToString();return new Label{AutoSize=true,MaximumSize=new Size(420,0),Margin=new Padding(0,8,0,0),Text="Découpe — Montage : Ctrl+B au curseur.\nComposition : outil Coupure, touche "+key+", note MIDI "+note+".\nRéglage : Outils souris → Coupure. En composition, REC et armement Outils sont requis ; une saisie de texte ne déclenche pas la découpe."};}
 }
}
