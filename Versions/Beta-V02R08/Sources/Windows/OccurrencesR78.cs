using System;using System.Linq;using System.Collections.Generic;using System.Drawing;
namespace Synkoz {
 internal sealed class OccurrenceR78<T> {internal double Start,End,X,Y;internal int Order;internal T Value;}
 // A prefix maximum bounds reverse traversal, including random seeks and persistent instances.
 internal sealed class OccurrencesR78<T> {
  internal readonly List<OccurrenceR78<T>> Items=new List<OccurrenceR78<T>>();double[] maxEnd=new double[0];
  internal void Index(){Items.Sort((a,b)=>a.Start!=b.Start?a.Start.CompareTo(b.Start):a.Order.CompareTo(b.Order));maxEnd=new double[Items.Count];double end=double.NegativeInfinity;for(int i=0;i<Items.Count;i++)maxEnd[i]=end=Math.Max(end,Items[i].End);}
  internal List<OccurrenceR78<T>> At(double time){int lo=0,hi=Items.Count;while(lo<hi){int mid=(lo+hi)/2;if(Items[mid].Start<=time)lo=mid+1;else hi=mid;}var result=new List<OccurrenceR78<T>>();for(int i=lo-1;i>=0&&maxEnd[i]>time;i--)if(Items[i].End>time)result.Add(Items[i]);return result.OrderBy(x=>x.Order).ToList();}
  internal int Peak(){int active=0,peak=0;foreach(var e in Items.SelectMany(x=>new[]{Tuple.Create(x.Start,1),Tuple.Create(x.End,-1)}).OrderBy(x=>x.Item1).ThenBy(x=>x.Item2)){active+=e.Item2;peak=Math.Max(peak,active);}return peak;}
 }
 public sealed partial class AnimationBanksR16 {public bool OverlapR78,RemanenceR78;public int PositionXR78=20,PositionYR78=21;public double DefaultXR78=50,DefaultYR78=50;}
 internal sealed partial class BankRunR16 {
  readonly OccurrencesR78<int> instancesR78=new OccurrencesR78<int>();
  internal void PrepareInstancesR78(List<GraphEvent15> raw){instancesR78.Items.Clear();var states=new Dictionary<string,int[]>();var positions=new Dictionary<string,double[]>();int sequence=0;foreach(var e in raw.OrderBy(x=>x.Time).ThenBy(x=>x.Kind=="CC"?0:x.Kind=="Program"?1:2)){string key=Key(e);int[] state;double[] pos;if(!states.TryGetValue(key,out state)){states[key]=state=new int[3];positions[key]=new[]{settings.DefaultXR78,settings.DefaultYR78};}pos=positions[key];if(e.Kind=="CC"){int ccValue=(int)Math.Round(TboSignal15.Normalize(e)*127);if(e.CC==0)state[0]=ccValue;if(e.CC==32)state[1]=ccValue;if(e.CC==settings.PositionXR78)pos[0]=ccValue*100.0/127;if(e.CC==settings.PositionYR78)pos[1]=ccValue*100.0/127;if(settings.Select==BankSelectR16.CC&&e.CC==settings.CC)state[2]=ccValue;continue;}if(e.Kind=="Program"){state[2]=(state[0]*128+state[1])*128+(int)e.Value;continue;}if(e.Kind!="NoteOn")continue;int value=settings.Select==BankSelectR16.Program_Change||settings.Select==BankSelectR16.CC?state[2]:settings.Select==BankSelectR16.Vélocité?e.Velocity:settings.Select==BankSelectR16.Classe_de_note?e.Note%12:e.Note;int bank=settings.Select==BankSelectR16.Program_Change?value:settings.Choose(value,-1,sequence);if(bank<0||bank>=assets.Count||assets[bank]==null)continue;double end=settings.Gate?e.End:settings.RemanenceR78?double.PositiveInfinity:e.Time+assets[bank].Count/settings.Fps;if(end<=e.Time)continue;instancesR78.Items.Add(new OccurrenceR78<int>{Start=e.Time,End=end,X=pos[0],Y=pos[1],Order=sequence++,Value=bank});}instancesR78.Index();}
  internal List<OccurrenceR78<int>> InstancesR78(double time){return instancesR78.At(time);}
  internal Bitmap FrameR78(OccurrenceR78<int> occurrence,double time){int count=assets[occurrence.Value].Count;long step=(long)Math.Max(0,Math.Floor((time-occurrence.Start)*settings.Fps));int frame=settings.Loop?(int)(step%count):(int)Math.Min(count-1,step);if(settings.Items[occurrence.Value].ReverseFramesR19)frame=count-1-frame;return assets[occurrence.Value].Frame(frame);}
 }
 sealed partial class EffectRun936 {
  void DrawInstancesR78(Graphics g,int width,int height,double time){double at=time-Fx.OffsetMs941/1000;foreach(var instance in banksRunR16.InstancesR78(at))using(var image=banksRunR16.FrameR78(instance,at)){float w=(float)(width*Fx.Size/100),h=w*image.Height/image.Width*(float)Fx.StretchYR2;var destination=new RectangleF((float)(width*instance.X/100-w/2),(float)(height*instance.Y/100-h/2),w,h);DrawSpriteR9(g,image,destination,new Rectangle(0,0,image.Width,image.Height),time);}}
 }
}
