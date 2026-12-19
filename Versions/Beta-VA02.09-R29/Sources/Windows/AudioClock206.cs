using System;
using System.Diagnostics;
namespace Synkoz {
 // Device polling stays on the audio clock worker. UI reads only this short snapshot.
 internal sealed class AudioClock206 {
  readonly object gate=new object(); double origin,speed=1,observed,last;long stamp;bool ready;
  internal void Reset(double at,double rate){lock(gate){origin=last=at;speed=rate;observed=0;stamp=0;ready=false;}}
  internal void Observe(double seconds,long now){if(double.IsNaN(seconds)||double.IsInfinity(seconds)||seconds<0)return;lock(gate){if(!ready||seconds>observed){observed=seconds;stamp=now;ready=true;}}}
  internal double Position(long now,double queuedSeconds,bool playing){lock(gate){if(!ready)return last;double elapsed=playing?Math.Max(0,(now-stamp)/(double)Stopwatch.Frequency):0;
   double seconds=Math.Min(Math.Max(observed,queuedSeconds),observed+Math.Min(.1,elapsed));
   double value=origin+seconds*speed;if(value>last)last=value;return last;
  }}
 }
}
