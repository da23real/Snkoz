using System;using System.IO;using System.Linq;using System.Drawing;using System.Collections.Generic;using System.Windows.Forms;
namespace Synkoz {
 public sealed class ReactiveSettingsR71 {
  public bool Enabled,Inverted;public double Sensitivity=1,QuietDelay=.5,IdleFps=4,ActionFps=12;
  public void Validate(){if(new[]{Sensitivity,QuietDelay,IdleFps,ActionFps}.Any(x=>double.IsNaN(x)||double.IsInfinity(x))||Sensitivity<=0||Sensitivity>127||QuietDelay<.01||QuietDelay>600||IdleFps<1||IdleFps>60||ActionFps<1||ActionFps>60)throw new Exception("Réglages réactifs invalides.");}
 }
 public sealed partial class Effect936 {public ReactiveSettingsR71 ReactiveR71=new ReactiveSettingsR71();}
 internal sealed class ReactiveRunR71:IDisposable {
  internal sealed class Span {internal double Start,End;}
  readonly ReactiveSettingsR71 settings;readonly bool complete;readonly AnimationAsset938 sheet;readonly List<Span> active=new List<Span>();readonly List<double> triggers=new List<double>();double origin;
  internal ReactiveRunR71(Effect936 fx,string folder){settings=fx.ReactiveR71;settings.Validate();complete=fx.BanksR16.CompleteR18;sheet=new AnimationAsset938(Store934.MediaPath(folder,fx.Asset),6);if(sheet.Count!=12){sheet.Dispose();throw new Exception("Réactif : planche PNG de 6 colonnes × 2 lignes requise.");}}
  internal void Prepare(IEnumerable<GraphEvent15> input,double begin){origin=begin;active.Clear();triggers.Clear();var busy=new List<Span>();var baseline=new Dictionary<string,double>();
   foreach(var e in input.OrderBy(x=>x.Time)){
    if(e.Kind=="CC"){string key=BankRunR16.Key(e)+"/"+e.CC;double value=TboSignal15.Normalize(e)*127,old;if(!baseline.TryGetValue(key,out old)||e.StateOnly){baseline[key]=value;continue;}if(Math.Abs(value-old)+1e-8<settings.Sensitivity)continue;baseline[key]=value;}
    else if(e.Kind!="NoteOn"||e.Velocity<=0||e.StateOnly)continue;
    triggers.Add(e.Time);double end=e.Kind=="NoteOn"?Math.Max(e.Time,e.End):e.Time;Add(busy,e.Time,end+settings.QuietDelay);
   }
   if(settings.Inverted){double cursor=begin+settings.QuietDelay;foreach(var b in busy){if(b.End<=begin)continue;if(b.Start>cursor)Add(active,cursor,b.Start);cursor=Math.Max(cursor,b.End);}Add(active,cursor,double.PositiveInfinity);}
   else foreach(var b in busy)Add(active,b.Start,b.End);
   if(complete){var expanded=new List<Span>();double cycle=6/settings.ActionFps;foreach(var b in active){double start=b.Start;if(expanded.Count>0&&start<=expanded.Last().End+1e-8){var last=expanded.Last();last.End=double.IsInfinity(b.End)?b.End:last.Start+Math.Ceiling((Math.Max(last.End,b.End)-last.Start)/cycle-1e-8)*cycle;}else expanded.Add(new Span{Start=start,End=double.IsInfinity(b.End)?b.End:start+Math.Ceiling((b.End-start)/cycle-1e-8)*cycle});}active.Clear();active.AddRange(expanded);}
  }
  static void Add(List<Span> spans,double start,double end){if(end<=start)return;if(spans.Count>0&&start<=spans.Last().End+1e-8)spans.Last().End=Math.Max(spans.Last().End,end);else spans.Add(new Span{Start=start,End=end});}
  internal int FrameAt(double t){int lo=0,hi=active.Count;while(lo<hi){int mid=(lo+hi)/2;if(active[mid].Start<=t)lo=mid+1;else hi=mid;}if(lo>0&&t<active[lo-1].End-1e-8){double start=active[lo-1].Start;if(!complete&&!settings.Inverted){int i=triggers.BinarySearch(t);if(i<0)i=~i-1;if(i>=0)start=Math.Max(start,triggers[i]);}return 6+(int)(Math.Floor(Math.Max(0,t-start)*settings.ActionFps+1e-8)%6);}return (int)(Math.Floor(Math.Max(0,t-origin)*settings.IdleFps+1e-8)%6);}
  internal Bitmap Frame(double t){return sheet.Frame(FrameAt(t));}public void Dispose(){sheet.Dispose();}
 }
 sealed partial class EffectRun936 {
  ReactiveRunR71 reactiveRunR71;
  internal void PrepareReactiveR71(IEnumerable<GraphEvent15> events,double origin){if(reactiveRunR71!=null)reactiveRunR71.Prepare(events,origin);}
  bool DrawReactiveR71(Graphics g,int width,int height,double time){if(reactiveRunR71==null)return false;var state=g.Save();try{if(Fx.PixelArt941){g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;}using(var image=reactiveRunR71.Frame(time-Fx.OffsetMs941/1000)){float w=(float)(width*Fx.Size/100),h=w*image.Height/image.Width*(float)Fx.StretchYR2;var rect=new RectangleF((float)(Fx.CenterPosition939?width*Fx.X/100-w/2:(width-w)*Fx.X/100),(float)(Fx.CenterPosition939?height*Fx.Y/100-h/2:(height-h)*Fx.Y/100),w,h);DrawSpriteR9(g,image,rect,new Rectangle(0,0,image.Width,image.Height),time);}return true;}finally{g.Restore(state);}}
 }
 internal static class ReactivePresetR71 {
  internal static void Enable(Effect936 e){e.ReactiveR71.Enabled=true;e.BanksR16.Enabled=false;e.BanksR16.CompleteR18=true;e.WaitingR20.Enabled=false;e.DrumR52.Enabled=false;e.ImagesR7.Enabled=false;e.AnimationsR9.Clear();e.Gate=false;e.FadeR9=false;e.Release=e.Attack=0;}
  internal static Effect936 Make(){var e=new Effect936{Kind=EffectKind936.Animation};Enable(e);return e;}
  internal static bool Sheet(string path){return Path.GetFileNameWithoutExtension(path).EndsWith("_reactif6x2",StringComparison.OrdinalIgnoreCase);}
 }
 public sealed partial class EffectsForm936 {
  void ChooseReactiveR71(Effect936 e){using(var picker=new AnimationPickerA01("le personnage réactif","réactif",true)){if(picker.ShowDialog(windowOwnerR12??this)!=DialogResult.OK)return;using(var asset=new AnimationAsset938(picker.FileName,6)){if(asset.Count!=12)throw new Exception("Choisis une planche réactive PNG 6 × 2.");}e.Asset=picker.FileName;ShowEffect();}}
  void ReactiveFieldsR71(Effect936 e){OutputPresetsFieldsR14(e);SimpleButtonR64("Choisir une animation réactive…",()=>ChooseReactiveR71(e));editor.Controls.Add(new Label{AutoSize=true,Text=Path.GetFileName(e.Asset)});
   if(editingGraph15!=null){var n=editingGraph15;var mode=Combo(new object[]{"Variations de CC","Notes jouées"},n.ActivationR4.Kind=="CC"?"Variations de CC":"Notes jouées");mode.SelectedIndexChanged+=delegate{n.ActivationR4=new MidiSelectR4{Kind=mode.SelectedIndex==0?"CC":"Note"};n.ThresholdR4=false;ShowEffect();};Field("Réagir à",mode);SimpleInputR64(n.ActivationR4,v=>{n.ActivationR4=v;n.ThresholdR4=false;},n.ActivationR4.Kind=="CC");}
   else{var mode=Combo(new object[]{"Variations de CC","Notes jouées"},e.Trigger==TriggerKind936.CC?"Variations de CC":"Notes jouées");mode.SelectedIndexChanged+=delegate{e.Trigger=mode.SelectedIndex==0?TriggerKind936.CC:TriggerKind936.Note;ShowEffect();};Field("Réagir à",mode);Number("Canal MIDI",e.Channel,0,32,v=>e.Channel=(int)v,0);if(e.Trigger==TriggerKind936.CC)Number("CC",e.CC,0,127,v=>e.CC=(int)v,0);else Number("Note (−1 : toutes)",e.Note,-1,127,v=>e.Note=(int)v,0);}
   Check("Inversé — agir pendant l’attente / sans notes",e.ReactiveR71.Inverted,v=>e.ReactiveR71.Inverted=v);Check("Finir l’animation",e.BanksR16.CompleteR18,v=>e.BanksR16.CompleteR18=v);
   SimpleButtonR64("Placement sur zone…",()=>PlaceSimpleR64(e));
   Number("Sensibilité CC (écart 0–127)",e.ReactiveR71.Sensitivity,.01m,127,v=>e.ReactiveR71.Sensitivity=v,2);Number("Délai sans activité (s)",e.ReactiveR71.QuietDelay,.01m,600,v=>e.ReactiveR71.QuietDelay=v,2);Number("Attente (images/s)",e.ReactiveR71.IdleFps,1,60,v=>e.ReactiveR71.IdleFps=v,0);Number("Réaction (images/s)",e.ReactiveR71.ActionFps,1,60,v=>e.ReactiveR71.ActionFps=v,0);Check("Pixels nets (sans lissage)",e.PixelArt941,v=>e.PixelArt941=v);
  }
  void AddReactiveMenuR71(ContextMenuStrip menu,Point point){menu.Items.Add("Personnage réactif — attente / réaction",null,(sender,args)=>{var e=ReactivePresetR71.Make();var n=new GraphNode15{Kind=GraphKind15.Animation,Name="Réactif",EffectId=e.IdR8,X=point.X,Y=point.Y,ThresholdR4=false,ActivationR4=new MidiSelectR4{Kind="CC"}};draft.Effects.Add(e);draft.Graph15.Nodes.Add(n);RefreshList(-1);graphCanvas15.Invalidate();});}
 }
}
