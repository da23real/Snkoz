using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Synkoz {
 internal static class CompositionOpacityR13 {
  internal const double MinimumVisible = 10;

  internal static bool IsOpacity(string parameter) {
   return string.Equals(parameter, "Opacité", StringComparison.Ordinal);
  }

  internal static void StripModule(GraphNode15 module) {
   if (module == null) return;
   module.ImageOpacityR6 = 100;
   module.ControlsR12 = module.ControlsR12.Where(b => b != null && !IsOpacity(b.Parameter)).ToList();
   module.StudioLanesR49 = module.StudioLanesR49.Where(l => l != null && !IsOpacity(l.Parameter)).ToList();
  }

  internal static GraphNode15 Look(GraphNode15 source, IEnumerable<GraphEvent15> events, Montage model, double time, double? local) {
   if (source == null) return null;
   var filtered = source.RenderCopyR19();
   filtered.ControlsR12 = source.ControlsR12.Where(b => b != null && IsOpacity(b.Parameter)).ToList();
   filtered.StudioLanesR49 = source.StudioLanesR49.Where(l => l != null && IsOpacity(l.Parameter)).ToList();
   return SourceLookR12.At(filtered, events, model, time, local);
  }
 }

 internal static class CompositionEagerR13 {
  static bool Visual(GraphNode15 node) {
   if (node == null) return false;
   return node.Kind == GraphKind15.Video || node.Kind == GraphKind15.Text || node.Kind == GraphKind15.Animation ||
    node.Kind == GraphKind15.Effect || node.Kind == GraphKind15.AttentionR78 || node.Kind == GraphKind15.GamepadR78 ||
    node.Kind == GraphKind15.Mixer;
  }

  internal static HashSet<string> Omit(TrackFx936 fx, List<GraphNode15> order, string outputId) {
   var omitted = new HashSet<string>();
   if (fx == null || fx.Graph15 == null || order == null) return omitted;
   var nodes = fx.Graph15.Nodes;
   var outside = new HashSet<string>();
   Action<string> visitOutside = null;
   visitOutside = id => {
    if (!outside.Add(id)) return;
    var node = nodes.FirstOrDefault(n => n.Id == id);
    if (node == null || node.Kind == GraphKind15.CompositionR21) return;
    foreach (var wire in fx.Graph15.Wires.Where(w => w.To == id)) visitOutside(wire.From);
   };
   visitOutside(outputId);

   foreach (var composition in order.Where(n => n.Kind == GraphKind15.CompositionR21 && !n.MutedR4)) {
    var seen = new HashSet<string>();
    var stack = new Stack<string>();
    foreach (var wire in fx.Graph15.Wires.Where(w => w.To == composition.Id && (w.Port == GraphPort15.Video || w.Port == GraphPort15.VideoB))) stack.Push(wire.From);
    while (stack.Count > 0) {
     string id = stack.Pop();
     if (!seen.Add(id)) continue;
     var node = nodes.FirstOrDefault(n => n.Id == id);
     if (node == null) continue;
     if (!outside.Contains(id) && Visual(node)) omitted.Add(id);
     foreach (var wire in fx.Graph15.Wires.Where(w => w.To == id)) stack.Push(wire.From);
    }
   }
   return omitted;
  }
 }

 internal sealed class LazySourceRendererR13 : IDisposable {
  sealed class Entry {
   internal TrackFx936 Branch;
   internal GraphRun15 Graph;
  }

  readonly TrackFx936 fx;
  readonly Montage model;
  readonly Func<string, TboMedia15> provider;
  readonly Dictionary<string, Entry> entries = new Dictionary<string, Entry>();

  internal LazySourceRendererR13(TrackFx936 owner, Montage montage, Func<string, TboMedia15> mediaProvider) {
   fx = owner;
   model = montage;
   provider = mediaProvider;
  }

  internal Bitmap Render(string moduleId, double time, int width, int height) {
   if (fx == null || string.IsNullOrEmpty(moduleId)) return null;
   Entry entry;
   if (!entries.TryGetValue(moduleId, out entry)) {
    var branch = CompositionDetachR12.Branch(fx, moduleId);
    if (branch == null) return null;
    TboMedia15 media = provider == null ? null : provider(moduleId);
    entry = new Entry { Branch = branch, Graph = new GraphRun15(branch, model, media, model.EditorOriginTbo15) };
    entries[moduleId] = entry;
   }
   using (var background = new Bitmap(Math.Max(2, width), Math.Max(2, height))) return entry.Graph.Render(background, time);
  }

  public void Dispose() {
   foreach (var entry in entries.Values) if (entry.Graph != null) entry.Graph.Dispose();
   entries.Clear();
  }
 }
}
