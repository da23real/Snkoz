using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace Synkoz {
 public sealed class MidiLaneR21 {
  internal int Track;internal string Label;internal bool Locked;internal double Shift;internal Montage Model;internal Color Color;
 }
 public sealed partial class CalibrationR5 {
  Button selectionButtonR21;FlowLayoutPanel topExtraR21,videoStripR21;Panel timelineHostR21,emptyR21,audioScrollR21,audioLanesPanelR21,midiScrollR21;TableLayoutPanel audioSectionR21,midiSectionR21;SplitContainer audioMidiSplitR21;Control navR21;RowStyle topRowR21,videoRowR21;bool latencyLayoutReadyR21,settingSplitR21;
  void InstallLatencyLayoutR21(TableLayoutPanel layout,Control nav,Control footer,FlowLayoutPanel top,FlowLayoutPanel filters){
   navR21=nav;latencyLayoutReadyR21=true;layout.SuspendLayout();layout.Controls.Clear();layout.RowCount=5;layout.RowStyles.Clear();
   topRowR21=new RowStyle(SizeType.Absolute,76);videoRowR21=new RowStyle(SizeType.Absolute,190);layout.RowStyles.Add(topRowR21);layout.RowStyles.Add(videoRowR21);layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,34));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,36));
   videoStripR21=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true,WrapContents=false,FlowDirection=FlowDirection.LeftToRight,BackColor=Color.FromArgb(23,26,31),Padding=new Padding(4)};
   timelineHostR21=new Panel{Dock=DockStyle.Fill,BackColor=Color.FromArgb(27,31,40)};
   emptyR21=new Panel{Dock=DockStyle.Fill,BackColor=Color.FromArgb(27,31,40)};
   var emptyCenter=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3};emptyCenter.RowStyles.Add(new RowStyle(SizeType.Percent,50));emptyCenter.RowStyles.Add(new RowStyle(SizeType.AutoSize));emptyCenter.RowStyles.Add(new RowStyle(SizeType.Percent,50));
   var emptyLabel=new Label{Text="Aucune source affichée",AutoSize=true,ForeColor=Color.White,Font=new Font(Font.FontFamily,12f,FontStyle.Regular),TextAlign=ContentAlignment.MiddleCenter};var emptyButton=Button("Choisir les sources…",OpenSelectionR21);emptyButton.Anchor=AnchorStyles.None;
   var emptyMiddle=new FlowLayoutPanel{AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,Anchor=AnchorStyles.None};emptyMiddle.Controls.Add(emptyLabel);emptyMiddle.Controls.Add(emptyButton);emptyCenter.Controls.Add(emptyMiddle,0,1);emptyR21.Controls.Add(emptyCenter);
   audioSectionR21=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,BackColor=Color.FromArgb(27,31,40)};audioSectionR21.RowStyles.Add(new RowStyle(SizeType.Absolute,22));audioSectionR21.RowStyles.Add(new RowStyle(SizeType.Percent,100));
   audioRulerR04=new AudioRulerLaneR04{Dock=DockStyle.Fill,Height=22,Margin=new Padding(0,0,SystemInformation.VerticalScrollBarWidth,0)};audioSectionR21.Controls.Add(audioRulerR04,0,0);
   audioScrollR21=new Panel{Dock=DockStyle.Fill,AutoScroll=true,BackColor=Color.FromArgb(27,31,40)};audioLanesPanelR21=new Panel{Left=0,Top=0,Height=1};audioScrollR21.Controls.Add(audioLanesPanelR21);audioSectionR21.Controls.Add(audioScrollR21,0,1);
   midiSectionR21=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,BackColor=Color.FromArgb(27,31,40)};midiSectionR21.RowStyles.Add(new RowStyle(SizeType.Absolute,28));midiSectionR21.RowStyles.Add(new RowStyle(SizeType.Percent,100));
   filters.Dock=DockStyle.Fill;filters.Height=26;if(filters.Parent!=null)filters.Parent.Controls.Remove(filters);midiSectionR21.Controls.Add(filters,0,0);
   midiScrollR21=new Panel{Dock=DockStyle.Fill,AutoScroll=true,BackColor=Color.FromArgb(27,31,40)};canvas.Dock=DockStyle.None;canvas.Left=0;canvas.Top=0;canvas.MidiOnlyR04=true;midiScrollR21.Controls.Add(canvas);midiSectionR21.Controls.Add(midiScrollR21,0,1);
   audioMidiSplitR21=new SplitContainer{Orientation=Orientation.Horizontal,Dock=DockStyle.Fill,Panel1MinSize=80,Panel2MinSize=80,SplitterWidth=10};audioMidiSplitR21.Panel1.Controls.Add(audioSectionR21);audioMidiSplitR21.Panel2.Controls.Add(midiSectionR21);ConfigureGripR05(audioMidiSplitR21,"Audio / MIDI");
   timelineHostR21.Controls.Add(audioMidiSplitR21);timelineHostR21.Controls.Add(emptyR21);
   layout.Controls.Add(top,0,0);layout.Controls.Add(videoStripR21,0,1);layout.Controls.Add(timelineHostR21,0,2);layout.Controls.Add(nav,0,3);layout.Controls.Add(footer,0,4);
   audioScrollR21.Resize+=delegate{ResizeLatencySectionsR21();};midiScrollR21.Resize+=delegate{ResizeLatencySectionsR21();};audioMidiSplitR21.Resize+=delegate{ResizeLatencySectionsR21();};
   layout.ResumeLayout();ResizeLatencySectionsR21();UpdateLatencyVisibilityR21();
  }
  bool HasLatencySourcesR21(){return group.Sources.Any(s=>s.Preview);}
  void OpenSelectionR21(){if(closed)return;bool shifts=false;using(var dialog=new LatencySelectionR21(group,draft)){if(dialog.ShowDialog(this)!=DialogResult.OK)return;shifts=dialog.ShiftChanged;}group.Rebase();delta.Set(0);if(shifts)dirty=true;Stop();RebuildLatencyR21();if(HasLatencySourcesR21())Move(frame);}
  void RebuildLatencyR21(){if(!latencyLayoutReadyR21)return;BuildVideoCardsR21();BuildAudioLanesR21();BuildMidiLanesR21();UpdateLatencyVisibilityR21();UpdateValues();UpdateLatencyWavesR04();}
  void BuildVideoCardsR21(){
   foreach(var picture in pictures.Values){if(picture.Image!=null){var image=picture.Image;picture.Image=null;image.Dispose();}}
   pictures.Clear();values.Clear();sourceCardsR03.Clear();foreach(Control child in videoStripR21.Controls)child.Dispose();videoStripR21.Controls.Clear();
   int index=0;foreach(var source in group.Sources.Where(s=>s.Video&&s.Preview).OrderBy(s=>s.Track)){
    var cardPanel=new Panel{Width=300,Height=170,BackColor=Color.Black,Margin=new Padding(4),Tag=source};var title=new Label{Text=(source.Track+1)+" · "+Sources936.Label(draft.Tracks[source.Track])+(source.Shift?"":" · 🔒 Repère"),Bounds=new Rectangle(0,0,300,24),BackColor=Color.Black,ForeColor=source.Shift?Color.White:Color.Gold,AutoEllipsis=true,Padding=new Padding(5,3,0,0)};var picture=new PictureBox{Bounds=new Rectangle(0,24,300,126),BackColor=Color.Black,SizeMode=PictureBoxSizeMode.Zoom};var value=new Label{Bounds=new Rectangle(0,150,300,20),BackColor=Color.Black,ForeColor=Color.White,TextAlign=ContentAlignment.MiddleRight,Padding=new Padding(0,0,5,0)};var options=new Panel{Bounds=new Rectangle(0,170,300,0),BackColor=Color.Black};cardPanel.Controls.Add(picture);cardPanel.Controls.Add(value);cardPanel.Controls.Add(title);cardPanel.Controls.Add(options);
    pictures[source]=picture;values[source]=value;sourceCardsR03.Add(new SourceCardR03{Track=source.Track,Panel=cardPanel,Picture=picture,Title=title,Options=options,AudioOnly=null,Rows=1});videoStripR21.Controls.Add(cardPanel);index++;
   }
   videoStripR21.Visible=index>0;
  }
  void BuildAudioLanesR21(){
   audioLanesR04.Clear();foreach(Control child in audioLanesPanelR21.Controls)child.Dispose();audioLanesPanelR21.Controls.Clear();var selected=group.Sources.Where(s=>!s.Video&&!s.Midi&&s.Preview).OrderBy(s=>s.Track).ToArray();int index=0;
   foreach(var source in selected){var lane=new AudioLaneR04{Title=(source.Track+1)+" · "+Sources936.Label(draft.Tracks[source.Track])+(source.Shift?"":" · 🔒 Repère"),Height=96,Top=index*96,Left=0};lane.Seek=t=>Move(CalibrationTimeR5.Frame(t));audioLanesR04[source]=lane;audioLanesPanelR21.Controls.Add(lane);index++;}
   audioLanesPanelR21.Height=Math.Max(1,index*96);audioSectionR21.Visible=index>0;
  }
  void BuildMidiLanesR21(){
   canvas.MidiLanesR21.Clear();var selected=group.Sources.Where(s=>s.Midi&&s.Preview).OrderBy(s=>s.Track).ToArray();var colors=new[]{Color.MediumSeaGreen,Color.DeepSkyBlue,Color.Orange,Color.MediumPurple,Color.Gold,Color.Tomato};int index=0;
   foreach(var source in selected){canvas.MidiLanesR21.Add(new MidiLaneR21{Track=source.Track,Label=(source.Track+1)+" · "+MidiShiftR21Util.Label(draft,source.Track),Locked=!source.Shift,Shift=source.Value(draft),Model=MidiProjection942.BuildTrack(draft,source.Track),Color=colors[index%colors.Length]});index++;}
   canvas.MidiOnlyR04=true;midiSectionR21.Visible=index>0;UpdateMidiCanvasR21();canvas.Invalidate();
  }
  void RefreshMidiLanesR21(){
   foreach(var lane in canvas.MidiLanesR21){var source=group.Sources.FirstOrDefault(s=>s.Midi&&s.Track==lane.Track);if(source==null)continue;lane.Locked=!source.Shift;lane.Shift=source.Value(draft);lane.Model=MidiProjection942.BuildTrack(draft,lane.Track);}
   canvas.Invalidate();
  }
  void UpdateMidiCanvasR21(){if(midiScrollR21==null||canvas==null)return;int width=Math.Max(1,midiScrollR21.ClientSize.Width-(midiScrollR21.VerticalScroll.Visible?0:SystemInformation.VerticalScrollBarWidth));canvas.Width=width;canvas.Height=Math.Max(24,24+canvas.MidiLanesR21.Count*canvas.MidiLaneHeightR21);midiScrollR21.AutoScrollMinSize=new Size(0,canvas.Height);}
  void ResizeLatencySectionsR21(){
   if(!latencyLayoutReadyR21)return;
   int width=Math.Max(1,audioScrollR21.ClientSize.Width-(audioScrollR21.VerticalScroll.Visible?0:SystemInformation.VerticalScrollBarWidth));audioLanesPanelR21.Width=width;audioRulerR04.Width=width;foreach(var lane in audioLanesR04.Values)lane.Width=width;
   UpdateMidiCanvasR21();
   if(!settingSplitR21&&!audioMidiSplitR21.Panel1Collapsed&&!audioMidiSplitR21.Panel2Collapsed){int height=audioMidiSplitR21.ClientSize.Height;if(height>180){int minimum=Math.Max(audioMidiSplitR21.Panel1MinSize,22+audioLanesR04.Count*96+8),maximum=height-audioMidiSplitR21.Panel2MinSize-audioMidiSplitR21.SplitterWidth;settingSplitR21=true;audioMidiSplitR21.SplitterDistance=Math.Max(audioMidiSplitR21.Panel1MinSize,Math.Min(maximum,minimum));audioMidiSplitR21.Panel1.PerformLayout();audioMidiSplitR21.Panel2.PerformLayout();settingSplitR21=false;}}
  }
  void UpdateLatencyVisibilityR21(){
   bool hasVideo=videoStripR21.Controls.Count>0,hasAudio=audioLanesR04.Count>0,hasMidi=canvas.MidiLanesR21.Count>0,timeline=hasAudio||hasMidi,any=hasVideo||timeline;
   videoStripR21.Visible=hasVideo;if(videoRowR21!=null)videoRowR21.Height=hasVideo?190:0;
   topExtraR21.Visible=any;if(topRowR21!=null)topRowR21.Height=any?76:44;
   navR21.Visible=any;audioSectionR21.Visible=hasAudio;midiSectionR21.Visible=hasMidi;
   audioMidiSplitR21.Panel1Collapsed=!hasAudio;audioMidiSplitR21.Panel2Collapsed=!hasMidi;audioMidiSplitR21.Visible=timeline;
   emptyR21.Visible=!any;if(timeline)timelineHostR21.Controls.SetChildIndex(audioMidiSplitR21,0);else if(!any)emptyR21.BringToFront();if(hasAudio&&hasMidi)ResizeLatencySectionsR21();
   status.Text=any?"Prêt · + retarde, − avance · pistes MIDI sélectionnées":"Choisissez les sources audio, vidéo ou MIDI à afficher.";
  }
 }
}
