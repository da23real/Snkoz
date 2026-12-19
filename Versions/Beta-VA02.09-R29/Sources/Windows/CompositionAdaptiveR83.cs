using System;using System.Linq;using System.Drawing;using System.Collections.Generic;using System.Windows.Forms;
namespace Synkoz {
 internal static class FormatLayoutR83 {
  internal static readonly Size[] Sizes={new Size(1920,1080),new Size(1080,1920),new Size(1620,1080),new Size(1080,1620),new Size(1080,1080)};
  internal static int Index(Size s){for(int i=0;i<Sizes.Length;i++)if(Math.Abs(s.Width/(double)s.Height-Sizes[i].Width/(double)Sizes[i].Height)<.002)return i;return 5;}
 }
 internal sealed partial class CompositionLiveR60 {
  bool adaptiveReadyR83,layoutBusyR83;readonly FlowLayoutPanel positionBarR83=new FlowLayoutPanel{WrapContents=false,BackColor=Color.FromArgb(35,35,35)};
  void SetupAdaptiveR83(){
   SuspendLayout();upperR82.Dock=DockStyle.None;cameras.Dock=toolsR83.Dock=result.Dock=mosaic.Dock=DockStyle.None;
   foreach(var splitter in Controls.OfType<Splitter>().ToArray()){Controls.Remove(splitter);splitter.Dispose();}
   Controls.Add(cameras);Controls.Add(toolsR83);Controls.Add(result);Controls.Add(transportR82);Controls.Add(quality);Controls.Add(cachesPreviewR87);Controls.Add(positionBarR83);
   quality.DrawMode=DrawMode.OwnerDrawFixed;quality.ItemHeight=18;quality.DrawItem+=delegate(object s,DrawItemEventArgs e){e.DrawBackground();if(e.Index<0)return;int hq=(int)quality.Items[e.Index];bool ready=ProxyR29.ContextApplicable(eventsModel,PreviewTracksR87())&&ProxyR29.ContextReady(eventsModel,PreviewTracksR87(),hq);using(var b=new SolidBrush(ready?Color.ForestGreen:(e.State&DrawItemState.Selected)!=0?SystemColors.HighlightText:SystemColors.ControlText))e.Graphics.DrawString(hq.ToString(),e.Font,b,e.Bounds.X+2,e.Bounds.Y);};
   upperR82.Visible=false;if(PlaybackOnlyR86){cameras.Visible=false;toolsR83.Visible=false;mosaic.Visible=false;toolbarR82.Visible=false;}transportR82.FlowDirection=FlowDirection.TopDown;transportR82.WrapContents=false;
   foreach(Control c in transportR82.Controls.Cast<Control>().ToArray())if(c is Label||c==seek)positionBarR83.Controls.Add(c);else{c.Width=76;c.Margin=new Padding(3,3,3,3);}
   positionBarR83.Height=30;quality.Height=23;quality.BringToFront();adaptiveReadyR83=true;Resize+=delegate{LayoutAdaptiveR83();};ResumeLayout(true);LayoutAdaptiveR83();
  }
  void LayoutAdaptiveR83(){if(!adaptiveReadyR83||layoutBusyR83||IsDisposed)return;layoutBusyR83=true;try{
   if(PlaybackOnlyR86){LayoutPlaybackR87();return;}
   int top=toolbarR82.Bottom+2,h=Math.Max(100,ClientSize.Height-top),w=ClientSize.Width;var format=ProjectFrameR43.Get(model);bool portrait=format.Height>format.Width;
   int sourceW=SourceWidthR14,toolsW=160,transportW=84,left=sourceW+toolsW+transportW;
   int panelHeight=portrait?h:Math.Max(240,h-Math.Min(210,Math.Max(140,h/3)));
   cameras.SetBounds(0,top,sourceW,panelHeight);toolsR83.SetBounds(sourceW,top,toolsW,panelHeight);transportR82.SetBounds(sourceW+toolsW,top+26,transportW,Math.Max(220,panelHeight-26));
   int areaW=Math.Max(100,w-left);if(portrait)areaW=Math.Min(areaW-150,Math.Max(160,(h-54)*format.Width/format.Height));areaW=Math.Max(100,areaW);if(portrait&&areaW<340)areaW=Math.Max(100,(h-79)*format.Width/format.Height);
   quality.SetBounds(left+areaW-62,top,58,23);cachesPreviewR87.SetBounds(Math.Max(left,quality.Left-84),top,80,23);if(thumbStripR87.Parent==mosaic)thumbStripR87.BringToFront();result.SetBounds(left,top+25,areaW,Math.Max(80,panelHeight-55));positionBarR83.SetBounds(left,result.Bottom,areaW,30);Layout27(top);
   if(portrait){mosaic.SetBounds(left+areaW+6,top,Math.Max(80,w-left-areaW-6),h);}else mosaic.SetBounds(0,top+panelHeight,w,Math.Max(80,h-panelHeight));
   // On narrow portrait frames the position and seek share two small rows, outside the picture.
   bool narrow=areaW<340;positionBarR83.WrapContents=narrow;int positionWidth=positionBarR83.Controls.Cast<Control>().Where(c=>c!=seek).Sum(c=>c.Width+c.Margin.Horizontal);seek.Width=Math.Max(40,narrow?areaW-8:areaW-positionWidth-8);
   if(narrow){positionBarR83.Height=54;result.Height=Math.Max(80,panelHeight-79);positionBarR83.Top=result.Bottom;}
   int waveHeight=WaveHeightR14;result.Height=Math.Max(80,panelHeight-25-positionBarR83.Height-waveHeight);positionBarR83.Top=result.Bottom;LayoutWaveR14(left,areaW,positionBarR83.Bottom);status.SetBounds(6,6,Math.Max(40,result.Width-12),44);ArrangeViewsR82();
  }finally{layoutBusyR83=false;}}
  void LayoutPlaybackR87(){int top=2,w=ClientSize.Width,h=Math.Max(100,ClientSize.Height-top);int transportW=88;transportR82.SetBounds(0,top+26,transportW,Math.Max(200,h-26));quality.SetBounds(Math.Max(0,w-62),top,58,23);cachesPreviewR87.SetBounds(Math.Max(0,w-146),top,80,23);result.SetBounds(transportW,top+25,Math.Max(80,w-transportW),Math.Max(80,h-55));positionBarR83.SetBounds(transportW,result.Bottom,Math.Max(80,w-transportW),30);status.SetBounds(transportW+6,top+31,Math.Max(40,result.Width-12),44);ArrangeViewsR82();}
  readonly Dictionary<string,double> pulseUntilR83=new Dictionary<string,double>();double activityPositionR83=double.NaN,activityScanR83;
  void PulseIncomingR83(int channel,int cc){var e=new GraphEvent15{Kind="CC",Channel=channel<=16?channel-1:0,Track=channel>16?channel:-1,CC=cc};foreach(var source in sources)if(source.ControlsR12.Any(b=>b.Input!=null&&b.Input.Matches(e)))pulseUntilR83[source.Id]=ControllerInputR60.Now+.18;}
  static bool ActivityBetweenR83(List<GraphEvent15> stream,MidiSelectR4 input,double from,double to){int lo=0,hi=stream.Count;while(lo<hi){int mid=lo+(hi-lo)/2;if(stream[mid].Time<=to)lo=mid+1;else hi=mid;}for(int i=lo-1;i>=0&&stream[i].Time>from;i--)if(stream[i].Kind=="CC"&&(input==null||input.Matches(stream[i])))return true;return false;}
  void UpdateActivityR83(){double now=ControllerInputR60.Now,at=Position;if(now-activityScanR83>=.04){if(playing&&!double.IsNaN(activityPositionR83)&&at>=activityPositionR83){double from=Math.Max(activityPositionR83,at-.2);foreach(var source in sources)if(source.ControlsR12.Any(b=>b.Input!=null&&ActivityBetweenR83(b.LocalR67?b.TakeR67:events,b.LocalR67?null:b.Input,b.LocalR67?from-begin:from,b.LocalR67?at-begin:at)))pulseUntilR83[source.Id]=now+.18;}activityPositionR83=at;activityScanR83=now;}
   foreach(var source in sources){PictureBox box;if(!tiles.TryGetValue(source.Id,out box))continue;var tile=box as ActivityPreviewR83;if(tile==null)continue;double until;bool active=pulseUntilR83.TryGetValue(source.Id,out until)&&now<until;if(tile.ActivityR83!=active){tile.ActivityR83=active;tile.Invalidate(new Rectangle(Math.Max(0,tile.Width-18),0,18,18));}}
  }
 }
 internal sealed class ActivityPreviewR83:PictureBox {
  internal bool ActivityR83;
  protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var rect=new Rectangle(Width-14,4,9,9);e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var b=new SolidBrush(ActivityR83?Color.Lime:Color.FromArgb(65,65,65)))e.Graphics.FillEllipse(b,rect);e.Graphics.DrawEllipse(Pens.Black,rect);}
 }
 internal sealed class ThumbnailNameR83:Label {
  protected override void OnPaint(PaintEventArgs e){var flags=TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix;var shadow=ClientRectangle;shadow.Offset(1,1);TextRenderer.DrawText(e.Graphics,Text,Font,shadow,Color.Black,flags);TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,Color.WhiteSmoke,flags);}
 }
}
