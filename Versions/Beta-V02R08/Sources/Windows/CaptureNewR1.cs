using System;using System.IO;using System.Threading.Tasks;using System.Diagnostics;using System.Web.Script.Serialization;
namespace Synkoz {
 public sealed partial class CapturePanel {
  internal async Task NewConfigR1(){
   if(!CaptureEditableR30)return;busy=true;Lock();
   try{await StopPreviews();
    if(WriteMicroA01!=null)WriteMicroA01(new JavaScriptSerializer().Serialize(new UrbanKaoz.DisplayRecorder.AudioMidiForm.AudioSettings918()));
    tracks.Clear();latencyA01=new LatencySettingsA01();microOnTakeA01.Checked=false;
    Render();status.Text="Nouvelle configuration vide · ajouter une piste pour choisir une source.";
   }catch(Exception ex){LogR9.Write("Nouvelle config : "+ex);status.Text=ex.Message;}
   finally{busy=false;Lock();}
  }
 }
 internal static class TakeFolderR1 {
  internal static ProcessStartInfo Command(string path){if(string.IsNullOrWhiteSpace(path)||!Directory.Exists(path))throw new DirectoryNotFoundException("Dossier de la prise indisponible.");return new ProcessStartInfo(Path.GetFullPath(path)){UseShellExecute=true};}
  internal static void Open(string path){using(var process=Process.Start(Command(path))){} }
 }
}
