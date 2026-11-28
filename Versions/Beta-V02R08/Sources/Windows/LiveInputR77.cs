using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Synkoz {
 public sealed partial class Track {internal bool LivePreviewR77;}
 public sealed class LiveInputSettingsR77 {
  public string TrackKey="";
  public double AudioDelayMs;
 }
 public sealed partial class CompositionSettingsR21 { public LiveInputSettingsR77 LiveInputR77=new LiveInputSettingsR77(); }
 internal static class LiveTakeR77 {
  internal static MediaBlock Block(Capture capture,int track,double start,double stop,double transportEpoch,double delayMs) {
   if(!capture.Valid||capture.Failed)throw new IOException("Prise non validée ; brut conservé : "+capture.File+". "+capture.Failure);
   double v=capture.VideoOrigin,a=capture.AudioOrigin;
   if(double.IsNaN(v)||(capture.Track.Audio!=null&&double.IsNaN(a)))throw new IOException("Horodatage de capture absent ; brut conservé : "+capture.File);
   double offset=transportEpoch-v;
   if(offset<-.05)throw new IOException("La caméra a démarré après le transport ; brut conservé : "+capture.File);
   double duration=Math.Min(stop-start,capture.Duration-Math.Max(0,offset));
   if(duration<=.001)throw new IOException("Prise trop courte ; brut conservé : "+capture.File);
   return new MediaBlock{Track=track,File=capture.File,RawFile=capture.File,RawDuration=capture.Duration,Start=start,Duration=duration,Video=true,Audio=capture.Track.Audio!=null,RawVideoZero=Math.Max(0,offset),RawAudioZero=capture.Track.Audio==null?(double?)null:transportEpoch-a-delayMs/1000,TrimPreroll23=true,NameR5="Webcam + micro"};
  }
  internal static bool Overlap(Montage m,int track,double start,double stop){return m.Blocks.Any(b=>b.Track==track&&b.Start<stop-1e-6&&b.Start+b.Duration>start+1e-6);}
 }
 internal sealed partial class CompositionLiveR60 {
  Capture captureR77;bool inputBusyR77,finalizingR77;double captureStartR77,captureEpochR77;bool captureTransportR77;
  internal Func<Track,string,int,bool,Capture> CreateInputR77=(track,folder,index,preview)=>Engine.Start(track,folder,index,preview);
  internal Func<System.Collections.Generic.List<Device>> ListInputsR77=()=>Engine.Devices();
  readonly CheckBox armInputR77=new CheckBox{Text="REC sur prise",AutoSize=true};
  readonly Label inputStatusR77=new Label{AutoSize=true,MaximumSize=new Size(650,0)};
  internal bool BusyInputR77 {get{return inputBusyR77||finalizingR77||captureR77!=null&&!captureR77.PreviewOnly;}}
  Track InputTrackR77 {get{return model.Tracks.FirstOrDefault(t=>t.SourceKey15==composition.LiveInputR77.TrackKey);}}
  void EnsureInputUiR77(){if(!(System.Threading.SynchronizationContext.Current is WindowsFormsSynchronizationContext))System.Threading.SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());}
  void SetupInputR77(FlowLayoutPanel bar){
   if(composition.LiveInputR77==null)composition.LiveInputR77=new LiveInputSettingsR77();
   var configure=new Button{Text="sur prise",AutoSize=true};var preview=new Button{Text="Direct / arrêter",AutoSize=true};
   configure.Click+=async delegate{EnsureInputUiR77();try{if(!CanConfigureR82())return;Pause();await StopPreviewR77();await ConfigureInputR77();}catch(Exception ex){Fail(ex);}};
   preview.Click+=async delegate{EnsureInputUiR77();try{if(!CanConfigureR82())return;Pause();if(captureR77!=null)await StopPreviewR77();else await OpenInputR77(false);lastDraw=-1;}catch(Exception ex){Fail(ex);}};
   bar.Controls.Add(configure);bar.Controls.Add(preview);bar.Controls.Add(armInputR77);inputStatusR77.MaximumSize=new Size(156,0);inputStatusR77.Width=156;inputStatusR77.AutoSize=true;inputInfoR82.Controls.Add(inputStatusR77);
   bool priorArm=false,changingArm=false;armInputR77.CheckedChanged+=delegate{if(changingArm)return;if(!CanConfigureR82()){changingArm=true;armInputR77.Checked=priorArm;changingArm=false;return;}priorArm=armInputR77.Checked;};
  }
  async Task ConfigureInputR77(){
   EnsureInputUiR77();inputBusyR77=true;inputStatusR77.Text="Recherche webcam / micro…";
   try{var devices=await Task.Run(()=>ListInputsR77());if(closed)return;while(drawing)await Task.Delay(15);
    using(var f=new Form{Text="sur prise — webcam + micro",Width=780,Height=430,StartPosition=FormStartPosition.CenterParent}){
     var flow=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true};
     var camera=new ComboBox{Width=530,DropDownStyle=ComboBoxStyle.DropDownList};var mic=new ComboBox{Width=530,DropDownStyle=ComboBoxStyle.DropDownList};
     camera.Items.AddRange(devices.Where(d=>d.Video&&!d.Desktop&&string.IsNullOrEmpty(d.PhoneSerial)&&string.IsNullOrEmpty(d.TextSource)).Cast<object>().ToArray());
     mic.Items.Add("Sans micro");mic.Items.AddRange(devices.Where(d=>!d.Video).Cast<object>().ToArray());
     var old=InputTrackR77;camera.SelectedIndex=camera.Items.Count==0?-1:0;mic.SelectedIndex=0;
     if(old!=null){for(int i=0;i<camera.Items.Count;i++)if(((Device)camera.Items[i]).Id==old.Video.Id)camera.SelectedIndex=i;for(int i=1;i<mic.Items.Count;i++)if(old.Audio!=null&&((Device)mic.Items[i]).Id==old.Audio.Id)mic.SelectedIndex=i;}
     var routing=new AudioRoutingPanelR46(old==null?new AudioRouteR46():old.AudioRouteR46);
     routing.Source(mic.SelectedItem as Device);mic.SelectedIndexChanged+=delegate{routing.Source(mic.SelectedItem as Device);};
     var delay=UiR2.Number(composition.LiveInputR77.AudioDelayMs,-2000,2000,0);
     var ok=new Button{Text="Ajouter / appliquer",AutoSize=true,DialogResult=DialogResult.OK,Enabled=camera.Items.Count>0};
     flow.Controls.AddRange(new Control[]{new Label{Text="Webcam",AutoSize=true},camera,new Label{Text="Micro",AutoSize=true},mic,routing,new Label{Text="Retard du micro enregistré (ms, positif = son retardé)",AutoSize=true},delay,new Label{Text="Aucune capture au chargement. REC sur prise inclut la caméra lorsque REC est armé.\nPlay seul reste une lecture ; Pause termine le segment enregistré.",AutoSize=true},ok});f.Controls.Add(flow);
     if(f.ShowDialog(this)!=DialogResult.OK)return;
     bool addSource=old==null||!composition.AllSourcesR24().Any(n=>n.MediaTrack==old.SourceKey15);
     if(addSource&&composition.Steps.Any(step=>step.Sources.Count>=64))throw new InvalidOperationException("La composition contient déjà 64 sources.");
     var route=routing.Value();var track=old??new Track{ShortName="Webcam + micro"};track.Video=(Device)camera.SelectedItem;track.Audio=mic.SelectedItem as Device;track.Encoder="x264";track.AudioRouteR46=route;
     if(old==null){model.Tracks.Add(track);if(!object.ReferenceEquals(model.Tracks,owner.Tracks))owner.Tracks.Add(track);composition.LiveInputR77.TrackKey=track.SourceKey15;}
     else {var original=owner.Tracks.FirstOrDefault(t=>t.SourceKey15==track.SourceKey15);if(original!=null){original.Video=track.Video;original.Audio=track.Audio;original.AudioRouteR46=route;}}
     if(addSource){var node=new GraphNode15{Kind=GraphKind15.Video,Name="Webcam + micro",MediaTrack=track.SourceKey15};foreach(var step in composition.Steps)step.Sources.Add(UiR2.Copy(node));composition.FlagsR67(node.Id).Record=true;}
     composition.LiveInputR77.AudioDelayMs=(double)delay.Value;RebuildRowsR67();revision++;lastDraw=-1;if(changed!=null)changed();inputStatusR77.Text="Entrée configurée — Direct pour voir la caméra";
    }
   }finally{inputBusyR77=false;}
  }
  async Task StopPreviewR77(){var c=captureR77;if(c==null||!c.PreviewOnly)return;captureR77=null;inputBusyR77=true;try{await Task.Run(()=>Engine.Stop(c));c.Clear();if(c.Failed)LogR9.Write(c.Errors.ToString());}finally{inputBusyR77=false;}inputStatusR77.Text="Entrée arrêtée";}
  Track ValidateInputStartR77(bool record){
   if(inputBusyR77||finalizingR77)throw new InvalidOperationException("Finalisation de la prise en cours.");
   var track=InputTrackR77;if(track==null)throw new InvalidOperationException("Choisis d’abord sur prise");
   if(!composition.AllSourcesR24().Any(n=>n.MediaTrack==track.SourceKey15))throw new InvalidOperationException("La source webcam a été retirée de la composition. Ajoute-la à nouveau avec sur prise");
   if(record&&Math.Abs(speedR62-1)>.000001)throw new InvalidOperationException("Pour capturer une entrée réelle, règle la lecture sur ×1.");
   int index=model.Tracks.IndexOf(track);if(record&&LiveTakeR77.Overlap(model,index,Position,end))throw new InvalidOperationException("Une prise existe dans la plage à enregistrer. Place le curseur après cette prise ou déplace son bloc dans Montage.");
   return track;
  }
  async Task OpenInputR77(bool record){
   var track=ValidateInputStartR77(record);int index=model.Tracks.IndexOf(track);
   await StopPreviewR77();inputBusyR77=true;Capture c=null;Exception failure=null;
   try{string folder=record?Path.Combine(ProjectStorageR11.Resources(owner),"Prises_direct",DateTime.Now.ToString("yyyyMMdd_HHmmss")+"_"+Guid.NewGuid().ToString("N")):null;if(record)Directory.CreateDirectory(folder);
    track.LivePreviewR77=true;c=CreateInputR77(track,folder,index,!record);captureR77=c;var wait=System.Diagnostics.Stopwatch.StartNew();
    while(true){bool ready;lock(c.Gate)ready=c.Preview!=null&&(!record||!double.IsNaN(c.VideoOrigin)&&(track.Audio==null||!double.IsNaN(c.AudioOrigin)));if(ready)break;if(closed||Engine.Exited(c)||wait.Elapsed.TotalSeconds>15)throw new IOException("Entrée indisponible. "+c.Errors.ToString());await Task.Delay(30);}
    inputStatusR77.Text=record?"Capture prête":"DIRECT — aucune prise enregistrée";
   }catch(Exception ex){captureR77=null;failure=ex;}
   if(failure!=null&&c!=null){await Task.Run(()=>Engine.Stop(c));c.Clear();LogR9.Write(c.Errors.ToString());}
   inputBusyR77=false;if(failure!=null)throw failure;
  }
  void MarkInputR77(){if(captureR77==null||captureR77.PreviewOnly)return;captureStartR77=position;captureEpochR77=Engine.Epoch();captureTransportR77=true;inputStatusR77.Text="● Capture webcam + micro";}
  async void FinishInputR77(double stop){
   EnsureInputUiR77();var c=captureR77;if(c==null||c.PreviewOnly||finalizingR77)return;captureR77=null;finalizingR77=true;bool use=captureTransportR77;captureTransportR77=false;
   double start=captureStartR77,epoch=captureEpochR77,delay=composition.LiveInputR77.AudioDelayMs;
   inputStatusR77.Text="Finalisation du média…";
   try{await Task.Run(()=>Engine.Stop(c));while(drawing)await Task.Delay(15);if(!use){LogR9.Write("Prise avant démarrage transport conservée : "+c.File);return;}
    var block=LiveTakeR77.Block(c,model.Tracks.IndexOf(c.Track),start,stop,epoch,delay);
    if(LiveTakeR77.Overlap(model,block.Track,block.Start,block.Start+block.Duration))throw new IOException("Chevauchement détecté ; brut conservé : "+c.File);
    model.Blocks.Add(block);if(!object.ReferenceEquals(model.Blocks,owner.Blocks)){var original=UiR2.Copy(block);original.Track=owner.Tracks.FindIndex(t=>t.SourceKey15==c.Track.SourceKey15);owner.Blocks.Add(original);}
    var am=PreviewAudioContextR23.Owner(model);if(block.Audio){var choices=RenderAudioR24.Choices(am);int ti=am.Tracks.FindIndex(t=>t.SourceKey15==c.Track.SourceKey15);if(!choices.Any(x=>x.Track==ti))choices.Add(new AudioChoiceR3{Track=ti});am.PreviewAudio939.PreviewAudioMode=2;am.PreviewAudio939.PreviewAudio=choices;}
    owner.MontageEditedR62=true;OrderR5.Ensure(owner);owner.Save();CloseAudio();audioSignature=null;revision++;lastDraw=-1;if(changed!=null)changed();inputStatusR77.Text="Prise ajoutée — "+block.Duration.ToString("0.00")+" s — automations conservées";
   }catch(Exception ex){Fail(ex);inputStatusR77.Text=ex.Message;}finally{c.Clear();finalizingR77=false;}
  }
  Bitmap InputFrameR77(string key){var c=captureR77;return c!=null&&c.Track.SourceKey15==key?CaptureImageR77.Read(c):null;}
  void TickInputR77(){if(captureR77==null)return;if(Engine.Exited(captureR77)){var c=captureR77;LogR9.Write("Entrée interrompue : "+c.Errors);Pause();if(c.PreviewOnly){var task=StopPreviewR77();}inputStatusR77.Text="Entrée interrompue — consulte le journal .log";}else lastDraw=-1;}
 }
}
