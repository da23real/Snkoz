using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Synkoz;

internal static partial class TestsFinal99 {
 static void InitializeDefaultsPreservesSaved98(){
  var settings=new CompositionSettingsR21();var saved0=new GraphNode15{Kind=GraphKind15.Video,Name="Saved S1"};saved0.PlacementR4.X=71;var saved3=new GraphNode15{Kind=GraphKind15.Video,Name="Saved S4"};saved3.PlacementR4.X=82;LayoutsR91.Capture(settings,0,new[]{saved0});LayoutsR91.Capture(settings,3,new[]{saved3});var baseline=new GraphNode15{Kind=GraphKind15.Video,Name="Initial"};baseline.PlacementR4.X=15;LayoutsR91.InitializeDefaults(settings,new[]{baseline});
  Check(Enumerable.Range(0,LayoutsR91.Count).All(i=>LayoutsR91.Has(settings,i))&&Math.Abs(LayoutsR91.Slot(settings,0).Sources.Single().PlacementR4.X-71)<.001&&Math.Abs(LayoutsR91.Slot(settings,3).Sources.Single().PlacementR4.X-82)<.001&&Math.Abs(LayoutsR91.Slot(settings,1).Sources.Single().PlacementR4.X-15)<.001,"Default initialization fills only missing SX and preserves saved layouts");
 }
 static void ManualLayouts98(){
  var m=Model();m.StudioR49=new CompositionSettingsR21();var track=new Track{ShortName="Synthetic",Video=new Device{Video=true,Name="Synthetic"}};m.Tracks.Add(track);m.StudioR49.Steps[0].Sources.Add(new GraphNode15{Kind=GraphKind15.Video,Name="Synthetic",MediaTrack=track.SourceKey15});
  using(var host=new Form()){host.Show();var win=CompositionWorkspaceR60.Open(host,m,()=>{},false);win.Size=new Size(1280,720);Pump(60);var tabs=All(win).OfType<TabControl>().First(x=>x.TabPages.Cast<TabPage>().Any(p=>p.Text=="Cinéma"));tabs.SelectedIndex=0;Pump(40);
   var s2=All(tabs.SelectedTab).OfType<Button>().First(b=>b.Text=="S2");var save=s2.ContextMenuStrip.Items.Cast<ToolStripItem>().FirstOrDefault(i=>i.Text=="Conserver la disposition");Check(save!=null,"SX right-click has explicit arrangement save");var layout=All(tabs.SelectedTab).OfType<CompositionLayoutR22>().Single();var settings=layout.Timeline.Editor.Settings;double defaultX=LayoutsR91.Slot(settings,0).Sources.Single().PlacementR4.X;
   Check(Enumerable.Range(0,LayoutsR91.Count).All(i=>LayoutsR91.Has(settings,i)&&Math.Abs(LayoutsR91.Slot(settings,i).Sources.Single().PlacementR4.X-defaultX)<.001),"All SX start with independent copies of the initial arrangement");
   var current=settings.Steps[0].Sources.Single();current.PlacementR4.X=37;save.PerformClick();Pump(20);var slot=LayoutsR91.Slot(settings,1);Check(Math.Abs(slot.Sources.Single().PlacementR4.X-37)<.001&&Math.Abs(LayoutsR91.Slot(settings,0).Sources.Single().PlacementR4.X-defaultX)<.001,"Manual save changes only the chosen SX");
   current.PlacementR4.X=88;Pump(700);Check(Math.Abs(slot.Sources.Single().PlacementR4.X-37)<.001,"Unsaved edits do not overwrite an SX in the background");
   s2.PerformClick();Pump(40);Check(Math.Abs(settings.Steps[0].Sources.Single().PlacementR4.X-37)<.001,"Selecting an SX restores its saved arrangement");var s1=All(tabs.SelectedTab).OfType<Button>().First(b=>b.Text=="S1");s1.PerformClick();Pump(40);Check(Math.Abs(settings.Steps[0].Sources.Single().PlacementR4.X-defaultX)<.001,"Editing another SX leaves S1 at its own default");
   double duration=layout.Timeline.Editor.Duration;layout.Seek.Value=5000;Pump(20);Check(Math.Abs(layout.Timeline.Position-duration*.5)<1.0/30,"Composition seek bar moves the preview timeline");
   var editCaption=(Label)Get(layout,"editCaption");var viewCaption=(Label)Get(layout,"viewCaption");var preview=All(layout).OfType<Preview936>().Single();var renderHost=((Control)Get(preview,"player")).Parent;Check(layout.Seek.TickStyle==TickStyle.None&&editCaption.ForeColor==Color.White&&viewCaption.ForeColor==Color.White&&editCaption.Visible&&viewCaption.Visible&&viewCaption.Width>0&&viewCaption.Height>0&&editCaption.Location==new Point(8,5)&&viewCaption.Location==new Point(8,5)&&ReferenceEquals(editCaption.Parent,layout.Canvas)&&ReferenceEquals(viewCaption.Parent,renderHost)&&layout.Canvas.Controls.GetChildIndex(editCaption)==0&&renderHost.Controls.GetChildIndex(viewCaption)==0,"Composition captions overlay the top-left of each preview and seek bar has no ticks");
   var edit=(Control)Get(layout,"edit");var view=(Control)Get(layout,"view");Check(layout.Seek.Orientation==Orientation.Horizontal&&edit.Bottom<=layout.Seek.Top&&layout.Seek.Bottom<=view.Top,"Landscape seek bar fits between stacked previews");layout.Stacked=false;layout.PerformLayout();Check(layout.Seek.Orientation==Orientation.Vertical&&edit.Right<=layout.Seek.Left&&layout.Seek.Right<=view.Left,"Portrait seek bar fits between side-by-side previews");layout.Stacked=true;layout.PerformLayout();Pump(20);using(var image=new Bitmap(win.Width,win.Height)){win.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));image.Save(System.IO.Path.Combine(root,"Composition-1280x720.png"));}
   win.Size=new Size(1280,680);Pump(40);Check(win.Size.Width==1280&&win.Size.Height==680,"Composition window reaches 1280x680 ["+win.Size.Width+"x"+win.Size.Height+", client "+win.ClientSize.Width+"x"+win.ClientSize.Height+"]");layout.PerformLayout();using(var image=new Bitmap(win.Width,win.Height)){win.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));image.Save(System.IO.Path.Combine(root,"Composition-1280x680.png"));}
   Check(Math.Abs(slot.Sources.Single().PlacementR4.X-37)<.001,"Preview seeking leaves saved SX unchanged");win.Close();host.Close();
  }
 }
 static void StopPlaybackOnly98(){
  var m=Model();var settings=new CompositionSettingsR21();
  using(var form=new Form{Size=new Size(900,600)})using(var live=new CompositionLiveR60(m,settings,()=>{},0,8,true)){
   form.Controls.Add(live);form.Show();Pump(30);((Timer)Get(live,"timer")).Stop();var stop=(Button)Get(live,"stopR87");Check(stop.Enabled,"Cinema Stop is enabled in playback-only mode");live.Start(false);Pump(30);Check((bool)Get(live,"playing"),"Cinema playback starts before Stop test");stop.PerformClick();Pump(10);Check(!(bool)Get(live,"playing"),"Cinema Stop halts playback");form.Close();
  }
 }
}
