using System;using System.Linq;using System.Collections.Generic;using System.Drawing;using System.Threading;using System.Threading.Tasks;
namespace Synkoz {
 // A decoder per media track, shared between its source thumbnail and composed image.
 internal sealed class RealtimeFramesR60:IDisposable {
  internal Func<string,Bitmap> LiveFrameR77;internal readonly Dictionary<string,GraphNode15> LooksR67=new Dictionary<string,GraphNode15>();AttentionRendererR66 attentionR66;readonly Montage model;readonly CancellationToken token;readonly Dictionary<string,TboMedia15> providers=new Dictionary<string,TboMedia15>();internal int ThumbW87=220,ThumbH87=124;
  internal RealtimeFramesR60(Montage m,CancellationToken t){model=m;token=t;}
  internal Bitmap Render(CompositionSettingsR21 settings,List<GraphEvent15> events,double at,double local,int width,int height,string[] visible,Dictionary<string,Bitmap> thumbnails,TrackFx936 fx=null){
   LooksR67.Clear();if(fx!=null)CompositionDetachR12.Synchronize(fx,settings);
   var evaluated=new Dictionary<GraphNode15,GraphNode15>();var needed=new HashSet<GraphNode15>();
   Func<GraphNode15,GraphNode15> evaluate=n=>{
    GraphNode15 value;
    if(CompositionDetachR12.IsDetached(n))value=CompositionOpacityR13.Look(n,events,model,at,local);
    else if(!evaluated.TryGetValue(n,out value))value=SourceLookR12.At(n,events,model,at,local);
    evaluated[n]=value;LooksR67[n.Id]=value;return value;
   };
   using(var scan=CompositionRenderR21.Render(settings,local,2,2,n=>{if(!CompositionDetachR12.IsDetached(n))needed.Add(n);return new Bitmap(2,2);},evaluate)){}
   var frames=new Dictionary<GraphNode15,Bitmap>();var keys=needed.Select(n=>n.MediaTrack).Concat(visible).Where(k=>!string.IsNullOrEmpty(k)).Distinct().ToArray();
   foreach(var key in keys)if(!providers.ContainsKey(key))providers[key]=new TboMedia15(model,token,false){FastPreviewR60=true};
   var gate=new object();
   Func<string,TboMedia15> providerFor=key=>{if(string.IsNullOrEmpty(key))return null;if(!providers.ContainsKey(key))providers[key]=new TboMedia15(model,token,false){FastPreviewR60=true};return providers[key];};
   try{
    Task.WaitAll(keys.Select(key=>Task.Run(()=>{token.ThrowIfCancellationRequested();using(var live=LiveFrameR77==null?null:LiveFrameR77(key)){if(live!=null){foreach(var n in needed.Where(n=>n.MediaTrack==key)){using(var adjusted=SourceLookR12.Transform(live,n)){var placed=n.PlacementR4.Apply(adjusted,width,height);lock(gate)frames[n]=placed;}}if(visible.Contains(key))lock(gate)thumbnails[key]=new Bitmap(live,new Size(ThumbW87,ThumbH87));return;}}var provider=providers[key];Bitmap raw=null;bool want=visible.Contains(key);provider.PreviewFrameR60=want?(Action<Bitmap>)(image=>{if(raw!=null)raw.Dispose();raw=new Bitmap(image,new Size(ThumbW87,ThumbH87));}):null;try{foreach(var n in needed.Where(n=>n.MediaTrack==key)){var image=provider.PlacedR4(n,at,width,height);lock(gate)frames[n]=image;}if(want&&raw==null)using(var image=provider.Frame(key,at,ThumbW87,ThumbH87)){raw=new Bitmap(image);}if(raw!=null){lock(gate)thumbnails[key]=raw;raw=null;}}finally{provider.PreviewFrameR60=null;if(raw!=null)raw.Dispose();}})).ToArray());
    var composed=CompositionRenderR21.Render(settings,local,width,height,n=>{if(CompositionDetachR12.IsDetached(n)){var module=CompositionDetachR12.Module(fx,n.DetachedModuleR12);string key=module==null?n.MediaTrack:module.MediaTrack;if(string.IsNullOrEmpty(key))return new Bitmap(width,height);var image=CompositionDetachR12.Render(fx,n.DetachedModuleR12,model,providerFor(key),at,width,height);return image==null?new Bitmap(width,height):image;}Bitmap ready;if(!frames.TryGetValue(n,out ready))return new Bitmap(width,height);return (Bitmap)ready.Clone();},evaluate);
    try{if(attentionR66==null)attentionR66=new AttentionRendererR66(model.Folder);attentionR66.Draw(composed,settings,local,true,evaluate);return composed;}catch{composed.Dispose();throw;}
   }finally{foreach(var frame in frames.Values)frame.Dispose();}
  }
  public void Dispose(){if(attentionR66!=null)attentionR66.Dispose();foreach(var p in providers.Values)p.Dispose();providers.Clear();}
 }
}
