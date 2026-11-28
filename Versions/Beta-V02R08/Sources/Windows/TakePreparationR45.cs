using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Globalization;using System.Text.RegularExpressions;using System.Threading;using System.Threading.Tasks;using System.Drawing;using System.Windows.Forms;using UrbanKaoz.DisplayRecorder;
namespace Synkoz {
 public sealed class SourceStampR45 {public int Track;public string File;public double? VideoOrigin,AudioOrigin;}
 public sealed class RangeStampR45 {public double Begin,End;public uint Tick;}
 public sealed partial class SegmentStampR45 {public bool TrimPreroll;public double Stop;public List<SourceStampR45> Sources=new List<SourceStampR45>();public List<RangeStampR45> Ranges=new List<RangeStampR45>();public List<ClockMark> Marks=new List<ClockMark>();public List<NoteEvent> Notes=new List<NoteEvent>();public List<Cc936> CC=new List<Cc936>();public List<Program940> Programs=new List<Program940>();}
 public sealed partial class CapturePanel {
  bool retryPhoneR45;DateTime retryPhoneAtR45=DateTime.MinValue;
  async void RetryPhonePreviewR45(){
   if(retryPhoneR45||Busy||paused||shutting||!Visible||openingPreviews936||DateTime.UtcNow<retryPhoneAtR45)return;
   var failed=previews.Where(c=>Engine.IsPhone(c.Track)&&c.Failed).ToArray();if(failed.Length==0)return;
   retryPhoneR45=true;retryPhoneAtR45=DateTime.UtcNow.AddSeconds(3);
   try{foreach(var c in failed){previews.Remove(c);Engine.RequestStop(c);await Task.Run(()=>Engine.Stop(c));c.Clear();}if(!Busy&&!paused&&!shutting)await StartPreviews();}
   catch(Exception ex){LogR9.Write("Reconnexion aperçu Android : "+ex);}finally{retryPhoneR45=false;}
  }
  internal static double? FiniteR45(double value){return double.IsNaN(value)||double.IsInfinity(value)?(double?)null:value;}
  void WriteCaptureOriginsR45(double end,bool pauseOnly){
   var stamp=new SegmentStampR45{InternalSyncR06=internalTakeR06,CountdownSecondsR06=internalTakeR06?2:0,CaptureStartR62=segmentBegan,MusicStartR62=double.IsNaN(music)?(internalTakeR06?end:0):music,CountdownBarsR62=followTake23.Checked?4:startTee.Checked?1:0,TransportR62=new List<TransportMarkR62>(transportR62),TransportEvents81=new List<TransportEvent81>(transportEvents81),Stop=end,TrimPreroll=followTake23.Checked||internalTakeR06,Marks=new List<ClockMark>(marks),Notes=new List<NoteEvent>(notes),CC=new List<Cc936>(cc936),Programs=new List<Program940>(programsTake940)};
   double begin=double.IsNaN(music)?(internalTakeR06?end:segmentBegan):music;
   if(!Universal941&&!internalTakeR06&&!double.IsNaN(music)&&pauseOnly){var mark=Cuts934.LastComplete(marks,music,end,musicTick);end=mark==null?music:mark.Time;}
   
   var ranges=followTake23.Checked?followPause35.Finish(begin,end,musicTick):new List<TakeRangeR35>{new TakeRangeR35{Begin=begin,End=end,Tick=musicTick}};
   foreach(var r in ranges)stamp.Ranges.Add(new RangeStampR45{Begin=r.Begin,End=r.End,Tick=r.Tick});
   foreach(var c in active)if(!string.IsNullOrEmpty(c.File))stamp.Sources.Add(new SourceStampR45{Track=tracks.IndexOf(c.Track),File=Path.GetFileName(c.File),VideoOrigin=FiniteR45(c.VideoOrigin),AudioOrigin=FiniteR45(c.AudioOrigin)});
   try{Store934.Save(Path.Combine(folder,"Reprise.json"),stamp);}catch(Exception ex){LogR9.Write("Repères de reprise : "+ex);}
  }
  async Task CalculateAutoR45(Montage m,IEnumerable<Capture> captures){
   foreach(var c in captures.Where(c=>PicranR45.Is(c.Track)&&!string.IsNullOrEmpty(c.File)&&c.Track.CalculateAfterTransferR45)){
    if(abandon939)break;c.PrepareStageR4="Calcul Raspberry écran…";
    try{await Task.Run(()=>PicranR45.Render(Path.ChangeExtension(c.File,".ukd"),c.File,c.Track.Video.TextSource,c.Track.PicranFpsR45,c.CancelR6.Token,(name,p)=>{c.PrepareStageR4="Calcul Raspberry écran…";c.PreparePercentR4=p;},c.Track.PicranScaleR46,c.Track.PicranHeightR61,c.Track.PicranSkinR65,c.Track.PicranCleanR65));c.Valid=true;c.PrepareStageR4="Raspberry écran calculé";foreach(var b in m.Blocks.Where(b=>!string.IsNullOrEmpty(b.File)&&Store934.MediaPath(m.Folder,b.File)==c.File)){b.Issue=null;b.QualityR6=0;}}
    catch(OperationCanceledException){c.PrepareStageR4="Calcul abandonné · journal conservé";break;}
    catch(Exception ex){c.Failed=true;c.Failure=ex.Message;c.PrepareStageR4="Erreur calcul Raspberry écran";LogR9.Write(ex.ToString());}
   }
   Store934.Save(Path.Combine(m.Folder,"Montage.synkoz.json"),m);
  }
  void InitPreparationR45(){var button=new Button{Text="Calculs / découpes",AutoSize=true,Height=34};trackToolsR30.Controls.Add(button);button.Click+=delegate{if(Busy||paused||DirectOpen939)return;using(var f=new PrepareTakeFormR45(project==null?takeFolder936:project.Folder,()=>Busy||paused,takeFolder936))f.ShowDialog(FindForm());};}
 }
 public static partial class TakePreparationR45 {
  public static string LogFor(Montage m,MediaBlock b){return Path.ChangeExtension(Store934.MediaPath(m.Folder,string.IsNullOrEmpty(b.RawFile)?b.File:b.RawFile),".ukd");}
  static double D(string s){return double.Parse(s,CultureInfo.InvariantCulture);}
  static IEnumerable<string[]> Csv(string p){return File.Exists(p)?File.ReadLines(p).Skip(1).Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Split(',')):Enumerable.Empty<string[]>();}
  public static Montage Load(string root,bool fourBars=true){
   root=Path.GetFullPath(root);if(Path.GetFileName(root).StartsWith("Segment_"))root=Path.GetDirectoryName(root);
   string file=Path.Combine(root,"Montage.synkoz.json");if(!File.Exists(file))throw new IOException("Montage.synkoz.json manquant : les pistes originales ne peuvent pas être identifiées avec certitude.");
   var m=Montage.Load(root);bool historical=false;
   bool rebuild=m.Warnings.Any(w=>w.StartsWith("Ancienne prise : origines reconstruites"));
   if(rebuild){m.Blocks.Clear();m.Notes.Clear();m.CC.Clear();m.Programs940.Clear();m.Triggers.Clear();m.Beats.Clear();m.Duration=0;m.Warnings.Clear();}
   foreach(string segment in Directory.GetDirectories(root,"Segment_*").OrderBy(x=>x)){
    int number;if(!int.TryParse(Path.GetFileName(segment).Substring(8),out number))continue;
    if(m.Blocks.Any(b=>b.Segment==number&&!m.Tracks[b.Track].Midi945)&&!m.Warnings.Any(w=>w.StartsWith("Ancienne prise : origines reconstruites")))continue;

    string metadata=Path.Combine(segment,"Reprise.json");SegmentStampR45 stamp;
    if(File.Exists(metadata))stamp=Store934.Load<SegmentStampR45>(metadata);else {stamp=Legacy(segment,m,fourBars);historical=true;}
    Append(m,segment,number,stamp);
   }
   if(historical)m.Warnings.Add("Ancienne prise : origines reconstruites depuis les journaux disponibles. Le départ Raspberry écran et la fin sont estimés depuis l'arrêt MIDI ; les pauses manuelles et affectations MIDI absentes des journaux ne peuvent pas être retrouvées exactement. Vérifie le calage avant le montage final.");
   if(m.Blocks.Count==0)throw new IOException("Aucun intervalle de prise reconstructible.");
   foreach(string log in m.Blocks.Where(b=>PicranR45.Is(m.Tracks[b.Track])).Select(b=>LogFor(m,b)).Distinct())if(File.Exists(log)&&File.ReadLines(log).Any(line=>line.Any(ch=>ch>0&&ch<8)))m.Warnings.Add("Caractères dynamiques anciens : certains dessins CGRAM ne sont pas présents dans "+Path.GetFileName(log)+". Les notes musicales sont recalculables ; les courbes/flèches non enregistrées ne peuvent pas être restituées fidèlement.");
   return m;
  }
  static SegmentStampR45 Legacy(string dir,Montage m,bool fourBars){
   var rows=Csv(Path.Combine(dir,"Horloge_brute.csv")).Where(x=>x.Length>=6).ToArray();
   var start=rows.FirstOrDefault(x=>x[2]=="2");if(fourBars||start==null){var bars=rows.Where(x=>x[2]=="0"&&uint.Parse(x[1])%1536==0).GroupBy(x=>x[1]).Select(x=>x.First()).ToArray();start=LegacyStartR46(rows,fourBars);m.Warnings.Add("Ancienne prise : départ choisi "+(fourBars?"après quatre mesures":"au premier début de mesure")+" dans "+Path.GetFileName(dir)+". Ce choix est modifiable avant le calcul.");}if(start==null)throw new IOException("Départ musical absent : impossible de reconstruire automatiquement la découpe de "+Path.GetFileName(dir)+".");
   var stop=rows.LastOrDefault(x=>x[2]=="3");if(stop==null)throw new IOException("Arrêt musical absent : impossible de reconstruire automatiquement la découpe.");
   var stamp=new SegmentStampR45{Stop=D(stop[4]),TrimPreroll=fourBars};stamp.Ranges.Add(new RangeStampR45{Begin=D(start[4]),End=D(stop[4]),Tick=uint.Parse(start[1])});
   foreach(var row in rows.Where(x=>x[2]=="0"||x[2]=="2"))stamp.Marks.Add(new ClockMark{Tick=uint.Parse(row[1]),Time=D(row[4])});
   if(rows.Any(x=>x[5]!="0"))m.Warnings.Add("Pertes MIDI signalées dans "+Path.GetFileName(dir)+" ; certains événements ne peuvent pas être récupérés.");
   foreach(var row in Csv(Path.Combine(dir,"Notes_brutes.csv")).Where(x=>x.Length>=9))stamp.Notes.Add(new NoteEvent{Time=D(row[3]),On=row[4]!="0",Note=int.Parse(row[5]),Velocity=int.Parse(row[6]),Channel=int.Parse(row[7])});
   foreach(var row in Csv(Path.Combine(dir,"CC_bruts.csv")).Where(x=>x.Length>=8))stamp.CC.Add(new Cc936{Time=D(row[3]),Channel=int.Parse(row[4]),Number=int.Parse(row[5]),Value=int.Parse(row[6])});
   for(int i=0;i<m.Tracks.Count;i++){
    Track track=m.Tracks[i];if(track.Midi945||track.MontageTbo15)continue;
    var candidates=Directory.GetFiles(dir,"Piste_"+(i+1).ToString("D2")+"_*_brut.*").Where(p=>PicranR45.Is(track)?p.EndsWith(".ukd",StringComparison.OrdinalIgnoreCase):new[]{".mp4",".mp3",".wav"}.Contains(Path.GetExtension(p).ToLowerInvariant())).ToArray();
    if(candidates.Length==0)continue;if(candidates.Length!=1)throw new IOException("Plusieurs bruts pour la piste "+(i+1)+" ; choix ambigu.");
    string media=candidates[0];double origin;
    if(PicranR45.Is(track)){origin=stamp.Stop-Recording.Duration(media)/1000.0;media=PicranR45.Output(media);}
    else if(File.Exists(media+".timing.json")){var timing=Store934.Load<Dictionary<string,object>>(media+".timing.json");origin=Android936.Origin((Dictionary<string,object>)timing["start"],Convert.ToDouble(timing["phoneToPcEpoch"],CultureInfo.InvariantCulture));}
    else{var text=File.Exists(media+".log")?File.ReadAllText(media+".log"):"";var match=Regex.Match(text,@"start: ([0-9]+\.[0-9]+)");if(!match.Success)throw new IOException("Origine temporelle manquante : "+Path.GetFileName(media));origin=D(match.Groups[1].Value);}
    stamp.Sources.Add(new SourceStampR45{Track=i,File=Path.GetFileName(media),VideoOrigin=track.Video==null?(double?)null:origin,AudioOrigin=Engine.HasAudio(track)?(double?)origin:null});
   }return stamp;
  }
  static void Append(Montage m,string dir,int number,SegmentStampR45 stamp){
   foreach(var range in stamp.Ranges){double length=range.End-range.Begin;if(length<=0)continue;double at=m.Duration;
    foreach(var source in stamp.Sources){if(source.Track<0||source.Track>=m.Tracks.Count)throw new IOException("Indice de piste invalide.");var track=m.Tracks[source.Track];string path=Store934.MediaPath(dir,source.File);bool picran=PicranR45.Is(track);double duration;
     if(picran){string log=Path.ChangeExtension(path,".ukd");if(!File.Exists(log))continue;duration=Recording.Duration(log)/1000.0;path=PicranR45.Output(log);}
     else {if(!File.Exists(path))continue;duration=Engine.ProbeMedia(path).Duration;}
     string relative=path.Substring(m.Folder.TrimEnd(Path.DirectorySeparatorChar).Length+1);
     m.Blocks.Add(new MediaBlock{TrimPreroll23=stamp.TrimPreroll,Track=source.Track,Segment=number,File=relative,RawFile=relative,RawDuration=duration,RawVideoZero=source.VideoOrigin.HasValue?(double?)(range.Begin-source.VideoOrigin.Value):null,RawAudioZero=source.AudioOrigin.HasValue?(double?)(range.Begin-source.AudioOrigin.Value):null,Start=at,Duration=length,Video=track.Video!=null,Audio=Engine.HasAudio(track),Issue=picran&&!File.Exists(path)?"Raspberry écran à calculer":null,QualityR6=picran&&!File.Exists(path)?1:0});
    }
    m.Transport81.AddRange(Transport81.Range(stamp.TransportEvents81,stamp.TransportR62,range.Begin,range.End,at));m.Notes.AddRange(Cuts934.Notes(stamp.Notes,range.Begin,range.End,at));
    foreach(var cc in stamp.CC.Where(x=>x.Time<range.Begin).GroupBy(x=>(x.Track940+1)*2048+x.Channel*128+x.Number).Select(g=>g.Last()).Concat(stamp.CC.Where(x=>x.Time>=range.Begin&&x.Time<range.End)))m.CC.Add(new Cc936{Time=at+Math.Max(0,cc.Time-range.Begin),Channel=cc.Channel,Number=cc.Number,Value=cc.Value,Track940=cc.Track940,Output54=cc.Output54});
    foreach(var pg in stamp.Programs.Where(x=>x.Time>=range.Begin&&x.Time<range.End))m.Programs940.Add(new Program940{Time=at+pg.Time-range.Begin,Channel=pg.Channel,Value=pg.Value,Track940=pg.Track940,Output54=pg.Output54});
    m.Triggers.AddRange(stamp.Notes.Where(n=>n.On&&n.Velocity>0&&n.Time>=range.Begin&&n.Time<range.End).Select(n=>new Trigger936{Time=at+n.Time-range.Begin,Channel=n.Channel,Note=n.Note,VelocityA01=n.Velocity,Track940=n.Track940,Delay07=n.Delay07,Repeat07=n.Repeat07,Output54=n.Output54,Origin54=n.Origin54}));
    double beat=m.Beats.Count==0?0:m.Beats.Last().Beat;var marks=stamp.Marks.Where(x=>x.Time>=range.Begin&&x.Time<=range.End).OrderBy(x=>x.Time).ToArray();foreach(var mark in marks)m.Beats.Add(new Beat936{Time=at+mark.Time-range.Begin,Beat=beat+((long)mark.Tick-range.Tick)/384.0});if(marks.Length>1){var a=marks[marks.Length-2];var z=marks.Last();if(z.Time>a.Time)m.Beats.Add(new Beat936{Time=at+length,Beat=beat+((long)z.Tick-range.Tick)/384.0+(range.End-z.Time)*((long)z.Tick-a.Tick)/384.0/(z.Time-a.Time)});}
    m.Duration+=length;if(!stamp.InternalSyncR06||m.Notes.Count+m.CC.Count+m.Programs940.Count+m.Triggers.Count>0||m.Tracks.Any(t=>t.Midi945))MidiBlocks945.CaptureSegment(m,at,length);
   }
  }
  public static int Run(Montage m,Dictionary<int,int> selected,bool cuts,CancellationToken cancel,Action<string,int> progress){foreach(var kv in selected)m.Tracks[kv.Key].PicranFpsR45=kv.Value;var tracks=new HashSet<int>(selected.Keys);if(cuts)foreach(var b in m.Blocks.Where(b=>!string.IsNullOrEmpty(b.File)))tracks.Add(b.Track);PreparationR46.Run(m,m.Folder,tracks,cuts,cancel,(i,n,p)=>progress(n,p));return selected.Count;}
 }
}
