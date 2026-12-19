using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace Synkoz {
 internal static class SceneLearn27 {
  internal static void Edit(Form owner, Montage model, CompositionSettingsR21 settings,int index){
   var slot=LayoutsR91.Slot(settings,index);
   using(var form=new Form{Text="S"+(index+1)+" • Note MIDI",ClientSize=new Size(435,207),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false})
   using(var timer=new Timer{Interval=22}){
    var channel=new NumericUpDown{Left=128,Top=15,Width=75,Maximum=32,Value=slot.MidiChannel};
    var note=new NumericUpDown{Left=280,Top=15,Width=80,Minimum=-1,Maximum=127,Value=slot.MidiNote};
    var learn=new CheckBox{Left=16,Top=50,Width=385,Checked=true,Text="Learn • presse le bouton de scène, puis valide"};
    var message=new Label{Left=16,Top=80,Width=402,Height=66};
    var ok=new Button{Left=190,Top=161,Width=105,Height=30,Text="Appliquer"};
    var cancel=new Button{Left=307,Top=161,Width=105,Height=30,Text="Annuler",DialogResult=DialogResult.Cancel};
    var clear=new Button{Left=16,Top=161,Width=110,Height=30,Text="Désassigner"};
    form.Controls.AddRange(new Control[]{new Label{Text="Canal (0 = tous)",Left=16,Top=18,Width=109},channel,new Label{Text="Note",Left=230,Top=18,Width=48},note,learn,message,ok,cancel,clear});
    form.AcceptButton=ok;form.CancelButton=cancel;
    Func<LayoutSlotR91[]> duplicates=()=>settings.LayoutsR91.Where(s=>s!=slot&&note.Value>=0&&s.MidiNote==note.Value&&(channel.Value==0||s.MidiChannel==0||s.MidiChannel==channel.Value)).ToArray();
    Action update=delegate{
     var conflicts=duplicates();ok.Text=conflicts.Length==0?"Appliquer":"Réaffecter";
     message.Text=conflicts.Length>0?"Réaffecter retirera cette note de "+string.Join(", ",conflicts.Select(s=>"S"+(1+settings.LayoutsR91.IndexOf(s))))+".":note.Value<0?"Aucune note affectée.":"Canal "+channel.Value+" • note "+note.Value;
     if(note.Value>=0&&settings.Modifiers25.Any(m=>m.Note==note.Value&&(m.Channel==channel.Value||channel.Value==0||m.Channel==0)))message.Text+="\nCette note sert aussi de modificateur. Choisis de préférence un autre bouton.";
    };
    note.ValueChanged+=delegate{update();};channel.ValueChanged+=delegate{update();};update();
    clear.Click+=delegate{learn.Checked=false;note.Value=-1;};
    ok.Click+=delegate{foreach(var other in duplicates())other.MidiNote=-1;slot.MidiNote=(int)note.Value;slot.MidiChannel=(int)channel.Value;form.DialogResult=DialogResult.OK;};
    ControllerInputR60 input=null;
    try{
     try{input=new ControllerInputR60(ProjectMidiR60.Settings(model),false);
      input.Drain((a,b,c,t)=>{});
      input.RawNoteR70=(ch,n,on,t)=>{if(on&&learn.Checked){learn.Checked=false;channel.Value=ch;note.Value=n;update();}};
      timer.Tick+=delegate{try{input.Drain((a,b,c,t)=>{});}catch(Exception ex){timer.Stop();LogR9.Write(ex.ToString());message.Text=ex.Message;}};timer.Start();
     }catch(Exception ex){LogR9.Write(ex.ToString());message.Text=ex.Message;learn.Checked=false;}
     form.ShowDialog(owner);
    }finally{timer.Stop();if(input!=null)input.Dispose();}
   }
  }
 }
}
