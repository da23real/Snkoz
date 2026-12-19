using System;
namespace Synkoz {
 // Persisted per-track MIDI shift. It is intentionally separate from audio/video shifts:
 // a MIDI track may have no media and must keep its own timing in playback, export and graph sources.
 public sealed partial class Track { public double MidiShiftR21; }
 internal static class MidiShiftR21Util {
  internal const double Limit=3600;
  internal static double Of(Track t){if(t==null||double.IsNaN(t.MidiShiftR21)||double.IsInfinity(t.MidiShiftR21)||Math.Abs(t.MidiShiftR21)>Limit)return 0;return t.MidiShiftR21;}
  internal static void Set(Track t,double seconds){if(t==null)throw new ArgumentNullException("piste MIDI");if(double.IsNaN(seconds)||double.IsInfinity(seconds)||Math.Abs(seconds)>Limit)throw new Exception("Décalage MIDI maximal : ± 3600 secondes.");t.MidiShiftR21=seconds;}
  internal static string Label(Montage m,int index){
   if(m==null||index<0||index>=m.Tracks.Count)return "MIDI";
   var t=m.Tracks[index];
   if(t.MidiDataR8==null)return "MIDI fixe";
   if(!string.IsNullOrWhiteSpace(t.ShortName))return t.ShortName.Trim();
   return "Piste MIDI "+(index+1);
  }
 }
}
