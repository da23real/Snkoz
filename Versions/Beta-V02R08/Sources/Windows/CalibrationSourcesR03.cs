using System;using System.Drawing;using System.Linq;using System.Collections.Generic;using System.Windows.Forms;
namespace Synkoz {
 public sealed partial class CalibrationR5 {
  sealed class SourceCardR03 {internal int Track;internal Panel Panel,Options;internal Label Title,AudioOnly;internal PictureBox Picture;internal int Rows;}
  readonly List<SourceCardR03> sourceCardsR03=new List<SourceCardR03>();
  readonly Dictionary<CalibrationSourceR44,CheckBox> shiftChecksR03=new Dictionary<CalibrationSourceR44,CheckBox>();
  readonly Dictionary<CalibrationSourceR44,CheckBox> previewChecksR03=new Dictionary<CalibrationSourceR44,CheckBox>();
  bool layingOutR03;
  void BuildSourcesR03(){
   selectors.Name="LatencySourcesR03";selectors.BackColor=Color.FromArgb(31,34,40);selectors.Padding=new Padding(4);
   foreach(var trackGroup in group.Sources.GroupBy(s=>s.Track)){
    int track=trackGroup.Key;var card=new SourceCardR03{Track=track,Rows=trackGroup.Count()};card.Panel=new Panel{Name="LatencySourceR03_"+track,BackColor=Color.Black,Margin=new Padding(4)};
    card.Title=new Label{Text=(track+1)+" · "+Sources936.Label(draft.Tracks[track]),AutoEllipsis=true,BackColor=Color.Black,ForeColor=Color.White,Height=24,Padding=new Padding(5,3,0,0)};card.Panel.Controls.Add(card.Title);
    var video=trackGroup.FirstOrDefault(s=>s.Video);if(video!=null){card.Picture=new PictureBox{BackColor=Color.Black,SizeMode=PictureBoxSizeMode.Zoom};card.Panel.Controls.Add(card.Picture);pictures[video]=card.Picture;}
    else{card.AudioOnly=new Label{Text="Source audio",TextAlign=ContentAlignment.MiddleCenter,ForeColor=Color.Silver,BackColor=Color.Black};card.Panel.Controls.Add(card.AudioOnly);}
    card.Options=new Panel{BackColor=Color.FromArgb(25,28,33),ForeColor=Color.White};card.Panel.Controls.Add(card.Options);int row=0;
    foreach(var source in trackGroup){var s=source;int y=row++*27;var label=new Label{Text=s.Video?"Vidéo":"Audio",ForeColor=Color.White,Bounds=new Rectangle(4,y+5,43,20)};var shift=new CheckBox{Text="Décaler",Checked=s.Shift,Tag=s,ForeColor=Color.White,Bounds=new Rectangle(48,y+2,70,23)};var preview=new CheckBox{Text="Preview",Checked=s.Preview,ForeColor=Color.White,Bounds=new Rectangle(120,y+2,70,23)};var value=new Label{ForeColor=Color.White,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleRight,Bounds=new Rectangle(192,y+4,83,21)};values[s]=value;shiftChecksR03[s]=shift;previewChecksR03[s]=preview;card.Options.Controls.AddRange(new Control[]{label,shift,preview,value});
     shift.CheckedChanged+=delegate{if(filling)return;group.Rebase();delta.Set(0);s.Shift=shift.Checked;};
     preview.CheckedChanged+=delegate{s.Preview=preview.Checked;Stop();UpdatePreviewR03();Schedule();};
    }
    sourceCardsR03.Add(card);selectors.Controls.Add(card.Panel);
   }
   selectors.Resize+=delegate{LayoutSourcesR03();};LayoutSourcesR03();
  }
  void LayoutSourcesR03(){
   if(layingOutR03||selectors.IsDisposed)return;layingOutR03=true;selectors.SuspendLayout();try{
    int width=Math.Max(300,selectors.ClientSize.Width-30);selectors.FlowDirection=FlowDirection.LeftToRight;selectors.WrapContents=true;
    int columns=Math.Max(1,width/300),tileWidth=Math.Max(284,(width-columns*8)/columns);
    foreach(var card in sourceCardsR03){int w=tileWidth,h=206;card.Panel.Size=new Size(w,h);Control surface=card.Picture!=null?(Control)card.Picture:card.AudioOnly;card.Title.Parent=surface;card.Options.Parent=surface;surface.SetBounds(0,0,w,h);card.Title.SetBounds(0,0,w,24);card.Options.SetBounds(0,h-card.Rows*27,w,card.Rows*27);card.Title.BringToFront();card.Options.BringToFront();}
    selectors.AutoScrollMinSize=new Size(0,((sourceCardsR03.Count+columns-1)/columns)*214+8);UpdateCardReferencesR05();
   }finally{selectors.ResumeLayout();selectors.PerformLayout();layingOutR03=false;}
  }
  void UpdatePreviewR03(){foreach(var pair in pictures)if(!pair.Key.Preview&&pair.Value.Image!=null){var old=pair.Value.Image;pair.Value.Image=null;old.Dispose();}ShowFrames();}
  void RebuildVideos(){UpdatePreviewR03();LayoutSourcesR03();UpdateValues();}
 }
}
