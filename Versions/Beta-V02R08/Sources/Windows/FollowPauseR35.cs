using System;
using System.Collections.Generic;
using System.Linq;
namespace Synkoz {
 internal sealed class TakeRangeR35 {internal double Begin,End;internal uint Tick;}
 internal sealed class FollowPauseR35 {
  internal readonly List<TakeRangeR35> Ranges=new List<TakeRangeR35>();
  internal bool Paused,Pending;double requested;uint lastTick;bool hasTick;
  internal void Reset(){Ranges.Clear();Paused=Pending=hasTick=false;requested=0;}
  internal void Request(double now){Pending=!Pending;requested=now;}
  internal bool Accept(uint tick,double epoch,ref double begin,ref uint beginTick){
   if(!Pending||double.IsNaN(begin)||epoch<requested||tick%6144!=0||(hasTick&&tick==lastTick))return false;
   hasTick=true;lastTick=tick;Pending=false;
   if(!Paused){if(epoch>begin)Ranges.Add(new TakeRangeR35{Begin=begin,End=epoch,Tick=beginTick});Paused=true;}
   else {begin=epoch;beginTick=tick;Paused=false;}return true;
  }
  internal List<TakeRangeR35> Finish(double begin,double end,uint tick){var result=new List<TakeRangeR35>(Ranges);if(!Paused&&!double.IsNaN(begin)&&end>begin)result.Add(new TakeRangeR35{Begin=begin,End=end,Tick=tick});return result;}
  internal double Duration(double begin,double now){return Ranges.Sum(r=>r.End-r.Begin)+(Paused||double.IsNaN(begin)?0:Math.Max(0,now-begin));}
 }
 public sealed partial class CapturePanel {
  readonly FollowPauseR35 followPause35=new FollowPauseR35();
  void RequestFollowPause35(){if(!recording||busy||double.IsNaN(music)||followArmed23)return;followPause35.Request(Engine.Epoch());UpdateFollowPause35();}
  void UpdateFollowPause35(){pause.Text=followPause35.Pending?"Annuler attente":followPause35.Paused?"▶ Reprendre":"Ⅱ Pause";status.Text=followPause35.Pending?(followPause35.Paused?"Reprise au prochain début de groupe de 4 mesures":"Pause à la fin du groupe de 4 mesures"):followPause35.Paused?"Prise en pause · Teensy continue · intervalle exclu du montage":"Prise en cours · Teensy indépendant";}
  void FollowBoundary35(uint type,uint tick,double epoch){if(type==0&&!followArmed23&&followPause35.Accept(tick,epoch,ref music,ref musicTick))UpdateFollowPause35();}
 }
}
