using System;using System.Collections.Concurrent;using System.Windows.Forms;
namespace Synkoz {
 internal sealed class PreparationProgressR61:IDisposable {
  readonly ConcurrentDictionary<int,Tuple<string,int>> pending=new ConcurrentDictionary<int,Tuple<string,int>>();readonly Timer timer=new Timer{Interval=100};readonly Action<int,string,int> display;
  internal PreparationProgressR61(Action<int,string,int> action){display=action;timer.Tick+=delegate{Flush();};timer.Start();}
  internal void Report(int track,string text,int value){pending[track]=Tuple.Create(text,value);}
  internal void Flush(){foreach(int track in pending.Keys){Tuple<string,int> item;if(pending.TryRemove(track,out item))display(track,item.Item1,item.Item2);}}
  public void Dispose(){timer.Dispose();Flush();}
 }
}
