using System;using System.Drawing;using System.Linq;using System.Windows.Forms;
namespace Synkoz {
 // A sibling of the scrolling track list; mouse messages pass to the track beneath.
 internal sealed class CaptureClockR31:Label {
  protected override void WndProc(ref Message m){if(m.Msg==0x84){m.Result=new IntPtr(-1);return;}base.WndProc(ref m);}
 }
 internal sealed class MicroPrerollR31 {
  bool armed,started;uint origin;
  internal void Arm(bool enabled){armed=enabled;started=false;origin=0;}
  internal void Cancel(){armed=started=false;}
  internal bool Event(uint kind,uint tick){if(!armed)return false;if(kind==1){origin=tick;started=true;return false;}if(kind==2||kind==3){Cancel();return false;}if(kind!=0||!started||tick<origin)return false;uint elapsed=tick-origin;if(elapsed>=1536){Cancel();return false;}if(elapsed<768)return false;armed=false;return true;}
 }
 public sealed partial class CapturePanel {
  public Func<bool> MicroActiveR31,MicroLinkActiveR31;public Action RepairMicroLinkR31;
  readonly MicroPrerollR31 microPrerollR31=new MicroPrerollR31();bool microAtRecordR31;
  void MicroEventR31(uint kind,uint tick){if(!microPrerollR31.Event(kind,tick))return;try{if(MicroLinkActiveR31!=null&&!MicroLinkActiveR31()&&RepairMicroLinkR31!=null){RepairMicroLinkR31();LogR9.Write("Prise : réactivation du lien micro au milieu de la mesure d’attente.");}}catch(Exception ex){ErrorR8.Show(this,ex.Message,"Lien micro à la prise");}}
  void InitLineR31(){
   bar.SuspendLayout();bar.Controls.Clear();bar.FlowDirection=FlowDirection.LeftToRight;bar.WrapContents=false;bar.AutoSize=false;bar.AutoScroll=true;bar.Height=56;bar.Padding=new Padding(4,0,4,0);
   directButton940.AutoSize=false;directButton940.Size=new Size(63,32);foreach(var b in new[]{record,pause,stop})b.Size=new Size(32,32);
   transportR30.Padding=new Padding(4);transportR30.Margin=new Padding(0,2,3,0);foreach(Control c in transportR30.Controls)c.Margin=new Padding(2);
   mode.AutoSize=false;mode.Size=new Size(113,30);startTee.Size=new Size(82,30);mode.Margin=startTee.Margin=new Padding(2,8,2,0);
   bar.Controls.AddRange(new Control[]{transportR30,mode,startTee});
   foreach(Control c in midiControlsR30.Where(c=>c!=marker941)){c.Margin=new Padding(2,12,2,0);var combo=c as ComboBox;if(combo!=null)c.Width=c==midiMode941?125:114;var button=c as Button;if(button!=null){button.AutoSize=false;button.Height=30;button.Width=button.AccessibleName=="Rafraîchir MIDI"?51:104;button.Margin=new Padding(2,8,2,0);}bar.Controls.Add(c);}
   bpm941.Width=52;marker941.Margin=new Padding(3,12,0,0);bar.Controls.Add(marker941);bar.Controls.Add(audioChoice29);
   trackToolsR30.Controls.Remove(add);trackToolsR30.Controls.Remove(microOnTakeA01);microOnTakeA01.Visible=false;trackToolsR30.Height=40;scan.Margin=new Padding(0);Synkoz.Language945.TipR15(tips,scan,"Actualiser les sources des pistes");
   bar.ResumeLayout(true);
  }
  void PlaceClockR31(Control clock){PlaceOverlayR55(clock);}
 }
}
