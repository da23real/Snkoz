using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
namespace Synkoz {
 public sealed partial class CompositionSettingsR21 {public bool SectionsR27;public int BarsR27=128;
  internal CompositionSettingsR21 Window27(CompositionStepR21 active,double local,double from,double until,bool erase){
   var copy=(CompositionSettingsR21)MemberwiseClone();
   
   var step=new CompositionStepR21{Start=active.Start,MutedR26=active.MutedR26};
   foreach(var n in active.Sources){
    var item=n.RenderCopyR19();bool armed=erase||FlagsR67(n.Id).Record;
    item.ControlsR12=n.ControlsR12.Select(b=>b.Window27(armed,from,until)).ToList();
    step.Sources.Add(item);
   }
   copy.Steps=new List<CompositionStepR21>{step};
   LayoutCallR93 last=null;foreach(var call in LayoutCallsR93)if(call.Time>=active.Start&&call.Time<=local&&(last==null||last.Time<call.Time))last=call;
   copy.LayoutCallsR93=new List<LayoutCallR93>();if(last!=null)copy.LayoutCallsR93.Add(last);
   return copy;
  }}
 public sealed partial class SourceBindingR12 {
  internal SourceBindingR12 Window27(bool armed,double from,double until){
   var b=(SourceBindingR12)MemberwiseClone();
   if(armed||!LocalR67||PointsR06!=null)b.TakeR67=new List<GraphEvent15>();
   if(armed||!LocalR67)b.PointsR06=null;
   else if(PointsR06!=null&&!Rate27&&Smooth27==0){
    int i=Math.Max(0,AutomationPassR67.Bound27(PointsR06,from,x=>x.Time)-1);
    b.PointsR06=PointsR06.GetRange(i,AutomationPassR67.Bound27(PointsR06,until,x=>x.Time,true)-i);
   }
   return b;
  }
 }
 internal static class SectionPlan27 {
  internal static double[] Grid(Montage m,double start,double stop,int bars){
   var times=new List<double>{start};
   if(bars>0){
    double first=MusicalTimeR11.Beat(m,start);
    for(int i=1;i<=100000;i++){
     double t=MusicalTimeR11.Time(m,first+i*4.0*bars);
     if(!(t>times.Last()+.00001)||t>=stop-.00001)break;
     times.Add(t);
    }
   }
   times.Add(stop);return times.ToArray();
  }
  internal static int Index(double[] grid,double time){
   int i=Array.BinarySearch(grid,time);return Math.Max(0,Math.Min(grid.Length-2,i<0?~i-1:i));
  }
  internal static string Duration(double t){int s=(int)Math.Ceiling(Math.Max(0,t)-.00001);return s/60+":"+(s%60).ToString("00");}
 }
 internal sealed partial class CompositionLiveR60 {
  readonly CheckBox split27=new CheckBox{Text="Sections",AutoSize=false,Width=82,Height=23};
  readonly ComboBox bars27=new ComboBox{Width=145,DropDownStyle=ComboBoxStyle.DropDownList};
  readonly Label info27=new Label{AutoEllipsis=true,Height=23,TextAlign=ContentAlignment.MiddleLeft};
  readonly ProgressBar load27=new ProgressBar{Visible=false,Style=ProgressBarStyle.Marquee,Height=16};
  double[] grid27; int part27;bool updating27,waiting27;
  double From27{get{return grid27==null?begin:grid27[part27];}}
  double Until27{get{return grid27==null?end:grid27[part27+1];}}
  bool Split27{get{return !PlaybackOnlyR86&&composition.SectionsR27;}}
  readonly List<int> choices27=new List<int>{16,32,64,128,256,512};
  void Setup27(){
   if(PlaybackOnlyR86)return;
   Controls.AddRange(new Control[]{split27,bars27,info27,load27});
   if(composition.BarsR27<1||composition.BarsR27>9999)composition.BarsR27=128;
   split27.Checked=composition.SectionsR27;
   Fill27();Plan27();
   split27.CheckedChanged+=delegate{
    if(updating27)return;
    if(!CanConfigureR82()){updating27=true;split27.Checked=composition.SectionsR27;updating27=false;return;}
    composition.SectionsR27=split27.Checked;Change27();
   };
   bars27.SelectedIndexChanged+=delegate{
    if(updating27||bars27.SelectedIndex<0)return;
    if(!CanConfigureR82()){Fill27();return;}
    if(bars27.SelectedIndex<choices27.Count)composition.BarsR27=choices27[bars27.SelectedIndex];
    else using(var form=new Form{Text="Durée en mesures",StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(255,72)}){
     var count=new NumericUpDown{Left=12,Top=18,Minimum=1,Maximum=9999,Value=composition.BarsR27};
     var ok=new Button{Left=145,Top=15,Width=95,Height=30,Text="Valider",DialogResult=DialogResult.OK};
     form.Controls.AddRange(new Control[]{count,ok});form.AcceptButton=ok;
     if(form.ShowDialog(FindForm())==DialogResult.OK)composition.BarsR27=(int)count.Value;
    }
    Fill27();Change27();
   };
  }
  void Fill27(){
   updating27=true;bars27.Items.Clear();
   if(!choices27.Contains(composition.BarsR27)){choices27.Add(composition.BarsR27);choices27.Sort();}
   foreach(int n in choices27)bars27.Items.Add(n+" mes. · "+SectionPlan27.Duration(MusicalTimeR11.Seconds(model,n*4,begin)));
   bars27.Items.Add("Personnaliser…");bars27.SelectedIndex=choices27.IndexOf(composition.BarsR27);updating27=false;
  }
  void Change27(){CloseAudio();waiting27=false;Plan27();if(changed!=null)changed();}
  void Plan27(){grid27=SectionPlan27.Grid(model,begin,end,Split27?composition.BarsR27:0);part27=SectionPlan27.Index(grid27,position);Update27();}
  void Layout27(int top){
   if(PlaybackOnlyR86||split27.Parent==null)return;
   int x=Math.Max(0,cachesPreviewR87.Left-232);if(x<transportR82.Left){top=result.Top+2;x=Math.Max(result.Left,cachesPreviewR87.Right-232);if(x+232>ClientSize.Width)x=Math.Max(0,ClientSize.Width-232);}
   split27.SetBounds(x,top,82,23);bars27.SetBounds(x+83,top,145,23);
   int left=transportR82.Left;info27.SetBounds(left,top,Math.Max(0,x-left-3),23);
   load27.SetBounds(result.Left+6,result.Top+29,Math.Max(50,result.Width-12),16);
   split27.BringToFront();bars27.BringToFront();info27.BringToFront();load27.BringToFront();
  }
  void Update27(){
   if(PlaybackOnlyR86||grid27==null)return;
   split27.Enabled=bars27.Enabled=!playing&&!preparing&&!recording;
   info27.Text=Split27?(part27+1)+"/"+(grid27.Length-1)+" · "+SectionPlan27.Duration(Until27-From27)+" · "+(preparing?"Préparation…":waiting27?"Prêt • Play":"reste "+SectionPlan27.Duration(Until27-Position)):"";
   load27.Visible=Split27&&preparing;
  }
  void Boundary27(){
   if(!playing||Position<Until27-.000001)return;
   if(Until27>=end){Pause();return;}
   double boundary=Until27;bool rec=recording;Pause(true);position=lastRecordR67=boundary;
   part27++;waiting27=true;revision++;lastDraw=-1;
   var rates=composition.AllSourcesR24().SelectMany(n=>n.ControlsR12).Where(b=>b.Rate27&&b.Input!=null).ToArray();
   var held=liveEventsR88.GroupBy(e=>new{e.Track,e.Channel,e.CC}).SelectMany(g=>rates.Any(b=>b.Input.Matches(g.First()))?g.AsEnumerable():new[]{g.Last()}).OrderBy(e=>e.Time).ToList();
   liveEventsR88.Clear();liveEventsR88.AddRange(held);
   PrepareNext27(rec,startRevision);
  }
  async void PrepareNext27(bool rec,int revisionAtPause){
   while(!closed&&revisionAtPause==startRevision&&(inputBusyR77||finalizingR77))await Task.Delay(20);
   if(!closed&&revisionAtPause==startRevision&&waiting27)Start27(rec,true);
  }
  List<GraphEvent15> LiveStream27(){
   var list=liveEventsR88.ToList();
   for(int i=1;i<list.Count;i++)if(list[i].Time<list[i-1].Time)return list.OrderBy(e=>e.Time).ToList();
   return list;
  }
  CompositionSettingsR21 View27(double at){
   if(PlaybackOnlyR86)return composition.LiveViewR26();
   double local=Math.Max(0,at-begin);
   var active=composition.At(local);
   var view=composition.Window27(active,local,From27-begin,Until27-begin,modeR67==2);
   return view.LiveViewR26();
  }
  async Task Warm27(int generation){
   while(drawing&&!closed&&generation==startRevision)await Task.Delay(10);
   if(closed||generation!=startRevision)return;
   if(frames!=null){frames.Dispose();frames=null;}
   lastDraw=-1;Draw();
   while(drawing&&!closed&&generation==startRevision)await Task.Delay(10);
  }
 }
}
