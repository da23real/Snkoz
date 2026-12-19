using System;
using System.Linq;
using System.Collections.Generic;
namespace Synkoz {
 // Première réaction réellement observable pour un module, à partir de sa
 // chaîne filtrée (notes, CC, conditions) et non du premier événement global.
 internal static class ModuleReactionR16 {
  internal static double? First(Montage model, TrackFx936 fx, GraphNode15 node) {
   if (model == null || fx == null || fx.Graph15 == null || node == null) return null;
   // GraphRun validates and normalizes its graph. Analyze a private copy only.
   fx = UiR2.Copy(fx);
   var target = fx.Graph15.Nodes.FirstOrDefault(n => n.Id == node.Id);
   if (target == null || target.MutedR4) return null;
   var effect = fx.Effects.FirstOrDefault(e => e.IdR8 == target.EffectId);
   if (effect != null && !effect.Enabled) return null;
   var visible = new HashSet<string>();
   Action<string> visit = null;
   visit = id => { if (!visible.Add(id)) return; var n = fx.Graph15.Nodes.First(x => x.Id == id); if (n.MutedR4) return; foreach (var w in fx.Graph15.Wires.Where(w => w.To == id && w.Port == GraphPort15.Video)) visit(w.From); };
   foreach (var output in fx.Graph15.Nodes.Where(n => n.Kind == GraphKind15.Output)) visit(output.Id);
   if (GraphRules15.Kernel(target) && !visible.Contains(target.Id)) return null;
   double lower = model.EditorOriginTbo15;
   double upper = model.EditorEndR9 > 0 ? model.EditorEndR9 : model.Duration;
   using (var run = new GraphRun15(fx, model, null, lower)) {
    double offset = effect == null ? 0 : effect.OffsetMs941 / 1000;
    if (effect != null && effect.BanksR16.Enabled && effect.BanksR16.VoiceMouth) {
     var raw = run.Events(target.Id).ToList();
     var scoped = BankRunR16.Scope(raw, MidiFixR10.Resolve(target.ActivationR4, fx.Graph15));
     var active = ConditionR20.Filter(target.ConditionR20, scoped, raw);
     using (var banks = new BankRunR16(effect.BanksR16, model.Folder)) {
      banks.Prepare(scoped);
      int silence = effect.WaitingR20.Enabled ? effect.WaitingR20.SilenceMaxR21 : 0;
      foreach (var ev in active.Where(v => !v.StateOnly && (v.Kind == "NoteOn" && v.Velocity > silence || v.Kind == "CC" && v.CC == effect.BanksR16.MouthCC && TboSignal15.Normalize(v) * 127 > silence)).OrderBy(v => v.Time)) {
       double time = ev.Time + offset;
       if (time < lower - 1e-8 || time >= upper - 1e-8) continue;
       if (banks.Position(ev.Time) != null) return time;
      }
     }
     return null;
    }
    var candidates = run.SimulationEventsR32(target.Id).Where(v => !v.StateOnly && v.Kind != "NoteOff" && v.Kind != "Program").OrderBy(v => v.Time);
    var previous = new Dictionary<string, double>();
    foreach (var ev in candidates) {
     if (ev.Kind == "CC") {
      string key = ev.Origin + "/" + ev.Channel + "/" + ev.Track + "/" + ev.CC;
      double before;
      bool known = previous.TryGetValue(key, out before);
      previous[key] = ev.Value;
      if ((!known && ev.Value == 0) || (known && ev.Value == before)) continue;
     }
     double time = ev.Time + offset;
     if (time >= lower - 1e-8 && time < upper - 1e-8) return time;
    }
    return null;
   }
  }
  internal static int Measure(Montage model, double time) {
   if (model == null) return 1;
   var music = new Music936(model);
   double origin, beat;
   if (music.Available) { origin = music.Beat(model.EditorOriginTbo15); beat = music.Beat(time) - origin; }
   else { origin = MusicalTimeR11.Beat(model, model.EditorOriginTbo15); beat = MusicalTimeR11.Beat(model, time) - origin; }
   return Math.Max(1, (int)Math.Floor(beat / 4 + 1e-9) + 1);
  }
 }
 public sealed partial class EffectsForm936 {
  void StartReactionGraphR16(GraphNode15 n) {
   if (n == null || model == null) return;
   try {
    if (model.DirectMode939) { Synkoz.MessageR15.Show(this, "Le mode Direct ne dispose pas de rendu de bloc.", "Première réaction"); return; }
    var fx = draft;
    var target = fx == null || fx.Graph15 == null ? null : fx.Graph15.Nodes.FirstOrDefault(x => x.Id == n.Id);
    if (target == null) return;
    double? first = ModuleReactionR16.First(model, fx, target);
    if (first == null) {
     status.Text = "Aucune réaction observable pour ce module dans ce bloc.";
     Synkoz.MessageR15.Show(this, "Aucune réaction observable pour ce module dans ce bloc.", "Première réaction");
     return;
    }
    int measure = ModuleReactionR16.Measure(model, first.Value);
    PreviewStartR14 = measure;
    detectR14.Checked = false;
    status.Text = "Départ mesure " + measure + " — première réaction du module. Calculer le preview pour l’afficher.";
   } catch (Exception ex) {
    status.Text = ex.Message;
    LogR9.Write(ex.ToString());
    ErrorR8.Show(this, ex.Message, "Première réaction");
   }
  }
 }
}
