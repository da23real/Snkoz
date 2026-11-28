using System;using System.Threading.Tasks;using System.Runtime.CompilerServices;using System.Windows.Forms;
namespace Synkoz {
 internal sealed class PreviewWorkR28:INotifyCompletion {
  readonly Control owner;readonly Task task;
  PreviewWorkR28(Control control,Action work){owner=control;task=Task.Run(work);}
  internal static PreviewWorkR28 Run(Control owner,Action work){return new PreviewWorkR28(owner,work);}
  public PreviewWorkR28 GetAwaiter(){return this;}public bool IsCompleted{get{return false;}}
  public void GetResult(){task.GetAwaiter().GetResult();}
  public void OnCompleted(Action continuation){task.ContinueWith(done=>{try{owner.BeginInvoke(continuation);}catch(InvalidOperationException){continuation();}});}
 }
}
