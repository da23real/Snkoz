using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Threading;
namespace Synkoz {
 internal static class LiveAudioR61 {
  internal static string Prepare(Montage model,double begin,double end,string work,CancellationToken token,double speed=1){
   var m=PreviewAudioContextR23.Owner(model);var choices=RenderAudioR24.Choices(m);LogR9.Write("Mixage audio: "+choices.Count+" piste(s) active(s)");if(choices.Count==0)return null;
   Directory.CreateDirectory(work);var inputs=new List<string>();var filters=new List<string>();
   for(int i=0;i<choices.Count;i++){var c=choices[i];string path=Path.Combine(work,"source"+i+".wav");var sourceModel=m;if(m.Tracks[c.Track].Fx.Audio.InputVolumeR06<10){sourceModel=Engine.Snapshot936(m);sourceModel.Tracks[c.Track].Fx.Audio=new AudioFxR2{InputVolumeR06=0};}RenderRangeR3.Prepare(sourceModel,c.Track,path,begin,end-begin,0,token,true);inputs.Add("-i "+Engine.Q(path));filters.Add("["+i+":a]volume="+Math.Pow(10,c.GainDb/20).ToString("R",Engine.Inv)+"[a"+i+"]");}
   filters.Add(string.Concat(Enumerable.Range(0,choices.Count).Select(i=>"[a"+i+"]"))+"amix=inputs="+choices.Count+":normalize=0:duration=longest,alimiter=limit=0.98:level=false:latency=true[out]");
   string output=Path.Combine(work,"preview.wav");RenderRangeR3.Run("-v error -y "+string.Join(" ",inputs)+" -filter_complex "+Engine.Q(string.Join(";",filters))+" -map [out] -c:a pcm_s16le "+Engine.Q(output),token);if(Math.Abs(speed-1)<.000001)return output;string adjusted=Path.Combine(work,"preview-rate.wav");string tempo=speed<.5?"atempo=0.5,atempo="+(speed*2).ToString("R",Engine.Inv):"atempo="+speed.ToString("R",Engine.Inv);RenderRangeR3.Run("-v error -y -i "+Engine.Q(output)+" -af "+Engine.Q(tempo)+" -c:a pcm_s16le "+Engine.Q(adjusted),token);return adjusted;
  }
 }
}
