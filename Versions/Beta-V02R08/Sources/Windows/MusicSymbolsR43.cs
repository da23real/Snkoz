using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Windows.Forms;
namespace Synkoz {
 internal class DurationComboR43:ComboBox {
  protected override void WndProc(ref Message m){base.WndProc(ref m);if((m.Msg==0x317||m.Msg==0x318)&&m.WParam!=IntPtr.Zero&&SelectedIndex>=0){using(var g=Graphics.FromHdc(m.WParam)){var r=new Rectangle(3,3,Math.Max(1,Width-SystemInformation.VerticalScrollBarWidth-6),Math.Max(1,Height-6));using(var b=new SolidBrush(BackColor))g.FillRectangle(b,r);OnDrawItem(new DrawItemEventArgs(g,Font,r,SelectedIndex,DrawItemState.ComboBoxEdit,ForeColor,BackColor));}}}
 }
 internal static class MusicSymbolsR43 {
  internal static void Draw(Graphics g,Rectangle r,int flags,Color color,bool hollow=false){using(var pen=new Pen(color,1.5f))using(var brush=new SolidBrush(color)){g.SmoothingMode=SmoothingMode.AntiAlias;float x=r.X+12,y=r.Y+r.Height-7;if(hollow)g.DrawEllipse(pen,x-8,y-4,8,5);else g.FillEllipse(brush,x-8,y-4,8,5);g.DrawLine(pen,x,y-2,x,y-20);for(int i=0;i<flags;i++)g.DrawBezier(pen,x,y-20+i*4,x+11,y-14+i*4,x+10,y-10+i*4,x+6,y-8+i*4);}}
  internal static void Install(ComboBox box){box.DrawMode=DrawMode.OwnerDrawFixed;box.ItemHeight=32;box.DrawItem+=(s,e)=>{if(e.Index<0)return;e.DrawBackground();if(e.Index==0||e.Index==9)TextRenderer.DrawText(e.Graphics,e.Index==0?"Mesures":"Ticks (96 / noire)",box.Font,e.Bounds,e.ForeColor,TextFormatFlags.VerticalCenter);else Draw(e.Graphics,e.Bounds,Math.Max(0,e.Index-2),e.ForeColor,e.Index==1);e.DrawFocusRectangle();};}
 }
 public sealed partial class Preview936 {
  Form fullscreenR43;Control previousParentR43;DockStyle previousDockR43;Rectangle previousBoundsR43;
  internal bool ExitFullscreenR43(){if(fullscreenR43==null)return false;fullscreenR43.Close();return true;}
  internal void ToggleFullscreenR43(){if(ExitFullscreenR43())return;previousParentR43=Parent;previousDockR43=Dock;previousBoundsR43=Bounds;bool wasTopLevel=TopLevel;fullscreenR43=new Form{FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.Manual,Bounds=Screen.FromControl(this).Bounds,KeyPreview=true,BackColor=Color.Black};var shell=fullscreenR43;Hide();if(wasTopLevel)TopLevel=false;Parent=shell;Dock=DockStyle.Fill;shell.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape){e.Handled=true;ExitFullscreenR43();}};shell.FormClosing+=(s,e)=>{shell.Controls.Remove(this);if(!IsDisposed){Parent=previousParentR43;TopLevel=wasTopLevel;Dock=previousDockR43;Bounds=previousBoundsR43;Show();}fullscreenR43=null;};shell.Show();Show();Focus();}
 }
}
