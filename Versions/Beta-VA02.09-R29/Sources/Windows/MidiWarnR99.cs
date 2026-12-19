using System;using System.Collections.Generic;using System.Drawing;using System.Windows.Forms;
namespace Synkoz {
 internal sealed partial class CompositionLiveR60 {
  readonly Timer midiWarnTimerR99=new Timer{Interval=400};
  DateTime midiWarnUntilR99;bool midiWarnVisibleR99,midiWarnHookedR99;
  readonly Dictionary<string,int> transportLastR99=new Dictionary<string,int>();
  void HookMidiWarnR99(){
   if(midiWarnHookedR99)return;
   midiWarnHookedR99=true;
   result.Paint+=delegate(object s,PaintEventArgs e){if(DateTime.UtcNow>=midiWarnUntilR99||!midiWarnVisibleR99)return;DrawMidiWarnR99(e.Graphics,result.ClientRectangle);};
   midiWarnTimerR99.Tick+=delegate{
    midiWarnVisibleR99=!midiWarnVisibleR99;
    if(DateTime.UtcNow>=midiWarnUntilR99){midiWarnTimerR99.Stop();midiWarnVisibleR99=false;}
    result.Invalidate();
   };
   Disposed+=delegate{midiWarnTimerR99.Stop();midiWarnTimerR99.Dispose();};
  }
  // La lecture et l'enregistrement continuent ; le logo clignote dix secondes.
  internal void WarnMidiR99(string reason){
   midiWarnUntilR99=DateTime.UtcNow.AddSeconds(10);
   midiWarnVisibleR99=true;
   HookMidiWarnR99();
   if(!midiWarnTimerR99.Enabled)midiWarnTimerR99.Start();
   bool busy=!string.IsNullOrEmpty(reason)&&reason.IndexOf("occupé",StringComparison.OrdinalIgnoreCase)>=0;
   ShowNoticeR82(busy?"Port MIDI occupé — lecture sans contrôleur. Snkoz réessaiera automatiquement dès qu’il sera libéré.":"Contrôleur MIDI indisponible — lecture sans contrôleur. Snkoz réessaiera automatiquement.");
   result.Invalidate();
  }
  internal bool MidiWarnActiveR99{get{return DateTime.UtcNow<midiWarnUntilR99;}}
  static void DrawMidiWarnR99(Graphics g,Rectangle area){
   int size=Math.Min(120,Math.Max(64,Math.Min(area.Width,area.Height)/4));
   int x=area.Left+(area.Width-size)/2,y=area.Top+(area.Height-size)/2;
   using(var back=new SolidBrush(Color.FromArgb(150,0,0,0)))g.FillEllipse(back,x,y,size,size);
   using(var white=new Pen(Color.White,Math.Max(2,size/28f)))using(var red=new Pen(Color.Red,Math.Max(4,size/12f))){
    int inset=size/5;var circle=new Rectangle(x+inset,y+inset,size-2*inset,size-2*inset);
    g.DrawEllipse(white,circle);
    int dot=Math.Max(3,size/13);
    for(int i=0;i<5;i++){
     double angle=(i*72+90)*Math.PI/180;
     int cx=(int)(circle.X+circle.Width/2.0+Math.Cos(angle)*circle.Width*0.28);
     int cy=(int)(circle.Y+circle.Height/2.0-Math.Sin(angle)*circle.Height*0.28);
     g.FillEllipse(Brushes.White,cx-dot/2,cy-dot/2,dot,dot);
    }
    g.DrawLine(red,x+size/7,y+size/7,x+size-size/7,y+size-size/7);
   }
  }
  bool TryTransportR99(int ch,int cc,int value){
   string action;
   if(!TransportMidiR99.Match(composition,ch,cc,out action))return false;
   int last;
   transportLastR99.TryGetValue(action,out last);
   transportLastR99[action]=value;
   if(value>=64&&last<64)RunTransportR99(action);
   return true;
  }
  void RunTransportR99(string action){
   if(string.IsNullOrEmpty(action))return;
   if(action=="Lecture"){if(playing)Pause(true);else Start(modeR67>0&&!PlaybackOnlyR86);return;}
   if(action=="Stop"){if(playing||recording||modeR67>0)Pause();return;}
   if(action=="REC"){ArmRecordR67();return;}if(action=="Pause"){if(playing)Pause(true);return;}if(action=="Coupure"){CutHereR96();return;}if(action=="Bloc précédent"){SeekBlockR96(-1);return;}if(action=="Bloc suivant"){SeekBlockR96(1);return;}if(action=="Fixer CC"){SnapR90();return;}
   int direction=action=="Retour"?-1:action=="Avance"?1:0;
   if(direction==0)return;
   double originBeat=MusicalTimeR11.Beat(model,begin);
   double current=MusicalTimeR11.Beat(model,Position)-originBeat;
   double bar=Math.Floor(current/4+1e-9);
   double target=MusicalTimeR11.Time(model,originBeat+(bar+direction)*4);
   Seek(Math.Max(begin,Math.Min(end-.001,target)));
  }
 }
}
