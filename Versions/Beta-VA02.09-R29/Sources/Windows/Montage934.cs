using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace Synkoz {
 public sealed class ClockMark { public uint Tick; public double Time; }
 public sealed class NoteEvent { public int Output54=-1,Origin54; public int Delay07,Repeat07; public int Track940=-1; public double Time; public int Note,Velocity,Channel; public bool On; }
 public sealed class MidiSpan { internal MidiSpan CopyR58(){return (MidiSpan)MemberwiseClone();} public int Output54=-1,Origin54; public int Delay07,Repeat07; public int Track940=-1; public double Start,Duration; public int Note,Velocity,Channel; }
 public sealed partial class MediaBlock {public string IdR21=Guid.NewGuid().ToString("N");public PhonePendingR8 PhonePendingR8;public int QualityR6;public int NumberR5;public string NameR5="";internal MediaBlock StructureTbo15(){return (MediaBlock)MemberwiseClone();}public bool KeepProportionsR4=true;public double HeightR4=100;public bool Imported942,Sprite942;public double Fps942=8;public double X942=50,Y942=50,Size942=100;public string Link941="";public double EventOffset941;public bool Muted940;public bool TransparentR7;
  public string RawFile="";public double? RawVideoZero,RawAudioZero;public double RawDuration;
  public TrackFx936 Fx939; public double MediaOffset939; public int Track,Segment; public string File,Issue; public double Start,Duration;
  public bool Video,Audio;
 }
 public sealed partial class Montage {public int NextNumberR5=1;public List<int> OrderR5;public List<MidiPatchAssignmentR2> MidiPatchesR2=new List<MidiPatchAssignmentR2>();public bool LatencyTestA01;public string LatencyConditionsA01="";
  public System.Collections.Generic.List<Program940> Programs940=new System.Collections.Generic.List<Program940>();public TrackFx936 PreviewAudio939=new TrackFx936(); public bool LimitVideoR7=true;public int Version=100281; public List<Cc936> CC=new List<Cc936>();public List<Beat936> Beats=new List<Beat936>();public List<Trigger936> Triggers=new List<Trigger936>(); public int ReferenceAudio=-1;public double Duration;
  public List<Track> Tracks=new List<Track>();
  public List<MediaBlock> Blocks=new List<MediaBlock>();
  public List<MidiSpan> Notes=new List<MidiSpan>();
  public List<string> Warnings=new List<string>();
  [ScriptIgnore] public long RecoveryRevisionA01;[ScriptIgnore] public bool RecoveryDirtyA01;[ScriptIgnore] public DateTime RecoveryChangedA01;[ScriptIgnore] public string Folder;[ScriptIgnore] public string ProjectFile;
  [ScriptIgnore] public Func<int,Bitmap> LiveFrame939;[ScriptIgnore] public bool DirectMode939;[ScriptIgnore] public Action Save939; public void Save(){if(Save939!=null){Save939();return;}UnsavedR24=true;RecoveryDirtyA01=true;RecoveryRevisionA01++;RecoveryChangedA01=DateTime.UtcNow;}
  public static Montage Load(string folder){
   var p=Path.Combine(folder,"Montage.synkoz.json");
   if(File.Exists(p)){var m=Store934.Load<Montage>(p);if(m.Version!=100218&&m.Version!=100219&&m.Version!=100220&&m.Version!=100221&&m.Version!=100222&&m.Version!=100223&&m.Version!=100224&&m.Version!=100225&&m.Version!=100226&&m.Version!=100227&&m.Version!=100228&&m.Version!=100229&&m.Version!=100230&&m.Version!=100231&&m.Version!=100232&&m.Version!=100233&&m.Version!=100234&&m.Version!=100235&&m.Version!=100236&&m.Version!=100237&&m.Version!=100238&&m.Version!=100239&&m.Version!=100240&&m.Version!=100241&&m.Version!=100243&&m.Version!=100249&&m.Version!=100251&&m.Version!=100252&&m.Version!=100253&&m.Version!=100254&&m.Version!=100260&&m.Version!=100261&&m.Version!=100262&&m.Version!=100263&&m.Version!=100264&&m.Version!=100265&&m.Version!=100266&&m.Version!=100267&&m.Version!=100268&&m.Version!=100270&&m.Version!=100271&&m.Version!=100277&&m.Version!=100278&&m.Version!=100279&&m.Version!=100281)throw new Exception("Version de montage non prise en charge.");foreach(var b in m.Blocks)TransitionsR34.Validate(b.TransitionR34);m.Folder=folder;foreach(var t in m.Tracks)if(t.Fx==null)t.Fx=new TrackFx936();foreach(var fx in m.Tracks.Select(t=>t.Fx).Concat(m.Blocks.Select(b=>b.Fx939)).Where(f=>f!=null))foreach(var e in fx.Effects)NatureR41.Migrate(e);BlockRules939.Migrate(m);CompositionSourcesR23.Normalize(m);return m;}
   // Import the previous version's folders; prefer trimmed media over the raw copy.
   var result=new Montage{Folder=folder};
   var files=Directory.GetFiles(folder).Where(f=>new[]{".mp4",".wav",".mp3"}.Contains(Path.GetExtension(f).ToLowerInvariant()));
   foreach(var f in files.OrderBy(f=>f)){
    if(f.Contains("_brut.")&&File.Exists(f.Replace("_brut.",".")))continue;
    bool video=Path.GetExtension(f).ToLowerInvariant()==".mp4";var info=Engine.ProbeMedia(f);
    int index=result.Tracks.Count;result.Tracks.Add(new Track{Video=video?new Device{Name="Vidéo importée",Video=true}:null,Audio=info.Audio?new Device{Name="Audio importé"}:null});
    result.Blocks.Add(new MediaBlock{Track=index,File=Path.GetFileName(f),Video=video,Audio=info.Audio,Duration=info.Duration});result.Duration=Math.Max(result.Duration,info.Duration);
   }
   if(result.Tracks.Count==0)throw new Exception("Aucun montage ou média reconnu dans ce dossier.");
   return result;
  }
 }
 public static class Store934 {
  static JavaScriptSerializer Serializer(){return new JavaScriptSerializer{MaxJsonLength=int.MaxValue,RecursionLimit=100};}
  public static T Load<T>(string path){return Serializer().Deserialize<T>(File.ReadAllText(path));}
  public static void Save(string path,object value){var montage=value as Montage;if(montage!=null&&montage.Tracks.SelectMany(t=>t.Fx==null?new List<Effect936>():t.Fx.Effects).Concat(montage.Blocks.Where(b=>b.Fx939!=null).SelectMany(b=>b.Fx939.Effects)).Any(e=>e.ZoneR8||!string.IsNullOrEmpty(e.ParentR8)||e.ChannelsR9!=0||e.ConditionR9||e.FadeR9||e.Trigger==TriggerKind936.CC_As_note))montage.Version=100109;
   if(montage!=null)montage.Version=100281;
   Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
   string temp=path+".tmp";File.WriteAllText(temp,Serializer().Serialize(value),System.Text.Encoding.UTF8);
   if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
  }
  public static string MediaPath(string folder,string relative){
   if(Path.IsPathRooted(relative))return Path.GetFullPath(relative);
   string root=Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
   string p=Path.GetFullPath(Path.Combine(root,relative));
   if(!p.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new Exception("Média extérieur au dossier de prise.");return p;
  }
 }
 public static class Cuts934 {
  public static ClockMark LastComplete(IEnumerable<ClockMark> marks,double music,double stop,uint musicTick){
   return marks.Where(m=>m.Time>music&&m.Time<=stop&&m.Tick>musicTick&&(m.Tick-musicTick)%1536==0).OrderBy(m=>m.Time).LastOrDefault();
  }
  public static List<MidiSpan> Notes(IEnumerable<NoteEvent> events,double start,double end,double offset){
   var result=new List<MidiSpan>();var held=new Dictionary<long,Queue<NoteEvent>>();
   Action<NoteEvent,double> close=(on,off)=>{double a=Math.Max(start,on.Time),b=Math.Min(end,off);if(b>a)result.Add(new MidiSpan{Start=offset+a-start,Duration=b-a,Note=on.Note,Velocity=on.Velocity,Channel=on.Channel,Track940=on.Track940,Delay07=on.Delay07,Repeat07=on.Repeat07,Output54=on.Output54,Origin54=on.Origin54});};
   foreach(var e in events.OrderBy(n=>n.Time)){
    if(e.Time>end)break;long key=((e.Track940+1)*6L+(e.Delay07+1))*262144+e.Repeat07*2048+e.Channel*128+e.Note;key=key*9+(e.Output54+1);Queue<NoteEvent> q;
    if(!held.TryGetValue(key,out q)){q=new Queue<NoteEvent>();held[key]=q;}
    if(e.On)q.Enqueue(e);else if(q.Count>0)close(q.Dequeue(),e.Time);
   }
   foreach(var q in held.Values)foreach(var e in q)close(e,end);
   return result;
  }
 }
 public sealed partial class MontagePanel:UserControl {
  readonly FlowLayoutPanel rows=new FlowLayoutPanel();readonly Label status=new Label();readonly Func<bool> occupied;
  public Func<string> TakeFolder936;public Montage Current{get;private set;}
  public MontagePanel(Func<bool> busy){occupied=busy;Dock=DockStyle.Fill;BackColor=Color.FromArgb(22,25,33);ForeColor=Color.WhiteSmoke;
   var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=42};var open=new Synkoz.RoundedButtonR15{Text="Ouvrir un dossier",AutoSize=true};
   open.Click+=delegate{if(occupied()){status.Text="Terminer la prise avant de charger un autre montage.";return;}using(var d=new FolderDialog08{SelectedPath=FoldersR2.Get("montage")})if(Synkoz.DialogsR15.Show(d)==DialogResult.OK)try{ShowMontage(Montage.Load(d.SelectedPath));FoldersR2.Set("montage",d.SelectedPath);if(string.IsNullOrEmpty(Current.ProjectFile))SaveA01(true);}catch(Exception ex){status.Text=ex.Message;Synkoz.ErrorR8.Show(this,ex.Message,"Erreur");}};
   bar.Controls.Add(open);var folder=new Synkoz.RoundedButtonR15{Text="Ouvrir les prises",AutoSize=true};folder.Click+=delegate{string p=Current!=null?Current.Folder:TakeFolder936==null?Preferences936.Load().DefaultTakeFolder:TakeFolder936();Directory.CreateDirectory(p);System.Diagnostics.Process.Start("explorer.exe",Engine.Q(p));};bar.Controls.Add(folder);var clear=new Synkoz.RoundedButtonR15{Text="Nouveau montage",AutoSize=true};clear.Click+=delegate{if(occupied()){status.Text="Terminer la prise avant de vider le montage.";return;}if(!ConfirmLeavingR24())return;ResetThumbsA01();Current=null;clipboardA01=null;selection940.Clear();undo940.Clear();cursor940=start940=0;RefreshNavigation940();Render();status.Text="Montage vidé ; fichiers conservés. Enregistrer crée une nouvelle prise.";};bar.Controls.Add(clear);AddToolsR3(bar);rows.Dock=DockStyle.Fill;rows.AutoScroll=true;rows.FlowDirection=FlowDirection.TopDown;rows.WrapContents=false;status.Dock=DockStyle.Bottom;status.Height=32;
   Controls.Add(rows);Controls.Add(bar);Controls.Add(status);InitMontage942(bar);InitA01(bar);InitTimelineR6(bar);bar.Controls.Add(showThumbsA01);InitStudioR49(bar);SetupThumbs28();bool thumbnailsDisposedR6=false;Disposed+=delegate{if(thumbnailsDisposedR6)return;thumbnailsDisposedR6=true;ResetThumbsA01();video28.Dispose();thumbsCancelA01.Dispose();};Resize+=delegate{ResizeRowsR11();};VisibleChanged+=delegate{if(Visible){if(rows.Controls.Count==0)Render();else InvalidateTimelines940();}};
  }
  public void ShowMontage(Montage m){var recordingFolder=RecordingFolderR19==null?null:RecordingFolderR19();if(recordingFolder!=null&&string.Equals(Path.GetFullPath(recordingFolder),Path.GetFullPath(m.Folder),StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Cette prise est encore en cours. Tu peux monter une autre prise pendant son enregistrement.");if(!ConfirmLeavingR24())return;showThumbsA01.Checked=false;ResetThumbsA01();MidiBlocks945.Ensure(m);MontageTbo15.Ensure(m);BlockRules939.OwnEffectsR11(m);selection940.Clear();undo940.Clear();cursor940=start940=0;Current=m;ProjectStorageR11.Root(m);RecheckQualityR6(m);zoomA01.Value=0;zoom940.Value=0;LoadThumbsA01();clipboardA01=null;RefreshNavigation940();if(Visible)Render();status.Text=m.Warnings.Count>0?m.Warnings.Last():"Dernière prise — "+Path.GetFileName(m.Folder);}
  void Render(){if(!Visible)return;TimelineMusicR11.Forget(Current);int savedScroll942=-rows.AutoScrollPosition.Y;while(rows.Controls.Count>0)rows.Controls[0].Dispose();if(Current==null)return;MidiBlocks945.Ensure(Current);OrderR5.Ensure(Current);
   int width=Math.Max(450,ClientSize.Width-34);for(int i=0;i<Current.Tracks.Count;i++){if(Current.Tracks[i].MidiArchiveR9)continue;
    int track=i;if(Current.Tracks[track].Midi945)continue;int rowHeightR6=new[]{110,170,240}[Math.Max(0,Math.Min(2,Current.Tracks[i].HeightR6))];var row=new Panel{Width=width,Height=rowHeightR6};row.Controls.Add(new Label{ForeColor=LatencyAnalysisA01.Pending(Current.Tracks[i])?Color.Orange:ForeColor,Text=(LatencyAnalysisA01.Pending(Current.Tracks[i])?"⚠ Latence à vérifier\n":"")+(i+1)+" — "+Sources936.Label(Current.Tracks[i]),Location=new Point(0,4),Width=180,Height=32});
    var view=new BlocksView{Owner940=this,Model=Current,Track=i,Location=new Point(185,0),Size=new Size(width-225,rowHeightR6-36),EditBlock939=b=>EditBlock939(track,b),Changed939=()=>{Current.Save();Render();}};row.Controls.Add(view);BetweenTracks944(row,view.Left,view.Width);
    var fx=new Synkoz.RoundedButtonR15{Text=Current.Tracks[track].MontageTbo15?"Tableau (TBO)":"Média source",Location=new Point(0,40),Width=150,BackColor=Current.Blocks.Where(b=>b.Track==track).Any(b=>(b.Fx939??Current.Tracks[track].Fx).Effects.Any(x=>x.Enabled))?Color.Teal:Color.FromArgb(45,51,65),ForeColor=Color.White,Enabled=Current.Tracks[track].Video!=null};fx.Click+=delegate{var blocks=Current.Blocks.Where(b=>b.Track==track).ToArray();var chosen=selection940.Where(b=>b.Track==track).ToArray();if(chosen.Length>1){status.Text="FX : choisir un seul bloc.";return;}var block=chosen.FirstOrDefault()??BlockAt940(track)??(blocks.Length==1?blocks[0]:null);if(block!=null){try{EditBlock939(track,block);}catch(Exception ex){LogR9.Write(ex.ToString());status.Text="Média source : "+ex.Message;}}else status.Text="Sélectionne un bloc ou place le curseur dans le bloc à régler.";Render();};row.Controls.Add(fx);
    var rotate=new Synkoz.RoundedButtonR15{Text="↻ "+Current.Tracks[track].Fx.Rotation+"°",Location=new Point(0,73),Width=80,Enabled=Current.Tracks[track].Video!=null};rotate.Click+=async delegate{rotate.Enabled=false;try{var snap=Engine.Snapshot936(Current);snap.Tracks[track].Fx.Rotation=0;snap.Tracks[track].Fx.MirrorX939=snap.Tracks[track].Fx.MirrorY939=false;double time=Current.Blocks.Where(b=>b.Track==track).Select(b=>b.Start).DefaultIfEmpty(0).First();using(var frame=await Task.Run(()=>FrameR2.Read(snap,track,time)))using(var f=new Orientation939(frame,Current.Tracks[track].Fx)){if(Synkoz.DialogsR15.Show(f, FindForm())==DialogResult.OK){var fx939=Current.Tracks[track].Fx;fx939.Rotation=f.Rotation;fx939.MirrorX939=f.MirrorX;fx939.MirrorY939=f.MirrorY;Current.Save();}}}catch(Exception ex){status.Text=ex.Message;Synkoz.ErrorR8.Show(this,ex.Message,"Erreur");}finally{Render();}};row.Controls.Add(rotate);
    var audioFx=new Synkoz.RoundedButtonR15{Text="Audio FX",Location=new Point(85,73),Width=90,Enabled=true};audioFx.BackColor=Current.Tracks[track].Fx.Audio.Enabled?Color.Teal:Color.FromArgb(45,51,65);audioFx.Click+=delegate{using(var f=new AudioFormR2(Current,track))Synkoz.DialogsR15.Show(f, FindForm());Render();};row.Controls.Add(audioFx);
    var pv=new Synkoz.RoundedButtonR15{Text="▶",Location=new Point(width-35,22),Width=30,Enabled=(Current.Tracks[track].Fx.Graphic||Current.Blocks.Any(b=>b.Track==track))};pv.Click+=delegate{Preview936(track);};Synkoz.Language945.TipR15(tipsA01,pv,Language945.T("Preview"));row.Controls.Add(pv);if(Current.Tracks[track].MontageTbo15){pv.Visible=false;var orderButton=new Synkoz.RoundedButtonR15{Text="Rendu / ordre…",Left=view.Right-145,Top=rowHeightR6-29,Width=145,Height=27,BackColor=Color.DarkSlateBlue};orderButton.Click+=delegate{EditOrderR5();};row.Controls.Add(orderButton);}
    var export=new Synkoz.RoundedButtonR15{Enabled=(Current.Tracks[track].Fx.Graphic||Current.Blocks.Any(b=>b.Track==track)),Text="Export",Location=new Point(width-80,22),Width=75};export.Click+=async(s,e)=>await Export(track,export);export.Dispose();rows.Controls.Add(row);
   }
   AddMidiRows940(width);rows.AutoScrollPosition=new Point(0,savedScroll942);
  }
  void PreviewFxR2(int track,Effect936 effect,int measures){if(occupied())return;try{var window=PreviewWindow940.ForTrack(Current,track,measures,effect);if(preview936==null||preview936.IsDisposed)preview936=new Preview936();if(!preview936.Visible)preview936.Show(Application.OpenForms.OfType<EffectsForm936>().FirstOrDefault() as Form??FindForm());preview936.Activate();preview936.Render(Current,track,window.Item1,window.Item2,Current.Tracks[track].Fx.PreviewHeight941,true);}catch(Exception ex){Synkoz.ErrorR8.Show(FindForm(),ex.Message,"Preview FX");}}
  Preview936 preview936;void Preview936(int track){if(Current!=null&&!Current.Tracks[track].MontageTbo15){new FastSourcePlayerR21(Current,track).Show(FindForm());return;}if(occupied()){status.Text="Terminer la prise avant un aperçu.";return;}if(preview936==null||preview936.IsDisposed)preview936=new Preview936();if(!preview936.Visible)preview936.Show(Application.OpenForms.OfType<EffectsForm936>().FirstOrDefault() as Form??FindForm());preview936.Activate();if(Current.Tracks[track].MontageTbo15){preview936.RenderOrderR5(Current);return;}using(var range=new RangeFormR3(Current,false)){if(Synkoz.DialogsR15.Show(range, FindForm())==DialogResult.OK)preview936.Render(Current,track,range.Origin,range.Length,range.HeightChoice,true);}}async Task Export(int track,Button button){
   if(occupied()){status.Text="Terminer la prise avant l'export.";return;}var model=Current;var t=model.Tracks[track];bool video=t.Video!=null;
   using(var d=new SaveFileDialog{AutoUpgradeEnabled=true,InitialDirectory=FoldersR2.Get("export"),FileName="Piste_"+(track+1).ToString("00")+"_"+Sources936.FileLabel(t)+(video?"":t.Format=="MP3"?".mp3":".wav"),Filter=video?"Vidéo MP4|*.mp4|MOV ProRes 4444 — transparence|*.mov":t.Format=="MP3"?"Audio MP3|*.mp3":"Audio WAV|*.wav"}){
    if(Synkoz.DialogsR15.Show(d)!=DialogResult.OK)return;FoldersR2.Set("export",Path.GetDirectoryName(d.FileName));button.Enabled=false;status.Text="Export de la piste "+(track+1)+"…";
    try{using(var options=new ExportOptions941(video&&!t.Fx.Graphic,model,video,false)){if(Synkoz.DialogsR15.Show(options, FindForm())!=DialogResult.OK)return;var snap=Engine.Snapshot936(model);RenderAudioR24.ConfigureExport(snap);snap.LimitVideoR7=options.LimitVideoR7;if(options.LimitVideoR7)snap.Duration=Composite941.End944(snap);if(video&&!VisualSourcesR64.Confirm(FindForm(),snap,track,0,snap.Duration))return;var replacementR68=new RenderReplaceR68(model,track,0,snap.Duration,true);var job=new RenderJob941("Export piste "+(track+1)){OutputR7=d.FileName};job.Partial942.Recovery=options.RecoveryR11;await job.Run((token,report)=>Task.Run(()=>PartialExport942.Run(job.Partial942,()=>HardwareExportR1.Track(snap,track,d.FileName,options.HeightChoice,options.EncoderChoice,token,report))));if(job.CompleteR68&&options.InsertR68&&video){if(Current!=model)throw new Exception("Projet changé : rendu conservé, insertion abandonnée.");Remember940(true);replacementR68.Apply(d.FileName,options.ReplaceR68);CloseDeletedR11();Render();}}}catch(Exception ex){status.Text="Export : "+ex.Message;Synkoz.ErrorR8.Show(this,ex.Message,"Erreur");}finally{if(!button.IsDisposed)button.Enabled=true;}
   }
  }
  void EditBlock939(int track,MediaBlock block){if(!Current.Tracks[track].MontageTbo15){if(block.Video||block.Imported942)EditImported942(block);else status.Text="Les effets se règlent dans un bloc de la piste Montage.";return;}if(occupied())return;EnsureBlockIdsR21(Current);EffectsForm936 existing=windowsR11.Where(pair=>pair.Key.IdR21==block.IdR21&&!pair.Value.IsDisposed).Select(pair=>pair.Value).FirstOrDefault();if(existing!=null){WindowFocusR15.Raise(existing);return;}if(windowsR11.TryGetValue(block,out existing)&&!existing.IsDisposed){WindowFocusR15.Raise(existing);return;}var ownerModel=Current;var local=BlockRules939.EditorModel(ownerModel,track,block);EffectsForm936 editor=null;editor=new EffectsForm936(local,track,(effect,measures)=>{if(!ownerModel.Blocks.Contains(block))return;block.Fx939=UiR2.Copy(local.Tracks[track].Fx);var window=PreviewRangeR14.ForBlock(ownerModel,block.Track,block,editor.PreviewStartR14,measures,editor.PreviewDetectR14,effect);editor.RenderPreview942(ownerModel,block.Track,window.Item1,window.Item2);});editor.AutomationCommitR21=events=>{AutomationR21.Commit(ownerModel,events);local.Tracks=ownerModel.Tracks.Select(t=>UiR2.Copy(t)).ToList();local.Blocks=ownerModel.Blocks;};editor.Text="Tableau — "+OrderR5.Label(block);editor.AppliedR11=()=>{var currentBlock=ownerModel.Blocks.FirstOrDefault(b=>b.IdR21==block.IdR21);if(currentBlock==null)return;block=currentBlock;block.Fx939=UiR2.Copy(local.Tracks[track].Fx);ownerModel.Save();if(Current==ownerModel)RefreshBlocks944(new[]{block.Track});};editor.CutPreviewR14=time=>{if(Current!=ownerModel||!ownerModel.Blocks.Contains(block))throw new Exception("Bloc absent du montage actif.");if(time<=block.Start+1e-8||time>=block.Start+block.Duration-1e-8)throw new Exception("Choisir une position à l’intérieur du bloc.");if(editor.ApplyR11()){SetExactCursor942(time);Targets942(new[]{block},Cut940);}};windowsR11[block]=editor;editor.FormClosed+=delegate{windowsR11.Remove(block);editor.Dispose();};editor.Show(FindForm());}
  static void EnsureBlockIdsR21(Montage m){var ids=new System.Collections.Generic.HashSet<string>();foreach(var block in m.Blocks)if(string.IsNullOrEmpty(block.IdR21)||!ids.Add(block.IdR21)){block.IdR21=Guid.NewGuid().ToString("N");ids.Add(block.IdR21);}} readonly System.Collections.Generic.Dictionary<MediaBlock,EffectsForm936> windowsR11=new System.Collections.Generic.Dictionary<MediaBlock,EffectsForm936>();
  sealed class BlocksView:Control {
   Point dragDown942;MediaBlock[] dragSet942;bool dragging942;public MontagePanel Owner940;public Montage Model;public int Track;public Action<MediaBlock> EditBlock939;public Action Changed939;public BlocksView(){SetStyle(ControlStyles.Selectable,true);TabStop=true;DoubleBuffered=true;AllowDrop=true;DragEnter+=delegate(object s,DragEventArgs e){if(e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};DragDrop+=delegate(object s,DragEventArgs e){var p=PointToClient(new Point(e.X,e.Y));Owner940.ImportFiles942((string[])e.Data.GetData(DataFormats.FileDrop),Track,Owner940.start940+p.X*Owner940.Span940/Math.Max(1,Width));};}
   protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);Focus();double time=Owner940.start940+e.X*Owner940.Span940/Math.Max(1,Width);var b=Model.Blocks.FirstOrDefault(x=>x.Track==Track&&time>=x.Start&&time<x.Start+x.Duration);if(e.Button==MouseButtons.Right)return;if(e.Button!=MouseButtons.Left)return;if(e.Y>=Height-22){var tr=Model.Blocks.FirstOrDefault(v=>v.Track==Track&&TransitionsR34.Range(Model,v)!=null&&time>=TransitionsR34.Range(Model,v).Item1&&time<=TransitionsR34.Range(Model,v).Item2);if(tr!=null){if(e.Clicks==2)Owner940.EditTransitionR34(tr);return;}}dragDown942=e.Location;dragging942=false;dragSet942=b!=null&&Owner940.selection940.Contains(b)?Owner940.selection940.ToArray():null;if(b==null){Owner940.SetCursor940(time);return;}var beforeR11=Owner940.selection940.Select(v=>v.Track).ToArray();if((ModifierKeys&Keys.Control)!=0){if(!Owner940.selection940.Add(b))Owner940.selection940.Remove(b);}else if(!Owner940.selection940.Contains(b)){Owner940.selection940.Clear();Owner940.selection940.Add(b);}Owner940.SetCursor940(time);if(dragSet942==null)dragSet942=Owner940.selection940.ToArray();Capture=true;Owner940.SelectionPaintR11(beforeR11);if(e.Clicks==2)Owner940.FxSelection940(Track,b);}
   protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(Capture&&dragSet942!=null&&Math.Abs(e.X-dragDown942.X)>5){dragging942=true;Cursor=Cursors.SizeWE;Owner940.status.Text="Déplacement : "+((e.X-dragDown942.X)*Owner940.Span940/Math.Max(1,Width)).ToString("+0.000;-0.000;0")+" s";}}
   protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);if(e.Button==MouseButtons.Right){double time=Owner940.start940+e.X*Owner940.Span940/Math.Max(1,Width);var b=Model.Blocks.FirstOrDefault(x=>x.Track==Track&&time>=x.Start&&time<x.Start+x.Duration);Owner940.Context942(this,e.Location,b,Track,time);return;}Capture=false;Cursor=Cursors.Default;if(dragging942&&dragSet942!=null)try{Edit941.Move(Model,dragSet942,(e.X-dragDown942.X)*Owner940.Span940/Math.Max(1,Width));Owner940.selection940.Clear();foreach(var b in dragSet942)Owner940.selection940.Add(b);Owner940.Changed941("Blocs déplacés.");}catch(Exception ex){Owner940.status.Text=ex.Message;Synkoz.ErrorR8.Show(this,ex.Message,"Erreur");}dragging942=false;dragSet942=null;}


   protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);double scale=Width/Owner940.Span940;e.Graphics.Clear(Color.FromArgb(35,39,49));
    if(!Model.Tracks[Track].Midi945)TimelineView940.Grid(e.Graphics,Font,Model,ClientRectangle,Owner940.start940,Owner940.Span940,false);foreach(var b in Model.Blocks.Where(b=>b.Track==Track)){
     var r=new Rectangle((int)((b.Start-Owner940.start940)*scale),0,Math.Max(2,(int)(b.Duration*scale)),Height-2);using(var brush=new SolidBrush(b.ColorR39.HasValue&&Model.Tracks[Track].MontageTbo15&&!b.Muted940?Color.FromArgb(b.ColorR39.Value):b.Muted940?Color.FromArgb(65,65,65):b.TransparentR7?Color.FromArgb(95,65,120):b.QualityR6==1?Color.DarkOrange:string.IsNullOrEmpty(b.Issue)?Color.SteelBlue:Color.Firebrick))e.Graphics.FillRectangle(brush,r);
     if(!Owner940.FramesOnlyR11&&!b.TransparentR7&&Model.Tracks[Track].ViewR6!=2)Owner940.DrawThumbsA01(this,e.Graphics,b,r,scale);if(!Owner940.FramesOnlyR11&&Model.Tracks[Track].ViewR6!=1)Owner940.DrawWaveR7(e.Graphics,b,r,scale);e.Graphics.DrawRectangle(Owner940.selection940.Contains(b)?Pens.Cyan:Pens.Silver,r.X,r.Y,Math.Max(1,r.Width-1),Math.Max(1,r.Height-1));e.Graphics.DrawString((b.Muted940?"MUTE · ":b.TransparentR7&&!Model.Tracks[Track].MontageTbo15?"TRANSPARENT · ":"")+(Model.Tracks[Track].MontageTbo15?OrderR5.Label(b)+" · ":Model.Tracks[Track].Midi945?"MIDI ":(Language945.English?"Source · Take ":"Source · Prise "))+(Model.Tracks[Track].MontageTbo15?"":b.Segment+" · ")+MusicalTimeR11.Label(Model,b.Duration,b.Start)+(string.IsNullOrEmpty(b.Issue)?"":b.QualityR6==1?" · durée réduite":" · incomplet / erreur"),Font,b.ColorR39.HasValue&&Model.Tracks[Track].MontageTbo15&&!b.Muted940&&BlockColorsR39.Ink(Color.FromArgb(b.ColorR39.Value))==Color.Black?Brushes.Black:Brushes.White,r);
    }
    foreach(var tr in Model.Blocks.Where(v=>v.Track==Track&&v.TransitionR34!=null)){var range=TransitionsR34.Range(Model,tr);if(range==null)continue;float tx=(float)((range.Item1-Owner940.start940)*scale),tw=(float)((range.Item2-range.Item1)*scale);e.Graphics.FillRectangle(Brushes.DarkOrange,tx,Height-22,Math.Max(3,tw),20);e.Graphics.DrawString("Transition · "+TransitionsR34.Names[tr.TransitionR34.Effect],Font,Brushes.Black,tx+3,Height-21);}
    float x=(float)((Owner940.cursor940-Owner940.start940)*scale);e.Graphics.DrawLine(Pens.OrangeRed,x,0,x,Height);
   }
  }
  sealed class NotesView:Control {
   public Montage Model;public NotesView(){DoubleBuffered=true;BackColor=Color.FromArgb(30,33,42);}
   protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);if(Model.Notes.Count==0){e.Graphics.DrawString("Aucune note reçue",Font,Brushes.Gray,10,15);return;}
    int low=Model.Notes.Min(n=>n.Note),high=Model.Notes.Max(n=>n.Note);float h=Math.Min(12,(Height-12)/(float)Math.Max(1,high-low+1));double scale=Width/Math.Max(1,Model.Duration);
    foreach(var n in Model.Notes)e.Graphics.FillRectangle(Brushes.MediumAquamarine,(float)(n.Start*scale),5+(high-n.Note)*h,Math.Max(2,(float)(n.Duration*scale)),Math.Max(2,h-1));
   }
  }
 }
}









