using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Synkoz {
 sealed class Player936:AxHost {
  double pendingPositionR66;bool pendingSeekR66;readonly System.Windows.Forms.Timer seekTimerR66=new System.Windows.Forms.Timer{Interval=15};
  public Player936():base("6BF52A52-394A-11D3-B153-00C04F79FAA6"){seekTimerR66.Tick+=delegate{if(IsDisposed){seekTimerR66.Stop();return;}if(PlayingR10){if(pendingSeekR66){dynamic p=GetOcx();p.controls.currentPosition=pendingPositionR66;pendingSeekR66=false;}seekTimerR66.Stop();}};}
  protected override void Dispose(bool disposing){if(disposing)seekTimerR66.Dispose();base.Dispose(disposing);}
  public void Open(string path){seekTimerR66.Stop();pendingPositionR66=0;pendingSeekR66=false;dynamic p=GetOcx();p.settings.autoStart=false;p.settings.mute=false;p.settings.volume=100;p.uiMode="none";p.stretchToFit=true;p.enableContextMenu=false;p.URL=path;p.uiMode="none";}
  internal bool ReadyR54{get{try{dynamic p=GetOcx();return p.currentMedia!=null&&!string.IsNullOrEmpty((string)p.currentMedia.sourceURL);}catch{return false;}}}
  internal void OpenPausedR54(string path){seekTimerR66.Stop();pendingPositionR66=0;pendingSeekR66=false;dynamic p=GetOcx();p.settings.autoStart=false;p.settings.mute=true;p.settings.volume=100;p.uiMode="none";p.stretchToFit=true;p.enableContextMenu=false;p.URL=path;}
  internal void MuteR54(bool mute){dynamic p=GetOcx();p.settings.mute=mute;}
  public bool PlayingR10{get{try{dynamic p=GetOcx();return (int)p.playState==3;}catch{return false;}}}
  internal double RateR62{get{dynamic p=GetOcx();return (double)p.settings.rate;}set{dynamic p=GetOcx();p.settings.rate=value;if(Math.Abs((double)p.settings.rate-value)>.01)throw new InvalidOperationException("Vitesse non prise en charge par le lecteur audio.");}}
  public void Play(){dynamic p=GetOcx();p.controls.play();if(pendingSeekR66)seekTimerR66.Start();}
  public void Pause(){seekTimerR66.Stop();dynamic p=GetOcx();p.controls.pause();}
  public double Position{get{try{dynamic p=GetOcx();return (double)p.controls.currentPosition;}catch{return 0;}}set{dynamic p=GetOcx();pendingPositionR66=Math.Max(0,value);pendingSeekR66=(int)p.openState!=13;p.controls.currentPosition=pendingPositionR66;if(pendingSeekR66&&PlayingR10)seekTimerR66.Start();}}
  public void Stop(){seekTimerR66.Stop();pendingSeekR66=false;try{dynamic p=GetOcx();p.controls.stop();p.close();}catch{}}
 }
 public sealed partial class Preview936:RememberFormR12 {
  Montage timingR11;Player936 player;readonly Label status=new Label(),time=new Label();readonly SeekBar942 seek=new SeekBar942();readonly Button play=new Synkoz.RoundedButtonR15{Text="▶ Lecture",AutoSize=true},pause=new Synkoz.RoundedButtonR15{Text="Ⅱ Pause",AutoSize=true},cancelButton=new Synkoz.RoundedButtonR15{Text="Annuler rendu",AutoSize=true};readonly System.Windows.Forms.Timer clock=new System.Windows.Forms.Timer{Interval=200};CancellationTokenSource cancellation;bool rendering,dragging,closeAfter;double duration,timelineOrigin;string folder;
  public Preview936(){RememberCommitR12=()=>ControlPlayer(()=>player.Pause());Text="Preview — Snkoz";UiR2.Fit(this,960,565);var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=4};layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,25));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,32));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,28));Controls.Add(layout);
   var host=new Panel{Dock=DockStyle.Fill,BackColor=Color.Black};layout.Controls.Add(host,0,0);try{player=new Player936{Dock=DockStyle.Fill};((ISupportInitialize)player).BeginInit();host.Controls.Add(player);((ISupportInitialize)player).EndInit();}catch(Exception ex){status.Text="Lecteur indisponible : "+ex.Message;Synkoz.ErrorR8.Show(this,ex.Message,"Erreur");}
   seek.Dock=DockStyle.Fill;seek.Minimum=0;seek.Maximum=10000;seek.TickStyle=TickStyle.None;seek.MouseDown+=delegate{dragging=true;Seek();};seek.MouseMove+=delegate(object s,MouseEventArgs e){if(dragging)Seek();};seek.MouseUp+=delegate{dragging=false;Seek();};layout.Controls.Add(seek,0,1);
   var buttons=new FlowLayoutPanel{Dock=DockStyle.Fill};play.Click+=delegate{ToggleR10();};pause.Click+=delegate{ControlPlayer(()=>player.Pause());};cancelButton.Click+=delegate{if(CancelCompositionR28!=null)CancelCompositionR28();else if(cancellation!=null)cancellation.Cancel();};buttons.Controls.AddRange(new Control[]{play,pause,cancelButton,time});time.AutoSize=true;time.Margin=new Padding(12,8,0,0);layout.Controls.Add(buttons,0,2);status.Dock=DockStyle.Fill;layout.Controls.Add(status,0,3);InitR9(layout,buttons);AutomationButtonR21(buttons);InitCutR14(buttons);InitStagesR9(host);InitKeysR10(buttons);SetReady(false);InitMidiOutputR52();
   Disposed+=delegate{modulationOutputR34.Dispose();};clock.Tick+=delegate{if(player==null||dragging)return;UpdatePlayR10();double position=player.Position;modulationOutputR34.Tick(timingR11,position+timelineOrigin,player.PlayingR10);if(externalLimitR21&&position>=duration){player.Pause();position=duration;}midiR9.Position(position+timelineOrigin);seek.Value=(int)Math.Max(0,Math.Min(10000,position/Math.Max(.001,duration)*10000));time.Text=MusicalTimeR11.Position(timingR11,position+timelineOrigin);};
   FormClosing+=delegate(object sender,FormClosingEventArgs e){if(rendering||savingR9){closeAfter=true;if(rendering)cancellation.Cancel();status.Text="Annulation en cours…";e.Cancel=true;}else{clock.Stop();midiPlaybackR52.Sync(null,0,false);if(player!=null)player.Stop();}};FormClosed+=delegate{clock.Dispose();if(cancellation!=null)cancellation.Dispose();Cleanup();};
  }
  void ControlPlayer(Action action){try{if(player!=null){action();SyncMidiOutputR52(true);}}catch(Exception ex){status.Text=ex.Message;Synkoz.ErrorR8.Show(this,ex.Message,"Erreur");}}
  void Seek(){ControlPlayer(()=>player.Position=duration*seek.Value/10000);midiR9.Position(timelineOrigin+duration*seek.Value/10000);}
  void SetReady(bool ready){play.Enabled=pause.Enabled=seek.Enabled=ready;cutR14.Enabled=ready&&CutAtR14!=null;saveR9.Enabled=ready&&File.Exists(renderedR9);cancelButton.Enabled=rendering;}
  void Cleanup(){if(CachedFolderR4()){folder=null;return;}if(folder!=null)try{Directory.Delete(folder,true);}catch{}folder=null;}
  public async void Render(Montage model,int track,double origin=0,double limit=-1,int height=540,bool referenceAudio=false){if(rendering||savingR9){status.Text="Une sauvegarde ou un rendu est en cours. Annuler avant de relancer.";return;}CacheTrackR28(model,track);externalLimitR21=false;AutomationModelR21=model;midiModelR52=PreviewAudioContextR23.Owner(model);rendering=true;while(stagesR9.Controls.Count>0)stagesR9.Controls[0].Dispose();stageRowsR9.Clear();stagesR9.Visible=true;renderedR9=null;closeAfter=false;clock.Stop();midiPlaybackR52.Sync(null,0,false);if(player!=null)player.Stop();SetReady(false);CancelStateR28(true);Cleanup();if(cancellation!=null)cancellation.Dispose();cancellation=new CancellationTokenSource();var token=cancellation.Token;var snapshot=Engine.Snapshot936(model);ProxyR29.Enable(snapshot,height);timingR11=snapshot;midiR9.LoadMidi(snapshot.Blocks.Count>0?MidiProjection942.Build(snapshot):snapshot);midiR9.Position(origin);timelineOrigin=origin;duration=limit<0?snapshot.Duration-origin:limit;
   folder=Path.Combine(ProjectStorageR11.Cache(snapshot,"Preview"),Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);var t=snapshot.Tracks[track];string path=Path.Combine(folder,"preview"+(t.Video!=null?".mp4":t.Format=="MP3"?".mp3":".wav"));Text="Preview — "+Sources936.Label(t);status.Text=limit<0?"Préparation de la piste complète…":"Préparation de l’extrait FX…";
   try{await PreviewWorkR28.Run(this,()=>{RenderStagesR9.Reset();RenderStagesR9.Reporter=StageR9;try{Engine.Export936(snapshot,track,path,token,null,origin,limit,height,true,true,true);}finally{RenderStagesR9.Reporter=null;}});token.ThrowIfCancellationRequested();if(IsDisposed)return;renderedR9=path;RememberR4();saveR9.Enabled=true;if(player==null)throw new Exception("Lecteur Windows Media absent. Le preview peut être sauvegardé.");midiStartingR52=true;player.Open(path);SetReady(true);player.Play();clock.Start();status.Text=origin<0?"Extrait commençant avant la mesure 1.":"Rendu terminé · lecture · temps de prise référencé au zéro musical.";}
   catch(Exception ex){status.Text=token.IsCancellationRequested?"Rendu annulé.":"Preview : "+ex.GetBaseException().Message;if(!token.IsCancellationRequested)Synkoz.ErrorR8.Show(this,ex.Message,"Erreur");rendering=false;Cleanup();ReopenR4(model);}finally{rendering=false;stagesR9.Visible=false;if(IsDisposed)Cleanup();else{CancelStateR28(false);if(closeAfter)Close();}}
  }
 }
}




