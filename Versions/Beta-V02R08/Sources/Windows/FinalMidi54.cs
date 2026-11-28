using System;using System.IO;using System.IO.Ports;using System.Text;using System.Threading.Tasks;using System.Windows.Forms;
namespace Synkoz {
public sealed partial class CapturePanel {
 readonly CheckBox finalOn54=new CheckBox{Text="Enregistrer Raspberry MIDI Out",AutoSize=true};
 readonly ComboBox finalPort54=new ComboBox{Width=100,DropDownStyle=ComboBoxStyle.DropDownList};
 readonly Timer finalTimer54=new Timer{Interval=20};SerialPort finalLink54;StreamWriter finalLog54;
 readonly StringBuilder finalBuffer54=new StringBuilder();double finalOffset54,finalRtt54=double.PositiveInfinity,finalProbe54,finalHeartbeat54;uint finalSeq54;bool finalReady54,finalEnded54,finalProbePending54;double finalEpoch54;
 readonly System.Collections.Generic.Dictionary<int,System.Collections.Generic.Queue<int>> finalHeld54=new System.Collections.Generic.Dictionary<int,System.Collections.Generic.Queue<int>>();
 void InitFinal54(){
  finalTimer54.Tick+=delegate{PumpFinal54();};finalTimer54.Start();Disposed+=delegate{CloseFinal54();finalTimer54.Dispose();};
 }
 async Task StartFinal54(){
  if(!finalOn54.Checked||Universal941)return;
  if(string.IsNullOrEmpty(finalPort54.Text))throw new InvalidOperationException("Choisis le port USB de Raspberry MIDI Out pour la prise MIDI finale.");
  finalEpoch54=Engine.Epoch()-Mono();finalProbePending54=false;finalLink54=new SerialPort(finalPort54.Text,115200){DtrEnable=true,NewLine="\n",WriteTimeout=200};finalLink54.Open();finalBuffer54.Clear();finalSeq54=0;finalReady54=finalEnded54=false;finalRtt54=double.PositiveInfinity;
  finalLog54=new StreamWriter(Path.Combine(folder,"Midi_final_Pidi.csv"),false,Encoding.UTF8);finalLog54.WriteLine("sequence,pidi_us,pc_epoch,sortie,piste,status,data1,data2,origine,pertes");
  finalHeld54.Clear();finalLink54.WriteLine("MF54,ON");double limit=Mono()+2;while(!finalReady54&&Mono()<limit){PumpFinal54();await Task.Delay(20);}if(!finalReady54)throw new InvalidOperationException("Raspberry MIDI Out ne confirme pas la prise MIDI finale (firmware VA01.54 requis).");
  for(int i=0;i<6;i++){if(!finalProbePending54){finalProbePending54=true;finalProbe54=Mono();finalLink54.WriteLine("MF54,PING");}await Task.Delay(100);PumpFinal54();}
  if(double.IsInfinity(finalRtt54))throw new InvalidOperationException("Synchronisation Raspberry MIDI Out absente.");finalHeartbeat54=Mono();
 }
 void PumpFinal54(){
  if(finalLink54==null)return;try{
   if(finalProbePending54&&Mono()-finalProbe54>3)throw new IOException("Raspberry MIDI Out ne répond plus à la prise MIDI finale.");string data=finalLink54.ReadExisting();foreach(char ch in data){if(ch=='\n'){FinalPacket54(finalBuffer54.ToString().TrimEnd('\r'),Mono());finalBuffer54.Clear();}else if(finalBuffer54.Length<512)finalBuffer54.Append(ch);else{clockIncomplete=true;finalBuffer54.Clear();}}
   if(!finalProbePending54&&Mono()-finalHeartbeat54>1){finalProbePending54=true;finalHeartbeat54=finalProbe54=Mono();finalLink54.WriteLine("MF54,PING");}
  }catch(Exception ex){clockIncomplete=true;LogFinal54(ex);CloseFinal54();status.Text="Prise MIDI Raspberry MIDI Out interrompue : "+ex.Message;}
 }
 void FinalPacket54(string line,double received){
  var p=line.Split(',');ulong us;if((p.Length==3||p.Length==4)&&p[0]=="MF54"&&(p[1]=="READY"||p[1]=="T")&&ulong.TryParse(p[2],out us)){
   if(p[1]=="READY")finalReady54=true;else {if(p.Length==4&&p[3]!="1"&&!finalEnded54)clockIncomplete=true;finalProbePending54=false;double rtt=received-finalProbe54;if(rtt>=0&&rtt<finalRtt54){finalRtt54=rtt;finalOffset54=(received+finalProbe54)/2-us/1000000.0;}}return;
  }
  if(p.Length==5&&p[0]=="MF54"&&p[1]=="END"){finalEnded54=true;uint end,dropped,left;if(!uint.TryParse(p[2],out end)||!uint.TryParse(p[3],out dropped)||!uint.TryParse(p[4],out left)||end!=finalSeq54||dropped!=0||left!=0)clockIncomplete=true;return;}
  uint seq,drops;int port,track,s,a,b,kind;if(p.Length!=11||p[0]!="MF54"||p[1]!="E"||!uint.TryParse(p[2],out seq)||!ulong.TryParse(p[3],out us)||!int.TryParse(p[4],out port)||!int.TryParse(p[5],out track)||!int.TryParse(p[6],out s)||!int.TryParse(p[7],out a)||!int.TryParse(p[8],out b)||!int.TryParse(p[9],out kind)||!uint.TryParse(p[10],out drops))return;
  if(seq!=finalSeq54+1||drops!=0)clockIncomplete=true;finalSeq54=seq;if(double.IsInfinity(finalRtt54))return;double epoch=us/1000000.0+finalOffset54+finalEpoch54;
  if(finalLog54!=null)finalLog54.WriteLine(seq+","+us+","+epoch.ToString("F6",Engine.Inv)+","+port+","+track+","+s+","+a+","+b+","+kind+","+drops);
  if(!recording||port<0||port>7||a<0||a>127||b<0||b>127)return;int source=track<16?track:-1;
  if((s&240)==128||(s&240)==144){int address=(port*16+(s&15))*128+a;System.Collections.Generic.Queue<int> held;if(!finalHeld54.TryGetValue(address,out held))finalHeld54[address]=held=new System.Collections.Generic.Queue<int>();bool on=(s&240)==144&&b!=0;if(on)held.Enqueue(source);else if(held.Count>0)source=held.Dequeue();notes.Add(new NoteEvent{Time=epoch,On=on,Note=a,Velocity=b,Channel=s&15,Track940=source,Output54=port,Origin54=kind});}
  else if((s&240)==176)cc936.Add(new Cc936{Time=epoch,Channel=s&15,Track940=source,Number=a,Value=b,Output54=port});
  else if((s&240)==192)programsTake940.Add(new Program940{Time=epoch,Channel=s&15,Track940=source,Value=a,Output54=port});
  if((s&240)==176&&(a==120||a==123)){int channel=port*16+(s&15);foreach(var pair in finalHeld54)if(pair.Key/128==channel)while(pair.Value.Count>0)notes.Add(new NoteEvent{Time=epoch,On=false,Note=pair.Key%128,Channel=s&15,Track940=pair.Value.Dequeue(),Output54=port,Origin54=kind});}
 }
 async Task StopFinal54(){if(finalLink54==null)return;try{finalLink54.WriteLine("MF54,OFF");double end=Mono()+2;while(!finalEnded54&&Mono()<end){PumpFinal54();await Task.Delay(20);}if(!finalEnded54)clockIncomplete=true;}catch(Exception ex){clockIncomplete=true;LogFinal54(ex);}CloseFinal54();}
 void CloseFinal54(){if(finalLink54!=null){try{if(finalLink54.IsOpen)finalLink54.WriteLine("MF54,OFF");finalLink54.Dispose();}catch(Exception ex){LogFinal54(ex);}finalLink54=null;}if(finalLog54!=null){finalLog54.Dispose();finalLog54=null;}}
 static void LogFinal54(Exception ex){try{string d=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Snkoz","Logs");Directory.CreateDirectory(d);File.AppendAllText(Path.Combine(d,"final-midi.log"),DateTime.Now.ToString("o")+" "+ex+Environment.NewLine);}catch{}}
}
}
