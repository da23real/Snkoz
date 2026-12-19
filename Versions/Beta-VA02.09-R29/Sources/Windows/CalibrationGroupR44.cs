using System;using System.Collections.Generic;using System.Linq;
namespace Synkoz {
 public sealed partial class TrackFx936 {internal TrackFx936 CalibrationCopyR44(){return (TrackFx936)MemberwiseClone();}}
 public sealed partial class Track {internal Track CalibrationCopyR44(){var t=(Track)MemberwiseClone();t.Fx=Fx.CalibrationCopyR44();return t;}}
 public sealed partial class Montage {internal Montage CalibrationCopyR44(){var m=(Montage)MemberwiseClone();m.Tracks=Tracks.Select(t=>t.CalibrationCopyR44()).ToList();return m;}}
 internal enum CalibrationModeR44 {Aucun,Repere,Decaler}
 internal sealed class CalibrationSourceR44 {
  internal int Track;internal bool Video,Midi;internal CalibrationModeR44 Mode=CalibrationModeR44.Aucun;internal double Baseline;
  internal bool Shift{get{return Mode==CalibrationModeR44.Decaler;}set{if(value)Mode=CalibrationModeR44.Decaler;else if(Mode==CalibrationModeR44.Decaler)Mode=CalibrationModeR44.Repere;}}
  internal bool Preview{get{return Mode!=CalibrationModeR44.Aucun;}set{if(value){if(Mode==CalibrationModeR44.Aucun)Mode=CalibrationModeR44.Repere;}else Mode=CalibrationModeR44.Aucun;}}
  internal double Value(Montage m){if(Midi)return MidiShiftR21Util.Of(m.Tracks[Track]);return Video?m.Tracks[Track].Fx.Shift:m.Tracks[Track].Fx.AudioShift;}
  internal void SetValue(Montage m,double seconds){if(Midi)MidiShiftR21Util.Set(m.Tracks[Track],seconds);else CalibrationTimeR5.Set(m.Tracks[Track].Fx,Video,seconds);}
 }
 internal sealed class CalibrationGroupR44 {
  internal readonly Montage Draft;internal readonly List<CalibrationSourceR44> Sources=new List<CalibrationSourceR44>();internal double Delta;
  internal CalibrationGroupR44(Montage m){Draft=m.CalibrationCopyR44();for(int i=0;i<m.Tracks.Count;i++){var t=m.Tracks[i];if(t.Video!=null&&!t.Fx.Graphic)Sources.Add(new CalibrationSourceR44{Track=i,Video=true,Baseline=t.Fx.Shift});if(Engine.HasAudio(t))Sources.Add(new CalibrationSourceR44{Track=i,Baseline=t.Fx.AudioShift});if(t.Midi945&&!t.MidiArchiveR9)Sources.Add(new CalibrationSourceR44{Track=i,Midi=true,Baseline=MidiShiftR21Util.Of(t)});}}
  internal void Rebase(){foreach(var s in Sources)s.Baseline=s.Value(Draft);Delta=0;}
  internal void Set(double delta){foreach(var s in Sources.Where(s=>s.Shift)){double n=s.Baseline+delta;if(double.IsNaN(n)||double.IsInfinity(n)||Math.Abs(n)>3600)throw new ArgumentOutOfRangeException("delta");}foreach(var s in Sources.Where(s=>s.Shift))s.SetValue(Draft,s.Baseline+delta);Delta=delta;}
  internal static WaveR5 Mix(IEnumerable<WaveR5> input,double origin,double length){var waves=input.Where(w=>w!=null).ToArray();var output=new WaveR5{Origin=origin,Samples=new float[Math.Max(0,(int)Math.Ceiling(length*WaveR5.Rate))*2]};foreach(var wave in waves){int offset=(int)Math.Round((wave.Origin-origin)*WaveR5.Rate)*2;for(int i=0;i<wave.Samples.Length;i++){int at=i+offset;if(at>=0&&at<output.Samples.Length)output.Samples[at]+=wave.Samples[i]/Math.Max(1,waves.Length);}}return output;}
 }
}
