using System;using System.Linq;using System.Collections.Generic;using System.Drawing;using System.Windows.Forms;
namespace Synkoz {
 internal static class RemixRulesR24 {
  internal static string Validate(List<MediaBlock> original,List<int> order,bool lengths,bool unique,bool limit,Montage model=null){
   var map=original.ToDictionary(b=>b.NumberR5);if(order.Any(n=>!map.ContainsKey(n)))return "Un bloc source a été supprimé. Retire-le du remix.";
   if(unique&&order.Distinct().Count()!=order.Count)return "Usage unique : ce bloc est déjà utilisé.";
   if(limit&&order.Sum(n=>Ticks(model,map[n]))>original.Sum(b=>Ticks(model,b)))return "Le remix dépasserait la durée d’origine.";
   return null;
  }
  internal static List<int> Initial(Montage m,List<MediaBlock> blocks){return m.RemixInitializedR37&&m.OrderR5!=null?m.OrderR5.ToList():blocks.Select(b=>b.NumberR5).ToList();}
  internal static List<int> Move(List<int> draft,int from,int to,bool keep){var next=draft.ToList();if(from<0||from>=next.Count)return next;if(keep){if(to<0||to>=next.Count)return next;int old=next[to];next[to]=next[from];next[from]=old;}else{int value=next[from];next.RemoveAt(from);next.Insert(to<0?next.Count:Math.Min(to,next.Count),value);}return next;}
  internal static long Ticks(Montage m,MediaBlock b){return Math.Max(0,(long)Math.Round(MusicalTimeR11.Beats(m??new Montage(),b.Duration,b.Start)*MusicalTimeR11.PPQ));}
  internal static string Position(long tick){long bar=(long)Math.Floor(tick/(4.0*MusicalTimeR11.PPQ)),within=tick-bar*4*MusicalTimeR11.PPQ;return "M"+(bar+1)+" · "+(within/MusicalTimeR11.PPQ+1)+" · "+(within%MusicalTimeR11.PPQ);}
  internal static string Duration(long ticks){if(ticks>=384)return (ticks/384.0).ToString("0.###")+" mesures";int[] values={192,96,48,24,12,6};string[] notes={"𝅗𝅥","♩","♪","𝅘𝅥𝅯","𝅘𝅥𝅰","𝅘𝅥𝅱"};for(int i=0;i<values.Length;i++){if(ticks==values[i])return notes[i];if(ticks*2==values[i]*3)return notes[i]+" ·";if(ticks*3==values[i]*2)return notes[i]+" ₃";}return (ticks/96.0).ToString("0.###")+" ♩";}
  internal static string Length(Montage m,MediaBlock b){return Duration(Ticks(m,b));}
  internal static string Time(double seconds){return TimeSpan.FromSeconds(seconds).ToString(@"hh\:mm\:ss\.fff");}
 }
}
