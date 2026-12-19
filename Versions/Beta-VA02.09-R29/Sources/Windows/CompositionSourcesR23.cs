using System;using System.Linq;using System.Collections.Generic;
namespace Synkoz {
 // Une source de composition sans piste est une chaîne vide, jamais null :
 // les aperçus, le cinéma et les rendus doivent pouvoir l'ignorer sans s'arrêter.
 internal static class CompositionSourcesR23 {
  internal static void Normalize(Montage m){
   if(m==null)return;
   Normalize(m.StudioR49);
   if(m.Tracks!=null)foreach(var t in m.Tracks)if(t!=null&&t.Fx!=null)Normalize(t.Fx);
   if(m.Blocks!=null)foreach(var b in m.Blocks)if(b!=null&&b.Fx939!=null)Normalize(b.Fx939);
  }
  static void Normalize(TrackFx936 fx){
   if(fx==null||fx.Graph15==null||fx.Graph15.Nodes==null)return;
   foreach(var n in fx.Graph15.Nodes)if(n!=null&&n.CompositionR21!=null)Normalize(n.CompositionR21);
  }
  internal static void Normalize(CompositionSettingsR21 s){
   if(s==null||s.Steps==null)return;
   foreach(var step in s.Steps){if(step==null)continue;Fix(step.Sources);Fix(step.TransitionFromR24);}
  }
  static void Fix(List<GraphNode15> sources){if(sources==null)return;foreach(var n in sources)if(n!=null&&n.MediaTrack==null)n.MediaTrack="";}
 }
}
