using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Synkoz {
 public sealed class DelayEditorR5:UserControl {
  readonly ComboBox unit=new CalibrationComboR44{FormattingEnabled=true,DropDownStyle=ComboBoxStyle.DropDownList,Width=95};
  readonly ComboBox step=new DurationComboR43{FormattingEnabled=true,DropDownStyle=ComboBoxStyle.DropDownList,Width=90};
  readonly NumericUpDown value=new Synkoz.ScrollNumberR8{Minimum=-3600000,Maximum=3600000,Width=85};
  readonly Label result=new Label{AutoSize=true};readonly Music936 music;readonly Func<double> cursor;readonly Action<double> change;
  double seconds,anchor;bool filling;readonly double[] steps={1.0/96,.0625,.125,.25,.5,1,2,4};
  public DelayEditorR5(string title,Music936 clock,Func<double> time,Action<double> changed){music=clock.Available?clock:new Music936(new Montage{Beats=new System.Collections.Generic.List<Beat936>{new Beat936{Time=0,Beat=0},new Beat936{Time=2,Beat=4}}});cursor=time;change=changed;Dock=DockStyle.Fill;Margin=Padding.Empty;
   var row=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false};Controls.Add(row);
   row.Controls.Add(new Label{Text=title,Width=65,Margin=new Padding(3,6,3,0)});unit.Items.AddRange(new object[]{"Millisecondes","Images (30 fps)","Musical"});unit.SelectedIndex=2;unit.Visible=true;
   step.Items.AddRange(new object[]{"Tick","𝅘𝅥𝅱","𝅘𝅥𝅰","𝅘𝅥𝅯","♪","♩","𝅗𝅥","Mesure"});step.DrawMode=DrawMode.OwnerDrawFixed;step.ItemHeight=30;step.DrawItem+=(sender,e)=>{if(e.Index<0)return;e.DrawBackground();if(e.Index==0||e.Index==7)TextRenderer.DrawText(e.Graphics,e.Index==0?"Tick":"Mesure",Font,e.Bounds,e.ForeColor);else MusicSymbolsR43.Draw(e.Graphics,e.Bounds,Math.Max(0,5-e.Index),e.ForeColor,e.Index==6);};step.SelectedIndex=3;
   row.Controls.Add(unit);row.Controls.Add(value);row.Controls.Add(step);result.Visible=false;row.Controls.Add(result);
   unit.SelectedIndexChanged+=delegate{if(unit.SelectedIndex==2&&!music.Available){unit.SelectedIndex=0;return;}anchor=cursor();RefreshValue();};
   step.SelectedIndexChanged+=delegate{RefreshValue();};value.ValueChanged+=delegate{if(filling)return;try{double n=(double)value.Value;double s=unit.SelectedIndex==1?n/30:unit.SelectedIndex==2?CalibrationTimeR5.Musical(music,anchor,n*steps[step.SelectedIndex]):n/1000;if(Math.Abs(s)>3600){RefreshValue();return;}seconds=s;change(s);ShowResult();}catch(Exception ex){result.Text=ex.Message;}};
   RefreshValue();
  }
  void ShowResult(){result.Text=CalibrationTimeR5.Beats(music,anchor,seconds).ToString("+0.######;-0.######;0")+" noires";}
  void RefreshValue(){filling=true;step.Visible=unit.SelectedIndex==2;value.DecimalPlaces=unit.SelectedIndex==1?0:unit.SelectedIndex==2?0:3;value.Increment=1;
   double n=unit.SelectedIndex==1?seconds*30:unit.SelectedIndex==2?CalibrationTimeR5.Beats(music,anchor,seconds)/steps[step.SelectedIndex]:seconds*1000;value.Value=Math.Max(value.Minimum,Math.Min(value.Maximum,(decimal)n));filling=false;ShowResult();}
  public void Set(double s){seconds=s;anchor=cursor();RefreshValue();}
 }
 public sealed class CalibrationCanvasR5:Control {
  public bool MidiOnlyR04;public bool SecondsR05;public Montage Model;public WaveR5 Wave;public double Start=-1,Span=8,CursorTime,AudioShift,Gain=1;public int Channel=-1;public bool Starts=true,Notes=true,CC;
  public readonly List<MidiLaneR21> MidiLanesR21=new List<MidiLaneR21>();public int MidiLaneHeightR21=64;
  public string WaveMessage="Waveform : sélectionner une piste audio";public Action<double> Seek;readonly ToolTip tip=new ToolTip();
  WaveR5 peakSource;double peakStart,peakSpan,peakShift;int peakWidth;float[,] peakLow,peakHigh;
  void PreparePeaks(){if(Wave==null)return;if(peakSource==Wave&&peakStart==Start&&peakSpan==Span&&peakShift==AudioShift&&peakWidth==Width)return;
   peakSource=Wave;peakStart=Start;peakSpan=Span;peakShift=AudioShift;peakWidth=Width;peakLow=new float[2,Math.Max(1,Width)];peakHigh=new float[2,Math.Max(1,Width)];double moved=AudioShift-Wave.Shift;
   for(int c=0;c<2;c++)for(int x=74;x<Width-6;x++){float lo,hi;CalibrationMediaR5.Peaks(Wave,Time(x)-moved,Time(x+1)-moved,c,out lo,out hi);peakLow[c,x]=lo;peakHigh[c,x]=hi;}
  }
  public CalibrationCanvasR5(){DoubleBuffered=true;BackColor=Color.FromArgb(27,31,40);ForeColor=Color.White;}
  public float X(double t){return (float)(74+(t-Start)/Span*Math.Max(1,Width-80));}
  double Time(int x){return Start+(x-74)*Span/Math.Max(1,Width-80);}
  protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.X>=74&&Seek!=null)Seek(Time(e.X));}
  protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(Model==null)return;double time=Time(e.X);Montage model=Model;if(MidiOnlyR04&&MidiLanesR21.Count>0){int index=(int)Math.Floor((e.Y-24.0)/Math.Max(1,MidiLaneHeightR21));if(index>=0&&index<MidiLanesR21.Count)model=MidiLanesR21[index].Model;}var n=model==null?null:model.Notes.FirstOrDefault(a=>(Channel<0||a.Channel==Channel)&&time>=a.Start&&time<=a.Start+Math.Max(a.Duration,Span*5/Math.Max(1,Width-80)));Synkoz.Language945.TipR15(tip,this,time.ToString("F6")+" s"+(n==null?"":" · Ch "+(n.Channel+1)+" · note "+n.Note+" · vélocité "+n.Velocity+" · "+n.Start.ToString("F6")+" → "+(n.Start+n.Duration).ToString("F6")+" s"));}
  protected override void Dispose(bool disposing){if(disposing)tip.Dispose();base.Dispose(disposing);}
  protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;if(MidiOnlyR04&&MidiLanesR21.Count>0){PaintMidiLanesR21(g);return;}int ruler=24,waveBottom=MidiOnlyR04?0:Math.Max(90,Height/2),midiTop=waveBottom+24;
   if(!MidiOnlyR04)g.DrawString("Audio mono (G + D) / 2",Font,Brushes.LightCyan,2,30);g.DrawString("MIDI fixe",Font,Brushes.LightGreen,2,midiTop);
   double tick=Math.Pow(10,Math.Floor(Math.Log10(Span/8)));if(Span/tick>16)tick*=5;else if(Span/tick>10)tick*=2;
   var clip=g.Save();g.SetClip(new Rectangle(74,0,Math.Max(1,Width-80),Height));
   if(MidiOnlyR04)AudioRulerR05.Guides(g,Model,SecondsR05,Start,Span,74,Width-6,0,Height);else AudioRulerR05.Time(g,Font,Model,SecondsR05,Start,Span,74,Width-6,0,Height);
   if(!MidiOnlyR04){PreparePeaks();float mid=ruler+(waveBottom-ruler)/2f,scale=(waveBottom-ruler)/2f-3;g.DrawLine(Pens.Gray,74,mid,Width,mid);
    if(Wave!=null)for(int x=74;x<Width-6;x++){float low=(peakLow[0,x]+peakLow[1,x])/2,high=(peakHigh[0,x]+peakHigh[1,x])/2;g.DrawLine(Pens.Cyan,x,mid-(float)Math.Min(1,high*Gain)*scale,x,mid-(float)Math.Max(-1,low*Gain)*scale);}
   if(Wave==null)g.DrawString(WaveMessage,Font,Brushes.Gray,90,45);
   g.DrawLine(Pens.Gray,74,waveBottom+6,Width,waveBottom+6);}
   if(Model!=null){
    if(Starts){float x=X(0);g.DrawLine(Pens.Orange,x,18,x,Height);g.DrawString(Model.Beats.Count>=2?"Start / zéro musical":"Zéro montage (Start absent)",Font,Brushes.Orange,x+3,waveBottom+8);}
    var visible=Model.Notes.Where(n=>(Channel<0||n.Channel==Channel)&&n.Start<Start+Span&&n.Start+n.Duration>=Start).ToArray();
    if(Notes){int low=visible.Length==0?0:visible.Min(n=>n.Note),high=visible.Length==0?127:visible.Max(n=>n.Note);float lane=Math.Min(20,(Height-midiTop-5)/(float)Math.Max(1,high-low+1));
     foreach(var n in visible){float x=X(n.Start),end=X(n.Start+n.Duration),y=midiTop+(high-n.Note)*lane;g.FillRectangle(Brushes.MediumSeaGreen,x,y,Math.Max(2,end-x),Math.Max(2,lane-2));g.DrawLine(Pens.LightGreen,x,y,x,y+Math.Max(2,lane-2));if(lane>=12&&end-x>=35)g.DrawString(n.Note+" / Ch"+(n.Channel+1),Font,Brushes.Black,x+2,y);}
     foreach(var n in Model.Triggers.Where(n=>(Channel<0||n.Channel==Channel)&&n.Time>=Start&&n.Time<=Start+Span)){float x=X(n.Time);g.DrawLine(Pens.Lime,x,waveBottom+7,x,waveBottom+13);}
    }
    if(CC)foreach(var c in Model.CC.Where(c=>(Channel<0||c.Channel==Channel)&&c.Time>=Start&&c.Time<Start+Span)){float x=X(c.Time);g.DrawLine(Pens.Violet,x,midiTop,x,Height);g.DrawString("CC"+c.Number+"="+c.Value,Font,Brushes.Violet,x+2,Height-17);}
    if(visible.Length==0&&Notes)g.DrawString("Aucune note sur cette zone / ce canal",Font,Brushes.Gray,90,midiTop+10);
   }
   float cx=X(CursorTime);g.DrawLine(Pens.Yellow,cx,0,cx,Height);g.Restore(clip);
  }
  void PaintMidiLanesR21(Graphics g){
   int ruler=24,count=MidiLanesR21.Count,laneHeight=MidiLaneHeightR21;AudioRulerR05.Time(g,Font,Model,SecondsR05,Start,Span,74,Width-6,0,ruler);
   for(int i=0;i<count;i++){var lane=MidiLanesR21[i];int top=ruler+i*laneHeight,bottom=top+laneHeight;g.DrawLine(Pens.DimGray,0,top,Width,top);
    using(var marker=new SolidBrush(lane.Color))g.FillRectangle(marker,0,top+1,3,laneHeight-2);
    g.DrawString(lane.Label,Font,Brushes.White,7,top+3);
    if(lane.Locked){DrawPadlockR21(g,7,top+19);g.DrawString("Repère",Font,Brushes.Gold,23,top+18);}else{double ms=lane.Shift*1000;g.DrawString(ms.ToString("+0.###;-0.###;0",Engine.Inv)+" ms",Font,Brushes.Silver,7,top+18);}
    g.DrawLine(Pens.DimGray,0,bottom,Width,bottom);
   }
   var clip=g.Save();g.SetClip(new Rectangle(74,0,Math.Max(1,Width-80),Height));
   if(Starts){float startX=X(0);if(startX>=74&&startX<=Width)g.DrawLine(Pens.Orange,startX,18,startX,Height);}
   for(int i=0;i<count;i++){var lane=MidiLanesR21[i];int top=ruler+i*laneHeight,bottom=top+laneHeight;var model=lane.Model;if(model==null)continue;var visible=model.Notes.Where(n=>(Channel<0||n.Channel==Channel)&&n.Start<Start+Span&&n.Start+n.Duration>=Start).ToArray();
    if(Notes){int low=visible.Length==0?0:visible.Min(n=>n.Note),high=visible.Length==0?127:visible.Max(n=>n.Note);float areaTop=top+32,areaBottom=top+laneHeight-4,scale=Math.Max(2,(areaBottom-areaTop)/Math.Max(1,high-low+1));
     using(var noteBrush=new SolidBrush(lane.Color))foreach(var n in visible){float x=X(n.Start),end=X(n.Start+n.Duration),y=areaTop+(high-n.Note)*scale;g.FillRectangle(noteBrush,x,y,Math.Max(2,end-x),Math.Max(2,scale-1));}}
    if(Starts)foreach(var t in model.Triggers.Where(t=>(Channel<0||t.Channel==Channel)&&t.Time>=Start&&t.Time<=Start+Span)){float x=X(t.Time);g.DrawLine(Pens.Lime,x,top+24,x,top+30);}
    if(CC)foreach(var c in model.CC.Where(c=>(Channel<0||c.Channel==Channel)&&c.Time>=Start&&c.Time<Start+Span)){float x=X(c.Time);g.DrawLine(Pens.Violet,x,top+24,x,bottom-2);}
    if(visible.Length==0&&Notes)g.DrawString("Aucune note sur cette zone / ce canal",Font,Brushes.Gray,90,top+34);
   }
   float cx=X(CursorTime);g.DrawLine(Pens.Yellow,cx,0,cx,Height);g.Restore(clip);
  }
  static void DrawPadlockR21(Graphics g,int x,int y){using(var pen=new Pen(Color.Gold,1.5f)){g.DrawArc(pen,x+2,y,x+8,7,180,180);g.DrawRectangle(pen,x,y+5,12,9);}}
 }
}
