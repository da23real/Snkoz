using System;using System.Drawing;using System.Linq;using System.Windows.Forms;using System.Collections.Generic;
namespace Synkoz {
 // The composition uses the same controls and transform setters as the video editor.
 internal static class ImageSliderR22 {
  internal static Bitmap Magnet(){var image=new Bitmap(16,16);using(var g=Graphics.FromImage(image))using(var pen=new Pen(Color.LightSkyBlue,4)){g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.DrawArc(pen,3,4,10,10,0,180);g.DrawLine(pen,3,4,3,9);g.DrawLine(pen,13,4,13,9);g.FillRectangle(Brushes.White,1,2,4,3);g.FillRectangle(Brushes.White,11,2,4,3);}return image;}
  internal static Control Create(string name,double value,int min,int max,Action<double> set){
   var row=new FlowLayoutPanel{Width=286,Height=32,WrapContents=false,Margin=Padding.Empty};
   var label=new Label{Text=name,Width=76,Height=26,TextAlign=ContentAlignment.MiddleLeft,ForeColor=Color.White};
   var bar=new TrackBar{Width=128,Height=28,AutoSize=false,Minimum=min,Maximum=max,Value=(int)Math.Max(min,Math.Min(max,value)),TickStyle=TickStyle.None};
   var number=UiR2.Number(value,min,max,1);number.Width=70;bool sync=false;
   number.ValueChanged+=delegate{if(sync)return;sync=true;bar.Value=(int)number.Value;sync=false;set((double)number.Value);};
   bar.ValueChanged+=delegate{if(sync)return;sync=true;number.Value=bar.Value;sync=false;set(bar.Value);};
   if(name=="Orientation")bar.MouseUp+=delegate{bar.Value=(int)UiPolicyR20.Snap(bar.Value);};
   row.Controls.AddRange(new Control[]{label,bar,number});return row;
  }
 }
 internal sealed class CompositionLayoutR22:Panel {
  internal readonly Panel ToolHostR66=new Panel();
  internal readonly FlowLayoutPanel Thumbs=new FlowLayoutPanel{AutoScroll=true,WrapContents=false};
  internal readonly FlowLayoutPanel Fields=new FlowLayoutPanel{AutoScroll=true,FlowDirection=FlowDirection.TopDown,WrapContents=false};
  internal readonly FlowLayoutPanel Actions=new FlowLayoutPanel{AutoScroll=true};
  internal readonly CompositionTimelineR24 Timeline=new CompositionTimelineR24();
  internal readonly CompositionCommandsR22 Timing=new CompositionCommandsR22();
  internal readonly PlacementSurfaceR19 Canvas=new PlacementSurfaceR19{Dock=DockStyle.Fill,FrameSnapR22=true};
  internal readonly Panel PreviewHost=new Panel{Dock=DockStyle.Fill,BackColor=Color.Black};
  internal readonly TrackBar Seek=new TrackBar{Name="CompositionPreviewSeekR98",Minimum=0,Maximum=10000,TickStyle=TickStyle.None,AutoSize=false,AccessibleName="Position de lecture de la composition",BackColor=Color.FromArgb(35,35,35),Margin=Padding.Empty};
  readonly Panel edit=new Panel{BackColor=Color.Black,BorderStyle=BorderStyle.FixedSingle},view=new Panel{BackColor=Color.Black,BorderStyle=BorderStyle.FixedSingle};
  readonly Label editCaption=new Label{Text="Agencement",AutoSize=true,ForeColor=Color.White,BackColor=Color.FromArgb(45,45,45),Padding=new Padding(3,1,3,1)},viewCaption=new Label{Text="Preview",AutoSize=true,ForeColor=Color.White,BackColor=Color.FromArgb(45,45,45),Padding=new Padding(3,1,3,1)};
  bool syncingSeek;
  internal bool Stacked,Details;internal int ThumbSizeR96=95;
  internal CompositionLayoutR22(){Name="CompositionLayoutR22";Dock=DockStyle.Fill;edit.Controls.Add(Canvas);Canvas.Controls.Add(editCaption);view.Controls.Add(PreviewHost);Seek.ValueChanged+=delegate{if(syncingSeek||Timeline.Editor==null)return;Timeline.SeekTo(Timeline.Editor.Duration*Seek.Value/(double)Seek.Maximum);};Controls.AddRange(new Control[]{ToolHostR66,Thumbs,Actions,Timing,Timeline,Fields,edit,view,Seek});}
  internal void AttachPreviewCaption(Preview936 preview){preview.AttachCompositionCaptionR26(viewCaption);}
  internal void BringCaptionsToFront(){editCaption.BringToFront();viewCaption.BringToFront();}
  internal void UpdateSeek(double position){if(Timeline.Editor==null)return;double duration=Math.Max(1.0/30,Timeline.Editor.Duration);int value=(int)Math.Round(Math.Max(0,Math.Min(duration,position))*Seek.Maximum/duration);if(Seek.Value==value)return;syncingSeek=true;try{Seek.Value=value;}finally{syncingSeek=false;}}
  protected override void OnLayout(LayoutEventArgs e){base.OnLayout(e);if(edit==null)return;int w=ClientSize.Width,tl96=Timeline.Visible?54:0,h=Math.Max(1,ClientSize.Height-tl96);Timeline.SetBounds(0,h,ClientSize.Width,54);
   int detail=Details?Math.Min(330,w/3):0;Fields.Visible=Details;Fields.SetBounds(w-detail,0,detail,h);w-=detail;
   int side=Actions.Controls.Count>0?204:0,thumb=150,top=h;Actions.FlowDirection=FlowDirection.TopDown;Actions.WrapContents=false;Actions.SetBounds(w-side,0,side,Math.Min(215,top/2));foreach(Control action in Actions.Controls)action.Width=Math.Min(action.Width,side-24);
   Thumbs.FlowDirection=FlowDirection.TopDown;int bottom96=ToolHostR66.Visible?210:0;Thumbs.SetBounds(0,0,thumb,Math.Max(1,top-bottom96));ToolHostR66.SetBounds(0,Math.Max(0,top-bottom96),thumb,210);Timing.Horizontal=false;Timing.SetBounds(w-side,Actions.Bottom,side,Math.Max(1,top-Actions.Bottom));
   int left=thumb+4,area=Math.Max(1,w-side-left-4),seekSize=30;if(Stacked){int half=Math.Max(1,(top-seekSize)/2);edit.SetBounds(left,0,area,half);Seek.Orientation=Orientation.Horizontal;Seek.SetBounds(left,half,area,seekSize);view.SetBounds(left,half+seekSize,area,Math.Max(1,top-half-seekSize));}else{int half=Math.Max(1,(area-seekSize)/2);edit.SetBounds(left,0,half,top);Seek.Orientation=Orientation.Vertical;Seek.SetBounds(left+half,0,seekSize,top);view.SetBounds(left+half+seekSize,0,Math.Max(1,area-half-seekSize),top);}editCaption.Location=new Point(8,5);viewCaption.Location=new Point(8,5);BringCaptionsToFront();
   foreach(Control item in Thumbs.Controls)item.Height=Math.Max(40,ThumbSizeR96);Timing.PerformLayout();
  }
 }
 internal sealed class CompositionCommandsR22:FlowLayoutPanel {
  internal bool Horizontal;bool arranging;
  internal CompositionCommandsR22(){AutoScroll=true;}
  protected override void OnLayout(LayoutEventArgs e){if(arranging)return;arranging=true;try{int width=Math.Max(80,ClientSize.Width-22),x=3,y=3,row=0;foreach(Control c in Controls){if(!c.Visible)continue;if(c is Label)c.MaximumSize=new Size(width,0);var preferred=(c is Label||c is Button)&&c.AutoSize?c.GetPreferredSize(new Size(width,0)):c.Size;int cw=Math.Min(width,preferred.Width),ch=Math.Max(22,preferred.Height);if(!Horizontal||x+cw>width){if(x>3)y+=row+5;x=3;row=0;}c.SetBounds(x+AutoScrollPosition.X,y+AutoScrollPosition.Y,cw,ch);x+=cw+6;row=Math.Max(row,ch);}AutoScrollMinSize=new Size(0,y+row+6);}finally{arranging=false;}}
 }
 internal static class CompositionOrderR22 {
  internal static bool Move(List<GraphNode15> list,GraphNode15 source,int target){int from=list.IndexOf(source);if(from<0||target<0||target>=list.Count||from==target)return false;list.RemoveAt(from);list.Insert(target,source);return true;}
 }
 internal static class PlacementSnapR22 {
  internal static void Copy(PlacementR4 from,PlacementR4 to){to.X=from.X;to.Y=from.Y;to.Width=from.Width;to.Height=from.Height;to.AngleR19=from.AngleR19;to.Keep=from.Keep;to.Fill=from.Fill;}
  internal static bool Apply(PlacementR4 p,int w,int h,int sw,int sh,bool resize,int axis,double tolerance){
   if(w<=0||h<=0)return false;double angle=p.AngleR19*Math.PI/180,c=Math.Abs(Math.Cos(angle)),s=Math.Abs(Math.Sin(angle));
   var r=p.Rectangle(w,h,sw,sh);double bw=c*r.Width+s*r.Height,bh=s*r.Width+c*r.Height;bool hit=false;
   // Snap size only close to a cardinal angle; preserve proportions when requested.
   if(Math.Abs(p.AngleR19-UiPolicyR20.Snap(p.AngleR19))<.0001&&Math.Abs(p.AngleR19/90-Math.Round(p.AngleR19/90))<.0001){
    bool sx=axis!=2&&Math.Abs(bw-w)<=tolerance*2&&(resize||Math.Abs(p.X*w/100-w/2.0)<=tolerance),sy=axis!=1&&Math.Abs(bh-h)<=tolerance*2&&(resize||Math.Abs(p.Y*h/100-h/2.0)<=tolerance);
    if(p.Keep&&(sx||sy)){double scale=sx&&sy?(Math.Abs(bw-w)<Math.Abs(bh-h)?w/bw:h/bh):sx?w/bw:h/bh;p.Width*=scale;p.Height*=scale;hit=true;}
    else if(!p.Keep){bool quarter=s>.5;if(sx){if(quarter)p.Height=w*100.0/h;else p.Width=100;hit=true;}if(sy){if(quarter)p.Width=h*100.0/w;else p.Height=100;hit=true;}}
    r=p.Rectangle(w,h,sw,sh);bw=c*r.Width+s*r.Height;bh=s*r.Width+c*r.Height;
   }
   double left=p.X*w/100-bw/2,right=left+bw,top=p.Y*h/100-bh/2,bottom=top+bh;
   if(Math.Min(Math.Abs(left),Math.Abs(right-w))<=tolerance){p.X+=(Math.Abs(left)<=Math.Abs(right-w)?-left:w-right)*100/w;hit=true;}
   if(Math.Min(Math.Abs(top),Math.Abs(bottom-h))<=tolerance){p.Y+=(Math.Abs(top)<=Math.Abs(bottom-h)?-top:h-bottom)*100/h;hit=true;}
   return hit;
  }
 }
}



