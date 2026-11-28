using System;using System.Linq;using System.Drawing;using System.Drawing.Drawing2D;using System.Windows.Forms;using System.Runtime.InteropServices;using System.Collections.Generic;
namespace Synkoz {
 internal sealed class CaptureRowsR56:FlowLayoutPanel,IMessageFilter {
  internal bool HorizontalWheelR56;
  protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Application.AddMessageFilter(this);}
  protected override void OnHandleDestroyed(EventArgs e){Application.RemoveMessageFilter(this);base.OnHandleDestroyed(e);}
  internal void ScrollHorizontalR56(int delta){int step=Math.Max(40,SystemInformation.MouseWheelScrollLines*24);int x=Math.Max(0,Math.Min(Math.Max(0,DisplayRectangle.Width-ClientSize.Width),-AutoScrollPosition.X-(int)Math.Round(delta/120.0*step)));AutoScrollPosition=new Point(x,-AutoScrollPosition.Y);}
  public bool PreFilterMessage(ref Message m){if(m.Msg!=0x20a||!HorizontalWheelR56||!Visible||!IsHandleCreated)return false;long bits=m.LParam.ToInt64();Point point=PointToClient(new Point((short)(bits&65535),(short)((bits>>16)&65535)));if(!ClientRectangle.Contains(point))return false;ScrollHorizontalR56((short)((m.WParam.ToInt64()>>16)&65535));return true;}
  protected override void OnMouseWheel(MouseEventArgs e){if(HorizontalWheelR56){ScrollHorizontalR56(e.Delta);var h=e as HandledMouseEventArgs;if(h!=null)h.Handled=true;}else base.OnMouseWheel(e);}
 }
 public sealed partial class CapturePanel {
  [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
  internal static bool ClockForegroundR56(Form owner){return owner!=null&&owner.IsHandleCreated&&GetForegroundWindow()==owner.Handle;}
  void ClockUpdateR56(object s,EventArgs e){if(clockSourceR55!=null&&!IsDisposed)PlaceOverlayR55(clockSourceR55);}
  void ClockHideR56(object s,EventArgs e){if(overlayR55!=null)overlayR55.Hide();}
  void BindClockOwnerR56(Form owner){if(clockOwnerR56==owner)return;if(clockOwnerR56!=null){clockOwnerR56.Activated-=ClockUpdateR56;clockOwnerR56.Deactivate-=ClockHideR56;clockOwnerR56.LocationChanged-=ClockUpdateR56;clockOwnerR56.SizeChanged-=ClockUpdateR56;}clockOwnerR56=owner;if(owner!=null){owner.Activated+=ClockUpdateR56;owner.Deactivate+=ClockHideR56;owner.LocationChanged+=ClockUpdateR56;owner.SizeChanged+=ClockUpdateR56;}}
  static IEnumerable<Control> ChildrenR56(Control root){foreach(Control c in root.Controls){yield return c;foreach(var child in ChildrenR56(c))yield return child;}}
  internal static Bitmap ActionIconR56(string kind){var image=new Bitmap(22,22);using(var g=Graphics.FromImage(image))using(var pen=new Pen(kind=="delete"?Color.Salmon:Color.WhiteSmoke,1.8f)){g.SmoothingMode=SmoothingMode.AntiAlias;if(kind=="delete"){g.DrawLine(pen,4,6,18,6);g.DrawRectangle(pen,8,3,6,3);g.DrawLines(pen,new[]{new Point(6,8),new Point(7,19),new Point(15,19),new Point(16,8)});g.DrawLine(pen,9,9,9,16);g.DrawLine(pen,13,9,13,16);}else if(kind=="rotate"){g.DrawArc(pen,4,4,14,14,45,285);g.DrawLines(pen,new[]{new Point(14,2),new Point(19,6),new Point(14,8)});}else{g.DrawEllipse(pen,5,5,12,12);g.DrawEllipse(pen,9,9,4,4);for(int i=0;i<8;i++){double a=i*Math.PI/4;g.DrawLine(pen,11+(float)Math.Cos(a)*7,11+(float)Math.Sin(a)*7,11+(float)Math.Cos(a)*10,11+(float)Math.Sin(a)*10);}}}return image;}
  void CompactButtonsR56(TableLayoutPanel row){var buttons=ChildrenR56(row).OfType<Button>().ToArray();foreach(var b in buttons){string title=null,kind=null;switch(b.Text){case "Configurer":title="Configurer la piste";kind="setup";break;case "↻ / miroir":title="Rotation / miroir";kind="rotate";break;case "×":title="Supprimer la piste";kind="delete";break;case "↑":title="Déplacer la piste vers le haut";break;case "↓":title="Déplacer la piste vers le bas";break;case "▸":title="Déplier la piste";break;case "▾":title="Replier la piste";break;}if(title==null)continue;b.AccessibleName=title;tips.SetToolTip(b,title);b.Margin=new Padding(2);b.Height=28;if(kind==null)continue;b.Text="";b.AutoSize=false;b.Size=new Size(30,28);b.Margin=new Padding(2);var image=ActionIconR56(kind);b.Image=image;b.Disposed+=delegate{image.Dispose();};}
   if(layoutR51==0){var setup=row.GetControlFromPosition(1,0);var pair=buttons.Where(b=>b.AccessibleName=="Configurer la piste"||b.AccessibleName=="Rotation / miroir").ToArray();var line=new FlowLayoutPanel{Dock=DockStyle.Top,Height=34,WrapContents=false};foreach(var b in pair){b.Dock=DockStyle.None;line.Controls.Add(b);}setup.Controls.Add(line);line.BringToFront();}
  }
 }
}

