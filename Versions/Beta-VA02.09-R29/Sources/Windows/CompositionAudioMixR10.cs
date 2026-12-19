using System;
using System.Drawing;
using System.Windows.Forms;

namespace Synkoz {
 internal sealed class CompositionAudioMixR10:UserControl {
  readonly Montage owner,local;readonly Action changed;
  readonly DataGridView grid=new DataGridView{Dock=DockStyle.Fill,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,RowHeadersVisible=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,EditMode=DataGridViewEditMode.EditOnEnter,BackgroundColor=Color.FromArgb(26,30,39),GridColor=Color.FromArgb(70,78,92),BorderStyle=BorderStyle.None};
  readonly Panel host=new Panel{Dock=DockStyle.Fill,BackColor=Color.FromArgb(19,22,29)};
  readonly SplitContainer split=new SplitContainer{Dock=DockStyle.Fill,Orientation=Orientation.Vertical,SplitterWidth=5,BackColor=Color.FromArgb(70,78,92)};
  readonly Label status=new Label{Dock=DockStyle.Bottom,Height=28,AutoEllipsis=true};AudioFormR2 editor;int selected=-1,preferredWidth=240;bool building,opening,applyingSplit,splitReady;
  internal CompositionAudioMixR10(Montage model,Action changed){
   local=model;owner=PreviewAudioContextR23.Owner(model);this.changed=changed;Dock=DockStyle.Fill;preferredWidth=Preferences936.Load().AudioMixListWidthR11;
   var header=new Label{Dock=DockStyle.Top,Height=42,AutoEllipsis=true,Padding=new Padding(8,6,8,0),Text="Mixage audio — les pistes actives alimentent tous les previews et tous les rendus. ON/OFF coupe la piste partout. Fais glisser le séparateur pour réduire la liste."};
   split.Panel1.Controls.Add(grid);split.Panel2.Controls.Add(host);Controls.Add(split);Controls.Add(header);Controls.Add(status);
   split.HandleCreated+=delegate{ApplySplitR11();};split.SizeChanged+=delegate{ApplySplitR11();};split.Layout+=delegate{ApplySplitR11();};split.SplitterMoved+=delegate{if(!applyingSplit)SaveSplitR11();};
   grid.Columns.Add(new DataGridViewCheckBoxColumn{Name="On",HeaderText="ON",Width=30,MinimumWidth=28,FillWeight=1});
   var name=grid.Columns.Add("Track","Piste audio");grid.Columns[name].ReadOnly=true;grid.Columns[name].AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;grid.RowTemplate.Height=26;
   grid.CurrentCellDirtyStateChanged+=delegate{if(grid.IsCurrentCellDirty)grid.CommitEdit(DataGridViewDataErrorContexts.Commit);};
   grid.CellValueChanged+=delegate(object sender,DataGridViewCellEventArgs e){if(building||e.RowIndex<0||e.ColumnIndex!=0)return;var row=grid.Rows[e.RowIndex];int index=Convert.ToInt32(row.Tag);owner.Tracks[index].AudioMixOffR10=!Convert.ToBoolean(row.Cells[0].Value);owner.Save();SyncR10();status.Text=owner.Tracks[index].AudioMixOffR10?"Piste coupée pour le mixage et tous les rendus.":"Piste incluse dans le mixage et tous les rendus.";if(changed!=null)changed();};
   grid.SelectionChanged+=delegate{if(building||grid.CurrentRow==null||grid.CurrentCell==null||grid.CurrentCell.ColumnIndex==0)return;SelectTrackR10(Convert.ToInt32(grid.CurrentRow.Tag));};
   grid.CellClick+=delegate(object sender,DataGridViewCellEventArgs e){if(building||e.RowIndex<0||e.ColumnIndex==0)return;SelectTrackR10(Convert.ToInt32(grid.Rows[e.RowIndex].Tag));};
   RefreshTracksR10();
  }
  internal AudioFormR2 EditorR10{get{return editor;}}
  internal int ListWidthR11{get{return split.SplitterDistance;}}
  void ApplySplitR11(){
   if(applyingSplit||!split.IsHandleCreated||split.Width<=0)return;applyingSplit=true;
   try{int width=split.Width;if(width<320){split.Panel1MinSize=split.Panel2MinSize=25;return;}split.Panel1MinSize=72;split.Panel2MinSize=220;int desired=Math.Max(72,Math.Min(width-220,preferredWidth));if(split.SplitterDistance!=desired)split.SplitterDistance=desired;splitReady=true;}
   finally{applyingSplit=false;}
  }
  void SaveSplitR11(){
   if(!splitReady||!split.IsHandleCreated||split.Width<320)return;
   preferredWidth=split.SplitterDistance;var prefs=Preferences936.Load();prefs.AudioMixListWidthR11=preferredWidth;prefs.Save();
  }
  internal void RefreshTracksR10(){
   string keep=selected>=0&&selected<owner.Tracks.Count?owner.Tracks[selected].SourceKey15:null;
   building=true;grid.Rows.Clear();selected=-1;
   for(int i=0;i<owner.Tracks.Count;i++){var track=owner.Tracks[i];if(!Engine.HasAudio(track))continue;int row=grid.Rows.Add(!track.AudioMixOffR10,(i+1)+" — "+Sources936.Label(track));grid.Rows[row].Tag=i;if(keep!=null&&track.SourceKey15==keep)selected=i;}
   building=false;
   if(grid.Rows.Count==0){status.Text="Aucune piste audio dans ce montage.";CloseEditorR10();return;}
   int wanted=-1;foreach(DataGridViewRow row in grid.Rows)if(selected>=0&&Convert.ToInt32(row.Tag)==selected){wanted=row.Index;break;}
   if(wanted<0){wanted=0;selected=Convert.ToInt32(grid.Rows[0].Tag);}
   grid.CurrentCell=grid.Rows[wanted].Cells[1];grid.Rows[wanted].Selected=true;Open(selected);
  }
  internal void SelectTrackR10(int index){
   if(building||opening||index<0||index>=owner.Tracks.Count)return;opening=true;
   try{foreach(DataGridViewRow row in grid.Rows)if(Convert.ToInt32(row.Tag)==index){grid.CurrentCell=row.Cells[1];row.Selected=true;break;}Open(index);}
   finally{opening=false;}
  }
  void Open(int index){
   if(index<0||index>=owner.Tracks.Count||!Engine.HasAudio(owner.Tracks[index]))return;
   if(editor!=null&&!editor.IsDisposed&&selected==index)return;
   CloseEditorR10();selected=index;
   var form=new AudioFormR2(owner,index){TopLevel=false,FormBorderStyle=FormBorderStyle.None,Dock=DockStyle.Fill,MinimumSize=Size.Empty,MaximumSize=Size.Empty};
   form.EmbedR10();form.ChangedR10=delegate{SyncR10();if(changed!=null)changed();};form.FormClosed+=delegate{if(object.ReferenceEquals(editor,form))editor=null;};
   editor=form;host.Controls.Add(form);form.Show();status.Text="Audio FX — "+Sources936.Label(owner.Tracks[index]);
  }
  void CloseEditorR10(){
   var form=editor;editor=null;if(form==null)return;if(!form.IsDisposed)form.Close();if(!form.IsDisposed)form.Dispose();
  }
  void SyncR10(){AudioMixR10.CopyAudioSettings(owner,local);}
  internal void LeaveR10(){SaveSplitR11();CloseEditorR10();}
  protected override void Dispose(bool disposing){if(disposing){SaveSplitR11();CloseEditorR10();}base.Dispose(disposing);}
 }
}
