using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Threading;
namespace Synkoz {
 internal static class LiveAudioR61 {
  internal static string Prepare(Montage model,double begin,double end,string work,CancellationToken token,double speed=1){
   var m=PreviewAudioContextR23.Owner(model);var choices=RenderAudioR24.Choices(m);if(choices.Count==0&&m.PreviewAudio939.PreviewAudioMode==0){int t=-1;for(int i=0;i<m.Tracks.Count;i++)if(Engine.HasAudio(m.Tracks[i])&&!m.Tracks[i].Muted940&&!m.Tracks[i].MuteAudioR21&&m.Blocks.Any(b=>b.Track==i&&b.Audio&&!b.Muted940)){t=i;break;}if(t>=0)choices=new List<AudioChoiceR3>{new AudioChoiceR3{Track=t}};}LogR9.Write("Preview audio: mode="+m.PreviewAudio939.PreviewAudioMode+" choix="+choices.Count+" ref="+m.ReferenceAudio);if(choices.Count==0)return null;
   Directory.CreateDirectory(work);var inputs=new List<string>();var filters=new List<string>();
   for(int i=0;i<choices.Count;i++){var c=choices[i];string path=Path.Combine(work,"source"+i+".wav");RenderRangeR3.Prepare(m,c.Track,path,begin,end-begin,0,token,true);inputs.Add("-i "+Engine.Q(path));filters.Add("["+i+":a]volume="+Math.Pow(10,c.GainDb/20).ToString("R",Engine.Inv)+"[a"+i+"]");}
   filters.Add(string.Concat(Enumerable.Range(0,choices.Count).Select(i=>"[a"+i+"]"))+"amix=inputs="+choices.Count+":normalize=0:duration=longest,alimiter=limit=0.98:level=false:latency=true[out]");
   string output=Path.Combine(work,"preview.wav");RenderRangeR3.Run("-v error -y "+string.Join(" ",inputs)+" -filter_complex "+Engine.Q(string.Join(";",filters))+" -map [out] -c:a pcm_s16le "+Engine.Q(output),token);if(Math.Abs(speed-1)<.000001)return output;string adjusted=Path.Combine(work,"preview-rate.wav");string tempo=speed<.5?"atempo=0.5,atempo="+(speed*2).ToString("R",Engine.Inv):"atempo="+speed.ToString("R",Engine.Inv);RenderRangeR3.Run("-v error -y -i "+Engine.Q(output)+" -af "+Engine.Q(tempo)+" -c:a pcm_s16le "+Engine.Q(adjusted),token);return adjusted;
  }
 }
}
