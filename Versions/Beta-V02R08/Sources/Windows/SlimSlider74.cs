using System;using System.Drawing;using System.Windows.Forms;
namespace UrbanKaoz {
 // Transparent overlay: its hit area is wider than the painted rail, without reducing the timeline.
 internal sealed class SlimSlider74:Control {
  internal bool Vertical;internal string Label="";internal double Minimum,Maximum=1,Page,Small=1,Value;internal Action<double> Changed;
  bool drag;float grab;double dragMax;int axisStart{get{return Label.Length==0?2:42;}}int length{get{return Math.Max(1,(Vertical?Height:Width)-axisStart-2);}}
  internal SlimSlider74(){SetStyle(ControlStyles.SupportsTransparentBackColor|ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);BackColor=Color.Transparent;Cursor=Cursors.Hand;}
  internal void SetRange(double min,double max,double page,double small,double value){if(drag)return;max=Math.Max(min,max);page=Math.Max(0,page);small=Math.Max(1,small);value=Math.Max(min,Math.Min(max,value));if(Minimum==min&&Maximum==max&&Page==page&&Small==small&&Value==value)return;Minimum=min;Maximum=max;Page=page;Small=small;Value=value;Invalidate();}
  float ThumbLength{get{return (float)Math.Min(length,Math.Max(10,Page>0?length*Page/(Maximum-Minimum+Page):10));}}
  internal RectangleF Thumb74{get{float span=length-ThumbLength;float pos=axisStart+(Maximum>Minimum?(float)((Value-Minimum)/(Maximum-Minimum))*span:0);return Vertical?new RectangleF(3,pos,6,ThumbLength):new RectangleF(pos,Height/2f-3,ThumbLength,6);}}
  internal void Apply74(double v){Value=Math.Max(Minimum,Math.Min(Maximum,v));if(Changed!=null)Changed(Value);Invalidate();}
  protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;if(Label.Length>0)using(var b=new SolidBrush(Color.White))g.DrawString(Label,Font,b,0,1);using(var p=new Pen(Color.FromArgb(125,170,180,194),2)){if(Vertical)g.DrawLine(p,6,axisStart,6,axisStart+length);else g.DrawLine(p,axisStart,Height/2,axisStart+length,Height/2);}using(var b=new SolidBrush(Color.FromArgb(215,190,218,231)))g.FillRectangle(b,Thumb74);}
  protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button!=MouseButtons.Left)return;float at=Vertical?e.Y:e.X;var thumb=Thumb74;float begin=Vertical?thumb.Top:thumb.Left;if(at>=begin&&at<=begin+ThumbLength){drag=true;grab=at-begin;dragMax=Maximum;Capture=true;}else Apply74(Value+(at<begin?-Small:Small));}
  protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(!drag)return;float at=Vertical?e.Y:e.X;Apply74(Minimum+(dragMax-Minimum)*Math.Max(0,Math.Min(1,(at-grab-axisStart)/Math.Max(1,length-ThumbLength))));}
  protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);drag=false;Capture=false;}
  protected override void OnMouseCaptureChanged(EventArgs e){base.OnMouseCaptureChanged(e);if(!Capture)drag=false;}
  protected override void OnMouseWheel(MouseEventArgs e){base.OnMouseWheel(e);Apply74(Value-e.Delta/120.0*Small);}
 }
}
