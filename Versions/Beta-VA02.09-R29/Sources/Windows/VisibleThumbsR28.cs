using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Synkoz {
 public sealed partial class MontagePanel {
  sealed class Request28 {
   internal BlocksView View;
   internal string File,Key;
   internal double Time,Left,Span;
   internal int Width,Height;
  }
  readonly Queue<Request28> jobs28=new Queue<Request28>();
  readonly HashSet<string> errors28=new HashSet<string>();
  CancellationTokenSource video28=new CancellationTokenSource();
  bool busy28,force28;
  long due28;
  void CancelVideo28(){
   var old=video28;video28=new CancellationTokenSource();
   jobs28.Clear();thumbsPendingA01.Clear();old.Cancel();old.Dispose();
  }
  void SetupThumbs28(){
   showThumbsA01.CheckedChanged+=delegate{if(showThumbsA01.Checked)viewDueR11=DateTime.MinValue;CancelVideo28();errors28.Clear();InvalidateTimelines940();};
   rows.Scroll+=delegate{if(showThumbsA01.Checked){CancelVideo28();InvalidateTimelines940();}};
   refreshR6.Tick+=delegate{if(!busy28&&jobs28.Count>0&&DateTime.UtcNow.Ticks>=due28)Pump28();};
  }
  void LoadThumbsA01(bool force=false,int onlyTrackR21=-1){
   if(Current==null||IsDisposed)return;
   if(onlyTrackR21<0)LoadWavesR7();
   if(!showThumbsA01.Checked)return;
   if(force){CancelVideo28();errors28.Clear();force28=true;}
   InvalidateTimelines940();
  }
  bool InView28(BlocksView v){
   return v!=null&&!v.IsDisposed&&v.Visible&&v.Model==Current&&v.IsHandleCreated&&rows.IsHandleCreated&&
    rows.RectangleToScreen(rows.ClientRectangle).IntersectsWith(v.RectangleToScreen(v.ClientRectangle));
  }
  bool Wanted28(Request28 job){
   return !IsDisposed&&showThumbsA01.Checked&&InView28(job.View)&&job.Left==start940&&job.Span==Span940&&job.Width==job.View.Width&&job.Height==job.View.Height;
  }
  void DrawThumbsA01(BlocksView view,Graphics g,MediaBlock b,Rectangle rect,double scale){
   if(!showThumbsA01.Checked||!b.Video||b.Sprite942||b.Muted940||rect.Right<=0||rect.Left>=view.Width||scale<=0||!InView28(view))return;
   string file=ThumbFileA01(b);if(string.IsNullOrEmpty(file))return;
   List<ThumbA01> list;if(!thumbsA01.TryGetValue(file,out list))thumbsA01[file]=list=new List<ThumbA01>();
   double origin=b.RawVideoZero??b.MediaOffset939;
   int h=Math.Max(1,rect.Height-20),w=Math.Max(1,h*96/54);
   int first=Math.Max(0,(int)Math.Floor(-rect.X/(double)w));
   var state=g.Save();
   try{
    g.SetClip(rect,System.Drawing.Drawing2D.CombineMode.Intersect);
    for(int x=rect.X+first*w;x<Math.Min(view.Width,rect.Right);x+=w){
     double t=Math.Max(0,origin+Math.Max(0,start940+Math.Max(0,x)/scale-b.Start));
     t=Math.Ceiling(t*30-.00001)/30;
     var thumb=list.FirstOrDefault(a=>a.Time==t);
     if(thumb!=null){DrawOrientedThumbR21(g,thumb.Image,new Rectangle(x,rect.Y+20,w,h),Current.Tracks[b.Track]);continue;}
     string key=file+"|"+t.ToString("R",Engine.Inv)+"|"+start940.ToString("R",Engine.Inv)+"|"+Span940.ToString("R",Engine.Inv)+"|"+view.Width+"|"+view.Height+"|"+view.Track;
     if(errors28.Contains(file)||errors28.Contains(key)||!thumbsPendingA01.Add(key))continue;
     if(jobs28.Count==0&&!busy28)due28=DateTime.UtcNow.AddMilliseconds(120).Ticks;
     jobs28.Enqueue(new Request28{View=view,File=file,Time=t,Key=key,Left=start940,Span=Span940,Width=view.Width,Height=view.Height});
    }
   }finally{g.Restore(state);}
  }
  async void Pump28(){
   busy28=true;var token=video28.Token;
   try{
    while(jobs28.Count>0&&!token.IsCancellationRequested){
     var job=jobs28.Dequeue();List<ThumbA01> images=null;
     try{
      List<ThumbA01> list;
      if(!Wanted28(job)||errors28.Contains(job.File)||!thumbsA01.TryGetValue(job.File,out list)||list.Any(t=>t.Time==job.Time))continue;
      string path=Store934.MediaPath(Current.Folder,job.File),dir=ProjectStorageR11.Cache(Current,"Miniatures");
      bool force=force28;
      images=await Task.Run(()=>CachedThumbsR10(path,1,token,dir,new[]{job.Time},force),token);
      if(token.IsCancellationRequested||!Wanted28(job))continue;
      if(images.Count==0){errors28.Add(job.Key);continue;}
      images[0].Time=job.Time;list.Add(images[0]);images.RemoveAt(0);
      if(list.Count>512){list[0].Image.Dispose();list.RemoveAt(0);}
      InvalidateTimelines940();
     }catch(OperationCanceledException){return;}
     catch(Exception e){if(!token.IsCancellationRequested){errors28.Add(job.File);LogR9.Write(e.ToString());}}
     finally{if(images!=null)foreach(var img in images)img.Image.Dispose();if(!token.IsCancellationRequested)thumbsPendingA01.Remove(job.Key);}
    }
   }finally{busy28=false;if(!token.IsCancellationRequested)force28=false;}
  }
 }
}
