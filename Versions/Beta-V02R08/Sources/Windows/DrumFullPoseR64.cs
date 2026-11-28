using System;
using System.Drawing;
namespace Synkoz {
 internal sealed partial class DrumRunR52 {
  // Complete-pose atlas: rest, kick, snare, hi-hat, toms, crash, combined, final.
  // Preserve the user's GM note-to-instrument map; translate its gesture slots.
  internal static int FullPoseChoiceR70(System.Collections.Generic.IEnumerable<Tuple<int,double>> active,double latest){int[] atlas={2,3,4,4,5,5,1,3},priority={8,2,5,5,4,4,7,1};int chosen=0,best=-1;foreach(var hit in active){if(hit.Item2<latest-1.0/30||hit.Item1<0||hit.Item1>=8)continue;if(priority[hit.Item1]>best){best=priority[hit.Item1];chosen=atlas[hit.Item1];}}return chosen;}
  void DrawFullPoseR64(Graphics g,double time){
   int chosen=0;double latest=double.NegativeInfinity;var active=new System.Collections.Generic.List<Tuple<int,double>>();
   for(int member=0;member<4;member++){int frame=Frame(member,time);if(frame<0)continue;var list=cues[member];int lo=0,hi=list.Count;while(lo<hi){int mid=(lo+hi)/2;if(list[mid].Time<=time+1e-9)lo=mid+1;else hi=mid;}if(lo>0){double stamp=list[lo-1].Time;latest=Math.Max(latest,stamp);active.Add(Tuple.Create(frame,stamp));}}
   chosen=FullPoseChoiceR70(active,latest);
   var image=hits[chosen];float scale=Math.Min(640f/image.Width,640f/image.Height);float width=image.Width*scale,height=image.Height*scale;g.DrawImage(image,(640-width)/2,(640-height)/2,width,height);
  }
 }
}
