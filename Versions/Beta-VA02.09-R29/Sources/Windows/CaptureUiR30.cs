using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Synkoz {
 public sealed partial class Track { public bool? DeletePhoneR30; }
 public sealed class RoundGroupR30:FlowLayoutPanel {
  public RoundGroupR30(){AutoSize=true;WrapContents=false;Padding=new Padding(5);Margin=new Padding(3);DoubleBuffered=true;}
  protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);if(Width<12||Height<12)return;using(var p=new GraphicsPath())using(var pen=new Pen(Color.FromArgb(115,125,140))){int w=Width-2,h=Height-2;p.AddArc(1,1,10,10,180,90);p.AddArc(w-10,1,10,10,270,90);p.AddArc(w-10,h-10,10,10,0,90);p.AddArc(1,h-10,10,10,90,90);p.CloseFigure();e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;e.Graphics.DrawPath(pen,p);}}
 }
 internal static class CaptureIconsR30 {
  internal static Bitmap Make(string kind){var b=new Bitmap(kind=="midi"?46:26,26);using(var g=Graphics.FromImage(b))using(var p=new Pen(Color.WhiteSmoke,2)){g.SmoothingMode=SmoothingMode.AntiAlias;if(kind=="record")g.FillEllipse(Brushes.Red,4,4,18,18);else if(kind=="stop")g.FillRectangle(Brushes.WhiteSmoke,5,5,16,16);else if(kind=="pause"){g.FillRectangle(Brushes.WhiteSmoke,5,4,5,18);g.FillRectangle(Brushes.WhiteSmoke,16,4,5,18);}else if(kind=="play")g.FillPolygon(Brushes.WhiteSmoke,new[]{new Point(6,3),new Point(23,13),new Point(6,23)});else {int x=kind=="midi"?25:0;if(kind=="midi"){g.DrawEllipse(p,1,3,21,21);for(int i=0;i<5;i++){double a=(i*35+20)*Math.PI/180;g.FillEllipse(Brushes.WhiteSmoke,10+(float)Math.Cos(a)*7,11+(float)Math.Sin(a)*7,3,3);}}g.DrawArc(p,x+3,5,17,17,45,285);g.DrawLines(p,new[]{new Point(x+15,2),new Point(x+21,6),new Point(x+15,9)});}}return b;}
 }
 public sealed partial class CapturePanel {
  internal ToolStripItem[] CaptureMenusR30;
  FlowLayoutPanel trackToolsR30,midiRowR30;RoundGroupR30 transportR30;TransferFormR30 transferR30;
  readonly List<Control> midiControlsR30=new List<Control>();
  readonly Dictionary<Track,CheckBox> phoneBoxesR30=new Dictionary<Track,CheckBox>();
  public Action SelectMontageR30,SelectCaptureR30;
  ToolStripMenuItem configFileR30,settingsMenuR30;
  internal bool TransferOpenR30 {get{return transferR30!=null&&!transferR30.IsDisposed;}}
  internal bool CaptureEditableR30 {get{return !Busy&&!preparingTeeR51&&!paused&&!DirectOpen939&&!TransferOpenR30;}}
  void IconR30(Button b,string kind,string title){b.Text="";b.AutoSize=false;b.Size=new Size(kind=="midi"?58:42,34);b.AccessibleName=title;Synkoz.Language945.TipR15(tips,b,title);if(b.Image!=null)b.Image.Dispose();b.Image=CaptureIconsR30.Make(kind);}
  void InitUiR30(){
   var old=bar.Controls.Cast<Control>().ToArray();
   Func<string,Button> button=text=>old.OfType<Button>().Single(b=>Synkoz.Language945.SourceR15(b)==text);
   var append=button("Ajouter config");var profile=button("Profil de latence");var delays=button("Latences de prise");
   var refresh=button("Rafraîchir MIDI");var connectMidi=button("Connecter MIDI");
   int first=Array.IndexOf(old,midiMode941),last=Array.IndexOf(old,marker941);
   midiControlsR30.AddRange(old.Skip(first).Take(last-first+1));midiControlsR30.Add(refresh);midiControlsR30.Add(connectMidi);
   bar.SuspendLayout();bar.Controls.Clear();bar.FlowDirection=FlowDirection.TopDown;bar.WrapContents=false;bar.Padding=new Padding(4);
   var transportLine=new FlowLayoutPanel{AutoSize=true,WrapContents=false,Margin=Padding.Empty};
   transportR30=new RoundGroupR30();transportR30.Controls.AddRange(new Control[]{directButton940,record,pause,stop});
   directButton940.Text="Stream";directButton940.Width=85;directButton940.Height=34;
   IconR30(record,"record","Enregistrer");IconR30(pause,"pause","Pause / reprendre");IconR30(stop,"stop","Arrêter");IconR30(scan,"refresh","Actualiser sources");IconR30(refresh,"midi","Rafraîchir MIDI");
   startTee.Text="MIDI Start";startTee.Appearance=Appearance.Button;startTee.AutoSize=false;startTee.Size=new Size(100,34);startTee.TextAlign=ContentAlignment.MiddleCenter;
   Synkoz.Language945.TipR15(tips,startTee,"Activer le départ avec Enregistrer : commande Teensy ou MIDI Start sur la sortie connectée.");
   transportLine.Controls.AddRange(new Control[]{transportR30,mode,startTee});bar.Controls.Add(transportLine);
   midiRowR30=new FlowLayoutPanel{AutoSize=true,WrapContents=true,Margin=Padding.Empty};
   midiRowR30.Controls.AddRange(midiControlsR30.Where(c=>c!=marker941).ToArray());midiRowR30.Controls.Add(marker941);bar.Controls.Add(midiRowR30);
   trackToolsR30=new FlowLayoutPanel{Dock=DockStyle.Top,Height=48,WrapContents=false,Padding=new Padding(5,0,0,0)};
   trackToolsR30.Controls.AddRange(new Control[]{add,scan,microOnTakeA01});Controls.Add(trackToolsR30);trackToolsR30.SendToBack();bar.SendToBack();
   configFileR30=new ToolStripMenuItem("Fichier");
   Action<ToolStripMenuItem,string,Action> item=(parent,text,action)=>{var it=new ToolStripMenuItem(text);it.Click+=delegate{if(!CaptureEditableR30)return;try{action();}catch(Exception ex){ErrorR8.Show(this,ex.Message);}};parent.DropDownItems.Add(it);};
   item(configFileR30,"Nouvelle config",async()=>await NewConfigR1());item(configFileR30,"Organisation des prises…",OpenOrganisationR55);item(configFileR30,"Nouvelle piste",()=>{tracks.Add(new Track());Render();});item(configFileR30,"Sauver config",SaveConfig);item(configFileR30,"Charger config",async()=>await LoadConfig());item(configFileR30,"Rajouter une config",async()=>await LoadConfig(true));
   settingsMenuR30=new ToolStripMenuItem("Éditer");item(settingsMenuR30,"Paramètres…",()=>{using(var f=new GeneralSettingsR2(this))Synkoz.DialogsR15.Show(f, FindForm());});
   settingsMenuR30.DropDownItems.Add(new ToolStripMenuItem("Mode test de synchro…"){Enabled=false,ToolTipText="En attente."});
   CaptureMenusR30=new ToolStripItem[]{configFileR30,settingsMenuR30};var montageFileR55=MontageView.menuA01.Items.OfType<ToolStripMenuItem>().FirstOrDefault(x=>x.Text.Replace("&","")=="Fichier");if(montageFileR55!=null)montageFileR55.DropDownItems.Add("Organisation des prises…",null,(s,e)=>OpenOrganisationR55());
   profileActionR30=()=>profile.PerformClick();delaysActionR30=()=>delays.PerformClick();
   test935.Checked=false;test935.Enabled=false;
   Resize+=delegate{midiRowR30.MaximumSize=new Size(Math.Max(400,ClientSize.Width-18),0);};
   bar.ResumeLayout(true);InitLineR31();LockR30();
   Disposed+=delegate{foreach(var c in old)if(c.Parent==null&&!c.IsDisposed)c.Dispose();foreach(var it in CaptureMenusR30)it.Dispose();if(transferR30!=null)transferR30.Dispose();};
  }
  Action profileActionR30,delaysActionR30;
  public Action AddSettingsR30(TabControl tabs){
   var page=new TabPage("Prise");var flow=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(12),AutoScroll=true};page.Controls.Add(flow);tabs.TabPages.Add(page);
   var disposition=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=220};disposition.Items.AddRange(new object[]{"Pistes en lignes","Pistes en colonnes","Pistes en mosaïque"});disposition.SelectedIndex=layoutR51;flow.Controls.Add(new Label{Text="Disposition des pistes",AutoSize=true});flow.Controls.Add(disposition);
   var extraR55=CaptureOptionsR55(flow);
   var useDefault=new CheckBox{Text="Utiliser ce dossier comme dossier par défaut",AutoSize=true,Checked=defaultFolder936.Checked};flow.Controls.Add(useDefault);
   flow.Controls.Add(new Label{Text="Le chemin se règle dans Dossiers par défaut > Prises.",AutoSize=true});
   foreach(var label in new[]{"Profil de latence","Latences de prise"}){var title=label;var b=new Synkoz.RoundedButtonR15{Text=title,Width=200,Height=34};b.Click+=delegate{if(title=="Profil de latence")profileActionR30();else delaysActionR30();};flow.Controls.Add(b);}
   flow.Controls.Add(new Label{Text="Préparation des médias",AutoSize=true,Margin=new Padding(3,15,3,3)});
   var count=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=220};count.Items.AddRange(new object[]{"1 vérification locale","2 vérifications locales"});count.SelectedIndex=prepareParallelR6-1;flow.Controls.Add(count);
   flow.Controls.Add(new Label{Text="Vérifications des captures locales : une ou deux à la fois.\nUn seul transfert Android à la fois.\nLes calculs Raspberry écran attendent les transferts et restent toujours successifs.",AutoSize=true,MaximumSize=new Size(650,0)});
   return ()=>{layoutR51=disposition.SelectedIndex;extraR55();Render();prepareParallelR6=count.SelectedIndex+1;defaultFolder936.Checked=useDefault.Checked;var p=Preferences936.Load();p.CaptureLayoutR51=layoutR51;p.PrepareParallelR30=prepareParallelR6;p.UseDefaultFolderR30=useDefault.Checked;p.Save();};
  }
  internal string TakeFolderR30 {get{return takeFolder936;}set{takeFolder936=value;takeLabel936.Text=value;}}
  internal void ApplyFolderR30(string path){var p=Preferences936.Load();if(defaultFolder936.Checked){p.DefaultTakeFolder=path;p.Save();}prefs936.DefaultTakeFolder=p.DefaultTakeFolder;prefs936.LastConfigFolder=p.LastConfigFolder;TakeFolderR30=path;}
  void LockR30(){if(transportR30==null)return;bool edit=CaptureEditableR30;test935.Enabled=false;startTee.Enabled=edit;configFileR30.Enabled=settingsMenuR30.Enabled=edit;foreach(var c in midiControlsR30)c.Enabled=edit;marker941.Enabled=edit&&midiMode941.SelectedIndex==1;foreach(var box in phoneBoxesR30.Values)box.Enabled=edit;directButton940.Text=DirectOpen939?"Stop Stream":"Stream";pause.Text="";pause.AccessibleName=paused?"Reprendre":"Pause";string kind=paused?"play":"pause";if((string)pause.Tag!=kind){pause.Tag=kind;IconR30(pause,kind,pause.AccessibleName);}if(TransferOpenR30){record.Enabled=add.Enabled=scan.Enabled=mode.Enabled=directButton940.Enabled=false;}else directButton940.Enabled=edit||DirectOpen939;}
  void PhoneRowR30(TableLayoutPanel row,Track t){if(!Engine.IsPhone(t))return;var box=new CheckBox{Text="Supprimer après transfert vérifié",AutoSize=true,Checked=t.DeletePhoneR30??prefs936.DeletePhoneR8,Margin=new Padding(8,1,0,0)};box.CheckedChanged+=delegate{t.DeletePhoneR30=box.Checked;};phoneBoxesR30[t]=box;row.Controls.Add(box,2,1);row.SetColumnSpan(box,3);}
  void ShowTransferR30(){if(shutting||latencyTakingA01||project==null)return;if(TransferOpenR30){transferR30.Activate();return;}transferR30=new TransferFormR30(this,active,project.Folder);Enabled=false;transferR30.FormClosed+=delegate{transferR30=null;Enabled=true;if(SelectCaptureR30!=null&&!transferToMontageR30)SelectCaptureR30();Lock();};transferToMontageR30=false;transferR30.Show(FindForm());}
  bool transferToMontageR30;
  internal void CancelTransferR30(){abandon939=true;foreach(var c in active){c.AbandonR6=true;c.CancelR6.Cancel();}status.Text="Abandon demandé ; attente de fin des opérations.";}
  internal async Task DeleteTransferR30(){await DeleteLastR8();}
  internal string LastTakeR30 {get{return lastTakeR8;}}
  internal string RenameTransferR30(string name){if(Busy||paused)throw new InvalidOperationException("Attendre la fin de la prise et des transferts.");string old=lastTakeR8;if(string.IsNullOrEmpty(old))throw new InvalidOperationException("Aucune prise terminée.");if(MontageView.Current!=null&&string.Equals(Path.GetFullPath(MontageView.Current.Folder),Path.GetFullPath(old),StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Ferme ce montage avant de renommer son dossier.");string target=TakeFolderNamesR30.Rename(old,name);if(project!=null&&project.Folder==old)project.Folder=target;folder=TakeFolderNamesR30.Rebase(folder,old,target);foreach(var c in active)c.File=TakeFolderNamesR30.Rebase(c.File,old,target);lastTakeR8=target;RememberTakeR8();MontageView.UpdateCompletedR30(old,target);return target;}
  internal void SendTransferR30(){if(Busy||paused||string.IsNullOrEmpty(lastTakeR8))return;MontageView.ShowMontage(Montage.Load(lastTakeR8));MontageView.UpdateCompletedR30(lastTakeR8,null);transferToMontageR30=true;transferR30.Close();if(SelectMontageR30!=null)SelectMontageR30();}
 }
 internal static class TakeFolderNamesR30 {
  internal static string Rebase(string path,string old,string next){if(string.IsNullOrEmpty(path))return path;return path.StartsWith(old+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)?next+path.Substring(old.Length):path;}
  internal static string Rename(string folder,string name){name=(name??"").Trim();if(name.Length==0||name=="."||name==".."||name.EndsWith(".")||name.IndexOfAny(Path.GetInvalidFileNameChars())>=0||name.Length>120)throw new IOException("Nom de dossier invalide.");string stem=name.Split('.')[0].ToUpperInvariant();if(new[]{"CON","PRN","AUX","NUL","COM1","COM2","COM3","COM4","COM5","COM6","COM7","COM8","COM9","LPT1","LPT2","LPT3","LPT4","LPT5","LPT6","LPT7","LPT8","LPT9"}.Contains(stem))throw new IOException("Ce nom est réservé par Windows.");string old=Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar);string target=Path.Combine(Path.GetDirectoryName(old),name);if(string.Equals(old,target,StringComparison.OrdinalIgnoreCase)){if(old!=target)throw new IOException("Choisis un nom différent, pas seulement une autre casse.");return old;}if(Directory.Exists(target)||File.Exists(target))throw new IOException("Ce nom existe déjà dans le dossier des prises.");Directory.Move(old,target);return target;}
 }
 public sealed partial class MontagePanel {internal void UpdateCompletedR30(string old,string next){if(completedTakeR19!=null&&string.Equals(completedTakeR19.Tag as string,old,StringComparison.OrdinalIgnoreCase)){completedTakeR19.Tag=next;completedTakeR19.Visible=next!=null;}}}
 internal sealed class TransferFormR30:Form {
  readonly CapturePanel owner;readonly List<Capture> captures;readonly Timer refresh=new Timer{Interval=200};readonly FlowLayoutPanel list=new FlowLayoutPanel();readonly TextBox name=new TextBox();readonly Label state=new Label(),error=new Label();readonly Button cancel=new Synkoz.RoundedButtonR15(),validate=new Synkoz.RoundedButtonR15(),delete=new Synkoz.RoundedButtonR15(),montage=new Synkoz.RoundedButtonR15(),openFolderR1=new Synkoz.RoundedButtonR15(),close=new Synkoz.RoundedButtonR15();readonly List<Tuple<Capture,Label,ProgressBar>> progress=new List<Tuple<Capture,Label,ProgressBar>>();bool complete,successful;
  internal TransferFormR30(CapturePanel panel,IEnumerable<Capture> sources,string folder){owner=panel;captures=sources.ToList();Text="Transfert de la prise";ClientSize=new Size(740,510);MinimumSize=new Size(640,440);StartPosition=FormStartPosition.CenterParent;BackColor=Color.FromArgb(22,25,33);ForeColor=Color.WhiteSmoke;Font=new Font("Segoe UI",10);MaximizeBox=false;
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(14),ColumnCount=1,RowCount=6};layout.RowStyles.Add(new RowStyle(SizeType.Absolute,44));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,40));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,66));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,50));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,42));Controls.Add(layout);
   state.Text="Transferts et préparation en cours…";state.Dock=DockStyle.Fill;layout.Controls.Add(state,0,0);list.Dock=DockStyle.Fill;list.FlowDirection=FlowDirection.TopDown;list.WrapContents=false;list.AutoScroll=true;layout.Controls.Add(list,0,1);
   foreach(var c in captures){var row=new FlowLayoutPanel{Width=660,Height=62,FlowDirection=FlowDirection.TopDown,WrapContents=false};var label=new Label{Width=640,Height=25};var bar=new ProgressBar{Width=635,Height=18};row.Controls.Add(label);row.Controls.Add(bar);list.Controls.Add(row);progress.Add(Tuple.Create(c,label,bar));}
   cancel.Text="Abandonner le transfert";cancel.Width=205;cancel.Height=32;cancel.Click+=delegate{owner.CancelTransferR30();cancel.Enabled=false;state.Text="Abandon demandé ; fin des opérations en cours…";};layout.Controls.Add(cancel,0,2);
   var rename=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=2};rename.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));rename.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,95));rename.Controls.Add(new Label{Text="Nom du dossier de la prise",AutoSize=true},0,0);name.Text=Path.GetFileName(folder);name.Dock=DockStyle.Fill;rename.Controls.Add(name,0,1);validate.Text="Valider";validate.Dock=DockStyle.Fill;rename.Controls.Add(validate,1,1);layout.Controls.Add(rename,0,3);validate.Click+=delegate{try{string target=owner.RenameTransferR30(name.Text);name.Text=Path.GetFileName(target);error.Text="Dossier renommé.";}catch(Exception ex){error.Text=ex.Message;ErrorR8.Show(this,ex.Message,"Transfert de la prise");}};
   error.Dock=DockStyle.Fill;error.ForeColor=Color.Orange;layout.Controls.Add(error,0,4);var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false};layout.Controls.Add(actions,0,5);delete.Text="Supprimer la dernière prise";delete.Width=180;montage.Text="Envoyer au montage";montage.Width=160;openFolderR1.Text="Ouvrir le dossier";openFolderR1.Width=150;close.Text="Fermer";close.Width=70;foreach(var b in new[]{delete,montage,openFolderR1,close}){b.Height=32;actions.Controls.Add(b);}openFolderR1.Click+=delegate{try{TakeFolderR1.Open(owner.LastTakeR30);}catch(Exception ex){LogR9.Write("Ouvrir dossier prise : "+ex);error.Text=ex.Message;}};delete.Click+=async delegate{delete.Enabled=montage.Enabled=validate.Enabled=openFolderR1.Enabled=false;await owner.DeleteTransferR30();if(owner.LastTakeR30==null){state.Text="Prise supprimée.";name.Enabled=false;}else EnableCompleted();};montage.Click+=delegate{try{owner.SendTransferR30();}catch(Exception ex){error.Text=ex.Message;ErrorR8.Show(this,ex.Message,"Transfert de la prise");}};close.Click+=delegate{Close();};FormClosing+=delegate(object sender,FormClosingEventArgs e){if(!complete&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;error.Text="Attends la fin ou utilise Abandonner le transfert.";}};
   name.Enabled=validate.Enabled=delete.Enabled=montage.Enabled=openFolderR1.Enabled=close.Enabled=false;refresh.Tick+=delegate{RefreshProgress();};refresh.Start();Resize+=delegate{foreach(var p in progress){p.Item2.Parent.Width=Math.Max(300,list.ClientSize.Width-24);p.Item2.Width=p.Item2.Parent.Width-6;p.Item3.Width=p.Item2.Width;}};FormClosed+=delegate{refresh.Dispose();};RefreshProgress();
  }
  void RefreshProgress(){foreach(var p in progress){var c=p.Item1;p.Item2.Text=Sources936.Label(c.Track)+" — "+(c.PrepareStageR4??"En attente")+(c.PreparePercentR4>=0?" · "+c.PreparePercentR4+" %":"");p.Item3.Style=!complete&&c.PreparePercentR4<0?ProgressBarStyle.Marquee:ProgressBarStyle.Continuous;p.Item3.Value=Math.Max(0,Math.Min(100,c.PreparePercentR4));}}
  void EnableCompleted(){bool exists=owner.LastTakeR30!=null&&Directory.Exists(owner.LastTakeR30);name.Enabled=validate.Enabled=delete.Enabled=exists;montage.Enabled=exists&&successful;openFolderR1.Enabled=exists;close.Enabled=true;}
  internal void Complete(bool success){complete=true;successful=success;error.Text="";cancel.Enabled=false;state.Text=success?"Transferts et conversions terminés":"Préparation interrompue ou incomplète — vérifier les messages";if(owner.LastTakeR30!=null)name.Text=Path.GetFileName(owner.LastTakeR30);EnableCompleted();if(!success)montage.Enabled=false;RefreshProgress();}
 }
}
