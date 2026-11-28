using System;using System.Linq;using System.Drawing;using System.Collections.Generic;using System.Windows.Forms;
namespace Synkoz {
 // Correspondance entre les sources d'une configuration et les pistes du projet courant.
 // Le nom de piste prime sur le numéro ; trois adaptations possibles : par nom, par numéro, librement.
 public sealed class PresetTrackR98 {public string Source,Name;public int Number;}
 internal sealed class AlignRowR98 {internal GraphNode15 Node;internal string Name;internal int Number;internal Track NameTrack,NumberTrack;}
 internal static class AlignTracksR98 {
  internal const int ModeName=0,ModeNumber=1,ModeFree=2;
  internal static Track[] Videos(Montage m){return m.Tracks.Where(t=>t.Video!=null&&!t.MontageTbo15).ToArray();}
  internal static string Label(Montage m,Track t){return t==null?"— aucune —":(Sources936.Label(t)??"Source")+" [piste "+(m.Tracks.IndexOf(t)+1)+"]";}
  internal static Track ByLabel(Montage m,string label){if(string.IsNullOrEmpty(label)||label=="— aucune —")return null;foreach(var t in Videos(m))if(Label(m,t)==label)return t;return null;}
  internal static Track Named(Montage m,string name){if(string.IsNullOrWhiteSpace(name))return null;string wanted=name.Trim();var hits=Videos(m).Where(t=>string.Equals((Sources936.Label(t)??"").Trim(),wanted,StringComparison.OrdinalIgnoreCase)).ToArray();return hits.Length==1?hits[0]:null;}
  internal static Track Numbered(Montage m,int number){if(number<1||number>m.Tracks.Count)return null;var t=m.Tracks[number-1];return t.Video!=null&&!t.MontageTbo15?t:null;}
  internal static PresetTrackR98 Saved(ConfigurationPresetR67 p,GraphNode15 n){return p.TracksR98==null?null:p.TracksR98.FirstOrDefault(x=>x.Source==n.Id);}
  internal static List<AlignRowR98> Rows(Montage m,ConfigurationPresetR67 p){
   var rows=new List<AlignRowR98>();
   foreach(var n in p.Sources){if(!string.IsNullOrEmpty(n.ImageFileR6))continue;var saved=Saved(p,n);string name=saved==null?(n.Name??""):(saved.Name??"");int number=saved==null?0:saved.Number;rows.Add(new AlignRowR98{Node=n,Name=name,Number=number,NameTrack=Named(m,name),NumberTrack=Numbered(m,number)});}
   return rows;
  }
  // Vrai si le nom, le numéro ou les deux ne désignent plus la même piste.
  internal static bool Differs(List<AlignRowR98> rows){foreach(var r in rows){if(r.NameTrack==null)return true;if(r.Number>0&&(r.NumberTrack==null||!ReferenceEquals(r.NumberTrack,r.NameTrack)))return true;}return false;}
  internal static bool HasNumbers(List<AlignRowR98> rows){return rows.Any(r=>r.Number>0);}
  internal static Dictionary<string,string> Map(List<AlignRowR98> rows,int mode){var map=new Dictionary<string,string>();foreach(var r in rows){var t=mode==ModeNumber?r.NumberTrack:r.NameTrack;map[r.Node.Id]=t==null?null:t.SourceKey15;}return map;}
  internal static Dictionary<string,string> MapFree(Montage m,List<AlignRowR98> rows,List<string> chosen){var map=new Dictionary<string,string>();for(int i=0;i<rows.Count;i++){var t=ByLabel(m,i<chosen.Count?chosen[i]:null);map[rows[i].Node.Id]=t==null?null:t.SourceKey15;}return map;}
  internal static string ControllerLabel(ControllerMapR60 x){return x.Name+" · canal "+x.InputChannel+" / CC "+x.InputCC;}
 }
 internal sealed class AlignDialogR98 : Form {
  readonly Montage model;readonly ConfigurationPresetR67 preset;readonly List<AlignRowR98> rows;readonly List<ControllerMapR60> maps;
  readonly DataGridView grid=new DataGridView{Dock=DockStyle.Fill,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};
  readonly DataGridView controllers=new DataGridView{Dock=DockStyle.Fill,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};
  readonly DataGridViewComboBoxColumn pick=new DataGridViewComboBoxColumn{Name="pick",HeaderText="Choisir"};
  readonly DataGridViewComboBoxColumn choice=new DataGridViewComboBoxColumn{Name="choice",HeaderText="Contrôleur du projet"};
  readonly Button modeButton=new Button{Text="Adaptation : par nom ▸",AutoSize=true};
  readonly Label summary=new Label{Dock=DockStyle.Top,Height=46,TextAlign=ContentAlignment.MiddleLeft,ForeColor=Color.FromArgb(40,40,40)};
  readonly Label status=new Label{Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,ForeColor=Color.Firebrick};
  int current=AlignTracksR98.ModeName;
  readonly Dictionary<string,string> picks=new Dictionary<string,string>();
  internal Dictionary<string,string> SourceMap=new Dictionary<string,string>();
  internal Dictionary<ControllerRefR67,ControllerMapR60> ControlMap=new Dictionary<ControllerRefR67,ControllerMapR60>();
  internal AlignDialogR98(Montage m,ConfigurationPresetR67 p,List<AlignRowR98> r,List<ControllerMapR60> maps0,Dictionary<ControllerRefR67,ControllerMapR60> auto){
   model=m;preset=p;rows=r;maps=maps0;
   Text="Adapter la configuration au projet";Width=1050;Height=640;StartPosition=FormStartPosition.CenterParent;MinimizeBox=false;MaximizeBox=false;ShowInTaskbar=false;
   var tabs=new TabControl{Dock=DockStyle.Fill};
   var modeRow=new FlowLayoutPanel{Dock=DockStyle.Top,Height=32,WrapContents=false};
   modeButton.Click+=delegate{Cycle();};
   modeRow.Controls.Add(modeButton);
   var hint=new Label{Text="L'adaptation par nom est proposée par défaut. Le bouton change de mode : par nom, par numéro, libre.",AutoSize=true,ForeColor=Color.FromArgb(70,70,70)};
   modeRow.Controls.Add(hint);
   var top=new Panel{Dock=DockStyle.Top,Height=82};top.Controls.Add(modeRow);top.Controls.Add(summary);modeRow.BringToFront();
   grid.Columns.Add("source","Source de la configuration");grid.Columns.Add("saved","Piste à l'enregistrement");grid.Columns.Add("proposed","Piste proposée");grid.Columns.Add("via","Correspondance");
   pick.Items.Add("— aucune —");foreach(var t in AlignTracksR98.Videos(model))pick.Items.Add(AlignTracksR98.Label(model,t));
   grid.Columns.Add(pick);
   foreach(var c in new[]{"source","saved","proposed","via"})grid.Columns[c].ReadOnly=true;
   grid.CellValueChanged+=delegate(object s,DataGridViewCellEventArgs e){if(current!=AlignTracksR98.ModeFree||e.RowIndex<0||e.ColumnIndex!=4)return;var row=grid.Rows[e.RowIndex];var item=row.Tag as AlignRowR98;if(item!=null)picks[item.Node.Id]=Convert.ToString(row.Cells[4].Value);};
   controllers.Columns.Add("source","Source / paramètre de la configuration");controllers.Columns.Add("preset","Contrôleur de la configuration");
   choice.Items.Add("Conserver l'adresse de la configuration");foreach(var x in maps)choice.Items.Add(AlignTracksR98.ControllerLabel(x));
   controllers.Columns.Add(choice);
   controllers.Columns["source"].ReadOnly=controllers.Columns["preset"].ReadOnly=true;
   for(int i=0;i<preset.Controllers.Count;i++){var c=preset.Controllers[i];ControllerMapR60 map;auto.TryGetValue(c,out map);controllers.Rows.Add((preset.Sources.FirstOrDefault(n=>n.Id==c.Source)==null?"Source":preset.Sources.First(n=>n.Id==c.Source).Name??"Source")+" / "+c.Parameter,c.Name,map==null?"Conserver l'adresse de la configuration":AlignTracksR98.ControllerLabel(map));}
   var pageTracks=new TabPage("Pistes");var pageControls=new TabPage("Contrôleurs");
   pageTracks.Controls.Add(grid);pageControls.Controls.Add(controllers);tabs.TabPages.Add(pageTracks);tabs.TabPages.Add(pageControls);
   var bottom=new TableLayoutPanel{Dock=DockStyle.Bottom,Height=72,ColumnCount=2,RowCount=2};
   bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,220));
   bottom.RowStyles.Add(new RowStyle(SizeType.Absolute,30));bottom.RowStyles.Add(new RowStyle(SizeType.Absolute,38));
   var accept=new Button{Text="Adapter et appliquer",Dock=DockStyle.Fill,DialogResult=DialogResult.None};
   var cancel=new Button{Text="Annuler",Dock=DockStyle.Fill,DialogResult=DialogResult.Cancel};
   accept.Click+=delegate{Accept();};
   var buttons=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false};buttons.Controls.Add(accept);buttons.Controls.Add(cancel);
   bottom.Controls.Add(new Panel(),0,0);bottom.Controls.Add(buttons,1,0);bottom.SetColumnSpan(status,2);
   bottom.Controls.Add(status,0,1);
   Controls.Add(tabs);Controls.Add(top);Controls.Add(bottom);
   CancelButton=cancel;
   UpdateSummary();UpdateMode();
  }
  void UpdateSummary(){
   int missing=rows.Count(r=>r.NameTrack==null);
   int moved=rows.Count(r=>r.NameTrack!=null&&r.Number>0&&(r.NumberTrack==null||!ReferenceEquals(r.NumberTrack,r.NameTrack)));
   var parts=new List<string>();
   if(missing>0)parts.Add(missing+" source(s) dont le nom ne correspond à aucune piste");
   if(moved>0)parts.Add(moved+" source(s) dont le numéro de piste a changé");
   summary.Text=parts.Count==0?"Aucune différence de nom ou de numéro détectée.":("Configuration enregistrée avec d'autres pistes : "+string.Join(" ; ",parts.ToArray())+".")+Environment.NewLine+"Choisis l'adaptation avant d'appliquer ; la correspondance par nom est proposée par défaut.";
  }
  void UpdateMode(){
   modeButton.Text=current==AlignTracksR98.ModeName?"Adaptation : par nom ▸":current==AlignTracksR98.ModeNumber?"Adaptation : par numéro ▸":"Adaptation : libre ▸";
   RefreshGrid();
  }
  void Cycle(){
   if(!AlignTracksR98.HasNumbers(rows)){current=current==AlignTracksR98.ModeFree?AlignTracksR98.ModeName:AlignTracksR98.ModeFree;UpdateMode();return;}
   current=current==AlignTracksR98.ModeName?AlignTracksR98.ModeNumber:current==AlignTracksR98.ModeNumber?AlignTracksR98.ModeFree:AlignTracksR98.ModeName;
   UpdateMode();
  }
  void RefreshGrid(){
   grid.Rows.Clear();
   foreach(var r in rows){
    int at=grid.Rows.Add();var row=grid.Rows[at];row.Tag=r;
    row.Cells[0].Value=r.Node.Name??"Source";
    row.Cells[1].Value=r.Number>0?((string.IsNullOrWhiteSpace(r.Name)?"Piste":r.Name)+" · piste "+r.Number):(string.IsNullOrWhiteSpace(r.Name)?"— inconnue —":r.Name);
    var proposed=current==AlignTracksR98.ModeNumber?r.NumberTrack:r.NameTrack;
    row.Cells[2].Value=AlignTracksR98.Label(model,proposed);
    row.Cells[3].Value=proposed==null?"aucune":current==AlignTracksR98.ModeNumber?"numéro":"nom";
    var preferred=r.NameTrack??r.NumberTrack;
    string stored;row.Cells[4].Value=picks.TryGetValue(r.Node.Id,out stored)?stored:(preferred==null?"— aucune —":AlignTracksR98.Label(model,preferred));
   }
   grid.Columns["pick"].Visible=current==AlignTracksR98.ModeFree;
   grid.Columns["proposed"].Visible=current!=AlignTracksR98.ModeFree;
   grid.Columns["via"].Visible=current!=AlignTracksR98.ModeFree;
   grid.Columns["pick"].ReadOnly=current!=AlignTracksR98.ModeFree;
   status.ForeColor=Color.Firebrick;
   if(current==AlignTracksR98.ModeFree)status.Text="Mode libre : choisis une piste pour chaque source dans la colonne Choisir.";
   else{
    int missing=rows.Count(r=>{var t=current==AlignTracksR98.ModeNumber?r.NumberTrack:r.NameTrack;return t==null;});
    status.Text=missing==0?"Toutes les sources ont une piste.":missing+" source(s) sans piste : elles seront ajoutées sans track après l'adaptation.";
    if(missing==0)status.ForeColor=Color.ForestGreen;
   }
  }
  void Accept(){
   grid.EndEdit();controllers.EndEdit();
   if(current==AlignTracksR98.ModeFree){var chosen=new List<string>();foreach(DataGridViewRow row in grid.Rows)chosen.Add(Convert.ToString(row.Cells[4].Value));SourceMap=AlignTracksR98.MapFree(model,rows,chosen);}
   else SourceMap=AlignTracksR98.Map(rows,current);
   foreach(var n in preset.Sources)if(!string.IsNullOrEmpty(n.ImageFileR6))SourceMap[n.Id]="";
   ControlMap=new Dictionary<ControllerRefR67,ControllerMapR60>();
   for(int i=0;i<preset.Controllers.Count&&i<controllers.Rows.Count;i++){string selected=Convert.ToString(controllers.Rows[i].Cells[2].Value);ControlMap[preset.Controllers[i]]=maps.FirstOrDefault(x=>AlignTracksR98.ControllerLabel(x)==selected);}
   DialogResult=DialogResult.OK;Close();
  }
 }
}
