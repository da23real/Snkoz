using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
namespace UrbanKaoz.DisplayRecorder {
 internal sealed partial class MainForm {
  NamedPipeServerStream teeAccess47;
  bool teeAccessClosing47;
  internal string TeeAccessCommand47(string command){
   if(command=="STATUS")return "OK CONNECTED="+(ready?1:0)+" CONNECTING="+(connecting909?1:0)+" AUTO="+(autoConnect909.Checked?1:0);
   if(command!="DISCONNECT")return "ERROR UNKNOWN_COMMAND";
   if(log!=null||(capture933!=null&&capture933.Busy))return "BUSY RECORDING_OR_CAPTURE";
   autoConnect909.Checked=false;controls933=false;Disconnect();
   Notice("Connexion Teensy libérée pour les tests ou le flash. Reconnexion manuelle disponible.");
   return "OK DISCONNECTED";
  }
  void StartTeeAccess47(){
   var thread=new Thread(delegate(){
    while(!teeAccessClosing47){
     try{
      var acl=new PipeSecurity();acl.SetAccessRuleProtection(true,false);
      acl.AddAccessRule(new PipeAccessRule(WindowsIdentity.GetCurrent().User,PipeAccessRights.FullControl,AccessControlType.Allow));
      using(var pipe=new NamedPipeServerStream("Snkoz.Tee."+Process.GetCurrentProcess().Id,PipeDirection.InOut,1,PipeTransmissionMode.Byte,PipeOptions.Asynchronous,1024,1024,acl)){
       teeAccess47=pipe;if(teeAccessClosing47)return;pipe.WaitForConnection();
       byte[] buffer=new byte[64];var pending=pipe.BeginRead(buffer,0,buffer.Length,null,null);
       if(!pending.AsyncWaitHandle.WaitOne(2000)){pipe.Close();continue;}
       int n=pipe.EndRead(pending);string cmd=Encoding.ASCII.GetString(buffer,0,n).Trim();
       int dispatchState=0; // 0 queued, 1 started, 2 cancelled
       string answer="ERROR CLOSING";using(var done=new ManualResetEvent(false)){
        if(!teeAccessClosing47&&!IsDisposed){BeginInvoke((Action)delegate{if(Interlocked.CompareExchange(ref dispatchState,1,0)!=0)return;try{answer=TeeAccessCommand47(cmd);}catch(Exception ex){Synkoz.LogR9.Write(ex.ToString());answer="ERROR DISCONNECT";}finally{try{done.Set();}catch(ObjectDisposedException){}}});
         if(!done.WaitOne(3000))answer=Interlocked.CompareExchange(ref dispatchState,2,0)==0?"ERROR UI_TIMEOUT":"ERROR UI_IN_PROGRESS";}
        byte[] bytes=Encoding.ASCII.GetBytes(answer+"\n");pipe.Write(bytes,0,bytes.Length);pipe.Flush();
       }
      }
     }catch(Exception ex){if(!teeAccessClosing47){Synkoz.LogR9.Write("Teensy access: "+ex);Thread.Sleep(250);}}
     finally{teeAccess47=null;}
    }
   });thread.IsBackground=true;thread.Name="Snkoz Teensy access";thread.Start();
  }
  void StopTeeAccess47(){teeAccessClosing47=true;try{if(teeAccess47!=null)teeAccess47.Dispose();}catch(Exception ex){Synkoz.LogR9.Write(ex.ToString());}}
 }
}
