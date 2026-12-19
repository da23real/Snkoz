using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Synkoz {
 public sealed partial class GraphNode15 {
  public bool DetachedSourceR12;
  public string DetachedModuleR12="";
 }

 internal static class CompositionDetachR12 {
  internal static GraphNode15 Module(TrackFx936 fx,string id){
   return fx==null||fx.Graph15==null||string.IsNullOrEmpty(id)?null:fx.Graph15.Nodes.FirstOrDefault(n=>n.Id==id&&n.DetachedSourceR12);
  }

  internal static GraphNode15 CompositionNode(TrackFx936 fx){
   return fx==null||fx.Graph15==null?null:fx.Graph15.Nodes.FirstOrDefault(n=>n.Kind==GraphKind15.CompositionR21&&n.CompositionR21!=null);
  }

  internal static TrackFx936 GraphFor(Montage m){
   if(m==null)return null;var block=m.Blocks.FirstOrDefault(b=>b.Fx939!=null&&b.Fx939.Graph15!=null&&b.Fx939.Graph15.Nodes.Any(n=>n.CompositionR21!=null&&(string.IsNullOrEmpty(m.StudioModuleR49)||n.Id==m.StudioModuleR49)));
   return block==null?null:block.Fx939??(block.Track>=0&&block.Track<m.Tracks.Count?m.Tracks[block.Track].Fx:null);
  }

  internal static GraphNode15 Detach(TrackFx936 fx,CompositionSettingsR21 settings,GraphNode15 source){
   if(fx==null||fx.Graph15==null||settings==null||source==null)throw new InvalidOperationException("Source de composition absente.");
   if(!string.IsNullOrEmpty(source.DetachedModuleR12))return Module(fx,source.DetachedModuleR12);
   var composition=CompositionNode(fx);
   if(composition==null)throw new InvalidOperationException("Module de composition absent.");
   composition.CompositionR21=settings;
   var module=UiR2.Copy(source);
   module.Id=Guid.NewGuid().ToString("N");
   module.Name=(string.IsNullOrWhiteSpace(source.Name)?"Source":source.Name)+" — module";
   module.DetachedSourceR12=true;module.DetachedModuleR12="";module.CompositionR21=null;module.MutedR4=false;
   CompositionOpacityR13.StripModule(module);
   foreach(var binding in module.ControlsR12){if(binding.Input!=null)binding.Input.Origin="";}
   fx.Graph15.Nodes.Add(module);
   foreach(var item in settings.Steps.SelectMany(s=>s.Sources.Concat(s.TransitionFromR24??Enumerable.Empty<GraphNode15>())))if(item.Id==source.Id)item.DetachedModuleR12=module.Id;
   try{GraphRules15.Connect(fx,module.Id,composition.Id,GraphPort15.Video);}
   catch{fx.Graph15.Nodes.Remove(module);throw;}
   return module;
  }

  internal static void Reattach(TrackFx936 fx,CompositionSettingsR21 settings,GraphNode15 source){
   if(fx==null||fx.Graph15==null||settings==null||source==null||string.IsNullOrEmpty(source.DetachedModuleR12))return;
   string id=source.DetachedModuleR12;
   var composition=CompositionNode(fx);if(composition!=null)composition.CompositionR21=settings;
   foreach(var item in settings.Steps.SelectMany(s=>s.Sources.Concat(s.TransitionFromR24??Enumerable.Empty<GraphNode15>())))if(item.DetachedModuleR12==id)item.DetachedModuleR12="";
   if(composition!=null)fx.Graph15.Wires.RemoveAll(w=>w.To==composition.Id&&Reachable(fx,w.From,id));
   fx.Graph15.Wires.RemoveAll(w=>w.From==id||w.To==id);
   fx.Graph15.Nodes.RemoveAll(n=>n.Id==id);
  }

  static bool Reachable(TrackFx936 fx,string start,string target){
   var seen=new HashSet<string>();var stack=new Stack<string>();stack.Push(start);
   while(stack.Count>0){var id=stack.Pop();if(id==target)return true;if(!seen.Add(id))continue;foreach(var wire in fx.Graph15.Wires.Where(w=>w.To==id))stack.Push(wire.From);}
   return false;
  }

  internal static bool IsDetached(GraphNode15 source){return source!=null&&!string.IsNullOrEmpty(source.DetachedModuleR12);}

  internal static Bitmap Render(TrackFx936 fx,string moduleId,Montage model,TboMedia15 provider,double time,int width,int height){
   var branch=Branch(fx,moduleId);if(branch==null)return null;
   using(var run=new GraphRun15(branch,model,provider,model.EditorOriginTbo15))using(var background=new Bitmap(Math.Max(2,width),Math.Max(2,height)))return run.Render(background,time);
  }

  internal static TrackFx936 Branch(TrackFx936 fx,string moduleId){
   var composition=CompositionNode(fx);if(composition==null)return null;
   var path=FindPath(fx,moduleId,composition.Id);if(path==null||path.Count==0)return null;
   var branch=new TrackFx936{Graphic=true,Graph15=new Graph15()};
   foreach(var id in path){var node=fx.Graph15.Nodes.First(n=>n.Id==id);var copy=UiR2.Copy(node);branch.Graph15.Nodes.Add(copy);if(!string.IsNullOrEmpty(copy.EffectId)){var effect=fx.Effects.FirstOrDefault(e=>e.IdR8==copy.EffectId);if(effect!=null)branch.Effects.Add(UiR2.Copy(effect));}}
   foreach(var wire in fx.Graph15.Wires)if(path.Contains(wire.From)&&path.Contains(wire.To))branch.Graph15.Wires.Add(UiR2.Copy(wire));
   var output=new GraphNode15{Kind=GraphKind15.Output,Name="Sortie source",X=450,Y=200};branch.Graph15.Nodes.Add(output);GraphRules15.Connect(branch,path[path.Count-1],output.Id,GraphPort15.Video);GraphRules15.Validate(branch);return branch;
  }

  static List<string> FindPath(TrackFx936 fx,string start,string target){
   var stack=new Stack<Tuple<string,List<string>>>();var seen=new HashSet<string>();stack.Push(Tuple.Create(start,new List<string>{start}));
   while(stack.Count>0){var item=stack.Pop();if(!seen.Add(item.Item1))continue;foreach(var wire in fx.Graph15.Wires.Where(w=>w.From==item.Item1&&(w.Port==GraphPort15.Video||w.Port==GraphPort15.VideoB)).OrderBy(w=>w.Order)){if(wire.To==target)return item.Item2;var next=new List<string>(item.Item2){wire.To};stack.Push(Tuple.Create(wire.To,next));}}
   return null;
  }

  internal static void Synchronize(TrackFx936 fx,CompositionSettingsR21 settings){
   if(fx==null||fx.Graph15==null||settings==null)return;
   foreach(var item in settings.Steps.SelectMany(s=>s.Sources.Concat(s.TransitionFromR24??Enumerable.Empty<GraphNode15>())))if(!string.IsNullOrEmpty(item.DetachedModuleR12)){
    var module=Module(fx,item.DetachedModuleR12);if(module==null)continue;
    module.MediaTrack=item.MediaTrack;module.Name=(string.IsNullOrWhiteSpace(item.Name)?"Source":item.Name)+" — module";
    module.PlacementR4=UiR2.Copy(item.PlacementR4);module.RotationR12=item.RotationR12;module.BrightnessR12=item.BrightnessR12;module.ContrastR12=item.ContrastR12;
    module.MirrorXR21=item.MirrorXR21;module.MirrorYR21=item.MirrorYR21;module.MaskShapeR21=item.MaskShapeR21;module.MaskXR21=item.MaskXR21;module.MaskYR21=item.MaskYR21;module.MaskWidthR21=item.MaskWidthR21;module.MaskHeightR21=item.MaskHeightR21;module.MaskPointsR21=UiR2.Copy(item.MaskPointsR21);
    module.ControlsR12=UiR2.Copy(item.ControlsR12.Where(b=>b!=null&&!CompositionOpacityR13.IsOpacity(b.Parameter)).ToList());module.StudioLanesR49=UiR2.Copy(item.StudioLanesR49.Where(l=>l!=null&&!CompositionOpacityR13.IsOpacity(l.Parameter)).ToList());module.VideoTimingR49=UiR2.Copy(item.VideoTimingR49);
    module.ImageFileR6=item.ImageFileR6;module.ClipR68=UiR2.Copy(item.ClipR68);module.ImageOpacityR6=100;
   }
  }
 }
}
