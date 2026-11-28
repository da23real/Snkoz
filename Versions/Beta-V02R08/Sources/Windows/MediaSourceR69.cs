using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
namespace Synkoz {
 internal static class MediaEditR69 {
  internal static void Validate(Montage m,MediaBlock old,MediaBlock next){
   if(!m.Blocks.Contains(old)||old.Track<0||old.Track>=m.Tracks.Count||m.Tracks[old.Track].MontageTbo15)throw new Exception("Choisis un bloc de média source.");
   if(double.IsNaN(next.Start)||double.IsInfinity(next.Start)||next.Start<0||double.IsNaN(next.Duration)||double.IsInfinity(next.Duration)||next.Duration<=0)throw new Exception("Position positive ou nulle et durée positive requises.");
   if(m.Blocks.Any(x=>x!=old&&x.Track==old.Track&&x.Start<next.Start+next.Duration-1e-7&&x.Start+x.Duration>next.Start+1e-7))throw new Exception("Ce placement chevauche un autre bloc de la piste. Modifie la position ou la durée.");
  }
  internal static void Commit(Montage m,MediaBlock old,MediaBlock next){
   Validate(m,old,next);
   // Keep block identity, track identity and other sources; no original file is overwritten.
   next.IdR21=old.IdR21;next.Track=old.Track;
   if(next.Start!=old.Start)next.EventOffset941=old.EventOffset941-(next.Start-old.Start);
   old.File=next.File;old.Start=next.Start;old.Duration=next.Duration;old.MediaOffset939=next.MediaOffset939;old.EventOffset941=next.EventOffset941;
   old.X942=next.X942;old.Y942=next.Y942;old.Size942=next.Size942;old.HeightR4=next.HeightR4;old.KeepProportionsR4=next.KeepProportionsR4;
   old.Audio=next.Audio;old.Video=next.Video;old.Imported942=next.Imported942;old.Sprite942=next.Sprite942;old.Fps942=next.Fps942;
   old.RawFile=next.RawFile;old.RawVideoZero=next.RawVideoZero;old.RawAudioZero=next.RawAudioZero;old.RawDuration=next.RawDuration;old.Issue=next.Issue;old.PhonePendingR8=next.PhonePendingR8;old.TransparentR7=next.TransparentR7;
   if(next.Audio&&m.Tracks[next.Track].Audio==null)m.Tracks[next.Track].Audio=new Device{Name="Audio du média"};
   m.Duration=m.Blocks.Select(x=>x.Start+x.Duration).DefaultIfEmpty(0).Max();
  }
 }
 public sealed class MediaPlacement942:Form {
  readonly Montage model;readonly MediaBlock original;
  readonly FlowLayoutPanel fields=new FlowLayoutPanel{Dock=DockStyle.Right,Width=365,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(8)};
  readonly PlacementSurfaceR19 canvas=new PlacementSurfaceR19{Dock=DockStyle.Fill,FrameSnapR22=true,AllowRotationR68=false};
  readonly PlacementR4 placement;
  readonly NumericUpDown start,offset;readonly Control musicalPosition;
  readonly Label filename=new Label{AutoSize=true,MaximumSize=new Size(340,0)},state=new Label{AutoSize=true,MaximumSize=new Size(340,0)};
  readonly CheckBox full=new CheckBox{Text="Durée complète — jusqu’à la fin du média",AutoSize=true},audio=new CheckBox{Text="Audio vidéo",AutoSize=true},sprite=new CheckBox{Text="PNG animé 4 × 2",AutoSize=true};
  readonly NumericUpDown fps;readonly Label durationLabel=new Label{Text="Durée définie",AutoSize=true};
  Control duration;Bitmap first,background;string path;bool movie,hasAudio,loading;double total,requested;
  public double StartR68{get{return (double)start.Value;}}public double OffsetR68{get{return movie?(double)offset.Value:0;}}
  double RequestedR68{get{return MusicalTimeR11.Seconds(model,MusicalTimeR11.Beats(model,requested,original.Start),StartR68);}}
  public double Duration942{get{return movie?MediaDurationR68.Clamp(total,OffsetR68,full.Checked?(double?)null:RequestedR68):RequestedR68;}}
  public double X942{get{return placement.X;}}public double Y942{get{return placement.Y;}}public double Size942{get{return placement.Width;}}public double HeightR4{get{return placement.Height;}}public bool KeepR4{get{return placement.Keep;}}
  public bool Audio942{get{return audio.Checked&&hasAudio;}}public bool Sprite942{get{return sprite.Checked;}}public double Fps942{get{return (double)fps.Value;}}
  public MediaPlacement942(Montage m,MediaBlock b):this(m,b,false){}
  public MediaPlacement942(Montage m,MediaBlock b,bool allowReplace){
   model=m;original=b;Text="Média source — fichier, position et durée";ClientSize=new Size(1050,650);StartPosition=FormStartPosition.CenterParent;AutoScaleMode=AutoScaleMode.None;
   Controls.Add(canvas);Controls.Add(fields);placement=new PlacementR4{X=b.X942,Y=b.Y942,Width=b.Size942,Height=b.HeightR4,Keep=b.KeepProportionsR4};canvas.Placement=placement;
   background=new Bitmap(640,360);using(var g=Graphics.FromImage(background))g.Clear(Color.FromArgb(35,35,40));canvas.Background=background;
   fields.Controls.Add(filename);
   if(allowReplace){var choose=new Button{Text="Changer le fichier vidéo / image…",AutoSize=true};choose.Click+=delegate{using(var d=new OpenFileDialog{AutoUpgradeEnabled=true,Filter="Vidéo / image|*.mp4;*.mov;*.png;*.gif;*.jpg;*.jpeg;*.bmp",InitialDirectory=FoldersR2.Get("video")})if(d.ShowDialog(this)==DialogResult.OK){try{LoadMediaR69(d.FileName,true);FoldersR2.Set(movie?"video":"animation",Path.GetDirectoryName(d.FileName));}catch(Exception ex){LogR9.Write(ex.ToString());state.Text="Média non remplacé : "+ex.Message;}}};fields.Controls.Add(choose);fields.Controls.Add(new Label{Text="Remplace uniquement ce bloc. Les fichiers d’origine sont conservés.",AutoSize=true,MaximumSize=new Size(340,0)});}
   start=UiR2.Number(Math.Max(0,b.Start),0,100000000,6);start.Name="StartSecondsR69";
   musicalPosition=PositionR69(m,b.Start,v=>{if(v<0){state.Text="Cette position précède le début du montage.";return;}start.Value=(decimal)v;});
   Field("Position : mesure / noire / tick",musicalPosition);Field("Position dans le montage (secondes)",start);
   var beginning=new Button{Text="Début du montage (0 s)",AutoSize=true};beginning.Click+=delegate{start.Value=0;SyncPositionR69();};fields.Controls.Add(beginning);
   offset=UiR2.Number(0,0,100000000,6);offset.Name="FileOffsetR69";Field("Début de lecture dans le fichier (secondes)",offset);
   fields.Controls.Add(full);fields.Controls.Add(durationLabel);
   fields.Controls.Add(audio);fields.Controls.Add(sprite);fps=UiR2.Number(b.Fps942,1,60,2);Field("Cadence de l’animation d’images",fps);
   var keep=new CheckBox{Text="Garder les proportions",AutoSize=true,Checked=placement.Keep};keep.CheckedChanged+=delegate{placement.Keep=keep.Checked;canvas.Invalidate();};fields.Controls.Add(keep);
   fields.Controls.Add(new Label{Text="Glisser l’image et ses poignées pour placer / redimensionner.\nLa vidéo conserve sa vitesse ; rendu à 30 images/s.",AutoSize=true,MaximumSize=new Size(340,0)});
   fields.Controls.Add(state);
   var actions=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=42,FlowDirection=FlowDirection.RightToLeft};var ok=new Button{Text="Valider",AutoSize=true};var cancel=new Button{Text="Annuler",DialogResult=DialogResult.Cancel,AutoSize=true};actions.Controls.Add(cancel);actions.Controls.Add(ok);Controls.Add(actions);AcceptButton=ok;CancelButton=cancel;
   ok.Click+=delegate{try{ValidateChildren();var next=ResultR69();if(next.Duration<=0)throw new Exception("Durée positive requise.");if(allowReplace)MediaEditR69.Validate(model,original,next);DialogResult=DialogResult.OK;}catch(Exception ex){LogR9.Write(ex.ToString());state.Text=ex.Message;}};
   full.CheckedChanged+=delegate{if(duration!=null)duration.Enabled=!full.Checked;Summary();};start.ValueChanged+=delegate{SyncPositionR69();Summary();};offset.ValueChanged+=delegate{if(!loading)Summary();};
   try{LoadMediaR69(Store934.MediaPath(m.Folder,b.File),false);}catch(Exception ex){LogR9.Write(ex.ToString());if(!allowReplace){Dispose();throw;}filename.Text=Path.GetFileName(b.File);state.Text="Média indisponible : "+ex.Message+"\nChoisis un fichier de remplacement.";}
  }
  void Field(string title,Control c){fields.Controls.Add(new Label{Text=title,AutoSize=true});fields.Controls.Add(c);}
  static Control PositionR69(Montage m,double time,Action<double> set){
   var row=new FlowLayoutPanel{AutoSize=true,WrapContents=false};var measure=UiR2.Number(1,-1000000,100000000,0);var beat=UiR2.Number(1,1,4,0);var tick=UiR2.Number(0,0,95,0);measure.Width=105;beat.Width=55;tick.Width=65;row.Controls.AddRange(new Control[]{measure,beat,tick});
   bool sync=false;Action<double> update=t=>{sync=true;long q=(long)Math.Round(MusicalTimeR11.Beat(m,t)*96);long bar=(long)Math.Floor(q/384.0),within=q-bar*384;measure.Value=bar+1;beat.Value=within/96+1;tick.Value=within%96;sync=false;};
   Action changed=()=>{if(!sync)set(MusicalTimeR11.Time(m,((double)measure.Value-1)*4+(double)beat.Value-1+(double)tick.Value/96));};measure.ValueChanged+=delegate{changed();};beat.ValueChanged+=delegate{changed();};tick.ValueChanged+=delegate{changed();};row.Tag=update;update(time);return row;
  }
  void SyncPositionR69(){((Action<double>)musicalPosition.Tag)(StartR68);}
  internal void LoadMediaR69(string file,bool replacement){
   string ext=Path.GetExtension(file).ToLowerInvariant();bool video=ext==".mp4"||ext==".mov";double length=86400;bool sound=false;Bitmap image;
   if(video){var info=Engine.ProbeMedia(file);if(!info.Video||info.Duration<=0||double.IsInfinity(info.Duration)||double.IsNaN(info.Duration))throw new Exception("Vidéo illisible.");length=info.Duration;sound=info.Audio;using(var reader=new TboMedia15(model,CancellationToken.None))image=reader.FileFrameR68(file,replacement?0:Math.Min(Math.Max(0,original.MediaOffset939),Math.Max(0,length-1d/30)),640,360,true);}
   else{if(!new[]{".png",".gif",".jpg",".jpeg",".bmp"}.Contains(ext))throw new Exception("Format vidéo ou image non pris en charge.");using(var raw=Image.FromFile(file))image=new Bitmap(raw);}
   // Commit only after probing and decoding succeeded; a failed selection keeps the previous medium.
   loading=true;path=file;movie=video;hasAudio=sound;total=length;var old=first;first=image;canvas.Sprite=image;if(old!=null)old.Dispose();
   offset.Maximum=(decimal)Math.Max(0,length-.000001);offset.Value=replacement?0:Math.Min(offset.Maximum,(decimal)Math.Max(0,original.MediaOffset939));offset.Enabled=video;
   requested=replacement?(video?length:original.Duration):original.Duration;
   full.Enabled=video;full.Checked=video&&(replacement||Math.Abs(original.Duration-(length-(double)offset.Value))<.05);
   if(duration!=null){fields.Controls.Remove(duration);duration.Dispose();}duration=MediaDurationR68.Musical(model,requested,v=>{requested=v;Summary();},original.Start);fields.Controls.Add(duration);fields.Controls.SetChildIndex(duration,fields.Controls.GetChildIndex(durationLabel)+1);duration.Enabled=!full.Checked;
   audio.Enabled=sound;audio.Checked=sound&&(replacement||original.Audio);sprite.Enabled=ext==".png";sprite.Checked=!replacement&&original.Sprite942&&sprite.Enabled;fps.Enabled=ext==".png"||ext==".gif";
   filename.Text=Path.GetFileName(file);loading=false;Summary();canvas.Invalidate();
  }
  internal MediaBlock ResultR69(){
   if(string.IsNullOrEmpty(path))throw new Exception("Choisis un fichier média valide.");var b=original.StructureTbo15();bool changed=!string.Equals(Path.GetFullPath(path),Path.GetFullPath(Store934.MediaPath(model.Folder,original.File)),StringComparison.OrdinalIgnoreCase);
   b.File=changed?path:original.File;b.Start=StartR68;b.Duration=Duration942;b.MediaOffset939=OffsetR68;b.X942=X942;b.Y942=Y942;b.Size942=Size942;b.HeightR4=HeightR4;b.KeepProportionsR4=KeepR4;b.Audio=Audio942;b.Sprite942=Sprite942;b.Fps942=Fps942;
   if(changed||b.X942!=original.X942||b.Y942!=original.Y942||b.Size942!=original.Size942||b.HeightR4!=original.HeightR4||b.KeepProportionsR4!=original.KeepProportionsR4)b.Imported942=true;
   if(changed){b.Video=true;b.RawFile="";b.RawVideoZero=b.RawAudioZero=null;b.RawDuration=0;b.Issue=null;b.PhonePendingR8=null;b.TransparentR7=false;}
   return b;
  }
  void Summary(){if(loading||path==null)return;try{state.Text=(movie?"Durée fichier : "+TimeSpan.FromSeconds(total).ToString(@"hh\:mm\:ss\.fff")+"\n":"")+"Durée retenue : "+TimeSpan.FromSeconds(Duration942).ToString(@"hh\:mm\:ss\.fff")+(movie&&!full.Checked&&RequestedR68>total-OffsetR68?"\nLimitée à la fin du média.":"");}catch(Exception ex){state.Text=ex.Message;}}
  protected override void Dispose(bool disposing){if(disposing){canvas.Sprite=null;canvas.Background=null;if(first!=null){first.Dispose();first=null;}if(background!=null){background.Dispose();background=null;}}base.Dispose(disposing);}
 }
}

