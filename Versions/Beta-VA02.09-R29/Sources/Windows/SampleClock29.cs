using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Synkoz {
 public sealed partial class Track { internal volatile bool Master29; }

 // Only touched under Capture.Gate. Count input frames before routing, codecs or resampling.
 internal sealed class SampleClock29 {
  static readonly Regex fields=new Regex(@"\brate:\s*(\d+)\s+nb_samples:\s*(\d+)",RegexOptions.CultureInvariant);
  internal long Frames;
  internal int Rate;
  internal double Last;
  internal string Error;
  internal void Observe(string line,double received){
   if(Error!=null)return;
   Match m=fields.Match(line);
   int rate,count;
   if(!m.Success||!int.TryParse(m.Groups[1].Value,out rate)||!int.TryParse(m.Groups[2].Value,out count)||rate<=0||count<=0){
    Error="Compteur audio illisible.";return;
   }
   if(Rate!=0&&Rate!=rate){Error="Fréquence audio modifiée pendant la prise.";return;}
   Rate=rate;Frames+=count;Last=received;
  }
  internal double Position(double origin){return origin+Frames/(double)Rate;}
  internal bool Lost(double now){return Error!=null||Rate==0||now-Last>3;}
 }

 public sealed partial class CapturePanel {
  readonly ComboBox audioChoice29=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=255,DropDownWidth=450,Margin=new Padding(4,12,2,0),AccessibleName="Piste de référence audio"};
  sealed class Choice29 {
   internal Track Track;
   internal string Label;
   public override string ToString(){return Label;}
  }
  bool AudioMode29 {get{return midiMode941.SelectedIndex==4;}}
  Track reference29;
  Capture master29;
  string loss29;
  void RefreshChoices29(){
   var old=audioChoice29.SelectedItem as Choice29;
   audioChoice29.Items.Clear();
   foreach(var t in tracks){
    if(t.Audio==null||Engine.IsPhone(t)||t.Midi945||t.Video!=null&&!string.IsNullOrEmpty(t.Video.TextSource))continue;
    var item=new Choice29{Track=t,Label="Piste "+(tracks.IndexOf(t)+1)+" · "+t.Audio.Name};
    audioChoice29.Items.Add(item);
    if(old!=null&&old.Track==t)audioChoice29.SelectedItem=item;
   }
   if(audioChoice29.Items.Count==0)audioChoice29.Items.Add("Ajouter une entrée audio locale");
   if(audioChoice29.SelectedIndex<0)audioChoice29.SelectedIndex=0;
  }
  bool SelectMaster29(){
   loss29=null;
   if(!AudioMode29||latencyTakingA01)return true;
   RefreshChoices29();
   var choice=audioChoice29.SelectedItem as Choice29;
   if(choice==null){status.Text="Synchro carte son · configure une piste audio locale avant la prise.";return false;}
   reference29=choice.Track;
   reference29.Master29=true;
   return true;
  }
  async Task AttachMaster29(){
   if(reference29==null)return;
   var c=active.FirstOrDefault(x=>x.Track==reference29);
   if(c==null||!AvailableR51(c))throw new IOException("Entrée de référence audio indisponible.");
   for(int i=0;i<60;i++){
    lock(c.Gate){
     if(c.Samples29.Error!=null)throw new IOException(c.Samples29.Error);
     if(!double.IsNaN(c.AudioOrigin)&&!c.Samples29.Lost(Engine.Epoch())){
      master29=c;return;
     }
    }
    if(Engine.Exited(c))break;
    await Task.Delay(50);
   }
   throw new IOException("Aucun échantillon de la carte son choisie.");
  }
  double SampleTime29(){
   var c=master29;
   lock(c.Gate)return c.Samples29.Position(c.AudioOrigin);
  }
  bool CheckLoss29(){
   var c=master29;
   if(c==null||busy||loss29!=null)return false;
   lock(c.Gate){
    if(!c.Samples29.Lost(Engine.Epoch())&&!c.Failed&&!c.Closed)return false;
    loss29="Synchro carte son interrompue · "+(c.Samples29.Error??"flux audio perdu")+". Prise arrêtée au dernier échantillon.";
   }
   clockIncomplete=true;LogR9.Write(loss29);project.Warnings.Add(loss29);status.Text=loss29;
   BeginInvoke(new Action(async delegate{
    if(recording&&master29==c&&!busy){await Finish(false);if(!IsDisposed&&loss29!=null)status.Text=loss29;}
   }));
   return true;
  }
  void ClearMaster29(){
   if(reference29!=null)reference29.Master29=false;
   reference29=null;master29=null;
  }
 }
}
