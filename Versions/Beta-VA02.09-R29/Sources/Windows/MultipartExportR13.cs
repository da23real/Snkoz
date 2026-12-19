using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace Synkoz {
 internal static class MultipartExportR13 {
  internal const int Version = 2;
  internal const double MaximumSegment = 300;

  internal sealed class Segment {
   public int Index;
   public double Start;
   public double End;
   public string File = "";
   public bool Complete;
   public double Duration;
  }

  internal sealed class Plan {
   public double Duration;
   public int Width;
   public int Height;
   public List<Segment> Segments = new List<Segment>();
  }

  internal sealed class Manifest {
   public int Version;
   public string Output = "";
   public string Signature = "";
   public string Encoder = "";
   public double Duration;
   public int Width;
   public int Height;
   public bool Assembled;
   public List<Segment> Segments = new List<Segment>();
  }

  static string F(double value) {
   return value.ToString("F9", Engine.Inv);
  }

  static string Parts(Montage model, string output) {
   string directory = Path.GetDirectoryName(Path.GetFullPath(output));
   string name = Path.GetFileNameWithoutExtension(output);
   string parts = Path.Combine(directory, "." + name + ".snkozparts");
   if (!string.IsNullOrEmpty(model.Folder) && Path.GetFullPath(parts).StartsWith(Path.GetFullPath(model.Folder).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
    parts = Path.Combine(ProjectStorageR11.Cache(model, "Multipart"), name + "-" + ((uint)output.GetHashCode()).ToString("X8"));
   return parts;
  }

  static string Signature(Montage model, int width, int height, string encoder) {
   var text = new StringBuilder();
   text.Append(F(model.Duration)).Append('|').Append(width).Append('|').Append(height).Append('|').Append(encoder).Append("|audio-block-v1|");
   foreach (var block in model.Blocks.OrderBy(b => b.Start).ThenBy(b => b.Track)) {
    text.Append(block.Track).Append(',').Append(F(block.Start)).Append(',').Append(F(block.Duration)).Append(',').Append(block.Video ? 1 : 0).Append(',').Append(block.Audio ? 1 : 0).Append(',').Append(block.Muted940 ? 1 : 0).Append(',').Append(block.File ?? "").Append(';');
   }
   return text.ToString();
  }

  static int[] Size(Montage model, int requestedHeight) {
   int width = 1280, height = 720;
   for (int ti = 0; ti < model.Tracks.Count; ti++) {
    var track = model.Tracks[ti];
    if (track.Video == null || (model.Tracks.Any(t => t.MontageTbo15) && !track.MontageTbo15)) continue;
    if (track.Fx.Graphic) {
     width = track.Fx.CanvasWidth;
     height = track.Fx.CanvasHeight;
    } else {
     var source = model.Blocks.FirstOrDefault(b => b.Track == ti && b.Video && !string.IsNullOrEmpty(b.File));
     if (source == null) continue;
     var info = Engine.ProbeMedia(Store934.MediaPath(model.Folder, source.File));
     if (!info.Video) continue;
     width = info.Width;
     height = info.Height;
     if (OrientationR2.Degrees(track) % 180 != 0) {
      int swap = width;
      width = height;
      height = swap;
     }
    }
    break;
   }
   var frame = ProjectFrameR43.Get(model);
   width = frame.Width;
   height = frame.Height;
   if (requestedHeight > 0 && height > requestedHeight) {
    width = (int)Math.Round(width * requestedHeight / (double)height);
    height = requestedHeight;
   }
   return new[] { Math.Max(2, width + width % 2), Math.Max(2, height + height % 2) };
  }

  static Montage PrepareModel(Montage source, int height, out int width, out int h, out double[] cuts) {
   var model = Engine.Snapshot936(source);
   RenderAudioR24.ConfigureExport(model);
   model.Duration = model.LimitVideoR7 ? Composite941.End944(model) : model.Duration;
   if (model.Duration <= 0) throw new Exception("Aucun bloc vidéo non muté à exporter.");
   var size = Size(model, height);
   width = size[0];
   h = size[1];
   cuts = Composite941.CutsR11(model, false);
   return model;
  }

  static double[] SegmentCuts(double[] cuts) {
   var result = new List<double>();
   for (int i = 0; i + 1 < cuts.Length; i++) {
    double start = cuts[i], end = cuts[i + 1];
    if (end - start < .0001) continue;
    result.Add(start);
    double cursor = start;
    while (end - cursor > MaximumSegment + .0001) {
     cursor += MaximumSegment;
     result.Add(cursor);
    }
    result.Add(end);
   }
   return result.Distinct().OrderBy(v => v).ToArray();
  }

  static void AddSegments(List<Segment> segments, double[] cuts) {
   for (int i = 0; i + 1 < cuts.Length; i++) {
    double start = cuts[i], end = cuts[i + 1];
    if (end - start < .0001) continue;
    segments.Add(new Segment { Index = segments.Count, Start = start, End = end, File = "segment_" + segments.Count.ToString("0000") + ".mp4" });
   }
  }

  internal static Plan Describe(Montage source, int height) {
   int width, h;
   double[] cuts;
   var model = PrepareModel(source, height, out width, out h, out cuts);
   var plan = new Plan { Duration = model.Duration, Width = width, Height = h };
   AddSegments(plan.Segments, SegmentCuts(cuts));
   return plan;
  }

  static Manifest NewManifest(Montage model, string output, string signature, string encoder, int width, int height, double[] cuts) {
   var manifest = new Manifest { Version = Version, Output = output, Signature = signature, Encoder = encoder, Duration = model.Duration, Width = width, Height = height };
   AddSegments(manifest.Segments, SegmentCuts(cuts));
   return manifest;
  }

  static void Reconcile(Manifest fresh, Manifest previous, string parts) {
   if (previous == null || previous.Segments == null) return;
   foreach (var segment in fresh.Segments) {
    var match = previous.Segments.FirstOrDefault(old => old != null && Math.Abs(old.Start - segment.Start) < .0001 && Math.Abs(old.End - segment.End) < .0001 && !string.IsNullOrEmpty(old.File));
    if (match == null) continue;
    string path = Path.Combine(parts, match.File);
    double duration = Existing(path);
    if (duration > 0 && Math.Abs(duration - (segment.End - segment.Start)) < .15) {
     segment.File = match.File;
     segment.Complete = true;
     segment.Duration = duration;
    }
   }
  }

  static Manifest Load(string path, Montage model, string output, string signature, string encoder, int width, int height, double[] cuts) {
   try {
    if (File.Exists(path)) {
     var manifest = new JavaScriptSerializer().Deserialize<Manifest>(File.ReadAllText(path));
     if (manifest != null && manifest.Version == Version && manifest.Signature == signature && manifest.Segments != null) return manifest;
    }
   } catch (Exception ex) {
    LogR9.Write(ex.ToString());
   }
   return null;
  }

  static void Save(string path, Manifest manifest) {
   try {
    string temporary = path + ".tmp";
    File.WriteAllText(temporary, new JavaScriptSerializer().Serialize(manifest));
    if (File.Exists(path)) File.Replace(temporary, path, null);
    else File.Move(temporary, path);
   } catch (Exception ex) {
    LogR9.Write(ex.ToString());
    throw;
   }
  }

  static double Existing(string path) {
   try {
    if (!File.Exists(path)) return -1;
    return Engine.ProbeMedia(path).Duration;
   } catch {
    return -1;
   }
  }

  static void RenderSegment(Montage model, Montage layers, string parts, Manifest manifest, int index, int width, int height, string encoder, Action<int, double> progress, CancellationToken token) {
   var segment = manifest.Segments[index];
   double start = segment.Start, length = segment.End - segment.Start;
   string work = Path.Combine(parts, "work", index.ToString("0000"));
   Directory.CreateDirectory(work);
   Action<double> tell = value => { if (progress != null) progress(index, Math.Max(0, Math.Min(1, value))); };
   try {
    tell(0);
    var visible = Composite941.Visible(model, start + Math.Min(length / 2, .001));
    var rendered = new List<string>();
    for (int j = visible.Length - 1; j >= 0; j--) {
     token.ThrowIfCancellationRequested();
     int track = visible[j];
     string path = Path.Combine(work, "layer_" + j + (model.Tracks[track].Fx.Graphic || model.Blocks.Any(b => b.Track == track && b.TransparentR7 && b.Start < start + length && b.Start + b.Duration > start) ? ".mov" : ".mp4"));
     int ordinal = visible.Length - 1 - j;
     Engine.Export936(layers, track, path, token, p => tell(0.02 + .72 * (ordinal + Math.Max(0, Math.Min(100, p)) / 100.0) / Math.Max(1, visible.Length)), start, length, height, false, false, true);
     rendered.Add(path);
    }
    if (visible.Length == 0) tell(.72);
    string clip = Path.Combine(work, "segment-video.mp4");
    string args = "-v error -y -f lavfi -i color=c=black:s=" + width + "x" + height + ":r=30 ";
    foreach (var path in rendered) args += "-i " + Engine.Q(path) + " ";
    var filters = new List<string>();
    string last = "0:v";
    for (int j = 0; j < rendered.Count; j++) {
     filters.Add("[" + (j + 1) + ":v]scale=" + width + ":" + height + ":force_original_aspect_ratio=decrease,pad=" + width + ":" + height + ":(ow-iw)/2:(oh-ih)/2:color=black@0,setsar=1[layer" + j + "]");
     filters.Add("[" + last + "][layer" + j + "]overlay=0:0:shortest=1[v" + j + "]");
     last = "v" + j;
    }
    if (filters.Count > 0) args += "-filter_complex " + Engine.Q(string.Join(";", filters)) + " -map [" + last + "] ";
    else args += "-map 0:v ";
    HardwareExportR1.Encode(args + "-an " + (encoder == "nvenc" ? Engine.VideoEncoder(encoder, false) : "-c:v libx264 -preset veryfast -crf 20 -pix_fmt yuv420p ") + "-t " + F(length) + " " + Engine.Q(clip), encoder, token);
    tell(.76);
    string audio = RenderRangeR3.ReferenceAudio(model, -1, clip, work, start, length, token, true, p => tell(.76 + .20 * Math.Max(0, Math.Min(100, p)) / 100.0));
    string complete = EnsureAudio(audio, work, length, token);
    string destination = Path.Combine(parts, segment.File);
    if (File.Exists(destination)) File.Delete(destination);
    File.Move(complete, destination);
    segment.Duration = Engine.ProbeMedia(destination).Duration;
    segment.Complete = segment.Duration > 0;
    Save(Path.Combine(parts, "manifest.json"), manifest);
    tell(1);
   } finally {
    try { if (Directory.Exists(work)) Directory.Delete(work, true); } catch (Exception ex) { LogR9.Write(ex.ToString()); }
   }
  }

  static string EnsureAudio(string source, string work, double length, CancellationToken token) {
   if (Engine.ProbeMedia(source).Audio) return source;
   string output = Path.Combine(work, "segment-audio.mp4");
   RenderRangeR3.Run("-v error -y -i " + Engine.Q(source) + " -f lavfi -i anullsrc=r=48000:cl=stereo -map 0:v -map 1:a -c:v copy -c:a aac -b:a 192k -t " + F(length) + " " + Engine.Q(output), token);
   return output;
  }

  static void Assemble(string output, string parts, Manifest manifest, CancellationToken token, Action<string, int> report) {
   var files = manifest.Segments.OrderBy(s => s.Index).Select(s => Path.Combine(parts, s.File)).ToArray();
   foreach (var file in files) if (!File.Exists(file)) throw new Exception("Bloc de rendu absent : " + Path.GetFileName(file));
   string work = Path.Combine(parts, "assembly");
   Directory.CreateDirectory(work);
   string list = Path.Combine(parts, "assembly-concat.txt");
   try {
    string video = Path.Combine(work, "video.mp4");
    File.WriteAllLines(list, files.Select(f => "file '" + Path.GetFileName(f) + "'"));
    report("Assemblage final", 96);
    RenderRangeR3.Run("-v error -y -f concat -safe 0 -i " + Engine.Q(list) + " -c copy " + Engine.Q(video), token);
    token.ThrowIfCancellationRequested();
    File.Copy(video, output, true);
    manifest.Assembled = true;
    Save(Path.Combine(parts, "manifest.json"), manifest);
    report("Terminé", 100);
   } finally {
    try { if (File.Exists(list)) File.Delete(list); } catch (Exception ex) { LogR9.Write(ex.ToString()); }
    try { if (Directory.Exists(work)) Directory.Delete(work, true); } catch (Exception ex) { LogR9.Write(ex.ToString()); }
   }
  }

  static void RenderEncoded(Montage source, string finalOutput, string target, int height, string encoder, int[] selected, Action<int, bool> segmentDone, Action<int, double> segmentFraction, CancellationToken token, Action<string, int> report) {
   if (RemixModelR40.Explicit(source)) throw new Exception("Le rendu par blocs séparés n’est pas disponible pour un montage remix.");
   int width, h;
   double[] cuts;
   var model = PrepareModel(source, height, out width, out h, out cuts);
   foreach (var track in model.Tracks) track.Encoder = encoder;
   var layerModel = Engine.Snapshot936(model);
   foreach (var track in layerModel.Tracks) {
    track.Audio = null;
    track.Encoder = encoder;
   }
   string full = Path.GetFullPath(target), root = Path.GetFullPath(model.Folder).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
   if (full.StartsWith(root, StringComparison.OrdinalIgnoreCase) && File.Exists(full)) throw new Exception("Choisir un nouveau fichier pour préserver les médias de la prise.");
   string parts = Parts(model, finalOutput);
   Directory.CreateDirectory(parts);
   string manifestPath = Path.Combine(parts, "manifest.json");
   var previous = Load(manifestPath, model, finalOutput, Signature(model, width, h, encoder), encoder, width, h, cuts);
   Manifest manifest;
   if (previous == null) {
    try { Directory.Delete(parts, true); } catch (Exception ex) { LogR9.Write(ex.ToString()); }
    Directory.CreateDirectory(parts);
    manifest = NewManifest(model, finalOutput, Signature(model, width, h, encoder), encoder, width, h, cuts);
   } else {
    manifest = NewManifest(model, finalOutput, Signature(model, width, h, encoder), encoder, width, h, cuts);
    Reconcile(manifest, previous, parts);
    manifest.Assembled = false;
   }
   Save(manifestPath, manifest);
   var chosen = selected == null ? Enumerable.Range(0, manifest.Segments.Count).ToArray() : selected.Where(i => i >= 0 && i < manifest.Segments.Count).Distinct().OrderBy(i => i).ToArray();
   double total = manifest.Segments.Sum(s => Math.Max(.0001, s.End - s.Start));
   if (chosen.Length == 0 && manifest.Segments.Any(s => !s.Complete || !File.Exists(Path.Combine(parts, s.File)))) {
    report("Aucun bloc sélectionné · assemblage en attente", 0);
    return;
   }
   Func<Segment, bool> available = s => s.Complete && File.Exists(Path.Combine(parts, s.File));
   if (segmentDone != null) foreach (var segment in manifest.Segments.Where(available)) segmentDone(segment.Index, true);
   Action<int, double> segmentProgress = (index, fraction) => {
    double completed = manifest.Segments.Where(available).Sum(s => Math.Max(0, s.End - s.Start));
    double current = Math.Max(0, manifest.Segments[index].End - manifest.Segments[index].Start) * Math.Max(0, Math.Min(1, fraction));
    int value = Math.Min(95, (int)(95.0 * (completed + current) / total));
    report("Bloc " + (index + 1) + "/" + manifest.Segments.Count, value);
    if (segmentFraction != null) segmentFraction(index, fraction);
   };
   foreach (int i in chosen) {
    token.ThrowIfCancellationRequested();
    var segment = manifest.Segments[i];
    string path = Path.Combine(parts, segment.File);
    double duration = Existing(path);
    if (duration > 0 && Math.Abs(duration - (segment.End - segment.Start)) < .15) {
     segment.Complete = true;
     segment.Duration = duration;
     if (segmentDone != null) segmentDone(i, true);
     continue;
    }
    segment.Complete = false;
    segment.Duration = 0;
    if (File.Exists(path)) File.Delete(path);
    Save(manifestPath, manifest);
    RenderSegment(model, layerModel, parts, manifest, i, width, h, encoder, segmentProgress, token);
    if (segmentDone != null) segmentDone(i, true);
   }
   bool allComplete = manifest.Segments.All(available);
   if (!allComplete) {
    report("Blocs terminés · assemblage en attente", Math.Min(95, (int)(95.0 * manifest.Segments.Where(available).Sum(s => Math.Max(0, s.End - s.Start)) / total)));
    return;
   }
   report("Assemblage final", 95);
   Assemble(target, parts, manifest, token, report);
  }

  internal static void Render(Montage model, string finalOutput, string target, int height, ExportEncoderR1 mode, CancellationToken token, Action<string, int> report, int[] selected = null, Action<int, bool> segmentDone = null, Action<int, double> segmentFraction = null) {
   HardwareExportR1.Execute(mode, token, report, HardwareExportR1.Probe, encoder => RenderEncoded(model, finalOutput, target, height, encoder, selected, segmentDone, segmentFraction, token, report));
  }
 }
}
