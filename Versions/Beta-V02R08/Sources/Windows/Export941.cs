using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Synkoz {
 public sealed class ExportOptions941:Form {
  public bool InsertR68,ReplaceR68,UsePreviewAudioR24;public bool LimitVideoR7=true;public int HeightChoice=720;public ExportEncoderR1 EncoderChoice=ExportEncoderR1.Automatique;
  public ExportOptions941(bool hardware=true,Montage model=null,bool videoR68=true){
   Text="Options d’export";ClientSize=new Size(620,505);
   var insertR68=new CheckBox{Text="Insérer le rendu sur une nouvelle piste",AutoSize=true,Left=20,Top=365};
   var replaceR68=new CheckBox{Text="Retirer les sources remplacées du montage (fichiers conservés)",AutoSize=true,Left=20,Top=395};
   insertR68.CheckedChanged+=delegate{InsertR68=insertR68.Checked;if(!InsertR68)replaceR68.Checked=false;};
   replaceR68.CheckedChanged+=delegate{ReplaceR68=replaceR68.Checked;if(ReplaceR68)insertR68.Checked=true;};
   insertR68.Visible=replaceR68.Visible=videoR68;Controls.Add(insertR68);Controls.Add(replaceR68);
   var audioMode=new Synkoz.ScrollComboR8{Left=150,Top=150,Width=300,DropDownStyle=ComboBoxStyle.DropDownList};
   audioMode.Items.AddRange(new object[]{"Mixage (pistes audio actives)","Audio de preview"});audioMode.SelectedIndex=0;
   audioMode.SelectedIndexChanged+=delegate{UsePreviewAudioR24=audioMode.SelectedIndex==1;};
   Controls.Add(new Label{Text="Audio exporté",Left=20,Top=154,Width=120});Controls.Add(audioMode);
   var audioSummary=new Label{Left=20,Top=275,Width=580,Height=78,ForeColor=Color.DarkBlue};Controls.Add(audioSummary);
   Action updateAudioSummary=delegate{if(model==null){audioSummary.Text="";return;}if(UsePreviewAudioR24){var choices=RenderAudioR24.Choices(model);audioSummary.Text=choices.Count==0?"Audio de preview : aucune piste sélectionnée — silence.":RenderAudioR24.Summary(model);}else audioSummary.Text="Mixage : pistes audio actives du montage, indépendamment de la sélection du preview.";};
   audioMode.SelectedIndexChanged+=delegate{updateAudioSummary();};updateAudioSummary();
   var limit=new CheckBox{Text="Arrêter le rendu à la fin des pistes vidéo",Checked=true,AutoSize=true,Left=20,Top=190};
   limit.CheckedChanged+=delegate{LimitVideoR7=limit.Checked;};Controls.Add(limit);
   Controls.Add(new Label{Text="L’audio qui dépasse le dernier bloc vidéo actif ne sera pas exporté.\nDécocher pour conserver la prolongation audio.",Left=20,Top=220,Width=480,Height=45});
   StartPosition=FormStartPosition.CenterParent;
   var quality=new Synkoz.ScrollComboR8{FormattingEnabled=true,Left=20,Top=20,Width=330,DropDownStyle=ComboBoxStyle.DropDownList};
   quality.Items.AddRange(new object[]{"144p","240p","360p","540p","720p","1080p","Originale"});quality.SelectedIndex=4;Controls.Add(quality);
   var encoder=new Synkoz.ScrollComboR8{FormattingEnabled=true,Left=20,Top=90,Width=390,DropDownStyle=ComboBoxStyle.DropDownList,Enabled=hardware};
   encoder.Items.AddRange(new object[]{"Automatique — NVIDIA si disponible","NVIDIA uniquement","Logiciel"});encoder.SelectedIndex=0;
   encoder.SelectedIndexChanged+=delegate{EncoderChoice=(ExportEncoderR1)encoder.SelectedIndex;};Controls.Add(encoder);
   Controls.Add(new Label{Text=hardware?"Automatique revient au logiciel si NVIDIA échoue.\nLe calcul des effets reste sur le processeur.":"Audio / transparence : encodage spécifique conservé.",Left=20,Top=125,Width=395,Height=22});
   var ok=new Button{Text="Exporter",Left=470,Top=455,Width=110};
   ok.Click+=delegate{HeightChoice=new[]{144,240,360,540,720,1080,0}[quality.SelectedIndex];DialogResult=DialogResult.OK;};Controls.Add(ok);
   Controls.Add(new Label{Text="Proportions conservées. Aucun agrandissement par piste.",Left=20,Top=55,Width=350});
  }
 }
 public sealed class RenderJob941:Form {
  readonly Label label=new Label{Dock=DockStyle.Top,Height=50};readonly ProgressBar progress=new ProgressBar{Dock=DockStyle.Top,Height=24};readonly CancellationTokenSource cancel=new CancellationTokenSource();readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer{Interval=160};public readonly PartialState942 Partial942=new PartialState942();int spin;string phase="Préparation";int percent;bool running=true,closeAfter;
  public RenderJob941(string title,bool allowPartial=true){Text=title;ClientSize=new Size(600,160);Controls.Add(progress);Controls.Add(label);var stop=new Button{Text="Abandonner le rendu",Dock=DockStyle.Bottom,Height=32};Controls.Add(stop);var keep=new Button{Text="Arrêter et conserver la partie rendue",Enabled=allowPartial,Dock=DockStyle.Bottom,Height=32};Controls.Add(keep);keep.Click+=delegate{if(!running)return;Partial942.Keep=true;cancel.Cancel();phase="Finalisation de la partie rendue…";keep.Enabled=stop.Enabled=false;};stop.Click+=delegate{if(!running){Close();return;}cancel.Cancel();phase="Annulation en cours";};timer.Tick+=delegate{label.Text=new[]{"◐","◓","◑","◒"}[spin++%4]+"  "+phase+" — "+percent+" %";};timer.Start();FormClosing+=delegate(object s,FormClosingEventArgs e){if(running){e.Cancel=true;closeAfter=true;cancel.Cancel();}};FormClosed+=delegate{timer.Dispose();cancel.Dispose();};}
  void Report(string text,int value){if(IsDisposed||!IsHandleCreated)return;BeginInvoke((Action)(()=>{phase=text;percent=value<0?0:Math.Max(percent,Math.Min(100,value));progress.Value=percent;}));}
  public bool CompleteR68;public string OutputR7;
  public async Task Run(Func<CancellationToken,Action<string,int>,Task> action){Show();bool success=false;try{await action(cancel.Token,Report);success=true;CompleteR68=true;if(!phase.StartsWith("Terminé"))phase="Terminé · "+phase;percent=progress.Value=100;}catch(PartialDone942 ex){phase=ex.Message;success=true;}catch(OperationCanceledException){phase=Partial942.Keep?"Arrêt : aucune partie finalisée disponible à conserver.":"Rendu abandonné";}catch(Exception ex){LogR9.Write(ex.ToString());phase="Échec : "+ex.GetBaseException().Message;}finally{running=false;timer.Stop();label.Text=(success?"Export terminé · ":"")+phase+" — "+percent+" %";if(success&&File.Exists(OutputR7)){var actions=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=34};foreach(bool directory in new[]{false,true}){bool openFolder=directory;var b=new Button{Text=directory?"Ouvrir le dossier":(Path.GetExtension(OutputR7).Equals(".mp4",StringComparison.OrdinalIgnoreCase)?"Ouvrir la vidéo":"Ouvrir le fichier"),AutoSize=true};b.Click+=delegate{try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(openFolder?Path.GetDirectoryName(OutputR7):OutputR7){UseShellExecute=true});}catch(Exception ex){LogR9.Write(ex.ToString());label.Text=ex.Message;}};actions.Controls.Add(b);}Height+=40;Controls.Add(actions);actions.BringToFront();}if(closeAfter)Close();}}
 }
 public static class Composite941 {
  static HashSet<string> CompositionSourcesR8(Montage m){return new HashSet<string>(m.Blocks.Where(b=>b.Fx939!=null&&b.Fx939.Graph15!=null).SelectMany(b=>b.Fx939.Graph15.Nodes).Where(n=>n.CompositionR21!=null).SelectMany(n=>n.CompositionR21.AllSourcesR24()).Select(n=>n.MediaTrack).Where(id=>!string.IsNullOrEmpty(id)));}
  static bool IsCompositionR8(Montage m,int track){return m.Blocks.Any(b=>b.Track==track&&b.Fx939!=null&&b.Fx939.Graph15!=null&&b.Fx939.Graph15.Nodes.Any(n=>n.Id==m.StudioModuleR49&&n.CompositionR21!=null));}
  public static double End944(Montage m){if(!m.Tracks.Any(t=>t.Video!=null))return m.Duration;var sources=CompositionSourcesR8(m);return Math.Min(m.Duration,m.Blocks.Where(b=>b.Video&&b.Track>=0&&b.Track<m.Tracks.Count&&m.Tracks[b.Track].Video!=null&&!m.Tracks[b.Track].Muted940&&!b.Muted940&&!sources.Contains(m.Tracks[b.Track].SourceKey15)).Select(b=>b.Start+b.Duration).DefaultIfEmpty(0).Max());}
  public static int[] Visible(Montage m,double time){
   Func<int,bool> active=i=>i>=0&&i<m.Tracks.Count&&m.Tracks[i].Video!=null&&!Mute940.VideoR21(m,i,time)&&m.Blocks.Any(b=>b.Track==i&&b.Video&&time>=b.Start&&time<b.Start+b.Duration);
   var sources=CompositionSourcesR8(m);
   var master=Enumerable.Range(0,m.Tracks.Count).Where(i=>active(i)&&IsCompositionR8(m,i)).ToArray();
   if(master.Length>0||m.Tracks.Any(t=>t.MontageTbo15)){
    var layers=Enumerable.Range(0,m.Tracks.Count).Where(i=>active(i)&&!master.Contains(i)&&!ToolMontageR78.HiddenSource(m,i,time)&&!CompositionIndependenceR64.IsSource(m,i)&&!sources.Contains(m.Tracks[i].SourceKey15)).ToList();
    layers.AddRange(master);
    return layers.ToArray();
   }
   var visible=new List<int>();for(int i=0;i<m.Tracks.Count;i++){var t=m.Tracks[i];if(!active(i))continue;visible.Add(i);if(!t.Fx.Graphic&&!m.Blocks.Any(b=>b.Track==i&&b.TransparentR7&&time>=b.Start&&time<b.Start+b.Duration))break;}return visible.ToArray();
  }
  static string F(double n){return n.ToString("F9",Engine.Inv);}
  public static void Export(Montage model,string output,int height,CancellationToken token,Action<string,int> report,string encoder="x264",bool usePreviewAudio=false){if(RemixModelR40.Explicit(model)){OrderR5.Export(model,output,height,token,report,false,encoder,usePreviewAudio);return;}var m=Engine.Snapshot936(model);RenderAudioR24.ConfigureExport(m,usePreviewAudio);m.Duration=m.LimitVideoR7?End944(m):m.Duration;if(m.Duration<=0)throw new Exception("Aucun bloc vidéo non muté à exporter.");foreach(var track in m.Tracks)track.Encoder=encoder;string full=Path.GetFullPath(output),root=Path.GetFullPath(m.Folder).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;if(full.StartsWith(root,StringComparison.OrdinalIgnoreCase)&&File.Exists(full))throw new Exception("Choisir un nouveau fichier pour préserver les médias de la prise.");if(m.Duration<=0)throw new Exception("Montage vide.");string work=Path.Combine(ProjectStorageR11.Cache(m,"Export"),".Snkoz_Montage_"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(work);try{
   int w=1280,h=720;for(int ti=0;ti<m.Tracks.Count;ti++){var track=m.Tracks[ti];if(track.Video==null||(m.Tracks.Any(t=>t.MontageTbo15)&&!track.MontageTbo15))continue;if(track.Fx.Graphic){w=track.Fx.CanvasWidth;h=track.Fx.CanvasHeight;}else{var source=m.Blocks.FirstOrDefault(b=>b.Track==ti&&b.Video&&!string.IsNullOrEmpty(b.File));if(source==null)continue;var info=Engine.ProbeMedia(Store934.MediaPath(m.Folder,source.File));if(!info.Video)continue;w=info.Width;h=info.Height;if(OrientationR2.Degrees(track)%180!=0){int swap=w;w=h;h=swap;}}break;}var frame43=ProjectFrameR43.Get(m);w=frame43.Width;h=frame43.Height;if(height>0&&h>height){w=(int)Math.Round(w*height/(double)h);h=height;}w=Math.Max(2,w+w%2);h=Math.Max(2,h+h%2);var cuts=m.Blocks.Where(b=>b.Video).SelectMany(b=>new[]{b.Start,b.Start+b.Duration}).Concat(new[]{0.0,m.Duration}).Where(x=>x>=0&&x<=m.Duration).Select(x=>Math.Min(m.Duration,Math.Ceiling(x*30-1e-8)/30)).Concat(Enumerable.Range(1,(int)(m.Duration/10)).Select(i=>i*10.0)).Distinct().OrderBy(x=>x).ToArray();var clips=new List<string>();
   for(int k=0;k+1<cuts.Length;k++){double a=cuts[k],len=cuts[k+1]-a;if(len<.0001)continue;token.ThrowIfCancellationRequested();var visible=Visible(m,a+Math.Min(len/2,.001));var rendered=new List<string>();
    for(int j=visible.Length-1;j>=0;j--){int track=visible[j];string path=Path.Combine(work,"layer_"+k+"_"+j+(m.Tracks[track].Fx.Graphic||m.Blocks.Any(b=>b.Track==track&&b.TransparentR7&&b.Start<a+len&&b.Start+b.Duration>a)?".mov":".mp4"));var snap=Engine.Snapshot936(m);snap.Tracks[track].Audio=null; // Final audio is mixed separately from all active audio tracks.
     Engine.Export936(snap,track,path,token,p=>report("Vidéo · piste "+(track+1),Math.Min(79,(int)(80*(a+len*((visible.Length-1-j)+p/100.0)/visible.Length)/m.Duration))),a,len,h);rendered.Add(path);}
    string clip=Path.Combine(work,"part"+k+".mp4");string args="-v error -y -f lavfi -i color=c=black:s="+w+"x"+h+":r=30 ";foreach(var path in rendered)args+="-i "+Engine.Q(path)+" ";var filters=new List<string>();string last="0:v";for(int j=0;j<rendered.Count;j++){filters.Add("["+(j+1)+":v]scale="+w+":"+h+":force_original_aspect_ratio=decrease,pad="+w+":"+h+":(ow-iw)/2:(oh-ih)/2:color=black@0,setsar=1[layer"+j+"]");filters.Add("["+last+"][layer"+j+"]overlay=0:0:shortest=1[v"+j+"]");last="v"+j;}
    if(filters.Count>0)args+="-filter_complex "+Engine.Q(string.Join(";",filters))+" -map ["+last+"] ";else args+="-map 0:v ";HardwareExportR1.Encode(args+"-an "+(encoder=="nvenc"?Engine.VideoEncoder(encoder,false):"-c:v libx264 -preset veryfast -crf 20 -pix_fmt yuv420p ")+"-t "+F(len)+" "+Engine.Q(clip),encoder,token);clips.Add(clip);foreach(var path in rendered)File.Delete(path);
   }
   report("Assemblage vidéo",80);string list=Path.Combine(work,"concat.txt"),video=Path.Combine(work,"video.mp4");File.WriteAllLines(list,clips.Select(f=>"file '"+Path.GetFileName(f)+"'"));RenderRangeR3.Run("-v error -y -f concat -safe 0 -i "+Engine.Q(list)+" -c copy "+Engine.Q(video),token);
   report(usePreviewAudio?"Audio du preview":"Mixage",85);string result=RenderRangeR3.ReferenceAudio(m,-1,video,work,0,m.Duration,token,!usePreviewAudio);token.ThrowIfCancellationRequested();File.Copy(result,output,true);report("Terminé",100);
  }catch(OperationCanceledException){if(PartialExport942.Keeping){report("Conservation des segments terminés et de leur audio…",0);PartialExport942.Composite(m,work,output);}throw;}finally{Directory.Delete(work,true);}}
 }
 public sealed partial class MontagePanel {
  async void ExportMontage941(){if(Current==null||occupied())return;using(var options=new ExportOptions941(true,Current)){if(options.ShowDialog(FindForm())!=DialogResult.OK)return;using(var d=new SaveFileDialog{AutoUpgradeEnabled=true,InitialDirectory=FoldersR2.Get("export"),Filter="Montage MP4|*.mp4",FileName="Montage.mp4",OverwritePrompt=true}){if(d.ShowDialog()!=DialogResult.OK)return;FoldersR2.Set("export",Path.GetDirectoryName(d.FileName));bool overwrite=File.Exists(d.FileName);var ownerR68=Current;var snap=Engine.Snapshot936(Current);RenderAudioR24.ConfigureExport(snap,options.UsePreviewAudioR24);snap.LimitVideoR7=options.LimitVideoR7;var replacement=new RenderReplaceR68(ownerR68,-1,0,options.LimitVideoR7?Composite941.End944(snap):snap.Duration,true,options.UsePreviewAudioR24);if(!VisualSourcesR64.Confirm(FindForm(),snap,-1,0,snap.Duration))return;var job=new RenderJob941("Export du montage — Snkoz",Current.OrderR5==null){OutputR7=d.FileName};await job.Run((token,report)=>Task.Run(()=>PartialExport942.Run(job.Partial942,()=>{job.Partial942.Composite=true;ExportFileR40.Render(d.FileName,overwrite,token,path=>HardwareExportR1.Montage(snap,path,options.HeightChoice,options.EncoderChoice,token,report,options.UsePreviewAudioR24));})));if(job.CompleteR68&&options.InsertR68){try{if(Current!=ownerR68)throw new Exception("Projet changé : rendu conservé, insertion automatique abandonnée.");Remember940(true);replacement.Apply(d.FileName,options.ReplaceR68);CloseDeletedR11();Render();}catch(Exception ex){LogR9.Write(ex.ToString());status.Text="Rendu terminé ; insertion : "+ex.Message;}}}}}
 }
}




