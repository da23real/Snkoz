using System;using System.Linq;using System.Drawing;using System.Collections.Generic;using System.Windows.Forms;
namespace Synkoz {
 public sealed partial class SourceFlagsR67 {public int PreviewXR77=-1,PreviewYR77=-1;}
 public sealed partial class CompositionSettingsR21 {public int MosaicHeightR77=245;}
 internal sealed partial class CompositionLiveR60 {
  internal Action<GraphNode15> EditSourceR77;
  readonly List<Panel> viewOrderR82=new List<Panel>();Panel selectedViewR82;bool arrangingR82;
  void SetupMosaicR77(FlowLayoutPanel bar){
   mosaic.Height=Math.Max(100,Math.Min(330,composition.MosaicHeightR77));
   var splitter=new Splitter{Dock=DockStyle.Bottom,Height=5,MinSize=100,MinExtra=230,BackColor=Color.DimGray};Controls.Add(splitter);Controls.SetChildIndex(splitter,Controls.GetChildIndex(mosaic));
   splitter.SplitterMoved+=delegate{composition.MosaicHeightR77=mosaic.Height;if(changed!=null)changed();};
   var tidy=new Synkoz.RoundedButtonR15{Text="Ranger les vues",AutoSize=true};bar.Controls.Add(tidy);tidy.Click+=delegate{viewOrderR82.Clear();viewOrderR82.AddRange(mosaic.Controls.OfType<Panel>());ArrangeViewsR82();SaveViewOrderR82();};mosaic.Resize+=delegate{ArrangeViewsR82();};
  }
  void LoadViewOrderR82(){viewOrderR82.Clear();viewOrderR82.AddRange(mosaic.Controls.OfType<Panel>().OrderBy(p=>((SourceFlagsR67)p.Tag).PreviewYR77<0?int.MaxValue:((SourceFlagsR67)p.Tag).PreviewYR77).ThenBy(p=>((SourceFlagsR67)p.Tag).PreviewXR77));selectedViewR82=null;ArrangeViewsR82();}
  void ArrangeViewsR82(){if(arrangingR82)return;arrangingR82=true;try{var visible=viewOrderR82.Where(p=>!p.IsDisposed&&((SourceFlagsR67)p.Tag).Preview).ToArray();mosaic.Visible=!PlaybackOnlyR86&&visible.Length>0;int available=Math.Max(100,mosaic.Width-SystemInformation.VerticalScrollBarWidth);int cols=Math.Max(1,available/241);if(cols==1&&available>=386)cols=2;int cellWidth=Math.Min(235,available/cols-6),stride=cellWidth+6,cellHeight=(cellWidth-4)*9/16+4,rowStride=cellHeight+6;int row=0;int topPadR87=(thumbStripR87!=null&&thumbStripR87.Visible)?thumbStripR87.Height:0;foreach(var p in visible){p.SetBounds((row%cols)*stride+mosaic.AutoScrollPosition.X,topPadR87+(row/cols)*rowStride+mosaic.AutoScrollPosition.Y,cellWidth,cellHeight);row++;}mosaic.AutoScrollMinSize=new Size(0,topPadR87+((visible.Length+cols-1)/cols)*rowStride);}finally{arrangingR82=false;}}
  void SaveViewOrderR82(){for(int i=0;i<viewOrderR82.Count;i++){var f=(SourceFlagsR67)viewOrderR82[i].Tag;f.PreviewXR77=0;f.PreviewYR77=i*170;}if(changed!=null)changed();}
  void SelectViewR82(Panel shell){if(selectedViewR82!=null&&!selectedViewR82.IsDisposed)selectedViewR82.BackColor=SystemColors.Control;selectedViewR82=shell;shell.BackColor=Color.DodgerBlue;shell.Focus();}
  void MoveViewR82(Panel shell,int delta){var visible=viewOrderR82.Where(p=>((SourceFlagsR67)p.Tag).Preview).ToList();int index=visible.IndexOf(shell),target=index+delta;if(index<0||target<0||target>=visible.Count)return;int from=viewOrderR82.IndexOf(shell),to=viewOrderR82.IndexOf(visible[target]);viewOrderR82.RemoveAt(from);viewOrderR82.Insert(to,shell);ArrangeViewsR82();SaveViewOrderR82();mosaic.ScrollControlIntoView(shell);}
  void PlaceViewR77(Panel shell,PictureBox tile,Label caption,GraphNode15 source){
   shell.Tag=composition.FlagsR67(source.Id);var cell=shell as PreviewCellR82;if(cell!=null)cell.MoveKeyR82=key=>MoveViewR82(shell,key==Keys.Up?-1:1);
   Point down=Point.Empty;bool moving=false,moved=false;
   foreach(Control grip in new Control[]{tile,caption}){
    grip.Cursor=Cursors.Hand;
    grip.MouseDown+=(sender,e)=>{if(e.Button!=MouseButtons.Left)return;SelectViewR82(shell);down=grip.PointToScreen(e.Location);moving=true;moved=false;grip.Capture=true;};
    grip.MouseMove+=(sender,e)=>{if(!moving)return;Point at=grip.PointToScreen(e.Location);if(Math.Abs(at.X-down.X)>SystemInformation.DragSize.Width/2||Math.Abs(at.Y-down.Y)>SystemInformation.DragSize.Height/2)moved=true;};
    grip.MouseUp+=(sender,e)=>{if(!moving)return;moving=false;grip.Capture=false;if(!moved)return;Point at=mosaic.PointToClient(grip.PointToScreen(e.Location));var target=viewOrderR82.FirstOrDefault(p=>p.Visible&&p.Bounds.Contains(at));if(target==null||target==shell)return;int to=viewOrderR82.IndexOf(target);viewOrderR82.Remove(shell);viewOrderR82.Insert(to,shell);ArrangeViewsR82();SaveViewOrderR82();};
    grip.MouseCaptureChanged+=delegate{moving=false;};
    grip.DoubleClick+=delegate{if(EditSourceR77!=null&&CanConfigureR82()){EditSourceR77(source);lastDraw=-1;}};
   }
   var menu=new Synkoz.ContextMenuR15();var edit=menu.Items.Add("Paramètres MIDI de cette source…");edit.Click+=delegate{if(EditSourceR77!=null&&CanConfigureR82()){EditSourceR77(source);lastDraw=-1;}};tile.ContextMenuStrip=caption.ContextMenuStrip=menu;shell.Disposed+=delegate{menu.Dispose();};
   Synkoz.Language945.TipR15(tipsR82,caption,"Sélectionner puis ↑ / ↓ pour déplacer la vue ; glisser vers une autre case.");
  }
 }
}
