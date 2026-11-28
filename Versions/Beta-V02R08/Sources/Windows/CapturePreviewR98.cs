using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Linq;using System.Collections.Generic;using System.Threading.Tasks;using System.Windows.Forms;
namespace Synkoz {
 // Flèches d'agrandissement en surimpression, et déplacement des vignettes pour réordonner les pistes.
 internal static class TrackOrderR98 {
  internal static bool Move(List<Track> list,int from,int to){
   if(list==null||from<0||to<0||from>=list.Count||to>=list.Count||from==to)return false;
   var track=list[from];list.RemoveAt(from);list.Insert(Math.Max(0,Math.Min(list.Count,to)),track);return true;
  }
 }
 internal static class PreviewGlyphR98 {
  internal static Rectangle Rect(Control c){int size=Math.Min(22,Math.Max(14,Math.Min(c.ClientSize.Width,c.ClientSize.Height)-4));return new Rectangle(Math.Max(2,c.ClientSize.Width-size-3),3,size,size);}
  internal static bool Hit(Control c,Point p){var r=Rect(c);r.Inflate(3,3);return r.Contains(p);}
  internal static void Draw(Graphics g,Control c,bool enabled){
   var r=Rect(c);
   using(var back=new SolidBrush(Color.FromArgb(enabled?150:90,0,0,0)))g.FillRectangle(back,r);
   using(var border=new Pen(Color.FromArgb(200,255,255,255),1))g.DrawRectangle(border,r);
   using(var pen=new Pen(enabled?Color.White:Color.Gainsboro,1.6f)){
    pen.StartCap=LineCap.Round;pen.EndCap=LineCap.Round;
    int left=r.Left+5,top=r.Top+5,right=r.Right-6,bottom=r.Bottom-6;
    g.DrawLine(pen,left,bottom,right,top);
    g.DrawLine(pen,right,top,right-5,top);g.DrawLine(pen,right,top,right,top+5);
    g.DrawLine(pen,left,bottom,left+5,bottom);g.DrawLine(pen,left,bottom,left,bottom-5);
   }
  }
 }
 public sealed partial class CapturePanel {
  DateTime suppressClickR98=DateTime.MinValue;Point dragStartR98=Point.Empty;bool dragArmR98,reorderHookR98;TableLayoutPanel highlightR98;Color highlightColorR98;
  void HookReorderR98(){
   if(reorderHookR98)return;reorderHookR98=true;rows.AllowDrop=true;
   rows.DragEnter+=delegate(object s,DragEventArgs e){e.Effect=e.Data!=null&&e.Data.GetDataPresent(typeof(Track))?DragDropEffects.Move:DragDropEffects.None;};
   rows.DragOver+=delegate(object s,DragEventArgs e){if(e.Data==null||!e.Data.GetDataPresent(typeof(Track))){e.Effect=DragDropEffects.None;return;}e.Effect=DragDropEffects.Move;MarkRowR98(RowAtR98(rows.PointToClient(new Point(e.X,e.Y))));};
   rows.DragLeave+=delegate{MarkRowR98(null);};
   rows.DragDrop+=delegate(object s,DragEventArgs e){MarkRowR98(null);var from=e.Data==null?null:e.Data.GetData(typeof(Track)) as Track;if(from!=null)ReorderR98(from,RowTrackR98(RowAtR98(rows.PointToClient(new Point(e.X,e.Y)))));};
  }
  Control RowAtR98(Point client){foreach(Control c in rows.Controls)if(c.Bounds.Contains(client))return c;return null;}
  Track RowTrackR98(Control row){if(row==null)return null;var track=row.Tag as Track;if(track!=null)return track;foreach(var pair in thumbnails)if(pair.Value.Parent==row||row.Contains(pair.Value))return pair.Key;return null;}
  void MarkRowR98(Control row){var panel=row as TableLayoutPanel;if(ReferenceEquals(panel,highlightR98))return;if(highlightR98!=null&&!highlightR98.IsDisposed)highlightR98.BackColor=highlightColorR98;highlightR98=panel;if(highlightR98!=null){highlightColorR98=highlightR98.BackColor;highlightR98.BackColor=Color.FromArgb(70,110,160);}}
  async void ReorderR98(Track from,Track to){
   if(from==null||to==null||from==to||Busy||paused)return;
   int index=tracks.IndexOf(from),target=tracks.IndexOf(to);
   if(!TrackOrderR98.Move(tracks,index,target))return;
   await StopPreviews();
   Render();
   status.Text="Piste déplacée : "+Sources936.Label(from)+" occupe maintenant la piste "+(tracks.IndexOf(from)+1)+".";
   await StartPreviews();
  }
  void BeginDragR98(PictureBox image,MouseEventArgs e){
   if(e.Button!=MouseButtons.Left||Busy||paused||PreviewGlyphR98.Hit(image,e.Location)){dragArmR98=false;return;}
   dragArmR98=true;dragStartR98=e.Location;
  }
  void MoveDragR98(PictureBox image,Track t,MouseEventArgs e){
   if(!dragArmR98)return;
   if((e.Button&MouseButtons.Left)==0){dragArmR98=false;return;}
   if(Math.Abs(e.X-dragStartR98.X)<=SystemInformation.DragSize.Width/2&&Math.Abs(e.Y-dragStartR98.Y)<=SystemInformation.DragSize.Height/2)return;
   dragArmR98=false;suppressClickR98=DateTime.UtcNow.AddMilliseconds(600);
   image.DoDragDrop(t,DragDropEffects.Move);
  }
 }
}
