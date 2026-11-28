using System;
using System.Drawing;
using System.Windows.Forms;
namespace Synkoz {
 public sealed partial class MediaBlock {public bool TrimPreroll23;}
 internal sealed class BarCountdown23 {
  internal int Remaining=-1;internal uint FirstTick;internal uint LastTick;internal bool HasTick,Complete;
  internal void Arm(){Remaining=-1;LastTick=0;HasTick=Complete=false;}
  internal bool Accept(uint tick){
   if(Complete||(HasTick&&tick==LastTick))return false;
   if(HasTick&&unchecked((int)(tick-LastTick))<0){Arm();}
   if(!HasTick)FirstTick=(tick+1535u)/1536u*1536u;LastTick=tick;HasTick=true;if(tick<FirstTick)return false;int next=4-(int)((tick-FirstTick)/1536u);next=Math.Max(0,next);bool changed=next!=Remaining;Remaining=next;Complete=Remaining==0;return changed;
  }
 }
 internal sealed class CountdownOverlay23:Form {
  readonly Label numeral=new Label{Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleCenter,ForeColor=Color.White,BackColor=Color.Black};
  protected override bool ShowWithoutActivation{get{return true;}}
  internal CountdownOverlay23(Form owner){FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;Opacity=.72;StartPosition=FormStartPosition.Manual;Bounds=Screen.FromControl(owner).Bounds;Controls.Add(numeral);numeral.Font=new Font(FontFamily.GenericSansSerif,Math.Max(80,Bounds.Height/3),FontStyle.Bold);FormClosed+=delegate{numeral.Font.Dispose();};}
  internal void Set(int count){numeral.Text=count<0?"…":count.ToString();}
 }
 public sealed partial class CapturePanel {
  readonly CheckBox followTake23=new CheckBox{Text="Lecture en cours · 4 mesures",AutoSize=true};
  readonly BarCountdown23 countdown23=new BarCountdown23();CountdownOverlay23 overlay23;bool followArmed23;double followArmedAt23;
  void InitFollow23(){trackToolsR30.Controls.Add(followTake23);followTake23.Margin=new Padding(8,8,4,0);tips.SetToolTip(followTake23,"Enregistrer la lecture Teensy en cours avec quatre mesures de précompte, sans envoyer Start ni Stop.");followTake23.CheckedChanged+=delegate{if(followTake23.Checked){startTee.Checked=false;test935.Checked=false;}Lock();};startTee.CheckedChanged+=delegate{if(startTee.Checked)followTake23.Checked=false;};Disposed+=delegate{CloseFollow23();};}
  void ArmFollow23(){CloseFollow23();if(!followTake23.Checked)return;countdown23.Arm();followArmedAt23=Engine.Epoch();followArmed23=true;overlay23=new CountdownOverlay23(FindForm());overlay23.Set(-1);overlay23.Show(FindForm());status.Text="Enregistrement · attente du début de mesure Teensy";}
  void CloseFollow23(){followArmed23=false;if(overlay23!=null){overlay23.Close();overlay23.Dispose();overlay23=null;}}
  void FollowEvent23(uint type,uint tick,double epoch){
   if(!followArmed23||type!=0||epoch<followArmedAt23||!countdown23.Accept(tick))return;
   if(countdown23.Complete){music=epoch;musicTick=tick;CloseFollow23();status.Text="Enregistrement · précompte terminé";}
   else if(overlay23!=null)overlay23.Set(countdown23.Remaining);
  }
 }
}
