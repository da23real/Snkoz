using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
namespace Synkoz {
 public sealed class Modifier25 {
  public int Note=-1,Channel,Key,Effect; public double Seconds=.5;
  internal static Modifier25[] Defaults(){return Enumerable.Range(0,4).Select(i=>new Modifier25{Effect=i,Note=60+i,Channel=1}).ToArray();}
 }
 public sealed partial class CompositionSettingsR21 {public Modifier25[] Modifiers25=Modifier25.Defaults();}
 internal static class Transitions25 {
  static readonly CompositionTransitionR24[] kinds={CompositionTransitionR24.Cross25,CompositionTransitionR24.Fade,CompositionTransitionR24.Slide25,CompositionTransitionR24.Zoom25};
  internal static void Resolve(CompositionSettingsR21 s,CompositionStepR21 step,int slot){
   step.TransitionR24=CompositionTransitionR24.None;
   if(slot<1||slot>4)return;
   var m=s.Modifiers25[slot-1];step.TransitionR24=kinds[m.Effect];step.TransitionSecondsR24=m.Seconds;
  }
  internal static bool Edit(Form owner,Montage model,CompositionSettingsR21 settings){
   var mods=UiR2.Copy(settings.Modifiers25);
   using(var f=new Form{Text="Composition • Transitions A–D",ClientSize=new Size(794,296),KeyPreview=true,StartPosition=FormStartPosition.CenterParent,AutoScaleMode=AutoScaleMode.None})
   using(var timer=new Timer{Interval=16}){
    int learning=-1,key=-1;ControllerInputR60 input=null;
    var status=new Label{Left=16,Top=192,Width=755,Height=41,Text="Maintiens la note ou la touche, puis appelle S1 à S5. Sans modificateur : coupe directe.\nCanal 0 = tous. Note −1 = désactivée. Échap efface une touche en mode Clavier."};
    f.Controls.Add(status);
    int[] pos={15,49,222,312,380,462,552,683};
    string[] cols={"","Effet","Secondes","Canal","Note","MIDI","Clavier",""};
    for(int k=0;k<cols.Length;k++)f.Controls.Add(new Label{Left=pos[k],Top=14,Width=k==1?160:79,Text=cols[k]});
    var keys=new Button[4];
    f.KeyDown+=(sender,e)=>{if(key>=0){mods[key].Key=e.KeyCode==Keys.Escape?0:(int)e.KeyCode;keys[key].Text=mods[key].Key==0?"Choisir…":e.KeyCode.ToString();key=-1;e.SuppressKeyPress=true;status.Text="Touche mise à jour.";}}; 
    for(int i=0;i<4;i++){
     int row=i,y=42+36*i;var m=mods[i];
     var effect=new ComboBox{Left=pos[1],Top=y,Width=161,DropDownStyle=ComboBoxStyle.DropDownList};
     effect.Items.AddRange(new[]{"Fondu enchaîné","Fondu au noir","Glissement","Zoom arrière"});effect.SelectedIndex=m.Effect;
     effect.SelectedIndexChanged+=delegate{m.Effect=effect.SelectedIndex;};
     var seconds=new NumericUpDown{Left=pos[2],Top=y,Width=77,DecimalPlaces=2,Increment=.05M,Minimum=.04M,Maximum=5,Value=(decimal)m.Seconds};
     seconds.ValueChanged+=delegate{m.Seconds=(double)seconds.Value;};
     var channel=new NumericUpDown{Left=pos[3],Top=y,Width=56,Maximum=32,Value=m.Channel};
     channel.ValueChanged+=delegate{m.Channel=(int)channel.Value;};
     var note=new NumericUpDown{Left=pos[4],Top=y,Width=69,Minimum=-1,Maximum=127,Value=m.Note};
     note.ValueChanged+=delegate{m.Note=(int)note.Value;};
     var learn=new Button{Text="Learn",Left=pos[5],Top=y-2,Width=78,Height=26};
     learn.Click+=delegate{
      try{
       key=-1;learning=-1;if(input==null)input=new ControllerInputR60(ProjectMidiR60.Settings(model),false);
       input.Drain((a,b,c,t)=>{});learning=row;status.Text="Joue la note du modificateur "+(char)(65+row)+"…";
       input.RawNoteR70=(ch,n,on,t)=>{if(!on||learning!=row)return;channel.Value=ch;note.Value=n;learning=-1;status.Text="Note apprise.";};
       timer.Start();
      }catch(Exception ex){LogR9.Write(ex.ToString());status.Text=ex.Message;}
     };
     var keyboard=keys[i]=new Button{Left=pos[6],Top=y-2,Width=116,Height=26,Text=m.Key==0?"Choisir…":((Keys)m.Key).ToString()};
     keyboard.Click+=delegate{learning=-1;key=row;status.Text="Appuie sur la touche à utiliser, ou Échap pour effacer.";f.ActiveControl=null;};
     var clear=new Button{Text="Effacer",Left=pos[7],Top=y-2,Width=90,Height=26};
     clear.Click+=delegate{learning=key=-1;note.Value=-1;m.Key=0;keyboard.Text="Choisir…";};
     f.Controls.AddRange(new Control[]{new Label{Text=((char)(65+i)).ToString(),Left=15,Top=y+3,Width=28},effect,seconds,channel,note,learn,keyboard,clear});
    }
    timer.Tick+=delegate{if(input!=null)input.Drain((a,b,c,t)=>{});};
    var ok=new Button{Text="Appliquer",Left=551,Top=246,Height=31,Width=105,DialogResult=DialogResult.OK};
    var cancel=new Button{Text="Annuler",Left=666,Top=246,Height=31,Width=105,DialogResult=DialogResult.Cancel};
    f.Controls.AddRange(new Control[]{ok,cancel});
    try{if(f.ShowDialog(owner)!=DialogResult.OK)return false;settings.Modifiers25=mods;return true;}
    finally{timer.Stop();if(input!=null)input.Dispose();}
   }
  }
 }
 internal sealed partial class CompositionLiveR60 {
  readonly HashSet<int> notes25=new HashSet<int>(),keys25=new HashSet<int>();
  int previewSlot25=-1;double previewAt25;
  internal void Clear25(){keys25.Clear();notes25.Clear();}
  internal bool Key25(int k,bool down){
   if(!down){keys25.Remove(k);return false;}
   if(!composition.Modifiers25.Any(m=>m.Key!=0&&m.Key==k))return false;
   keys25.Add(k);return true;
  }
  int Modifier25(){
   for(int i=0;i<4;i++){var m=composition.Modifiers25[i];
    if(keys25.Contains(m.Key)||notes25.Any(n=>n%128==m.Note&&(m.Channel==0||m.Channel==n/128)))return i+1;}
   return 0;
  }
  void SceneNote25(int channel,int note,bool on){
   if(PlaybackOnlyR86)return;
   int id=channel*128+note;if(!on){notes25.Remove(id);return;}
   notes25.Remove(id);
   LayoutsR91.Ensure(composition);
   int index=composition.LayoutsR91.FindIndex(s=>s.MidiNote==note&&s.MidiChannel==channel&&LayoutsR91.Has(s));if(index<0)index=composition.LayoutsR91.FindIndex(s=>s.MidiNote==note&&s.MidiChannel==0&&LayoutsR91.Has(s));
   if(index>=0){
    RecallSlotR91(index);
    if(!composition.RecordLayoutsR95)ShowNoticeR82("S"+(index+1)+" • aperçu seul, coche SX pour enregistrer");
   }else if(!composition.Modifiers25.Any(m=>m.Note==note&&(m.Channel==0||m.Channel==channel))){
    if(!playing)ShowNoticeR82("Canal "+channel+" • note "+note+" sans scène associée");
   }
   notes25.Add(id);
  }
  void Preview25(CompositionSettingsR21 c,double local){
   if(previewSlot25>=0&&local>=previewAt25&& !c.LayoutCallsR93.Any(x=>x.Time>previewAt25&&x.Time<=local))
    LayoutsR91.ApplyStep(c,previewSlot25,local);
   foreach(var step in c.Steps)step.TransitionR24=CompositionTransitionR24.None;
  }
 }
}
