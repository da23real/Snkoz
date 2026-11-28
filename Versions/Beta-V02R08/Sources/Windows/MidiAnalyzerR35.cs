using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace Synkoz {
 internal sealed class MidiAnalyzerR35:UserControl {
  readonly Func<bool> ready;readonly Action<string> send;
  readonly ComboBox ports=new ComboBox{Width=100,DropDownStyle=ComboBoxStyle.DropDownList};
  readonly Button start=new Button{Text="Démarrer",AutoSize=true};
  readonly Label state=new Label{AutoSize=true,Text="Analyse arrêtée"};
  readonly AnalyzerPaneR35 tee=new AnalyzerPaneR35("Teensy · messages mis en file vers Raspberry MIDI Out"),pidi=new AnalyzerPaneR35("Raspberry MIDI Out · messages reçus de Teensy");
  readonly Timer timer=new Timer{Interval=100};SerialPort link;bool running;int heartbeat;
  readonly StringBuilder fragment=new StringBuilder();readonly object gate=new object();
  public MidiAnalyzerR35(Func<bool> isReady,Action<string> command){ready=isReady;send=command;Dock=DockStyle.Fill;
   var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=40};var scan=new Button{Text="Ports Raspberry MIDI Out",AutoSize=true};scan.Click+=delegate{Scan();};bar.Controls.AddRange(new Control[]{start,ports,scan,state});
   var split=new SplitContainer{Dock=DockStyle.Fill,Orientation=Orientation.Vertical};split.SizeChanged+=delegate{if(split.Width>300)split.SplitterDistance=split.Width/2;};split.Panel1.Controls.Add(tee);split.Panel2.Controls.Add(pidi);Controls.Add(split);Controls.Add(bar);
   start.Click+=delegate{if(running)Stop();else Start();};Scan();timer.Tick+=delegate{tee.Drain();pidi.Drain();if(running&&++heartbeat>=10){heartbeat=0;if(!ready()){Stop();return;}try{send("MA28,PING");link.WriteLine("MA28,PING");}catch(Exception ex){Fail(ex);}}};timer.Start();AnalyzerColorsR46.Apply(this);
  }
  void Scan(){if(running)return;var previous=ports.Text;ports.Items.Clear();ports.Items.AddRange(SerialPort.GetPortNames());if(ports.Items.Contains(previous))ports.Text=previous;else if(ports.Items.Contains("COM17"))ports.Text="COM17";}
  void Start(){if(!ready()){state.Text="Connecte Teensy avec la connexion Snkoz.";return;}if(string.IsNullOrEmpty(ports.Text)){state.Text="Choisis le port USB de Raspberry MIDI Out.";return;}
   try{link=new SerialPort(ports.Text,115200){DtrEnable=true,NewLine="\n",WriteTimeout=200};link.DataReceived+=Receive;link.Open();tee.Reset();pidi.Reset();running=true;link.WriteLine("MA28,ON");send("MA28,ON");start.Text="Arrêter";ports.Enabled=false;state.Text="Démarrage demandé · attente des confirmations";}catch(Exception ex){Fail(ex);}
  }
  void Stop(){if(running){try{if(ready())send("MA28,OFF");if(link!=null&&link.IsOpen)link.WriteLine("MA28,OFF");}catch(Exception ex){Log(ex);}}running=false;if(link!=null){link.DataReceived-=Receive;link.Dispose();link=null;}lock(gate)fragment.Clear();start.Text="Démarrer";ports.Enabled=true;state.Text="Analyse arrêtée · arrêt automatique matériel après 5 s sans liaison";}
  void Fail(Exception ex){Log(ex);Stop();state.Text="Analyse : "+ex.Message;}
  static void Log(Exception ex){try{var d=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Snkoz","Logs");Directory.CreateDirectory(d);File.AppendAllText(Path.Combine(d,"midi-analyser.log"),DateTime.Now.ToString("o")+" "+ex+Environment.NewLine);}catch{}}
  void Receive(object sender,SerialDataReceivedEventArgs e){try{string s=((SerialPort)sender).ReadExisting();lock(gate)foreach(char c in s){if(c=='\n'){pidi.Accept(fragment.ToString().TrimEnd('\r'));fragment.Clear();}else if(fragment.Length<2048)fragment.Append(c);}}catch(Exception ex){Log(ex);}}
  public bool Packet(string line){if(!line.StartsWith("MA28,"))return false;if(running)tee.Accept(line);return true;}
  protected override void Dispose(bool disposing){if(disposing){Stop();timer.Dispose();}base.Dispose(disposing);}
 }
 internal sealed class AnalyzerPaneR35:UserControl {
  readonly ConcurrentQueue<string> pending=new ConcurrentQueue<string>();readonly List<string> shown=new List<string>();long uiDrops,received;uint deviceDrops;
  readonly TextBox text=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Both,WordWrap=false,Font=new Font(FontFamily.GenericMonospace,9)};
  readonly Label status=new Label{Dock=DockStyle.Bottom,Height=30};readonly ComboBox port=new ComboBox{Width=80,DropDownStyle=ComboBoxStyle.DropDownList},channel=new ComboBox{Width=80,DropDownStyle=ComboBoxStyle.DropDownList};
  readonly CheckBox clock=new CheckBox{Text="Clock",AutoSize=true},notes=new CheckBox{Text="Notes",AutoSize=true,Checked=true},cc=new CheckBox{Text="CC",AutoSize=true,Checked=true},other=new CheckBox{Text="Autres",AutoSize=true,Checked=true};
  readonly NumericUpDown number=new NumericUpDown{Minimum=-1,Maximum=127,Value=-1,Width=55};bool confirmed;
  public AnalyzerPaneR35(string title){Dock=DockStyle.Fill;var bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true};bar.Controls.Add(new Label{Text=title,AutoSize=true});port.Items.Add("OUT tous");channel.Items.Add("CH tous");for(int i=1;i<=16;i++){channel.Items.Add("CH "+i);if(i<=8)port.Items.Add("OUT "+i);}port.SelectedIndex=channel.SelectedIndex=0;
   bar.Controls.AddRange(new Control[]{port,channel,clock,notes,cc,other,new Label{Text="CC n° (-1=tous)",AutoSize=true},number});Controls.Add(text);Controls.Add(status);Controls.Add(bar);
  }
  public void Reset(){string s;while(pending.TryDequeue(out s)){}shown.Clear();text.Clear();received=uiDrops=0;deviceDrops=0;confirmed=false;}
  public void Accept(string line){if(pending.Count>=4096){System.Threading.Interlocked.Increment(ref uiDrops);return;}pending.Enqueue(line);}
  internal static bool Parse(string line,out uint seq,out uint us,out int mask,out int s,out int a,out int b,out uint drops){seq=us=drops=0;mask=s=a=b=0;var p=line.Split(',');return p.Length==9&&p[0]=="MA28"&&p[1]=="E"&&uint.TryParse(p[2],out seq)&&uint.TryParse(p[3],out us)&&int.TryParse(p[4],out mask)&&int.TryParse(p[5],out s)&&int.TryParse(p[6],out a)&&int.TryParse(p[7],out b)&&uint.TryParse(p[8],out drops)&&mask>=0&&mask<=255&&s>=128&&s<=255&&a>=0&&a<128&&b>=0&&b<128;}
  public void Drain(){string line;bool changed=false;for(int i=0;i<1000&&pending.TryDequeue(out line);i++){
   if(line.StartsWith("MA28,STATE,1")){confirmed=true;continue;}uint seq,us,drops;int mask,s,a,b;if(!Parse(line,out seq,out us,out mask,out s,out a,out b,out drops))continue;received++;deviceDrops=drops;int kind=s&240,ch=(s&15)+1;
   if(s==248?!clock.Checked:(channel.SelectedIndex>0&&channel.SelectedIndex!=ch))continue;
   if(kind==128||kind==144){if(!notes.Checked)continue;}else if(kind==176){if(!cc.Checked||number.Value>=0&&a!=(int)number.Value)continue;}else if(s!=248&&!other.Checked)continue;
   for(int p=1;p<=8;p++)if((mask&(1<<(p-1)))!=0&&(port.SelectedIndex==0||port.SelectedIndex==p)){string type=s==248?"Clock":kind==144&&b>0?"NoteOn":kind==128||kind==144?"NoteOff":kind==176?"CC":kind==192?"PC":"0x"+s.ToString("X2");shown.Add(string.Format("{0,10} us #{1} OUT{2} CH{3} {4,-7} {5,3} {6,3}",us,seq,p,ch,type,a,b));changed=true;}
  }if(shown.Count>2000)shown.RemoveRange(0,shown.Count-2000);if(changed){text.Text=string.Join(Environment.NewLine,shown);text.SelectionStart=text.TextLength;text.ScrollToCaret();}status.Text=(confirmed?"Collecte confirmée":"En attente")+" · reçus "+received+" · pertes matériel "+deviceDrops+" / affichage "+uiDrops;}
 }
}
