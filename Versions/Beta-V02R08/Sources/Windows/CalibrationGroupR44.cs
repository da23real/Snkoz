using System;using System.Collections.Generic;using System.Linq;
namespace Synkoz {
 public sealed partial class TrackFx936 {internal TrackFx936 CalibrationCopyR44(){return (TrackFx936)MemberwiseClone();}}
 public sealed partial class Track {internal Track CalibrationCopyR44(){var t=(Track)MemberwiseClone();t.Fx=Fx.CalibrationCopyR44();return t;}}
 public sealed partial class Montage {internal Montage CalibrationCopyR44(){var m=(Montage)MemberwiseClone();m.Tracks=Tracks.Select(t=>t.CalibrationCopyR44()).ToList();return m;}}
 internal sealed class CalibrationSourceR44 {
  internal int Track;internal bool Video,Shift=true,Preview=true;internal double Baseline;
  internal double Value(Montage m){return Video?m.Tracks[Track].Fx.Shift:m.Tracks[Track].Fx.AudioShift;}
 }
 internal sealed class CalibrationGroupR44 {
  internal readonly Montage Draft;internal readonly List<CalibrationSourceR44> Sources=new List<CalibrationSourceR44>();internal double Delta;
  internal CalibrationGroupR44(Montage m){Draft=m.CalibrationCopyR44();for(int i=0;i<m.Tracks.Count;i++){var t=m.Tracks[i];if(t.Video!=null&&!t.Fx.Graphic)Sources.Add(new CalibrationSourceR44{Track=i,Video=true,Baseline=t.Fx.Shift});if(Engine.HasAudio(t))Sources.Add(new CalibrationSourceR44{Track=i,Baseline=t.Fx.AudioShift});}}
  internal void Rebase(){foreach(var s in Sources)s.Baseline=s.Value(Draft);Delta=0;}
  internal void Set(double delta){foreach(var s in Sources.Where(s=>s.Shift)){double n=s.Baseline+delta;if(double.IsNaN(n)||double.IsInfinity(n)||Math.Abs(n)>3600)throw new ArgumentOutOfRangeException("delta");}foreach(var s in Sources.Where(s=>s.Shift))CalibrationTimeR5.Set(Draft.Tracks[s.Track].Fx,s.Video,s.Baseline+delta);Delta=delta;}
  internal static WaveR5 Mix(IEnumerable<WaveR5> input,double origin,double length){var waves=input.Where(w=>w!=null).ToArray();var output=new WaveR5{Origin=origin,Samples=new float[Math.Max(0,(int)Math.Ceiling(length*WaveR5.Rate))*2]};foreach(var wave in waves){int offset=(int)Math.Round((wave.Origin-origin)*WaveR5.Rate)*2;for(int i=0;i<wave.Samples.Length;i++){int at=i+offset;if(at>=0&&at<output.Samples.Length)output.Samples[at]+=wave.Samples[i]/Math.Max(1,waves.Length);}}return output;}
 }
}
