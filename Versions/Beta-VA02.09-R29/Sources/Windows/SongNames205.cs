using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace UrbanKaoz {
 public sealed partial class Timeline {
  void RenameTrack205(int track){
   using(var form=new Form{Text="Nom de la piste "+(track+1),ClientSize=new Size(310,100),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
    var name=new TextBox{Left=12,Top=12,Width=286,MaxLength=7,Text=m.Names205[track]??""};
    var ok=new Synkoz.RoundedButtonR15{Text="Valider",Left=115,Top=52,DialogResult=DialogResult.OK};
    var cancel=new Synkoz.RoundedButtonR15{Text="Annuler",Left=210,Top=52,DialogResult=DialogResult.Cancel};
    form.Controls.AddRange(new Control[]{name,ok,cancel});form.AcceptButton=ok;form.CancelButton=cancel;
    if(Synkoz.DialogsR15.Show(form, FindForm())!=DialogResult.OK)return;
    foreach(char c in name.Text)if(c<32||c>126){Reject205("Le nom de piste utilise au maximum 7 caractères ASCII.");return;}
    var hex=new StringBuilder();foreach(char c in name.Text)hex.Append(((int)c).ToString("X2"));
    send("TRACKNAME205,"+track+","+hex);
   }
  }
 }
}
