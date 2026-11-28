using System;using System.IO;using System.Text;using System.Linq;using System.Collections.Concurrent;using System.Runtime.InteropServices;using System.Threading;using System.Threading.Tasks;using System.Windows.Forms;using System.Drawing;
namespace Synkoz {
 internal sealed class GmSynth204:IDisposable {
  [DllImport("SnkozGm204.dll",CallingConvention=CallingConvention.Cdecl,CharSet=CharSet.Ansi)]static extern IntPtr gm_create204(string path);
  [DllImport("SnkozGm204.dll",CallingConvention=CallingConvention.Cdecl)]static extern void gm_destroy204(IntPtr p);
  [DllImport("SnkozGm204.dll",CallingConvention=CallingConvention.Cdecl)]static extern void gm_panic204(IntPtr p);
  [DllImport("SnkozGm204.dll",CallingConvention=CallingConvention.Cdecl)]static extern int gm_midi204(IntPtr p,int s,int a,int b);
  [DllImport("SnkozGm204.dll",CallingConvention=CallingConvention.Cdecl)]static extern int gm_render204(IntPtr p,[Out]short[] pcm,int frames);
  [DllImport("SnkozGm204.dll",CallingConvention=CallingConvention.Cdecl)]static extern int gm_voices204(IntPtr p);
  IntPtr font;internal GmSynth204(string path){font=gm_create204(path);if(font==IntPtr.Zero)throw new IOException("Banque GM illisible : "+path);}
  internal void Midi(int s,int a,int b){if(gm_midi204(font,s,a,b)==0)throw new IOException("GM : événement refusé (voix ou programme).");}
  internal void Panic(){gm_panic204(font);}internal int Voices{get{return gm_voices204(font);}}
  internal short[] Render(int frames){var pcm=new short[frames*2];Render(pcm);return pcm;}
  internal void Render(short[] pcm){if(pcm==null||pcm.Length%2!=0||gm_render204(font,pcm,pcm.Length/2)==0)throw new IOException("GM : rendu refusé.");}
  public void Dispose(){if(font!=IntPtr.Zero){gm_destroy204(font);font=IntPtr.Zero;}}
 }
 // One audio thread owns the synthesizer and waveOut. MIDI never waits on WinForms.
 internal sealed class GmClient204:IDisposable {
  readonly ConcurrentQueue<string> events=new ConcurrentQueue<string>();readonly object gate=new object();readonly Action<string> send;readonly string bank,output;readonly CancellationTokenSource cancel=new CancellationTokenSource();
  Thread worker;Task sender;readonly int bufferFrames;internal readonly GmAudioStatsR1 Audio=new GmAudioStatsR1();uint next;bool synchronized;ushort parts,enabled;readonly short[] ring=new short[2048];long written;uint? request;public volatile string Status="Démarrage GM…";public volatile bool Running;
  internal GmClient204(string path,string device,Action<string> writer):this(path,device,writer,882){}
  internal GmClient204(string path,string device,Action<string> writer,int frames){bank=path;output=device;send=writer;bufferFrames=frames;worker=new Thread(Run){IsBackground=true,Name="Snkoz GM audio",Priority=ThreadPriority.AboveNormal};worker.Start();}
  internal bool Accept(string line){
   // The existing Tee boot log can leave an unterminated "Initialisation Neo"
   // prefix before the first GM session reply. Accept only its strict reset frame.
   if(line.StartsWith("Initialisation Neo ",StringComparison.Ordinal)){int at=line.IndexOf("GM204,R,",StringComparison.Ordinal);if(at>=0)line=line.Substring(at);}
   if(line.StartsWith("GMA204,REQ,")){uint id;if(uint.TryParse(line.Substring(11),out id))lock(gate)request=id;return true;}
   if(!line.StartsWith("GM204,"))return false;
   if(events.Count>=2048){Status="GM interrompu : réception saturée";cancel.Cancel();LogR9.Write(Status);return true;}events.Enqueue(line);return true;
  }
  internal static uint Hash(short[] samples){uint h=2166136261;unchecked{foreach(short sample in samples){h=(h^(byte)sample)*16777619;h=(h^(byte)(sample>>8))*16777619;}}return h;}
  internal static string[] Pack(uint id,short[] pcm){if(pcm.Length!=1024)throw new ArgumentException("1024 samples");string hash=Hash(pcm).ToString("X8");var packets=new string[8];for(int part=0;part<8;part++){var text=new StringBuilder("GMA204,"+id+","+part+","+hash+",");for(int i=0;i<128;i++)text.Append(((ushort)pcm[part*128+i]).ToString("X4"));packets[part]=text.ToString();}return packets;}
  internal void Process(GmSynth204 synth,string line){
   string[] p=line.Split(',');uint seq;if(p.Length<3||!uint.TryParse(p[2],out seq))throw new IOException("Paquet GM invalide.");
   if(p[1]=="R"){
    ushort a,b;if(p.Length!=6||!ushort.TryParse(p[3],out a)||!ushort.TryParse(p[4],out b)||p[5].Length!=32)throw new IOException("Configuration GM invalide.");
    synth.Panic();parts=a;enabled=b;for(int c=0;c<16;c++){int pc=Convert.ToInt32(p[5].Substring(c*2,2),16);if(pc>127)throw new IOException("Programme GM invalide.");synth.Midi(192|c,pc,0);}synchronized=true;next=unchecked(seq+1);Status="GM prêt · "+Count(parts&enabled)+" parties";return;
   }
   if((p[1]!="M"&&p[1]!="C")||p.Length!=6)return;
   if(!synchronized||seq!=next){synth.Panic();synchronized=false;throw new IOException("GM interrompu : événement MIDI manquant. Réactive GM PC.");}
   next=unchecked(seq+1);int s=int.Parse(p[3]),n=int.Parse(p[4]),v=int.Parse(p[5]);
   if(p[1]=="C"){if(s<0||s>15||n<0||n>127||v<0||v>1)throw new IOException("Partie GM invalide.");synth.Midi(176|s,64,0);synth.Midi(176|s,120,0);parts|=(ushort)(1<<s);if(v==1)enabled|=(ushort)(1<<s);else enabled&=(ushort)~(1<<s);synth.Midi(192|s,n,0);Status="GM prêt · "+Count(parts&enabled)+" parties";return;}
   if(s<128||s>239||n<0||n>127||v<0||v>127)throw new IOException("Événement GM invalide.");if((parts&enabled&(1<<(s&15)))!=0)synth.Midi(s,n,v);
  }
  static int Count(int mask){int n=0;while(mask!=0){n+=mask&1;mask>>=1;}return n;}
  void Run(){try{using(var synth=new GmSynth204(bank))using(var priority=new GmPriorityR1(Audio))using(var wave=new GmWave204(output,bufferFrames,Audio)){
    Running=true;Status="GM chargé · connexion au Tee…";sender=Task.Run((Action)SendLoop);var pcm=new short[wave.Frames*2];
    while(!cancel.IsCancellationRequested){
     wave.Wait(cancel.Token);long refill=System.Diagnostics.Stopwatch.GetTimestamp();
     string line;for(int k=0;k<512&&events.TryDequeue(out line);k++)Process(synth,line);
     synth.Render(pcm);lock(gate){for(int i=0;i<wave.Frames;i++){ring[written++&2047]=(short)(((int)pcm[i*2]+pcm[i*2+1])/2);}}
     wave.Submit(pcm);Audio.Refill(System.Diagnostics.Stopwatch.GetTimestamp()-refill);
    }
    synth.Panic();
   }}catch(OperationCanceledException){}catch(Exception ex){Status=ex.Message;LogR9.Write("GM PC : "+ex);}finally{Running=false;cancel.Cancel();if(sender!=null)sender.Wait(1500);LogR9.Write("GM AUDIO : frames="+Audio.SubmittedFrames+", ruptures="+Audio.Underruns+", refill_max_us="+Audio.MaxRefillUs+", mmcss="+Audio.Mmcss);try{send("GMPC204,OFF");}catch(Exception ex){LogR9.Write("Arrêt GM PC : "+ex.Message);}}}
  void SendLoop(){try{send("GMPC204,START");long heartbeat=0,reported=0;while(!cancel.IsCancellationRequested){long now=(uint)Environment.TickCount;if(now-heartbeat>=500){send("GMPC204,ON");heartbeat=now;}
    long drops=Interlocked.Read(ref Audio.Underruns);if(drops!=reported){LogR9.Write("GM AUDIO : réserve épuisée, ruptures="+drops);reported=drops;}
    uint? id=null;short[] window=null;lock(gate){if(request.HasValue&&written>=1024){id=request;request=null;window=new short[1024];for(int i=0;i<1024;i++)window[i]=ring[(written-1024+i)&2047];}}
    if(id.HasValue)foreach(string packet in Pack(id.Value,window)){cancel.Token.ThrowIfCancellationRequested();send(packet);}Thread.Sleep(5);
   }}catch(OperationCanceledException){}catch(Exception ex){Status=ex.Message;LogR9.Write("Retour audio Tee : "+ex);cancel.Cancel();}}
  public void Dispose(){cancel.Cancel();if(worker!=null&&!worker.Join(2500))LogR9.Write("GM PC : arrêt audio encore en cours.");}
 }
}
namespace UrbanKaoz.DisplayRecorder {
 internal sealed partial class MainForm {
  Synkoz.GmClient204 gmClient204;Form gmForm204;readonly object serialWrite204=new object();
  bool GmFast204(string line){var client=gmClient204;return client!=null&&client.Accept(line);}
  void StopGm204(){var old=gmClient204;gmClient204=null;if(old!=null)old.Dispose();}
  void OpenGm204(){if(gmForm204!=null){gmForm204.Activate();return;}
   var f=new Form{Text="GM — Snkoz",ClientSize=new Size(580,285),StartPosition=FormStartPosition.CenterParent,Font=Font};gmForm204=f;
   var panel=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(12)};f.Controls.Add(panel);
   panel.Controls.Add(new Label{Text="Sortie audio GM",AutoSize=true});var devices=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=550};devices.Items.AddRange(Synkoz.GmWave204.Outputs());if(devices.Items.Count>0){devices.SelectedIndex=0;for(int i=0;i<devices.Items.Count;i++)if(devices.Items[i].ToString().IndexOf("U46",StringComparison.OrdinalIgnoreCase)>=0){devices.SelectedIndex=i;break;}}panel.Controls.Add(devices);
   panel.Controls.Add(new Label{Text="Marge de stabilité audio (plus de marge = plus de latence)",AutoSize=true});var reserve=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=550};reserve.Items.AddRange(new object[]{"Réactif · réserve 60 ms","Standard · réserve 120 ms","Robuste · réserve 240 ms"});reserve.SelectedIndex=1;panel.Controls.Add(reserve);
   var actions=new FlowLayoutPanel{Width=550,Height=40};panel.Controls.Add(actions);var statusGm=new Label{Text="GM PC arrêté",AutoSize=true,MaximumSize=new Size(550,60)};panel.Controls.Add(statusGm);
   Add(actions,"Activer GM PC",()=>{if(!ready){statusGm.Text="Connecte le Tee avant d’activer le GM.";return;}if(devices.SelectedItem==null)return;StopGm204();gmClient204=new Synkoz.GmClient204(Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"../Assets/GM/TimGM6mb.sf2")),devices.SelectedItem.ToString(),Write,new[]{441,882,1764}[reserve.SelectedIndex]);});
   Add(actions,"Arrêter GM PC",()=>{StopGm204();statusGm.Text="GM PC arrêté";});Add(actions,"GM autonome Tee",()=>{StopGm204();if(ready)Write("GMTEE204");statusGm.Text="Synthèse sur Tee";});
   var refresh=new System.Windows.Forms.Timer{Interval=250};refresh.Tick+=delegate{if(gmClient204!=null)statusGm.Text=gmClient204.Status+" · "+gmClient204.Audio.Summary;devices.Enabled=reserve.Enabled=gmClient204==null;};refresh.Start();f.FormClosed+=delegate{refresh.Dispose();gmForm204=null;};f.Show(this);
  }
 }
}
