using System;
using System.Diagnostics;
using System.Globalization;
namespace Synkoz {
 public sealed partial class SegmentStampR45 {public bool InternalSyncR06;public double CountdownSecondsR06;}
 // The UI drains scheduled events with their intended times, never the delayed timer time.
 // No MIDI device, output message, background task or automation publication is involved.
 internal sealed class InternalClockR06 {
  internal double Begin {get;private set;}
  internal bool Active {get;private set;}
  internal bool Started {get;private set;}
  double interval;long pulse;
  internal void Start(double begin,double bpm){
   if(double.IsNaN(begin)||double.IsInfinity(begin)||double.IsNaN(bpm)||double.IsInfinity(bpm)||bpm<30||bpm>300)throw new ArgumentOutOfRangeException("bpm");
   Begin=begin;interval=60/bpm/24;pulse=0;Started=false;Active=true;
  }
  internal void Drain(double now,Action<int,double> receive){
   if(!Active||now<Begin)return;
   if(!Started){Started=true;receive(0xFA,Begin);}
   while(Active){double at=Begin+pulse*interval;if(at>now)break;pulse++;receive(0xF8,at);}
  }
  internal void Stop(double now,Action<int,double> receive){if(!Active)return;Drain(now,receive);Active=false;if(Started)receive(0xFC,now);}
  internal void Reset(){Active=Started=false;pulse=0;}
 }
 public sealed partial class CapturePanel {
  readonly InternalClockR06 internalClockR06=new InternalClockR06();
  readonly Stopwatch internalWatchR06=new Stopwatch();double internalEpochR06;bool internalTakeR06;
  bool InternalModeR06 {get{return midiMode941.SelectedIndex==3;}}
  bool UseInternalR06 {get{return !latencyTakingA01&&(InternalModeR06||!Universal941&&!startTee.Checked&&!followTake23.Checked&&!waitTeeR62.Checked);}}
  double InternalNowR06(){return internalWatchR06.IsRunning?internalEpochR06+internalWatchR06.Elapsed.TotalSeconds:Engine.Epoch();}
  void BeginInternalR06(){
   internalEpochR06=Engine.Epoch();internalWatchR06.Restart();music=double.NaN;musicTick=midiTicks941=0;midiPlaying941=false;
   internalClockR06.Start(internalEpochR06+2,(double)bpm941.Value);
  }
  void AcceptInternalR06(int packet,double epoch){
   if(packet==0xFA){music=epoch;musicTick=0;status.Text="Enregistrement · synchro interne · début calé";}
   uint tick=midiTicks941;AcceptMidi941(packet,epoch);
   try{if(clockLog!=null)clockLog.WriteLine("0,"+tick+","+(packet==0xF8?0:packet==0xFA?2:3)+",0,"+epoch.ToString("F6",CultureInfo.InvariantCulture)+",0");}
   catch(Exception ex){clockIncomplete=true;LogR9.Write("Horloge interne : "+ex);}
  }
  void DrainInternalR06(double now){
   if(!internalTakeR06||!recording)return;
   internalClockR06.Drain(now,AcceptInternalR06);
   if(internalClockR06.Active&&!internalClockR06.Started)status.Text="Sources prêtes · départ commun dans "+Math.Max(1,Math.Ceiling(internalClockR06.Begin-now)).ToString("0")+" s";
  }
  void StopInternalR06(double now){internalClockR06.Stop(now,AcceptInternalR06);}
  bool CaptureMidiLaneR06(){return !internalTakeR06||project.Notes.Count+project.CC.Count+project.Programs940.Count+project.Triggers.Count>0||project.Tracks.Exists(t=>t.Midi945);}
  void LockInternalR06(){
   bool edit=CaptureEditableR30;
   startTee.Visible=!InternalModeR06;waitTeeR62.Visible=!InternalModeR06;
   foreach(var control in midiControlsR30){if(control==midiMode941||control==bpm941)continue;control.Visible=!InternalModeR06;}
   marker941.Visible=!InternalModeR06;
   if(InternalModeR06){startTee.Enabled=false;waitTeeR62.Enabled=false;followTake23.Enabled=false;}
   midiMode941.Width=145;
   midiMode941.ForeColor=System.Drawing.Color.Black;midiMode941.BackColor=System.Drawing.SystemColors.Window;
   tips.SetToolTip(midiMode941,"Synchro interne : sources prêtes, décompte de 2 s, puis début audio/vidéo calé automatiquement. Aucun appareil MIDI requis.");
  }
 }
}
