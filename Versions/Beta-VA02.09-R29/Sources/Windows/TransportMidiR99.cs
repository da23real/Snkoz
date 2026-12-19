using System;using System.Linq;using System.Drawing;using System.Collections.Generic;using System.Windows.Forms;
namespace Synkoz {
 // Assignation d'un CC du contrôleur à une commande de transport.
 public sealed class TransportAssignR99 {public string Action="",Name="";public int Channel=1,CC=-1;}
 public sealed partial class CompositionSettingsR21 {
  public int ActiveLayoutR99=-1;
  public bool FlagsRecordR99;
  public List<TransportAssignR99> TransportR99=new List<TransportAssignR99>();
 }
 internal static class TransportMidiR99 {
  internal static readonly string[] Keys={"Lecture","Stop","REC","Retour","Avance","Pause","Coupure","Bloc précédent","Bloc suivant","Fixer CC"};
  internal static readonly string[] Labels={"Lecture / Pause","Stop","REC (armer)","Retour (mesure)","Avance (mesure)","Pause","Découper le bloc","Bloc précédent","Bloc suivant","Fixer CC"};
  internal static void Ensure(CompositionSettingsR21 s){
   if(s==null)return;
   if(s.TransportR99==null)s.TransportR99=new List<TransportAssignR99>();
   foreach(var key in Keys){if(!s.TransportR99.Any(t=>t!=null&&t.Action==key))s.TransportR99.Add(new TransportAssignR99{Action=key,Name=Labels[Array.IndexOf(Keys,key)],Channel=1,CC=-1});}
  }
  internal static string Describe(TransportAssignR99 t){return t==null||t.CC<0?"—":("Canal "+t.Channel+" · CC "+t.CC);}
  internal static bool Match(CompositionSettingsR21 s,int ch,int cc,out string action){
   action=null;Ensure(s);
   foreach(var t in s.TransportR99){if(t==null||t.CC<0||t.Action==null)continue;if(t.Channel==ch&&t.CC==cc){action=t.Action;return true;}}
   return false;
  }
 }
 internal sealed partial class TransportAssignDialogR99 : Form {
  readonly Montage model;readonly CompositionSettingsR21 settings;readonly Action commit;
  readonly FlowLayoutPanel list=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(10)};
  readonly Label status=new Label{Dock=DockStyle.Bottom,Height=44,ForeColor=Color.FromArgb(60,60,60)};
  ControllerInputR60 learn;Timer timer;TransportAssignR99 target;Action refresh=null;
  TransportAssignDialogR99(Montage m,CompositionSettingsR21 s,Action changed,bool inlineR26=false){
   model=m;settings=s;commit=changed;
   Text="Assignation du transport MIDI";Width=640;Height=430;StartPosition=FormStartPosition.CenterParent;MinimizeBox=false;MaximizeBox=false;ShowInTaskbar=false;
   TransportMidiR99.Ensure(settings);
   // Le panneau intégré fournit ses propres boutons et n'affiche jamais la grille du dialogue.
   if(inlineR26){Controls.Add(list);return;}
   foreach(var item in settings.TransportR99){
    var row=new TableLayoutPanel{Width=590,Height=34,ColumnCount=4,Margin=new Padding(0,2,0,2)};
    row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,190));row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,105));row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,90));
    row.Controls.Add(new Label{Text=item.Name,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},0,0);
    var value=new Label{Text=TransportMidiR99.Describe(item),Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,ForeColor=Color.FromArgb(35,35,35)};
    row.Controls.Add(value,1,0);
    var learnButton=new Synkoz.RoundedButtonR15{Text="Apprendre",Dock=DockStyle.Fill};
    learnButton.Click+=delegate{BeginLearn(item,learnButton);};
    row.Controls.Add(learnButton,2,0);
    var clear=new Synkoz.RoundedButtonR15{Text="Effacer",Dock=DockStyle.Fill};
    clear.Click+=delegate{item.Channel=1;item.CC=-1;value.Text=TransportMidiR99.Describe(item);Commit();};
    row.Controls.Add(clear,3,0);
    list.Controls.Add(row);
   }
   refresh=()=>{int i=0;foreach(var item in settings.TransportR99){if(i>=list.Controls.Count)break;var row=list.Controls[i] as TableLayoutPanel;if(row!=null){var value=row.GetControlFromPosition(1,0) as Label;if(value!=null)value.Text=TransportMidiR99.Describe(item);}i++;}};
   var buttons=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=44,FlowDirection=FlowDirection.RightToLeft,Padding=new Padding(6)};
   var close=new Synkoz.RoundedButtonR15{Text="Fermer",Width=110,Height=30,DialogResult=DialogResult.OK};
   buttons.Controls.Add(close);
   var erase=new Synkoz.RoundedButtonR15{Text="Tout effacer",Width=110,Height=30};
   erase.Click+=delegate{foreach(var item in settings.TransportR99){item.Channel=1;item.CC=-1;}refresh();Commit();};
   buttons.Controls.Add(erase);
   status.Text="Apprendre : clique puis appuie sur le bouton du contrôleur. L'appui déclenche l'action, le relâchement est ignoré. Ces CC ne sont pas enregistrés en automatisation.";
   Controls.Add(list);Controls.Add(buttons);Controls.Add(status);
   AcceptButton=close;CancelButton=close;
  }
  void Commit(){if(commit!=null)commit();}
  void BeginLearn(TransportAssignR99 item,Button button){
   StopLearn();
   target=item;learnButtonR15=button;button.Text="Appuie…";button.ForeColor=Color.Firebrick;
   try{
    learn=new ControllerInputR60(ProjectMidiR60.Settings(model),false);
    learn.Drain(OnCc);
    timer=new Timer{Interval=30};timer.Tick+=delegate{try{if(learn!=null)learn.Drain(OnCc);}catch(Exception ex){status.Text=ex.Message;StopLearn();}};timer.Start();
    status.Text="En attente d'un CC sur le contrôleur…";
   }catch(Exception ex){Status("Entrée MIDI indisponible : "+ex.Message);StopLearn();}
  }
  void OnCc(int ch,int cc,int value,double time){if(target==null||value<64)return;var assigned=target;assigned.Channel=ch;assigned.CC=cc;StopLearn();refresh();Commit();status.Text="Assigné : "+assigned.Name+" ← canal "+ch+", CC "+cc+".";}
  internal void StopLearn(){if(learnButtonR15!=null&&!learnButtonR15.IsDisposed){learnButtonR15.Text=learnButtonR15.Tag as string??"Apprendre";learnButtonR15.ForeColor=SystemColors.ControlText;}learnButtonR15=null;target=null;if(timer!=null){timer.Stop();timer.Dispose();timer=null;}if(learn!=null){learn.Dispose();learn=null;}foreach(Control row in list.Controls)foreach(Control c in row.Controls){var b=c as Button;if(b!=null&&Synkoz.Language945.SourceR15(b)=="Appuie…"){b.Text=b.Tag as string??"Apprendre";b.ForeColor=SystemColors.ControlText;}}}
  void Status(string text){status.Text=text;}
  protected override void OnFormClosed(FormClosedEventArgs e){StopLearn();base.OnFormClosed(e);}
  internal static void Show(IWin32Window owner,Montage model,CompositionSettingsR21 settings,Action commit){using(var dialog=new TransportAssignDialogR99(model,settings,commit))Synkoz.DialogsR15.Show(dialog, owner);}
 }
}
