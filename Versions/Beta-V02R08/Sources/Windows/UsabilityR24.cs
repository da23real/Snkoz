using System;using System.Linq;using System.Drawing;using System.Windows.Forms;using System.Web.Script.Serialization;
namespace Synkoz {
 public sealed partial class Montage {
  [ScriptIgnore] public bool UnsavedR24;
  public bool RemixInitializedR37;
  public bool RemixKeepLengthsR24,RemixUniqueR24,RemixLimitR24,RemixAudioFollowsR24=true;
 }
 public sealed partial class MontagePanel {
  public bool ConfirmLeavingR24(){
   if(Current==null)return true;
   foreach(var editor in windowsR11.Values.ToArray())if(!editor.IsDisposed&&!editor.ApplyR11())return false;
   if(!Current.UnsavedR24)return true;
   using(var f=new Form{Text="Modifications non enregistrées",ClientSize=new Size(570,130),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
    f.Controls.Add(new Label{Text="Ton montage contient des modifications non enregistrées.",Dock=DockStyle.Top,Height=50,Padding=new Padding(12)});
    var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=60,Padding=new Padding(8)};f.Controls.Add(bar);
    foreach(var item in new[]{Tuple.Create("Enregistrer et quitter",DialogResult.Yes),Tuple.Create("Quitter sans enregistrer",DialogResult.No),Tuple.Create("Annuler",DialogResult.Cancel)}){var b=new Button{Text=item.Item1,DialogResult=item.Item2,AutoSize=true,Height=34};bar.Controls.Add(b);if(item.Item2==DialogResult.Cancel)f.CancelButton=b;}
    var answer=f.ShowDialog(FindForm());if(answer==DialogResult.No)return true;if(answer!=DialogResult.Yes)return false;
    try{SaveA01(false);return !Current.UnsavedR24;}catch(Exception ex){ErrorR8.Show(this,ex.Message);return false;}
   }
  }
 }
 public sealed partial class CapturePanel {
  static void LitR24(Control c,bool active,Color color){c.BackColor=active?color:Color.FromArgb(45,51,65);c.ForeColor=active?Color.Black:Color.WhiteSmoke;var b=c as ButtonBase;if(b!=null){b.UseVisualStyleBackColor=false;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderColor=active?ControlPaint.Light(color):Color.FromArgb(85,90,105);b.FlatAppearance.BorderSize=active?2:1;}}
  void InitCaptureColorsR24(){foreach(var box in DescendantsR24(this).OfType<CheckBox>().Where(c=>c.Appearance==Appearance.Button||c==followTake23||c==marker941)){var c=box;c.Appearance=Appearance.Button;c.TextAlign=ContentAlignment.MiddleCenter;c.CheckedChanged+=delegate{LitR24(c,c.Checked,Color.FromArgb(70,220,190));};LitR24(c,c.Checked,Color.FromArgb(70,220,190));}}
  static System.Collections.Generic.IEnumerable<Control> DescendantsR24(Control root){foreach(Control c in root.Controls){yield return c;foreach(var child in DescendantsR24(c))yield return child;}}
  void CaptureColorsR24(){followTake23.MinimumSize=new Size(TextRenderer.MeasureText(followTake23.Text,followTake23.Font).Width+16,30);LitR24(mode,enabled,Color.FromArgb(70,220,190));LitR24(followTake23,followTake23.Checked,Color.FromArgb(70,220,190));if(directButton940!=null)LitR24(directButton940,DirectOpen939,Color.FromArgb(80,190,255));LitR24(record,recording,Color.FromArgb(255,95,90));LitR24(pause,paused,Color.FromArgb(255,195,65));}
 }
 public sealed partial class Effect936 {public double EchoAngleR24;public Binding15 EchoDirectionR24=new Binding15{Min=0,Max=360};}
 sealed partial class EffectRun936 {internal double EchoAngleR24(double time){return Fx.EchoDirectionR24.MidiR4!=null?MidiBoundR4(Fx.EchoDirectionR24,time,Fx.EchoAngleR24):Fx.EchoDirectionR24.Source>=0?Bound15(Fx.EchoDirectionR24,time,Fx.EchoAngleR24):Fx.EchoAngleR24;}}
 public sealed partial class EffectsForm936 {
  void EchoFieldsR24(Effect936 e){if(e.Kind!=EffectKind936.Échos)return;section15="Paramètres";Number("Direction des échos (°)",e.EchoAngleR24,-360,360,v=>e.EchoAngleR24=v);BindingFields15("Direction des échos (°)",e.EchoDirectionR24);editor.Controls.Add(new Label{AutoSize=true,MaximumSize=new Size(340,0),Text="0° : droite · 90° : bas · 180° : gauche · 270° : haut. Le CC, la vélocité ou la hauteur pilote la direction indépendamment de l’intensité. Entrée départ/arrivée : plage reçue ; sortie départ/arrivée : angles correspondants, pas une durée."});}
 }
}
